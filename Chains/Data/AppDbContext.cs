using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Chains.Data.Effects;
using Chains.Data.Items;
using Chains.Game;
using Microsoft.EntityFrameworkCore;
using Chains.Game.Rules;
using Chains.Game.Services;

namespace Chains.Data;

/// <summary>
/// The database. Identity's tables (users, roles, logins) come from the base class; the game tables are below.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser>(options)
{
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Creature> Creatures => Set<Creature>();
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<Tile> Tiles => Set<Tile>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<Combat> Combats => Set<Combat>();
    public DbSet<TemporaryVendorItem> TemporaryVendorItems => Set<TemporaryVendorItem>();
    public DbSet<VendorItemList> VendorItemList => Set<VendorItemList>();
    public DbSet<LootItem> LootItems => Set<LootItem>();
    public DbSet<TreasureItem> TreasureItems => Set<TreasureItem>();
    public DbSet<DugItem> DugItems => Set<DugItem>();
    public DbSet<FleedFromCombat> FleedFromCombats => Set<FleedFromCombat>();
    public DbSet<PlayerEffect> PlayerEffects => Set<PlayerEffect>();
    public DbSet<CreatureEffect> CreatureEffects => Set<CreatureEffect>();
    public DbSet<ItemEffect> ItemEffects => Set<ItemEffect>();
    public DbSet<Dungeon> Dungeons => Set<Dungeon>();
    public DbSet<DungeonTile> DungeonTiles => Set<DungeonTile>();
    public DbSet<Quest> Quests => Set<Quest>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Item enums are stored as text ("Epic", "TwoHanded"), so the database stays readable
        // and adding or reordering enum values never changes the meaning of existing rows.
        StoreAsText<Rarity>(configurationBuilder);
        StoreAsText<ArmorClass>(configurationBuilder);
        StoreAsText<ArmorSlot>(configurationBuilder);
        StoreAsText<Handedness>(configurationBuilder);
        StoreAsText<WeaponKind>(configurationBuilder);
        StoreAsText<DamageType>(configurationBuilder);
        StoreAsText<GarmentSlot>(configurationBuilder);
        StoreAsText<EquipmentSlot>(configurationBuilder);
        // The land too ("Forest"), for the same reasons.
        StoreAsText<Biome>(configurationBuilder);
        // And effects ("Poisoned", "OnHit").
        StoreAsText<EffectKind>(configurationBuilder);
        StoreAsText<EffectTrigger>(configurationBuilder);
        StoreAsText<EffectTarget>(configurationBuilder);
    }

    private static void StoreAsText<TEnum>(ModelConfigurationBuilder configurationBuilder) where TEnum : struct, Enum =>
        configurationBuilder.Properties<TEnum>().HaveConversion<string>().HaveMaxLength(16);

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        #region World map

        builder.Entity<Tile>(tile =>
        {
            tile.HasKey(t => new { t.X, t.Y });
            tile.Property(t => t.Type).HasConversion<string>().HasMaxLength(16);
            tile.Property(t => t.Name).HasMaxLength(64);
            tile.Property(t => t.ImageKey).HasMaxLength(64);
            tile.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Tile_ChallengeRating",
                    $"(Type IN ('City', 'Water') AND ChallengeRating = 0) OR " +
                    $"(Type IN ('Wilderness', 'Road') AND ChallengeRating BETWEEN 1 AND {Tile.MaxChallengeRating})");
                // Cities have a name (for road signs), nothing else does.
                t.HasCheckConstraint("CK_Tile_Name", "(Type = 'City') = (Name IS NOT NULL)");
            });
            // The map is seeded by migrations, so it exists before anything can stand on it.
            tile.HasData(WorldMap.BuildTiles());
        });

        #endregion

        #region Player

        builder.Entity<Player>(player =>
        {
            player.Property(p => p.Name).HasMaxLength(CharacterRules.NameMaxLength).IsRequired();
            player.Property(p => p.NormalizedName).HasMaxLength(CharacterRules.NameMaxLength).IsRequired();
            player.HasIndex(p => p.NormalizedName).IsUnique();

            player.HasOne(p => p.User)
                .WithOne(u => u.Player)
                .HasForeignKey<Player>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // "Who is on this tile?" lookups.
            player.HasIndex(p => new { p.X, p.Y });
            // Position must be an existing tile. Tiles can't be deleted while something stands on them.
            player.HasOne<Tile>().WithMany().HasForeignKey(p => new { p.X, p.Y }).OnDelete(DeleteBehavior.Restrict);
            // The building they are in, if any. Pulling a building down puts its visitors back on the tile.
            // Spending is checked first, but the database never lets a purse go negative either.
            player.ToTable(t => t.HasCheckConstraint("CK_Player_Purse", "Purse >= 0"));
            player.HasOne(p => p.Building).WithMany().HasForeignKey(p => p.BuildingId).OnDelete(DeleteBehavior.SetNull);
            // The dungeon room they are in, if any. A dungeon going away puts its visitors back on the map.
            player.HasOne(p => p.DungeonTile).WithMany().HasForeignKey(p => p.DungeonTileId).OnDelete(DeleteBehavior.SetNull);
        });

        #endregion

        #region Creatures and buildings

        builder.Entity<Creature>(creature =>
        {
            creature.Property(c => c.Name).HasMaxLength(64).IsRequired();
            creature.Property(c => c.Type).HasConversion<string>().HasMaxLength(16);
            creature.Property(c => c.Hostility).HasConversion<string>().HasMaxLength(16);
            creature.Property(c => c.ImageKey).HasMaxLength(64).IsRequired();
            // At most one creature per tile out on the map; also serves "what is on this tile?" lookups.
            creature.HasIndex(c => new { c.X, c.Y }).IsUnique().HasFilter("DungeonTileId IS NULL");
            // ...and at most one per dungeon room. A dungeon going away takes its creatures with it.
            creature.HasIndex(c => c.DungeonTileId).IsUnique().HasFilter("DungeonTileId IS NOT NULL");
            creature.HasOne(c => c.DungeonTile).WithMany().HasForeignKey(c => c.DungeonTileId).OnDelete(DeleteBehavior.Cascade);
            // Position must be an existing tile. Tiles can't be deleted while something stands on them.
            creature.HasOne<Tile>().WithMany().HasForeignKey(c => new { c.X, c.Y }).OnDelete(DeleteBehavior.Restrict);
            creature.ToTable(t => t.HasCheckConstraint(
                "CK_Creature_ChallengeRating",
                $"ChallengeRating BETWEEN {Creature.MinChallengeRating} AND {Creature.MaxChallengeRating}"));
            creature.ToTable(t => t.HasCheckConstraint("CK_Creature_Hp", "Hp BETWEEN 0 AND MaxHp"));
        });

        builder.Entity<FleedFromCombat>(fled =>
        {
            // Who ran from which boss; gone with either of them.
            fled.HasKey(f => new { f.PlayerId, f.CreatureId });
            fled.HasOne<Player>().WithMany().HasForeignKey(f => f.PlayerId).OnDelete(DeleteBehavior.Cascade);
            fled.HasOne<Creature>().WithMany().HasForeignKey(f => f.CreatureId).OnDelete(DeleteBehavior.Cascade);
            fled.HasIndex(f => f.CreatureId);
        });

        // One table for buildings and vendors (table-per-hierarchy); Kind says which class a row is.
        builder.Entity<Building>(building =>
        {
            building.HasDiscriminator<string>("Kind")
                .HasValue<Building>(nameof(Building))
                .HasValue<Vendor>(nameof(Vendor));
            building.Property("Kind").HasMaxLength(16);
            building.Property(b => b.Name).HasMaxLength(Building.NameMaxLength).IsRequired();
            building.Property(b => b.Type).HasConversion<string>().HasMaxLength(16);
            building.Property(b => b.GroupId).HasMaxLength(Building.GroupIdMaxLength).IsRequired();
            // "What is on this tile?" lookups.
            building.HasIndex(b => new { b.X, b.Y });
            // One entrance per building (a group of rooms).
            building.HasIndex(b => b.GroupId).IsUnique().HasFilter("IsEntrance = 1");
            // Position must be an existing tile. Tiles can't be deleted while something stands on them.
            building.HasOne<Tile>().WithMany().HasForeignKey(b => new { b.X, b.Y }).OnDelete(DeleteBehavior.Restrict);

            // Vendor types are always Vendor rows with a tier; other types never are.
            var vendorTypes = string.Join(", ", BuildingRules.VendorTypes.Select(t => $"'{t}'"));
            building.ToTable(t => t.HasCheckConstraint(
                "CK_Building_Vendor",
                $"(Kind = 'Vendor' AND Type IN ({vendorTypes}) AND Tier BETWEEN {Vendor.MinTier} AND {Vendor.MaxTier}) OR " +
                $"(Kind = 'Building' AND Type NOT IN ({vendorTypes}) AND Tier IS NULL)"));

            building.HasData(WorldMap.BuildBuildings().Where(b => b is not Vendor));
        });
        builder.Entity<Vendor>().HasData(WorldMap.BuildBuildings().OfType<Vendor>());

        #endregion

        #region Dungeons and quests

        builder.Entity<Dungeon>(dungeon =>
        {
            dungeon.Property(d => d.Name).HasMaxLength(Dungeon.NameMaxLength).IsRequired();
            dungeon.Property(d => d.Kind).HasConversion<string>().HasMaxLength(16);
            dungeon.Property(d => d.Theme).HasConversion<string>().HasMaxLength(16);
            // It opens from a real tile, and at most one dungeon opens from each.
            dungeon.HasIndex(d => new { d.X, d.Y }).IsUnique();
            dungeon.HasOne<Tile>().WithMany().HasForeignKey(d => new { d.X, d.Y }).OnDelete(DeleteBehavior.Restrict);
            dungeon.ToTable(t => t.HasCheckConstraint(
                "CK_Dungeon_BossChallengeRating",
                $"BossChallengeRating BETWEEN {Creature.MinChallengeRating} AND {Creature.MaxChallengeRating}"));
        });

        builder.Entity<DungeonTile>(room =>
        {
            room.HasOne(r => r.Dungeon).WithMany(d => d.Tiles).HasForeignKey(r => r.DungeonId).OnDelete(DeleteBehavior.Cascade);
            // One room per place in a dungeon, one entry and one boss room.
            room.HasIndex(r => new { r.DungeonId, r.X, r.Y }).IsUnique();
            // (Named indexes: two on the same column would otherwise be taken for one.)
            room.HasIndex(r => r.DungeonId, "IX_DungeonTiles_Entry").IsUnique().HasFilter("IsEntry = 1");
            room.HasIndex(r => r.DungeonId, "IX_DungeonTiles_BossRoom").IsUnique().HasFilter("IsBossRoom = 1");
        });

        builder.Entity<Quest>(quest =>
        {
            quest.Property(q => q.Status).HasConversion<string>().HasMaxLength(16);
            quest.HasOne<Player>().WithMany().HasForeignKey(q => q.PlayerId).OnDelete(DeleteBehavior.Cascade);
            quest.HasOne(q => q.Tavern).WithMany().HasForeignKey(q => q.TavernId).OnDelete(DeleteBehavior.Restrict);
            quest.HasOne(q => q.Dungeon).WithMany().HasForeignKey(q => q.DungeonId).OnDelete(DeleteBehavior.Cascade);
            // One active quest per player.
            quest.HasIndex(q => q.PlayerId).IsUnique().HasFilter("Status = 'Active'");
        });

        #endregion

        #region Items

        // One table for every kind of item (table-per-hierarchy); ItemType says which class a row is.
        builder.Entity<Item>(item =>
        {
            item.ToTable("Items", t =>
            {
                // SQLite stores decimals as text, so cast before comparing or "-1" would pass.
                t.HasCheckConstraint("CK_Item_Weight", "CAST(Weight AS REAL) >= 0");
                t.HasCheckConstraint("CK_Item_Value", "Value >= 0");
            });

            item.HasDiscriminator<string>("ItemType")
                .HasValue<Consumable>(nameof(Consumable))
                .HasValue<Ration>(nameof(Ration))
                .HasValue<Loot>(nameof(Loot))
                .HasValue<Armor>(nameof(Armor))
                .HasValue<Weapon>(nameof(Weapon))
                .HasValue<Garment>(nameof(Garment));
            item.Property("ItemType").HasMaxLength(16);

            item.Property(i => i.Name).HasMaxLength(64).IsRequired();
            item.HasIndex(i => i.Name).IsUnique();
            item.Property(i => i.Weight).HasPrecision(8, 2);
            item.Property(i => i.ImageKey).HasMaxLength(64).IsRequired();
        });

        // Armor and Weapon both have Defense and can share one column; the two Slot properties
        // have different meanings, so each gets its own column.
        builder.Entity<Armor>(armor =>
        {
            armor.Property(a => a.Slot).HasColumnName("ArmorSlot");
            armor.Property(a => a.Defense).HasColumnName("Defense");
        });
        builder.Entity<Weapon>(weapon =>
        {
            weapon.Property(w => w.Kind).HasColumnName("WeaponKind");
            weapon.Property(w => w.Defense).HasColumnName("Defense");
        });
        builder.Entity<Garment>().Property(g => g.Slot).HasColumnName("GarmentSlot");

        // The basic catalog is seeded by migrations. Derived types are seeded on their own entity.
        builder.Entity<Armor>().HasData(ItemCatalog.Armor);
        builder.Entity<Garment>().HasData(ItemCatalog.Garments);
        builder.Entity<Weapon>().HasData(ItemCatalog.Weapons);
        builder.Entity<Ration>().HasData(ItemCatalog.Rations);
        builder.Entity<Consumable>().HasData(ItemCatalog.Consumables);
        builder.Entity<Loot>().HasData(ItemCatalog.LootItems);

        #endregion

        #region Trading

        builder.Entity<VendorItemList>(offer =>
        {
            // What each vendor has on its shelves right now; an item is on offer at most once per vendor.
            offer.ToTable("VendorItemList");
            offer.HasKey(o => new { o.VendorId, o.ItemId });
            offer.HasOne<Vendor>().WithMany().HasForeignKey(o => o.VendorId).OnDelete(DeleteBehavior.Cascade);
            offer.HasOne(o => o.Item).WithMany().HasForeignKey(o => o.ItemId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<TemporaryVendorItem>(sold =>
        {
            // One row per item a player sold to a vendor; selling more adds to its Quantity.
            sold.HasIndex(t => new { t.PlayerId, t.VendorId, t.ItemId }).IsUnique();
            sold.HasOne<Player>().WithMany().HasForeignKey(t => t.PlayerId).OnDelete(DeleteBehavior.Cascade);
            sold.HasOne<Vendor>().WithMany().HasForeignKey(t => t.VendorId).OnDelete(DeleteBehavior.Cascade);
            sold.HasOne(t => t.Item).WithMany().HasForeignKey(t => t.ItemId).OnDelete(DeleteBehavior.Restrict);
            sold.ToTable(t =>
            {
                t.HasCheckConstraint("CK_TemporaryVendorItem_Quantity", "Quantity >= 1");
                t.HasCheckConstraint("CK_TemporaryVendorItem_UnitPrice", "UnitPrice >= 0");
            });
        });

        #endregion

        #region Loot

        builder.Entity<LootItem>(loot =>
        {
            // One row per item a creature left for the player; drops of the same item are added together.
            loot.HasIndex(l => new { l.PlayerId, l.ItemId }).IsUnique();
            loot.HasOne<Player>().WithMany().HasForeignKey(l => l.PlayerId).OnDelete(DeleteBehavior.Cascade);
            loot.HasOne(l => l.Item).WithMany().HasForeignKey(l => l.ItemId).OnDelete(DeleteBehavior.Restrict);
            loot.ToTable(t => t.HasCheckConstraint("CK_LootItem_Quantity", "Quantity >= 1"));
        });

        builder.Entity<TreasureItem>(treasure =>
        {
            // One row per item and tile: later drops of the same item are added together.
            treasure.HasIndex(t => new { t.X, t.Y, t.ItemId }).IsUnique();
            treasure.HasOne<Tile>().WithMany().HasForeignKey(t => new { t.X, t.Y }).OnDelete(DeleteBehavior.Cascade);
            treasure.HasOne(t => t.Item).WithMany().HasForeignKey(t => t.ItemId).OnDelete(DeleteBehavior.Restrict);
            treasure.ToTable(t => t.HasCheckConstraint("CK_TreasureItem_Quantity", "Quantity >= 1"));
        });

        builder.Entity<DugItem>(dug =>
        {
            // What a player's last dig turned up. A treasure find goes with its pile (someone took it).
            dug.HasIndex(d => d.PlayerId);
            dug.HasOne<Player>().WithMany().HasForeignKey(d => d.PlayerId).OnDelete(DeleteBehavior.Cascade);
            dug.HasOne(d => d.Item).WithMany().HasForeignKey(d => d.ItemId).OnDelete(DeleteBehavior.Restrict);
            dug.HasOne(d => d.TreasureItem).WithMany().HasForeignKey(d => d.TreasureItemId).OnDelete(DeleteBehavior.Cascade);
            dug.ToTable(t => t.HasCheckConstraint("CK_DugItem_Quantity", "Quantity >= 1"));
        });

        #endregion

        #region Combat

        builder.Entity<Combat>(combat =>
        {
            // One fight per player and one per creature. Deleting either side ends the fight.
            combat.HasOne(c => c.Player).WithMany().HasForeignKey(c => c.PlayerId).OnDelete(DeleteBehavior.Cascade);
            combat.HasOne(c => c.Creature).WithMany().HasForeignKey(c => c.CreatureId).OnDelete(DeleteBehavior.Cascade);
            combat.HasIndex(c => c.PlayerId).IsUnique();
            combat.HasIndex(c => c.CreatureId).IsUnique();
            combat.Property(c => c.Version).IsConcurrencyToken();
        });

        #endregion

        #region Inventory

        builder.Entity<InventoryItem>(entry =>
        {
            entry.ToTable(t =>
            {
                t.HasCheckConstraint("CK_InventoryItem_Quantity", "Quantity >= 1");
                // Equipped entries are single copies; only backpack entries stack, and the off hand, for arrows
                // (InventoryService equips them as a whole stack).
                t.HasCheckConstraint("CK_InventoryItem_EquippedIsSingle", "Slot IS NULL OR Quantity = 1 OR Slot = 'OffHand'");
                // Backpack cells are 0-63 of the 8x8 grid, and an equipped entry has no cell. (Both are null
                // only for a moment inside InventoryService's transactions, while items change places.)
                t.HasCheckConstraint("CK_InventoryItem_BackpackCell",
                    $"BackpackCell IS NULL OR BackpackCell BETWEEN 0 AND {InventoryService.BackpackSize - 1}");
                t.HasCheckConstraint("CK_InventoryItem_SlotOrCell", "Slot IS NULL OR BackpackCell IS NULL");
            });

            // Deleting a character deletes what it carries. An item definition can't be deleted while
            // anyone carries it.
            entry.HasOne(e => e.Player).WithMany(p => p.Inventory).HasForeignKey(e => e.PlayerId)
                .OnDelete(DeleteBehavior.Cascade);
            entry.HasOne(e => e.Item).WithMany().HasForeignKey(e => e.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // One backpack stack per item...
            entry.HasIndex(e => new { e.PlayerId, e.ItemId }).IsUnique().HasFilter("Slot IS NULL")
                .HasDatabaseName("IX_InventoryItems_Backpack");
            // ...and at most one item in each equipment slot.
            entry.HasIndex(e => new { e.PlayerId, e.Slot }).IsUnique().HasFilter("Slot IS NOT NULL")
                .HasDatabaseName("IX_InventoryItems_Equipped");
            // ...and at most one stack in each backpack cell.
            entry.HasIndex(e => new { e.PlayerId, e.BackpackCell }).IsUnique().HasFilter("BackpackCell IS NOT NULL")
                .HasDatabaseName("IX_InventoryItems_Cell");
            entry.HasIndex(e => e.ItemId);
        });

        #endregion

        #region Effects

        // A player or creature is under each kind of effect at most once: applying it again updates the row.
        builder.Entity<PlayerEffect>(effect =>
        {
            effect.HasOne<Player>().WithMany(p => p.Effects).HasForeignKey(e => e.PlayerId).OnDelete(DeleteBehavior.Cascade);
            effect.HasIndex(e => new { e.PlayerId, e.Kind }).IsUnique();
            effect.ToTable(t =>
            {
                t.HasCheckConstraint("CK_PlayerEffect_Level", "Level >= 1");
                t.HasCheckConstraint("CK_PlayerEffect_StepsLeft", "StepsLeft IS NULL OR StepsLeft >= 1");
            });
        });
        builder.Entity<CreatureEffect>(effect =>
        {
            effect.HasOne<Creature>().WithMany(c => c.Effects).HasForeignKey(e => e.CreatureId).OnDelete(DeleteBehavior.Cascade);
            effect.HasIndex(e => new { e.CreatureId, e.Kind }).IsUnique();
            effect.ToTable(t =>
            {
                t.HasCheckConstraint("CK_CreatureEffect_Level", "Level >= 1");
                t.HasCheckConstraint("CK_CreatureEffect_StepsLeft", "StepsLeft IS NULL OR StepsLeft >= 1");
            });
        });

        // What items give; part of the catalog, so seeded with it.
        builder.Entity<ItemEffect>(effect =>
        {
            effect.HasOne<Item>().WithMany(i => i.Effects).HasForeignKey(e => e.ItemId).OnDelete(DeleteBehavior.Cascade);
            effect.HasIndex(e => new { e.ItemId, e.Trigger, e.Kind }).IsUnique();
            effect.ToTable(t =>
            {
                t.HasCheckConstraint("CK_ItemEffect_Level", "Level >= 1");
                t.HasCheckConstraint("CK_ItemEffect_Steps", "Steps IS NULL OR Steps >= 1");
                t.HasCheckConstraint("CK_ItemEffect_Chance", "ChancePercent BETWEEN 1 AND 100");
            });
            effect.HasData(ItemCatalog.ItemEffects);
        });

        #endregion
    }
}

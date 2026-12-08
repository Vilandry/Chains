using Chains.Data;
using Chains.Data.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public class ItemTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly IServiceScope _scope;
    private readonly AppDbContext _db;

    public ItemTests()
    {
        _scope = _factory.Services.CreateScope();
        _db = _scope.ServiceProvider.GetRequiredService<AppDbContext>();
    }

    public void Dispose()
    {
        _scope.Dispose();
        _factory.Dispose();
    }

    // A fresh context, so reads come from the database rather than EF's cache of what was just saved.
    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private static Item[] SampleItems() =>
    [
        new Consumable { Name = "Healing Draught", Weight = 0.5m, Value = 25, Rarity = Rarity.Common },
        new Loot { Name = "Test Pelt", Weight = 3m, Value = 12, Rarity = Rarity.Common },
        new Armor
        {
            Name = "Studded Cap", Weight = 1.5m, Value = 30, Rarity = Rarity.Common,
            ArmorClass = ArmorClass.Light, Slot = ArmorSlot.Helmet, Defense = 2,
        },
        new Weapon
        {
            Name = "Greatsword", Weight = 6m, Value = 180, Rarity = Rarity.Rare,
            Handedness = Handedness.TwoHanded, Kind = WeaponKind.Melee,
            Damage = 14, DamageType = DamageType.Physical, Defense = 3,
        },
        new Garment { Name = "Ring of Embers", Weight = 0.1m, Value = 900, Rarity = Rarity.Artifact, Slot = GarmentSlot.Ring },
    ];

    [Fact]
    public async Task EveryItemKind_IsLoadedBackAsItsOwnClass()
    {
        _db.Items.AddRange(SampleItems());
        await _db.SaveChangesAsync();

        // The basic catalog is in the database too; look only at the sample items.
        var names = SampleItems().Select(i => i.Name).ToList();
        var items = await NewContext().Items.Where(i => names.Contains(i.Name)).ToDictionaryAsync(i => i.Name);

        Assert.Equal(5, items.Count);
        Assert.IsType<Consumable>(items["Healing Draught"]);
        Assert.IsType<Loot>(items["Test Pelt"]);
        Assert.IsType<Armor>(items["Studded Cap"]);
        Assert.IsType<Weapon>(items["Greatsword"]);
        Assert.IsType<Garment>(items["Ring of Embers"]);
    }

    [Fact]
    public async Task Weapon_KeepsAllItsValues()
    {
        _db.Items.AddRange(SampleItems());
        await _db.SaveChangesAsync();

        var sword = await NewContext().Items.OfType<Weapon>().SingleAsync(w => w.Name == "Greatsword");

        Assert.Equal("Greatsword", sword.Name);
        Assert.Equal(6m, sword.Weight);
        Assert.Equal(Rarity.Rare, sword.Rarity);
        Assert.Equal(Handedness.TwoHanded, sword.Handedness);
        Assert.Equal(WeaponKind.Melee, sword.Kind);
        Assert.Equal((14, DamageType.Physical, 3), (sword.Damage, sword.DamageType, sword.Defense));
    }

    [Fact]
    public async Task ArmorAndGarment_KeepTheirOwnSlots()
    {
        _db.Items.AddRange(SampleItems());
        await _db.SaveChangesAsync();
        var db = NewContext();

        var cap = await db.Items.OfType<Armor>().SingleAsync(a => a.Name == "Studded Cap");
        var ring = await db.Items.OfType<Garment>().SingleAsync(g => g.Name == "Ring of Embers");

        Assert.Equal((ArmorClass.Light, ArmorSlot.Helmet, 2), (cap.ArmorClass, cap.Slot, cap.Defense));
        Assert.Equal(GarmentSlot.Ring, ring.Slot);
        Assert.Equal(0.1m, ring.Weight);
    }

    [Fact]
    public async Task Enums_AreStoredAsText()
    {
        _db.Items.AddRange(SampleItems());
        await _db.SaveChangesAsync();

        var row = await _db.Database
            .SqlQueryRaw<string>("SELECT ItemType || ' ' || Rarity || ' ' || Handedness AS Value FROM Items WHERE Name = 'Greatsword'")
            .SingleAsync();

        Assert.Equal("Weapon Rare TwoHanded", row);
    }

    [Fact]
    public async Task NegativeWeight_IsRejected()
    {
        _db.Items.Add(new Loot { Name = "Anti-rock", Weight = -1m, Value = 1 });

        await Assert.ThrowsAsync<DbUpdateException>(() => _db.SaveChangesAsync());
    }

    [Fact]
    public async Task NegativeValue_IsRejected()
    {
        _db.Items.Add(new Loot { Name = "Cursed Coin", Weight = 0.1m, Value = -5 });

        await Assert.ThrowsAsync<DbUpdateException>(() => _db.SaveChangesAsync());
    }

    [Fact]
    public async Task ItemNames_AreUnique()
    {
        _db.Items.Add(new Loot { Name = "Test Pelt", Weight = 3m, Value = 12 });
        _db.Items.Add(new Consumable { Name = "Test Pelt", Weight = 1m, Value = 1 });

        await Assert.ThrowsAsync<DbUpdateException>(() => _db.SaveChangesAsync());
    }

    [Theory]
    [InlineData(7, 210)]
    [InlineData(10, 300)]
    [InlineData(14, 420)]
    public void CarryCapacity_IsThirtyPerStrength(int strength, int capacity)
    {
        Assert.Equal(capacity, new Player { Strength = strength }.CarryCapacity);
    }
}

import sys
p=sys.argv[1]
s=open(p,encoding='utf-8').read()
def rd(f): return open(f,encoding='utf-8').read().rstrip('\n')
anchor='    public const int Firewood = 173, CampSupplies = 174;\n'
assert anchor in s
s=s.replace(anchor, anchor+'\n'+rd('g_consts.txt')+'\n',1)
def before_close(s, header, text):
    i=s.index(header); j=s.index('\n    ];',i)
    return s[:j]+'\n'+text.lstrip('\n').rstrip()+s[j:] if False else s[:j]+text+s[j:]
s=before_close(s,'public static IReadOnlyList<Armor> Armor',rd('g_armor.txt'))
s=before_close(s,'public static IReadOnlyList<Weapon> Weapons',rd('g_weapons.txt'))
s=before_close(s,'public static IReadOnlyList<Ration> Rations',rd('g_rations.txt'))
s=before_close(s,'public static IReadOnlyList<Loot> LootItems',rd('g_loot.txt'))
old='''        Rarity rarity = Rarity.Common, string? image = null) =>
        WithId(id, ItemFactory.Weapon(name, kind, handedness, damage, DamageType.Physical, defense, weight, value, rarity, image));'''
assert old in s
s=s.replace(old,'''        Rarity rarity = Rarity.Common, string? image = null, DamageType damageType = DamageType.Physical) =>
        WithId(id, ItemFactory.Weapon(name, kind, handedness, damage, damageType, defense, weight, value, rarity, image));''')
open(p,'w',encoding='utf-8').write(s)

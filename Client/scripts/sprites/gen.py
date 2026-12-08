import sys; sys.path.insert(0,'.')
from spec import *
LIM=[10,30,60,120,250,500,1000,2000,4000]
def tier(value,weight,loot=False):
    w=value*(max(weight,1) if loot else weight)
    for i,l in enumerate(LIM):
        if w<=l: return i+1
    return 10
def dec(x): 
    s=('%g'%x); return s+'m'
def img(name):
    return f', image: "{key(name)}"' if "'" in name else ''
def rar(r): return '' if r=='Common' else f', Rarity.{r}'
nid=175
ids={}
def take(lst):
    global nid
    for x in lst: ids[x[0]]=nid; nid+=1
for l in (RATIONS,ARMOR,WEAPONS,LOOT): take(l)
def constlines(lst,per=5):
    out=[];row=[]
    for x in lst:
        row.append(f'{x[0]} = {ids[x[0]]}')
        if len(row)==per: out.append(row); row=[]
    if row: out.append(row)
    return out
consts=[]
consts.append('    // From the food and gear sprite sheet (unprocessed_items/cebafb4d...): food and drink.')
for row in constlines(RATIONS): consts.append('    public const int '+', '.join(row)+';')
consts.append('    // ...and high-end gear, mostly above what any vendor sells yet; scepters deal magic damage.')
for row in constlines(ARMOR+WEAPONS): consts.append('    public const int '+', '.join(row)+';')
consts.append('    // From the loot sprite sheet (unprocessed_items/8ae98055...): only good for selling. See BeastParts, Trinkets, ArcaneLoot.')
for row in constlines(LOOT): consts.append('    public const int '+', '.join(row)+';')
open('g_consts.txt','w').write('\n'.join(consts)+'\n')

r=['','        // Food and drink from the second food sheet']
for c,n,no,hy,w,v,ra,_ in RATIONS:
    rr='' if ra=='Common' else f', Rarity.{ra}'
    r.append(f'        WithId({c}, ItemFactory.Ration("{n}", nourishment: {no}, hydration: {hy}, weight: {dec(w)}, value: {v}{rr})), // {tier(v,w)}')
open('g_rations.txt','w').write('\n'.join(r)+'\n')

a=[]; slot=None
for c,n,cl,sl,d,w,v,ra,_ in ARMOR:
    if sl!=slot: a.append(''); a.append(f'        // High-end {sl.lower()}'); slot=sl
    a.append(f'        A({c}, "{n}", ArmorClass.{cl}, ArmorSlot.{sl}, {d}, {dec(w)}, {v}{rar(ra) if ra!="Common" or img(n) else ""}{(", Rarity.Common" if ra=="Common" and img(n) else "")}{img(n)}), // {tier(v,w)}')
open('g_armor.txt','w').write('\n'.join(a)+'\n')

wl=[]; grp=None
for c,n,k,h,dmg,dt,df,w,v,ra,_ in WEAPONS:
    g=('Scepters: magic, shot from afar, no arrows needed; Intelligence decides how well (CombatRules)' if dt=='Magic'
       else {'Shield':'High-end shields','Ranged':'High-end bows'}.get(k, 'High-end one-handed swords' if h=='OneHanded' else 'High-end two-handed swords'))
    if g!=grp: wl.append(''); wl.append(f'        // {g}'); grp=g
    extra=rar(ra)
    if img(n): extra=(extra or ', Rarity.Common')+img(n)
    if dt=='Magic': extra+=', damageType: DamageType.Magic'
    wl.append(f'        W({c}, "{n}", WeaponKind.{k}, Handedness.{h}, {dmg}, {df}, {dec(w)}, {v}{extra}), // {tier(v,w)}')
open('g_weapons.txt','w').write('\n'.join(wl)+'\n')

ll=[]; grp=None
names={'Beast':'Beast parts: what beasts leave behind','Trinket':'Trinkets: what goblins hoard','Arcane':'Crystals and arcane things: what skeletons carry','Goods':'Goods anyone may carry'}
for c,n,w,v,ra,g,_ in LOOT:
    if g!=grp: ll.append(''); ll.append(f'        // {names[g]}'); grp=g
    rr='' if ra=='Common' else f', Rarity.{ra}'
    ll.append(f'        WithId({c}, ItemFactory.Loot("{n}", weight: {dec(w)}, value: {v}{rr})), // {tier(v,w,True)}')
open('g_loot.txt','w').write('\n'.join(ll)+'\n')
for g in ['Beast','Trinket','Arcane']:
    print(g, ', '.join(c for c,n,w,v,ra,gg,_ in LOOT if gg==g))
print('last id', nid-1)
import collections
for g in ['Beast','Trinket','Arcane','Goods']:
    print(g, collections.Counter(tier(v,w,True) for c,n,w,v,ra,gg,_ in LOOT if gg==g))

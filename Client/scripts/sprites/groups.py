import sys,textwrap; sys.path.insert(0,'.')
from spec import LOOT
doc={'Beast':'What beasts leave behind: pelts, hides, horns, bones (see LootRules).',
'Trinket':'What goblins hoard: lockets, rings, keys and baubles (see LootRules).',
'Arcane':'What skeletons carry: crystals, gems, scrolls and other magic-like things (see LootRules).'}
nm={'Beast':'BeastParts','Trinket':'Trinkets','Arcane':'ArcaneLoot'}
out=['','    #region Loot groups','']
for g in ['Beast','Trinket','Arcane']:
    ids=', '.join(c for c,n,w,v,ra,gg,_ in LOOT if gg==g)
    out.append(f'    /// <summary>{doc[g]}</summary>')
    out.append(f'    public static IReadOnlySet<int> {nm[g]} {{ get; }} = new HashSet<int>')
    out.append('    {')
    for l in textwrap.wrap(ids+',',112): out.append('        '+l)
    out.append('    };'); out.append('')
out.append('    #endregion')
p=sys.argv[1]; s=open(p,encoding='utf-8').read()
a='    #region Starter supplies'
s=s.replace(a,'\n'.join(out[1:])+'\n\n'+a,1)
open(p,'w',encoding='utf-8').write(s)

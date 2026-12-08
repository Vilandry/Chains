from PIL import Image, ImageDraw
import numpy as np, sys, os
sys.path.insert(0,'.')
from spec import *
import os
src=os.path.join(os.path.dirname(os.path.abspath(__file__)),'sheets')+os.sep
A=Image.open(src+'cebafb4d-248d-44fa-b982-3503709c8c04.png').convert('RGB')
B=Image.open(src+'8ae98055-d210-4cb9-a4b4-74c3b154ae30.png').convert('RGB')
AX=[0, 88, 172, 261, 340, 430, 513, 600, 688, 773, 858, 945, 1027, 1114, 1201, 1286, 1370, 1452, 1536]
AY=[0,70,134,197,282,378,461,527,588,656,737,818,908,1024]
BX=[round(i*153.6) for i in range(11)]
BY=[0,133,252,382,510,625,735,855,1024]
from segs import segments
An=np.asarray(A).astype(int); Bn=np.asarray(B).astype(int)
def cell(c):
    s,r,col=c
    if s=='B':
        sg=segments(Bn,BY[r-1],BY[r])
        if r==1: sg=sg[:2]+[[367,508],[508,650]]+sg[3:]
        x0,x1=sg[col-1]; return B,(x0-12,BY[r-1],x1+12,BY[r])
    if r==12 and col==9: return A,(690,AY[11],768,AY[12])
    if r in (4,12):
        sg=segments(An,AY[r-1],AY[r])
        i=col-2 if s=='A12' else col-1
        x0,x1=sg[i]; return A,(x0-10,AY[r-1],x1+10,AY[r])
    return A,(AX[col-1],AY[r-1],AX[col],AY[r])
def square(im,box):
    """Crops the item in the box to a centred square, 128x128."""
    l,t,r,b=box
    m=6
    a=np.asarray(im.crop((l+m,t+m,r-m,b-m))).astype(int)
    fg=a.max(2)>90
    # ignore stray columns/rows: keep those with a few pixels
    cols=np.nonzero(fg.sum(0)>2)[0]; rws=np.nonzero(fg.sum(1)>2)[0]
    if len(cols)<5: cx,cy=(l+r)/2,(t+b)/2; bw=bh=min(r-l,b-t)
    else:
        cx=l+m+(cols.min()+cols.max())/2; cy=t+m+(rws.min()+rws.max())/2
        bw=cols.max()-cols.min(); bh=rws.max()-rws.min()
    side=int(max(bw,bh)+16)
    x0=int(round(cx-side/2)); y0=int(round(cy-side/2))
    if side<=min(r-l,b-t): x0=max(l,min(x0,r-side)); y0=max(t,min(y0,b-side))
    return im.crop((x0,y0,x0+side,y0+side)).resize((128,128),Image.LANCZOS)

if __name__=='__main__':
    outdir=sys.argv[1]; os.makedirs(outdir,exist_ok=True)
    items=[(x[1],x[-1]) for x in RATIONS+ARMOR+WEAPONS+LOOT]
    thumbs=[]
    for name,c in items:
        im,box=cell(c)
        out=square(im,box)
        out.save(f'{outdir}/{key(name)}.webp',quality=85)
        thumbs.append((name,out))

    n=len(thumbs); per=12; rows=(n+per-1)//per
    sheet=Image.new('RGB',(per*140,rows*150),'black'); d=ImageDraw.Draw(sheet)
    for i,(name,t) in enumerate(thumbs):
        x=(i%per)*140; y=(i//per)*150
        sheet.paste(t,(x+6,y)); d.text((x+4,y+130),name[:22],fill='white')
    sheet.save('contact.png'); print(n,'items')

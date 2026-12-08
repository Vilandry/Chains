from PIL import Image
import numpy as np
import os
src=os.path.join(os.path.dirname(os.path.abspath(__file__)),'sheets')+os.sep
A=np.asarray(Image.open(src+'cebafb4d-248d-44fa-b982-3503709c8c04.png').convert('RGB')).astype(int)
B=np.asarray(Image.open(src+'8ae98055-d210-4cb9-a4b4-74c3b154ae30.png').convert('RGB')).astype(int)
AY=[0,70,134,197,282,378,461,527,588,656,737,818,908,1024]
BY=[0,133,252,382,510,625,735,855,1024]
def segments(a,y0,y1,thr=90,gap=6,minw=12):
    fg=a[y0+6:y1-6].max(2)>thr
    col=fg.sum(0)>1
    runs=[];s=None
    for x,c in enumerate(col):
        if c and s is None: s=x
        if not c and s is not None: runs.append([s,x]); s=None
    if s is not None: runs.append([s,len(col)])
    out=[]
    for r in runs:
        if out and r[0]-out[-1][1]<gap: out[-1][1]=r[1]
        else: out.append(r)
    return [r for r in out if r[1]-r[0]>=minw]
if __name__=='__main__':
    for r in range(8):
        s=segments(B,BY[r],BY[r+1]); print('B',r+1,len(s),s)
    for r in [4,12]:
        s=segments(A,AY[r-1],AY[r]); print('A',r,len(s),s)

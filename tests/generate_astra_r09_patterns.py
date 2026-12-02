"""Recreate Astra's synthetic exportar_modelo.py fixtures from the frozen model.
No recordings, labels from people, or private data used. Reference numpy equations
from supplied R09 Ablaciones/base/motores.py. Can also point C# at original fixtures.
"""
from pathlib import Path
import sys,json,re,base64,hashlib
from collections import deque
import numpy as np
root=Path(__file__).resolve().parents[1]
source=(root/"Assets/BIOFIT-RUNNER/Scripts/Motion/BiofitRunnerC86.cs").read_text()
raw=base64.b64decode(re.search(r'PackedModel="([^"]+)"',source).group(1))
assert hashlib.sha256(raw).hexdigest()=="6a6440959043eebe0d0600e4a86a51d5c089cbbac5cbcc31ca4839ce9153524a"
model=np.frombuffer(raw,dtype="<f8")
def features(w,u,t):
    w=np.asarray(w,dtype="float32").reshape(12,2,6)
    rms=np.sqrt((w**2).mean(axis=0))
    corr=(w[:,0,:]*w[:,1,:]).mean(axis=0)/(rms[0,:]*rms[1,:]+.02)
    ordered=sorted(p for p in u if t-p[0]<=1.6 and p[2]>=.20)
    gaps=[b[0]-a[0] for a,b in zip(ordered,ordered[1:]) if b[1]!=a[1] and .19<=b[0]-a[0]<=.86]
    recent=[p for p in ordered if t-p[0]<=.75]
    count=[sum(p[1]==i for p in recent) for i in range(2)]
    maxg=[max((p[2] for p in recent if p[1]==i),default=0) for i in range(2)]
    sync=min((abs(a[0]-b[0]) for a in recent for b in recent if a[1]!=b[1]),default=1.)
    e=[len(gaps),np.median(gaps) if gaps else 0,np.std(gaps) if gaps else 0,*count,*maxg,sync]
    return np.concatenate([np.ravel(v) for v in (rms,w.mean(axis=0),w.min(axis=0),w.max(axis=0),np.abs(np.diff(w,axis=0)).mean(axis=0),np.not_equal(np.signbit(w[1:]),np.signbit(w[:-1])).mean(axis=0),corr,e)])
def probability(x):
    z=(x-model[:86])/model[86:172];p=model[172:688].reshape(6,86)@z+model[688:]
    p=np.exp(p-p.max());return p/p.sum()
dest=Path(sys.argv[1]);dest.mkdir(parents=True,exist_ok=True)
rng=np.random.default_rng(45);cases=[]
for i in range(20):
    if i==0:w=np.zeros((12,2,6),'f')
    elif i==1:w=np.ones((12,2,6),'f')*.37
    elif i==2:
        w=np.zeros((12,2,6),'f');w[::2,:,1]=-0.
    else:w=rng.normal(0,.75,(12,2,6)).astype('f')
    u=[] if i<3 else [(s,foot,g,j+1) for j,(s,foot,g) in enumerate([(8.2,0,.45),(8.55,0,.21),(8.81,1,.29),(9.30,0,.47),(9.65,1,.46),(9.67,0,.41),(9.72,1,.19)])]
    if i%2:u=u[::2]
    x=features(w,u,10.)
    cases.append(dict(name=f"caso_{i:02d}",now=10.,window=w.ravel().tolist(),ups=[dict(t=t,foot=f,g=g,id=j) for t,f,g,j in u],features=x.tolist(),probabilities=probability(x).tolist()))
(dest/"fixtures.json").write_text(json.dumps(cases,separators=(',',':'))+"\n")
packets=[dict(wall=t,t=t,kind=k,foot=0,v=[]) for t,k in ((0.,"ON"),(.76,"OFF"),(.93,"ON"))]
for i in range(45):
    for f in (0,1):
        t=i*.05+f*.005
        if f==1 and 21<=i<36:continue
        packets.append(dict(wall=t+.012,t=t,kind="A",foot=f,v=[.1+f*.02,.015,-.07,0.,0.,.4]))
for t,f in ((.255,0),(.295,1),(.545,0),(1.955,1)):
    packets.append(dict(wall=t+.022,t=t,kind="U",foot=f,v=[.45]))
packets.sort(key=lambda p:p["wall"])
def empty():return (np.full(2,-1e9),np.full(2,-1e9),np.full(2,np.inf),np.zeros((2,3)),np.zeros((2,3)),np.zeros((2,6)),deque())
last,up_time,quiet,prev,base,sig,ups=empty()
gate=False;previous=False;reset_at=-1e9;ix=seq=0;history=deque(maxlen=12);ticks=[]
for t in np.union1d(np.arange(0,packets[-1]["wall"]+.05,.05),[p["wall"] for p in packets if p["kind"] in ("ON","OFF")]):
    forced=False
    while ix<len(packets) and packets[ix]["wall"]<=t+1e-9:
        p=packets[ix];ix+=1;kind=p["kind"];s=p["t"];f=p["foot"];v=p["v"]
        if kind in ("ON","OFF"):
            new=kind=="ON"
            if gate!=new or not new:
                gate=new;forced=True;reset_at=p["wall"]
                last,up_time,quiet,prev,base,sig,ups=empty()
            continue
        if not gate or s<reset_at-.001 or p["wall"]-s>.30 or s>p["wall"]+.05:continue
        if kind=="U":
            if s<=up_time[f] or v[0]<.12:continue
            up_time[f]=s;seq+=1;ups.append((s,f,v[0],seq));continue
        if s<=last[f]:continue
        delta=s-last[f]
        if delta>.50:quiet[f]=np.inf
        a=np.array(v[:3]);w=np.array(v[3:]);stable=np.linalg.norm(w)<12 and np.linalg.norm(a-prev[f])<.075
        quiet[f]=min(quiet[f],s) if stable else np.inf
        if stable and s-quiet[f]>=.30:base[f]+=(a-base[f])*(1-np.exp(-min(delta,.10)/.70))
        prev[f]=a;last[f]=s;raw=np.r_[a-base[f],w/100];sig[f]+=raw-sig[f]
    while ups and t-ups[0][0]>2.1:ups.popleft()
    valid=bool(gate and t-min(last)<=.50)
    if previous and not valid:
        forced=True;reset_at=t;last,up_time,quiet,prev,base,sig,ups=empty()
    if not valid or forced:history.clear()
    history.append(sig.copy() if valid else np.zeros((2,6)))
    w=np.concatenate((np.zeros((12-len(history),2,6)),np.asarray(history)))
    ticks.append(dict(t=float(t),valid=valid,features=features(w,list(ups),t).tolist()))
    previous=valid
assert len(cases)==20 and len(ticks)==48
(dest/"flujo_patron.json").write_text(json.dumps(dict(packets=packets,ticks=ticks),separators=(',',':'))+"\n")
print("Generated 20 Astra synthetic cases and 48 stream ticks.")

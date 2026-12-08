"""Auditoria de secuencias registradas, no replay del motor C#.
Uso: python auditar_biofit.py archivo.csv
Requiere pandas. Produce auditoria_segmentos.csv en el directorio actual.
"""
import sys
from collections import Counter
import pandas as pd

def edit(a,b):
    z=list(range(len(b)+1))
    for i,x in enumerate(a,1):
        q=[i]
        for j,y in enumerate(b,1):
            q.append(min(q[-1]+1,z[j]+1,z[j-1]+(x!=y)))
        z=q
    return z[-1]

def main(path):
    d=pd.read_csv(path,sep=";",low_memory=False)
    pr=d[d.row_type.eq("PROMPT_START")].copy()
    pr["expected"]=pr.decision.str.extract(r"expected=([^|]+)")
    assert pr.segment.is_unique and pr.expected.notna().all()
    m=d[d.row_type.eq("CORE_MOTOR_COMMAND")].copy()
    m["motor"]=m.detector_state.str.extract(r"motor=([^|]+)")
    m["cmd"]=m.decision.str.split().str[0]
    assert m.motor.notna().all() and m.segment.isin(pr.segment).all()
    out=[]
    for motor,g in m.groupby("motor"):
        for r in pr.itertuples():
            a=r.expected.split()
            b=g[g.segment.eq(r.segment)].sort_values("time_ms").cmd.tolist()
            out.append([motor,int(r.segment),r.label," ".join(a)," ".join(b),a==b,edit(a,b),len(b),sum((Counter(a)&Counter(b)).values()),bool(set(a)&set(b))])
    s=pd.DataFrame(out,columns=["motor","segment","label","expected","observed","exact","edit","n","overlap","any"])
    s.to_csv("auditoria_segmentos.csv",index=False)
    print(s.groupby(["motor","label"]).agg(n=("segment","size"),exact=("exact","sum"),edit=("edit","sum")))
    print(s.groupby("motor").agg(exact=("exact","sum"),edit=("edit","sum"),commands=("n","sum"),overlap=("overlap","sum")))
    for t in ["BLE_AXES","CORE_AXES","COMMAND","CORE_EVENT"]:
        x=d[d.row_type.eq(t)]
        print(t,len(x), "age:", (x.time_ms-x.aligned_ms).quantile([.5,.95,.99,1]).to_dict(),
              "rx_to_row:", (x.time_ms-x.receipt_ms).quantile([.5,.95,.99,1]).to_dict())
    print(d.row_type.value_counts())
if __name__=="__main__":
    main(sys.argv[1])

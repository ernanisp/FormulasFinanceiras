from decimal import Decimal as D, getcontext, ROUND_DOWN, ROUND_HALF_UP
getcontext().prec = 60
def T(x,n): return x.quantize(D(1).scaleb(-n), rounding=ROUND_DOWN)
def A(x,n): return x.quantize(D(1).scaleb(-n), rounding=ROUND_HALF_UP)
def pw(b,e): return (b.ln()*e).exp()
# LTN
e=T(D(532)/252,14); print("LTN PU", T(D(1000)/pw(D('1.143600'),e),6), "sem T-14:", T(D(1000)/pw(D('1.1436'),D(532)/252),6))
# LFT cotacao
print("LFT cot", T(D(100)/pw(D('0.9998'),T(D(1459)/252,14)),4))
# NTN-B
c=A(D(100)*(D('1.06').sqrt()-1),6); print("cupom NTN-B", c)
tot=D(0)
for du,f in [(61,c),(190,c),(314,c),(439,c),(564,c+100)]:
    v=A(f/pw(D('1.0829'),T(D(du)/252,14)),10); tot+=v; print(" ",du,v)
print("NTN-B cot", T(tot,4))
pr=T(D(6)/31,14); print("VNA proj", T(D('1726.926459')*pw(D('1.0046'),pr),6))
print("juros NTN-B", T(D('1726.926459')*A(D('1.06').sqrt()-1,8),6))
# NTN-F
c=A(D(1000)*(D('1.1').sqrt()-1),5); tot=D(0)
dus=[28,159,281,409,532,660,784,911,1036,1162,1285,1415]
for i,du in enumerate(dus):
    f=c+(1000 if i==len(dus)-1 else 0); tot+=A(f/pw(D('1.1366'),T(D(du)/252,14)),9)
print("cupom NTN-F",c,"PU NTN-F", T(tot,6))

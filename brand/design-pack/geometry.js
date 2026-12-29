// Turns the logo's strokes into filled outlines, so printers get plain shapes.
const {letters,eFull,eSmall,SMALL,FULL,tickD}=require('../build-logo.js');
const f=n=>+n.toFixed(3);
function segs(d){const t=d.match(/[MLHVA]|-?\d*\.?\d+/g),o=[];let i=0,c,x=0,y=0;const n=()=>+t[i++];
 while(i<t.length){if(/[A-Z]/.test(t[i]))c=t[i++];
  if(c==='M'){x=n();y=n();c='L';continue}
  let X=x,Y=y;
  if(c==='A'){const r=n();n();n();const la=n(),sw=n();X=n();Y=n();
   const mx=(x+X)/2,my=(y+Y)/2,dx=X-x,dy=Y-y,q=Math.hypot(dx,dy),h=Math.sqrt(Math.max(0,r*r-q*q/4)),k=(la===sw?-1:1);
   const cx=mx-k*h*dy/q,cy=my+k*h*dx/q,a0=Math.atan2(y-cy,x-cx);let a1=Math.atan2(Y-cy,X-cx);
   if(sw&&a1<a0)a1+=2*Math.PI;if(!sw&&a1>a0)a1-=2*Math.PI;o.push({cx,cy,r,a0,a1})}
  else{if(c==='L'){X=n();Y=n()}else if(c==='H')X=n();else Y=n();o.push({x0:x,y0:y,x1:X,y1:Y})}
  x=X;y=Y}return o}
// arc -> cubic points
function arcC(cx,cy,r,a,b){const N=Math.max(1,Math.ceil(Math.abs(b-a)/(Math.PI/2)-1e-9)),s=(b-a)/N,k=4/3*Math.tan(s/4),o=[];
 for(let i=0;i<N;i++){const u=a+i*s,v=u+s;o.push(['C',cx+r*(Math.cos(u)-k*Math.sin(u)),cy+r*(Math.sin(u)+k*Math.cos(u)),cx+r*(Math.cos(v)+k*Math.sin(v)),cy+r*(Math.sin(v)-k*Math.cos(v)),cx+r*Math.cos(v),cy+r*Math.sin(v)])}return o}
// each smooth run becomes one round-ended shape; runs overlap only at sharp corners
const ends=s=>{if('r'in s){const d=s.a1>s.a0?1:-1,p=a=>[s.cx+s.r*Math.cos(a),s.cy+s.r*Math.sin(a),a+d*Math.PI/2];return[p(s.a0),p(s.a1)]}
 const t=Math.atan2(s.y1-s.y0,s.x1-s.x0);return[[s.x0,s.y0,t],[s.x1,s.y1,t]]};
const side=(s,h)=>{if('r'in s){const r=s.r+(s.a1>s.a0?h:-h);return arcC(s.cx,s.cy,r,s.a0,s.a1)}const[,[x,y,t]]=ends(s);return[['L',x+h*Math.sin(t),y-h*Math.cos(t)]]};
const flip=s=>'r'in s?{...s,a0:s.a1,a1:s.a0}:{x0:s.x1,y0:s.y1,x1:s.x0,y1:s.y0};
function outline(d,w){const h=w/2,runs=[];let last;for(const s of segs(d)){const[a,b]=ends(s);
  if(last&&Math.hypot(a[0]-last[0],a[1]-last[1])<.05&&Math.cos(a[2]-last[2])>.999)runs.at(-1).push(s);else runs.push([s]);last=b}
 return runs.flatMap(r=>{const[x,y,t]=ends(r[0])[0],[X,Y,T]=ends(r.at(-1))[1],q=Math.PI/2;
  return[['M',x+h*Math.sin(t),y-h*Math.cos(t)],...r.flatMap(s=>side(s,h)),...arcC(X,Y,h,T-q,T+q),...[...r].reverse().flatMap(s=>side(flip(s),h)),...arcC(x,y,h,t+q,t+3*q),['Z']]})}
const move=(o,s,dx,dy)=>o.map(([c,...v])=>[c,...v.map((n,i)=>n*s+(i%2?dy:dx))]);
const toD=o=>o.map(([c,...v])=>c+v.map(f).join(' ')).join('');
// the solid e, used only where the fingerprint mark sits beside the word
const eSolid=(()=>{const p=t=>[158+50*Math.cos(t*Math.PI/180),50+50*Math.sin(t*Math.PI/180)].map(f).join(' ');return`M208 50H108M${p(42)}A50 50 0 1 1 ${p(360)}`})();
const L=outline(letters,20),EF=outline(eFull,8),ES=outline(eSmall,11),EO=outline(eSolid,20),V=outline(tickD,FULL.tw),VS=outline(tickD,SMALL.tw),RF=outline(FULL.d,FULL.w),RS=outline(SMALL.d,SMALL.w);
// roles: a = accent (teal), b = base (ink)
const shift=(ps,s,x,y)=>ps.map(([k,o])=>[k,move(o,s,x,y)]);
const word=[['b',L],['a',EF]],plain=[['b',L.concat(EO)]],mark=[['a',RF],['b',V]];
const S=.56,ST=.37;
// tight boxes: word x -10..548, y -72..152; mark x 7.2..112.8, y 1.2..122.8
module.exports={outline,toD,move,shift,FULL,SMALL,parts:{RF,V},
 layouts:{
  wordmark:{box:[558,224],p:shift(word,1,10,72)},
  'wordmark-small':{box:[558,224],p:shift([['b',L],['a',ES]],1,10,72)},
  mark:{box:[121.6,121.6],p:shift(mark,1,.8,-1.2)},
  horizontal:{box:[f(105.6+28+558*S),f(Math.max(121.6,60.8+133*S))],p:[...shift(mark,1,-7.2,-1.2),...shift(plain,S,133.6+10*S,60.8-19*S)]},
  stacked:{box:[f(558*ST),f(121.6+24+224*ST)],p:[...shift(mark,1,f(558*ST/2-60),-1.2),...shift(plain,ST,10*ST,145.6+72*ST)]}},
 markSmall:{box:[121.6,121.6],p:shift([['a',RS],['b',VS]],1,.8,-1.2)}};
// a hair of room on every side, so rounded ends are never shaved at the image edge
for(const l of Object.values(module.exports.layouts)){const q=f(l.box[0]*.008);l.p=l.p.map(([k,o])=>[k,move(o,1,q,q)]);l.box=l.box.map(v=>f(v+2*q))}

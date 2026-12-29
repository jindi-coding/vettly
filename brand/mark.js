// Vettly mark: stadium-shaped ridges, cut cleanly around a V
const f=n=>+n.toFixed(2);
function pt(r,s,cx,t,b){const a=Math.PI*r,h=b-t;let L=2*a+2*h;s=((s%L)+L)%L;
 if(s<a){const q=Math.PI+s/r;return[cx+r*Math.cos(q),t+r*Math.sin(q),0]}s-=a;
 if(s<h)return[cx+r,t+s,1];s-=h;
 if(s<a){const q=s/r;return[cx+r*Math.cos(q),b+r*Math.sin(q),2]}s-=a;return[cx-r,b-s,3]}
const dseg=(p,a,b)=>{const vx=b[0]-a[0],vy=b[1]-a[1];let t=((p[0]-a[0])*vx+(p[1]-a[1])*vy)/(vx*vx+vy*vy);t=Math.max(0,Math.min(1,t));return Math.hypot(p[0]-a[0]-t*vx,p[1]-a[1]-t*vy)};
function build({rings,tick,clear,cx=60,t=54,b=70}){
 return rings.map(([r,...gaps])=>{const a=Math.PI*r,h=b-t,L=2*a+2*h,N=720,ok=[];
  for(let i=0;i<N;i++){const u=i/N,p=pt(r,u*L,cx,t,b);
   ok.push(!gaps.some(([g,w])=>{let d=Math.abs(u-g);d=Math.min(d,1-d);return d*L<w/2})&&Math.min(dseg(p,tick[0],tick[1]),dseg(p,tick[1],tick[2]))>clear)}
  let st=ok.findIndex((v,i)=>v&&!ok[(i+N-1)%N]);if(st<0)return'';let d='';
  for(let i=0;i<N;){if(!ok[(st+i)%N]){i++;continue}let j=i;while(j<N&&ok[(st+j)%N])j++;
   if((j-i)*L/N>4){const s0=(st+i)*L/N,s1=(st+j-1)*L/N,br=[a,a+h,2*a+h,L].flatMap(x=>[x,x+L]).filter(x=>x>s0+.01&&x<s1-.01).sort((x,y)=>x-y);
    let p=pt(r,s0,cx,t,b);d+=`M${f(p[0])} ${f(p[1])}`;let c=s0;for(const e of[...br,s1]){const m=pt(r,(c+e)/2,cx,t,b),q=pt(r,e,cx,t,b);
     d+=m[2]%2?`L${f(q[0])} ${f(q[1])}`:`A${r} ${r} 0 ${(e-c)/r>Math.PI?1:0} 1 ${f(q[0])} ${f(q[1])}`;c=e}}i=j}return d}).join('')}
const T=[[43,41],[60,85],[77,41]]; // the wordmark's v
const FULL={d:build({tick:T,clear:10.4,rings:[[10],[20,[.62,11]],[30,[.12,11],[.8,11]],[40,[.33,12],[.68,11]],[50,[.06,12],[.44,12],[.87,12]]]}),w:5.6,tw:9.5};
const SMALL={d:build({tick:T,clear:16,rings:[[32,[.8,17]],[49,[.4,18],[.9,18]]]}),w:9,tw:13};
const tickD='M'+T.map(p=>p.join(' ')).join('L');
const g=(k,rc,tc)=>`<path d="${k.d}" stroke="${rc}" stroke-width="${k.w}"></path><path d="${tickD}" stroke="${tc}" stroke-width="${k.tw}"></path>`;
const wrap=(vb,inner,style='',label='')=>`<svg xmlns="http://www.w3.org/2000/svg" viewBox="${vb}" fill="none" stroke-linecap="round" stroke-linejoin="round" ${label?`role="img" aria-label="${label}"`:'aria-hidden="true"'}${style?` style="${style}"`:''}>${inner}</svg>`;
const mark=(rc,tc,style,label,k=FULL)=>wrap('0 0 120 124',g(k,rc,tc),style,label);
// wordmark: monoline, round caps like the ridges. x-height 0..40
const W='M0 0L16 40L32 0M47 20H87A20 20 0 1 0 80 35.3M111 -17V28A12 12 0 0 0 123 40M142 -17V28A12 12 0 0 0 154 40H157M99 0H156M174 -26V28A12 12 0 0 0 186 40M201 0L217 40M233 0L210 57.5';
const word=(c,style,label='Vettly')=>wrap('-6 -32 245 96',`<path d="${W}" stroke="${c}" stroke-width="10.5"></path>`,style,label);
const lockup=(rc,tc,wc,style,label='Vettly')=>wrap('0 0 372 124',g(FULL,rc,tc)+`<g transform="translate(143 45)"><path d="${W}" stroke="${wc}" stroke-width="10.5" transform="scale(.93)"></path></g>`,style,label);
const stacked=(rc,tc,wc,style)=>wrap('0 0 220 226',`<g transform="translate(50 0)">${g(FULL,rc,tc)}</g><g transform="translate(12 165) scale(.84)"><path d="${W}" stroke="${wc}" stroke-width="10.5"></path></g>`,style,'Vettly');
const icon=(bg,rc,tc,style,rx=26,k=FULL)=>wrap('0 0 120 120',`<rect width="120" height="120" rx="${rx}" fill="${bg}"></rect><g transform="translate(18.6 17.2) scale(.69)">${g(k,rc,tc)}</g>`,style,'Vettly app icon');
module.exports={mark,word,lockup,stacked,icon,FULL,SMALL,wrap,g,tickD};
if(require.main===module){const fs=require('fs'),B='#2420B8',S='#FFD8C4',V='#FF5A2B',I='#13113A',O='#FFFFFF';
 const o={'vettly-logo-colour':lockup(B,V,I),'vettly-logo-on-blue':lockup(S,V,O),'vettly-logo-one-colour-dark':lockup(I,I,I),'vettly-logo-one-colour-white':lockup(O,O,O),'vettly-logo-stacked':stacked(B,V,I),'vettly-mark-colour':mark(B,V),'vettly-mark-on-blue':mark(S,V),'vettly-mark-small':mark(B,V,'','',SMALL),'vettly-wordmark':word(I),'vettly-app-icon':icon(B,S,V,'',0),'vettly-app-icon-rounded':icon(B,S,V)};
 for(const k in o)fs.writeFileSync('logos/'+k+'.svg',o[k]);
 fs.writeFileSync('test.html',`<body style="margin:20px;background:#fff">${Object.keys(o).map(k=>`<span style="display:inline-block;margin:8px;padding:14px;background:${/blue|white/.test(k)?B:'#fff'}">${o[k].replace('<svg','<svg height="170"')}</span>`).join('')}<br>${[16,24,32,48].map(s=>mark(B,V,`height:${s}px;margin:8px`,'',SMALL)+mark(B,V,`height:${s}px;margin:8px`)).join('')}`)}

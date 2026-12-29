const fs=require('fs');const f=n=>+n.toFixed(2);
const T='#0f766e',K='#0f172a',L='#99f6e4';
const tt='M252 -40V72A28 28 0 0 0 280 100M326 -40V72A28 28 0 0 0 354 100H358M230 0H358M400 -62V72A28 28 0 0 0 428 100';
const y='M452 0L490 100M528 0L474 142';
const v='M0 0L38 100L76 0', e='M109 50H207A49 49 0 1 0 191 87';
const svg=(b,bg)=>`<svg xmlns="http://www.w3.org/2000/svg" viewBox="-30 -92 598 264" fill="none" stroke-linecap="round" stroke-linejoin="round" role="img" aria-label="Vettly">${bg?`<rect x="-30" y="-92" width="588" height="264" fill="${bg}"/>`:''}${b}</svg>`;
const s=(d,c,w=20)=>`<path d="${d}" stroke="${c}" stroke-width="${w}"/>`;
// arc by degrees, clockwise on screen
const arc=(cx,cy,r,a,b)=>{const p=t=>[cx+r*Math.cos(t*Math.PI/180),cy+r*Math.sin(t*Math.PI/180)].map(f).join(' ');return`M${p(a)}A${r} ${r} 0 ${b-a>180?1:0} 1 ${p(b)}`};
// A: the e is a fingerprint
const cx=158,cy=50;
const eA=[arc(cx,cy,55,42,152),arc(cx,cy,55,168,292),arc(cx,cy,55,308,360),`M${cx+55} ${cy}H${cx-31}`,
 arc(cx,cy,43,42,120),arc(cx,cy,43,140,250),arc(cx,cy,43,270,342),
 arc(cx,cy,31,45,160),arc(cx,cy,31,200,332),
 arc(cx,cy,19,38,142),arc(cx,cy,19,218,338)].join('');
const A=(c,p)=>s(v,c)+s(eA,p,8)+`<g transform="translate(10 0)">${s(tt+y,c)}</g>`;
// B: solid word with ridges carved through
const ridges=c=>{let d='';for(let i=0;i<26;i++){const rx=14+i*13.5,ry=10+i*9.2;d+=`<ellipse cx="262" cy="62" rx="${f(rx)}" ry="${f(ry)}" stroke="${c}" stroke-width="3.6" stroke-dasharray="${70+i*23} 9 ${40+i*17} 9" stroke-dashoffset="${i*37}"/>`}return d};
const g=(x,d)=>`<g transform="translate(${x} 0)">${s(d,'#fff',31)}</g>`;
const B=c=>`<mask id="m" maskUnits="userSpaceOnUse" x="-60" y="-92" width="640" height="264">${g(-24,v)}${g(-13,e)}${g(7,tt)}${g(24,y)}${ridges('#000')}</mask><rect x="-60" y="-92" width="640" height="264" fill="${c}" mask="url(#m)"/>`;
// C: the v is nested ridges around a tick
const vC=[0,1,2].map(i=>{const k=i*13;return[`M${-22+k*1.07} ${-14+(i==1?16:0)}L${f(24+k*.36)} ${f(104-k*1.55)}`,`Q38 ${f(136-k*2.1)} ${f(52-k*.36)} ${f(104-k*1.55)}L${f(98-k*1.07)} ${-14+(i==2?14:0)}`].join('')}).join('');
const C=(c,p)=>s(vC,p,7.4)+`<g transform="translate(18 0)">${s(e+tt+y,c)}</g>`;
const wide=(b,bg)=>svg(b,'').replace('-30 -92 598 264','-60 -92 640 264');
const out={'vettly-word-print-e':svg(A(K,T)),'vettly-word-print-e-on-teal':svg(A('#fff',L)),'vettly-word-print-e-one-colour':svg(A(K,K)),'vettly-word-full-print':wide(B(T)),'vettly-word-full-print-white':wide(B('#fff'))};
for(const k in out){fs.writeFileSync(k+'.svg',out[k]);fs.writeFileSync(k+'.html',`<body style="margin:0;background:${/teal|white/.test(k)?T:'transparent'}"><div style="width:2400px;height:1200px;display:flex;align-items:center;justify-content:center"><img src="${k}.svg" width="2000"></div>`)}

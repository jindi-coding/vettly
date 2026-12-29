// Vettly logo: geometry, SVG and PNG outputs for web and mobile.  Run: node brand/build-logo.js
const fs=require('fs'),path=require('path');const R=path.join(__dirname,'..'),FE=path.join(R,'vettly-frontend'),MO=path.join(R,'vettly.mobile');
const sharp=require(path.join(FE,'node_modules/sharp'));const {FULL,SMALL,tickD}=require('./mark.js');
const T='#0f766e',K='#0f172a',L='#99f6e4',W='#ffffff';
const f=n=>+n.toFixed(2),CX=158,CY=50;
const arc=(r,a,b)=>{const p=t=>[CX+r*Math.cos(t*Math.PI/180),CY+r*Math.sin(t*Math.PI/180)].map(f).join(' ');return`M${p(a)}A${r} ${r} 0 ${b-a>180?1:0} 1 ${p(b)}`};
const letters='M0 0L38 100L76 0M262 -40V72A28 28 0 0 0 290 100M336 -40V72A28 28 0 0 0 364 100H368M240 0H368M410 -62V72A28 28 0 0 0 438 100M462 0L500 100M538 0L484 142';
const eFull=[arc(55,42,152),arc(55,168,292),arc(55,308,360),'M213 50H127',arc(43,42,120),arc(43,140,250),arc(43,270,342),arc(31,45,160),arc(31,200,332),arc(19,38,142),arc(19,218,338)].join('');
const eSmall=[arc(53.5,42,196),arc(53.5,222,360),'M211.5 50H127',arc(31,48,150),arc(31,207,328)].join('');
const VB='-12 -74 562 230';
const svg=(vb,b,a='')=>`<svg xmlns="http://www.w3.org/2000/svg" viewBox="${vb}" ${a}fill="none" stroke-linecap="round" stroke-linejoin="round" role="img" aria-label="Vettly">${b}</svg>\n`;
const p=(d,c,w)=>`<path d="${d}" stroke="${c}" stroke-width="${w}"/>`;
const word=(c,e,small)=>svg(VB,p(letters,c,20)+(small?p(eSmall,e,11):p(eFull,e,8)));
const mk=(k,r,t)=>p(k.d,r,k.w)+p(tickD,t,k.tw);
// mark centred in a square, h = share of the square the mark fills
const sq=(n,h,k,r,t,bg,rx=0)=>{const s=n*h/124;return svg(`0 0 ${n} ${n}`,(bg?`<rect width="${n}" height="${n}" rx="${rx}" fill="${bg}"/>`:'')+`<g transform="translate(${f((n-120*s)/2)} ${f((n-124*s)/2)}) scale(${f(s*1e2)/1e2})">${mk(k,r,t)}</g>`)};
module.exports={letters,eFull,eSmall,VB,SMALL,FULL,tickD};
if(require.main===module)(async()=>{
 const png=(s,file,w,h,flat)=>{let i=sharp(Buffer.from(s),{density:400}).resize(w,h);if(flat)i=i.flatten({background:flat});return i.png({compressionLevel:9}).toFile(file)};
 const ic=path.join(FE,'public/icons/'),as=path.join(MO,'assets/'),lg=path.join(__dirname,'logo/');fs.mkdirSync(lg,{recursive:true});
 fs.writeFileSync(ic+'icon.svg',sq(512,.7,SMALL,L,W,T,112));fs.writeFileSync(ic+'icon-maskable.svg',sq(512,.58,FULL,L,W,T));
 const files={'vettly-logo':word(K,T),'vettly-logo-on-teal':word(W,L),'vettly-logo-one-colour':word(K,K),'vettly-logo-white':word(W,W),'vettly-logo-small':word(K,T,1),'vettly-mark':sq(512,.94,FULL,T,K),'vettly-app-icon':sq(1024,.7,FULL,L,W,T)};
 for(const k in files)fs.writeFileSync(lg+k+'.svg',files[k]);
 await Promise.all([
  png(sq(512,.7,FULL,L,W,T,112),ic+'icon-192.png',192,192),png(sq(512,.58,FULL,L,W,T),ic+'icon-512.png',512,512),
  png(files['vettly-app-icon'],as+'icon.png',1024,1024,T),png(sq(512,.5,FULL,L,W),as+'android-icon-foreground.png',512,512),
  sharp({create:{width:512,height:512,channels:3,background:T}}).png().toFile(as+'android-icon-background.png'),
  png(sq(432,.5,FULL,W,W),as+'android-icon-monochrome.png',432,432),png(sq(48,.76,SMALL,L,W,T,11),as+'favicon.png',48,48),
  png(sq(1024,.62,FULL,T,K),as+'splash-icon.png',1024,1024),png(sq(1024,.62,FULL,L,W),as+'splash-icon-dark.png',1024,1024),
  png(word(K,T),as+'logo-light.png',1124,460),png(word(W,'#2dd4bf'),as+'logo-dark.png',1124,460),
  ...Object.keys(files).map(k=>/icon|mark/.test(k)?png(files[k],lg+k+'.png',1024,1024):png(files[k],lg+k+'.png',2248,920))]);
})().catch(e=>{console.error(e);process.exit(1)});

// 01-Logo and 02-Icons-and-social.   node brand/design-pack/logos.js
const fs=require('fs'),path=require('path'),G=require('./geometry.js'),{C,V}=require('./style.js');
const sharp=require(path.join(__dirname,'../../vettly-frontend/node_modules/sharp'));
const OUT=path.join(__dirname,'../Vettly-Design-Pack'),f=n=>+n.toFixed(3);
const group=l=>{const m={};for(const[k,o]of l.p)(m[k]??=[]).push(...o);return m};
const inner=(l,v)=>Object.entries(group(l)).map(([k,o])=>`<path fill="${C[v[k]][0]}" d="${G.toD(o)}"/>`).join('');
const svg=(l,v,at='')=>`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${l.box.join(' ')}"${at}><title>Vettly</title>${inner(l,v)}</svg>`;
function pdf(l,v,cmyk){const W=l.box[0]>=500||l.box[0]>300?425.2:226.8,s=W/l.box[0],H=f(l.box[1]*s);
 let c='';
 for(const[k,o]of Object.entries(group(l))){const[h,q]=C[v[k]];c+=cmyk?q.map(x=>x/100).join(' ')+' k\n':[1,3,5].map(i=>f(parseInt(h.substr(i,2),16)/255)).join(' ')+' rg\n';
  c+=o.map(([t,...n])=>n.map((v,i)=>f(i%2?H-v*s:v*s)).join(' ')+' '+({M:'m',L:'l',C:'c',Z:'h'})[t]).join('\n')+'\nf\n'}
 const ob=['<</Type/Catalog/Pages 2 0 R>>','<</Type/Pages/Kids[3 0 R]/Count 1>>',`<</Type/Page/Parent 2 0 R/MediaBox[0 0 ${W} ${H}]/Resources<<>>/Contents 4 0 R>>`,`<</Length ${c.length}>>\nstream\n${c}\nendstream`,'<</Title(Vettly logo)>>'];
 let s0='%PDF-1.4\n',x=[];ob.forEach((b,i)=>{x.push(s0.length);s0+=`${i+1} 0 obj\n${b}\nendobj\n`});const p=s0.length;
 return s0+`xref\n0 ${ob.length+1}\n0000000000 65535 f \n${x.map(n=>String(n).padStart(10,'0')+' 00000 n \n').join('')}trailer\n<</Size ${ob.length+1}/Root 1 0 R/Info 5 0 R>>\nstartxref\n${p}\n%%EOF\n`}
const place=(l,v,x,y,w,op=1)=>{const s=w/l.box[0];return`<g transform="translate(${f(x)} ${f(y)}) scale(${f(s)})" opacity="${op}">${inner(l,v)}</g>`};
const board=(w,h,bg,b,rx=0)=>`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${w} ${h}"><rect width="${w}" height="${h}" rx="${rx}" fill="${bg}"/>${b}</svg>`;
const mix={a:'teal2',b:'teal2'};C.teal2=['#0B635C',[92,40,62,32]];C.ink2=['#1B2540',[85,72,45,45]];
module.exports={G,C,V,svg,inner,place,board,OUT,L:G.layouts,mix,ink2:{a:'ink2',b:'ink2'}};
if(require.main===module)(async()=>{
 const w=(p,d)=>{p=path.join(OUT,p);fs.mkdirSync(path.dirname(p),{recursive:true});fs.writeFileSync(p,d)};
 const only=(process.argv.find(a=>a.startsWith('--only='))||'').slice(7).split(',').filter(Boolean);
 for(const v in V)if(!only.length||only.includes(v))for(const n in G.layouts){const l=G.layouts[n],b=`vettly-${n}-${v}`;
  const s=svg(l,V[v]);w(`01-Logo/SVG/${v}/${b}.svg`,s);
  w(`01-Logo/PDF-print-CMYK/${v}/${b}-cmyk.pdf`,pdf(l,V[v],1));w(`01-Logo/PDF-screen-RGB/${v}/${b}-rgb.pdf`,pdf(l,V[v],0));
  if(!process.argv.includes('--no-png'))await Promise.all([300,600,1200,2400].map(async px=>w(`01-Logo/PNG/${v}/${b}-${px}px.png`,await sharp(Buffer.from(svg(l,V[v],` width="${px}" height="${Math.round(px*l.box[1]/l.box[0])}"`))).png({compressionLevel:9}).toBuffer())))}
 const M=G.layouts.mark,on={a:'mint',b:'white'};
 const ico=(n,bg,v,k,l=M)=>board(n,n,bg,place(l,v,n*(1-k)/2,n*(1-k)/2,n*k));
 const png=(s,W,H,flat=1)=>{let i=sharp(Buffer.from(s.replace('<svg ',`<svg width="${W}" height="${H}" `)));if(flat)i=i.removeAlpha();return i.png({compressionLevel:9}).toBuffer()};
 const T=C.teal[0],D='02-Icons-and-social/';
 const app=ico(512,T,on,.7);
 w(D+'app-icon-192.png',await png(app,192,192));w(D+'app-icon-512.png',await png(app,512,512));w(D+'apple-touch-icon-180.png',await png(app,180,180));
 const fav=board(48,48,T,place(G.markSmall,on,4.5,4.5,39),10);w(D+'favicon.svg',fav);
 const im=[];for(const n of[16,32,48])im.push([n,await png(fav,n,n,0)]);
 const hd=Buffer.alloc(6+16*im.length);hd.writeUInt16LE(1,2);hd.writeUInt16LE(im.length,4);let off=hd.length;
 im.forEach(([n,b],i)=>{const p=6+16*i;hd[p]=n;hd[p+1]=n;hd.writeUInt16LE(1,p+4);hd.writeUInt16LE(32,p+6);hd.writeUInt32LE(b.length,p+8);hd.writeUInt32LE(off,p+12);off+=b.length});
 w(D+'favicon.ico',Buffer.concat([hd,...im.map(x=>x[1])]));
 w(D+'vettly-avatar-dark-1024.png',await png(ico(1024,C.ink[0],V.reversed,.6),1024,1024));
 w(D+'vettly-avatar-light-1024.png',await png(ico(1024,'#FFFFFF',V['full-colour'],.6),1024,1024));
 const wd=G.layouts.wordmark;
 w(D+'linkedin-company-banner-1128x191.png',await png(board(1128,191,C.ink[0],place(M,module.exports.ink2,830,-190,560)+place(wd,V.reversed,560,45,250)),1128,191));
 w(D+'website-share-image-1200x630.png',await png(board(1200,630,T,place(M,mix,640,-90,860)+place(wd,on,90,200,560)),1200,630));
 console.log('done');
})().catch(e=>{console.error(e);process.exit(1)});

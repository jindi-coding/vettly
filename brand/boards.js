const fs=require('fs');const {mark,icon,SMALL,wrap,FULL,g}=require('./mark.js');const L=require('./build-logo.js');
const word=(c,style,label='Vettly',e=null)=>wrap(L.VB,`<path d="${L.letters}" stroke="${c}" stroke-width="20"></path><path d="${e?L.eFull:L.eSmall}" stroke="${e||(c==='#FFFFFF'?'#99F6E4':'#0F766E')}" stroke-width="${e?8:11}"></path>`,style,label);
const lockup=(rc,tc,wc,style,label='Vettly')=>word(wc,style,label,rc);
const B='#0F766E',S='#99F6E4',V='#0F172A',I='#0F172A',O='#FFFFFF',P='#F1F7F6',M='#475569';
const F="font-family: Figtree, 'Segoe UI', sans-serif",H="font-family: Gabarito, 'Trebuchet MS', sans-serif; font-weight: 600; line-height: 1.05; letter-spacing: -0.01em";
const boards={};
function board(file,title,w,h,x,y,bg,ink,body,pad=80){boards[file]={title,w,h,x,y,html:`<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<title>${title}</title>
<script src="./support.js"></script>
</head>
<body>
<x-dc>
<helmet>
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Figtree:wght@400;500;600;700&amp;family=Gabarito:wght@500;600;700&amp;display=swap">
<style>
body{margin:0}
a{color:${B}}a:hover{color:${I}}
</style>
</helmet>
<div style="position: relative; overflow: hidden; width: ${w}px; height: ${h}px; box-sizing: border-box; padding: ${pad}px; background: ${bg}; color: ${ink}; ${F}; font-size: ${w>1400?24:20}px; line-height: 1.45">
${body}
</div>
</x-dc>
<script type="text/x-dc" data-dc-script data-props='{"$preview":{"width":${w},"height":${h}}}'>
class Component extends DCLogic {
renderVals() { return {}; }
}
</script>
</body>
</html>
`}}
const h1=(t,s=64,x='')=>`<h1 style="margin: 0; ${H}; font-size: ${s}px; ${x}">${t}</h1>`;
const h2=(t,s=28,x='')=>`<h2 style="margin: 0; ${H}; font-size: ${s}px; line-height: 1.2; ${x}">${t}</h2>`;
const p=(t,x='')=>`<p style="margin: 0; text-wrap: pretty; ${x}">${t}</p>`;
const abs=(s,c)=>`<div style="position: absolute; ${s}">${c}</div>`;
const W=1600,Ht=900,GX=1680,GY=1020;

board('Main.dc.html','Cover',W,Ht,0,0,B,O,
 abs('right: -250px; top: -140px',mark(S,O,'display: block; width: 1130px'))+
 `<div style="position: relative; height: 100%; width: 600px; display: flex; flex-direction: column; justify-content: space-between">
${word(O,'display: block; width: 300px')}
<div style="display: flex; flex-direction: column; gap: 24px">
${h1('Every person leaves a print. We check it’s true.',74)}
${p('The Vettly brand pack: logo, colour, type, trust seals and how they look in use.','font-size: 24px; max-width: 520px; color: #D9F7F1')}
</div></div>`);

const cell=(bg,c)=>`<div style="background: ${bg}; display: flex; align-items: center; justify-content: center; border-radius: 20px; height: 310px">${c}</div>`;
board('Logo.dc.html','Logo',W,Ht,GX,0,O,I,
`<div style="display: flex; flex-direction: column; justify-content: space-between; height: 100%">
<div style="display: grid; grid-template-columns: 480px minmax(0, 1fr); gap: 80px; align-items: center">
<div style="display: flex; flex-direction: column; gap: 20px">${h1('A fingerprint in the middle of the name')}
${p('The logo is the word, with a print for its “e”. The app icon closes the same print around the word’s own v.',`color: ${M}`)}</div>
${lockup(B,V,I,'display: block; width: 100%')}
</div>
<div style="display: grid; grid-template-columns: repeat(4, minmax(0, 1fr)); gap: 24px">
${cell(B,lockup(S,V,O,'width: 76%'))}${cell(S,mark(B,V,'height: 72%','Vettly mark'))}${cell(I,lockup(O,O,O,'width: 76%','Vettly, one colour'))}${cell(P,icon(B,S,O,'width: 150px'))}
</div></div>`);

const box=(c,t,d)=>`<div style="display: flex; flex-direction: column; gap: 16px"><div style="height: 270px; background: ${P}; border-radius: 20px; display: flex; align-items: center; justify-content: center; gap: 36px">${c}</div>${h2(t)}${p(d,`color: ${M}; font-size: 21px`)}</div>`;
const no=(c,t)=>`<div style="display: flex; align-items: center; gap: 20px"><div style="flex: none; width: 132px; height: 112px; background: ${P}; border-radius: 16px; display: flex; align-items: center; justify-content: center; overflow: hidden">${c}</div>${p(t,'font-size: 21px; font-weight: 500')}</div>`;
board('Logo-rules.dc.html','Using the logo',W,Ht,GX*2,0,O,I,
`<div style="display: flex; flex-direction: column; justify-content: space-between; height: 100%">
${h1('Give the print room, and keep it whole')}
<div style="display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 40px">
${box(`<div style="border: 2px dashed ${B}; padding: 45px">${lockup(B,V,I,'display: block; width: 280px')}</div>`,'Clear space','Leave at least the width of the “v” on every side.')}
${box(mark(B,V,'height: 150px','Full mark')+mark(B,V,'height: 48px','Small mark at 48 pixels',SMALL)+mark(B,V,'height: 32px','Small mark at 32 pixels',SMALL)+mark(B,V,'height: 16px','Small mark at 16 pixels',SMALL),'Small sizes','At 48px and under, switch to the two-ridge mark so it stays sharp.')}
${box(mark(B,'none','height: 150px','Ridges')+mark('none',V,'height: 150px','The v'),'Two parts, one job each','Ridges can crop and scale as pattern. The v is never cropped.')}
</div>
<div style="display: grid; grid-template-columns: repeat(4, minmax(0, 1fr)); gap: 32px">
${no(mark(V,S,'height: 84px'),'Don’t swap the colours')}${no(mark(B,V,'height: 84px; transform: rotate(35deg)'),'Don’t rotate it')}${no(mark(B,V,'height: 62px; width: 118px" preserveAspectRatio="none'),'Don’t stretch it')}${no(mark(B,'none','height: 84px'),'Don’t remove the v')}
</div></div>`);

const sw=(bg,c,n,hex,rgb,use,fl)=>`<div style="flex: ${fl} 1 0; background: ${bg}; color: ${c}; padding: 40px 32px; box-sizing: border-box; display: flex; flex-direction: column; justify-content: space-between"><div style="display: flex; flex-direction: column; gap: 8px">${h2(n,fl>3?56:32)}${p(use,'font-size: 21px; max-width: 340px')}</div><div style="font-size: 20px; line-height: 1.5; font-weight: 600">${hex}<br>${rgb}</div></div>`;
board('Colour.dc.html','Colour',W,Ht,0,GY,O,I,
`<div style="display: flex; flex-direction: column; height: 100%">
<div style="padding: 72px 80px 56px; display: grid; grid-template-columns: minmax(0, 1fr) 560px; gap: 80px; align-items: end">${h1('Teal leads, mint prints')}${p('The teal your app already uses, with mint for the print on dark grounds. Use them roughly in the proportions shown.',`color: ${M}`)}</div>
<div style="flex: 1; display: flex">
${sw(B,O,'Vettly teal','#0F766E','RGB 15 118 110','The lead colour. App icon, buttons, links and the print on white.',5)}
${sw(S,I,'Mint','#99F6E4','RGB 153 246 228','The print on teal or ink. Too light for text on white.',3)}
${sw(O,I,'White','#FFFFFF','RGB 255 255 255','Pages, app screens and letters on teal.',2.6)}
${sw(I,O,'Ink','#0F172A','RGB 15 23 42','Letters, text and one-colour print.',2.6)}
</div></div>`,0);

board('Type.dc.html','Type',W,Ht,GX,GY,S,I,
`<div style="display: grid; grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); gap: 80px; height: 100%">
<div style="display: flex; flex-direction: column; justify-content: space-between">
<div style="${H}; font-size: 420px; line-height: 0.8; color: ${B}; padding-top: 30px" aria-hidden="true">Aa</div>
<div style="display: flex; flex-direction: column; gap: 12px">${h2('Gabarito for headlines',40)}${p('SemiBold, tight and in sentence case. Its round shapes echo the wordmark. Free from Google Fonts.','max-width: 520px')}</div></div>
<div style="display: flex; flex-direction: column; justify-content: space-between">
<div style="display: flex; flex-direction: column; gap: 28px">
${h1('Hire the person you met',84)}
${h2('Checks finished, results ready',40)}
${p('Vettly confirms who a worker is and whether their papers hold up, then shows you the result in plain words.','font-size: 28px; line-height: 1.4')}
${p('Labels, captions and form fields use Figtree Medium at 16px or larger.','font-size: 21px; font-weight: 500')}
</div>
<div style="display: flex; flex-direction: column; gap: 12px">${h2('<span style="font-family: Figtree, sans-serif; font-weight: 700">Figtree for everything else</span>',40)}${p('Regular for reading, Medium for labels, Bold for figures. Also free from Google Fonts.','max-width: 520px')}</div></div></div>`);

// seals: states differ by how complete the print is, not by colour alone
const ridge=(c)=>`<path d="${FULL.d}" stroke="${c}" stroke-width="5.6"></path>`;
const sealV=wrap('0 0 120 124',g(FULL,B,V),'height: 210px','Verified');
const sealP=wrap('0 0 120 124',`<defs><clipPath id="half"><rect x="0" y="66" width="120" height="60"></rect></clipPath></defs>${ridge('#B5D6D2')}<g clip-path="url(#half)">${ridge(B)}</g>`,'height: 210px','In progress');
const sealR=wrap('0 0 120 124',ridge('#B5D6D2')+`<circle cx="60" cy="62" r="25" fill="${O}"></circle><path d="M60 50V64M60 75V75.1" stroke="${I}" stroke-width="9.5"></path>`,'height: 210px','Needs review');
const st=(s,t,d)=>`<div style="display: flex; flex-direction: column; gap: 18px">${s.replace('style="','style="align-self: flex-start; ')}${h2(t,34)}${p(d,`color: ${M}`)}</div>`;
const ch=(t,ic,bg,c)=>`<div style="display: flex; align-items: center; gap: 10px; background: ${bg}; color: ${c}; border-radius: 999px; padding: 10px 22px 10px 14px; font-weight: 600; font-size: 20px">${ic}${t}</div>`;
board('Seals.dc.html','Trust seals',W,Ht,GX*2,GY,O,I,
`<div style="display: flex; flex-direction: column; justify-content: space-between; height: 100%">
<div style="display: grid; grid-template-columns: minmax(0, 1fr) 560px; gap: 80px; align-items: end">${h1('The print fills in as the checks finish')}${p('Three seals show where a worker stands. Each has its own shape and label, so nobody has to rely on colour.',`color: ${M}`)}</div>
<div style="display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 60px">
${st(sealV,'Verified','Every requested check is complete and matched. The only state that earns the v.')}
${st(sealP,'In progress','Ridges ink in from the bottom as each check comes back.')}
${st(sealR,'Needs review','Something didn’t match or is missing. A person should look before deciding.')}
</div>
<div style="display: flex; align-items: center; gap: 24px; border-top: 2px solid ${I}; padding-top: 32px">${p('In lists','font-weight: 600; margin-right: 16px')}
${ch('Verified',mark(S,O,'height: 28px','',SMALL),B,O)}${ch('In progress',mark(B,'none','height: 28px','',SMALL),'#DDF0ED',I)}${ch('Needs review',wrap('0 0 24 24',`<path d="M12 5V13M12 19V19.1" stroke="${I}" stroke-width="3.6"></path>`,'height: 28px'),S,I)}
</div></div>`);

// phones
const btn=(t,bg,c)=>`<button type="button" style="width: 100%; min-height: 56px; border: 0; border-radius: 16px; background: ${bg}; color: ${c}; font: 600 18px Figtree, 'Segoe UI', sans-serif; cursor: pointer">${t}</button>`;
const PY=GY*2,px=i=>i*470;
board('App-confirm.dc.html','App concept: confirm it’s you',390,844,px(0),PY,B,O,
`<div style="height: 100%; display: flex; flex-direction: column; justify-content: space-between">
${word(O,'width: 104px; align-self: center')}
${mark(S,'none','width: 270px; align-self: center')}
<div style="display: flex; flex-direction: column; gap: 14px">${h1('Confirm it’s you',38)}
${p('Use your phone’s fingerprint to open your check. Your print stays on this phone. Vettly never sees it.','font-size: 17px; color: #D9F7F1')}
<div style="display: flex; flex-direction: column; gap: 6px; padding-top: 10px">${btn('Use fingerprint',S,I)}${btn('Use PIN instead','transparent',O)}</div></div></div>`,28);
const row=(t,d,s)=>`<div style="display: flex; align-items: center; gap: 14px; padding: 13px 0; border-top: 1px solid #D5E5E2">${s?mark(B,V,'flex: none; width: 34px','Verified',SMALL):wrap('0 0 120 124',`<path d="${SMALL.d}" stroke="#8DBDB7" stroke-width="9"></path>`,'flex: none; width: 34px','In progress')}<div><div style="font-weight: 600; font-size: 17px; line-height: 1.3">${t}</div><div style="font-size: 15px; line-height: 1.4; color: ${M}">${d}</div></div></div>`;
board('App-progress.dc.html','App concept: worker progress',390,844,px(1),PY,O,I,
`<div style="height: 100%; display: flex; flex-direction: column; justify-content: space-between">
<div style="margin: -28px -28px 0; padding: 32px 28px 26px; background: ${S}; display: flex; align-items: center; gap: 20px">${sealP.replace('height: 210px','flex: none; height: 112px').replace(/half/g,'half2')}<div>${h1('Two of four checks done',30)}</div></div>
<div>${row('Identity','ID document matched',1)}${row('Address','Confirmed',1)}${row('Driving licence','Being checked',0)}${row('Certificates','Being checked',0)}</div>
<div style="display: flex; flex-direction: column; gap: 14px">${p('We’ll message you when something changes. You can withdraw consent at any time.',`font-size: 16px; color: ${M}`)}${btn('See who can view this',B,O)}</div></div>`,28);
board('App-result.dc.html','App concept: employer result',390,844,px(2),PY,O,I,
`<div style="height: 100%; display: flex; flex-direction: column; justify-content: space-between">
<div style="position: relative; overflow: hidden; margin: -28px -28px 0; padding: 32px 28px 28px; background: ${B}; color: ${O}">${abs('right: -34px; top: -22px',mark(S,O,'display: block; width: 190px','Verified'))}<div style="position: relative; width: 190px; display: flex; flex-direction: column; gap: 8px">${h1('Naledi Mokoena',34)}${p('Truck driver','font-size: 16px; color: #D9F7F1')}${p('Verified','font-weight: 700; font-size: 18px; padding-top: 22px')}</div></div>
<div>${row('Identity','ID document matched',1)}${row('Address','Confirmed',1)}${row('Driving licence','Confirmed',1)}${row('Certificates','Confirmed',1)}</div>
<div style="display: flex; flex-direction: column; gap: 12px">${btn('Open full report',B,O)}${p('Sample worker',`font-size: 14px; color: ${M}; text-align: center`)}</div></div>`,28);

// applications
board('Card-front.dc.html','Business card, front',700,400,1490,PY,B,O,
 abs('right: -110px; top: -70px',mark(S,O,'display: block; width: 520px'))+abs('left: 48px; bottom: 40px',word(O,'display: block; width: 200px')),48);
board('Card-back.dc.html','Business card, back',700,400,1490,PY+444,S,I,
`<div style="height: 100%; display: flex; flex-direction: column; justify-content: space-between">${lockup(B,V,I,'width: 190px')}<div>${h1('[Your name]',40)}${p('[Job title]','font-size: 20px')}</div>${p('[Phone] &nbsp; [Email] &nbsp; [Website]','font-size: 18px; font-weight: 500')}</div>`,48);
board('Badge.dc.html','Verified badge',560,844,2270,PY,O,I,
`<div style="height: 100%; display: flex; flex-direction: column"><div style="position: relative; overflow: hidden; height: 500px; background: ${B}">${abs('left: 50%; top: 64px; transform: translateX(-50%)',mark(S,O,'display: block; width: 370px','Verified'))}</div><div style="flex: 1; padding: 36px 44px; box-sizing: border-box; display: flex; flex-direction: column; justify-content: space-between"><div>${h1('Vetted by Vettly',52)}${p('[Worker name]','font-size: 22px; padding-top: 8px')}</div><div style="display: flex; justify-content: space-between; align-items: end; gap: 20px">${p('Checked [date]<br>Reference [number]',`font-size: 18px; color: ${M}`)}${word(I,'flex: none; width: 128px')}</div></div></div>`,0);
board('Social.dc.html','Social post',844,844,2910,PY,S,I,
 abs('left: 72px; top: 316px',mark(B,V,'display: block; width: 700px'))+`<div style="position: relative; display: flex; justify-content: space-between; align-items: start; gap: 40px">${h1('A CV tells you.<br>A check shows you.',62)}${word(I,'flex: none; width: 150px')}</div>`,56);
board('Pattern.dc.html','Ridge pattern',1166,844,3834,PY,B,O,
 abs('left: -420px; top: -560px',mark('#1C8379','none','display: block; width: 1900px'))+abs('left: 72px; bottom: 64px',`<div style="width: 560px; display: flex; flex-direction: column; gap: 16px">${h1('Ridges, cropped large',56)}${p('Tone-on-tone background for slides, email headers and walls. Leave the v out when it’s only texture.','font-size: 22px')}</div>`),72);

const idx={v:3,createdOnFiles:{v:1,at:new Date().toISOString()},title:'Vettly brand pack',launch:{view:'canvas'},pages:[],boards:{},order:Object.keys(boards),notes:{},designSystems:[]};
let prev='<meta charset="utf-8"><body style="margin:0;background:#ddd"><link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Figtree:wght@400;500;600;700&family=Gabarito:wght@500;600;700&display=swap"><div style="position:relative">';
for(const k in boards){const {title,w,h,x,y,html}=boards[k];idx.boards[k]={x,y,w,h,title};fs.writeFileSync(__dirname+'/project/'+k,html);
 prev+=`<div style="position:absolute;left:${x}px;top:${y}px">${html.split('</helmet>')[1].split('</x-dc>')[0]}</div>`}
fs.writeFileSync(__dirname+'/project/canvas.json',JSON.stringify(idx,null,1));fs.writeFileSync(__dirname+'/preview.html',prev+'</div>');

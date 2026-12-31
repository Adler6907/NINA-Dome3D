from PIL import Image, ImageDraw, ImageFont
import math, pathlib
root=pathlib.Path(__file__).resolve().parents[1]
res=root/'Dome3D/Resources'
S=2; C=512
font='/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'; bold='/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'
for hemi in 'NS':
 im=Image.new('RGBA',(1024*S,1024*S)); d=ImageDraw.Draw(im)
 def p(a,r):
  a=math.radians(a); return (round((C+r*math.sin(a))*S),round((C-r*math.cos(a))*S))
 def ring(r,col,w): d.ellipse(((C-r)*S,(C-r)*S,(C+r)*S,(C+r)*S),outline=col,width=w*S)
 ring(362,(145,145,145,230),3); ring(307,(130,130,130,180),2)
 for a in range(0,360,5):
  major=a%15==0; d.line([p(a,350),p(a,320 if major else 337)],fill=(175,175,175,235) if major else (130,130,130,190),width=(4 if major else 2)*S)
 for a in range(0,360,45):
  main=a%90==0; r=285 if main else 190; w=37 if main else 20
  tip=p(a,r); base=p(a,52); l=p(a-90,w); rr=p(a+90,w)
  d.polygon([tip,l,base],fill=(190,190,190,235) if main else (145,145,145,215)); d.polygon([tip,base,rr],fill=(100,100,100,235))
 ring(45,(175,175,175,240),4); ring(17,(150,150,150,230),3)
 labels=['N','NE','E','SE','S','SW','W','NW'] if hemi=='N' else ['S','SW','W','NW','N','NE','E','SE']
 for i,label in enumerate(labels):
  main=i%2==0; d.text(p(i*45,440),label,font=ImageFont.truetype(bold if main else font,(88 if main else 49)*S),fill=(190,190,190,255),anchor='mm')
 im.resize((1024,1024),Image.Resampling.LANCZOS).save(res/f'Compass{hemi}.png')

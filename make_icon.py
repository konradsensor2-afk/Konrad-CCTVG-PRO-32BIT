from PIL import Image, ImageDraw
import math
im=Image.new("RGBA",(256,256),(0,0,0,0))
d=ImageDraw.Draw(im)
green="#39ff14"
d.rounded_rectangle((12,18,244,181),radius=22,fill="#07190a",outline=green,width=14)
d.rectangle((112,180,144,220),fill=green)
d.rounded_rectangle((72,217,184,235),radius=7,fill=green)
cx,cy=128,99
pts=[]
for i in range(32):
    a=2*math.pi*i/32
    r=57 if i%4 in (1,2) else 44
    pts.append((cx+r*math.cos(a),cy+r*math.sin(a)))
d.polygon(pts,fill=green)
d.ellipse((108,79,148,119),fill="#07190a")
im.save("manager.ico",sizes=[(16,16),(32,32),(48,48),(64,64),(128,128),(256,256)])

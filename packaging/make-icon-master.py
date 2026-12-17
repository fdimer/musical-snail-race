# Draws icon-master.png (2048 x 2048, transparent): the game's pixel snail, its
# shell full of power. The sprite is copied from SNAIL and SPIRAL in index.html.
from PIL import Image, ImageDraw
SNAIL=['.............o..o.','....oooo....obooo','..oossssoo..obobo','..ossssssso.obobo','.ossssssssoobbbbo','.ossssssssobbbobo','.ossssssssobbbbbo','.ossssssssobbbbo.','..ossssssoobbbo..','.oboossoobbbbbo..','obbbbbbbbbbbbo...','ooooooooooooo....']
SPIRAL=[(4,3),(5,3),(6,3),(7,4),(7,5),(7,6),(6,7),(5,7),(4,6),(4,5),(5,5)]
COL={'o':'#2a0d0b','b':'#ffdfae','s':'#f0e05a'}
P=100;w=18*P;h=12*P;img=Image.new('RGBA',(2048,2048),(0,0,0,0));d=ImageDraw.Draw(img)
x0=(2048-w)//2;y0=(2048-h)//2+60
def px(i,j,c):d.rectangle([x0+i*P,y0+j*P,x0+(i+1)*P-1,y0+(j+1)*P-1],fill=c)
for j,r in enumerate(SNAIL):
  for i,c in enumerate(r):
    if c!='.':px(i,j,COL[c])
for i,j in SPIRAL:px(i,j,COL['o'])
img.save('icon-master.png')

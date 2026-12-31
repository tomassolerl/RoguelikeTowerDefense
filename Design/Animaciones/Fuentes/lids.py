# Dibuja los ojos cerrados de cada gato, para parpadear y dormir, los que miran arriba y a un lado cuando un jefe lo
# distrae, y la nube de lo que piensa entonces: python3 lids.py. Los ojos van encima del dibujo del gato.
# El color del párpado sale del pelo que rodea el ojo. Necesita Pillow.
import os
from PIL import Image, ImageDraw
SPRITES = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/KingOfTheStreet/Resources/Sprites')
INK, S = (43, 29, 27, 255), 4
# Centro de cada ojo, medio ancho y medio alto, en píxeles del dibujo de 256.
EYES = {
    'basic_cat': ([(97.5, 93.5), (157.5, 93.5)], 20.5, 24.5),
    'stone_cat': ([(97.5, 93.5), (157.5, 93.5)], 20.5, 24.5),
    'sick_cat': ([(97.5, 90), (158.5, 90)], 24, 25),
    'float_cat': ([(97.5, 92), (158.5, 92)], 23, 25),
    'bowling_cat': ([(98, 94), (158, 94)], 20.5, 24.5),
    'music_cat': ([(98, 94), (158, 94)], 20.5, 24.5),
    'surf_cat': ([(103, 95), (152.5, 95)], 17.5, 20.5),
    'kite_cat': ([(111, 157), (145, 157)], 11.5, 14),
    'ufo_cat': ([(107.5, 106), (148.5, 106)], 14.5, 17.5),
}
def gaze(cat, eyes, rx, ry, name):
    im = Image.new('RGBA', (256 * S, 256 * S), INK[:3] + (0,)); d = ImageDraw.Draw(im)
    def oval(x, y, a, b, color): d.ellipse([(x - a) * S, (y - b) * S, (x + a) * S, (y + b) * S], fill=color)
    for x, y in eyes:
        w, h = rx * .76, ry * .8
        oval(x, y, rx, ry, INK)
        oval(x, y, w, h, (255, 255, 255, 255))
        px, py, r = x + w * .36, y - h * .32, w * .62
        oval(px, py, r, r * 1.05, INK)
        oval(px - r * .35, py - r * .4, r * .34, r * .34, (255, 255, 255, 255))
        if cat == 'sick_cat':
            # Sigue con los ojos a medio cerrar, algo más abiertos.
            lid = Image.new('L', im.size, 0); ImageDraw.Draw(lid).ellipse([(x - w) * S, (y - h) * S, (x + w) * S, (y + h) * S], fill=255)
            ImageDraw.Draw(lid).rectangle([0, int((y - h * .45) * S), 256 * S, 256 * S], fill=0)
            im.paste(Image.open(os.path.join(SPRITES, cat + '.png')).convert('RGBA').getpixel((int(x), int(y - h * .7))), (0, 0), lid)
            d.line([(x - w * .9) * S, (y - h * .45) * S, (x + w * .9) * S, (y - h * .45) * S], fill=INK, width=int(4 * S))
    im.resize((256, 256), Image.LANCZOS).save(os.path.join(SPRITES, name + '.png'))
def cloud(name):
    im = Image.new('RGBA', (256 * S, 256 * S), INK[:3] + (0,)); d = ImageDraw.Draw(im)
    puffs = [(128, 104, 78, 62), (66, 108, 46, 42), (190, 108, 46, 42), (92, 62, 46, 40), (160, 58, 50, 42), (92, 152, 44, 36), (160, 154, 48, 36), (62, 210, 17, 15), (34, 238, 10, 9)]
    for grow, color in ((0, INK), (-8, (255, 255, 255, 255))):
        for x, y, a, b in puffs:
            a, b = a + (grow if a > 12 else -5 if grow else 0), b + (grow if b > 12 else -5 if grow else 0)
            d.ellipse([(x - a) * S, (y - b) * S, (x + a) * S, (y + b) * S], fill=color)
    im.resize((256, 256), Image.LANCZOS).save(os.path.join(SPRITES, name + '.png'))
def draw(cat, eyes, rx, ry, name):
    fur = Image.open(os.path.join(SPRITES, cat + '.png')).convert('RGBA')
    im = Image.new('RGBA', (256 * S, 256 * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for x, y in eyes:
        side = -1 if x < 128 else 1
        color = fur.getpixel((int(x + side * (rx + 5)), int(y - 4)))
        color = tuple(color[:3]) + (255,)
        d.ellipse([(x - rx - 1.5) * S, (y - ry - 1.5) * S, (x + rx + 1.5) * S, (y + ry + 1.5) * S], fill=color)
        w, h, t = rx * .68, ry * .42, max(3.5, rx * .27)
        d.arc([(x - w) * S, (y + 4 - h) * S, (x + w) * S, (y + 4 + h) * S], 12, 168, fill=INK, width=int(t * S))
    im = im.resize((256, 256), Image.LANCZOS)
    # Lo transparente también lleva el color del pelo, para que el borde no se vea oscuro.
    px, colors = im.load(), [tuple(fur.getpixel((int(x + (-1 if x < 128 else 1) * (rx + 5)), int(y - 4)))[:3]) for x, y in eyes]
    for j in range(256):
        for i in range(256):
            if px[i, j][3] < 250:
                near = min(range(len(eyes)), key=lambda k: abs(eyes[k][0] - i))
                px[i, j] = colors[near] + (px[i, j][3],)
    im.save(os.path.join(SPRITES, name + '.png'))
for cat, (eyes, rx, ry) in EYES.items():
    draw(cat, eyes, rx, ry, cat + '_lids')
    gaze(cat, eyes, rx, ry, cat + '_gaze')
draw('stone_cat', EYES['stone_cat'][0][:1], 20.5, 24.5, 'stone_cat_lid_left')
draw('float_cat', EYES['float_cat'][0][1:], 23, 25, 'float_cat_lid_right')
gaze('stone_cat', EYES['stone_cat'][0][:1], 20.5, 24.5, 'stone_cat_gaze_left')
gaze('float_cat', EYES['float_cat'][0][1:], 23, 25, 'float_cat_gaze_right')
cloud('thought')

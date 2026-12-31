# Dibuja los ojos cerrados de cada gato, para parpadear y dormir: python3 lids.py. Van encima del dibujo del gato.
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
draw('stone_cat', EYES['stone_cat'][0][:1], 20.5, 24.5, 'stone_cat_lid_left')
draw('float_cat', EYES['float_cat'][0][1:], 23, 25, 'float_cat_lid_right')

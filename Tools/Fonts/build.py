"""Crea las tipografías del chino y del japonés, en Resources/Fonts.

Cada una junta los caracteres chinos o japoneses de una fuente con las letras latinas y las cifras de
Lilita One o de Nunito, y copia sus medidas verticales, para que ningún texto cambie de altura al cambiar
de idioma. Así todo sale de un solo archivo por estilo, y el chino y el japonés no comparten dibujos.

    pip install fonttools
    python3 Tools/Fonts/build.py CARPETA

CARPETA tiene los originales de https://github.com/google/fonts, con su nombre:
ZCOOLKuaiLe-Regular.ttf, NotoSansSC[wght].ttf, MochiyPopOne-Regular.ttf y MPLUSRounded1c-ExtraBold.ttf
"""
import json
import sys
from pathlib import Path

from fontTools.pens.transformPen import TransformPen
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.pens.recordingPen import DecomposingRecordingPen
from fontTools.subset import Options, Subsetter
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont

GAME = Path(__file__).resolve().parents[2] / "Assets" / "KingOfTheStreet"
LATIN = GAME / "Fonts"
SOURCES = Path(sys.argv[1])

# Archivo, nombre, original, peso si es variable, letras latinas, juego de caracteres y textos.
FONTS = [
    ("KingTitleChinese", "King Title Chinese", "ZCOOLKuaiLe-Regular.ttf", None, "LilitaOne-Regular.ttf", "gb2312", "zh-CN"),
    ("KingBodyChinese", "King Body Chinese", "NotoSansSC[wght].ttf", 800, "Nunito-ExtraBold.ttf", "gb2312", "zh-CN"),
    ("KingTitleJapanese", "King Title Japanese", "MochiyPopOne-Regular.ttf", None, "LilitaOne-Regular.ttf", "euc_jp", "ja"),
    ("KingBodyJapanese", "King Body Japanese", "MPLUSRounded1c-ExtraBold.ttf", None, "Nunito-ExtraBold.ttf", "euc_jp", "ja"),
]


def characters(charset):
    """Todos los del juego de caracteres del idioma: así un texto nuevo no obliga a rehacer las fuentes."""
    # Windows escribe la virgulilla y el guion anchos con otro código que el juego de caracteres japonés.
    found = {0xFF5E, 0xFF0D}
    for first in range(0xA1, 0xFF):
        for second in range(0xA1, 0xFF):
            try:
                found.update(map(ord, bytes([first, second]).decode(charset)))
            except UnicodeDecodeError:
                pass
    return found


def build(file, name, source, weight, latin_file, charset, language):
    font = TTFont(SOURCES / source)
    if weight:
        font = instantiateVariableFont(font, {"wght": weight})
    latin = TTFont(LATIN / latin_file)
    latin_map = latin.getBestCmap()
    # La puntuación que también usa el chino o el japonés, como « … » o las comillas, se queda con su ancho.
    kept = {code for code in latin_map if code < 0x2000 or code == 0x20AC}

    options = Options()
    options.layout_features = []
    options.hinting = False
    options.notdef_outline = True
    options.name_IDs = [1, 2, 3, 4, 6]
    subsetter = Subsetter(options)
    subsetter.populate(unicodes=characters(charset) | set(range(0x20, 0x7F)))
    subsetter.subset(font)
    for tag in ("GSUB", "GPOS", "GDEF", "BASE", "vhea", "vmtx", "VORG", "STAT", "DSIG", "MATH", "kern"):
        if tag in font:
            del font[tag]

    scale = font["head"].unitsPerEm / latin["head"].unitsPerEm
    outlines = latin.getGlyphSet()
    order = list(font.getGlyphOrder())
    added = {}
    for code in sorted(kept):
        glyph = latin_map[code]
        if glyph not in added:
            recording = DecomposingRecordingPen(outlines)
            outlines[glyph].draw(recording)
            pen = TTGlyphPen(None)
            recording.replay(TransformPen(pen, (scale, 0, 0, scale, 0, 0)))
            added[glyph] = "latin." + glyph
            order.append(added[glyph])
            font["glyf"].glyphs[added[glyph]] = pen.glyph()
            font["hmtx"][added[glyph]] = (round(latin["hmtx"][glyph][0] * scale), 0)
        for table in font["cmap"].tables:
            if table.isUnicode():
                table.cmap[code] = added[glyph]
    font.setGlyphOrder(order)
    font["glyf"].glyphOrder = order
    for glyph in added.values():
        shape = font["glyf"][glyph]
        shape.recalcBounds(font["glyf"])
        font["hmtx"][glyph] = (font["hmtx"][glyph][0], getattr(shape, "xMin", 0))

    for table, fields in {
        "hhea": ("ascent", "descent", "lineGap"),
        "OS/2": ("sTypoAscender", "sTypoDescender", "sTypoLineGap", "usWinAscent", "usWinDescent"),
    }.items():
        for field in fields:
            setattr(font[table], field, round(getattr(latin[table], field) * scale))
    font["OS/2"].fsSelection = 0x40

    # La licencia pide otro nombre para una fuente modificada.
    source_rights = TTFont(SOURCES / source)["name"].getDebugName(0) or ""
    latin_rights = latin["name"].getDebugName(0) or ""
    font["name"].names = []
    for number, value in {
        0: source_rights + " / " + latin_rights, 1: name, 2: "Regular", 3: file, 4: name, 6: file,
        13: "SIL Open Font License, Version 1.1", 14: "https://openfontlicense.org",
    }.items():
        font["name"].setName(value, number, 3, 1, 0x409)

    texts = json.loads((GAME / "Resources" / "Texts" / (language + ".json")).read_text(encoding="utf-8"))
    missing = {c for entry in texts["entries"] for c in entry["value"]} - set(map(chr, font.getBestCmap())) - {"\n"}
    if missing:
        raise SystemExit(f"{file}: faltan {''.join(sorted(missing))}")
    target = GAME / "Resources" / "Fonts" / (file + ".ttf")
    font.save(target)
    print(target.name, target.stat().st_size // 1024, "KB,", len(font.getBestCmap()), "caracteres")


(GAME / "Resources" / "Fonts").mkdir(exist_ok=True)
for entry in FONTS:
    build(*entry)

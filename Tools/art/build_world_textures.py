"""Builds the shared world atlas and the tiling ground/decal textures used by WorldKit.
Run from the repo root: python -I Tools/art/build_world_textures.py"""
import os, random, math
from PIL import Image, ImageDraw, ImageFilter

OUT = "Assets/Games/ScrapToSkyline/Content/Art/WorldKit/Textures"
TP = "Assets/ThirdParty"
os.makedirs(OUT, exist_ok=True)

# Atlas slots: (column, row) in a 4x4 grid of 256 px cells, rows counted from the bottom (Unity UV space).
SLOTS = {
    "Kenney_FantasyTownKit": (0, 0), "Kenney_SurvivalKit": (1, 0), "Kenney_CityKitRoads": (2, 0),
    "Kenney_CityKitIndustrial": (3, 0), "Kenney_CityKitSuburban": (0, 1),
}

def atlas():
    im = Image.new("RGBA", (1024, 1024), (128, 128, 128, 255))
    for pack, (c, r) in SLOTS.items():
        src = Image.open(f"{TP}/{pack}/Textures/colormap.png").convert("RGBA").resize((256, 256), Image.LANCZOS)
        im.paste(src, (c * 256, 1024 - (r + 1) * 256))
    kay = Image.open(f"{TP}/KayKit_CityBuilderBits/Textures/citybits_texture.png").convert("RGBA").resize((512, 512), Image.LANCZOS)
    im.paste(kay, (512, 0))  # UV region u,v in [0.5,1]
    # Free cell (3,1): flat swatches for project colours (gold, teal, white, glass) used by generated meshes.
    swatches = [(255, 196, 46), (32, 178, 170), (236, 226, 204), (120, 200, 235), (240, 110, 60), (90, 200, 90), (70, 70, 80), (200, 60, 70),
                (176, 112, 64), (118, 72, 42), (170, 168, 176), (120, 128, 140), (88, 160, 64), (90, 160, 230), (120, 86, 60), (240, 140, 170)]
    d = ImageDraw.Draw(im)
    for i, col in enumerate(swatches):
        x0 = 3 * 256 + (i % 4) * 64; y0 = 1024 - 2 * 256 + (i // 4) * 64  # 4x4 swatches, row 0 at the top of cell (3,1)
        d.rectangle([x0, y0, x0 + 63, y0 + 63], fill=col + (255,))
    im.convert("RGB").save(f"{OUT}/T_World_Atlas.png")

def tile_noise(size, scale, seed, octaves=3):
    """Seamless value noise in [0,1] (numpy, wrap-around bicubic-ish via smoothstep interpolation)."""
    import numpy as np
    rnd = np.random.default_rng(seed)
    acc = np.zeros((size, size)); total = 0.0
    for o in range(octaves):
        n = max(2, scale * (2 ** o))
        grid = rnd.random((n, n))
        coords = np.arange(size) * n / size
        i0 = np.floor(coords).astype(int); f = coords - i0; f = f * f * (3 - 2 * f)
        i1 = (i0 + 1) % n
        a = grid[np.ix_(i0, i0)]; b = grid[np.ix_(i0, i1)]; c = grid[np.ix_(i1, i0)]; d = grid[np.ix_(i1, i1)]
        fy = f[:, None]; fx = f[None, :]
        layer = (a * (1 - fx) + b * fx) * (1 - fy) + (c * (1 - fx) + d * fx) * fy
        amp = 0.5 ** o; acc += layer * amp; total += amp
    acc /= total
    acc = (acc - acc.min()) / max(1e-6, acc.max() - acc.min())
    img = Image.fromarray((acc * 255).astype("uint8"), "L")
    return img.point(lambda v: v)

def grass():
    size = 512
    n = tile_noise(size, 4, 11, 3)
    base = (110, 186, 70); dark = (82, 158, 58); light = (146, 204, 84)
    px = n.load()
    im = Image.new("RGB", (size, size)); out = im.load()
    for y in range(size):
        for x in range(size):
            t = px[x, y] / 255.0
            a, b = (dark, base) if t < 0.5 else (base, light)
            f = (t * 2) % 1.0 if t < 0.5 else (t - 0.5) * 2
            out[x, y] = tuple(int(a[i] + (b[i] - a[i]) * f) for i in range(3))
    d = ImageDraw.Draw(im, "RGBA"); rnd = random.Random(5)
    for _ in range(2600):  # short blade strokes, wrapped for seamless tiling
        x, y = rnd.uniform(0, size), rnd.uniform(0, size)
        L = rnd.uniform(5, 11); ang = rnd.uniform(-0.6, 0.6) - math.pi / 2
        col = rnd.choice([(70, 140, 50, 120), (160, 214, 96, 110), (96, 170, 62, 120)])
        for ox in (-size, 0, size):
            for oy in (-size, 0, size):
                d.line([(x + ox, y + oy), (x + ox + math.cos(ang) * L, y + oy + math.sin(ang) * L)], fill=col, width=2)
    im = im.filter(ImageFilter.SMOOTH)
    im.save(f"{OUT}/T_Grass.png")

def pavers():
    """Soft warm flagstones (staggered squares, low-contrast grout, light top bevel); tiles every 3 m in game."""
    size = 512; grout = (186, 164, 132)
    im = Image.new("RGB", (size, size), grout); d = ImageDraw.Draw(im); rnd = random.Random(7)
    rows = 4; h = size // rows
    for r in range(rows):
        w = size // 4; off = (w // 2) if r % 2 else 0
        for c in range(-1, 5):
            x0 = c * w + off; y0 = r * h
            tone = rnd.uniform(-10, 10)
            base = tuple(int(min(255, max(0, v + tone))) for v in (232, 214, 182))
            for ox in (-size, 0, size):
                d.rounded_rectangle([x0 + 5 + ox, y0 + 5, x0 + w - 5 + ox, y0 + h - 5], radius=14, fill=tuple(int(v * .93) for v in base))
                d.rounded_rectangle([x0 + 5 + ox, y0 + 5, x0 + w - 8 + ox, y0 + h - 9], radius=13, fill=base)
                d.rounded_rectangle([x0 + 9 + ox, y0 + 8, x0 + w - 12 + ox, y0 + 16], radius=6, fill=tuple(int(min(255, v * 1.04)) for v in base))
    n = tile_noise(size, 8, 21, 3)
    px = im.load(); nn = n.load()
    for y in range(size):
        for x in range(size):
            o = nn[x, y] / 255.0 * 16 - 8; p = px[x, y]
            px[x, y] = tuple(int(min(255, max(0, p[i] + o))) for i in range(3))
    im = im.filter(ImageFilter.SMOOTH)
    im.save(f"{OUT}/T_Path.png")

def blob_decal(name, color, seed, cracks=False):
    size = 256; im = Image.new("RGBA", (size, size), (0, 0, 0, 0)); d = ImageDraw.Draw(im); rnd = random.Random(seed)
    if cracks:
        for _ in range(5):
            x, y = size / 2, size / 2; ang = rnd.uniform(0, math.tau)
            for _ in range(9):
                nx = x + math.cos(ang) * rnd.uniform(10, 18); ny = y + math.sin(ang) * rnd.uniform(10, 18)
                d.line([(x, y), (nx, ny)], fill=color + (230,), width=rnd.choice([3, 4, 5]))
                x, y = nx, ny; ang += rnd.uniform(-0.6, 0.6)
    else:
        for _ in range(26):
            r = rnd.uniform(18, 46); x = size / 2 + rnd.uniform(-60, 60); y = size / 2 + rnd.uniform(-60, 60)
            tone = rnd.uniform(-12, 12)
            d.ellipse([x - r, y - r, x + r, y + r], fill=tuple(int(c + tone) for c in color) + (255,))
        im = im.filter(ImageFilter.GaussianBlur(3))
        a = im.split()[3].point(lambda v: 255 if v > 140 else 0)
        im.putalpha(a)
    im.save(f"{OUT}/{name}.png")

atlas(); grass(); pavers()
blob_decal("T_Decal_Dirt", (150, 116, 78), 3)
blob_decal("T_Decal_Cracks", (96, 78, 62), 9, cracks=True)
print("ok")


def helper_uniform():
    """Helper variant of the worker texture: teal jacket becomes hi-vis yellow; skin, trousers and stripes stay."""
    import colorsys
    src = "Assets/Games/ScrapToSkyline/Content/Art/Worker/Materials/T_Worker_Workwear.png"
    im = Image.open(src).convert("RGBA"); px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            h, s, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
            if .42 < h < .58 and s > .3 and v > .38:
                nr, ng, nb = colorsys.hsv_to_rgb(.115, min(1, s * 1.1), min(1, v * 1.75))
                px[x, y] = (int(nr * 255), int(ng * 255), int(nb * 255), a)
    im.save("Assets/Games/ScrapToSkyline/Content/Art/Worker/Materials/T_Worker_Helper.png")


helper_uniform()

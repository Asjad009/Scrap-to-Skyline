"""Redraws the Mobile UI Kit sprites in place (same size, colours and 9-slice borders) with a glossy 3D look,
and builds the extra UI/FX textures used by UiSkin and WorldFx. Run from the repo root:
    python -I Tools/art/build_ui_textures.py"""
import math, os
from PIL import Image, ImageDraw, ImageFilter

KIT = "Assets/Games/ScrapToSkyline/Content/UI/Textures"
SKIN = "Assets/Games/ScrapToSkyline/Content/UI/Skin"
FX = "Assets/Games/ScrapToSkyline/Content/Art/Fx"
os.makedirs(SKIN, exist_ok=True); os.makedirs(FX, exist_ok=True)
S = 4  # supersampling factor


def shade(c, k):
    return tuple(max(0, min(255, int(v * k))) for v in c[:3])


def rounded(size, radius, base, depth=0.0, gloss=True, border=None, shadow=False, circle=False):
    """Rounded rect (or circle) with darker depth band at the bottom, soft top gloss and optional rim."""
    w, h = size
    W, H, R = w * S, h * S, radius * S
    img = Image.new("RGBA", (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    inset = 0
    if shadow:
        sh = Image.new("RGBA", (W, H), (0, 0, 0, 0)); sd = ImageDraw.Draw(sh)
        sd.rounded_rectangle([S, 3 * S, W - S, H - 1], radius=R, fill=(20, 40, 60, 70))
        img = Image.alpha_composite(img, sh.filter(ImageFilter.GaussianBlur(2 * S))); d = ImageDraw.Draw(img)
        inset = S
    body = [inset, inset, W - 1 - inset, H - 1 - inset - (2 * S if shadow else 0)]
    dep = int(depth * H)
    shape = (lambda box, fill: d.ellipse(box, fill=fill)) if circle else (lambda box, fill: d.rounded_rectangle(box, radius=R, fill=fill))
    if dep > 0:
        shape(body, shade(base, .78) + (255,))
        shape([body[0], body[1], body[2], body[3] - dep], base[:3] + (255,))
    else:
        shape(body, base[:3] + (255,))
    if gloss:
        g = Image.new("RGBA", (W, H), (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
        top = [body[0] + 2 * S, body[1] + 2 * S, body[2] - 2 * S, body[1] + (body[3] - dep - body[1]) * .48]
        if circle: gd.ellipse(top, fill=(255, 255, 255, 70))
        else: gd.rounded_rectangle(top, radius=max(1, R - 2 * S), fill=(255, 255, 255, 60))
        img = Image.alpha_composite(img, g.filter(ImageFilter.GaussianBlur(S)))
        d = ImageDraw.Draw(img)
    if border:
        if circle: d.ellipse(body, outline=border, width=2 * S)
        else: d.rounded_rectangle(body, radius=R, outline=border, width=2 * S)
    return img.resize((w, h), Image.LANCZOS)


def save(img, path):
    img.save(path); print("wrote", path)


def kit():
    save(rounded((64, 64), 16, (255, 255, 255), depth=.09, gloss=False, border=(214, 224, 236, 255), shadow=True), f"{KIT}/Sprite_Card.png")
    save(rounded((64, 64), 18, (250, 115, 23), depth=.16), f"{KIT}/Sprite_Button_Primary.png")
    save(rounded((64, 64), 18, (23, 163, 74), depth=.16), f"{KIT}/Sprite_Button_Green.png")
    save(rounded((64, 64), 18, (20, 184, 166), depth=.16), f"{KIT}/Sprite_Button_Teal.png")
    save(rounded((64, 64), 18, (255, 255, 255), depth=.16, border=(214, 224, 236, 255)), f"{KIT}/Sprite_Button_Secondary.png")
    save(rounded((64, 64), 18, (204, 214, 224), depth=.16, gloss=False), f"{KIT}/Sprite_Button_Disabled.png")
    save(rounded((48, 48), 23, (255, 255, 255), depth=.1, border=(214, 224, 236, 255)), f"{KIT}/Sprite_Pill.png")
    save(rounded((48, 48), 14, (240, 245, 250), depth=.12, gloss=False, border=(206, 218, 232, 255)), f"{KIT}/Sprite_IconBox.png")
    save(rounded((32, 32), 15, (217, 224, 235), depth=0, gloss=False, border=(196, 206, 220, 255)), f"{KIT}/Sprite_Bar_Track.png")
    save(rounded((32, 32), 15, (20, 184, 166), depth=.2), f"{KIT}/Sprite_Bar_Fill.png")
    save(rounded((32, 32), 15, (20, 184, 166), depth=.18, circle=True), f"{KIT}/Sprite_Dot_Active.png")
    dot = rounded((32, 32), 15, (226, 232, 240), depth=0, gloss=False, circle=True, border=(196, 206, 220, 255)); save(dot, f"{KIT}/Sprite_Dot_Inactive.png")
    save(rounded((32, 32), 15, (255, 255, 255), depth=.14, circle=True, border=(206, 216, 228, 255)), f"{KIT}/Sprite_ToggleKnob.png")
    save(rounded((64, 36), 17, (204, 214, 224), depth=0, gloss=False), f"{KIT}/Sprite_ToggleTrack_Off.png")
    save(rounded((64, 36), 17, (20, 184, 166), depth=.0), f"{KIT}/Sprite_ToggleTrack_On.png")
    close = rounded((40, 40), 19, (239, 68, 68), depth=.14, circle=True)
    d = ImageDraw.Draw(close)
    d.line([(13, 13), (27, 26)], fill=(255, 255, 255, 255), width=4); d.line([(27, 13), (13, 26)], fill=(255, 255, 255, 255), width=4)
    save(close, f"{KIT}/Sprite_CloseX.png")
    ad = Image.new("RGBA", (48 * S, 48 * S), (0, 0, 0, 0)); d = ImageDraw.Draw(ad)
    d.rounded_rectangle([4 * S, 8 * S, 44 * S, 40 * S], radius=8 * S, fill=(255, 255, 255, 255))
    d.polygon([(19 * S, 16 * S), (19 * S, 32 * S), (32 * S, 24 * S)], fill=(250, 115, 23, 255))
    save(ad.resize((48, 48), Image.LANCZOS), f"{KIT}/Sprite_AdIcon.png")


def skin():
    # Tintable white pieces for runtime-built panels and buttons (colour comes from Image.color).
    save(rounded((64, 64), 16, (255, 255, 255), depth=.1, gloss=False), f"{SKIN}/Sprite_Skin_Panel.png")
    save(rounded((64, 64), 18, (255, 255, 255), depth=.17), f"{SKIN}/Sprite_Skin_Button.png")
    # Speed: lightning bolt in a warm badge.
    b = Image.new("RGBA", (128 * S, 128 * S), (0, 0, 0, 0)); d = ImageDraw.Draw(b)
    bolt = [(72, 8), (30, 70), (60, 70), (46, 120), (98, 50), (66, 50), (84, 8)]
    d.polygon([(x * S + 3 * S, y * S + 4 * S) for x, y in bolt], fill=(160, 90, 10, 255))
    d.polygon([(x * S, y * S) for x, y in bolt], fill=(255, 204, 40, 255), outline=(200, 120, 10, 255))
    d.polygon([(x * S, y * S) for x, y in [(72, 14), (40, 64), (54, 64)]], fill=(255, 240, 160, 255))
    save(b.resize((128, 128), Image.LANCZOS), f"{SKIN}/Sprite_Icon_Speed.png")
    # Collect (magnet).
    m = Image.new("RGBA", (128 * S, 128 * S), (0, 0, 0, 0)); d = ImageDraw.Draw(m)
    d.arc([22 * S, 18 * S, 106 * S, 102 * S], 180, 360, fill=(228, 60, 60, 255), width=24 * S)
    for x0 in (22, 82):
        d.rectangle([x0 * S, 58 * S, (x0 + 24) * S, 92 * S], fill=(228, 60, 60, 255))
        d.rectangle([x0 * S, 92 * S, (x0 + 24) * S, 112 * S], fill=(225, 230, 240, 255))
    d.arc([30 * S, 26 * S, 98 * S, 94 * S], 200, 260, fill=(255, 170, 170, 255), width=6 * S)
    save(m.resize((128, 128), Image.LANCZOS), f"{SKIN}/Sprite_Icon_Collect.png")


def fx():
    # Confetti chip (white, tinted per particle), shine bar (horizontal gradient) for the restore sweep.
    c = Image.new("RGBA", (32, 32), (0, 0, 0, 0)); ImageDraw.Draw(c).rounded_rectangle([4, 10, 28, 22], radius=3, fill=(255, 255, 255, 255))
    save(c, f"{FX}/T_Fx_Confetti.png")
    bar = Image.new("RGBA", (128, 32), (0, 0, 0, 0)); px = bar.load()
    for x in range(128):
        a = math.exp(-((x - 64) / 22.0) ** 2)
        for y in range(32): px[x, y] = (255, 255, 255, int(255 * a))
    save(bar, f"{FX}/T_Fx_ShineBar.png")


kit(); skin(); fx()


def trim_icons():
    """Crops the 3D-rendered icons (FxUiBuilder) to their alpha bounds with a small margin, keeping them square."""
    import glob
    for f in glob.glob(f"{SKIN}/Sprite_Icon_*.png") + [f"{KIT}/Sprite_Coin.png"]:
        im = Image.open(f).convert("RGBA"); size = im.size[0]
        box = im.getchannel("A").point(lambda a: 255 if a > 8 else 0).getbbox()
        if not box: continue
        w, h = box[2] - box[0], box[3] - box[1]; side = int(max(w, h) * 1.08)
        cx, cy = (box[0] + box[2]) // 2, (box[1] + box[3]) // 2
        sq = Image.new("RGBA", (side, side), (0, 0, 0, 0))
        sq.paste(im.crop((cx - side // 2, cy - side // 2, cx - side // 2 + side, cy - side // 2 + side)), (0, 0))
        sq.resize((size, size), Image.LANCZOS).save(f)


if __name__ == "__main__" and os.environ.get("STS_TRIM_ICONS"):
    trim_icons()

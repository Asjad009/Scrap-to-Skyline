import math
import os
from PIL import Image, ImageDraw, ImageFont, ImageFilter

def create_gradient_radial(width, height, center_x, center_y, radius, inner_color, outer_color):
    img = Image.new("RGBA", (width, height))
    draw = ImageDraw.Draw(img)
    for y in range(height):
        for x in range(width):
            dist = math.hypot(x - center_x, y - center_y)
            t = min(1.0, dist / radius)
            # Smooth step
            t = t * t * (3 - 2 * t)
            r = int(inner_color[0] + (outer_color[0] - inner_color[0]) * t)
            g = int(inner_color[1] + (outer_color[1] - inner_color[1]) * t)
            b = int(inner_color[2] + (outer_color[2] - inner_color[2]) * t)
            a = int(inner_color[3] + (outer_color[3] - inner_color[3]) * t)
            img.putpixel((x, y), (r, g, b, a))
    return img

def create_gradient_linear(width, height, top_color, bottom_color):
    base = Image.new("RGBA", (width, height))
    draw = ImageDraw.Draw(base)
    for y in range(height):
        t = y / max(1, height - 1)
        # ease
        r = int(top_color[0] + (bottom_color[0] - top_color[0]) * t)
        g = int(top_color[1] + (bottom_color[1] - top_color[1]) * t)
        b = int(top_color[2] + (bottom_color[2] - top_color[2]) * t)
        a = int(top_color[3] + (bottom_color[3] - top_color[3]) * t)
        draw.line([(0, y), (width, y)], fill=(r, g, b, a))
    return base

def draw_star(draw, cx, cy, r_outer, r_inner, fill, points=4):
    coords = []
    for i in range(points * 2):
        r = r_outer if i % 2 == 0 else r_inner
        angle = i * math.pi / points
        coords.append((cx + r * math.sin(angle), cy - r * math.cos(angle)))
    draw.polygon(coords, fill=fill)

def draw_coin(draw, cx, cy, radius, fill_color=(255, 215, 0), rim_color=(230, 160, 0), star=True):
    # Outer rim
    draw.ellipse([cx - radius, cy - radius, cx + radius, cy + radius], fill=rim_color)
    # Inner face
    inner_r = radius * 0.82
    draw.ellipse([cx - inner_r, cy - inner_r, cx + inner_r, cy + inner_r], fill=fill_color)
    # Highlight arc
    hl_r = inner_r * 0.75
    draw.arc([cx - hl_r, cy - hl_r, cx + hl_r, cy + hl_r], start=210, end=330, fill=(255, 255, 220), width=max(1, int(radius * 0.12)))
    # Central symbol
    if star:
        draw_star(draw, cx, cy, radius * 0.45, radius * 0.18, rim_color)

def draw_iso_cube(draw, cx, cy, sx, sy, sz, top_color, left_color, right_color, outline=None):
    # Isometric cube centered at base (cx, cy)
    # sx, sy, sz are dimensional extents
    # Points
    # Base:
    p_bot = (cx, cy)
    p_bl = (cx - sx, cy - sy * 0.5)
    p_br = (cx + sx, cy - sy * 0.5)
    p_bback = (cx, cy - sy)
    # Top:
    p_tbot = (cx, cy - sz)
    p_tl = (cx - sx, cy - sy * 0.5 - sz)
    p_tr = (cx + sx, cy - sy * 0.5 - sz)
    p_ttop = (cx, cy - sy - sz)

    # Left face: p_bot, p_bl, p_tl, p_tbot
    draw.polygon([p_bot, p_bl, p_tl, p_tbot], fill=left_color, outline=outline)
    # Right face: p_bot, p_br, p_tr, p_tbot
    draw.polygon([p_bot, p_br, p_tr, p_tbot], fill=right_color, outline=outline)
    # Top face: p_tbot, p_tl, p_ttop, p_tr
    draw.polygon([p_tbot, p_tl, p_ttop, p_tr], fill=top_color, outline=outline)

def generate_adaptive_background(path):
    w, h = 512, 512
    # Rich modern studio gradient: deep blue teal to sunlit turquoise
    bg = create_gradient_linear(w, h, (10, 48, 78, 255), (14, 98, 128, 255))
    
    # Sun glow on top-right
    overlay = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    ov_draw = ImageDraw.Draw(overlay)
    
    # Large soft radial glow
    glow = create_gradient_radial(w, h, 380, 100, 360, (255, 235, 170, 110), (0, 0, 0, 0))
    bg = Image.alpha_composite(bg, glow)

    # Subtle rays
    rays = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    ray_draw = ImageDraw.Draw(rays)
    for i in range(12):
        angle = (i * 30 - 30) * math.pi / 180.0
        x2 = 380 + 500 * math.cos(angle)
        y2 = 100 + 500 * math.sin(angle)
        x3 = 380 + 500 * math.cos(angle + 0.15)
        y3 = 100 + 500 * math.sin(angle + 0.15)
        ray_draw.polygon([(380, 100), (x2, y2), (x3, y3)], fill=(255, 245, 200, 14))
    bg = Image.alpha_composite(bg, rays)

    # Ground pedestal disc at bottom
    ground_layer = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    g_draw = ImageDraw.Draw(ground_layer)
    # Shadow
    g_draw.ellipse([70, 385, 442, 485], fill=(5, 25, 42, 130))
    # Pedestal top (warm park green/pavement)
    g_draw.ellipse([80, 375, 432, 470], fill=(52, 168, 83, 255))
    # Inner path
    g_draw.ellipse([110, 385, 402, 460], fill=(62, 186, 96, 255))
    
    bg = Image.alpha_composite(bg, ground_layer)
    bg.save(path, "PNG")
    print(f"Saved {path}")

def generate_adaptive_foreground(path):
    w, h = 512, 512
    fg = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    draw = ImageDraw.Draw(fg)

    # Center is at (256, 256). Safe area radius is 169px (circle from 87 to 425).
    # All focal art fits comfortably within (95, 95) to (417, 417).

    # 1. Background City Skyline & Tower (center-right, rising behind)
    # Skyscraper 1 (tall glass tower in back)
    # x: 260 to 350, y: 110 to 360
    draw.rectangle([270, 110, 350, 360], fill=(24, 76, 108, 240))
    # Roof slope
    draw.polygon([(270, 110), (310, 75), (350, 110)], fill=(32, 100, 140, 240))
    # Glass vertical reflection stripe
    draw.rectangle([285, 110, 310, 360], fill=(56, 148, 195, 200))
    # Window grid
    for wy in range(125, 345, 20):
        for wx in range(276, 344, 18):
            draw.rectangle([wx, wy, wx + 11, wy + 12], fill=(255, 230, 140, 220))

    # Skyscraper 2 (modern curved tower right)
    draw.rectangle([340, 160, 405, 370], fill=(18, 58, 84, 240))
    draw.polygon([(340, 160), (370, 135), (405, 160)], fill=(28, 84, 118, 240))
    for wy in range(175, 355, 22):
        for wx in range(348, 396, 15):
            draw.rectangle([wx, wy, wx + 8, wy + 14], fill=(120, 220, 240, 200))

    # 2. Main Landmark: Restored City Pavilion / Clocktower (center-right)
    # Grand columns and pediment
    # Base platform
    draw.rectangle([220, 320, 370, 365], fill=(235, 225, 210))
    draw.rectangle([220, 320, 370, 330], fill=(255, 248, 235))
    # Columns (4 neoclassical pillars)
    for col_x in [230, 270, 310, 350]:
        draw.rectangle([col_x, 210, col_x + 12, 320], fill=(245, 240, 230))
        draw.rectangle([col_x, 210, col_x + 3, 320], fill=(255, 255, 250)) # Highlight
        draw.rectangle([col_x + 9, 210, col_x + 12, 320], fill=(190, 180, 165)) # Shadow
    # Arch / Entablature
    draw.rectangle([220, 195, 372, 212], fill=(250, 242, 230))
    # Pavilion roof (warm terracotta / teal modern canopy)
    draw.polygon([(210, 195), (296, 140), (382, 195)], fill=(18, 140, 140))
    draw.polygon([(215, 195), (296, 145), (296, 195)], fill=(28, 175, 175)) # Left bright side
    # Golden finial sphere & spire on top
    draw.line([(296, 140), (296, 115)], fill=(255, 215, 0), width=4)
    draw_coin(draw, 296, 115, 7, fill_color=(255, 235, 80), rim_color=(255, 180, 0), star=False)

    # 3. Restored Bench / Planter on ground
    # Warm wood bench in front of pavilion
    draw.rectangle([280, 360, 370, 376], fill=(180, 95, 40))
    draw.rectangle([280, 360, 370, 365], fill=(225, 135, 60))
    # Bench legs
    draw.rectangle([286, 376, 294, 395], fill=(70, 75, 85))
    draw.rectangle([356, 376, 364, 395], fill=(70, 75, 85))
    # Foliage shrub
    draw.ellipse([365, 340, 415, 385], fill=(40, 160, 70))
    draw.ellipse([372, 345, 408, 375], fill=(70, 200, 95))

    # 4. Hero Cart (foreground, center-left, angled 3/4)
    # Cart Shadow
    draw.ellipse([100, 395, 280, 435], fill=(10, 30, 45, 160))

    # Wheels (chunky industrial wheels)
    # Back-left wheel
    draw.ellipse([108, 382, 148, 422], fill=(35, 38, 44))
    draw.ellipse([118, 392, 138, 412], fill=(220, 140, 20))
    draw.ellipse([124, 398, 132, 406], fill=(70, 75, 85))

    # Front-left wheel
    draw.ellipse([218, 382, 258, 422], fill=(35, 38, 44))
    draw.ellipse([228, 392, 248, 412], fill=(220, 140, 20))
    draw.ellipse([234, 398, 242, 406], fill=(70, 75, 85))

    # Cart Chassis / Frame (safety orange / industrial gold)
    # Main bed platform
    cart_poly = [(110, 360), (250, 340), (275, 368), (135, 388)]
    draw.polygon(cart_poly, fill=(245, 140, 20))
    # Cart bottom lip
    draw.polygon([(110, 360), (135, 388), (135, 400), (110, 372)], fill=(200, 100, 10))
    draw.polygon([(135, 388), (275, 368), (275, 380), (135, 400)], fill=(220, 115, 15))

    # Metal side bars / cage
    for bar_x in range(125, 265, 28):
        h_offset = int((bar_x - 125) * -0.15)
        draw.line([(bar_x, 375 + h_offset), (bar_x, 315 + h_offset)], fill=(255, 200, 50), width=4)
    # Top railing
    draw.line([(110, 315), (250, 295)], fill=(255, 215, 70), width=6)
    draw.line([(250, 295), (275, 323)], fill=(215, 160, 40), width=6)

    # Push Handle
    draw.line([(110, 345), (85, 320)], fill=(50, 55, 65), width=7)
    draw.line([(85, 320), (95, 305)], fill=(240, 80, 30), width=8)

    # 5. Cargo Stacked Inside Cart! (Wood planks & Metal ingots)
    # Wood beams (rich timber logs & planks)
    # Layer 1
    draw.polygon([(130, 335), (210, 322), (225, 340), (145, 353)], fill=(195, 115, 50))
    draw.polygon([(145, 353), (225, 340), (225, 355), (145, 368)], fill=(155, 85, 30))
    # Layer 2
    draw.polygon([(150, 305), (235, 292), (250, 310), (165, 323)], fill=(215, 130, 60))
    draw.polygon([(165, 323), (250, 310), (250, 325), (165, 338)], fill=(165, 95, 35))

    # Metal Alloy Ingots (gleaming silver-cyan bars)
    draw.polygon([(185, 275), (245, 265), (260, 280), (200, 290)], fill=(180, 235, 255))
    draw.polygon([(200, 290), (260, 280), (260, 292), (200, 302)], fill=(100, 190, 230))
    # Specular glint
    draw.line([(188, 275), (242, 266)], fill=(255, 255, 255), width=2)

    # 6. Floating Coins & Celebration Sparks
    # Arc of coins flowing towards the restored building
    draw_coin(draw, 175, 230, 16)
    draw_coin(draw, 220, 185, 19)
    draw_coin(draw, 275, 160, 15)
    draw_coin(draw, 345, 130, 13)

    # Sparks & stars
    draw_star(draw, 150, 220, 12, 4, (255, 255, 255, 240))
    draw_star(draw, 240, 165, 14, 5, (255, 255, 210, 255))
    draw_star(draw, 315, 110, 16, 6, (255, 240, 120, 255))
    draw_star(draw, 375, 140, 10, 3, (255, 255, 255, 220))

    fg.save(path, "PNG")
    print(f"Saved {path}")

def generate_composed_icon(bg_path, fg_path, out_path):
    bg = Image.open(bg_path).convert("RGBA")
    fg = Image.open(fg_path).convert("RGBA")
    comp = Image.alpha_composite(bg, fg)

    # Subtle inner border / bevel for store stand-out
    draw = ImageDraw.Draw(comp)
    draw.rectangle([0, 0, 511, 511], outline=(255, 255, 255, 40), width=2)

    comp.save(out_path, "PNG")
    print(f"Saved {out_path}")

def generate_feature_graphic(out_path):
    w, h = 1024, 500
    # Base background: Sunset sky gradient over growing metropolis
    base = create_gradient_linear(w, h, (8, 38, 64, 255), (16, 85, 118, 255))
    
    # Warm sunlight / dawn horizon on right
    glow = create_gradient_radial(w, h, 820, 220, 480, (255, 205, 110, 130), (0, 0, 0, 0))
    base = Image.alpha_composite(base, glow)

    # Sunburst rays
    rays = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    ray_draw = ImageDraw.Draw(rays)
    for i in range(16):
        angle = (i * 22.5 - 45) * math.pi / 180.0
        x2 = 820 + 800 * math.cos(angle)
        y2 = 220 + 800 * math.sin(angle)
        x3 = 820 + 800 * math.cos(angle + 0.12)
        y3 = 220 + 800 * math.sin(angle + 0.12)
        ray_draw.polygon([(820, 220), (x2, y2), (x3, y3)], fill=(255, 235, 170, 15))
    base = Image.alpha_composite(base, rays)

    draw = ImageDraw.Draw(base)

    # --- Background Skyline Silhouettes (Right half) ---
    # Layer 1: Distant dark blue towers
    tower_data_bg = [
        (480, 190, 60, 310),
        (550, 140, 75, 360),
        (640, 100, 85, 400),
        (740, 70, 95, 430),
        (850, 110, 80, 390),
        (940, 150, 70, 350)
    ]
    for tx, ty, tw, th in tower_data_bg:
        draw.rectangle([tx, ty, tx + tw, ty + th], fill=(14, 54, 82, 200))
        # Spire
        draw.polygon([(tx, ty), (tx + tw // 2, ty - 25), (tx + tw, ty)], fill=(20, 68, 102, 200))

    # Layer 2: Midground illuminated glass skyscrapers
    tower_data_mid = [
        (520, 160, 80, 340),
        (620, 120, 90, 380),
        (720, 90, 100, 410),
        (830, 130, 85, 370),
        (920, 170, 80, 330)
    ]
    for tx, ty, tw, th in tower_data_mid:
        draw.rectangle([tx, ty, tx + tw, ty + th], fill=(22, 78, 115, 255))
        # Glass reflection vertical strip
        draw.rectangle([tx + 12, ty, tx + tw // 2, ty + th], fill=(45, 135, 185, 180))
        # Windows
        for wy in range(ty + 20, ty + th - 80, 24):
            for wx in range(tx + 8, tx + tw - 12, 18):
                draw.rectangle([wx, wy, wx + 10, wy + 14], fill=(255, 235, 160, 220))

    # Ground platform / split world:
    # Left: rough gravel / scrap yard ground
    # Right: clean modern park cobblestone / grass
    ground_poly = [
        (0, 410),
        (420, 395),
        (1024, 385),
        (1024, 500),
        (0, 500)
    ]
    draw.polygon(ground_poly, fill=(35, 42, 48))

    # Right side park lawn overlay
    lawn_poly = [
        (480, 400),
        (1024, 385),
        (1024, 500),
        (450, 500)
    ]
    draw.polygon(lawn_poly, fill=(45, 145, 75))
    # Clean walkway path
    path_poly = [
        (400, 500),
        (520, 398),
        (680, 395),
        (780, 500)
    ]
    draw.polygon(path_poly, fill=(210, 200, 185))

    # --- Landmark: Restored Grand Pavilion on Right ---
    p_cx = 730
    p_cy = 380
    # Columns
    for col_x in range(p_cx - 90, p_cx + 100, 45):
        draw.rectangle([col_x, p_cy - 140, col_x + 16, p_cy], fill=(245, 238, 225))
        draw.rectangle([col_x, p_cy - 140, col_x + 4, p_cy], fill=(255, 255, 250))
    # Pediment & Roof
    draw.rectangle([p_cx - 105, p_cy - 158, p_cx + 120, p_cy - 140], fill=(250, 245, 235))
    draw.polygon([(p_cx - 120, p_cy - 158), (p_cx + 5, p_cy - 225), (p_cx + 135, p_cy - 158)], fill=(16, 155, 150))
    draw.polygon([(p_cx - 120, p_cy - 158), (p_cx + 5, p_cy - 225), (p_cx + 5, p_cy - 158)], fill=(24, 188, 180)) # Highlight
    # Spire & Star
    draw.line([(p_cx + 5, p_cy - 225), (p_cx + 5, p_cy - 255)], fill=(255, 215, 0), width=5)
    draw_star(draw, p_cx + 5, p_cy - 255, 16, 6, (255, 235, 80))

    # Restored park bench & blooming streetlamp
    draw.rectangle([860, 370, 930, 385], fill=(195, 110, 45))
    draw.rectangle([866, 385, 874, 405], fill=(60, 65, 75))
    draw.rectangle([916, 385, 924, 405], fill=(60, 65, 75))

    # --- Left: Scrap Piles & Industrial Salvage ---
    # Scrap wood piles
    draw.polygon([(80, 440), (160, 410), (195, 435), (115, 465)], fill=(155, 90, 35))
    draw.polygon([(115, 465), (195, 435), (185, 455), (105, 485)], fill=(125, 70, 25))
    draw.polygon([(140, 405), (210, 385), (240, 408), (170, 428)], fill=(185, 110, 45))
    # Metal pipe stack
    draw.ellipse([210, 420, 240, 450], fill=(130, 160, 180))
    draw.ellipse([215, 425, 235, 445], fill=(70, 85, 100))
    draw.ellipse([235, 420, 265, 450], fill=(140, 175, 195))
    draw.ellipse([240, 425, 260, 445], fill=(80, 95, 110))
    draw.ellipse([222, 395, 252, 425], fill=(160, 200, 220))
    draw.ellipse([227, 400, 247, 420], fill=(90, 110, 130))

    # --- Center: Upgradable Heavy Cart Rolling Forward ---
    # Cart Shadow
    draw.ellipse([240, 435, 450, 480], fill=(15, 22, 28, 180))

    # Rear wheels
    draw.ellipse([260, 420, 305, 465], fill=(30, 34, 40))
    draw.ellipse([270, 430, 295, 455], fill=(230, 145, 20))
    draw.ellipse([278, 438, 288, 448], fill=(75, 80, 90))

    # Front wheels
    draw.ellipse([385, 410, 430, 455], fill=(30, 34, 40))
    draw.ellipse([395, 420, 420, 445], fill=(230, 145, 20))
    draw.ellipse([403, 428, 413, 438], fill=(75, 80, 90))

    # Cart chassis
    draw.polygon([(260, 395), (410, 375), (440, 405), (290, 425)], fill=(255, 145, 10))
    draw.polygon([(260, 395), (290, 425), (290, 440), (260, 410)], fill=(205, 95, 10))
    draw.polygon([(290, 425), (440, 405), (440, 420), (290, 440)], fill=(225, 110, 15))

    # Cage rails
    for rx in range(275, 430, 35):
        yo = int((rx - 275) * -0.13)
        draw.line([(rx, 410 + yo), (rx, 340 + yo)], fill=(255, 215, 50), width=5)
    draw.line([(260, 340), (410, 320)], fill=(255, 230, 80), width=6)
    draw.line([(410, 320), (440, 350)], fill=(220, 170, 40), width=6)

    # Heaped Cargo (Wood & Glowing Metal)
    draw.polygon([(280, 355), (380, 340), (405, 365), (305, 380)], fill=(210, 125, 55))
    draw.polygon([(300, 325), (400, 310), (420, 335), (320, 350)], fill=(230, 140, 65))
    draw.polygon([(325, 295), (395, 285), (415, 305), (345, 315)], fill=(190, 240, 255))
    draw.polygon([(345, 315), (415, 305), (415, 318), (345, 328)], fill=(110, 195, 235))
    draw.line([(328, 295), (392, 286)], fill=(255, 255, 255), width=3)

    # --- Coin Arcs & Particle Bursts Across Scene ---
    coin_trail = [
        (430, 320, 16),
        (480, 270, 20),
        (545, 230, 22),
        (615, 205, 19),
        (680, 195, 16),
        (740, 200, 14)
    ]
    for cx, cy, cr in coin_trail:
        draw_coin(draw, cx, cy, cr)

    # Spark bursts
    for sx, sy, so, si in [
        (460, 250, 14, 5),
        (525, 215, 16, 6),
        (600, 185, 20, 7),
        (665, 175, 15, 5),
        (770, 240, 18, 6),
        (820, 190, 14, 5)
    ]:
        draw_star(draw, sx, sy, so, si, (255, 255, 255, 240))

    # --- Typography (Top-Left) ---
    # Load fonts
    font_title = None
    font_sub = None
    for font_name in ["C:\\Windows\\Fonts\\impact.ttf", "C:\\Windows\\Fonts\\arialbd.ttf", "C:\\Windows\\Fonts\\segoeuib.ttf"]:
        if os.path.exists(font_name):
            try:
                font_title = ImageFont.truetype(font_name, 64)
                font_sub = ImageFont.truetype("C:\\Windows\\Fonts\\arialbd.ttf", 22)
                break
            except Exception:
                pass
    if font_title is None:
        font_title = ImageFont.load_default()
        font_sub = ImageFont.load_default()

    # Title shadow / 3D block:
    title_text_1 = "SCRAP TO"
    title_text_2 = "SKYLINE"

    # Draw Badge above title: "ARCADE IDLE BUILDER"
    draw.rounded_rectangle([52, 45, 310, 80], radius=16, fill=(12, 50, 75, 220), outline=(255, 215, 0), width=2)
    draw.text((68, 52), "★ ARCADE IDLE CITY BUILDER", fill=(255, 225, 80), font=font_sub)

    # Title line 1: SCRAP TO
    for offset in range(8, 0, -1):
        draw.text((54 + offset, 95 + offset), title_text_1, font=font_title, fill=(5, 20, 32))
    draw.text((54, 95), title_text_1, font=font_title, fill=(255, 255, 255))

    # Title line 2: SKYLINE (Golden)
    for offset in range(8, 0, -1):
        draw.text((54 + offset, 165 + offset), title_text_2, font=font_title, fill=(120, 60, 5))
    draw.text((54, 165), title_text_2, font=font_title, fill=(255, 210, 40))

    # Subtitle Pill Badge below: "COLLECT • UPGRADE • RESTORE"
    draw.rounded_rectangle([52, 255, 410, 298], radius=20, fill=(16, 70, 100, 240), outline=(80, 210, 240), width=2)
    draw.text((70, 265), "COLLECT  •  UPGRADE  •  RESTORE", fill=(255, 255, 255), font=font_sub)

    # Frame border for Google Play Feature Graphic
    draw.rectangle([0, 0, w - 1, h - 1], outline=(255, 255, 255, 30), width=2)

    # Feature graphic must be 24-bit RGB (no alpha) for Google Play
    rgb_img = Image.new("RGB", (w, h), (10, 40, 70))
    rgb_img.paste(base, (0, 0), base)
    rgb_img.save(out_path, "PNG")
    print(f"Saved {out_path}")

if __name__ == "__main__":
    out_dir = "StoreAssets"
    os.makedirs(out_dir, exist_ok=True)

    bg_path = os.path.join(out_dir, "adaptive_background.png")
    fg_path = os.path.join(out_dir, "adaptive_foreground.png")
    icon_path = os.path.join(out_dir, "app_icon_512.png")
    feature_path = os.path.join(out_dir, "feature_graphic_1024x500.png")

    generate_adaptive_background(bg_path)
    generate_adaptive_foreground(fg_path)
    generate_composed_icon(bg_path, fg_path, icon_path)
    generate_feature_graphic(feature_path)
    print("Done generating graphic assets!")

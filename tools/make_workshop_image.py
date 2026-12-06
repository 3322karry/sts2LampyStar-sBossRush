"""Generate the Steam Workshop cover image for LampyStar's Boss Rush (512x512)."""
from __future__ import annotations

import os

from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ICON = os.path.join(ROOT, "assets", "images", "map", "map_boss.png")
OUT = os.path.join(ROOT, "build", "workshop-image.png")
SIZE = 512

FONT_BOLD = r"C:\Windows\Fonts\bahnschrift.ttf"
FONT_FALLBACK = r"C:\Windows\Fonts\arialbd.ttf"
FONT_CN = r"C:\Windows\Fonts\msyhbd.ttc"


def font(path: str, size: int) -> ImageFont.FreeTypeFont:
    for candidate in (path, FONT_FALLBACK):
        if os.path.isfile(candidate):
            return ImageFont.truetype(candidate, size)
    return ImageFont.load_default()


def make_background() -> Image.Image:
    img = Image.new("RGB", (SIZE, SIZE))
    pixels = img.load()
    for y in range(SIZE):
        for x in range(SIZE):
            dx = (x - SIZE / 2) / (SIZE / 2)
            dy = (y - SIZE / 2) / (SIZE / 2)
            dist = min(1.0, (dx * dx + dy * dy) ** 0.5)
            shade = int(26 - 18 * dist)
            red = max(8, shade + 8)
            green = max(4, shade // 3)
            blue = max(6, shade // 4)
            pixels[x, y] = (red, green, blue)
    return img


def draw_skull(img: Image.Image) -> None:
    icon = Image.open(ICON).convert("RGBA").resize((250, 250), Image.LANCZOS)
    glow = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    glow_draw = ImageDraw.Draw(glow)
    glow_draw.ellipse((116, 62, 396, 342), fill=(220, 40, 44, 90))
    glow = glow.filter(ImageFilter.GaussianBlur(34))
    img.paste(glow, (0, 0), glow)
    img.paste(icon, ((SIZE - 250) // 2, 72), icon)


def main() -> None:
    img = make_background()
    draw_skull(img)
    d = ImageDraw.Draw(img)

    d.rectangle((12, 12, SIZE - 13, SIZE - 13), outline=(224, 179, 74, 255), width=3)
    d.rectangle((20, 20, SIZE - 21, SIZE - 21), outline=(120, 32, 36, 255), width=1)

    def centered(text: str, y: int, f: ImageFont.FreeTypeFont, fill=(240, 232, 214)) -> None:
        box = d.textbbox((0, 0), text, font=f)
        d.text(((SIZE - (box[2] - box[0])) / 2, y), text, font=f, fill=fill)

    centered("LAMPYSTAR'S", 350, font(FONT_BOLD, 26), (224, 179, 74))
    centered("BOSS RUSH", 382, font(FONT_BOLD, 64), (248, 240, 224))
    centered("首领连战模式", 438, font(FONT_CN, 24), (224, 179, 74))
    centered("Slay the Spire 2  ·  A9 Boss Arena", 480, font(FONT_BOLD, 14), (196, 184, 166))

    d.text((SIZE - 64, SIZE - 34), "v0.3.1", font=font(FONT_BOLD, 13), fill=(160, 148, 132))

    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    img.save(OUT)
    print(f"wrote {OUT} {os.path.getsize(OUT)} B")


if __name__ == "__main__":
    main()

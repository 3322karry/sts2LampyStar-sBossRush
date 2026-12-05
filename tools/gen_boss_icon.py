"""Generate the Boss Rush map-node icon (64x64 PNG + outline)."""
from __future__ import annotations

import os

from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT_DIR = os.path.join(ROOT, "assets", "images", "map")
SIZE = 64


def draw_boss_icon() -> Image.Image:
    img = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)

    # dark red disc with gold rim
    d.ellipse((2, 2, SIZE - 3, SIZE - 3), fill=(96, 22, 28, 255), outline=(224, 179, 74, 255), width=3)
    # inner highlight
    d.ellipse((7, 7, SIZE - 8, SIZE - 8), outline=(140, 38, 42, 255), width=1)

    bone = (242, 230, 201, 255)
    shadow = (40, 12, 14, 255)
    # skull cranium
    d.ellipse((17, 14, 47, 42), fill=bone)
    # jaw
    d.rounded_rectangle((22, 33, 42, 48), radius=4, fill=bone)
    # eye sockets
    d.ellipse((23, 24, 31, 33), fill=shadow)
    d.ellipse((33, 24, 41, 33), fill=shadow)
    # nose
    d.polygon([(32, 33), (29, 39), (35, 39)], fill=shadow)
    # teeth
    for x in (25, 29, 33, 37):
        d.line((x, 41, x, 47), fill=shadow, width=1)
    # horns / crown spikes
    d.polygon([(17, 18), (10, 8), (20, 13)], fill=(224, 179, 74, 255))
    d.polygon([(47, 18), (54, 8), (44, 13)], fill=(224, 179, 74, 255))
    return img


def draw_outline() -> Image.Image:
    img = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.ellipse((1, 1, SIZE - 2, SIZE - 2), outline=(255, 214, 112, 255), width=3)
    return img


def main() -> None:
    os.makedirs(OUT_DIR, exist_ok=True)
    draw_boss_icon().save(os.path.join(OUT_DIR, "map_boss.png"))
    draw_outline().save(os.path.join(OUT_DIR, "map_boss_outline.png"))
    print("wrote map_boss.png / map_boss_outline.png")


if __name__ == "__main__":
    main()

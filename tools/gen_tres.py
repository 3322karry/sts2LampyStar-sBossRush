"""Generate embedded-RGBA ImageTexture .tres files from PNGs under assets/.

Godot cannot load bare PNGs from a mod PCK (there is no .import metadata), so
map icons used through res:// must be embedded resources.

Run: python -X utf8 tools/gen_tres.py
"""
from __future__ import annotations

import os

from PIL import Image

ROOT = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "assets")

TEMPLATE = '''[gd_resource type="ImageTexture" load_steps=2 format=3]

[sub_resource type="Image" id="Image_1"]
data = {{
"data": PackedByteArray({data}),
"format": "RGBA8",
"width": {width},
"height": {height},
"mipmaps": false
}}

[resource]
image = SubResource("Image_1")
'''


def write_tres(png_path: str, tres_path: str) -> None:
    img = Image.open(png_path).convert("RGBA")
    payload = ", ".join(str(b) for b in img.tobytes())
    with open(tres_path, "w", encoding="utf-8", newline="\n") as handle:
        handle.write(TEMPLATE.format(data=payload, width=img.width, height=img.height))


def main() -> None:
    generated = 0
    for dirpath, _dirs, files in os.walk(ROOT):
        for name in files:
            if not name.lower().endswith(".png"):
                continue
            png = os.path.join(dirpath, name)
            tres = os.path.splitext(png)[0] + ".tres"
            if os.path.isfile(tres) and os.path.getmtime(tres) >= os.path.getmtime(png):
                continue
            write_tres(png, tres)
            generated += 1
            print(f"tres {os.path.relpath(tres, ROOT)}")
    print(f"generated {generated} .tres file(s)")


if __name__ == "__main__":
    main()

"""Assemble dist/LampyStarBossRush: DLL + manifest + PCK (staged assets).

Run after `dotnet build -c Release`. The PCK layout is:

    LampyStarBossRush/
      localization/ui/eng.json
      localization/ui/zhs.json
      ...

so C# resource paths are `res://LampyStarBossRush/...`.
"""
from __future__ import annotations

import os
import shutil
import struct
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MOD_ID = "LampyStarBossRush"
DLL = os.path.join(ROOT, "bin", "Release", "net9.0", f"{MOD_ID}.dll")
MANIFEST = os.path.join(ROOT, f"{MOD_ID}.json")
DIST = os.path.join(ROOT, "dist", MOD_ID)
PCK_BASE = os.path.join(ROOT, "build", "pck_root")
PCK_ROOT = os.path.join(PCK_BASE, MOD_ID)
PCK = os.path.join(DIST, f"{MOD_ID}.pck")


def stage_assets() -> list[str]:
    if os.path.isdir(PCK_ROOT):
        shutil.rmtree(PCK_ROOT)
    source = os.path.join(ROOT, "assets")
    staged: list[str] = []
    if not os.path.isdir(source):
        os.makedirs(PCK_ROOT, exist_ok=True)
        return staged
    for dirpath, _dirs, files in os.walk(source):
        for name in sorted(files):
            full = os.path.join(dirpath, name)
            rel = os.path.relpath(full, source).replace("\\", "/")
            target = os.path.join(PCK_ROOT, rel)
            os.makedirs(os.path.dirname(target), exist_ok=True)
            shutil.copy2(full, target)
            staged.append(rel)
    return sorted(staged)


def build_pck(root: str, out: str) -> int:
    entries = []
    for dirpath, _dirs, files in os.walk(root):
        for name in sorted(files):
            full = os.path.join(dirpath, name)
            rel = os.path.relpath(full, root).replace("\\", "/")
            with open(full, "rb") as handle:
                entries.append(("res://" + rel, handle.read()))
    entries.sort(key=lambda item: item[0])

    header = bytearray(112)
    header[0:4] = b"GDPC"
    # pack format 3, Godot 4.5.1, flags 2 (directory-relative paths)
    struct.pack_into("<IIIII", header, 4, 3, 4, 5, 1, 2)

    body = bytearray()
    index = []
    offset = 0
    for rel, data in entries:
        padded = (len(data) + 3) & ~3
        index.append((rel, offset, len(data)))
        body += data + b"\x00" * (padded - len(data))
        offset += padded

    files_base = 112
    data_offset = files_base
    pack_size = data_offset + len(body)

    index_size = 4
    for rel, _o, _s in index:
        # path length + padded path + offset (8) + size (8) + md5 (16) + flags (4)
        index_size += 4 + ((len(rel.encode()) + 3) & ~3) + 16 + 16 + 4

    struct.pack_into("<QQ", header, 24, data_offset, pack_size)
    struct.pack_into("<QQ", header, 40, pack_size, index_size)

    blob = bytearray(header) + body
    blob += struct.pack("<I", len(index))
    for rel, file_offset, size in index:
        raw = rel.encode()
        padded = (len(raw) + 3) & ~3
        blob += struct.pack("<I", padded)
        blob += raw + b"\x00" * (padded - len(raw))
        blob += struct.pack("<QQ", file_offset, size)
        blob += b"\x00" * 16
        blob += b"\x00" * 4

    with open(out, "wb") as handle:
        handle.write(blob)
    return len(entries)


def main() -> int:
    for path in (DLL, MANIFEST):
        if not os.path.isfile(path):
            print(f"missing input: {path}", file=sys.stderr)
            return 1

    staged = stage_assets()
    os.makedirs(DIST, exist_ok=True)
    shutil.copy2(DLL, os.path.join(DIST, f"{MOD_ID}.dll"))
    shutil.copy2(MANIFEST, os.path.join(DIST, f"{MOD_ID}.json"))
    count = build_pck(PCK_BASE, PCK)

    print(f"staged {len(staged)} asset(s):")
    for rel in staged:
        print(f"  {MOD_ID}/{rel}")
    print(f"pck {os.path.basename(PCK)} {os.path.getsize(PCK)} B ({count} files)")
    print(f"dist -> {DIST}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())

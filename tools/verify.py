"""Offline checks for the packaged mod. Exit code 0 = all checks passed."""
from __future__ import annotations

import json
import os
import struct
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MOD_ID = "LampyStarBossRush"
DIST = os.path.join(ROOT, "dist", MOD_ID)
PCK = os.path.join(DIST, f"{MOD_ID}.pck")
MANIFEST = os.path.join(DIST, f"{MOD_ID}.json")
DLL = os.path.join(DIST, f"{MOD_ID}.dll")

REQUIRED_PCK_FILES = {
    f"{MOD_ID}/localization/ui/eng.json",
    f"{MOD_ID}/localization/ui/zhs.json",
}


def normalize(name: str) -> str:
    return name[len("res://"):] if name.startswith("res://") else name


def read_pck_entries(path: str) -> dict[str, int]:
    size = os.path.getsize(path)
    with open(path, "rb") as handle:
        header = handle.read(112)
        if header[0:4] != b"GDPC":
            raise ValueError("not a GDPC pck")
        index_size = struct.unpack_from("<Q", header, 48)[0]
        pack_size = struct.unpack_from("<Q", header, 40)[0]
        if pack_size + index_size != size:
            raise ValueError(f"size mismatch: header {pack_size}+{index_size} != file {size}")
        handle.seek(pack_size)
        count = struct.unpack("<I", handle.read(4))[0]
        entries: dict[str, int] = {}
        for _ in range(count):
            (name_len,) = struct.unpack("<I", handle.read(4))
            raw = handle.read(name_len)
            name = raw.rstrip(b"\x00").decode("utf-8")
            offset, length = struct.unpack("<QQ", handle.read(16))
            handle.read(16 + 4)  # md5 + flags
            entries[name] = length
            if offset + length > pack_size:
                raise ValueError(f"entry out of bounds: {name}")
        return entries


def main() -> int:
    errors: list[str] = []
    for label, path in (("dll", DLL), ("manifest", MANIFEST), ("pck", PCK)):
        if not os.path.isfile(path):
            errors.append(f"missing {label}: {path}")
    if errors:
        print("\n".join(errors), file=sys.stderr)
        return 1

    manifest = json.load(open(MANIFEST, encoding="utf-8"))
    if manifest.get("id") != MOD_ID:
        errors.append(f"manifest id {manifest.get('id')!r} != {MOD_ID!r}")
    if not manifest.get("version"):
        errors.append("manifest version is empty")
    deps = {d.get("id"): d.get("min_version") for d in manifest.get("dependencies", [])}
    if "STS2-RitsuLib" not in deps:
        errors.append("manifest is missing STS2-RitsuLib dependency")
    if manifest.get("has_pck") and not os.path.isfile(PCK):
        errors.append("manifest has_pck=true but pck is missing")

    entries = {normalize(name): size for name, size in read_pck_entries(PCK).items()}
    missing = REQUIRED_PCK_FILES - set(entries)
    if missing:
        errors.append("pck missing: " + ", ".join(sorted(missing)))
    for name in entries:
        if name.startswith("/") or ".." in name.split("/"):
            errors.append(f"unsafe pck path: {name}")

    print(f"dll      {os.path.getsize(DLL)} B")
    print(f"manifest {manifest.get('id')} {manifest.get('version')} (RitsuLib >= {deps.get('STS2-RitsuLib')})")
    print(f"pck      {os.path.getsize(PCK)} B / {len(entries)} files")
    for name in sorted(entries):
        print(f"  {name} ({entries[name]} B)")

    if errors:
        print("\nFAILED:", file=sys.stderr)
        for error in errors:
            print(f"  - {error}", file=sys.stderr)
        return 1
    print("all checks passed")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())

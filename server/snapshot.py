#!/usr/bin/env python3
"""Offline Ubuntu backup and restore. The destination must be a new directory."""
import argparse
import fcntl
import hashlib
import json
import os
from pathlib import Path
import shutil
import tempfile


COLLECTIONS = "users settings applications certificates events logs market messages news orders resources".split()


def inventory(root):
    hashes = {}
    for name in ("data", "uploads"):
        folder = root / name
        if folder.is_symlink() or not folder.is_dir():
            raise ValueError("Missing or linked directory: " + name)
        for item in folder.rglob("*"):
            if item.is_symlink() or not (item.is_file() or item.is_dir()):
                raise ValueError("Links and special files are unsupported")
            rel = item.relative_to(root).as_posix()
            if rel == "data/.lock":
                continue
            if rel == "data/.transaction.json":
                raise ValueError("Restart the server to recover its journal before backup")
            if item.is_dir():
                hashes[rel] = None
            else:
                with item.open("rb") as stream:
                    hashes[rel] = hashlib.file_digest(stream, "sha256").hexdigest()
    for name in COLLECTIONS:
        obj = json.loads((root / "data" / (name + ".json")).read_text(encoding="utf-8-sig"))
        if name == "settings":
            if not isinstance(obj, dict) or not obj:
                raise ValueError("Invalid settings")
        elif not isinstance(obj, list) or not all(isinstance(row, dict) for row in obj):
            raise ValueError("Invalid collection: " + name)
    return hashes


def transfer(action, source, dest):
    if source.is_symlink() or dest.is_symlink() or dest.exists():
        raise ValueError("Use an unlinked source and a new destination")
    source = source.resolve(strict=True)
    dest = dest.resolve()
    if dest.is_relative_to(source):
        raise ValueError("Destination must be outside the source")
    lock = source / "data/.lock"
    if (source / "data").is_symlink() or lock.is_symlink():
        raise ValueError("Linked data or lock")
    manifest = source / "sha256.json"
    if action == "restore" and (manifest.is_symlink() or not manifest.is_file()):
        raise ValueError("Missing or linked manifest")
    with (lock.open("ab") if action == "backup" else manifest.open("rb")) as handle:
        fcntl.flock(handle, fcntl.LOCK_EX | fcntl.LOCK_NB)
        entries = inventory(source)
        if action == "restore" and json.load(handle) != entries:
            raise ValueError("Backup checksum mismatch")
        with tempfile.TemporaryDirectory(dir=dest.parent) as temp:
            stage = Path(temp) / "runtime"
            for folder in ("data", "uploads"):
                (stage / folder).mkdir(parents=True)
            # Paths come from the filesystem, never from the manifest.
            for rel, digest in entries.items():
                if digest is None:
                    (stage / rel).mkdir(exist_ok=True, parents=True)
                else:
                    (stage / rel).parent.mkdir(exist_ok=True, parents=True)
                    shutil.copyfile(source / rel, stage / rel)
            if inventory(stage) != entries:
                raise ValueError("Copied files failed verification")
            if action == "backup":
                (stage / "sha256.json").write_text(json.dumps(entries, sort_keys=True))
            if dest.exists() or dest.is_symlink():
                raise FileExistsError(dest)
            stage.rename(dest)


if __name__ == "__main__":
    os.umask(0o077)
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=("backup", "restore"))
    parser.add_argument("source", type=Path)
    parser.add_argument("destination", type=Path)
    args = parser.parse_args()
    try:
        transfer(args.action, args.source, args.destination)
    except BlockingIOError:
        parser.error("Runtime is busy. Stop the server first.")
    except (ValueError, OSError) as error:
        parser.error(str(error))

#!/usr/bin/env python3
"""Generate cover thumbnails for all algorithm pages and wire frontmatter."""

from __future__ import annotations

import hashlib
import math
import os
import re
from pathlib import Path
from typing import Dict, List, Tuple

from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parent.parent
ALGO_CONTENT_DIR = ROOT / "content" / "algorithms"
COVERS_DIR = ROOT / "static" / "algorithms" / "covers"

WIDTH = 960
HEIGHT = 320

# Category palettes: (bg_top, bg_bottom, accent, label)
PALETTES: Dict[str, Tuple[Tuple[int, int, int], Tuple[int, int, int], Tuple[int, int, int], str]] = {
    "Sorting": ((11, 25, 44), (26, 54, 93), (56, 189, 248), "SORTING & SELECTION"),
    "Graphs": ((7, 30, 34), (15, 61, 62), (52, 211, 153), "GRAPHS & PATHFINDING"),
    "Compression": ((24, 18, 43), (49, 34, 87), (167, 139, 250), "COMPRESSION & CODING"),
    "Optimization": ((34, 21, 9), (71, 41, 14), (251, 191, 36), "OPTIMIZATION & SEARCH"),
    "Data Structures": ((8, 32, 50), (19, 59, 92), (34, 211, 238), "TREES & DATA STRUCTURES"),
    "Numerical": ((35, 12, 24), (74, 24, 49), (251, 113, 133), "NUMERICAL & SIGNAL"),
    "Foundations": ((20, 24, 36), (38, 46, 69), (245, 158, 11), "FOUNDATIONS & PARADIGMS"),
    "Systems": ((13, 27, 42), (27, 58, 75), (45, 212, 191), "SYSTEMS & SCHEDULING"),
    "Hub": ((10, 17, 40), (28, 37, 65), (96, 165, 250), "ALGORITHMS REFERENCE"),
}

TAG_TO_CATEGORY = {
    "Sorting": "Sorting",
    "Graphs": "Graphs",
    "Pathfinding": "Graphs",
    "Compression": "Compression",
    "Encoding": "Compression",
    "Audio": "Compression",
    "Optimization": "Optimization",
    "AI": "Optimization",
    "Greedy": "Optimization",
    "Dynamic Programming": "Optimization",
    "Data Structures": "Data Structures",
    "Searching": "Data Structures",
    "Trees": "Data Structures",
    "Numerical": "Numerical",
    "Linear Algebra": "Numerical",
    "Signal Processing": "Numerical",
    "Mathematics": "Numerical",
    "Computer Vision": "Numerical",
    "Machine Learning": "Numerical",
    "Graphics": "Numerical",
    "Foundations": "Foundations",
    "Divide and Conquer": "Foundations",
    "SAT": "Foundations",
    "Number Theory": "Foundations",
    "Security": "Foundations",
    "Validation": "Foundations",
    "Systems": "Systems",
    "Concurrency": "Systems",
    "Networking": "Systems",
    "Scheduling": "Systems",
}

GUIDE_SLUGS = {
    "sorting-and-selection": "Sorting",
    "graph-and-pathfinding": "Graphs",
    "compression-and-encoding": "Compression",
    "optimization-and-metaheuristics": "Optimization",
    "searching-trees-and-data-structures": "Data Structures",
    "numerical-signal-and-vision": "Numerical",
    "paradigms-and-foundations": "Foundations",
    "scheduling-and-concurrency": "Systems",
}


def load_font(size: int, mono: bool = False, bold: bool = False) -> ImageFont.FreeTypeFont:
    candidates = (
        ["/System/Library/Fonts/SFNSMono.ttf", "/System/Library/Fonts/Menlo.ttc"]
        if mono
        else (
            ["/System/Library/Fonts/Supplemental/Arial Bold.ttf", "/System/Library/Fonts/HelveticaNeue.ttc", "/System/Library/Fonts/SFNS.ttf"]
            if bold
            else ["/System/Library/Fonts/SFNS.ttf", "/System/Library/Fonts/HelveticaNeue.ttc", "/System/Library/Fonts/Supplemental/Arial.ttf"]
        )
    )
    for path in candidates:
        if os.path.exists(path):
            try:
                return ImageFont.truetype(path, size=size)
            except OSError:
                continue
    return ImageFont.load_default()


def parse_frontmatter(text: str) -> Tuple[str, str, str, List[str]]:
    """Return (frontmatter_block, title, description, tags)."""
    match = re.match(r"^---\n(.*?)\n---\n(.*)$", text, re.DOTALL)
    if not match:
        return "", "", "", []
    fm = match.group(1)
    title_m = re.search(r'^title:\s*"(.*)"\s*$', fm, re.M)
    desc_m = re.search(r'^description:\s*"(.*)"\s*$', fm, re.M)
    tags_m = re.search(r"^tags:\s*\[(.*?)\]\s*$", fm, re.M)

    title = title_m.group(1).replace('\\"', '"') if title_m else ""
    desc = desc_m.group(1).replace('\\"', '"') if desc_m else ""
    tags: List[str] = []
    if tags_m:
        tags = [t.strip().strip("\"'") for t in tags_m.group(1).split(",") if t.strip()]
    return fm, title, desc, tags


def pick_category(slug: str, tags: List[str]) -> str:
    if slug == "_index":
        return "Hub"
    if slug in GUIDE_SLUGS:
        return GUIDE_SLUGS[slug]
    for tag in tags:
        if tag in TAG_TO_CATEGORY:
            return TAG_TO_CATEGORY[tag]
    return "Foundations"


def make_gradient(top: Tuple[int, int, int], bottom: Tuple[int, int, int]) -> Image.Image:
    img = Image.new("RGB", (WIDTH, HEIGHT))
    draw = ImageDraw.Draw(img)
    for y in range(HEIGHT):
        t = y / (HEIGHT - 1)
        r = int(top[0] * (1 - t) + bottom[0] * t)
        g = int(top[1] * (1 - t) + bottom[1] * t)
        b = int(top[2] * (1 - t) + bottom[2] * t)
        draw.line([(0, y), (WIDTH, y)], fill=(r, g, b))
    return img


def draw_motif(draw: ImageDraw.ImageDraw, category: str, accent: Tuple[int, int, int], seed: int) -> None:
    """Draw a subtle geometric algorithmic motif on the right side."""
    muted = (accent[0] // 3 + 20, accent[1] // 3 + 25, accent[2] // 3 + 35)
    ox, oy = 650, 40

    # Subtle grid dots in background of right panel
    for gx in range(ox - 20, WIDTH - 20, 28):
        for gy in range(24, HEIGHT - 24, 28):
            draw.ellipse([gx - 1, gy - 1, gx + 1, gy + 1], fill=muted)

    if category == "Sorting":
        bars = 12
        for i in range(bars):
            h = 30 + int(((i + 1) / bars) * 180)
            if (seed + i) % 5 == 0:
                h = max(35, h - 25)
            x0 = ox + i * 22
            y0 = HEIGHT - 50 - h
            color = accent if i in (bars - 1, (seed % (bars - 2))) else muted
            draw.rounded_rectangle([x0, y0, x0 + 14, HEIGHT - 50], radius=4, fill=color)

    elif category == "Graphs":
        pts = [
            (ox + 20, 160),
            (ox + 90, 80),
            (ox + 110, 220),
            (ox + 185, 115),
            (ox + 200, 240),
            (ox + 265, 155),
        ]
        edges = [(0, 1), (0, 2), (1, 3), (2, 4), (1, 2), (3, 5), (4, 5), (2, 3)]
        active = {(0, 1), (1, 3), (3, 5)}
        for a, b in edges:
            col = accent if (a, b) in active else muted
            w = 3 if (a, b) in active else 2
            draw.line([pts[a], pts[b]], fill=col, width=w)
        for idx, (px, py) in enumerate(pts):
            col = accent if idx in (0, 1, 3, 5) else muted
            draw.ellipse([px - 9, py - 9, px + 9, py + 9], fill=col)

    elif category == "Compression":
        for row in range(5):
            y = 58 + row * 44
            segments = 4 + ((seed + row) % 3)
            x = ox + 10
            for s in range(segments):
                w = 24 + ((seed * (s + 1) + row * 7) % 44)
                if x + w > WIDTH - 35:
                    break
                col = accent if (row + s) % 3 == 0 else muted
                draw.rounded_rectangle([x, y, x + w, y + 24], radius=5, fill=col)
                x += w + 10

    elif category == "Optimization":
        prev = None
        for step in range(45):
            x = ox + step * 6
            phase = (seed % 7) * 0.3
            y = int(170 - 95 * math.exp(-((step - 24) ** 2) / 140) + 18 * math.sin(step * 0.35 + phase))
            if prev:
                draw.line([prev, (x, y)], fill=accent, width=3)
            prev = (x, y)
        # Target minimum marker
        mx = ox + 24 * 6
        my = int(170 - 95 + 18 * math.sin(24 * 0.35 + (seed % 7) * 0.3))
        draw.ellipse([mx - 8, my - 8, mx + 8, my + 8], outline=accent, width=3)

    elif category == "Data Structures":
        nodes = [
            (ox + 140, 68),
            (ox + 75, 145),
            (ox + 205, 145),
            (ox + 40, 225),
            (ox + 110, 225),
            (ox + 170, 225),
            (ox + 240, 225),
        ]
        links = [(0, 1), (0, 2), (1, 3), (1, 4), (2, 5), (2, 6)]
        for a, b in links:
            draw.line([nodes[a], nodes[b]], fill=muted, width=3)
        highlight = seed % len(nodes)
        for idx, (nx, ny) in enumerate(nodes):
            col = accent if idx in (0, highlight) else muted
            draw.ellipse([nx - 12, ny - 12, nx + 12, ny + 12], fill=col)

    elif category == "Numerical":
        for wave_idx, amp in enumerate((65, 35)):
            prev = None
            col = accent if wave_idx == 0 else muted
            for step in range(55):
                x = ox + step * 5
                y = int(160 + amp * math.sin(step * 0.22 + wave_idx * 1.1 + (seed % 5) * 0.4))
                if prev:
                    draw.line([prev, (x, y)], fill=col, width=3 if wave_idx == 0 else 2)
                prev = (x, y)

    elif category == "Systems":
        for lane in range(4):
            y = 66 + lane * 48
            draw.line([(ox, y + 12), (WIDTH - 35, y + 12)], fill=muted, width=2)
            x = ox + ((seed * (lane + 3)) % 40)
            for blk in range(3):
                w = 45 + ((seed + blk * 17 + lane * 11) % 35)
                if x + w > WIDTH - 35:
                    break
                col = accent if (lane + blk) % 2 == 0 else muted
                draw.rounded_rectangle([x, y, x + w, y + 24], radius=6, fill=col)
                x += w + 22

    else:  # Foundations / Hub
        cx, cy = ox + 140, HEIGHT // 2
        for idx, size in enumerate((105, 76, 48, 22)):
            col = accent if idx % 2 == 0 else muted
            draw.rounded_rectangle([cx - size, cy - size, cx + size, cy + size], radius=10, outline=col, width=3)


def wrap_text(draw: ImageDraw.ImageDraw, text: str, font: ImageFont.FreeTypeFont, max_width: int, max_lines: int) -> List[str]:
    words = text.split()
    lines: List[str] = []
    current = ""
    for word in words:
        trial = f"{current} {word}".strip()
        bbox = draw.textbbox((0, 0), trial, font=font)
        if bbox[2] - bbox[0] <= max_width:
            current = trial
        else:
            if current:
                lines.append(current)
            current = word
            if len(lines) == max_lines:
                break
    if current and len(lines) < max_lines:
        lines.append(current)

    # Ellipsize last line if text was truncated
    joined = " ".join(lines)
    if len(joined) < len(text) and lines:
        last = lines[-1]
        while last:
            trial = last + "…"
            bbox = draw.textbbox((0, 0), trial, font=font)
            if bbox[2] - bbox[0] <= max_width:
                lines[-1] = trial
                break
            last = last[:-1].rstrip()
    return lines


def render_cover(slug: str, title: str, desc: str, category: str, out_path: Path) -> None:
    top, bottom, accent, badge_text = PALETTES[category]
    img = make_gradient(top, bottom)
    draw = ImageDraw.Draw(img)

    seed = int(hashlib.md5(slug.encode("utf-8")).hexdigest()[:8], 16)
    draw_motif(draw, category, accent, seed)

    # Accent left bar
    draw.rectangle([0, 0, 8, HEIGHT], fill=accent)

    # Category pill
    badge_font = load_font(15, mono=True, bold=True)
    badge_box = draw.textbbox((0, 0), badge_text, font=badge_font)
    bw = badge_box[2] - badge_box[0] + 24
    bh = 30
    bx, by = 52, 42
    draw.rounded_rectangle([bx, by, bx + bw, by + bh], radius=6, outline=accent, width=2)
    draw.text((bx + 12, by + 6), badge_text, font=badge_font, fill=accent)

    # Title (auto-size to fit cleanly in 1-2 lines within left 560px)
    max_text_w = 550
    title_font = load_font(44, bold=True)
    title_lines = wrap_text(draw, title, title_font, max_text_w, 2)
    if len(" ".join(title_lines)) < len(title):
        title_font = load_font(36, bold=True)
        title_lines = wrap_text(draw, title, title_font, max_text_w, 2)

    ty = 94
    for line in title_lines:
        draw.text((52, ty), line, font=title_font, fill=(248, 250, 252))
        ty += 48 if title_font.size >= 40 else 42

    # Description
    if desc:
        desc_font = load_font(19)
        desc_lines = wrap_text(draw, desc, desc_font, max_text_w, 2)
        dy = max(ty + 10, 198)
        for line in desc_lines:
            draw.text((52, dy), line, font=desc_font, fill=(203, 213, 225))
            dy += 26

    # Footer label
    footer_font = load_font(14, mono=True)
    draw.text((52, HEIGHT - 36), "CodeFryDev · Algorithms", font=footer_font, fill=(148, 163, 184))

    out_path.parent.mkdir(parents=True, exist_ok=True)
    img.save(out_path, format="PNG", optimize=True)


def update_frontmatter_cover(md_path: Path, cover_rel_path: str, alt_text: str) -> bool:
    text = md_path.read_text(encoding="utf-8")
    match = re.match(r"^---\n(.*?)\n---\n(.*)$", text, re.DOTALL)
    if not match:
        return False
    fm, body = match.group(1), match.group(2)

    safe_alt = alt_text.replace('"', '\\"')
    cover_block = f'cover:\n    image: "{cover_rel_path}"\n    alt: "{safe_alt}"'

    # Replace existing cover block if present, otherwise append before closing ---
    if re.search(r"^cover:\s*\n(?:\s+.*\n?)*", fm, re.M):
        new_fm = re.sub(r"^cover:\s*\n(?:\s+.*\n?)*", cover_block + "\n", fm, flags=re.M).rstrip("\n")
    else:
        new_fm = fm.rstrip("\n") + "\n" + cover_block

    new_text = f"---\n{new_fm}\n---\n{body}"
    if new_text != text:
        md_path.write_text(new_text, encoding="utf-8")
        return True
    return False


def main() -> None:
    md_files = sorted(ALGO_CONTENT_DIR.glob("*.md"))
    generated = 0
    updated = 0

    for md_path in md_files:
        slug = md_path.stem
        img_name = "index.png" if slug == "_index" else f"{slug}.png"
        out_path = COVERS_DIR / img_name
        cover_rel = f"algorithms/covers/{img_name}"

        text = md_path.read_text(encoding="utf-8")
        _, title, desc, tags = parse_frontmatter(text)
        if not title:
            title = slug.replace("-", " ").title()

        category = pick_category(slug, tags)
        render_cover(slug, title, desc, category, out_path)
        generated += 1

        alt = f"{title} algorithm thumbnail" if slug != "_index" else "Algorithms Reference thumbnail"
        if update_frontmatter_cover(md_path, cover_rel, alt):
            updated += 1

    print(f"Generated {generated} cover images in {COVERS_DIR}")
    print(f"Updated frontmatter in {updated} markdown files")


if __name__ == "__main__":
    main()

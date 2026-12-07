"""Draws package/thunderstore/icon.png (256x256, the size Thunderstore asks for)."""
from pathlib import Path

from PIL import Image, ImageDraw

S, K = 256, 4  # drawn at 4x and scaled down, for smooth edges
INK = (10, 12, 16, 255)
img = Image.new("RGBA", (S * K, S * K), (38, 44, 52, 255))
d = ImageDraw.Draw(img)


def xy(pts):
    return [(x * K, y * K) for x, y in pts]


def shape(pts, color):
    d.polygon(xy(pts), fill=color, outline=INK, width=5 * K)


def disc(cx, cy, rx, color, ry=None):
    ry = rx if ry is None else ry
    d.ellipse(xy([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=color, outline=INK, width=5 * K)


# map grid
for i in range(0, S, 32):
    d.line(xy([(i, 0), (i, S)]), fill=(52, 60, 70, 255), width=2 * K)
    d.line(xy([(0, i), (S, i)]), fill=(52, 60, 70, 255), width=2 * K)

SPIRIT = (130, 230, 196, 255)
WHITE = (236, 239, 244, 255)

# paw print: one pad, four toes (bear, moose, wolf, boar)
disc(128, 164, 40, SPIRIT, ry=34)
for x, y in ((82, 120), (110, 84), (146, 84), (174, 120)):
    disc(x, y, 16, SPIRIT, ry=21)

# spirit sparkle
x, y, r = 204, 46, 26
q = r * 0.34
shape([(x, y - r), (x + q, y - q), (x + r, y), (x + q, y + q), (x, y + r), (x - q, y + q), (x - r, y), (x - q, y - q)],
      (214, 252, 238, 255))

# pick one: selector arrows either side
for side in (-1, 1):
    shape([(128 + side * 112, 128), (128 + side * 80, 96), (128 + side * 80, 160)], WHITE)

out = Path(__file__).resolve().parent.parent / "package" / "thunderstore" / "icon.png"
out.parent.mkdir(parents=True, exist_ok=True)
img.resize((S, S), Image.LANCZOS).save(out)
print(out)

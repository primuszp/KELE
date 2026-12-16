"""Rev C, helyfoglalás. Futtatás: python3 ellenorzes.py (csak standard könyvtár)."""
import csv
from itertools import combinations
from math import hypot, pi
from pathlib import Path

# Kocsikoordináták, mm. A marásoknál a teljes befoglaló téglalapot kizárjuk.
slots = {"W07": (97.7, 11, 12, 42), "W03": (108.5, 53.5, 28, 23)}
circles = {"W04": (155, 51, 6), **{f"H{i}": (x, y, 4.5) for i, (x, y) in
           enumerate([(23, 13), (168, 13), (23, 87), (168, 87)], 1)}}
plug = (147.73, 7.46, 12, 14)


def distance(a, b):
    x, y, w, h = a
    u, v, s, t = b
    return hypot(max(x-u-s, u-x-w, 0), max(y-v-t, v-y-h, 0))


def check(rows):
    boxes, gaps = {}, []
    for ref, _, _, *fields, group in rows:
        x, y, w, h, z = map(float, fields)
        if ref in boxes or not (w > 0 and h > 0 and z > 0):
            raise ValueError(ref)
        boxes[ref] = rect = (x, y, w, h)
        gaps += [(min(x-18, y-8, 173-x-w, 92-y-h), ref, "él"),
                 (70-16.6-z, ref, "fedél")]
        for name, other in slots.items():
            gaps.append((distance(rect, other), ref, name))
        for name, (u, v, r) in circles.items():
            gaps.append((distance(rect, (u, v, 0, 0))-r, ref, name))
    for a, b in combinations(boxes, 2):
        gaps.append((distance(boxes[a], boxes[b]), a, b))
    x, y, w, h = boxes['J9']
    if (round(x+w/2, 3), round(y+h/2, 3)) != (153.73, 14.46):
        raise ValueError('A J9 kikerült a próbadugó tengelyéből.')
    access = [(distance(plug, rect), 'ISP', ref) for ref, rect in boxes.items() if ref != 'J9']
    gaps += access
    bad = [g for g in gaps if g[0] < 0.5 - 1e-6]
    if bad:
        raise ValueError(bad)
    area = 155*84 - 12*42 - 28*23 + (4-pi)*(3**2+6.5**2) - pi*(6**2+4*1.6**2)
    used = sum(w*h for x,y,w,h in boxes.values())
    print(f'{len(boxes)} hely, {used:.1f} mm² befoglaló / {area:.1f} mm² hordozó ({100*used/area:.1f}%)')
    for title, (gap, a, b) in [('Minimum', min(gaps)), ('ISP más alkatrésztől', min(access))]:
        print(f'{title} {gap:.2f} mm ({a}, {b})')


if __name__ == '__main__':
    with Path(__file__).with_name('helyigeny.csv').open(encoding='utf-8-sig') as source:
        rows = csv.reader(source, delimiter=';')
        next(rows)
        check(rows)

#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import json, re, sys, math
import xml.etree.ElementTree as ET

SVG_NS = "{http://www.w3.org/2000/svg}"

def tag(el):
    return el.tag[len(SVG_NS):] if el.tag.startswith(SVG_NS) else el.tag

def parse_color(c):
    if not c: return None
    c = c.strip()
    if c in ("none", "transparent"): return None
    return c

def text_width(s, fs):
    w = 0.0
    for ch in s:
        if ord(ch) > 0x2E80:  # CJK
            w += fs * 1.0
        elif ch == ' ':
            w += fs * 0.25
        else:
            w += fs * 0.52
    return w

class Conv:
    def __init__(self):
        self.elems = []
        self.counter = 0

    def id(self, pfx):
        self.counter += 1
        return f"{pfx}{self.counter}"

    def tf(self, pt, tfstack):
        x, y = pt
        for scale, ox, oy in reversed(tfstack):
            x = x * scale + ox
            y = y * scale + oy
        return (x, y)

    def add_text(self, x, y, s, fs, color, anchor, tfstack, weight_bold):
        X, Y = self.tf((x, y), tfstack)
        scale = 1.0
        for sc, _, _ in tfstack:
            scale *= sc
        fs_eff = max(8.0, fs * scale)
        w = text_width(s, fs_eff)
        lines = s.split("\n")
        lh = fs_eff * 1.45
        h = lh * len(lines)
        ty = Y - fs_eff  # baseline -> top
        # 实测：create 会套用 textAlign 并按锚点排文本框（left→x左边缘 / center→x中心 / right→x右边缘）
        # 故把 SVG 的 text-anchor 原样映射到 textAlign，x 原样送入，由 Excalidraw 自行排布
        align = {"middle": "center", "end": "right"}.get(anchor, "left")
        self.elems.append({
            "id": self.id("t"),
            "type": "text",
            "x": round(X, 1),
            "y": round(ty, 1),
            "width": round(w, 1),
            "height": round(h, 1),
            "text": s,
            "fontSize": round(fs_eff, 1),
            "strokeColor": color,
            "fontFamily": 2,
            "textAlign": align,
        })

    def add_rect(self, x, y, w, h, fill, stroke, rx, dashed, sw, tfstack):
        X, Y = self.tf((x, y), tfstack)
        scale = 1.0
        for sc, _, _ in tfstack:
            scale *= sc
        W = w * scale
        H = h * scale
        e = {
            "id": self.id("r"),
            "type": "rectangle",
            "x": round(X, 1),
            "y": round(Y, 1),
            "width": round(W, 1),
            "height": round(H, 1),
        }
        if fill:
            e["backgroundColor"] = fill
            e["fillStyle"] = "solid"
        if stroke:
            e["strokeColor"] = stroke
            e["strokeWidth"] = max(1.0, round(sw * scale, 1))
            if rx and rx > 0:
                e["roundness"] = {"type": 3, "value": 16}
        else:
            e["strokeColor"] = "#ffffff"
            e["strokeWidth"] = 0
        if dashed:
            e["strokeStyle"] = "dashed"
        self.elems.append(e)

    def add_seg(self, x1, y1, x2, y2, color, sw, dashed, head_s, head_e, tfstack):
        P1 = self.tf((x1, y1), tfstack)
        P2 = self.tf((x2, y2), tfstack)
        scale = 1.0
        for sc, _, _ in tfstack:
            scale *= sc
        minx = min(P1[0], P2[0]); miny = min(P1[1], P2[1])
        maxx = max(P1[0], P2[0]); maxy = max(P1[1], P2[1])
        e = {
            "id": self.id("a"),
            "type": "arrow",
            "x": round(minx, 1),
            "y": round(miny, 1),
            "width": round(maxx - minx, 1),
            "height": round(maxy - miny, 1),
            "points": [
                [round(P1[0] - minx, 1), round(P1[1] - miny, 1)],
                [round(P2[0] - minx, 1), round(P2[1] - miny, 1)],
            ],
            "strokeColor": color,
            "strokeWidth": max(1.0, round(sw * scale, 1)),
            # Excalidraw 原生 arrowhead 只有空心大菱形/横杠，比 SVG 实心小三角 marker 显大；
            # 改为线本身不带原生箭头，箭头头另用实心三角线段自绘（见下方 marker_tris）。
            "startArrowhead": None,
            "endArrowhead": None,
        }
        if dashed:
            e["strokeStyle"] = "dashed"
        self.elems.append(e)
        self.marker_tris(P1, P2, head_s, head_e, color, scale)

    def marker_tris(self, P1, P2, head_s, head_e, color, scale):
        """按 SVG marker 尺寸（头宽~9px、高~9px，实心三角）在端点自绘箭头头。"""
        import math
        L = 9.0 * scale
        Wd = 9.0 * scale
        dx, dy = P2[0] - P1[0], P2[1] - P1[1]
        dist = math.hypot(dx, dy)
        if dist < 1e-6:
            return
        ux, uy = dx / dist, dy / dist   # 单位方向向量 P1->P2
        px, py = -uy, ux                # 垂直向量
        def tri(tip, u):
            base = (tip[0] - u[0] * L, tip[1] - u[1] * L)
            b1 = (base[0] + px * Wd / 2, base[1] + py * Wd / 2)
            b2 = (base[0] - px * Wd / 2, base[1] - py * Wd / 2)
            # Excalidraw 只填充闭合多边形；开放折线只画轮廓不填色。
            # 用 [b1, b2, tip, b1]（首尾闭合）+ strokeWidth=0 得到实心小三角。
            pts = [b1, b2, tip, b1]
            minx = min(p[0] for p in pts); miny = min(p[1] for p in pts)
            maxx = max(p[0] for p in pts); maxy = max(p[1] for p in pts)
            self.elems.append({
                "id": self.id("m"),
                "type": "line",
                "x": round(minx, 1),
                "y": round(miny, 1),
                "width": round(maxx - minx, 1),
                "height": round(maxy - miny, 1),
                "points": [[round(p[0] - minx, 1), round(p[1] - miny, 1)] for p in pts],
                "strokeColor": color,
                "backgroundColor": color,
                "fillStyle": "solid",
                "strokeWidth": 0,
            })
        if head_e:
            tri(P2, (ux, uy))
        if head_s:
            tri(P1, (-ux, -uy))

    def parse_path_mvl(self, d):
        toks = re.findall(r"[MLVH]|-?\d+(?:\.\d+)?", d)
        segs = []
        i = 0
        cmd = None
        cur = (0.0, 0.0)
        while i < len(toks):
            if toks[i] in ("M", "L", "V", "H"):
                cmd = toks[i]; i += 1
                continue
            if cmd in ("M", "L"):
                pt = (float(toks[i]), float(toks[i+1])); i += 2
            elif cmd == "V":
                pt = (cur[0], float(toks[i])); i += 1
            else:  # H
                pt = (float(toks[i]), cur[1]); i += 1
            if cmd != "M":
                segs.append((cur, pt))
            cur = pt
        return segs


def walk(el, conv, tfstack, inh=None):
    inh = inh or {}
    t = tag(el)
    if t == "svg":
        vb = el.get("viewBox")
        if vb and tfstack is not None or vb:
            x = float(el.get("x", 0)); y = float(el.get("y", 0))
            w = float(el.get("width", 0)); h = float(el.get("height", 0))
            if vb:
                _, _, vbw, vbh = [float(v) for v in vb.split()]
                scale = min(w / vbw, h / vbh)
                ox = x + (w - vbw * scale) / 2
                oy = y + (h - vbh * scale) / 2
                tfstack = tfstack + [(scale, ox, oy)]
    if t == "g":
        # inherit group stroke etc not needed for this svg (g has no direct draw)
        pass
    inherit = {
        "fill": el.get("fill", inh.get("fill")),
        "text-anchor": el.get("text-anchor", inh.get("text-anchor")),
        "font-size": el.get("font-size", inh.get("font-size")),
        "font-weight": el.get("font-weight", inh.get("font-weight")),
        # 线条颜色/粗细/虚线常写在父 <g> 上，子 line 自身不带 → 须继承，否则整组箭头回退默认色
        "stroke": el.get("stroke", inh.get("stroke")),
        "stroke-width": el.get("stroke-width", inh.get("stroke-width")),
        "stroke-dasharray": el.get("stroke-dasharray", inh.get("stroke-dasharray")),
    }
    if t == "rect":
        x = float(el.get("x", 0)); y = float(el.get("y", 0))
        w = float(el.get("width", 0)); h = float(el.get("height", 0))
        fill = parse_color(el.get("fill", inh.get("fill")))
        stroke = parse_color(el.get("stroke"))
        rx = float(el.get("rx", 0) or 0)
        dashed = bool(el.get("stroke-dasharray"))
        sw = float(el.get("stroke-width", 1) or 1)
        # skip full-canvas white bg
        if not (w >= 1600 and h >= 1500 and (fill == "#ffffff")):
            conv.add_rect(x, y, w, h, fill, stroke, rx, dashed, sw, tfstack)
    elif t == "text":
        txt = "".join(el.itertext()).strip()
        if txt:
            x = float(el.get("x", 0)); y = float(el.get("y", 0))
            fs = float(el.get("font-size", inherit.get("font-size") or 12) or 12)
            color = parse_color(el.get("fill", inherit.get("fill"))) or "#1f2937"
            anchor = inherit.get("text-anchor") or "start"
            fw = inherit.get("font-weight") or "400"
            bold = fw in ("700", "600", "bold")
            conv.add_text(x, y, txt, fs, color, anchor, tfstack, bold)
    elif t == "line":
        x1 = float(el.get("x1")); y1 = float(el.get("y1"))
        x2 = float(el.get("x2")); y2 = float(el.get("y2"))
        stroke = parse_color(el.get("stroke", inherit.get("stroke"))) or "#2f3742"
        sw = float(el.get("stroke-width", inherit.get("stroke-width") or 1.5) or 1.5)
        dashed = bool(el.get("stroke-dasharray", inherit.get("stroke-dasharray")))
        ms = el.get("marker-start")
        me = el.get("marker-end")
        conv.add_seg(x1, y1, x2, y2, stroke, sw, dashed, bool(ms), bool(me), tfstack)
    elif t == "path":
        d = el.get("d", "")
        stroke = parse_color(el.get("stroke", inherit.get("stroke"))) or "#2f3742"
        sw = float(el.get("stroke-width", inherit.get("stroke-width") or 1.5) or 1.5)
        dashed = bool(el.get("stroke-dasharray", inherit.get("stroke-dasharray")))
        ms = bool(el.get("marker-start"))
        me = bool(el.get("marker-end"))
        segs = conv.parse_path_mvl(d)
        for i, (p1, p2) in enumerate(segs):
            h_s = ms if i == 0 else False
            h_e = me if i == len(segs) - 1 else False
            conv.add_seg(p1[0], p1[1], p2[0], p2[1], stroke, sw, dashed, h_s, h_e, tfstack)
    for child in el:
        ctag = tag(child)
        # defs/marker 是箭头形状"定义"（如 M0,0 L9,4.5 L0,9），非真实连线；
        # walk 若不跳过，会把它们当成线画在 (0,0) 附近 → 又大又突兀的假箭头。
        if ctag in ("defs", "marker"):
            continue
        walk(child, conv, tfstack, inherit)


def main(src, dst):
    tree = ET.parse(src)
    root = tree.getroot()
    conv = Conv()
    walk(root, conv, [])
    req = {
        "apiVersion": 1,
        "requestId": "syslayers-9",
        "path": "Excalidraw/system-layers.excalidraw.md",
        "elements": conv.elems,
    }
    with open(dst, "w", encoding="utf-8") as f:
        json.dump(req, f, ensure_ascii=False, separators=(",", ":"))
    # stats
    types = {}
    for e in conv.elems:
        types[e["type"]] = types.get(e["type"], 0) + 1
    print("elements:", len(conv.elems), types)

if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])

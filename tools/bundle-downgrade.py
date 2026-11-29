#!/usr/bin/env python3
"""Rewrite a Unity 2020.3 asset bundle so Hollow Knight's Unity 2020.2.2 can read it.

2020.3 writes UnityFS format 8 (blocks info padded to 16 bytes, flag 0x200) with LZ4HC/LZMA-compressed
blocks; 2020.2 refuses the header ("Unable to read header from archive file") and then the compressed data
("Failed to decompress data"). This unpacks everything and writes an uncompressed format-6 bundle with the
same files inside. Usage: bundle-downgrade.py FILE [UNITY_VERSION]   (in place; default 2020.2.2f1)
"""
import lzma, struct, sys

def lz4_block(src, usize):
    out = bytearray(); i = 0
    while i < len(src):
        token = src[i]; i += 1
        lit = token >> 4
        if lit == 15:
            while True:
                x = src[i]; i += 1; lit += x
                if x != 255: break
        out += src[i:i + lit]; i += lit
        if i >= len(src): break
        off = src[i] | (src[i + 1] << 8); i += 2
        ml = token & 15
        if ml == 15:
            while True:
                x = src[i]; i += 1; ml += x
                if x != 255: break
        ml += 4
        start = len(out) - off
        for k in range(ml): out.append(out[start + k])
    if len(out) != usize: raise ValueError(f"lz4: {len(out)} != {usize}")
    return bytes(out)

def lzma_block(src, usize):
    d = src[0]; lc = d % 9; d //= 9; lp = d % 5; pb = d // 5
    dict_size = struct.unpack("<I", src[1:5])[0]
    dec = lzma.LZMADecompressor(lzma.FORMAT_RAW, filters=[{"id": lzma.FILTER_LZMA1, "dict_size": dict_size, "lc": lc, "lp": lp, "pb": pb}])
    return dec.decompress(src[5:], usize)[:usize]

def unpack(data, flags, usize):
    kind = flags & 0x3F
    if kind == 0: return data[:usize]
    if kind == 1: return lzma_block(data, usize)
    if kind in (2, 3): return lz4_block(data, usize)
    raise ValueError(f"compression {kind} not handled")

path = sys.argv[1]
version = sys.argv[2] if len(sys.argv) > 2 else "2020.2.2f1"
b = open(path, "rb").read()
p = 0
def cstr(buf=None):
    global p
    buf = b if buf is None else buf
    e = buf.index(b"\0", p); s = buf[p:e]; p = e + 1; return s
if cstr() != b"UnityFS": sys.exit(f"{path}: not a UnityFS bundle")
fmt = struct.unpack(">I", b[p:p + 4])[0]; p += 4
player = cstr(); cstr()
size, csize, usize, flags = struct.unpack(">qIII", b[p:p + 20]); p += 20
if flags & 0x80: sys.exit("blocks info at the end of the file is not handled")
if fmt >= 7 or flags & 0x200: p = (p + 15) // 16 * 16
info = unpack(b[p:p + csize], flags, usize); p += csize
if flags & 0x200: p = (p + 15) // 16 * 16   # data blocks may be aligned too

# blocks info: hash(16) | blocks: count, (usize, csize, flags u16)... | nodes: count, (offset i64, size i64, flags u32, path)...
q = 16
nblocks = struct.unpack(">i", info[q:q + 4])[0]; q += 4
data = bytearray()
for _ in range(nblocks):
    bu, bc, bf = struct.unpack(">IIH", info[q:q + 10]); q += 10
    data += unpack(b[p:p + bc], bf, bu); p += bc
nodes_raw = info[q:]

# new blocks info: one uncompressed block holding all the data, same nodes
new_info = info[:16] + struct.pack(">i", 1) + struct.pack(">IIH", len(data), len(data), 0) + nodes_raw
head = b"UnityFS\0" + struct.pack(">I", 6) + player + b"\0" + version.encode() + b"\0"
new_flags = 0x40   # blocks info uncompressed, directory combined with it
total = len(head) + 20 + len(new_info) + len(data)
out = head + struct.pack(">qIII", total, len(new_info), len(new_info), new_flags) + new_info + bytes(data)
open(path, "wb").write(out)
print(f"{path}: format {fmt} -> 6 uncompressed, engine -> {version}, {len(b)} -> {len(out)} bytes")

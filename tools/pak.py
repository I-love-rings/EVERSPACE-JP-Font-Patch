# UE4 pak v5 reader (list / extract)
import struct, sys, zlib, os
def rd_str(b, p):
    n = struct.unpack_from('<i', b, p)[0]; p += 4
    if n == 0: return '', p
    if n > 0:
        s = b[p:p+n-1].decode('latin-1'); return s, p+n
    n = -n; s = b[p:p+2*n-2].decode('utf-16le'); return s, p+2*n
def read_entry(b, p, ver):
    off, size, usize, comp = struct.unpack_from('<qqqi', b, p); p += 28
    p += 20  # sha1
    blocks = []
    if comp:
        n = struct.unpack_from('<i', b, p)[0]; p += 4
        for _ in range(n):
            s, e = struct.unpack_from('<qq', b, p); p += 16; blocks.append((s, e))
    enc = b[p]; p += 1
    bs = struct.unpack_from('<I', b, p)[0]; p += 4
    return dict(off=off, size=size, usize=usize, comp=comp, blocks=blocks, enc=enc, bs=bs), p
def open_pak(path):
    f = open(path, 'rb'); f.seek(-45, 2); ft = f.read(45)
    encidx, magic, ver, ioff, isz = struct.unpack_from('<BIiqq', ft, 0)
    f.seek(ioff); b = f.read(isz)
    mount, p = rd_str(b, 0)
    n = struct.unpack_from('<i', b, p)[0]; p += 4
    ents = []
    for _ in range(n):
        name, p = rd_str(b, p); e, p = read_entry(b, p, ver); e['name'] = name; ents.append(e)
    return f, mount, ver, ents
def extract(f, e):
    hdr = 53 + (4 + 16*len(e['blocks']) if e['comp'] else 0)
    if e['comp'] == 0:
        f.seek(e['off'] + hdr); return f.read(e['size'])
    out = b''
    for s, en in e['blocks']:
        f.seek(e['off'] + s); out += zlib.decompress(f.read(en - s))
    return out
if __name__ == '__main__':
    cmd = sys.argv[1]
    if cmd == 'list':
        for pk in sys.argv[2:]:
            f, m, v, ents = open_pak(pk)
            for e in ents: print(os.path.basename(pk), m + e['name'], e['usize'], e['comp'], e['enc'])
    elif cmd == 'x':  # x pak pattern outdir
        f, m, v, ents = open_pak(sys.argv[2])
        for e in ents:
            if sys.argv[3].lower() in e['name'].lower():
                d = extract(f, e); o = os.path.join(sys.argv[4], e['name']); os.makedirs(os.path.dirname(o), exist_ok=True)
                open(o, 'wb').write(d); print('x', e['name'], len(d))

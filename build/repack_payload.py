# -*- coding: utf-8 -*-
"""清理 dist 多余文件，并按白名单重打安装载荷 payload.zip"""
import io
import os
import shutil
import zipfile

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
DIST = os.path.join(ROOT, "build", "dist")
SETUP = HERE
PAYLOAD = os.path.join(SETUP, "payload.zip")

# 1) 清掉运行残留
for name in ("webdata", "mpv.log", "settings.ini", "library.tsv", "thumbs", "shots", "history.tsv", "bookmarks.tsv"):
    p = os.path.join(DIST, name)
    if os.path.isdir(p):
        shutil.rmtree(p, ignore_errors=True)
        print("rmdir", name)
    elif os.path.exists(p):
        os.remove(p)
        print("rm", name)
eng_log = os.path.join(DIST, "_engine", "mpv_last.log")
if os.path.exists(eng_log):
    os.remove(eng_log)
    print("rm _engine/mpv_last.log")

app = os.path.join(DIST, "影匣.exe")
engine = os.path.join(DIST, "_engine")
items = [(app, "app.exe")]
for n in ("mpv.exe", "yt-dlp.exe", "ffmpeg.exe", "WebView2Loader.dll", "aria2c.exe"):
    items.append((os.path.join(engine, n), "_engine/" + n))

# 随版本附带的功能使用说明书
manual = os.path.join(ROOT, "docs", "使用说明书.md")
items.append((manual, "使用说明书.md"))

for src, arc in items:
    assert os.path.exists(src), src
    print("pack", arc, round(os.path.getsize(src) / 1048576, 2), "MB")

if os.path.exists(PAYLOAD):
    os.remove(PAYLOAD)
with zipfile.ZipFile(PAYLOAD, "w", zipfile.ZIP_DEFLATED, compresslevel=6) as z:
    for src, arc in items:
        z.write(src, arc)

print("payload", round(os.path.getsize(PAYLOAD) / 1048576, 1), "MB")
with zipfile.ZipFile(PAYLOAD) as z:
    for i in z.infolist():
        print("  ", i.filename, i.file_size)
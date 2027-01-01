"""Update active version references in a working copy. Does not publish anything."""
from pathlib import Path
import json
import re
import sys

root=Path(__file__).resolve().parents[1]
def main(value):
    if not re.fullmatch(r"(?:0|[1-9][0-9]{0,4})(?:\.(?:0|[1-9][0-9]{0,4})){3}",value):
        raise SystemExit("Pass four decimal components, e.g. 1.1.0.0.")
    new=tuple(map(int,value.split(".")))
    f=root/"manifest.template.json"
    manifest=json.loads(f.read_text(encoding="utf-8-sig"))
    fields=("Major","Minor","Patch","Build")
    current=tuple(manifest["Version"][k] for k in fields)
    if new<=current or max(new)>65534:
        raise SystemExit("Use a higher version. Each component must be 0 to 65534.")
    old=".".join(map(str,current))
    print("Dome3D",old,"->",value)
    files={}
    manifest["Version"]=dict(zip(fields,new))
    # The plugin manager must be able to fetch the logo before a release tag exists.
    for k in ("ScreenshotURL","AltScreenshotURL"):
        manifest["Descriptions"][k]=manifest["Descriptions"][k].replace("/v"+old+"/","/v"+value+"/")
    manifest["Installer"]["URL"]=manifest["Installer"]["URL"].replace("/v"+old+"/","/v"+value+"/").replace("Dome3D-"+old+".zip","Dome3D-"+value+".zip")
    files[f]=(json.dumps(manifest,ensure_ascii=False,indent=2)+"\n").encode()
    for path in ("Dome3D/Properties/AssemblyInfo.cs","INSTALLATION.txt","README.md"):
        p=root/path
        data=p.read_bytes()
        if path=="README.md":
            # Never change historical screenshot captions or release notes.
            for template in ("**New in {}**","**Local test build {}**","**{} · Windows","Dome3D-{}.zip"):
                data=data.replace(template.format(old).encode(),template.format(value).encode())
        else:
            data=data.replace(old.encode(),value.encode())
        if value.encode() not in data: raise SystemExit("Check "+path)
        files[p]=data
    for p,data in files.items(): p.write_bytes(data)
    print("Update the feature description in README.md, CHANGELOG.md, docs/Verlauf.md, illustrations and all guides. Run both source checks.")

if __name__=="__main__":
    if len(sys.argv)!=2: raise SystemExit("python tools/set_version.py 1.1.0.0")
    main(sys.argv[1])

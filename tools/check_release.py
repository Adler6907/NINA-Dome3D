"""Cross-platform source checks. Windows runs the production geometry separately."""
import json
import check_settings
import math
import re
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

root = Path(__file__).resolve().parents[1]
def read(name):
    return (root/name).read_text(encoding="utf-8-sig")

def check_manifest():
    m = json.loads(read("manifest.template.json"))
    a = read("Dome3D/Properties/AssemblyInfo.cs")
    def version(key):
        return ".".join(str(m[key][k]) for k in ("Major", "Minor", "Patch", "Build"))
    v = version("Version")
    assert re.fullmatch(r"\d+\.\d+\.\d+\.\d+", v)
    guid = "dce7efdb-0ece-4abf-8021-975a3c14a36c"
    assert m["Identifier"] == guid and guid in read("Dome3D/Dome3DPlugin.cs")
    for k,x in {"Guid":guid, "AssemblyVersion":v,"AssemblyFileVersion":v,
                "AssemblyTitle":m["Name"], "AssemblyCompany":m["Author"],
                "AssemblyDescription":m["Descriptions"]["ShortDescription"]}.items():
        assert f'{k}("{x}")' in a, k
    meta = {k:json.loads(x) for k,x in re.findall(r'AssemblyMetadata\("(.+?)", (".*")\)', a)}
    assert meta["MinimumApplicationVersion"] == version("MinimumApplicationVersion")
    for k in ("License", "LicenseURL", "Homepage", "Repository", "Issues"):
        assert m[k] == meta[k],k
    # Local test versions and release candidates have no published tag.
    logo = "https://raw.githubusercontent.com/Adler6907/NINA-Dome3D/main/Dome3D/Resources/Dome3D_Logo.png"
    assert meta["FeaturedImageURL"] == logo and logo in read("Dome3D/DomeManual.cs")
    showcase = "https://raw.githubusercontent.com/Adler6907/NINA-Dome3D/main/docs/showcase/"
    for index,key in enumerate(("ScreenshotURL","AltScreenshotURL"),1):
        name=f"showcase{index}.png"
        assert meta[key]==showcase+name, key
        assert (root/"docs"/"showcase"/name).read_bytes().startswith(b"\x89PNG\r\n\x1a\n")
    for k in ("FeaturedImageURL","ScreenshotURL","AltScreenshotURL","LongDescription"):
        assert m["Descriptions"][k] == meta[k],k
        if k.endswith("URL"):
            prefix = f"https://raw.githubusercontent.com/Adler6907/NINA-Dome3D/v{v}/"
            if meta[k].startswith("https://raw.githubusercontent.com/Adler6907/NINA-Dome3D/main/"):
                prefix = "https://raw.githubusercontent.com/Adler6907/NINA-Dome3D/main/"
            assert meta[k].startswith(prefix) and (root/meta[k][len(prefix):]).is_file()
    assert m["Installer"] == dict(Type="ARCHIVE",ChecksumType="SHA256",Checksum="__SHA256__",
        URL=f'https://github.com/Adler6907/NINA-Dome3D/releases/download/v{v}/Dome3D-{v}.zip')
    for f in ("README.md","INSTALLATION.txt","CHANGELOG.md","docs/Verlauf.md"):
        assert v in read(f),f
    for link in re.findall(r'\]\(([^)]+)\)',read("README.md")):
        if not link.startswith(("https://","#")):
            assert (root/link).is_file(),link
    print("Release metadata, version",v,"plugin ID and links verified.")

def check_locales():
    strings = read("Dome3D/DomeStrings.cs")
    manual = read("Dome3D/DomeManual.cs")
    keys = json.loads("["+re.search(r'Keys = \{ (.*?) \};',strings)[1]+"]")
    assert len(set(keys)) == len(keys)
    def collect(src):
        pairs = re.findall(r'\{ "([a-zA-Z-]+)", new\[\] \{ (.*?) \} \}',src)
        assert len(pairs)==36
        return {k:json.loads("["+s+"]") for k,s in pairs}
    words, guides = collect(strings), collect(manual)
    assert words.keys()==guides.keys() and len(words)==36
    angles=read("Dome3D/DomeStrings.Enclosure.cs")
    names=json.loads("["+re.search(r'EnclosureKeys = \{ (.*?) \};',angles)[1]+"]")
    table=collect(angles)
    assert table.keys()==words.keys() and set(names).isdisjoint(keys)
    for k in ('PiggyAngle','TrainAngle','PiggyAngleHint','TrainAngleHint','AngleGuide','NewAngles1200'):
        assert 't["'+k+'"]' in manual,k
        pos=names.index(k)
        for loc,row in table.items():
            value=row[pos]
            assert value.strip() and (loc=="en" or value!=table["en"][pos]),(k,loc)
            if k=='AngleGuide': assert re.findall(r'\d+°',value)==['0°','90°','180°','270°'],loc
            if k=='NewAngles1200': assert '1.2.0.0' in value,loc
    print("Both angles, mouseover instructions and 1.2.0.0 feature notes verified for all 36 locales.")
    hints = ("SideHint","PiggyHint","RigHint","TrainHint","BentHint","Intro")
    for key in hints:
        assert 't["'+key+'"]' in manual and key in keys
    for lang,row in words.items():
        assert len(row)==len(keys) and all(t.strip() for t in row),lang
        assert len(guides[lang])==10 and all(t.strip() for t in guides[lang]),lang
        if lang!="en":
            for key in hints:
                assert row[keys.index(key)]!=words["en"][keys.index(key)],(lang,key)
    options=ET.fromstring(read("Dome3D/Options.xaml"))
    assert len(options.findall(".//{*}DomeSlider"))==58
    assert len(options.findall(".//{*}Expander"))==8
    print("36 locales with",len(keys),"keys each, guides and settings verified.")

def check_floor():
    # Independent reference, including actual profile vertices from Pier.obj.
    vertices=[None]
    points=set()
    body=False
    for line in read("Dome3D/Resources/Pier.obj").splitlines():
        if line.startswith("v "): vertices.append(tuple(map(float,line.split()[1:])))
        elif line.startswith("o "): body=line.startswith("o Body_")
        elif line.startswith("f ") and body:
            points.update(vertices[int(k.split('/')[0])] for k in line.split()[1:])
    assert points
    profiles=[points,{(0,math.sin((2*i+1)*math.pi/72)*w/2/math.cos(math.pi/72),z)
                      for i in range(72) for w,z in ((500,0),(300,928))}]
    total=0
    for profile in profiles:
        for h,w in ((300,600),(500,1000),(1000,300),(300,2000),(5000,240)):
            for lat in (0,30,51.18,65,85,90):
                a=math.radians(-lat)
                c,s=math.cos(a),math.sin(a)
                depth=min(1/max(.05,abs(c)),math.hypot(1,1.8*h/w))
                ends=[]
                for x,y,z in profile:
                    t=z/928
                    u=y/(500-200*t)
                    z_world=t*max(0,(h+300*u)*c+300*u*s)
                    y_world=(1-t)*u*w*depth+t*(300*u*c-(h+300*u)*s)
                    assert math.isfinite(y_world) and z_world>=0
                    if z==0:
                        assert abs(z_world)<1e-8
                        ends.append(y_world)
                assert min(ends)<-.49*w and max(ends)>.49*w
                total+=1
    print(total,"reference floor cases verified. Also run the WPF checks on Windows.")

if __name__=="__main__":
    if not __debug__: sys.exit("Run without -O so assertions are enabled.")
    check_manifest()
    check_locales()
    check_settings.main()
    check_floor()

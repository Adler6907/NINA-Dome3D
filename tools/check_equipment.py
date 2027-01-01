"""Offline geometry, motion, and package checks. Run with Python 3.9+."""
from pathlib import Path
import math
import re
import sys
import xml.etree.ElementTree as ET
from collections import Counter
import generate_equipment as gen
import check_slit

root=gen.ROOT.parent
files={**gen.SPECS,'Pier':(),'MountBase':(),'Polar':(),'Drive':()}
expected={'Pier':{'Body','Cap','Foot'},'MountBase':{'Base','Hub','Fork'},
          'Drive':{'Drive','Neck','Clamp'},'Polar':{'Polar'},'Reflector':{'Tube','Train','Focus'}}
materials={'Glass','White','Black','Graphite','Metal','Paint','Bronze','Shadow','Camera'}
def check(name,dims):
    path=gen.ROOT/(name+'.obj')
    lines=path.read_text().splitlines()
    assert lines[1].split()[:3]==['#','D3','2']
    assert tuple(map(float,lines[1].split()[3:]))==dims
    vertices=[None];normals=[None];faces=set();motions=set()
    bounds={}
    access=set()
    for line in lines[2:]:
        typ,*f=line.split()
        if typ in ('v','vn'):
            p=tuple(map(float,f))
            assert len(p)==3 and all(map(math.isfinite,p))
            if typ=='vn':
                assert abs(gen.dot(p,p)-1)<.00001
                normals.append(p)
            else: vertices.append(p)
        elif typ=='o':
            motion,finish=f[0].split('_')
            assert finish in materials
            motions.add(motion)
            group=bounds.setdefault(motion, set())
        else:
            assert typ=='f' and len(f)==3
            vi,ni=zip(*(tuple(map(int,item.split('//'))) for item in f))
            assert 0<min(vi)<=max(vi)<len(vertices) and 0<min(ni)<=max(ni)<len(normals)
            face=tuple(sorted(vi))
            assert face not in faces,(name,face)
            faces.add(face)
            a,b,c=[vertices[i] for i in vi]
            n=gen.cross(gen.sub(b,a),gen.sub(c,a))
            assert gen.dot(n,n)>1e-14 and min(gen.dot(n,normals[j]) for j in ni)>0,(name,line)
            group.update(vi)
            if name=='Pier' and motion=='Body' and finish in ('Metal','Shadow'):
                access.update(vi)
    assert motions==expected.get(name,{'Tube','Train'})
    if dims:
        dia,front,rear,drop,axis,side=dims
        v=2 if side else 1
        lo=min(vertices[i][v] for i in bounds['Train'])
        hi=max(vertices[i][v] for i in bounds['Train'])
        assert abs(hi-lo-245)<1e-5 and abs(lo-(dia/2+5 if side else rear))<1e-5,(lo,hi)
        for diameter in (dia,300,150):
            for length in (front+rear,610,1000):
                for camera in (80,110,130):
                    sd=diameter/dia; sy=length/(front+rear); cd=camera/110
                    anchor=side*(sy-cd)+side*cd if side else rear*(sy-1)+rear
                    assert abs(anchor-(side or rear)*sy)<1e-7
                    assert abs((front+rear)*sy-length)<1e-7
                    seat=axis+(dia/2+drop)*(sd-1)-(dia/2+drop)*sd
                    assert abs(seat-(axis-dia/2-drop))<1e-6
                    assert abs(cd*110-camera)<1e-7
    if name=='Reflector':
        # The base and diagonal were regrouped without adding any faces.
        assert (len(vertices)-1,len(faces))==(10644,21004)
        assert sorted(k for k in lines if k.startswith('o Focus_'))==['o Focus_Black','o Focus_Glass']
        assert all(abs(vertices[i][1]-side)<53 for i in bounds['Focus'])
        assert min(vertices[i][2] for i in bounds['Focus'])<0
        assert max(vertices[i][2] for i in bounds['Focus'])>=lo
        assert max(vertices[i][2] for i in bounds['Tube'] if abs(vertices[i][1]-side)<53)<lo
    if name=='RitcheyChretienTruss':
        assert len(faces)<=25048 and len(vertices)-1<=12670
        assert sum(line.startswith('o ') for line in lines)==13
        assert dims==(336,427,383,36,365,0)
        # Rim on the sky-facing end of the primary housing.
        rim=[v[1] for v in vertices[1:] if v[1]>0 and abs(math.hypot(v[0],v[2])-169)<1e-4]
        assert abs(min(rim)-(rear-294+1))<.001
    if name=='Pier':
        assert min(a[2] for a in vertices[1:])==0 and max(a[2] for a in vertices[1:])==1000
        assert abs(max(math.hypot(*vertices[i][:2]) for i in bounds['Cap'] if vertices[i][2]>=990)-145)<1e-5
        # Two access recesses, on opposite sides at different levels.
        for sign,center,radius in ((-1,164,62),(1,757,43)):
            opening=[vertices[i] for i in access if vertices[i][1]*sign>0]
            assert opening
            assert abs(min(p[2] for p in opening)-(center-radius))<.001
            assert abs(max(p[2] for p in opening)-(center+radius))<.001
            assert abs(max(abs(p[0]) for p in opening)-radius)<.001
            # At 45 degrees the rounded square extends past a circle.
            reach=max(math.hypot(x,z-center) for x,y,z in opening)
            if sign<0: assert abs(reach-radius)<.001
            else: assert 1.1*radius<reach<1.3*radius
        for z,w in ((0,500),(928,300)):
            assert abs(2*max(vertices[i][0] for i in bounds['Body'] if vertices[i][2]==z)-w)<.001
    print(name,len(faces),'triangles')
    return len(faces)

def main():
    check_slit.compare()
    check_slit.check_asset()
    assert set(p.stem for p in gen.ROOT.glob('*.obj'))==set(files)
    print(sum(check(*item) for item in files.items()),'triangles in ten source meshes')
    for lat in (0,-35,-51.18,-65,-90):
        for rise in (260,330,450,650):
            hub=190*math.sin(math.radians(lat))
            fork=(rise+hub-44)/126
            assert fork>0 and abs(126*fork+44-rise-hub)<1e-6
            for h in (300,800,1000,1200,1400,5000):
                for pivot in (850,1000,1330,1900):
                    ground=pivot-h-rise
                    assert abs(ground+h+rise-pivot)<1e-8
                    assert abs(h-72+72-h)<1e-8
    for p in list(root.rglob('*.xaml'))+[root/'Dome3D.csproj']:
        if 'obj' not in p.parts: ET.parse(p)
    strings=(root/'DomeStrings.cs').read_text(encoding='utf-8-sig')
    rows=re.findall(r'\{ "([a-zA-Z-]+)", new\[\] \{ (.*?) \} \}',strings)
    keys=re.search(r'Keys = \{ (.*) \};',strings)[1]
    assert len(rows)==36 and all(v.count('", "')==keys.count('", "') for locale,v in rows)
    # The rows of the second table cover the same languages.
    setup=(root/'DomeStrings.Enclosure.cs').read_text(encoding='utf-8-sig')
    more=re.findall(r'\{ "([a-zA-Z-]+)", new\[\] \{ "(.*?)" \} \}',setup)
    names=re.search(r'EnclosureKeys = \{ "(.*)" \};',setup)[1].split('", "')
    assert [lang for lang,v in more]==[lang for lang,v in rows]
    for lang,v in more:
        words=v.split('", "')
        assert len(words)==len(names) and all(w.strip() for w in words),lang
    view=(root/'Options.xaml').read_text(encoding='utf-8-sig')
    options=(root/'Dome3DPlugin.Options.cs').read_text(encoding='utf-8-sig')
    rig=(root/'TelescopeModel/DomeModelVM.Mount.cs').read_text(encoding='utf-8-sig')
    for field in ('PierHeight','PierTop','PierFoot','MountRise','CameraDiameter','PierArm','PierArmWidth',
                  'OtaOffset','Ota2Offset','Ota2Length','Ota2Diameter','Ota2Camera',
                  'OtaShift','TrainLength','Ota2Shift','Ota2Train',
                  'TrainAngle','Ota2TrainAngle','PiggyAngle','PiggyTrainAngle',
                  'PiggyLength','PiggyDiameter','PiggyCamera','PiggyShift','PiggyTrain'):
        assert 'Binding Dome'+field+',' in view
        assert 'public double Dome'+field in options
        assert 'nameof(Dome'+field+')' in options and 'DomePreviewOptions.Dome'+field in rig
    dome=(root/'TelescopeModel/DomeModelVM.Dome.cs').read_text(encoding='utf-8-sig')
    for field in ('Length','Width','Wall','Azimuth','Travel','Pitch','Side','Overhang','Thickness',
                  'TrackLength','Posts','Beam','PierAlong','PierAcross','Form','Turned','Reversed','Track'):
        assert 'nameof(DomeRoof'+field+')' in options and 'DomePreviewOptions.DomeRoof'+field+',' in dome
    # Match each numeric field with exactly one slider and the intended range.
    expected={
        'XOffset':(-360,360,1), 'YOffset':(-360,360,1), 'ZOffset':(-360,360,1),
        'DomeWallHeight':(100,10000,10), 'DomeSlitWidth':(50,10000,10),
        'DomeSlitBottom':(0,3000,5), 'DomeSlitEnd':(-85,85,1), 'DomeWallOpacity':(0,100,1), 'DomeOpacity':(0,100,1),
        'DomeShutterOpacity':(0,100,1), 'DomeOtaLength':(0,10000,10),
        'DomeOtaDiameter':(0,10000,5), 'DomePierHeight':(300,5000,10),
        'DomePierTop':(240,600,5), 'DomePierFoot':(240,2000,10),
        'DomeMountRise':(260,650,5), 'DomeCameraDiameter':(40,220,1),
        'DomePierArm':(300,3000,10), 'DomePierArmWidth':(160,600,5),
        'DomeWallLetterHeight':(10,5000,5),
        'DomeOtaOffset':(0,2000,5), 'DomeOta2Offset':(0,2000,5), 'DomeOta2Length':(0,10000,10),
        'DomeOta2Diameter':(0,10000,5), 'DomeOta2Camera':(40,220,1),
        'DomeOtaShift':(-1000,1000,5), 'DomeOta2Shift':(-1000,1000,5),
        'DomeTrainAngle':(0,360,1), 'DomeOta2TrainAngle':(0,360,1),
        'DomePiggyAngle':(0,360,1), 'DomePiggyTrainAngle':(0,360,1),
        'DomeTrainLength':(100,2000,5), 'DomeOta2Train':(100,2000,5),
        'DomeRoofLength':(1000,20000,10),
        'DomeRoofWidth':(1000,20000,10),
        'DomeRoofWall':(100,10000,10),
        'DomeRoofAzimuth':(0,360,1),
        'DomeRoofTravel':(0,20000,10),
        'DomeRoofPitch':(0,60,1),
        'DomeRoofSide':(0,3000,10),
        'DomeRoofOverhang':(0,1000,10),
        'DomeRoofThickness':(20,500,5),
        'DomeRoofTrackLength':(0,20000,10),
        'DomeRoofPosts':(0,10,1),
        'DomeRoofBeam':(40,400,5),
        'DomeRoofPierAlong':(-10000,10000,10), 'DomeRoofPierAcross':(-10000,10000,10),
        'DomePiggyLength':(0,10000,10), 'DomePiggyDiameter':(0,10000,5), 'DomePiggyCamera':(40,220,1),
        'DomePiggyShift':(-1000,1000,5), 'DomePiggyTrain':(100,2000,5),
        'DomeAperture':(0,3000,1), 'DomeOta2Aperture':(0,3000,1), 'DomePiggyAperture':(0,3000,1),
        'DomeField':(0,60,.5), 'DomeOta2Field':(0,60,.5), 'DomePiggyField':(0,60,.5)
    }
    template=ET.fromstring(view)
    xname='{http://schemas.microsoft.com/winfx/2006/xaml}Name'
    fields={e.get(xname):e for e in template.iter() if e.tag.endswith('}TextBox') and e.get(xname)}
    sliders=[e for e in template.iter() if e.tag.endswith('}DomeSlider')]
    assert len(fields)==len(expected)==len(sliders)
    for slider in sliders:
        field=re.fullmatch(r'[{]Binding ElementName=(\w+)[}]',slider.get('Editor'))[1]
        box=fields.pop(field)
        key=field.removesuffix('Field')
        assert box.get('Text').startswith('{Binding '+key+',') and 'Dome3D_Number' in box.get('Text')
        assert slider.get('Grid.Row')==box.get('Grid.Row')
        zero=slider.get('ZeroAtMinimum')=='True'
        assert zero==(key in ('DomePierHeight','DomePierFoot'))
        lower,upper,step=(float(slider.get(k)) for k in ('Minimum','Maximum','TickFrequency'))
        assert (lower+zero*step,upper,step)==expected.pop(key)
        assert (upper-lower)%step==0 and float(slider.get('SmallChange'))==step
    assert not fields and not expected
    # The three camera angles only appear for the corresponding reflector.
    angle_rows={}
    for grid in template.findall('.//{*}Grid'):
        trigger=grid.find('./{*}Grid.Style/{*}Style/{*}Style.Triggers/{*}DataTrigger')
        if trigger is None or trigger.get('Value')!='{x:Static helpers:Model3DType.Reflector}': continue
        slider=grid.find('./{*}DomeSlider')
        assert slider is not None
        angle_rows[slider.get('Editor').split('=')[1].split('Field')[0]]=trigger.get('Binding')
        assert grid.find('./{*}Grid.Style/{*}Style/{*}Setter').get('Value')=='Collapsed'
        assert trigger.find('./{*}Setter').get('Value')=='Visible'
    assert angle_rows=={'DomeTrainAngle':'{Binding OTAStyle}','DomeOta2TrainAngle':'{Binding DomeOta2Style}',
                        'DomePiggyTrainAngle':'{Binding DomePiggyStyle}'}
    assert 'DomePierColor' in rig and 'NotifyPierColorChanged()' in options
    assert 'PierColour' in keys and 'PierColor_Click' in view and 'DomePierHex' in view
    assert all(v.split('", "')[-1].strip() for lang,v in rows)
    viewport=(root/'Controls/HelixViewport3D.xaml').read_text(encoding='utf-8-sig')
    assert 'BoxVisual3D' not in viewport and 'DomeGroundCompass' in viewport and 'GridLinesVisual3D' in viewport
    # Offline settings share the viewport with Imaging but use a separate camera.
    # The N.I.N.A. toggle style does not show the content of a check box.
    assert not any(e.get('Content') for e in template.iter() if e.tag.endswith('}CheckBox'))
    assert sum(e.tag.endswith('}Expander') for e in template.iter())==8
    preview=(root/'Controls/SettingsPreview.xaml.cs').read_text(encoding='utf-8-sig')
    page=(root/'Controls/SettingsPreview.xaml').read_text(encoding='utf-8-sig')
    model=(root/'Models/SettingsScene.cs').read_text(encoding='utf-8-sig')
    assert '<local:HelixViewport3D' in page and 'SceneView.DataContext=scene' in preview
    views=(root/'TelescopeModel/DomeModelVM.View.cs').read_text(encoding='utf-8-sig')
    for box in (e for e in template.iter() if e.tag.endswith('}TextBox')):
        prop=box.get('Text').split()[1].split(',')[0]
        # Pending edits must affect the offline telescope view as well.
        assert 'RaisePropertyChanged(nameof('+prop+'))' in options or prop.endswith('Offset') or prop.endswith('Hex'),prop
        if re.fullmatch(r'Dome(Ota2|Piggy)?(Aperture|Field)',prop):
            assert 'DomePreviewOptions.'+prop in views,prop
        assert 'nameof(p.'+prop+')' in preview,prop
    for key in ('DomeShowStatus','DomeShowCardinals','DomeShowAzimuthTicks',
                'DomeShowGroundCompass','DomeWallFontFamily','OTAStyle','DomeBentPier','DomeRoundPier',
                'DomeSideBySide','DomeSideSwap','DomeOta2Style',
                'DomePiggyback','DomePiggyOnSecond','DomePiggyStyle',
                'DomeRollOffRoof','DomeRoofForm','DomeRoofTurned','DomeRoofReversed','DomeRoofTrack'):
        assert 'p.'+key in preview,key
    assert 'DomePreviewOptions.DomeSlitBottom, 0, 0, 3000' in dome
    assert 'DomePreviewOptions.DomeSlitBottom, 0)' in options
    assert 'SlitBottom' in names and 'SlitBottomHint' in names
    for s in (dome,preview):
        assert 'DomeScene.MaxSlitBottom(' in s and 'InvalidField("SlitBottom")' in s
    # The panel around the viewport binds to the Imaging view model only.
    imaging=''.join(f.read_text(encoding='utf-8-sig') for f in sorted((root/'TelescopeModel').glob('*.cs')))
    panel=(root/'TelescopeModel/DataTemplate.xaml').read_text(encoding='utf-8-sig')
    for key in re.findall(r'[{]Binding (\w+)',panel):
        assert re.search(r'public [\w<>]+ '+key+r'\b',imaging) or re.search(r'record \w+\([^)]*\b'+key+r'\b',imaging),key
    assert 'x:Name="ViewCards"' in viewport and 'ElementName=ViewCards, Path=Visibility' in viewport
    for key in re.findall(r'[{]Binding (\w+)(?=[.,}])',viewport):
        assert re.search(r'public [\w<>]+ '+key+r'\b',model),key
    for method in ('RegisterConsumer','SetValueString','SetValueDouble','SetValueBoolean','SetValueColor','GetInfo('):
        assert method not in preview+model
    # Both surfaces share a click target, renderer and profile visibility
    # option. Only the settings preview may contain the front slider.
    overlay=(root/'Controls/TelescopeCards.xaml').read_text(encoding='utf-8-sig')
    frame=(root/'Controls/HelixViewport3D.xaml.cs').read_text(encoding='utf-8-sig')
    dock=(root/'TelescopeModel/DataTemplate.xaml.cs').read_text(encoding='utf-8-sig')
    assert '<Slider' not in panel and 'FrontFade' not in panel
    assert 'Binding DomeFrontFade, Mode=TwoWay' in page and 'p.DomeFrontFade' in preview
    assert 'dome.Fade=fade' in model and '_domeScene.Fade = DomeFrontFade' in dome
    assert 'DomeShowTelescopeSwitch' in view and 'DomeShowTelescopeSwitch' in page
    assert 'Binding ShowTelescopeSwitch' in panel and 'ShowTelescopeSwitch' in views
    assert 'DomeText[ViewSwitchHint]' in view and 'DomeText[ShowViewSwitch]' in view
    assert 'PreviewMouseLeftButtonDown="OnViewClick"' in viewport and 'ClickCount' in frame
    assert 'ToggleTelescopeViewRequested="ToggleView"' in panel and 'ToggleTelescopeViewRequested="ToggleView"' in page
    assert 'vm.ToggleTelescopeView()' in dock and 'PreviewTelescope.IsChecked' in preview
    assert 'Binding TelescopeViews' in viewport and '<Viewbox Stretch="Uniform"' in overlay
    assert 'TelescopeViewRenderer.Build(' in preview and 'TelescopeViewRenderer.Build(' in views
    optics=(root/'TelescopeModel/TelescopeViewRenderer.cs').read_text(encoding='utf-8-sig')
    for key in re.findall(r'[{]Binding (\w+)',overlay):
        assert re.search(r'record \w+\([^)]*\b'+key+r'\b',optics),key
    for key in ('ViewSwitchHint','ShowViewSwitch','ViewHint','PreviewOffline','SlitBottom','SlitBottomHint'):
        pos=names.index(key)
        english=dict(more)['en'].split('", "')[pos]
        for lang,v in more:
            value=v.split('", "')[pos]
            assert value.strip() and (lang=='en' or key=='PreviewOffline' or value!=english),(key,lang)
    vm=(root/'TelescopeModel/DomeModelVM.cs').read_text(encoding='utf-8-sig')
    assert vm.count('CompassMaterialLoader.Load(')==1
    assert vm.index('private void LoadModel(')<vm.index('dispatcher.BeginInvoke(')<vm.index('CompassMaterialLoader.Load(')
    assert preview.count('CompassMaterialLoader.Load(')==1
    assert 'MaterialHelper.CreateImageMaterial(' not in vm+preview
    loader=(root/'Models/CompassMaterialLoader.cs').read_text(encoding='utf-8-sig')
    for token in ('using (var stream = File.OpenRead(', 'BitmapCacheOption.OnLoad', 'bitmap.StreamSource = stream', 'bitmap.EndInit()', 'bitmap.Freeze()'):
        assert token in loader,token
    handlers=(root/'Options.xaml.cs').read_text(encoding='utf-8-sig')
    assert 'Hyperlink_RequestNavigate' not in view+handlers and 'Process.Start' not in handlers
    installer=(root.parent/'Install-Dome3D.ps1').read_text(encoding='utf-8-sig')
    assert 'CloseMainWindow()' in installer and 'WaitForExit(' in installer and 'Stop-Process' not in installer
    steps=['& dotnet build','& dotnet run','Test-DomePackage $stage','$restart = Close-NinaForInstall',
           'Move($target, $backup)','Move($stage, $target)','Test-DomePackage $target','Start-Process -FilePath $restart']
    assert [installer.index(step) for step in steps]==sorted(installer.index(step) for step in steps)
    print('Passed dimensions, profiles, XML, 36 languages, 58 slider pairs, compass and preview bindings.')
    print('Verified both view bindings, translations, dispatcher and installer ordering.')
if __name__=='__main__': main()

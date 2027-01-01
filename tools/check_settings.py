"""Check the real XAML bindings, translated topics and ranges without N.I.N.A."""
from pathlib import Path
import json
import re
import xml.etree.ElementTree as ET

base = Path(__file__).resolve().parents[1] / 'Dome3D'
controls = '{clr-namespace:NINA.Dome3D.Controls}'
xname = '{http://schemas.microsoft.com/winfx/2006/xaml}Name'
topic = controls + 'SettingHelp.Topic'

def read(name):
    return (base/name).read_text(encoding='utf-8-sig')

def table(name):
    source = read(name)
    keys = json.loads('['+re.search(r'Keys = \{ (.*?) \};',source)[1]+']')
    return {lang:dict(zip(keys,json.loads('['+values+']'))) for lang,values in
            re.findall(r'\{ "([a-zA-Z-]+)", new\[\] \{ (.*?) \} \}',source)}

def main():
    labels=table('DomeStrings.cs')
    enclosure=table('DomeStrings.Enclosure.cs')
    text=read('Controls/HelpWords.cs')
    names=[k.strip() for k in re.search(r'enum Note \{(.*?)\}',text,re.S)[1].split(',')]
    assert len(set(names))==len(names)==40
    words={}
    for language,block in re.findall(r'\["([a-zA-Z-]+)"\] = new\[\] \{(.*?)\n            \},',text,re.S):
        pairs=re.findall(r'^\s*(".*"), // (\w+)$',block,re.M)
        assert [k for v,k in pairs]==names,language
        words[language]={k:json.loads(v) for v,k in pairs}
        assert all(v.strip() for v in words[language].values())
    assert labels.keys()==words.keys()==enclosure.keys() and len(words)==36
    recipes=dict(re.findall(r'^\s*"(\w+)" => Entry\((.+)\),$',read('Controls/HelpTopics.cs'),re.M))
    assert len(recipes)==109, len(recipes)
    assert set(re.findall(r'N\(Note\.(\w+)\)',str(recipes)))==set(names)
    builtins=set(re.findall(r'"(\w+)" =>',read('DomeStrings.cs')))
    for lang,notes in words.items():
        localized={**labels[lang],**enclosure[lang]}
        for key,recipe in recipes.items():
            for item in re.findall(r'L\("(\w+)"\)',recipe):
                assert localized.get(item,'').strip() or item in builtins,(lang,key,item)
            for item in re.findall(r'N\(Note\.(\w+)\)',recipe):
                assert notes[item].strip(),(lang,key,item)
                if lang!='en' and item not in ('Auto','Hue','Saturation','Value'):
                    assert notes[item]!=words['en'][item],(lang,key,item)
    used=set()
    count=0
    for name in ['Options.xaml','Controls/SettingsPreview.xaml','TelescopeModel/DataTemplate.xaml']:
        page=ET.fromstring(read(name))
        fields={e.get(xname):e for e in page.iter() if e.get(xname)}
        for e in page.iter():
            kind=e.tag.split('}')[-1]
            if kind in ('CheckBox','Button','ComboBox','TextBox','DomeSlider','Slider','Label'):
                assert topic in e.attrib,(name,kind,e.attrib)
                if kind!='Label': count+=1
            if topic in e.attrib:
                key=e.get(topic)
                assert key in recipes and not e.get('ToolTip'),(name,key)
                used.add(key)
                if kind=='DomeSlider':
                    field=re.search(r'ElementName=(\w+)',e.get('Editor'))[1]
                    assert fields[field].get(topic)==key==field.removesuffix('Field'),key
                    lo,hi=int(e.get('Minimum')),int(e.get('Maximum'))
                    if e.get('ZeroAtMinimum')=='True':lo+=int(e.get('TickFrequency'))
                    assert str(abs(lo)) in recipes[key] and str(hi) in recipes[key],key
                if kind in ('CheckBox','TextBox','ComboBox') and name=='Options.xaml':
                    b=e.get('IsChecked') or e.get('Text') or e.get('SelectedValue') or e.get('SelectedItem')
                    prop=re.match(r'\{Binding (\w+)',b)[1]
                    assert key==prop or (prop.endswith('Hex') and key.endswith('Preset')),(key,prop)
    for key in ('DomeTrainAngle','DomeOta2TrainAngle','DomePiggyTrainAngle','DomePiggyAngle'):
        assert ('PiggyAngleHint' if key=='DomePiggyAngle' else 'TrainAngleHint') in recipes[key]
        assert 'AngleGuide' in recipes[key] and '0–360°' in recipes[key]
        assert sum(e.get(topic)==key for e in ET.fromstring(read('Options.xaml')).iter())==4
    assert used==set(recipes)-{'H','S','V','R','G','B','HEX','HSV'},used-set(recipes)
    assert 'SettingHelp.Content(t,topics[i])' in read('DomeColorPicker.cs')
    page=ET.fromstring(read('Options.xaml'))
    viewer=page.find('.//'+controls+'OptionsScrollViewer')
    assert viewer.get('ProfileKey')=='{Binding OptionsProfileKey, Mode=OneWay}'
    keys=[e.get(xname) for e in viewer[0] if e.tag.endswith('}Expander')]
    assert len(set(keys))==len(keys)==8 and all(keys)
    assert all(e[0][0].get(topic)==e.get(xname) for e in viewer[0] if e.tag.endswith('}Expander'))
    assert 'RaisePropertyChanged(nameof(OptionsProfileKey))' in read('Dome3DPlugin.cs')
    print(f'{count} controls, {len(recipes)} topics, {len(words)} locales, {len(names)*len(words)} translated entries and 8 section IDs checked.')

if __name__=='__main__':
    main()

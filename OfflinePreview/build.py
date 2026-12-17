"""Build only presentation markup. No production assemblies or event handlers."""
from pathlib import Path
import re,os,subprocess
from lxml import etree as E
os.chdir(Path(__file__).resolve().parent)
root=Path('../ZMSYSTEM')
out=Path('obj/Views')
out.mkdir(exist_ok=True,parents=True)
w='{http://schemas.microsoft.com/winfx/2006/xaml/presentation}'
x='{http://schemas.microsoft.com/winfx/2006/xaml}'
events=set('Click PreviewTextInput Checked Unchecked KeyDown PreviewMouseDown PreviewMouseUp GotFocus SelectionChanged Loaded MouseDoubleClick Unloaded ValueChanged PreviewMouseLeftButtonDown MouseDown Closed MouseLeave MouseMove PreviewKeyDown MouseUp PreviewKeyUp LoadCompleted MouseRightButtonDown MouseLeftButtonDown LostFocus Closing SizeChanged MouseLeftButtonUp MouseWheel DataContextChanged BeginningEdit ContentRendered IsVisibleChanged TextChanged'.split())
pages=[]
assets=set()
for src in sorted(f for d in ('UI','Control','tmp') for f in (root/d).rglob('*.xaml')):
    name=src.stem
    view=E.parse(str(src)).getroot()
    kind=E.QName(view).localname
    if kind not in ('Window','Page','UserControl'):continue
    view.tag=w+'UserControl'
    for k in list(view.attrib):
        if E.QName(k).localname not in ('Name','FontSize','Background','BorderBrush','BorderThickness','FontFamily','UseLayoutRounding','Ignorable'):
            del view.attrib[k]
    if kind!='Page' and src.stem not in ('MainWindow','MobileCarrierWindow','ZM340Window','ScanWindow','WaitingBox'):
        old=E.parse(str(src)).getroot()
        for dim in ('Width','Height'):
            size=old.get(dim,old.get('{http://schemas.microsoft.com/expression/blend/2008}Design'+dim,''))
            if re.fullmatch(r'\d+(\.\d+)?',size) and float(size)>0:
                view.set(dim,size)
        if old.get('SizeToContent'):
            view.set('HorizontalAlignment','Center')
            view.set('VerticalAlignment','Center')
    enum_keys=[o.get(x+'Key') for o in view.iter(w+'ObjectDataProvider')]
    for el in list(view.iter()):
        if not isinstance(el.tag,str):continue
        t=E.QName(el).localname
        if t.startswith(kind+'.'):el.tag=w+'UserControl.'+t.split('.')[1]
        if t in ('ObjectDataProvider','EventSetter','StatusToTextConverter'):
            el.getparent().remove(el)
            continue
        if t=='BulletCheckBox':
            el.tag=w+'CheckBox'
            el.set('Content',el.attrib.pop('Text'))
            del el.attrib['CheckedText']
        if t=='MVPQRCode':
            el.tag=w+'ContentControl'
        elif t=='DebugLogControl':
            el.tag=w+'ListBox'
            el.set('Background','Black')
            el.set('Foreground','#FF13EEA8')
        for k,v in list(el.attrib.items()):
            key=E.QName(k).localname
            if (t=='Frame' and key=='Source') or key in events or key=='AdaptiveUiManager.DisableAutoFit' or (key=='ItemsSource' and any('StaticResource '+key+'}' in v for key in enum_keys)):
                del el.attrib[k]
            elif key=='Loc.Header':
                del el.attrib[k]
                el.set('Header','{preview:Tr '+v+'}')
            elif v.startswith('{lang:TrBind '):
                el.set(k,'{Binding '+v.split(' ')[1].split(',')[0].rstrip('}')+'}')
            elif v.startswith('{lang:Tr '):el.set(k,v.replace('{lang:Tr ','{preview:Tr '))
            elif v.startswith('/ZMQX;component/'):
                path=v.split('component/')[1]
                assets.add(path)
                el.set(k,'/ZM336Preview;component/'+path)
            elif key=='FontSize' and v.startswith('{Binding'):
                ident=el.get(x+'Name','')
                size=16 if ident=='Btn_Function10' else 18 if ident.startswith('Btn_Function') else 20 if ident in ('Label_Statistics61','Label_Statistics62') else 16 if ident=='Label_Title' else 12 if ident.startswith('Btn_Property') else 14
                el.set(k,str(size))
    text=E.tostring(view,encoding='unicode')
    text=text.replace('<UserControl ','<UserControl xmlns:preview="clr-namespace:Offline" ',1)
    text=re.sub(r' xmlns:\w+="clr-namespace:[^"]+"',lambda m:m[0] if 'xmlns:preview=' in m[0] or 'clr-namespace:System;' in m[0] else '',text)
    E.fromstring(text.encode())
    (out/src.name).write_text(text,encoding='utf-8')
    pages.append(src.name)
assert len(pages)==len(set(pages))
items=['<Page Include="obj\\Views\\%s"><Link>Views\\%s</Link></Page>'%(v,v) for v in pages]
for asset in sorted(assets):
    assert (root/asset).is_file()
    items.append('<Resource Include="../ZMSYSTEM/%s"><Link>%s</Link></Resource>'%(asset,asset))
for f in sorted((root/'Languages').glob('*.json')):
    items.append('<EmbeddedResource Include="%s"><LogicalName>%s</LogicalName></EmbeddedResource>'%(f,f.name))
Path('obj/Views.props').write_text('<Project xmlns="http://schemas.microsoft.com/developer/msbuild/2003"><ItemGroup>\n'+'\n'.join(items)+'\n</ItemGroup></Project>',encoding='utf-8')
print(len(pages),'views',len(assets),'images')
msbuild=next(Path(os.environ['ProgramFiles']).glob('Microsoft Visual Studio/*/*/MSBuild/Current/Bin/MSBuild.exe'))
raise SystemExit(subprocess.call([str(msbuild),'Preview.csproj','/nologo','/v:q']))

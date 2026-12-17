using System;
using System.Collections.Generic;
using System.Reflection;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Web.Script.Serialization;

namespace Offline {
 public class TrExtension : MarkupExtension {
    public static Dictionary<string,string> Words = new Dictionary<string,string>();
    readonly string key;
    public TrExtension(string key) { this.key=key; }
    public override object ProvideValue(IServiceProvider services) {
        string text;
        return Words.TryGetValue(key,out text) && !string.IsNullOrEmpty(text) ? text : key;
    }
 }
 public class Pack {
    public Dictionary<string,string> translations {get;set;}
 }

 public class Preview : Window {
    const string Home="MainWindow", Settings="ParameterWindow";
    readonly string[] entries = {
        "MainWindow 主界面","ParameterWindow 参数设置","ProgramPage 程式编辑","MobileCarrierWindow 移载控制","ScanWindow 扫描","ParaPositionPage 视觉对位","SimulatedWindow 模拟窗口","SimulatedPage 模拟页面","WorkingHeightPage 作业高度","CenterCorrectionPage 中心校正","HomePage 复归","LoginWindow 用户登录","CutterSetWindow 刀具设置","CutterFixturePage 刀具治具","CameraPage 相机","MobileCameraPage 移载相机","PathViewWindow 路径","ZM340Window ZM340","ManualWindow 手动控制","ManualCJAxis 手动轴","MainAxis 主轴","AutomaticToolChangePage 自动换刀","LaserWorkHeightSetPage 激光高度","resolutionComputePage 解析度计算","WorkResolutionPage 作业解析度","MillDiameterDialog 刀径检测","MillDiameterDialog2 刀径检测 2","SetBasicMarkStylePage Mark 样式","MarkStatusWindow Mark 状态","ScanCodeBind 扫码绑定","ScanCodeOpenFile 扫码开档","ScanParamLibWindow 扫码参数库","QRWindow 二维码","MVPQRCode 二维码参数","AccountPage 账户","SetLoginWindow 账户设置","UpdatePasswordWindow 修改密码","FingerPage 指纹","DeleteWindow 删除","InsertWindow 插入","DialogWindow 流程提示","MessageWindow 消息","InfoWindow 信息","RightPage 右侧面板","RightFormPage 右侧表单","VersionLog 版本记录","LoadWindow 加载窗口","LoadingWait 加载提示","Waiting 等待","WaitingBox 等待窗口"
    };
    readonly string[] codes={"zh-CN","en-US","de-DE","fr-FR","es-ES","pt-BR","pl-PL","ru-RU","vi-VN","th-TH","ja-JP","ko-KR","hi-IN","ar-SA"};
    readonly string[] langs={"简体中文","English","Deutsch","Français","Español","Português","Polski","Русский","Tiếng Việt","ไทย","日本語","한국어","हिन्दी","العربية"};
    readonly ComboBox pages=new ComboBox(), languages=new ComboBox();
    readonly StackPanel bar=new StackPanel{Orientation=Orientation.Horizontal, Background=new SolidColorBrush(Color.FromRgb(25,66,109))};
    readonly Grid host=new Grid {ClipToBounds=true,Background=Brushes.AliceBlue};
    readonly TextBlock status=new TextBlock{Foreground=Brushes.White,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(6,0,0,0)};
    UserControl view;
    bool loading;
    string current;
    int lastLanguage=-1;
    static readonly string folder=AppDomain.CurrentDomain.BaseDirectory;
    static readonly string check=Path.Combine(folder,"检查结果");
    static string report;
    static void Log(string line){File.AppendAllText(report,line+Environment.NewLine);}
    [STAThread] public static void Main(string[] args){
        bool batch=args.Contains("--check");
        try{
            var app=new Application();
            app.Resources=(ResourceDictionary)Application.LoadComponent(new Uri("Styles.xaml",UriKind.Relative));
            var window=new Preview();
            if(batch){
                Directory.CreateDirectory(check);
                report=Path.Combine(check,"report.txt");
                File.WriteAllText(report,"");
                window.ShowInTaskbar=false;window.ShowActivated=false;
                window.WindowState=WindowState.Normal;window.WindowStyle=WindowStyle.None;
                window.Left=-10000;window.Top=-10000;window.Width=1366;window.Height=768;
                window.Loaded+=delegate {window.Dispatcher.BeginInvoke(new Action(window.Test),DispatcherPriority.ApplicationIdle);};
            }
            app.Run(window);
        }catch(Exception e){
            if(batch){Directory.CreateDirectory(check);File.AppendAllText(Path.Combine(check,"report.txt"),e.ToString());Environment.ExitCode=1;}
            else MessageBox.Show(e.ToString(),"预览加载失败");
        }
    }
    Button ActionButton(string title,Action act){
        var b=new Button{Content=title,Padding=new Thickness(10,4,10,4),Margin=new Thickness(3,5,3,5),Background=Brushes.AliceBlue,BorderThickness=new Thickness(0)};
        b.Click+=delegate {act();};
        bar.Children.Add(b);return b;
    }
    Preview(){
        Title="ZM336AH  ·  无硬件预览   |   F11 全屏   ·   Ctrl+S 截图   ·   Esc 返回";
        WindowState=WindowState.Maximized;MinWidth=920;MinHeight=560;
        Background=Brushes.AliceBlue; UseLayoutRounding=true;
        var root=new DockPanel();
        DockPanel.SetDock(bar,Dock.Top);
        root.Children.Add(bar);root.Children.Add(host);Content=root;
        bar.Children.Add(new TextBlock{Text="无硬件预览",FontWeight=FontWeights.Bold,Foreground=Brushes.White,FontSize=15,Margin=new Thickness(12,0,12,0),VerticalAlignment=VerticalAlignment.Center});
        ActionButton("首页",()=>Go(Home));ActionButton("参数",()=>Go(Settings));
        pages.ItemsSource=entries.Select(v=>v.Split(' ')[1]+"   ·   "+v.Split(' ')[0]).ToArray();
        languages.ItemsSource=langs;
        foreach(var c in new[]{pages,languages}){
            c.Width=c==pages?258:128;c.Margin=new Thickness(4,5,4,5);c.Padding=new Thickness(6,4,6,4);
            c.SelectedIndex=c==pages?0:1; bar.Children.Add(c);
        }
        ActionButton("截图",Capture);ActionButton("全屏 F11",Fullscreen);bar.Children.Add(status);
        pages.SelectionChanged+=delegate{if(!loading)ShowPage();};
        languages.SelectionChanged+=delegate{if(!loading)ShowPage();};
        PreviewKeyDown+=(s,e)=>{
            if(e.Key==Key.F11)Fullscreen();
            else if(e.Key==Key.Escape && bar.Visibility!=Visibility.Visible)Fullscreen();
            else if(e.Key==Key.Escape)Go(Home);
            else if(e.Key==Key.S && Keyboard.Modifiers==ModifierKeys.Control)Capture();
            else return;
            e.Handled=true;
        };
        ShowPage();
    }
    void Fullscreen(){
        bool full=bar.Visibility==Visibility.Visible;
        WindowState=WindowState.Normal;
        WindowStyle=full?WindowStyle.None:WindowStyle.SingleBorderWindow;
        bar.Visibility=full?Visibility.Collapsed:Visibility.Visible;
        WindowState=WindowState.Maximized;
    }
    void Go(string page){
        int n=Array.FindIndex(entries,x=>x.StartsWith(page+" ",StringComparison.Ordinal));
        if(n>=0)pages.SelectedIndex=n;
    }
    T Find<T>(string key) where T:class {var value=view.FindName(key) as T;if(value==null && key!="TabEnvironmental")throw new InvalidOperationException(key);return value;}
    TabControl Tabs(){
        var tab=Find<TabItem>("TabEnvironmental");
        if(tab!=null && tab.Parent is TabControl)return (TabControl)tab.Parent;
        return tab==null?null:ItemsControl.ItemsControlFromItemContainer(tab) as TabControl;
    }
    void ShowPage(){
        loading=true;
        try{
            var name=entries[pages.SelectedIndex].Split(' ')[0];
            var tab=current==Settings && name==current && view!=null?Tabs():null;
            int index=tab==null?0:tab.SelectedIndex;
            int lang=languages.SelectedIndex;
            if(lang!=lastLanguage){
                if(lang==0)TrExtension.Words=new Dictionary<string,string>();
                else using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(codes[lang]+".json"))
                using(var sr=new StreamReader(stream))
                    TrExtension.Words=new JavaScriptSerializer().Deserialize<Pack>(sr.ReadToEnd()).translations;
                lastLanguage=lang;
            }
            current=name;
            host.Children.Clear();
            view=(UserControl)Application.LoadComponent(new Uri("Views/"+name+".xaml",UriKind.Relative));
            var scroll=new ScrollViewer {Content=view,HorizontalScrollBarVisibility=double.IsNaN(view.Width)?ScrollBarVisibility.Disabled:ScrollBarVisibility.Auto,
                VerticalScrollBarVisibility=double.IsNaN(view.Height)?ScrollBarVisibility.Disabled:ScrollBarVisibility.Auto};
            host.Children.Add(scroll);
            status.Text="示例数据 · 不写入设备";
            if(name==Settings){
                Tabs().SelectedIndex=index;
                var combo=Find<ComboBox>("Cb_Country");
                combo.DisplayMemberPath="";combo.SelectedValuePath="";combo.ItemsSource=langs;combo.SelectedIndex=lang;
                combo.SelectionChanged+=delegate{if(!loading && combo.SelectedIndex>=0 && combo==Find<ComboBox>("Cb_Country"))languages.SelectedIndex=combo.SelectedIndex;};
                Find<Grid>("KnifePocketgrid").Visibility=Visibility.Visible;
                foreach(string n in new[]{"Cb_ScanCodeType","Cb_SpindleModel","Cb_SawModel","Cb_SpindleControllerModel","Cb_SawControllerModel"}){
                    var c=Find<ComboBox>(n);
                    c.ItemsSource=n=="Cb_ScanCodeType"?new[]{"USB","CCD"}:new[]{"SepraysBD50","4033-AC-01"};c.SelectedIndex=0;
                }
                foreach(string n in new[]{"Tb_LeftProjPath","Tb_RightProjPath"})Find<TextBox>(n).Text=@"D:\ProjFile-"+(n.Contains("Left")?"L":"R");
                var mes=Find<Frame>("gridMesSetting");
                mes.Content=new TextBlock{Text="MES  ·  无硬件预览未连接外部系统",FontSize=20,Margin=new Thickness(36)};
            }
            if(name=="SetLoginWindow")Find<Frame>("FramePage").Content=Application.LoadComponent(new Uri("Views/RightPage.xaml",UriKind.Relative));
            if(name==Home){
                Find<Label>("Label_Softenttity").Visibility=Visibility.Hidden;
                Find<Label>("Label_DateTime").Content=DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                Find<Label>("Label_Title2").Content="ZM336AH  ·  PREVIEW";
                Find<ListBox>("ListBox_Message").Items.Add("Offline preview  ·  DEMO");
                var rows=Enumerable.Range(1,6).Select(i=>new{ID=i,GATEGORY="Line",PATTERN="00",STARTX="10.876",STARTY="37.933",SECONDX=0,SECONDY=0,ENDX="11.745",ENDY="37.933",SPEED=50,GRIFFE=20,ANGLE=0,CUTTER=1}).ToArray();
                foreach(string n in new[]{"LeftDataGrid","RightDataGrid"})Find<DataGrid>(n).ItemsSource=rows;
            }
            view.AddHandler(Button.ClickEvent,new RoutedEventHandler(ClickView));
        }catch(Exception ex){
            if(report!=null)throw;
            status.Text="页面加载失败";
            host.Children.Clear();host.Children.Add(new TextBox{Text=ex.ToString(),IsReadOnly=true,TextWrapping=TextWrapping.Wrap});
        }finally{loading=false;}
    }
    void ClickView(object sender,RoutedEventArgs e){
        var button=e.OriginalSource as Button;
        if(button==null)return;
        string id=button.Name;
        int number;
        if(current==Home && id.StartsWith("Btn_Function") && int.TryParse(id.Substring(12),out number) && number>0 && number<=10){
            Go(new[]{"LoginWindow","CutterSetWindow","ParaPositionPage","ProgramPage","SimulatedPage","WorkingHeightPage","CenterCorrectionPage",Settings,"HomePage","MobileCarrierWindow"}[number-1]);return;
        }
        switch(id){
            case "Btn_Exit":if(current==Home)Close();else Go(Home);break;
            case "Btn_Minimized":WindowState=WindowState.Minimized;break;
            case "Btn_Ok":case "Btn_Cancel":case "Btn_Close":Go(Home);break;
            case "Btn_ResolutionCompute":Go("resolutionComputePage");break;
            case "Btn_LaserWorkHeightSet":Go("LaserWorkHeightSetPage");break;
            case "Btn_Account":Go("AccountPage");break;
            case "Btn_Right":Go("RightPage");break;
            case "Btn_RightForm":Go("RightFormPage");break;
            case "Btn_FingerForm":Go("FingerPage");break;
            case "Btn_UpdatePassWord":Go("UpdatePasswordWindow");break;
            case "Btn_SetLogin":Go("SetLoginWindow");break;
            default:status.Text="预览模式 · 不执行设备操作";break;
        }
    }
    void Save(string path){
        Dispatcher.Invoke(new Action(()=>{}),DispatcherPriority.ContextIdle);
        host.UpdateLayout();
        var bmp=new RenderTargetBitmap((int)host.ActualWidth,(int)host.ActualHeight,96,96,PixelFormats.Pbgra32);
        bmp.Render(host);
        var png=new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(bmp));
        using(var file=File.Create(path))png.Save(file);
    }
    void Capture(){
        try{
            var dir=Path.Combine(folder,"截图");Directory.CreateDirectory(dir);
            Save(Path.Combine(dir,current+"-"+codes[lastLanguage]+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".png"));
            status.Text="已保存到程序旁的「截图」";
        }catch(Exception e){MessageBox.Show(e.Message);}
    }
    void Test(){
        bar.Visibility=Visibility.Collapsed;
        int failures=0;
        for(int i=0;i<entries.Length;i++){
            try{
                if(i==pages.SelectedIndex)ShowPage();else pages.SelectedIndex=i;
                UpdateLayout();
                if(current==Settings){
                    var tabs=Tabs();
                    for(int j=0;j<tabs.Items.Count;j++){
                        var t=(TabItem)tabs.Items[j];
                        if(t.Visibility!=Visibility.Visible)continue;
                        tabs.SelectedIndex=j;UpdateLayout();Save(Path.Combine(check,"Param-"+j+".png"));
                    }
                }
                Save(Path.Combine(check,current+".png"));Log("OK "+current+" "+view.ActualWidth+"x"+view.ActualHeight);
            }catch(Exception ex){failures++;Log("ERROR "+entries[i]+" "+ex);}
        }
        try{
            Go(Home);
            Find<Button>("Btn_Function8").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            if(current!=Settings)throw new InvalidOperationException("Parameter navigation");
            Tabs().SelectedIndex=3;
            Find<ComboBox>("Cb_Country").SelectedIndex=2;
            if(lastLanguage!=2 || Tabs().SelectedIndex!=3)throw new InvalidOperationException("Language navigation");
            Find<Button>("Btn_Cancel").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            if(current!=Home)throw new InvalidOperationException("Home navigation");
            Log("Navigation OK");
            for(int i=0;i<codes.Length;i++){
                languages.SelectedIndex=i;
                Save(Path.Combine(check,"Home-"+codes[i]+".png"));
                Go(Settings);
                foreach(int j in new[]{0,2,3,10}){
                    Tabs().SelectedIndex=j;
                    Save(Path.Combine(check,"Settings-"+codes[i]+"-"+j+".png"));
                }
                Go(Home);Log("Language OK "+codes[i]);
            }
        }catch(Exception ex){failures++;Log("ERROR switch "+ex);}
        Log("DONE errors="+failures);Application.Current.Shutdown(failures);
    }
 }
}

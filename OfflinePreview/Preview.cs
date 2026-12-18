using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using System.Web.Script.Serialization;
using Shapes = System.Windows.Shapes;

namespace Offline {
 public class TrExtension : MarkupExtension {
    public static Dictionary<string,string> Words = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    readonly string key;
    public string Ctx { get; set; }
    public string Suffix { get; set; }
    public TrExtension() { this.key = string.Empty; }
    public TrExtension(string key) { this.key = key ?? string.Empty; }
    public static string Translate(string k, string ctx = null, string suffix = null) {
        if (string.IsNullOrEmpty(k)) return suffix ?? string.Empty;
        string text;
        if (!string.IsNullOrEmpty(ctx) && Words.TryGetValue(ctx + "|" + k, out text) && !string.IsNullOrEmpty(text))
            return string.IsNullOrEmpty(suffix) ? text : text + suffix;
        if (Words.TryGetValue(k, out text) && !string.IsNullOrEmpty(text))
            return string.IsNullOrEmpty(suffix) ? text : text + suffix;
        var trimmed = k.Trim();
        if (trimmed.Length != k.Length && Words.TryGetValue(trimmed, out text) && !string.IsNullOrEmpty(text))
            return string.IsNullOrEmpty(suffix) ? text : text + suffix;
        return string.IsNullOrEmpty(suffix) ? k : k + suffix;
    }
    public override object ProvideValue(IServiceProvider services) {
        return Translate(key, Ctx, Suffix);
    }
 }
 public class Pack {
    public Dictionary<string,string> translations {get;set;}
 }
 public class SimRightRow {
    public string Index {get;set;}
    public string Info {get;set;}
    public bool GCCheck {get;set;}
    public bool CZCheck {get;set;}
    public Brush CheckBackground {get;set;}
    public Visibility CbVisibility0 {get;set;}
    public Visibility LbVisibility0 {get;set;}
    public Visibility CbVisibility {get;set;}
    public Visibility LbVisibility {get;set;}
 }

 public class Preview : Window {
    const string Home="MainWindow", Settings="ParameterWindow";
    static readonly HashSet<string> MainHosted = new HashSet<string> {
        "ParaPositionPage","ProgramPage","SimulatedPage","WorkingHeightPage",
        "CenterCorrectionPage","CutterFixturePage","HomePage",
        "LaserWorkHeightSetPage","resolutionComputePage","AutomaticToolChangePage",
        "SetBasicMarkStylePage","WorkResolutionPage"
    };
    readonly string[] entries = {
        "MainWindow 主界面","ParameterWindow 参数设置","ProgramPage 程式编辑","MobileCarrierWindow 移载控制","ScanWindow 扫描","ParaPositionPage 视觉对位","SimulatedWindow 模拟窗口","SimulatedPage 模拟页面","WorkingHeightPage 作业高度","CenterCorrectionPage 中心校正","HomePage 复归","LoginWindow 用户登录","CutterSetWindow 刀具设置","CutterFixturePage 刀具治具","CameraPage 相机","MobileCameraPage 移载相机","PathViewWindow 路径","ZM340Window ZM340","ManualWindow 手动控制","ManualCJAxis 手动轴","MainAxis 主轴","AutomaticToolChangePage 自动换刀","LaserWorkHeightSetPage 激光高度","resolutionComputePage 解析度计算","WorkResolutionPage 作业解析度","MillDiameterDialog 刀径检测","MillDiameterDialog2 刀径检测 2","SetBasicMarkStylePage Mark 样式","MarkStatusWindow Mark 状态","ScanCodeBind 扫码绑定","ScanCodeOpenFile 扫码开档","ScanParamLibWindow 扫码参数库","QRWindow 二维码","MVPQRCode 二维码参数","AccountPage 账户","SetLoginWindow 账户设置","UpdatePasswordWindow 修改密码","FingerPage 指纹","DeleteWindow 删除","InsertWindow 插入","DialogWindow 流程提示","MessageWindow 消息","InfoWindow 信息","RightPage 右侧面板","RightFormPage 右侧表单","VersionLog 版本记录","LoadWindow 加载窗口","LoadingWait 加载提示","Waiting 等待","WaitingBox 等待窗口"
    };
    readonly string[] codes={"zh-CN","en-US","de-DE","fr-FR","es-ES","pt-BR","pl-PL","ru-RU","vi-VN","th-TH","ja-JP","ko-KR","hi-IN","ar-SA"};
    readonly string[] langs={"简体中文","English","Deutsch","Français","Español","Português","Polski","Русский","Tiếng Việt","ไทย","日本語","한국어","हिन्दी","العربية"};
    readonly string[] sizes={"自适应","1366×768","1920×1080"};
    readonly ComboBox pages=new ComboBox(), languages=new ComboBox(), resolutions=new ComboBox();
    readonly StackPanel bar=new StackPanel{Orientation=Orientation.Horizontal, Background=new SolidColorBrush(Color.FromRgb(15,39,68))};
    readonly Grid host=new Grid {ClipToBounds=true,Background=Brushes.AliceBlue};
    readonly TextBlock status=new TextBlock{Foreground=Brushes.White,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(8,0,0,0)};
    UserControl view, subView, camView;
    bool loading;
    bool enableLaserWorkHeight;
    bool savedLaserWorkHeight;
    string current;
    string returnPage=Home;
    int lastLanguage=-1;
    static readonly string folder=AppDomain.CurrentDomain.BaseDirectory;
    static readonly string check=Path.Combine(folder,"检查结果");
    static string report;
    static readonly Dictionary<string,BitmapSource> imgCache=new Dictionary<string,BitmapSource>();
    static void Log(string line){File.AppendAllText(report,line+Environment.NewLine);}
    static string T(string k){return TrExtension.Translate(k);}

    [STAThread] public static void Main(string[] args){
        bool batch=args.Contains("--check");
        try{
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));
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
        Title="ZM336AH  ·  无硬件模拟预览   |   F11 全屏   ·   Ctrl+S 截图   ·   Esc 返回";
        WindowState=WindowState.Maximized;MinWidth=920;MinHeight=560;
        Background=Brushes.AliceBlue; UseLayoutRounding=true;
        var root=new DockPanel();
        DockPanel.SetDock(bar,Dock.Top);
        root.Children.Add(bar);root.Children.Add(host);Content=root;
        bar.Children.Add(new TextBlock{Text="ZM336AH 模拟预览",FontWeight=FontWeights.Bold,Foreground=Brushes.White,FontSize=14,Margin=new Thickness(12,0,10,0),VerticalAlignment=VerticalAlignment.Center});
        ActionButton("首页",()=>{returnPage=Home;Go(Home);});ActionButton("参数",()=>{returnPage=Home;Go(Settings);});
        pages.ItemsSource=entries.Select(v=>v.Split(' ')[1]+"   ·   "+v.Split(' ')[0]).ToArray();
        languages.ItemsSource=langs;
        resolutions.ItemsSource=sizes;
        pages.Width=245; languages.Width=124; resolutions.Width=100;
        foreach(var c in new[]{pages,languages,resolutions}){
            c.Margin=new Thickness(4,5,4,5);c.Padding=new Thickness(6,4,6,4);
            c.SelectedIndex=c==languages?1:0; bar.Children.Add(c);
        }
        ActionButton("截图",Capture);ActionButton("全屏 F11",Fullscreen);bar.Children.Add(status);
        pages.SelectionChanged+=delegate{if(!loading)ShowPage();};
        languages.SelectionChanged+=delegate{if(!loading)ShowPage();};
        resolutions.SelectionChanged+=delegate{if(!loading)ApplyResolution();};
        PreviewKeyDown+=(s,e)=>{
            if(e.Key==Key.F11)Fullscreen();
            else if(e.Key==Key.Escape && bar.Visibility!=Visibility.Visible)Fullscreen();
            else if(e.Key==Key.Escape)Go(current==Home?Home:returnPage);
            else if(e.Key==Key.S && Keyboard.Modifiers==ModifierKeys.Control)Capture();
            else return;
            e.Handled=true;
        };
        ShowPage();
    }
    void ApplyResolution(){
        int idx=resolutions.SelectedIndex;
        if(idx==0){ WindowState=WindowState.Maximized; }
        else{
            WindowState=WindowState.Normal;
            Width=idx==1?1366:1920;
            Height=idx==1?768:1080;
        }
    }
    void Fullscreen(){
        bool hide=bar.Visibility==Visibility.Visible;
        bar.Visibility=hide?Visibility.Collapsed:Visibility.Visible;
        WindowStyle=hide?WindowStyle.None:WindowStyle.SingleBorderWindow;
        WindowState=hide?WindowState.Maximized:WindowState.Normal;
    }
    TItem Find<TItem>(string name) where TItem:class {
        object r=null;
        if(subView!=null) r=subView.FindName(name);
        if(r==null && camView!=null) r=camView.FindName(name);
        if(r==null && view!=null) r=view.FindName(name);
        return (TItem)r;
    }
    TItem TryFind<TItem>(UserControl scope,string name) where TItem:class {
        return scope==null?null:scope.FindName(name) as TItem;
    }
    TabControl Tabs(){return (TabControl)((Grid)((Border)((Grid)((Border)((Grid)view.Content).Children[0]).Child).Children[0]).Child).Children[0];}
    void Go(string name){
        int i=Array.FindIndex(entries,v=>v.StartsWith(name+" "));
        if(i<0)return;
        if(pages.SelectedIndex==i)ShowPage();else pages.SelectedIndex=i;
    }
    void GoFrom(string name,string back){returnPage=back;Go(name);}

    static BitmapSource CachedImage(string key,int w,int h,Action<DrawingContext,int,int> draw){
        BitmapSource bmp;
        if(imgCache.TryGetValue(key,out bmp))return bmp;
        var dv=new DrawingVisual();
        using(var dc=dv.RenderOpen()) draw(dc,w,h);
        var rtb=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
        rtb.Render(dv);
        rtb.Freeze();
        imgCache[key]=rtb;
        return rtb;
    }
    static FormattedText MakeText(string s,double size,Brush brush){
        return new FormattedText(s,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,new Typeface("Segoe UI"),size,brush,1.0);
    }
    static BitmapSource BuildPcbCameraImage(string badge,bool withFiducial){
        return CachedImage("pcb_"+badge+"_"+withFiducial,640,512,(dc,w,h)=>{
            var bg=new LinearGradientBrush(Color.FromRgb(14,58,38),Color.FromRgb(22,82,54),35);
            dc.DrawRectangle(bg,null,new Rect(0,0,w,h));
            var gridPen=new Pen(new SolidColorBrush(Color.FromArgb(28,160,235,190)),1);
            for(int x=0;x<w;x+=32) dc.DrawLine(gridPen,new Point(x,0),new Point(x,h));
            for(int y=0;y<h;y+=32) dc.DrawLine(gridPen,new Point(0,y),new Point(w,y));
            // Copper traces
            var tracePen=new Pen(new SolidColorBrush(Color.FromRgb(34,116,74)),4){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            var traceThin=new Pen(new SolidColorBrush(Color.FromRgb(42,132,84)),2);
            dc.DrawLine(tracePen,new Point(40,90),new Point(220,90));
            dc.DrawLine(tracePen,new Point(220,90),new Point(270,140));
            dc.DrawLine(tracePen,new Point(270,140),new Point(590,140));
            dc.DrawLine(tracePen,new Point(50,410),new Point(190,410));
            dc.DrawLine(tracePen,new Point(190,410),new Point(250,350));
            dc.DrawLine(tracePen,new Point(250,350),new Point(580,350));
            dc.DrawLine(traceThin,new Point(110,40),new Point(110,470));
            dc.DrawLine(traceThin,new Point(520,40),new Point(520,470));
            // Routing slot cutout near bottom
            dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromRgb(10,14,18)),new Pen(new SolidColorBrush(Color.FromRgb(180,190,175)),1.2),new Rect(140,432,360,18),8,8);
            // IC package top-left & bottom-right
            var icBrush=new SolidColorBrush(Color.FromRgb(28,32,38));
            var padBrush=new SolidColorBrush(Color.FromRgb(212,175,78));
            var silkPen=new Pen(new SolidColorBrush(Color.FromArgb(190,238,242,240)),1.2);
            dc.DrawRectangle(icBrush,silkPen,new Rect(72,150,92,130));
            for(int i=0;i<6;i++){
                double py=164+i*18;
                dc.DrawRectangle(padBrush,null,new Rect(58,py,14,8));
                dc.DrawRectangle(padBrush,null,new Rect(164,py,14,8));
            }
            // SMD resistors / capacitors
            int[,] smds={{440,86},{490,86},{440,196},{490,196},{450,304},{500,304},{140,320},{185,320}};
            for(int i=0;i<smds.GetLength(0);i++){
                int sx=smds[i,0],sy=smds[i,1];
                dc.DrawRectangle(null,silkPen,new Rect(sx-4,sy-3,36,18));
                dc.DrawRectangle(padBrush,null,new Rect(sx,sy,8,12));
                dc.DrawRectangle(padBrush,null,new Rect(sx+20,sy,8,12));
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(42,38,34)),null,new Rect(sx+8,sy+1,12,10));
            }
            // Center golden fiducial mark with solder-mask clearance
            double cx=w/2.0, cy=h/2.0;
            if(withFiducial){
                dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(9,40,26)),new Pen(new SolidColorBrush(Color.FromRgb(56,142,96)),1.2),new Point(cx,cy),36,36);
                var gold=new RadialGradientBrush(Color.FromRgb(245,216,120),Color.FromRgb(186,142,46));
                dc.DrawEllipse(gold,new Pen(new SolidColorBrush(Color.FromRgb(120,90,26)),1),new Point(cx,cy),18,18);
            }
            // Vias
            int[,] vias={{215,190},{410,165},{225,310},{405,345},{290,85},{365,395}};
            for(int i=0;i<vias.GetLength(0);i++){
                dc.DrawEllipse(padBrush,null,new Point(vias[i,0],vias[i,1]),7,7);
                dc.DrawEllipse(Brushes.Black,null,new Point(vias[i,0],vias[i,1]),3.2,3.2);
            }
            // Subtle vignette & HUD tag
            var vig=new RadialGradientBrush(Color.FromArgb(0,0,0,0),Color.FromArgb(95,0,0,0)){RadiusX=0.72,RadiusY=0.72};
            dc.DrawRectangle(vig,null,new Rect(0,0,w,h));
            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(145,0,12,24)),new Pen(new SolidColorBrush(Color.FromArgb(160,40,200,234)),1),new Rect(10,10,178,24));
            dc.DrawText(MakeText(badge+"  ·  SIMULATED",11.5,new SolidColorBrush(Color.FromRgb(120,238,255))),new Point(18,14));
        });
    }
    static BitmapSource BuildFullPanelImage(){
        return CachedImage("full_panel",700,510,(dc,w,h)=>{
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(26,31,38)),null,new Rect(0,0,w,h));
            var pcb=new SolidColorBrush(Color.FromRgb(18,74,48));
            var edge=new Pen(new SolidColorBrush(Color.FromRgb(180,205,190)),1.5);
            dc.DrawRectangle(pcb,edge,new Rect(48,38,604,434));
            var pad=new SolidColorBrush(Color.FromRgb(212,175,78));
            var ic=new SolidColorBrush(Color.FromRgb(30,34,40));
            var cutPen=new Pen(new SolidColorBrush(Color.FromRgb(64,255,112)),2.4);
            var tabPen=new Pen(new SolidColorBrush(Color.FromRgb(255,214,64)),2){DashStyle=DashStyles.Dash};
            // 2x2 sub-boards
            double[] xs={78,366}; double[] ys={68,268};
            int idx=1;
            foreach(double bx in xs) foreach(double by in ys){
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(22,88,56)),cutPen,new Rect(bx,by,256,174));
                dc.DrawRectangle(ic,null,new Rect(bx+34,by+42,58,64));
                dc.DrawRectangle(ic,null,new Rect(bx+152,by+36,68,48));
                dc.DrawRectangle(pad,null,new Rect(bx+120,by+122,42,16));
                dc.DrawEllipse(pad,null,new Point(bx+16,by+16),4,4);
                dc.DrawEllipse(pad,null,new Point(bx+240,by+158),4,4);
                dc.DrawText(MakeText("PCB-"+idx,11,Brushes.White),new Point(bx+10,by+150));
                idx++;
            }
            dc.DrawLine(tabPen,new Point(350,52),new Point(350,458));
            dc.DrawLine(tabPen,new Point(62,255),new Point(638,255));
            // Panel fiducials & routing marker circles
            dc.DrawEllipse(pad,new Pen(Brushes.Red,1.5),new Point(64,54),6,6);
            dc.DrawEllipse(pad,new Pen(Brushes.Red,1.5),new Point(636,456),6,6);
            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(155,0,12,24)),new Pen(new SolidColorBrush(Color.FromRgb(40,200,234)),1),new Rect(10,10,196,24));
            dc.DrawText(MakeText("FULL PANEL  ·  SIMULATED",11.5,new SolidColorBrush(Color.FromRgb(120,238,255))),new Point(18,14));
        });
    }
    static BitmapSource BuildQrImage(){
        return CachedImage("qr_img",400,400,(dc,w,h)=>{
            dc.DrawImage(BuildPcbCameraImage("QR-CAM",false),new Rect(0,0,w,h));
            double s=180, ox=(w-s)/2, oy=(h-s)/2;
            dc.DrawRectangle(Brushes.White,new Pen(Brushes.Black,2),new Rect(ox-10,oy-10,s+20,s+20));
            int n=12; double cell=s/n;
            for(int r=0;r<n;r++) for(int c=0;c<n;c++){
                bool border=(c==0)||(r==n-1)||(r==0 && c%2==0)||(c==n-1 && r%2==1);
                bool data=((r*7+c*13+r*c)%3==0);
                if(border || data) dc.DrawRectangle(Brushes.Black,null,new Rect(ox+c*cell,oy+r*cell,cell+0.3,cell+0.3));
            }
            dc.DrawRectangle(null,new Pen(Brushes.Lime,2),new Rect(ox-14,oy-14,s+28,s+28));
        });
    }
    static BitmapSource BuildToolCheckImage(){
        return CachedImage("tool_chk",480,300,(dc,w,h)=>{
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(18,22,28)),null,new Rect(0,0,w,h));
            var metal=new LinearGradientBrush(Color.FromRgb(120,130,142),Color.FromRgb(220,228,236),0);
            dc.DrawRectangle(metal,new Pen(Brushes.Gray,1),new Rect(200,20,80,75));
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(165,175,186)),null,new Rect(224,95,32,65));
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(210,198,160)),null,new Rect(235,160,10,80));
            var cross=new Pen(Brushes.Yellow,1){DashStyle=DashStyles.Dash};
            dc.DrawLine(cross,new Point(240,0),new Point(240,h));
            dc.DrawLine(cross,new Point(0,240),new Point(w,240));
            dc.DrawEllipse(null,new Pen(Brushes.Cyan,1.5),new Point(240,240),20,20);
        });
    }
    static BitmapSource BuildFiducialThumb(){
        return CachedImage("mark_thumb",120,120,(dc,w,h)=>{
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(14,58,38)),null,new Rect(0,0,w,h));
            dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(8,36,22)),new Pen(Brushes.LightGreen,1),new Point(60,60),38,38);
            dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(228,188,78)),null,new Point(60,60),20,20);
            var pen=new Pen(Brushes.Cyan,1);
            dc.DrawLine(pen,new Point(60,0),new Point(60,120));
            dc.DrawLine(pen,new Point(0,60),new Point(120,60));
        });
    }
    static BitmapSource BuildFingerThumb(){
        return CachedImage("finger_thumb",120,140,(dc,w,h)=>{
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(20,28,38)),null,new Rect(0,0,w,h));
            var pen=new Pen(new SolidColorBrush(Color.FromRgb(80,210,240)),1.4);
            for(int r=10;r<=48;r+=7) dc.DrawEllipse(null,pen,new Point(60,70),r*0.78,r);
        });
    }

    static readonly string[] colSpecsKeys={
        "PCB板条码","扫码时间","分板开始时间","分板结束时间","单片工时(s)","档案名称","当日累计产量",
        "主轴1转速","主轴2转速","左切割速度","右切割速度","铣刀1直径","铣刀2直径","铣刀1寿命","铣刀2寿命","锯片寿命","断刀检测情况"
    };
    UIElement BuildMesPreview(){
        var root=new Grid{Background=Brushes.White};
        root.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        root.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});
        var cfgCard=new Border{
            Background=Brushes.White,BorderBrush=Brushes.Gray,BorderThickness=new Thickness(1),
            CornerRadius=new CornerRadius(0),Padding=new Thickness(12,10,12,10),Margin=new Thickness(0,0,0,8)
        };
        var cfgStack=new StackPanel();
        var hdr=new Grid{Margin=new Thickness(0,0,0,6)};
        hdr.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
        hdr.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
        hdr.Children.Add(new TextBlock{Text=T("MES连接参数设置"),FontSize=14,Foreground=Brushes.Black,VerticalAlignment=VerticalAlignment.Center});
        var badge=new Border{
            Background=new SolidColorBrush(Color.FromRgb(245,248,255)),BorderBrush=new SolidColorBrush(Color.FromRgb(126,180,234)),
            BorderThickness=new Thickness(1),Padding=new Thickness(8,2,8,2)
        };
        badge.Child=new TextBlock{Text=T("离线预览模式 · 模拟MES与本地CSV数据"),FontSize=12,Foreground=new SolidColorBrush(Color.FromRgb(65,140,240))};
        Grid.SetColumn(badge,1); hdr.Children.Add(badge);
        cfgStack.Children.Add(hdr);
        var form=new Grid{Margin=new Thickness(0,2,0,6)};
        for(int i=0;i<3;i++){
            form.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
            form.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star),MaxWidth=190});
            form.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        }
        form.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
        var fields=new[]{
            new[]{"IP地址:","192.168.10.20"}, new[]{"端口:","8080"}, new[]{"超时时间(毫秒):","3000"},
            new[]{"站位名称:","DEPANEL-01"}, new[]{"线体编号:","SMT-LINE-02"}, new[]{"设备编号:","ZM336AH-01"},
            new[]{"基础URL:","http://mes.factory.local/api"}, new[]{"重试次数:","3"}, new[]{"心跳间隔(秒):","30"}
        };
        for(int i=0;i<fields.Length;i++){
            int r=i/3, c=(i%3)*2;
            var lb=new TextBlock{Text=T(fields[i][0]),FontSize=13,Foreground=Brushes.Black,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(c==0?0:16,3,6,3)};
            var tb=new TextBox{Text=fields[i][1],FontSize=13,Margin=new Thickness(0,3,4,3),MinHeight=24,Padding=new Thickness(4,2,4,2),VerticalContentAlignment=VerticalAlignment.Center};
            Grid.SetRow(lb,r); Grid.SetColumn(lb,c); form.Children.Add(lb);
            Grid.SetRow(tb,r); Grid.SetColumn(tb,c+1); form.Children.Add(tb);
        }
        cfgStack.Children.Add(form);
        var actions=new WrapPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,4,0,0)};
        actions.Children.Add(new CheckBox{Content=T("启用MES"),IsChecked=true,FontSize=13,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,4,14,4)});
        actions.Children.Add(new CheckBox{Content=T("在线模式"),IsChecked=true,FontSize=13,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,4,16,4)});
        foreach(var cap in new[]{"保存","上传条码","获取条码状态","开启心跳","关闭心跳","上传数据"}){
            var btn=new Button{Content=T(cap),FontSize=13,Padding=new Thickness(10,3,10,3),MinHeight=28,Margin=new Thickness(0,3,8,3)};
            actions.Children.Add(btn);
        }
        cfgStack.Children.Add(actions);
        cfgCard.Child=cfgStack;
        Grid.SetRow(cfgCard,0); root.Children.Add(cfgCard);
        var csvCard=new Border{
            Background=Brushes.White,BorderBrush=Brushes.Gray,BorderThickness=new Thickness(1),
            CornerRadius=new CornerRadius(0),Padding=new Thickness(12,10,12,10)
        };
        var csvGrid=new Grid();
        csvGrid.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        csvGrid.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});
        var csvHdr=new Grid{Margin=new Thickness(0,0,0,6)};
        csvHdr.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
        csvHdr.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
        csvHdr.Children.Add(new TextBlock{Text=T("本地MES数据记录 (CSV)"),FontSize=14,Foreground=Brushes.Black,VerticalAlignment=VerticalAlignment.Center});
        var csvBtns=new StackPanel{Orientation=Orientation.Horizontal};
        csvBtns.Children.Add(new Button{Content=T("刷新"),FontSize=13,Padding=new Thickness(10,3,10,3),MinHeight=28,Margin=new Thickness(0,0,8,0)});
        csvBtns.Children.Add(new Button{Content=T("导出CSV"),FontSize=13,Foreground=new SolidColorBrush(Color.FromRgb(65,140,240)),Padding=new Thickness(10,3,10,3),MinHeight=28});
        Grid.SetColumn(csvBtns,1); csvHdr.Children.Add(csvBtns);
        Grid.SetRow(csvHdr,0); csvGrid.Children.Add(csvHdr);
        var dg=new DataGrid{
            AutoGenerateColumns=false,IsReadOnly=true,CanUserAddRows=false,HeadersVisibility=DataGridHeadersVisibility.Column,
            GridLinesVisibility=DataGridGridLinesVisibility.All,HorizontalGridLinesBrush=Brushes.Gainsboro,VerticalGridLinesBrush=Brushes.Gainsboro,
            BorderBrush=Brushes.LightGray,BorderThickness=new Thickness(1),RowHeight=28,ColumnHeaderHeight=30,
            Background=Brushes.White,AlternatingRowBackground=new SolidColorBrush(Color.FromRgb(248,250,252)),FontSize=12
        };
        var colProps=new[]{"Sn","ScanTime","StartTime","EndTime","Ct","Program","Output","Rpm1","Rpm2","LeftSpd","RightSpd","Dia1","Dia2","Life1","Life2","SawLife","BrokenCheck"};
        for(int i=0;i<colSpecsKeys.Length;i++){
            dg.Columns.Add(new DataGridTextColumn{Header=T(colSpecsKeys[i]),Binding=new Binding(colProps[i]),MinWidth=76});
        }
        dg.ItemsSource=new[]{
            new{Sn="PCB202612170001",ScanTime="09:12:04",StartTime="09:12:06",EndTime="09:12:24",Ct="18.2",Program="MAIN_BOARD_L",Output=1251,Rpm1=45000,Rpm2=45000,LeftSpd=35,RightSpd=35,Dia1="1.60",Dia2="1.60",Life1="12.4/25m",Life2="11.8/25m",SawLife="180/300m",BrokenCheck="PASS"},
            new{Sn="PCB202612170002",ScanTime="09:12:30",StartTime="09:12:32",EndTime="09:12:50",Ct="18.0",Program="MAIN_BOARD_R",Output=1252,Rpm1=45000,Rpm2=45000,LeftSpd=35,RightSpd=35,Dia1="1.60",Dia2="1.60",Life1="12.6/25m",Life2="12.0/25m",SawLife="181/300m",BrokenCheck="PASS"},
            new{Sn="PCB202612170003",ScanTime="09:12:55",StartTime="09:12:57",EndTime="09:13:15",Ct="17.9",Program="MAIN_BOARD_L",Output=1253,Rpm1=45000,Rpm2=45000,LeftSpd=35,RightSpd=35,Dia1="1.60",Dia2="1.60",Life1="12.8/25m",Life2="12.2/25m",SawLife="182/300m",BrokenCheck="PASS"},
            new{Sn="PCB202612170004",ScanTime="09:13:21",StartTime="09:13:23",EndTime="09:13:41",Ct="18.1",Program="MAIN_BOARD_R",Output=1254,Rpm1=45000,Rpm2=45000,LeftSpd=35,RightSpd=35,Dia1="1.60",Dia2="1.60",Life1="13.0/25m",Life2="12.4/25m",SawLife="183/300m",BrokenCheck="PASS"}
        };
        Grid.SetRow(dg,1); csvGrid.Children.Add(dg);
        csvCard.Child=csvGrid;
        Grid.SetRow(csvCard,1); root.Children.Add(csvCard);
        return root;
    }

    object[] SamplePathRows(){
        return Enumerable.Range(1,6).Select(i=>new{ID=i,GATEGORY=T("线"),PATTERN="00",STARTX=(10.8+i*5.2).ToString("F3"),STARTY="37.933",SECONDX=0,SECONDY=0,ENDX=(15.7+i*5.2).ToString("F3"),ENDY="37.933",SPEED=50,GRIFFE=20,ANGLE=0,CUTTER=1}).ToArray();
    }

    void SetupCameraView(UserControl cam,FrameworkElement container,string mode,string badge){
        if(cam==null)return;
        cam.Width=double.NaN;cam.Height=double.NaN;
        cam.HorizontalAlignment=HorizontalAlignment.Stretch;
        cam.VerticalAlignment=VerticalAlignment.Stretch;
        var canvas=TryFind<Canvas>(cam,"canvas");
        var img=TryFind<Image>(cam,"img");
        if(canvas==null || img==null)return;
        canvas.ClipToBounds=true;
        img.Source=BuildPcbCameraImage(badge,mode!="MobileCameraPage");
        img.Stretch=Stretch.Fill;
        Panel.SetZIndex(img,1);
        // Add yellow center crosshairs matching CameraPage.xaml.cs
        Shapes.Line lineV=null, lineH=null;
        foreach(UIElement ch in canvas.Children){
            var fe=ch as Shapes.Line;
            if(fe!=null && Equals(fe.Tag,"sim_v")) lineV=fe;
            if(fe!=null && Equals(fe.Tag,"sim_h")) lineH=fe;
        }
        if(lineV==null){lineV=new Shapes.Line{Tag="sim_v",Stroke=Brushes.Yellow,StrokeThickness=1,IsHitTestVisible=false};Panel.SetZIndex(lineV,2);canvas.Children.Add(lineV);}
        if(lineH==null){lineH=new Shapes.Line{Tag="sim_h",Stroke=Brushes.Yellow,StrokeThickness=1,IsHitTestVisible=false};Panel.SetZIndex(lineH,3);canvas.Children.Add(lineH);}
        var rect1=TryFind<Shapes.Rectangle>(cam,"rect1");
        var rect=TryFind<Shapes.Rectangle>(cam,"rect");
        var rect2=TryFind<Shapes.Rectangle>(cam,"rect2");
        var ellipse=TryFind<Shapes.Ellipse>(cam,"ellipse");
        var ellipse1=TryFind<Shapes.Ellipse>(cam,"ellipse1");
        var markRect=TryFind<Shapes.Rectangle>(cam,"Markrect");
        var curRect=TryFind<Shapes.Rectangle>(cam,"curRect");
        if(rect1!=null)Panel.SetZIndex(rect1,5);
        if(rect!=null)Panel.SetZIndex(rect,6);
        if(curRect!=null)Panel.SetZIndex(curRect,15);
        if(rect2!=null){Panel.SetZIndex(rect2,16);rect2.Width=36;rect2.Height=72;}
        if(ellipse!=null){Panel.SetZIndex(ellipse,17);ellipse.Width=36;ellipse.Height=36;}
        if(ellipse1!=null)Panel.SetZIndex(ellipse1,21);
        bool isMobile=mode=="MobileCameraPage";
        bool showSearchRoi=!isMobile && mode!="ProgramPage" && mode!="SimulatedPage" && mode!="LaserWorkHeightSetPage";
        bool showInnerRoi=!isMobile && (mode=="CameraPage" || mode=="SetBasicMarkStylePage" || mode=="resolutionComputePage");
        bool showCutter=!isMobile;
        if(rect1!=null)rect1.Visibility=showSearchRoi?Visibility.Visible:Visibility.Hidden;
        if(rect!=null)rect.Visibility=showInnerRoi?Visibility.Visible:Visibility.Hidden;
        if(ellipse1!=null)ellipse1.Visibility=showInnerRoi?Visibility.Visible:Visibility.Hidden;
        if(rect2!=null)rect2.Visibility=showCutter?Visibility.Visible:Visibility.Hidden;
        if(ellipse!=null)ellipse.Visibility=showCutter?Visibility.Visible:Visibility.Hidden;
        if(markRect!=null)markRect.Visibility=Visibility.Hidden;
        if(curRect!=null)curRect.Visibility=Visibility.Hidden;
        Action<FrameworkElement,double,double> centerAt=(fe,cw,ch)=>{
            if(fe==null)return;
            Canvas.SetLeft(fe,(cw-fe.Width)/2.0);
            Canvas.SetTop(fe,(ch-fe.Height)/2.0);
        };
        Action fit=delegate{
            double cw=container!=null && container.ActualWidth>20?container.ActualWidth:(cam.ActualWidth>20?cam.ActualWidth:560);
            double ch=container!=null && container.ActualHeight>20?container.ActualHeight:(cam.ActualHeight>20?cam.ActualHeight:420);
            canvas.Width=cw;canvas.Height=ch;
            img.ClearValue(FrameworkElement.WidthProperty);img.ClearValue(FrameworkElement.HeightProperty);
            img.Width=cw;img.Height=ch;
            Canvas.SetLeft(img,0);Canvas.SetTop(img,0);
            lineV.X1=cw/2.0;lineV.X2=cw/2.0;lineV.Y1=0;lineV.Y2=ch;
            lineH.X1=0;lineH.X2=cw;lineH.Y1=ch/2.0;lineH.Y2=ch/2.0;
            centerAt(rect1,cw,ch);centerAt(rect,cw,ch);centerAt(ellipse1,cw,ch);
            centerAt(rect2,cw,ch);centerAt(ellipse,cw,ch);
        };
        fit();
        if(container!=null) container.SizeChanged+=delegate{fit();};
        cam.SizeChanged+=delegate{fit();};
        Dispatcher.BeginInvoke(fit,DispatcherPriority.Loaded);
        Dispatcher.BeginInvoke(fit,DispatcherPriority.ContextIdle);
        // Right-click camera view toggles the real CameraPopup jog/exposure panel
        var popup=TryFind<Popup>(cam,"CameraPopup");
        if(popup!=null){
            canvas.MouseRightButtonUp+=(s,e)=>{popup.Placement=PlacementMode.MousePoint;popup.IsOpen=!popup.IsOpen;e.Handled=true;};
            cam.AddHandler(Button.ClickEvent,new RoutedEventHandler((s,e)=>{
                var b=e.OriginalSource as Button;
                if(b!=null && b.Foreground==Brushes.Red && string.IsNullOrEmpty(Convert.ToString(b.Content))) popup.IsOpen=false;
            }));
        }
    }

    void FitImageCanvas(UserControl scope,string canvasName,string imgName,BitmapSource src,bool addCross){
        var cv=TryFind<Canvas>(scope,canvasName);
        var im=TryFind<Image>(scope,imgName);
        if(im!=null){im.Source=src;im.Stretch=Stretch.Fill;}
        if(cv==null || im==null)return;
        cv.ClipToBounds=true;
        Shapes.Line lv=null,lh=null;
        if(addCross){
            lv=new Shapes.Line{Stroke=Brushes.Yellow,StrokeThickness=1,IsHitTestVisible=false};Panel.SetZIndex(lv,5);cv.Children.Add(lv);
            lh=new Shapes.Line{Stroke=Brushes.Yellow,StrokeThickness=1,IsHitTestVisible=false};Panel.SetZIndex(lh,6);cv.Children.Add(lh);
        }
        Action fit=delegate{
            double cw=cv.ActualWidth, ch=cv.ActualHeight;
            if(cw<10 || ch<10)return;
            im.ClearValue(FrameworkElement.WidthProperty);im.ClearValue(FrameworkElement.HeightProperty);
            im.Width=cw;im.Height=ch;
            Canvas.SetLeft(im,0);Canvas.SetTop(im,0);
            if(lv!=null){lv.X1=cw/2;lv.X2=cw/2;lv.Y1=0;lv.Y2=ch;}
            if(lh!=null){lh.X1=0;lh.X2=cw;lh.Y1=ch/2;lh.Y2=ch/2;}
        };
        cv.SizeChanged+=delegate{fit();};
        Dispatcher.BeginInvoke(fit,DispatcherPriority.Loaded);
        Dispatcher.BeginInvoke(fit,DispatcherPriority.ContextIdle);
    }

    void InitMainWindow(UserControl mw){
        var soft=TryFind<Label>(mw,"Label_Softenttity"); if(soft!=null)soft.Visibility=Visibility.Hidden;
        var dt=TryFind<Label>(mw,"Label_DateTime"); if(dt!=null)dt.Content=DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        var t2=TryFind<Label>(mw,"Label_Title2"); if(t2!=null)t2.Content="ZM336AH  ·  PREVIEW";
        var msg=TryFind<ListBox>(mw,"ListBox_Message"); if(msg!=null)msg.Items.Add("Offline preview  ·  DEMO");
        var rows=SamplePathRows();
        foreach(string n in new[]{"LeftDataGrid","RightDataGrid"}){var dg=TryFind<DataGrid>(mw,n);if(dg!=null)dg.ItemsSource=rows;}
        var tb4=TryFind<TextBlock>(mw,"Tb_Property4"); if(tb4!=null)tb4.Text="1026-L.pro";
        var tb8=TryFind<TextBlock>(mw,"Tb_Property8"); if(tb8!=null)tb8.Text="Test1217-R.pro";
        var thumb=BuildFiducialThumb();
        foreach(string n in new[]{"LeftMarkImage1","LeftMarkImage2","RightMarkImage1","RightMarkImage2"}){var im=TryFind<Image>(mw,n);if(im!=null)im.Source=thumb;}
    }

    void InitSubPage(string name,UserControl sub){
        if(sub==null)return;
        sub.Width=double.NaN;sub.Height=double.NaN;
        sub.HorizontalAlignment=HorizontalAlignment.Stretch;
        sub.VerticalAlignment=VerticalAlignment.Stretch;
        if(name=="WorkingHeightPage"){
            var btnLaser=TryFind<Button>(sub,"Btn_LaserAltimetry");
            var btnPos=TryFind<Button>(sub,"Btn_PosCheck");
            if(btnLaser!=null)btnLaser.Visibility=enableLaserWorkHeight?Visibility.Visible:Visibility.Collapsed;
            if(btnPos!=null)Grid.SetColumnSpan(btnPos,enableLaserWorkHeight?1:3);
        }
        if(name=="AutomaticToolChangePage"){
            var pic=TryFind<Image>(sub,"pic");
            if(pic!=null){pic.Source=BuildToolCheckImage();pic.Stretch=Stretch.Uniform;}
        }
    }

    void ShowPage(){
        loading=true;
        try{
            var entry=entries[pages.SelectedIndex];
            var name=entry.Split(' ')[0];
            var cnLabel=entry.Split(' ')[1];
            var tab=current==Settings && name==current && view!=null?Tabs():null;
            int index=tab==null?0:tab.SelectedIndex;
            int lang=languages.SelectedIndex;
            if(lang!=lastLanguage){
                if(lang==0)TrExtension.Words=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
                else using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(codes[lang]+".json"))
                using(var sr=new StreamReader(stream))
                    TrExtension.Words=new Dictionary<string,string>(new JavaScriptSerializer().Deserialize<Pack>(sr.ReadToEnd()).translations, StringComparer.OrdinalIgnoreCase);
                lastLanguage=lang;
            }
            current=name;
            subView=null;camView=null;
            host.Children.Clear();
            if(MainHosted.Contains(name)){
                // 1:1 composite hosting inside MainWindow (CameraContainer + InfopageContainer)
                view=(UserControl)Application.LoadComponent(new Uri("Views/MainWindow.xaml",UriKind.Relative));
                host.Children.Add(view);
                InitMainWindow(view);
                host.UpdateLayout();
                bool showCam=name!="HomePage";
                var mainMenu=TryFind<UIElement>(view,"MainMenu");
                var camBorder=TryFind<Border>(view,"CameraBorder");
                var camFrame=TryFind<Frame>(view,"CameraContainer");
                var infoTable=TryFind<UIElement>(view,"InfoTable");
                var infoFrame=TryFind<Frame>(view,"InfopageContainer");
                if(showCam && camBorder!=null && camFrame!=null){
                    if(mainMenu!=null)mainMenu.Visibility=Visibility.Hidden;
                    camBorder.Visibility=Visibility.Visible;
                    camFrame.Visibility=Visibility.Visible;
                    camView=(UserControl)Application.LoadComponent(new Uri("Views/CameraPage.xaml",UriKind.Relative));
                    camFrame.Content=camView;
                    SetupCameraView(camView,camBorder,name,"CCD-1");
                }
                if(infoFrame!=null){
                    if(infoTable!=null)infoTable.Visibility=Visibility.Hidden;
                    infoFrame.Visibility=Visibility.Visible;
                    subView=(UserControl)Application.LoadComponent(new Uri("Views/"+name+".xaml",UriKind.Relative));
                    infoFrame.Content=subView;
                    InitSubPage(name,subView);
                    subView.AddHandler(Button.ClickEvent,new RoutedEventHandler(ClickView));
                }
                status.Text=showCam?("1:1 界面模拟 · "+cnLabel+"（右键相机画面可打开操控面板）"):("1:1 界面模拟 · "+cnLabel);
                view.AddHandler(Button.ClickEvent,new RoutedEventHandler(ClickView));
                return;
            }
            view=(UserControl)Application.LoadComponent(new Uri("Views/"+name+".xaml",UriKind.Relative));
            bool stretchRoot=double.IsNaN(view.Width) && double.IsNaN(view.Height);
            if(stretchRoot){
                host.Children.Add(view);
            }else{
                var scroll=new ScrollViewer {Content=view,HorizontalScrollBarVisibility=double.IsNaN(view.Width)?ScrollBarVisibility.Disabled:ScrollBarVisibility.Auto,
                    VerticalScrollBarVisibility=double.IsNaN(view.Height)?ScrollBarVisibility.Disabled:ScrollBarVisibility.Auto};
                host.Children.Add(scroll);
            }
            status.Text="示例数据 · 离线模拟预览";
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
                var logBox=view.FindName("Lb_LoginRecord") as ListBox;
                if(logBox!=null){
                    logBox.Items.Add("2026-12-17 08:30:12  -->  Admin (Level 3) Login");
                    logBox.Items.Add("2026-12-17 09:05:44  -->  Engineer (Level 2) Login");
                    logBox.Items.Add("2026-12-17 10:18:03  -->  Operator (Level 1) Login");
                }
                var markImg=TryFind<Image>(view,"BasicMarkStyle1");
                if(markImg!=null)markImg.Source=BuildFiducialThumb();
                var mes=Find<Frame>("gridMesSetting");
                mes.Content=BuildMesPreview();
                var cbLaser=view.FindName("Cb_EnableLaserWorkHeight") as CheckBox;
                var btnLaserSet=view.FindName("Btn_LaserWorkHeightSet") as Button;
                Action syncLaser=delegate{if(btnLaserSet!=null)btnLaserSet.Visibility=enableLaserWorkHeight?Visibility.Visible:Visibility.Collapsed;};
                if(cbLaser!=null){
                    cbLaser.IsChecked=enableLaserWorkHeight;
                    RoutedEventHandler onLaserToggle=delegate{if(!loading){enableLaserWorkHeight=cbLaser.IsChecked==true;syncLaser();}};
                    cbLaser.Checked+=onLaserToggle;
                    cbLaser.Unchecked+=onLaserToggle;
                }
                syncLaser();
            }
            else if(name==Home){
                InitMainWindow(view);
                status.Text="1:1 界面模拟 · 主界面";
            }
            else if(name=="CameraPage" || name=="MobileCameraPage"){
                camView=view;
                SetupCameraView(camView,host,name,name=="CameraPage"?"CCD-1":"CARRIER-CAM");
                status.Text="1:1 界面模拟 · "+cnLabel+"（右键可打开操控面板）";
            }
            else if(name=="MobileCarrierWindow"){
                var camBorder=TryFind<Border>(view,"CameraBorder");
                var camFrame=TryFind<Frame>(view,"CameraContainer");
                if(camBorder!=null && camFrame!=null){
                    camBorder.Visibility=Visibility.Visible;
                    camFrame.Visibility=Visibility.Visible;
                    camFrame.ClearValue(FrameworkElement.WidthProperty);
                    camFrame.ClearValue(FrameworkElement.HeightProperty);
                    camFrame.HorizontalAlignment=HorizontalAlignment.Stretch;
                    camFrame.VerticalAlignment=VerticalAlignment.Stretch;
                    camView=(UserControl)Application.LoadComponent(new Uri("Views/MobileCameraPage.xaml",UriKind.Relative));
                    camFrame.Content=camView;
                    SetupCameraView(camView,camBorder,"MobileCameraPage","CARRIER-CAM");
                }
                status.Text="1:1 界面模拟 · 移载控制（含模拟移载相机）";
            }
            else if(name=="ScanWindow"){
                FitImageCanvas(view,"canvas","img",BuildPcbCameraImage("CCD-SCAN",true),true);
                FitImageCanvas(view,"canvas1","img1",BuildFullPanelImage(),false);
                var dg=TryFind<DataGrid>(view,"DataGrid");if(dg!=null)dg.ItemsSource=SamplePathRows();
                status.Text="1:1 界面模拟 · 整版扫描编辑";
            }
            else if(name=="SimulatedWindow"){
                FitImageCanvas(view,"canvas","img",BuildPcbCameraImage("CCD-SIM",true),true);
                status.Text="1:1 界面模拟 · 模拟窗口";
            }
            else if(name=="PathViewWindow"){
                FitImageCanvas(view,"canvas1","img1",BuildFullPanelImage(),false);
                status.Text="1:1 界面模拟 · 路径预览";
            }
            else if(name=="QRWindow"){
                FitImageCanvas(view,"canvas","img",BuildQrImage(),false);
                var qrHost=TryFind<ContentControl>(view,"QRmodeSet");
                if(qrHost!=null) qrHost.Content=Application.LoadComponent(new Uri("Views/MVPQRCode.xaml",UriKind.Relative));
                status.Text="1:1 界面模拟 · 二维码解析";
            }
            else if(name=="FingerPage"){
                var fp=BuildFingerThumb();
                foreach(string n in new[]{"img1","img2","img3"}){var im=TryFind<Image>(view,n);if(im!=null && im.Source==null){im.Source=fp;im.Stretch=Stretch.Uniform;}}
            }
            else if(name=="SetLoginWindow"){
                var udg=TryFind<DataGrid>(view,"UserDataGrid");
                if(udg!=null){
                    udg.ItemsSource=new[]{
                        new{Index="1",UserName="ZM",RightName=""},
                        new{Index="2",UserName="Root",RightName=T("最高权限")},
                        new{Index="3",UserName="Def_Superintendent",RightName=T("管理者")},
                        new{Index="4",UserName="Def_Engineer",RightName=T("工程人员")},
                        new{Index="5",UserName="Def_Operator",RightName=T("操作人员")}
                    };
                }
                var rf=(UserControl)Application.LoadComponent(new Uri("Views/RightFormPage.xaml",UriKind.Relative));
                var rdg=TryFind<DataGrid>(rf,"RightDataGrid");
                if(rdg!=null){
                    rdg.ItemsSource=new[]{
                        new SimRightRow{Index="No.",Info="",GCCheck=false,CZCheck=false,CheckBackground=new SolidColorBrush(Color.FromRgb(0,129,129)),CbVisibility0=Visibility.Hidden,LbVisibility0=Visibility.Visible,CbVisibility=Visibility.Hidden,LbVisibility=Visibility.Visible},
                        new SimRightRow{Index="1",Info=T("刀具"),GCCheck=true,CZCheck=true,CheckBackground=Brushes.Transparent,CbVisibility0=Visibility.Visible,LbVisibility0=Visibility.Hidden,CbVisibility=Visibility.Visible,LbVisibility=Visibility.Hidden},
                        new SimRightRow{Index="3",Info=T("程式"),GCCheck=true,CZCheck=false,CheckBackground=Brushes.Transparent,CbVisibility0=Visibility.Visible,LbVisibility0=Visibility.Hidden,CbVisibility=Visibility.Visible,LbVisibility=Visibility.Hidden},
                        new SimRightRow{Index="12",Info=T("清除累计记录"),GCCheck=true,CZCheck=true,CheckBackground=Brushes.Transparent,CbVisibility0=Visibility.Visible,LbVisibility0=Visibility.Hidden,CbVisibility=Visibility.Visible,LbVisibility=Visibility.Hidden}
                    };
                }
                Find<Frame>("FramePage").Content=rf;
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
        if((current==Home || MainHosted.Contains(current)) && id.StartsWith("Btn_Function") && int.TryParse(id.Substring(12),out number) && number>0 && number<=10){
            GoFrom(new[]{"LoginWindow","CutterFixturePage","ParaPositionPage","ProgramPage","SimulatedPage","WorkingHeightPage","CenterCorrectionPage",Settings,"HomePage","MobileCarrierWindow"}[number-1],Home);return;
        }
        switch(id){
            case "Btn_Exit":case "Bt_Exit":if(current==Home)Close();else Go(returnPage);break;
            case "Btn_Minimized":WindowState=WindowState.Minimized;break;
            case "Btn_Ok":savedLaserWorkHeight=enableLaserWorkHeight;Go(Home);break;
            case "Btn_Cancel":enableLaserWorkHeight=savedLaserWorkHeight;Go(Home);break;
            case "Btn_Close":Go(returnPage);break;
            case "Bt_ScanWindow":GoFrom("ScanWindow",current);break;
            case "Btn_ResolutionCompute":GoFrom("resolutionComputePage",Settings);break;
            case "Btn_LaserWorkHeightSet":GoFrom("LaserWorkHeightSetPage",Settings);break;
            case "Btn_TargetSet":GoFrom("SetBasicMarkStylePage",Settings);break;
            case "Btn_Account":GoFrom("AccountPage",Settings);break;
            case "Btn_Right":GoFrom("RightPage",Settings);break;
            case "Btn_RightForm":GoFrom("RightFormPage",Settings);break;
            case "Btn_FingerForm":GoFrom("FingerPage",Settings);break;
            case "Btn_UpdatePassWord":GoFrom("UpdatePasswordWindow",Settings);break;
            case "Btn_SetLogin":GoFrom("SetLoginWindow",Settings);break;
            default:status.Text="预览模式 · 不执行设备操作";break;
        }
    }
    void Save(string path){
        Dispatcher.Invoke(new Action(()=>{}),DispatcherPriority.ContextIdle);
        host.UpdateLayout();
        Dispatcher.Invoke(new Action(()=>{}),DispatcherPriority.ContextIdle);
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
        enableLaserWorkHeight=true;savedLaserWorkHeight=true;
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
                if(current=="MobileCarrierWindow"){
                    var mcTabs=view.FindName("TabFlow") as TabControl;
                    if(mcTabs!=null){
                        for(int j=1;j<mcTabs.Items.Count;j++){
                            var t=(TabItem)mcTabs.Items[j];
                            if(t.Visibility!=Visibility.Visible)continue;
                            mcTabs.SelectedIndex=j;UpdateLayout();Save(Path.Combine(check,"MobileCarrier-tab"+j+".png"));
                        }
                        mcTabs.SelectedIndex=0;UpdateLayout();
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
            // Verify 1:1 MainWindow composite hosting + simulated camera image on key hosted pages
            languages.SelectedIndex=0;
            foreach(string hp in new[]{"ParaPositionPage","ProgramPage","WorkingHeightPage"}){
                Go(hp);
                if(subView==null || camView==null)throw new InvalidOperationException(hp+" not hosted with camera");
                var camImg=TryFind<Image>(camView,"img");
                if(camImg==null || camImg.Source==null)throw new InvalidOperationException(hp+" missing camera image");
                Save(Path.Combine(check,"Hosted-zh-CN-"+hp+".png"));
            }
            Go("ScanWindow");
            Save(Path.Combine(check,"Hosted-zh-CN-ScanWindow.png"));
            // Verify all 25 maintenance axis/other tabs keep identical outer & inner container dimensions
            // AND all 22 axis tabs keep identical (X,Y,W,H) & FontSize for every common control across zh-CN, en-US, de-DE
            foreach(int li in new[]{0, 1, 2}){
                languages.SelectedIndex=li;
                Go(Settings);
                Tabs().SelectedIndex=7;
                UpdateLayout();
                var axisTc=Find<TabControl>("AxisTabControl");
                double refOuterW=-1, refOuterH=-1, refTopH=-1, refLeftW=-1, refLeftH=-1, refRightW=-1, refRightH=-1;
                var refB0=new List<Rect>();
                var refB1=new Dictionary<string,Rect>();
                var refB1Opt=new Dictionary<string,Rect>();
                var refB2=new Dictionary<string,Tuple<Rect,double>>();
                for(int a=0;a<axisTc.Items.Count;a++){
                    axisTc.SelectedIndex=a;
                    Dispatcher.Invoke(new Action(()=>{}),DispatcherPriority.ContextIdle);
                    UpdateLayout();
                    var ati=(TabItem)axisTc.Items[a];
                    var outer=ati.Content as Border;
                    var grid=outer!=null?outer.Child as Grid:null;
                    if(outer==null || grid==null)throw new InvalidOperationException("Axis "+a+" missing border/grid");
                    if(refOuterW<0){refOuterW=outer.ActualWidth;refOuterH=outer.ActualHeight;}
                    else if(Math.Abs(outer.ActualWidth-refOuterW)>0.5 || Math.Abs(outer.ActualHeight-refOuterH)>0.5)
                        throw new InvalidOperationException(string.Format("[{0}] Axis {1} ({2}) outer size mismatch: {3}x{4} vs {5}x{6}",codes[li],a,ati.Name,outer.ActualWidth,outer.ActualHeight,refOuterW,refOuterH));
                    if(a<22){
                        var b0=grid.Children[0] as Border;
                        var b1=grid.Children[1] as Border;
                        var b2=grid.Children[2] as Border;
                        if(refTopH<0){refTopH=b0.ActualHeight;refLeftW=b1.ActualWidth;refLeftH=b1.ActualHeight;refRightW=b2.ActualWidth;refRightH=b2.ActualHeight;}
                        else if(Math.Abs(b0.ActualHeight-refTopH)>0.5 || Math.Abs(b1.ActualWidth-refLeftW)>0.5 || Math.Abs(b1.ActualHeight-refLeftH)>0.5 || Math.Abs(b2.ActualWidth-refRightW)>0.5 || Math.Abs(b2.ActualHeight-refRightH)>0.5)
                            throw new InvalidOperationException(string.Format("[{0}] Axis {1} ({2}) inner box mismatch",codes[li],a,ati.Name));
                        Func<FrameworkElement,UIElement,Rect> rectOf=(fe,rel)=>{var pt=fe.TranslatePoint(new Point(0,0),rel);return new Rect(pt.X,pt.Y,fe.ActualWidth,fe.ActualHeight);};
                        Action<string,Rect,Rect> chkRect=(tag,cur,exp)=>{
                            if(Math.Abs(cur.X-exp.X)>0.5 || Math.Abs(cur.Y-exp.Y)>0.5 || Math.Abs(cur.Width-exp.Width)>0.5 || Math.Abs(cur.Height-exp.Height)>0.5)
                                throw new InvalidOperationException(string.Format("[{0}] Axis {1} ({2}) {3} drifted: ({4:F1},{5:F1},{6:F1}x{7:F1}) vs ({8:F1},{9:F1},{10:F1}x{11:F1})",codes[li],a,ati.Name,tag,cur.X,cur.Y,cur.Width,cur.Height,exp.X,exp.Y,exp.Width,exp.Height));
                        };
                        var g0=(Grid)b0.Child;
                        var curB0=g0.Children.OfType<TextBlock>().Select(tb=>rectOf(tb,b0)).ToList();
                        if(refB0.Count==0)refB0=curB0;
                        else for(int k=0;k<refB0.Count;k++)chkRect("B0["+k+"]",curB0[k],refB0[k]);
                        var g1=(Grid)b1.Child;
                        foreach(FrameworkElement fe in g1.Children){
                            int r=Grid.GetRow(fe), c=Grid.GetColumn(fe);
                            if(fe is StackPanel){
                                var rc=rectOf(fe,b1);
                                if(rc.Right>b1.ActualWidth)throw new InvalidOperationException(string.Format("[{0}] Axis {1} ({2}) row5 panel clipped: {3:F1}>{4:F1}",codes[li],a,ati.Name,rc.Right,b1.ActualWidth));
                                continue;
                            }
                            string key=fe.GetType().Name+"@"+r+","+c;
                            var rc1=rectOf(fe,b1);
                            if((r==3 && c==2) || (r==4 && c==0)){
                                if(!refB1Opt.ContainsKey(key))refB1Opt[key]=rc1;else chkRect("B1opt "+key,rc1,refB1Opt[key]);
                            }else{
                                if(!refB1.ContainsKey(key))refB1[key]=rc1;else chkRect("B1 "+key,rc1,refB1[key]);
                            }
                        }
                        var sv2=(ScrollViewer)b2.Child;
                        if(sv2.ScrollableWidth>0.5)throw new InvalidOperationException(string.Format("[{0}] Axis {1} ({2}) B2 horizontal scroll: {3:F1}",codes[li],a,ati.Name,sv2.ScrollableWidth));
                        var g2=(Grid)sv2.Content;
                        foreach(FrameworkElement fe in g2.Children){
                            int r=Grid.GetRow(fe), c=Grid.GetColumn(fe);
                            double fs=fe is TextBlock?((TextBlock)fe).FontSize:(fe is Control?((Control)fe).FontSize:0);
                            if(fe is TextBlock && r>=1 && Math.Abs(fs-12.0)>0.1)throw new InvalidOperationException(string.Format("[{0}] Axis {1} ({2}) B2 label r={3} c={4} fs={5}",codes[li],a,ati.Name,r,c,fs));
                            if(fe is TextBox && Math.Abs(fs-14.0)>0.1)throw new InvalidOperationException(string.Format("[{0}] Axis {1} ({2}) B2 textbox {3} fs={4}",codes[li],a,ati.Name,fe.Name,fs));
                            if(r>9)continue;
                            string key=fe.GetType().Name+"@"+r+","+c;
                            var rc2=rectOf(fe,g2);
                            if(!refB2.ContainsKey(key))refB2[key]=Tuple.Create(rc2,fs);
                            else{
                                chkRect("B2 "+key,rc2,refB2[key].Item1);
                                if(Math.Abs(fs-refB2[key].Item2)>0.1)throw new InvalidOperationException(string.Format("[{0}] Axis {1} ({2}) B2 {3} fs mismatch: {4} vs {5}",codes[li],a,ati.Name,key,fs,refB2[key].Item2));
                            }
                        }
                    }
                    if(li==0 && (a==0 || a==2 || a==3 || a==4 || a==5 || a==9 || a==11 || a==16 || a==19 || a==22 || a==23 || a==24))
                        Save(Path.Combine(check,"Axis-zh-CN-"+a+"-"+ati.Name+".png"));
                }
                axisTc.SelectedIndex=0;
                Log("Axes pixel-lock OK "+codes[li]+" ("+axisTc.Items.Count+" tabs)");
            }
            languages.SelectedIndex=0;
            Go(Settings);
            foreach(int j in new[]{1,5}){
                Tabs().SelectedIndex=j;
                Save(Path.Combine(check,"Settings-zh-CN-"+j+".png"));
            }
            // Verify laser auto-height switch toggles both software setup button and working height button
            Tabs().SelectedIndex=9;
            Save(Path.Combine(check,"Settings-zh-CN-9.png"));
            Find<CheckBox>("Cb_EnableLaserWorkHeight").IsChecked=false;
            Tabs().SelectedIndex=2;
            if(Find<Button>("Btn_LaserWorkHeightSet").Visibility!=Visibility.Collapsed)throw new InvalidOperationException("LaserWorkHeightSet should collapse");
            Save(Path.Combine(check,"Param-2-laser-off.png"));
            Go("WorkingHeightPage");
            if(Find<Button>("Btn_LaserAltimetry").Visibility!=Visibility.Collapsed || Grid.GetColumnSpan(Find<Button>("Btn_PosCheck"))!=3)throw new InvalidOperationException("LaserAltimetry should collapse");
            Save(Path.Combine(check,"WorkingHeightPage-laser-off.png"));
            enableLaserWorkHeight=true;savedLaserWorkHeight=true;
            Go(Home);
            Log("Navigation OK");
            for(int i=0;i<codes.Length;i++){
                languages.SelectedIndex=i;
                Save(Path.Combine(check,"Home-"+codes[i]+".png"));
                Go(Settings);
                foreach(int j in new[]{0,2,3,6,7,10}){
                    Tabs().SelectedIndex=j;
                    Save(Path.Combine(check,"Settings-"+codes[i]+"-"+j+".png"));
                }
                Go(Home);Log("Language OK "+codes[i]);
            }
            // Capture 1920x1080 MainWindow (zh-CN + en-US) and Maintenance IO tab (zh-CN + en-US)
            foreach(int li in new[]{0, 1}){
                languages.SelectedIndex=li;
                Go(Settings);
                Tabs().SelectedIndex=7;
                var tabIo=Find<TabItem>("tab_IO");
                if(tabIo!=null) tabIo.IsSelected=true;
                UpdateLayout();
                Save(Path.Combine(check,"Settings-"+codes[li]+"-IO.png"));
            }
            Width=1920; Height=1080; UpdateLayout();
            foreach(int li in new[]{0, 1}){
                languages.SelectedIndex=li;
                Go(Home);
                UpdateLayout();
                Save(Path.Combine(check,"Home-1920-"+codes[li]+".png"));
            }
            Width=1366; Height=768; UpdateLayout();
        }catch(Exception ex){failures++;Log("ERROR switch "+ex);}
        Log("DONE errors="+failures);Application.Current.Shutdown(failures);
    }
 }
}

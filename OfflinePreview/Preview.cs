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
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using System.Web.Script.Serialization;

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

 public class Preview : Window {
    const string Home="MainWindow", Settings="ParameterWindow";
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
    UserControl view;
    bool loading;
    bool enableLaserWorkHeight;
    bool savedLaserWorkHeight;
    string current;
    int lastLanguage=-1;
    static readonly string folder=AppDomain.CurrentDomain.BaseDirectory;
    static readonly string check=Path.Combine(folder,"检查结果");
    static string report;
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
        ActionButton("首页",()=>Go(Home));ActionButton("参数",()=>Go(Settings));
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
            else if(e.Key==Key.Escape)Go(Home);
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
    TVal Find<TVal>(string key) where TVal:class {var value=view.FindName(key) as TVal;if(value==null && key!="TabEnvironmental")throw new InvalidOperationException(key);return value;}
    TabControl Tabs(){
        var tab=Find<TabItem>("TabEnvironmental");
        if(tab!=null && tab.Parent is TabControl)return (TabControl)tab.Parent;
        return tab==null?null:ItemsControl.ItemsControlFromItemContainer(tab) as TabControl;
    }
    FrameworkElement BuildMesPreview(){
        var root=new Grid{Background=Brushes.White};
        root.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        root.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});

        // Top Box: MES Connection Settings (matches original white/gray sharp-border style + tight label-value pairing)
        var cfgCard=new Border{
            Background=Brushes.White, BorderBrush=Brushes.Gray,
            BorderThickness=new Thickness(1), CornerRadius=new CornerRadius(0),
            Padding=new Thickness(12,8,12,8), Margin=new Thickness(0,0,0,8)
        };
        var cfgStack=new StackPanel();
        var titleRow=new DockPanel{Margin=new Thickness(0,0,0,6)};
        titleRow.Children.Add(new TextBlock{Text=T("MES连接参数设置"),FontSize=14,Foreground=Brushes.Black,VerticalAlignment=VerticalAlignment.Center});
        var badge=new Border{Background=Brushes.WhiteSmoke,BorderBrush=Brushes.Gray,BorderThickness=new Thickness(1),Padding=new Thickness(6,2,6,2),HorizontalAlignment=HorizontalAlignment.Right};
        badge.Child=new TextBlock{Text=T("离线预览模式 · 模拟MES与本地CSV数据"),FontSize=12,Foreground=new SolidColorBrush(Color.FromRgb(65,140,240))};
        DockPanel.SetDock(badge,Dock.Right);
        titleRow.Children.Add(badge);
        cfgStack.Children.Add(titleRow);

        var form=new Grid();
        for(int p=0;p<3;p++){
            form.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
            form.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(p==0?210:150)});
        }
        form.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
        for(int r=0;r<3;r++) form.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});

        var fields=new[]{
            new[]{T("IP地址"),"192.168.10.20", T("端口"),"8080", T("超时时间(毫秒)"),"3000"},
            new[]{T("站位名称"),"DEPANEL-01", T("线体编号"),"SMT-LINE-02", T("设备编号"),"ZM336AH-01"},
            new[]{T("基础URL"),"http://mes.factory.local/api", T("重试次数"),"3", T("心跳间隔(秒)"),"30"}
        };
        for(int r=0;r<fields.Length;r++){
            for(int p=0;p<3;p++){
                var lbl=new TextBlock{Text=fields[r][p*2]+":",VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(p==0?2:16,3,6,3),Foreground=Brushes.Black,FontSize=12};
                Grid.SetRow(lbl,r); Grid.SetColumn(lbl,p*2); form.Children.Add(lbl);
                var tb=new TextBox{Text=fields[r][p*2+1],Margin=new Thickness(0,3,6,3),Height=22,FontSize=12,VerticalContentAlignment=VerticalAlignment.Center,Padding=new Thickness(3,1,3,1)};
                Grid.SetRow(tb,r); Grid.SetColumn(tb,p*2+1); form.Children.Add(tb);
            }
        }
        cfgStack.Children.Add(form);

        var actionRow=new WrapPanel{Margin=new Thickness(2,8,2,0)};
        actionRow.Children.Add(new CheckBox{Content=T("启用MES"),IsChecked=true,Margin=new Thickness(0,4,14,4),VerticalAlignment=VerticalAlignment.Center});
        actionRow.Children.Add(new CheckBox{Content=T("在线模式"),IsChecked=true,Margin=new Thickness(0,4,16,4),VerticalAlignment=VerticalAlignment.Center});
        foreach(var label in new[]{T("保存"),T("上传条码"),T("获取条码状态"),T("开启心跳"),T("关闭心跳"),T("上传数据")}){
            actionRow.Children.Add(new Button{Content=label,Padding=new Thickness(10,3,10,3),Margin=new Thickness(0,2,8,2),MinHeight=26,Foreground=Brushes.Black});
        }
        cfgStack.Children.Add(actionRow);
        cfgCard.Child=cfgStack;
        Grid.SetRow(cfgCard,0); root.Children.Add(cfgCard);

        // Bottom Box: Local MES Daily CSV Data Table (all 17 localized columns!)
        var csvCard=new Border{
            Background=Brushes.White, BorderBrush=Brushes.Gray,
            BorderThickness=new Thickness(1), CornerRadius=new CornerRadius(0),
            Padding=new Thickness(12,8,12,8)
        };
        var csvGrid=new Grid();
        csvGrid.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        csvGrid.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});

        var csvHead=new DockPanel{Margin=new Thickness(0,0,0,6)};
        csvHead.Children.Add(new TextBlock{Text=T("本地MES数据记录 (CSV)"),FontSize=14,Foreground=Brushes.Black,VerticalAlignment=VerticalAlignment.Center});
        var csvBtns=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
        csvBtns.Children.Add(new Button{Content=T("刷新"),Padding=new Thickness(10,2,10,2),Margin=new Thickness(0,0,8,0),MinHeight=24,Foreground=Brushes.Black});
        csvBtns.Children.Add(new Button{Content=T("导出CSV"),Padding=new Thickness(10,2,10,2),MinHeight=24,Foreground=new SolidColorBrush(Color.FromRgb(65,140,240))});
        DockPanel.SetDock(csvBtns,Dock.Right);
        csvHead.Children.Add(csvBtns);
        Grid.SetRow(csvHead,0); csvGrid.Children.Add(csvHead);

        var dg=new DataGrid{
            AutoGenerateColumns=false, CanUserAddRows=false, IsReadOnly=true,
            HeadersVisibility=DataGridHeadersVisibility.Column,
            GridLinesVisibility=DataGridGridLinesVisibility.All,
            HorizontalGridLinesBrush=new SolidColorBrush(Color.FromRgb(226,232,240)),
            VerticalGridLinesBrush=new SolidColorBrush(Color.FromRgb(226,232,240)),
            Background=Brushes.White, RowHeight=28, FontSize=12,
            BorderBrush=new SolidColorBrush(Color.FromRgb(203,213,225)), BorderThickness=new Thickness(1)
        };
        var colSpecs=new[]{
            new[]{"PCB板条码","Sn"}, new[]{"扫码时间","ScanTime"}, new[]{"分板开始时间","StartTime"},
            new[]{"分板结束时间","EndTime"}, new[]{"单片工时(s)","Ct"}, new[]{"档案名称","Program"},
            new[]{"当日累计产量","Output"}, new[]{"主轴1转速","Rpm1"}, new[]{"主轴2转速","Rpm2"},
            new[]{"左切割速度","LeftSpd"}, new[]{"右切割速度","RightSpd"}, new[]{"铣刀1直径","Dia1"},
            new[]{"铣刀2直径","Dia2"}, new[]{"铣刀1寿命","Life1"}, new[]{"铣刀2寿命","Life2"},
            new[]{"锯片寿命","SawLife"}, new[]{"断刀检测情况","BrokenCheck"}
        };
        foreach(var cs in colSpecs){
            dg.Columns.Add(new DataGridTextColumn{Header=T(cs[0]),Binding=new Binding(cs[1]),MinWidth=76});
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

    void ShowPage(){
        loading=true;
        try{
            var name=entries[pages.SelectedIndex].Split(' ')[0];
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
            host.Children.Clear();
            view=(UserControl)Application.LoadComponent(new Uri("Views/"+name+".xaml",UriKind.Relative));
            var scroll=new ScrollViewer {Content=view,HorizontalScrollBarVisibility=double.IsNaN(view.Width)?ScrollBarVisibility.Disabled:ScrollBarVisibility.Auto,
                VerticalScrollBarVisibility=double.IsNaN(view.Height)?ScrollBarVisibility.Disabled:ScrollBarVisibility.Auto};
            host.Children.Add(scroll);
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
            if(name=="WorkingHeightPage"){
                var btnLaser=view.FindName("Btn_LaserAltimetry") as Button;
                var btnPos=view.FindName("Btn_PosCheck") as Button;
                if(btnLaser!=null)btnLaser.Visibility=enableLaserWorkHeight?Visibility.Visible:Visibility.Collapsed;
                if(btnPos!=null)Grid.SetColumnSpan(btnPos,enableLaserWorkHeight?1:3);
            }
            if(name=="SetLoginWindow")Find<Frame>("FramePage").Content=Application.LoadComponent(new Uri("Views/RightPage.xaml",UriKind.Relative));
            if(name==Home){
                Find<Label>("Label_Softenttity").Visibility=Visibility.Hidden;
                Find<Label>("Label_DateTime").Content=DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                Find<Label>("Label_Title2").Content="ZM336AH  ·  PREVIEW";
                Find<ListBox>("ListBox_Message").Items.Add("Offline preview  ·  DEMO");
                var rows=Enumerable.Range(1,6).Select(i=>new{ID=i,GATEGORY=T("线"),PATTERN="00",STARTX="10.876",STARTY="37.933",SECONDX=0,SECONDY=0,ENDX="11.745",ENDY="37.933",SPEED=50,GRIFFE=20,ANGLE=0,CUTTER=1}).ToArray();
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
            case "Btn_Ok":savedLaserWorkHeight=enableLaserWorkHeight;Go(Home);break;
            case "Btn_Cancel":enableLaserWorkHeight=savedLaserWorkHeight;Go(Home);break;
            case "Btn_Close":Go(Home);break;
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
            // Verify laser auto-height switch toggles both software setup button and working height button
            languages.SelectedIndex=0;
            Go(Settings);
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
        }catch(Exception ex){failures++;Log("ERROR switch "+ex);}
        Log("DONE errors="+failures);Application.Current.Shutdown(failures);
    }
 }
}

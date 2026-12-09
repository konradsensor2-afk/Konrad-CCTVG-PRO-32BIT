using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

internal static class Program
{
    [STAThread] static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        bool test=args.Contains("--smoke");
        var folder=test ? Path.Combine(Path.GetTempPath(),"CCTVG-test-"+Guid.NewGuid()) :
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"KonradCCTVG");
        using var form=new Dashboard(folder);
        if(test) form.Shown+=async (_,_)=>await form.Smoke(args);
        Application.Run(form);
    }
}
internal sealed class Workspace
{
    public List<string[]> apps {get;set;}=new();
    public List<string[]> firma {get;set;}=new();
    public List<string[]> subskrypcje {get;set;}=new();
    public string? download_folder {get;set;}
}
internal sealed class Dashboard:Form
{
    static readonly Color Ink=ColorTranslator.FromHtml("#060e0b"), PanelBg=ColorTranslator.FromHtml("#101e17"),
        Green=ColorTranslator.FromHtml("#39ff14"), White=ColorTranslator.FromHtml("#e9f4ed"), Border=ColorTranslator.FromHtml("#31543a");
    readonly string folder, file;
    Workspace data;
    readonly TabControl tabs=new(){Dock=DockStyle.Fill,DrawMode=TabDrawMode.OwnerDrawFixed,ItemSize=new Size(108,30),SizeMode=TabSizeMode.Fixed,Multiline=true};
    readonly TextBox address=new(){Dock=DockStyle.Fill};
    readonly Label status=new(){Dock=DockStyle.Fill};
    readonly Dictionary<string,TabPage> local=new();
    readonly Dictionary<TabPage,WebView2> web=new();
    readonly Dictionary<string,Button> side=new();
    readonly ListView apps;
    Label downloadLabel=null!;
    CoreWebView2Environment? environment;
    static readonly (string Name,string Glyph,string Url)[] Services={
        ("ChatGPT","✳","https://chatgpt.com/"),("Claude","✺","https://claude.ai/"),("Gemini","✦","https://gemini.google.com/"),
        ("Gmail","✉","https://mail.google.com/"),("Google Drive","△","https://drive.google.com/"),("GitHub","●","https://github.com/"),
        ("Supabase","ϟ","https://supabase.com/dashboard"),("Messenger","◉","https://www.messenger.com/"),("Vercel","▲","https://vercel.com/dashboard"),("Stripe","▤","https://dashboard.stripe.com/")};
    public Dashboard(string path)
    {
        folder=path;Directory.CreateDirectory(folder);file=Path.Combine(folder,"workspace.json");
        try {data=File.Exists(file)?JsonSerializer.Deserialize<Workspace>(File.ReadAllText(file))??new():new();}
        catch(Exception ex){data=new();MessageBox.Show("Nie udało się odczytać danych: "+ex.Message);}
        Text="CCTVG CENTRUM DOWODZENIA 4.0"; MinimumSize=new Size(1050,650);
        Size=new Size(1440,900);WindowState=FormWindowState.Maximized;BackColor=Ink;ForeColor=White;Font=new Font("Segoe UI",10);
        try{Icon=new Icon(Path.Combine(AppContext.BaseDirectory,"manager.ico"));}catch{}
        var shell=Grid(2,3);shell.ColumnStyles.Add(new(SizeType.Absolute,190));shell.ColumnStyles.Add(new(SizeType.Percent,100));
        shell.RowStyles.Add(new(SizeType.Absolute,65));shell.RowStyles.Add(new(SizeType.Percent,100));shell.RowStyles.Add(new(SizeType.Absolute,34));
        Controls.Add(shell);
        var header=Grid(3,1);header.BackColor=Color.FromArgb(8,24,13);header.ColumnStyles.Add(new(SizeType.Absolute,103));header.ColumnStyles.Add(new(SizeType.Percent,100));header.ColumnStyles.Add(new(SizeType.Absolute,215));
        var logo=new PictureBox(){Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom,Margin=new Padding(16,8,16,8)};
        if(Icon!=null)logo.Image=Icon.ToBitmap();header.Controls.Add(logo,0,0);
        var title=LabelFor("CCTVG CENTRUM DOWODZENIA\nBUSINESS & AI WORKSPACE",17,Green);header.Controls.Add(title,1,0);
        header.Controls.Add(ButtonFor("Konto Google",()=>External("https://accounts.google.com/")),2,0);
        shell.Controls.Add(header,0,0);shell.SetColumnSpan(header,2);
        var sidebar=new FlowLayoutPanel(){Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(10),BackColor=Ink};
        shell.Controls.Add(sidebar,0,1);
        var main=Grid(1,3);main.RowStyles.Add(new(SizeType.Absolute,44));main.RowStyles.Add(new(SizeType.Absolute,52));main.RowStyles.Add(new(SizeType.Percent,100));shell.Controls.Add(main,1,1);
        var top=Grid(6,1);
        foreach(var item in Services.Take(3).Concat(Services.Where(x=>x.Name=="Messenger")))
        {top.ColumnStyles.Add(new(SizeType.Percent,100f/6));top.Controls.Add(ButtonFor(item.Name,()=>_ = OpenWeb(item.Url,item.Name)));}
        top.ColumnStyles.Add(new(SizeType.Percent,100f/6));top.Controls.Add(ButtonFor("+ Zakładka",AddCustomTab));
        top.ColumnStyles.Add(new(SizeType.Percent,100f/6));top.Controls.Add(ButtonFor("Pełne pole",()=>{sidebar.Visible=!sidebar.Visible;shell.ColumnStyles[0].Width=sidebar.Visible?190:0;}));
        main.Controls.Add(top,0,0);
        var nav=Grid(7,1);
        foreach(var width in new[]{44,44,44})nav.ColumnStyles.Add(new(SizeType.Absolute,width));
        nav.ColumnStyles.Add(new(SizeType.Percent,100));nav.ColumnStyles.Add(new(SizeType.Absolute,75));nav.ColumnStyles.Add(new(SizeType.Absolute,44));nav.ColumnStyles.Add(new(SizeType.Absolute,44));
        nav.Controls.Add(ButtonFor("‹",()=>{var w=CurrentWeb();if(w?.CanGoBack==true)w.GoBack();}),0,0);
        nav.Controls.Add(ButtonFor("›",()=>{var w=CurrentWeb();if(w?.CanGoForward==true)w.GoForward();}),1,0);
        nav.Controls.Add(ButtonFor("↻",()=>CurrentWeb()?.Reload()),2,0);
        address.Font=new Font("Segoe UI",12);address.BackColor=PanelBg;address.ForeColor=White;address.BorderStyle=BorderStyle.FixedSingle;address.Margin=new Padding(4,11,4,8);address.PlaceholderText="Wyszukaj w Google lub wpisz adres...";
        address.KeyDown+=(_,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;NavigateAddress();}};
        nav.Controls.Add(address,3,0);
        nav.Controls.Add(ButtonFor("Otwórz",NavigateAddress),4,0);
        nav.Controls.Add(ButtonFor("☆",SaveCurrent),5,0);
        nav.Controls.Add(ButtonFor("×",CloseCurrent),6,0);
        main.Controls.Add(nav,0,1);main.Controls.Add(tabs,0,2);
        tabs.DrawItem+=(_,e)=>{
            var r=e.Bounds;bool active=e.Index==tabs.SelectedIndex;
            using var brush=new SolidBrush(active?Color.FromArgb(30,75,30):PanelBg);e.Graphics.FillRectangle(brush,r);
            TextRenderer.DrawText(e.Graphics,tabs.TabPages[e.Index].Text,Font,r,active?Green:White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);
        };
        tabs.SelectedIndexChanged+=(_,_)=>{address.Text=CurrentWeb()?.Source?.AbsoluteUri??"";foreach(var x in side)x.Value.BackColor=tabs.SelectedTab==local.GetValueOrDefault(x.Key)?Color.FromArgb(29,78,26):Ink;};
        var home=Page("Pulpit");
        var hero=Grid(1,4);hero.Padding=new Padding(20,10,20,10);
        hero.RowStyles.Add(new(SizeType.Percent,23));hero.RowStyles.Add(new(SizeType.Absolute,56));hero.RowStyles.Add(new(SizeType.Percent,57));hero.RowStyles.Add(new(SizeType.Percent,20));
        home.Controls.Add(hero);
        hero.Controls.Add(LabelFor("Google",43,White),0,0);
        var searchGrid=Grid(3,1);searchGrid.ColumnStyles.Add(new(SizeType.Percent,16));searchGrid.ColumnStyles.Add(new(SizeType.Percent,68));searchGrid.ColumnStyles.Add(new(SizeType.Percent,16));
        var search=new TextBox(){Dock=DockStyle.Fill,BackColor=PanelBg,ForeColor=White,Font=new Font("Segoe UI",15),PlaceholderText="Wyszukaj w Google",Margin=new Padding(4,12,4,4)};
        void Search(){if(!string.IsNullOrWhiteSpace(search.Text))_ = OpenWeb(Url(search.Text),"Google");}
        search.KeyDown+=(_,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Search();}};
        searchGrid.Controls.Add(search,1,0);searchGrid.Controls.Add(ButtonFor("Szukaj",Search),2,0);hero.Controls.Add(searchGrid,0,1);
        var tiles=Grid(4,3);for(int i=0;i<4;i++)tiles.ColumnStyles.Add(new(SizeType.Percent,25));for(int i=0;i<3;i++)tiles.RowStyles.Add(new(SizeType.Percent,100f/3));
        foreach(var service in Services){var item=service;tiles.Controls.Add(Tile(item.Glyph,item.Name,()=>_ = OpenWeb(item.Url,item.Name)));}
        tiles.Controls.Add(Tile("▦","Moje programy",()=>Select("Moje programy")));hero.Controls.Add(tiles,0,2);
        var quick=Grid(3,1);for(int i=0;i<3;i++)quick.ColumnStyles.Add(new(SizeType.Percent,100f/3));
        quick.Controls.Add(Tile("＋","Dodaj zakładkę",AddCustomTab));
        quick.Controls.Add(Tile("☁","Chmura i pliki",()=>Select("Chmura i pliki")));
        quick.Controls.Add(Tile("⚙","Connectory",()=>Select("Connectory")));hero.Controls.Add(quick,0,3);
        var ai=Page("Asystenci AI");var aiGrid=Grid(1,3);foreach(var item in Services.Take(3)){aiGrid.RowStyles.Add(new(SizeType.Percent,100f/3));aiGrid.Controls.Add(Tile(item.Glyph,item.Name,()=>_ = OpenWeb(item.Url,item.Name)));}ai.Controls.Add(aiGrid);
        apps=Records("Moje programy",data.apps,new[]{"Nazwa","Ścieżka / URL"},true);
        var connectors=Page("Connectory");var con=Grid(2,6);con.ColumnStyles.Add(new(SizeType.Percent,50));con.ColumnStyles.Add(new(SizeType.Percent,50));for(int i=0;i<6;i++)con.RowStyles.Add(new(SizeType.Percent,100f/6));
        foreach(var item in Services){con.Controls.Add(Tile(item.Glyph,item.Name,()=>_ = OpenWeb(item.Url,item.Name)));}
        con.Controls.Add(ButtonFor("+ Własna integracja",AddCustomTab));con.Controls.Add(LabelFor("Skróty do usług • logowanie indywidualne",11,White));connectors.Controls.Add(con);
        var cloud=Page("Chmura i pliki");var cg=Grid(1,4);foreach(var item in Services.Skip(3).Take(2)){cg.RowStyles.Add(new(SizeType.Percent,25));cg.Controls.Add(Tile(item.Glyph,item.Name,()=>_ = OpenWeb(item.Url,item.Name)));}cg.RowStyles.Add(new(SizeType.Percent,25));cg.Controls.Add(ButtonFor("Zaloguj się do Google w przeglądarce",()=>External("https://accounts.google.com/")));cg.RowStyles.Add(new(SizeType.Percent,25));cg.Controls.Add(ButtonFor("Wspólny folder",()=>Select("Wspólny folder")));cloud.Controls.Add(cg);
        var files=Page("Wspólny folder");var fg=Grid(1,3);for(int i=0;i<3;i++)fg.RowStyles.Add(new(SizeType.Percent,100f/3));
        downloadLabel=LabelFor(data.download_folder??"Nie wybrano katalogu pobierania",14,White);fg.Controls.Add(downloadLabel);fg.Controls.Add(ButtonFor("Wybierz folder pobierania",ChooseFolder));fg.Controls.Add(ButtonFor("Otwórz folder",()=>External(data.download_folder??Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))));files.Controls.Add(fg);
        var settings=Page("Ustawienia");var sg=Grid(1,4);for(int i=0;i<4;i++)sg.RowStyles.Add(new(SizeType.Percent,25));
        sg.Controls.Add(LabelFor("Wersja 4.0 • proces "+(IntPtr.Size*8)+" bit\nDane: "+folder,14,White));
        sg.Controls.Add(ButtonFor("Otwórz folder danych",()=>External(folder)));
        sg.Controls.Add(ButtonFor("Konto Google — autoryzacja w przeglądarce",()=>External("https://accounts.google.com/")));
        sg.Controls.Add(ButtonFor("Pobierz WebView2 Runtime",()=>External("https://developer.microsoft.com/microsoft-edge/webview2/")));settings.Controls.Add(sg);
        foreach(var item in new[]{("Pulpit","⌂"),("Asystenci AI","✦"),("Moje programy","▦"),("Connectory","⚙"),("Chmura i pliki","☁"),("Wspólny folder","▱"),("Ustawienia","⚙")})
        {var name=item.Item1;var b=ButtonFor(item.Item2+"   "+name,()=>Select(name));b.Width=164;b.Height=38;b.Dock=DockStyle.None;b.TextAlign=ContentAlignment.MiddleLeft;b.BackColor=Ink;side[name]=b;sidebar.Controls.Add(b);}
        var add=ButtonFor("+ Podłącz mój program",()=>{Select("Moje programy");AddApp(false);});add.Width=164;add.Height=45;add.Dock=DockStyle.None;sidebar.Controls.Add(add);
        status.ForeColor=Green;status.TextAlign=ContentAlignment.MiddleLeft;status.Text="  CCTVG 4.0  |  Windows x86  |  Dane lokalne";shell.Controls.Add(status,0,2);shell.SetColumnSpan(status,2);
        Select("Pulpit");
    }
    static TableLayoutPanel Grid(int cols,int rows)=>new(){Dock=DockStyle.Fill,ColumnCount=cols,RowCount=rows,BackColor=Ink,Margin=new Padding(0),Padding=new Padding(0)};
    static Label LabelFor(string s,int size,Color color)=>new(){Text=s,Font=new Font("Segoe UI",size,FontStyle.Bold),ForeColor=color,BackColor=Color.Transparent,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleCenter};
    static Button ButtonFor(string s,Action action)
    {
        var b=new Button(){Text=s,Dock=DockStyle.Fill,FlatStyle=FlatStyle.Flat,BackColor=PanelBg,ForeColor=White,Font=new Font("Segoe UI",10,FontStyle.Bold),Margin=new Padding(5),Cursor=Cursors.Hand};
        b.FlatAppearance.BorderColor=Border;b.FlatAppearance.MouseOverBackColor=Color.FromArgb(35,68,31);
        b.Click+=(_,_)=>{try{action();}catch(Exception ex){MessageBox.Show(ex.Message,"CCTVG");}};return b;
    }
    static Button Tile(string icon,string title,Action action)
    {var b=ButtonFor(icon+"\n"+title,action);b.Font=new Font("Segoe UI",17,FontStyle.Bold);b.FlatAppearance.BorderColor=Green;b.ForeColor=Green;b.Margin=new Padding(5);b.Paint+=(_,e)=>{using var brush=new LinearGradientBrush(b.ClientRectangle,Color.FromArgb(50,90,54),PanelBg,90f);e.Graphics.FillRectangle(brush,b.ClientRectangle);using var pen=new Pen(Green,1);e.Graphics.DrawRectangle(pen,0,0,b.Width-1,b.Height-1);TextRenderer.DrawText(e.Graphics,b.Text,b.Font,b.ClientRectangle,White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.WordBreak);};return b;}
    TabPage Page(string name){var p=new TabPage(name){BackColor=Ink,ForeColor=White,Padding=new Padding(8)};local.Add(name,p);tabs.TabPages.Add(p);return p;}
    void Select(string name){tabs.SelectedTab=local[name];foreach(var item in side)item.Value.BackColor=item.Key==name?Color.FromArgb(29,78,26):Ink;}
    void Save(){var tmp=file+".tmp";File.WriteAllText(tmp,JsonSerializer.Serialize(data,new JsonSerializerOptions{WriteIndented=true}));File.Move(tmp,file,true);}
    static void External(string p)=>Process.Start(new ProcessStartInfo(p){UseShellExecute=true});
    static string Url(string input){input=input.Trim();if(Uri.TryCreate(input,UriKind.Absolute,out var uri)&&(uri.Scheme=="http"||uri.Scheme=="https"))return uri.AbsoluteUri;if(!input.Contains(' ')&&input.Contains('.')&&Uri.TryCreate("https://"+input,UriKind.Absolute,out uri)&&uri.Host.Contains('.'))return uri.AbsoluteUri;return "https://www.google.com/search?q="+Uri.EscapeDataString(input);}
    WebView2? CurrentWeb()=>tabs.SelectedTab!=null&&web.TryGetValue(tabs.SelectedTab,out var w)?w:null;
    void NavigateAddress(){if(string.IsNullOrWhiteSpace(address.Text))return;var u=Url(address.Text);var w=CurrentWeb();if(w?.CoreWebView2!=null)w.CoreWebView2.Navigate(u);else _ = OpenWeb(u,"Nowa karta");}
    bool IsGoogleAuth(string url)=>Uri.TryCreate(url,UriKind.Absolute,out var u)&&u.Host.Equals("accounts.google.com",StringComparison.OrdinalIgnoreCase);
    async Task<WebView2?> OpenWeb(string url,string title,bool showError=true)
    {
        if(IsGoogleAuth(url)){MessageBox.Show("Google wymaga autoryzacji w przeglądarce systemowej.");return null;}
        var existing=web.FirstOrDefault(x=>x.Key.Tag as string==title);if(existing.Key!=null){tabs.SelectedTab=existing.Key;return existing.Value;}
        var p=new TabPage(title){BackColor=Ink,Tag=title};var w=new WebView2(){Dock=DockStyle.Fill,DefaultBackgroundColor=Ink};
        p.Controls.Add(w);web[p]=w;tabs.TabPages.Add(p);tabs.SelectedTab=p;status.Text="  Ładowanie: "+title;
        try{
            environment??=await CoreWebView2Environment.CreateAsync(userDataFolder:Path.Combine(folder,"Browser")).WaitAsync(TimeSpan.FromSeconds(25));
            await w.EnsureCoreWebView2Async(environment).WaitAsync(TimeSpan.FromSeconds(25));
            w.CoreWebView2.Settings.IsWebMessageEnabled=false;
            w.CoreWebView2.Settings.AreHostObjectsAllowed=false;
            if(data.download_folder!=null&&Directory.Exists(data.download_folder))w.CoreWebView2.Profile.DefaultDownloadFolderPath=data.download_folder;
            w.CoreWebView2.NavigationStarting+=(_,e)=>{if(IsGoogleAuth(e.Uri)){e.Cancel=true;status.Text="  Google wymaga logowania w przeglądarce systemowej";MessageBox.Show("Google blokuje logowanie w osadzonej przeglądarce. Użyj osobnej autoryzacji, jeśli usługa ją obsługuje.");}};
            w.CoreWebView2.NewWindowRequested+=(_,e)=>{e.Handled=true;if(Uri.TryCreate(e.Uri,UriKind.Absolute,out var u)&&(u.Scheme=="https"||u.Scheme=="http"))_ = OpenWeb(e.Uri,u.Host);};
            w.CoreWebView2.SourceChanged+=(_,_)=>{if(tabs.SelectedTab==p)address.Text=w.Source?.AbsoluteUri??"";};
            w.CoreWebView2.NavigationCompleted+=(_,e)=>{if(tabs.SelectedTab==p)status.Text=e.IsSuccess?"  Strona załadowana":"  Błąd ładowania: "+e.WebErrorStatus+" | użyj przeglądarki systemowej w razie problemu";};
            w.CoreWebView2.DocumentTitleChanged+=(_,_)=>{if(!p.IsDisposed)p.Text=w.CoreWebView2.DocumentTitle.Length>26?w.CoreWebView2.DocumentTitle[..26]:w.CoreWebView2.DocumentTitle;};
            if(url!="about:blank")w.CoreWebView2.Navigate(url);
            return w;
        }catch(Exception ex){
            status.Text="  WebView2: "+ex.Message;
            web.Remove(p);tabs.TabPages.Remove(p);p.Dispose();
            if(showError)MessageBox.Show("Nie można otworzyć karty w aplikacji.\n"+ex.Message,"WebView2");
            return null;
        }
    }
    void AddCustomTab(){var row=EditRow(new[]{"Nazwa zakładki","Adres HTTPS"},null);if(row==null)return;if(string.IsNullOrWhiteSpace(row[0])||!Uri.TryCreate(row[1],UriKind.Absolute,out var u)||u.Scheme!="https"){MessageBox.Show("Podaj nazwę i poprawny adres HTTPS.");return;}data.apps.Add(row);Save();Refresh(apps,data.apps);_ = OpenWeb(u.AbsoluteUri,row[0]);}
    void CloseCurrent(){var p=tabs.SelectedTab;if(p!=null&&web.Remove(p)){tabs.TabPages.Remove(p);p.Dispose();}}
    void SaveCurrent(){var w=CurrentWeb();if(w?.Source is not Uri u||u.Scheme!="https"&&u.Scheme!="http"){status.Text="  Otwórz stronę, aby zapisać skrót.";return;}data.apps.Add(new[]{tabs.SelectedTab!.Text,u.AbsoluteUri});Save();Refresh(apps,data.apps);status.Text="  Skrót zapisany w Moje programy";}
    void ChooseFolder(){using var d=new FolderBrowserDialog();if(d.ShowDialog()!=DialogResult.OK)return;data.download_folder=d.SelectedPath;Save();downloadLabel.Text=d.SelectedPath;foreach(var w in web.Values)if(w.CoreWebView2!=null)w.CoreWebView2.Profile.DefaultDownloadFolderPath=d.SelectedPath;status.Text="  Katalog pobierania ustawiony";}
    ListView Records(string name,List<string[]> rows,string[] columns,bool launcher=false)
    {
        var p=Page(name);var layout=Grid(1,2);layout.RowStyles.Add(new(SizeType.Percent,100));layout.RowStyles.Add(new(SizeType.Absolute,60));p.Controls.Add(layout);
        var list=new ListView(){Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,MultiSelect=false,BackColor=PanelBg,ForeColor=White,BorderStyle=BorderStyle.FixedSingle};foreach(var c in columns)list.Columns.Add(c,launcher&&c==columns[1]?560:180);layout.Controls.Add(list,0,0);Refresh(list,rows);
        var bar=Grid(launcher?5:3,1);for(int i=0;i<bar.ColumnCount;i++)bar.ColumnStyles.Add(new(SizeType.Percent,100f/bar.ColumnCount));layout.Controls.Add(bar,0,1);
        if(launcher){bar.Controls.Add(ButtonFor("Dodaj program",()=>AddApp(false)));bar.Controls.Add(ButtonFor("Dodaj stronę",()=>AddApp(true)));bar.Controls.Add(ButtonFor("Uruchom",()=>RunApp(list)));list.DoubleClick+=(_,_)=>RunApp(list);}
        else bar.Controls.Add(ButtonFor("Dodaj",()=>{var row=EditRow(columns,null);if(row!=null){rows.Add(row);Save();Refresh(list,rows);}}));
        bar.Controls.Add(ButtonFor("Edytuj",()=>{if(list.SelectedIndices.Count==0)return;int i=list.SelectedIndices[0];var row=EditRow(columns,rows[i]);if(row!=null){rows[i]=row;Save();Refresh(list,rows);}}));
        bar.Controls.Add(ButtonFor("Usuń",()=>{if(list.SelectedIndices.Count==0)return;if(MessageBox.Show("Usunąć wybrany wpis?","CCTVG",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;rows.RemoveAt(list.SelectedIndices[0]);Save();Refresh(list,rows);}));
        return list;
    }
    static void Refresh(ListView list,List<string[]> rows){list.BeginUpdate();list.Items.Clear();foreach(var row in rows)if(row.Length>0)list.Items.Add(new ListViewItem(row));list.EndUpdate();}
    static string[]? EditRow(string[] labels,string[]? previous)
    {
        using var dialog=new Form(){Text="CCTVG — dane",StartPosition=FormStartPosition.CenterParent,Size=new Size(540,110+labels.Length*65),BackColor=Ink,ForeColor=White,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false};
        var fields=new List<TextBox>();var panel=new FlowLayoutPanel(){Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(12)};dialog.Controls.Add(panel);
        for(int i=0;i<labels.Length;i++){panel.Controls.Add(new Label(){Text=labels[i],AutoSize=true,ForeColor=Green});var field=new TextBox(){Width=480,Text=previous!=null&&i<previous.Length?previous[i]:"",BackColor=PanelBg,ForeColor=White};fields.Add(field);panel.Controls.Add(field);}
        var ok=new Button(){Text="Zapisz",DialogResult=DialogResult.OK,Width=150,Height=35,BackColor=PanelBg,ForeColor=Green};panel.Controls.Add(ok);dialog.AcceptButton=ok;
        return dialog.ShowDialog()==DialogResult.OK?fields.Select(f=>f.Text.Trim()).ToArray():null;
    }
    void AddApp(bool link)
    {
        string[]? row;
        if(link){row=EditRow(new[]{"Nazwa","Adres HTTPS"},null);if(row==null)return;if(!Uri.TryCreate(row[1],UriKind.Absolute,out var u)||u.Scheme!="https"){MessageBox.Show("Wpisz poprawny adres HTTPS.");return;}}
        else{using var f=new OpenFileDialog(){Filter="Programy i dokumenty|*.exe;*.lnk;*.html;*.pdf|Wszystkie pliki|*.*"};if(f.ShowDialog()!=DialogResult.OK)return;row=new[]{Path.GetFileNameWithoutExtension(f.FileName),f.FileName};}
        if(string.IsNullOrWhiteSpace(row[0]))return;data.apps.Add(row);Save();Refresh(apps,data.apps);
    }
    void RunApp(ListView list){if(list.SelectedIndices.Count==0)return;var row=data.apps[list.SelectedIndices[0]];if(row.Length<2)return;var path=row[1];if(Uri.TryCreate(path,UriKind.Absolute,out var u)&&(u.Scheme=="https"||u.Scheme=="http"))_ = OpenWeb(path,row[0]);else if(File.Exists(path)||Directory.Exists(path))External(path);else MessageBox.Show("Nie znaleziono pliku: "+path);}
    public async Task Smoke(string[] args)
    {
        using var timer=new System.Windows.Forms.Timer(){Interval=90000};timer.Tick+=(_,_)=>{Environment.ExitCode=3;Close();};timer.Start();
        try{
            if(IntPtr.Size!=4)throw new Exception("Nie jest x86");
            foreach(var name in local.Keys)Select(name);
            data.apps.Add(new[]{"test","https://example.com/"});data.firma.Add(new[]{"test","zlecenie","100","20","otwarte"});data.subskrypcje.Add(new[]{"test","20","2027-01-01","aktywna"});Save();
            var restored=JsonSerializer.Deserialize<Workspace>(File.ReadAllText(file));if(restored?.apps.Count!=1||restored.firma.Count!=1||restored.subskrypcje.Count!=1)throw new Exception("Zapis danych");
            if(Url("test perfum")!="https://www.google.com/search?q=test%20perfum")throw new Exception("Wyszukiwarka");
            data.apps.Clear();data.firma.Clear();data.subskrypcje.Clear();Save();Refresh(apps,data.apps);
            Select("Pulpit");PerformLayout();await Task.Delay(350);
            if(args.Length>1){try{using var bmp=new Bitmap(Width,Height);DrawToBitmap(bmp,new Rectangle(0,0,Width,Height));bmp.Save(args[1],System.Drawing.Imaging.ImageFormat.Png);}catch{}}
            var w=await OpenWeb("about:blank","Test",false)??throw new Exception("WebView2");
            var done=new TaskCompletionSource<bool>();w.CoreWebView2.NavigationCompleted+=(_,e)=>done.TrySetResult(e.IsSuccess);
            w.CoreWebView2.NavigateToString("<html><title>CCTVG TEST</title><body>OK</body></html>");
            if(!await done.Task.WaitAsync(TimeSpan.FromSeconds(25)))throw new Exception("Nawigacja");
            var result=await w.CoreWebView2.ExecuteScriptAsync("document.body.innerText");if(result!="\"OK\"")throw new Exception("Treść strony");
            CloseCurrent();Environment.ExitCode=0;
        }catch(Exception ex){File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"smoke-error.txt"),ex.ToString());Environment.ExitCode=1;}
        finally{timer.Stop();Close();}
    }
}

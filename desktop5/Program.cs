using System.Drawing.Drawing2D;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
internal static class Program {
 [STAThread]
 private static void Main() {
  ApplicationConfiguration.Initialize();
  Application.Run(new Workspace());
 }
}
partial class Workspace:Form {
 readonly Color bg=Color.FromArgb(3,12,14), panel=Color.FromArgb(10,23,26), green=Color.FromArgb(160,255,0);
 readonly TabControl tabs=new DarkTabControl(){BackColor=Color.FromArgb(3,12,14),Dock=DockStyle.Fill,DrawMode=TabDrawMode.OwnerDrawFixed,ItemSize=new Size(150,33),SizeMode=TabSizeMode.Fixed};
 readonly string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CCTVG5");
 Task<CoreWebView2Environment>? environmentTask;
 async Task<CoreWebView2Environment> GetBrowserEnvironmentAsync(){
  if(System.Threading.Thread.CurrentThread.GetApartmentState()!=System.Threading.ApartmentState.STA)
   throw new InvalidOperationException("WebView2 musi działać na wątku STA interfejsu.");
  var task=environmentTask??=CoreWebView2Environment.CreateAsync(null,Path.Combine(dir,"WebView2"));
  try { return await task; }
  catch { if(ReferenceEquals(environmentTask,task))environmentTask=null; throw; }
 }
 async Task PrepareBrowserAsync(WebView2 view){
  var environment=await GetBrowserEnvironmentAsync();
  if(view.IsDisposed||Disposing||IsDisposed)throw new ObjectDisposedException(nameof(WebView2));
  await view.EnsureCoreWebView2Async(environment);
 }
 List<Client> clients=new(); List<Entry> apps=new();
 record Client(string Name,string Project,string Contact,string Status,decimal Price,decimal Deposit,string Notes);
 record Entry(string Name,string Path);
 record Expense(string Date,string Category,string Name,decimal Amount);
 List<Expense> expenses=new();
 record Preferences(string Company,string Folder,bool StartWithGoogle);
 Preferences prefs=new("CCTVG","",false);
 public Workspace(){
 Text="CCTVG CENTRUM DOWODZENIA 6.1.1 PRO FIX";AutoScaleMode=AutoScaleMode.Dpi;Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);KeyPreview=true;WindowState=FormWindowState.Maximized;MinimumSize=new Size(850,600);BackColor=bg;ForeColor=green;Font=new Font("Segoe UI",11);Directory.CreateDirectory(dir);clients=Load<Client>("clients");apps=Load<Entry>("apps");expenses=Load<Expense>("expenses");prefs=Load<Preferences>("settings").FirstOrDefault()??prefs;
 var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=3,BackColor=bg};layout.ColumnStyles.Add(new(SizeType.Absolute,270));layout.ColumnStyles.Add(new(SizeType.Percent,100));layout.RowStyles.Add(new(SizeType.Absolute,118));layout.RowStyles.Add(new(SizeType.Absolute,72));layout.RowStyles.Add(new(SizeType.Percent,100));Controls.Add(layout);tabs.DrawItem+=(_,e)=>{var r=e.Bounds;using var brush=new SolidBrush(e.Index==tabs.SelectedIndex?Color.FromArgb(42,84,38):panel);e.Graphics.FillRectangle(brush,r);TextRenderer.DrawText(e.Graphics,tabs.TabPages[e.Index].Text,Font,r,green,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);};
 mainLayout=layout;var title=new BrandHeader{Dock=DockStyle.Fill};layout.Controls.Add(title,0,0);layout.SetColumnSpan(title,2);title.Click+=(_,_)=>AIWorkspace("Google");
 var nav=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,BackColor=bg,Padding=new Padding(5,8,0,0)};navigation=nav;layout.Controls.Add(nav,0,1);layout.SetRowSpan(nav,2);
 var aiBar=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=1,BackColor=bg,Padding=new Padding(2,2,2,3)};for(int i=0;i<3;i++)aiBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100f/3));layout.Controls.Add(aiBar,1,1);layout.Controls.Add(tabs,1,2);
 int k=0;foreach(var n in new[]{"ChatGPT","Claude","Gemini"}){var button=new NeonButton{Text=n,AccessibleName=n,Dock=DockStyle.Fill,Font=new Font("Segoe UI",18,FontStyle.Bold),Margin=new Padding(4)};button.Click+=(_,_)=>AIWorkspace(n);aiBar.Controls.Add(button,k++,0);}
 void Item(string name,Action action){var b=B(name,action,248);b.Height=49;b.Font=new Font("Segoe UI",11,FontStyle.Bold);nav.Controls.Add(b);}
 Item("Pulpit",HomeScreen);Item("Moje płatności",Dashboard);Item("AI 3-W-1",OpenProHub);Item("Asystenci AI",()=>AIWorkspace());Item("Google AI Studio",()=>Browser("Google AI Studio","https://aistudio.google.com"));Item("Tryb nocny",ToggleNight);Item("Ukryj panel (F10)",ToggleNavigation);Item("Moje programy",Library);Item("Connectory",()=>LinkHub("Connectory",new[]{new Entry("GitHub","https://github.com"),new Entry("Supabase","https://supabase.com/dashboard"),new Entry("Vercel","https://vercel.com/dashboard"),new Entry("Stripe","https://dashboard.stripe.com")}));
 Item("Chmura i pliki",()=>LinkHub("Chmura i pliki",new[]{new Entry("Google Drive","https://drive.google.com"),new Entry("Gmail","https://mail.google.com"),new Entry("CMS","https://konradszewcctvg.org/cms.html")}));
 Item("Wspólny folder",()=>External(string.IsNullOrWhiteSpace(prefs.Folder)?dir:prefs.Folder));Item("Ustawienia",Settings);Item("Live Chat",HomeScreen);Item("Zlecenia i klienci",CRM);Item("Koszty firmy",Costs);
 SetupPro();Shown+=(_,_)=>{if(prefs.StartWithGoogle)AIWorkspace("Google");else HomeScreen();};
 }
 Button B(string t,Action a,int w=120){var b=new NeonButton{Text=t,Width=w,Height=37,AccessibleName=t};b.Click+=(_,_)=>{try{a();}catch(Exception e){MessageBox.Show(e.Message);}};return b;}
 List<T> Load<T>(string n){try{return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(Path.Combine(dir,n+".json")))??new();}catch(FileNotFoundException){return new();}catch(Exception e){MessageBox.Show("Nie można odczytać danych: "+e.Message);return new();}}
 void Save<T>(string n,List<T> data){var p=Path.Combine(dir,n+".json");File.WriteAllText(p+".tmp",JsonSerializer.Serialize(data));File.Move(p+".tmp",p,true);}
 void External(string url){Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
 TabPage Page(string name){foreach(TabPage t in tabs.TabPages)if(t.Text==name){tabs.SelectedTab=t;return t;}var p=new TabPage(name){BackColor=bg,ForeColor=green};tabs.TabPages.Add(p);tabs.SelectedTab=p;return p;}
 async void Browser(string name,string url){var p=Page(name);if(p.Controls.Count>0)return;var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=45,BackColor=panel};var address=new TextBox{Text=url,Width=400};var view=new WebView2{Dock=DockStyle.Fill};var msg=new Label{Dock=DockStyle.Bottom,Height=30,ForeColor=green,Text="Uruchamianie WebView2..."};p.Controls.Add(view);p.Controls.Add(bar);p.Controls.Add(msg);bar.Controls.Add(address);bar.Controls.Add(B("Przejdź",()=>{if(Uri.TryCreate(address.Text,UriKind.Absolute,out var u)&&u.Scheme=="https"&&view.CoreWebView2!=null)view.CoreWebView2.Navigate(u.AbsoluteUri);}));bar.Controls.Add(B("Odśwież",()=>view.CoreWebView2?.Reload()));bar.Controls.Add(B("Logowanie zewn.",()=>External(address.Text),145));bar.Controls.Add(B("Zamknij",()=>{tabs.TabPages.Remove(p);p.Dispose();}));try{await PrepareBrowserAsync(view);view.CoreWebView2.Settings.AreDevToolsEnabled=false;view.CoreWebView2.NavigationCompleted+=(_,e)=>{if(!p.IsDisposed)msg.Text=e.IsSuccess?"Gotowe":"Błąd nawigacji: "+e.WebErrorStatus;};view.CoreWebView2.SourceChanged+=(_,_)=>{if(!p.IsDisposed)address.Text=view.Source?.AbsoluteUri??url;};view.CoreWebView2.NewWindowRequested+=(_,e)=>{e.Handled=true;if(Uri.TryCreate(e.Uri,UriKind.Absolute,out var u)&&u.Scheme=="https")External(u.AbsoluteUri);};view.CoreWebView2.Navigate(url);}catch(Exception e){if(!p.IsDisposed)msg.Text="WebView2: "+e.Message+" — zamknij zakładkę i spróbuj ponownie. Wymagany Edge WebView2 Runtime.";}}
 readonly Dictionary<string,WebView2> aiViews=new();
 readonly Dictionary<string,TabPage> aiPages=new();
 readonly string[] aiNames={"Google","ChatGPT","Claude","Gemini"};
 readonly string[] aiUrls={"https://www.google.com","https://chatgpt.com","https://claude.ai","https://gemini.google.com"};
 TabControl? aiTabs; SplitContainer? aiSplit; TableLayoutPanel? aiTriple; Panel? aiBody; FlowLayoutPanel? aiTools;
 ComboBox? aiLeft; ComboBox? aiRight; Label? aiStatus; bool aiDual, aiThree;
 void AIWorkspace(string name="ChatGPT"){
 var p=Page("AI Workspace");
 if(aiTabs==null){
 aiBody=new Panel{Dock=DockStyle.Fill,BackColor=bg};
 aiTools=new FlowLayoutPanel{Dock=DockStyle.Top,Height=88,BackColor=panel,WrapContents=true,AutoScroll=true};
 aiStatus=new Label{Dock=DockStyle.Bottom,Height=30,ForeColor=green,Text="AI Workspace • WebView2"};
 aiTabs=new DarkTabControl{BackColor=bg,Dock=DockStyle.Fill,DrawMode=TabDrawMode.OwnerDrawFixed,ItemSize=new Size(130,32),SizeMode=TabSizeMode.Fixed};
 aiTabs.DrawItem+=(_,e)=>{using var brush=new SolidBrush(e.Index==aiTabs.SelectedIndex?Color.FromArgb(42,84,38):panel);e.Graphics.FillRectangle(brush,e.Bounds);TextRenderer.DrawText(e.Graphics,aiTabs.TabPages[e.Index].Text,Font,e.Bounds,green,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);};
 foreach(var n in aiNames){var t=new TabPage(n){BackColor=bg};aiPages[n]=t;aiTabs.TabPages.Add(t);}
 aiTabs.SelectedIndexChanged+=(_,_)=>{if(!aiDual&&!aiThree&&aiTabs.SelectedTab!=null)EnsureAI(aiTabs.SelectedTab.Text,aiTabs.SelectedTab);};
 aiSplit=new SplitContainer{Dock=DockStyle.Fill,Orientation=Orientation.Vertical,BackColor=green,SplitterWidth=6,Visible=false};
 aiTriple=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=1,BackColor=bg,Visible=false};
 aiTriple.RowStyles.Add(new RowStyle(SizeType.Percent,100));
 foreach(var provider in new[]{"ChatGPT","Claude","Gemini"}){
  aiTriple.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100f/3));
  var column=new Panel{Dock=DockStyle.Fill,BackColor=panel,Padding=new Padding(2),Margin=new Padding(2)};
  var header=new Label{Dock=DockStyle.Top,Height=32,Text=provider,ForeColor=green,TextAlign=ContentAlignment.MiddleCenter};
  var host=new Panel{Dock=DockStyle.Fill,BackColor=bg,Name=provider};
  column.Controls.Add(host);column.Controls.Add(header);
  aiTriple.Controls.Add(column,aiTriple.ColumnStyles.Count-1,0);
 }
 aiLeft=new ComboBox{Width=115,DropDownStyle=ComboBoxStyle.DropDownList,BackColor=panel,ForeColor=green};aiRight=new ComboBox{Width=115,DropDownStyle=ComboBoxStyle.DropDownList,BackColor=panel,ForeColor=green};
 aiLeft.Items.AddRange(aiNames);aiRight.Items.AddRange(aiNames);aiLeft.SelectedIndex=1;aiRight.SelectedIndex=2;
 aiTools.Controls.Add(B("Zakładki",()=>SetAI(false),145));aiTools.Controls.Add(B("Dwa okna",()=>SetAI(true),145));aiTools.Controls.Add(B("Trzy okna",()=>SetThreeAI(),145));
 aiTools.Controls.Add(new Label{Text="Lewe:",ForeColor=green,AutoSize=true,Margin=new Padding(8,10,0,0)});aiTools.Controls.Add(aiLeft);
 aiTools.Controls.Add(new Label{Text="Prawe:",ForeColor=green,AutoSize=true,Margin=new Padding(8,10,0,0)});aiTools.Controls.Add(aiRight);
 aiTools.Controls.Add(B("Zastosuj",()=>SetAI(true)));
 aiTools.Controls.Add(B("Odśwież",()=>RefreshAI()));
 aiTools.Controls.Add(B("Otwórz w przeglądarce",()=>{
  var n=aiDual?aiLeft.Text:aiTabs.SelectedTab?.Text??"ChatGPT";
  if(aiThree){var menu=new ContextMenuStrip();foreach(var provider in new[]{"ChatGPT","Claude","Gemini"})menu.Items.Add(provider,null,(_,_)=>External(aiUrls[Array.IndexOf(aiNames,provider)]));menu.Closed+=(_,_)=>menu.Dispose();menu.Show(Cursor.Position);return;}
  External(aiUrls[Array.IndexOf(aiNames,n)]);
 },200));
 aiBody.Controls.Add(aiTabs);aiBody.Controls.Add(aiSplit);aiBody.Controls.Add(aiTriple);p.Controls.Add(aiBody);p.Controls.Add(aiTools);p.Controls.Add(aiStatus);
 }
 if(aiThree){if(name=="Google"){SetAI(false);aiTabs!.SelectedTab=aiPages[name];EnsureAI(name,aiPages[name]);}else SetThreeAI();return;}
 if(aiDual){aiLeft!.SelectedItem=name;if(aiRight!.Text==name)aiRight.SelectedItem=aiNames.First(n=>n!=name);SetAI(true);}else{aiTabs!.SelectedTab=aiPages[name];EnsureAI(name,aiPages[name]);}
 }
 void ParkAIViews(){foreach(var pair in aiViews){var target=aiPages[pair.Key];if(pair.Value.Parent!=target)target.Controls.Add(pair.Value);}}
 void SetAI(bool dual){if(aiTabs==null||aiSplit==null||aiTriple==null||aiLeft==null||aiRight==null)return;if(dual&&aiLeft.Text==aiRight.Text){MessageBox.Show("Wybierz dwa różne narzędzia AI.");return;}
  aiDual=dual;aiThree=false;ParkAIViews();
  aiTriple.Visible=false;aiTabs.Visible=!dual;aiSplit.Visible=dual;
  if(dual){aiSplit.BringToFront();EnsureAI(aiLeft.Text,aiSplit.Panel1);EnsureAI(aiRight.Text,aiSplit.Panel2);if(aiSplit.Width>150)aiSplit.SplitterDistance=aiSplit.Width/2;}
  else{aiTabs.BringToFront();if(aiTabs.SelectedTab!=null)EnsureAI(aiTabs.SelectedTab.Text,aiTabs.SelectedTab);}
 }
 void SetThreeAI(){if(aiTriple==null||aiTabs==null||aiSplit==null)return;
  aiThree=true;aiDual=false;ParkAIViews();aiTabs.Visible=false;aiSplit.Visible=false;aiTriple.Visible=true;aiTriple.BringToFront();
  foreach(Panel column in aiTriple.Controls){var host=column.Controls.OfType<Panel>().Single();EnsureAI(host.Name,host);}
 }
 void RefreshAI(){
  if(aiThree){SetThreeAI();foreach(var n in new[]{"ChatGPT","Claude","Gemini"})if(aiViews.TryGetValue(n,out var v))v.CoreWebView2?.Reload();}
  else if(aiDual){SetAI(true);foreach(var n in new[]{aiLeft!.Text,aiRight!.Text})if(aiViews.TryGetValue(n,out var v))v.CoreWebView2?.Reload();}
  else if(aiTabs?.SelectedTab is TabPage page){EnsureAI(page.Text,page);if(aiViews.TryGetValue(page.Text,out var v))v.CoreWebView2?.Reload();}
 }
 async void EnsureAI(string name,Control target){if(aiViews.TryGetValue(name,out var existing)){if(existing.Parent!=target)target.Controls.Add(existing);existing.BringToFront();return;}var index=Array.IndexOf(aiNames,name);if(index<0)return;var view=new WebView2{Dock=DockStyle.Fill,DefaultBackgroundColor=bg};aiViews[name]=view;target.Controls.Add(view);view.BringToFront();try{await PrepareBrowserAsync(view);view.CoreWebView2.Settings.AreDevToolsEnabled=false;view.CoreWebView2.NavigationCompleted+=(_,e)=>{if(aiStatus!=null&&!aiStatus.IsDisposed)aiStatus.Text=name+": "+(e.IsSuccess?"Gotowe":e.WebErrorStatus.ToString());};view.CoreWebView2.NewWindowRequested+=(_,e)=>{e.Handled=true;if(Uri.TryCreate(e.Uri,UriKind.Absolute,out var u)&&u.Scheme=="https")External(u.AbsoluteUri);};view.CoreWebView2.Navigate(aiUrls[index]);}catch(Exception e){if(aiViews.TryGetValue(name,out var failed)&&ReferenceEquals(failed,view))aiViews.Remove(name);view.Dispose();if(aiStatus!=null&&!aiStatus.IsDisposed)aiStatus.Text=name+": "+e.Message+" — użyj Odśwież, aby ponowić próbę.";}}

 void LinkHub(string name,Entry[] links){var p=Page(name);p.Controls.Clear();var l=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(20)};p.Controls.Add(l);l.Controls.Add(new Label{Text=name.ToUpperInvariant(),Font=new Font("Segoe UI",22,FontStyle.Bold),ForeColor=green,Width=500,Height=48});foreach(var x in links)l.Controls.Add(B(x.Name,()=>Browser(x.Name,x.Path),260));}
 void HomeScreen(){
 var p=Page("Pulpit");if(p.Controls.Count>0)return;
 var frame=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,BackColor=bg,Padding=new Padding(4)};frame.RowStyles.Add(new RowStyle(SizeType.Percent,40));frame.RowStyles.Add(new RowStyle(SizeType.Percent,60));p.Controls.Add(frame);
 var browserFrame=new GlowFrame{Dock=DockStyle.Fill,Padding=new Padding(6),Margin=new Padding(3),BackColor=bg};frame.Controls.Add(browserFrame,0,0);
 var site=new WebView2{Dock=DockStyle.Fill};var toolbar=new TableLayoutPanel{Dock=DockStyle.Top,Height=44,ColumnCount=6,RowCount=1,BackColor=panel};foreach(int width in new[]{42,42,42,42})toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,width));toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,82));
 var url=new TextBox{Text="https://konradszewcctvg.org",Dock=DockStyle.Fill,Margin=new Padding(4,8,4,4),BackColor=Color.FromArgb(15,30,34),ForeColor=Color.White,Font=new Font("Segoe UI",11)};
 void NavButton(string text,Action action,int col){var b=B(text,action);b.Dock=DockStyle.Fill;b.Margin=new Padding(2);toolbar.Controls.Add(b,col,0);}
 void Go(){if(Uri.TryCreate(url.Text,UriKind.Absolute,out var u)&&u.Scheme=="https")site.CoreWebView2?.Navigate(u.AbsoluteUri);}
 NavButton("‹",()=>{if(site.CanGoBack)site.GoBack();},0);NavButton("›",()=>{if(site.CanGoForward)site.GoForward();},1);NavButton("↻",()=>site.CoreWebView2?.Reload(),2);NavButton("⌂",()=>site.CoreWebView2?.Navigate("https://konradszewcctvg.org"),3);toolbar.Controls.Add(url,4,0);NavButton("Przejdź",Go,5);url.KeyDown+=(_,e)=>{if(e.KeyCode==Keys.Enter){Go();e.SuppressKeyPress=true;}};
 var status=new Label{Dock=DockStyle.Bottom,Height=22,ForeColor=green,Text="Uruchamianie przeglądarki…"};browserFrame.Controls.Add(site);browserFrame.Controls.Add(toolbar);browserFrame.Controls.Add(status);
 var chat=new GlowFrame{Dock=DockStyle.Fill,Padding=new Padding(8),Margin=new Padding(3),BackColor=bg};frame.Controls.Add(chat,0,1);
 var head=new TableLayoutPanel{Dock=DockStyle.Top,Height=49,ColumnCount=2,BackColor=panel};head.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,60));head.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,40));head.Controls.Add(new Label{Text="▢  CCTVG LIVE CHAT\nChat online – konradszewcctvg.org",Font=new Font("Segoe UI",11,FontStyle.Bold),ForeColor=Color.White,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft},0,0);head.Controls.Add(new Label{Text="○  Niepodłączony",ForeColor=Color.Gold,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleRight},1,0);
 var chatBody=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,BackColor=bg};chatBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,35));chatBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,65));
 var left=new Panel{Dock=DockStyle.Fill,BackColor=panel,Padding=new Padding(6)};var filters=new FlowLayoutPanel{Dock=DockStyle.Top,Height=40,WrapContents=false,AutoScroll=true};var list=new ListBox{Dock=DockStyle.Fill,BackColor=Color.FromArgb(11,24,28),ForeColor=Color.White,BorderStyle=BorderStyle.None};foreach(var label in new[]{"Rozmowy (0)","Nowe (0)","Zamknięte"})filters.Controls.Add(B(label,()=>{},105));var search=new TextBox{Dock=DockStyle.Top,PlaceholderText="Szukaj rozmowy (klient, temat)...",BackColor=Color.FromArgb(15,30,34),ForeColor=Color.White};left.Controls.Add(list);left.Controls.Add(search);left.Controls.Add(filters);
 var right=new Panel{Dock=DockStyle.Fill,BackColor=bg,Padding=new Padding(8)};var top=new Label{Text="Nie wybrano rozmowy",Dock=DockStyle.Top,Height=36,ForeColor=Color.White,Font=new Font("Segoe UI",11,FontStyle.Bold)};var empty=new Label{Text="Live Chat oczekuje na połączenie z bezpiecznym backendem.\nNie ma dostępnych rozmów.",Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleCenter,ForeColor=Color.FromArgb(180,198,200)};var compose=new TableLayoutPanel{Dock=DockStyle.Bottom,Height=45,ColumnCount=2};compose.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));compose.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,90));var message=new TextBox{Dock=DockStyle.Fill,PlaceholderText="Napisz wiadomość do klienta...",ReadOnly=true,BackColor=Color.FromArgb(15,30,34),ForeColor=Color.White,Margin=new Padding(4,8,4,4)};compose.Controls.Add(message,0,0);var send=B("Wyślij",()=>MessageBox.Show("Live Chat nie jest podłączony."));send.Dock=DockStyle.Fill;compose.Controls.Add(send,1,0);right.Controls.Add(empty);right.Controls.Add(top);right.Controls.Add(compose);chatBody.Controls.Add(left,0,0);chatBody.Controls.Add(right,1,0);chat.Controls.Add(chatBody);chat.Controls.Add(head);
 InitHomeBrowser(site,url,status);
 }
 async void InitHomeBrowser(WebView2 site,TextBox url,Label status){try{await PrepareBrowserAsync(site);site.CoreWebView2.Settings.AreDevToolsEnabled=false;site.CoreWebView2.NavigationCompleted+=(_,e)=>{if(!status.IsDisposed)status.Text=e.IsSuccess?"Strona załadowana":"Błąd: "+e.WebErrorStatus;};site.CoreWebView2.SourceChanged+=(_,_)=>{if(!url.IsDisposed)url.Text=site.Source?.AbsoluteUri??"";};site.CoreWebView2.NewWindowRequested+=(_,e)=>{e.Handled=true;if(Uri.TryCreate(e.Uri,UriKind.Absolute,out var u)&&u.Scheme=="https")External(u.AbsoluteUri);};site.CoreWebView2.Navigate("https://konradszewcctvg.org");}catch(Exception e){if(!status.IsDisposed)status.Text="WebView2: "+e.Message;}}

 void Dashboard(){var p=Page("Centrum firmy");p.Controls.Clear();var l=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(22)};p.Controls.Add(l);l.Controls.Add(new Label{Text=prefs.Company+"  /  CENTRUM FIRMY",Font=new Font("Segoe UI",23,FontStyle.Bold),ForeColor=green,Width=680,Height=60});var stats=new FlowLayoutPanel{Width=690,Height=120};foreach(var item in new[]{("Zlecenia",clients.Count.ToString()),("Wartość zleceń",clients.Sum(x=>x.Price).ToString("N2")+" PLN"),("Zaliczki",clients.Sum(x=>x.Deposit).ToString("N2")+" PLN"),("Koszty",expenses.Sum(x=>x.Amount).ToString("N2")+" PLN")}){var card=new Panel{Width=160,Height=105,BackColor=panel};card.Controls.Add(new Label{Text=item.Item1,Dock=DockStyle.Top,Height=32,TextAlign=ContentAlignment.MiddleCenter,ForeColor=green});card.Controls.Add(new Label{Text=item.Item2,Dock=DockStyle.Bottom,Height=65,TextAlign=ContentAlignment.MiddleCenter,ForeColor=Color.White,Font=new Font("Segoe UI",13,FontStyle.Bold)});stats.Controls.Add(card);}l.Controls.Add(stats);l.Controls.Add(B("Zlecenia i klienci",CRM,240));l.Controls.Add(B("Koszty firmy",Costs,240));l.Controls.Add(B("Moje programy",Library,240));l.Controls.Add(B("Ustawienia",Settings,240));}
 void Costs(){var p=Page("Koszty firmy");p.Controls.Clear();var grid=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AutoGenerateColumns=true,AllowUserToAddRows=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,BackgroundColor=panel,DataSource=expenses.ToList()};var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=47,BackColor=panel};var total=new Label{Dock=DockStyle.Bottom,Height=42,ForeColor=green,Text="Łączne koszty: "+expenses.Sum(x=>x.Amount).ToString("N2")+" PLN | W tym miesiącu: "+expenses.Where(x=>x.Date.StartsWith(DateTime.Now.ToString("yyyy-MM"))).Sum(x=>x.Amount).ToString("N2")+" PLN",TextAlign=ContentAlignment.MiddleLeft};p.Controls.Add(grid);p.Controls.Add(bar);p.Controls.Add(total);bar.Controls.Add(B("Dodaj koszt",()=>EditCost(-1),145));bar.Controls.Add(B("Edytuj",()=>{if(grid.CurrentRow!=null)EditCost(grid.CurrentRow.Index);}));bar.Controls.Add(B("Usuń",()=>{if(grid.CurrentRow!=null&&MessageBox.Show("Usunąć koszt?","CCTVG",MessageBoxButtons.YesNo)==DialogResult.Yes){var n=expenses.ToList();n.RemoveAt(grid.CurrentRow.Index);Save("expenses",n);expenses=n;Costs();}}));}
 void EditCost(int i){var x=i<0?new Expense(DateTime.Today.ToString("yyyy-MM-dd"),"Subskrypcje","",0):expenses[i];using var f=new Form{Text="Koszt firmy",Size=new Size(450,360),StartPosition=FormStartPosition.CenterParent,BackColor=bg,ForeColor=green};var l=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(12)};f.Controls.Add(l);var date=new DateTimePicker{Format=DateTimePickerFormat.Short,Width=370};if(DateTime.TryParse(x.Date,out var d))date.Value=d;var cat=new ComboBox{Width=370,DropDownStyle=ComboBoxStyle.DropDown};cat.Items.AddRange(new object[]{"Subskrypcje","Hosting i domeny","Oprogramowanie AI","Sprzęt","Reklama","Transport","Pozostałe"});cat.Text=x.Category;var name=new TextBox{Width=370,Text=x.Name};var amount=new NumericUpDown{Width=370,DecimalPlaces=2,Maximum=100000000,Value=Math.Clamp(x.Amount,0,100000000)};foreach(var field in new (string,Control)[]{("Data",date),("Kategoria",cat),("Opis kosztu",name),("Kwota PLN",amount)}){l.Controls.Add(new Label{Text=field.Item1,Width=370});l.Controls.Add(field.Item2);}l.Controls.Add(B("Zapisz",()=>{if(string.IsNullOrWhiteSpace(name.Text)||string.IsNullOrWhiteSpace(cat.Text)||amount.Value<=0){MessageBox.Show("Uzupełnij opis, kategorię i kwotę.");return;}var row=new Expense(date.Value.ToString("yyyy-MM-dd"),cat.Text,name.Text,amount.Value);var n=expenses.ToList();if(i<0)n.Add(row);else n[i]=row;Save("expenses",n);expenses=n;f.DialogResult=DialogResult.OK;f.Close();}));if(f.ShowDialog(this)==DialogResult.OK)Costs();}
 void Settings(){var p=Page("Ustawienia");p.Controls.Clear();var l=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(20)};p.Controls.Add(l);l.Controls.Add(new Label{Text="USTAWIENIA CCTVG",Font=new Font("Segoe UI",20,FontStyle.Bold),Width=540,Height=48,ForeColor=green});var company=new TextBox{Width=500,Text=prefs.Company};var folder=new TextBox{Width=500,Text=prefs.Folder};var startup=new CheckBox{Text="Otwieraj Google przy uruchomieniu",Checked=prefs.StartWithGoogle,Width=500,ForeColor=green};l.Controls.Add(new Label{Text="Nazwa firmy",Width=500,ForeColor=green});l.Controls.Add(company);l.Controls.Add(new Label{Text="Własny folder roboczy",Width=500,ForeColor=green});l.Controls.Add(folder);l.Controls.Add(B("Wybierz folder",()=>{using var d=new FolderBrowserDialog();if(d.ShowDialog()==DialogResult.OK)folder.Text=d.SelectedPath;},200));l.Controls.Add(startup);l.Controls.Add(B("Zapisz ustawienia",()=>{if(string.IsNullOrWhiteSpace(company.Text)){MessageBox.Show("Podaj nazwę firmy.");return;}if(folder.Text.Length>0&&!Directory.Exists(folder.Text)){MessageBox.Show("Folder nie istnieje.");return;}var value=new Preferences(company.Text,folder.Text,startup.Checked);Save("settings",new List<Preferences>{value});prefs=value;MessageBox.Show("Ustawienia zapisane.");},220));l.Controls.Add(B("Otwórz folder roboczy",()=>External(string.IsNullOrWhiteSpace(prefs.Folder)?dir:prefs.Folder),240));l.Controls.Add(B("Otwórz dane lokalne",()=>External(dir),240));l.Controls.Add(new Label{Text="Dane lokalne • Windows x86 • WebView2 Runtime",Width=550,Height=40,ForeColor=green});}

 void CRM(){var p=Page("Zlecenia i klienci");p.Controls.Clear();var grid=new DataGridView{Dock=DockStyle.Fill,AutoGenerateColumns=true,ReadOnly=true,AllowUserToAddRows=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,DataSource=clients.ToList(),BackgroundColor=panel};var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=48};p.Controls.Add(grid);p.Controls.Add(bar);bar.Controls.Add(B("Dodaj",()=>EditClient(-1)));bar.Controls.Add(B("Edytuj",()=>{if(grid.CurrentRow!=null)EditClient(grid.CurrentRow.Index);}));bar.Controls.Add(B("Usuń",()=>{if(grid.CurrentRow!=null&&MessageBox.Show("Usunąć klienta?","CCTVG",MessageBoxButtons.YesNo)==DialogResult.Yes){var n=clients.ToList();n.RemoveAt(grid.CurrentRow.Index);Save("clients",n);clients=n;CRM();}}));}
 void EditClient(int index){var c=index<0?new Client("","","","Nowy",0,0,""):clients[index];using var f=new Form{Text="Klient i projekt",Size=new Size(540,570),StartPosition=FormStartPosition.CenterParent,BackColor=bg,ForeColor=green};var l=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true};f.Controls.Add(l);var boxes=new List<TextBox>();foreach(var x in new[]{("Klient / firma",c.Name),("Projekt",c.Project),("Kontakt",c.Contact),("Status",c.Status),("Wartość PLN",c.Price.ToString()),("Zaliczka PLN",c.Deposit.ToString()),("Notatki",c.Notes)}){l.Controls.Add(new Label{Text=x.Item1,Width=460});var t=new TextBox{Text=x.Item2,Width=460};boxes.Add(t);l.Controls.Add(t);}l.Controls.Add(B("Zapisz",()=>{if(string.IsNullOrWhiteSpace(boxes[0].Text)||!decimal.TryParse(boxes[4].Text,out var price)||!decimal.TryParse(boxes[5].Text,out var dep)||price<0||dep<0){MessageBox.Show("Sprawdź nazwę i kwoty.");return;}var row=new Client(boxes[0].Text,boxes[1].Text,boxes[2].Text,boxes[3].Text,price,dep,boxes[6].Text);var n=clients.ToList();if(index<0)n.Add(row);else n[index]=row;Save("clients",n);clients=n;f.DialogResult=DialogResult.OK;f.Close();}));if(f.ShowDialog(this)==DialogResult.OK)CRM();}
 void Library(){var p=Page("Moje programy");p.Controls.Clear();var l=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true};p.Controls.Add(l);l.Controls.Add(B("Dodaj EXE",()=>{using var d=new OpenFileDialog{Filter="Programy EXE|*.exe",CheckFileExists=true};if(d.ShowDialog()==DialogResult.OK){var n=apps.ToList();n.Add(new Entry(Path.GetFileNameWithoutExtension(d.FileName),d.FileName));Save("apps",n);apps=n;Library();}}));foreach(var a in apps){var r=new FlowLayoutPanel{Width=650,Height=46};r.Controls.Add(B(a.Name,()=>External(a.Path),380));r.Controls.Add(B("Usuń",()=>{var n=apps.ToList();n.Remove(a);Save("apps",n);apps=n;Library();}));l.Controls.Add(r);}l.Controls.Add(new Label{Text="EXE uruchamiane w osobnym oknie; osadzanie dowolnych aplikacji nie jest obsługiwane.",Width=650,Height=60});}
}
class NeonButton:Button {
 public static bool Night; bool hover,pressed;
 public NeonButton(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw,true);FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;BackColor=Color.FromArgb(15,30,22);ForeColor=Color.FromArgb(220,255,225);Cursor=Cursors.Hand;MouseEnter+=(_,_)=>{hover=true;Invalidate();};MouseLeave+=(_,_)=>{hover=false;pressed=false;Invalidate();};MouseDown+=(_,_)=>{pressed=true;Invalidate();};MouseUp+=(_,_)=>{pressed=false;Invalidate();};GotFocus+=(_,_)=>Invalidate();LostFocus+=(_,_)=>Invalidate();}
 static string Symbol(string t)=>t switch{"Moje płatności"=>"▣","Asystenci AI"=>"✦","Connectory"=>"↗","Chmura i pliki"=>"☁","Wspólny folder"=>"▰","Live Chat"=>"✉","AI Workspace"=>"AI","Google"=>"G","ChatGPT"=>"AI","Claude"=>"✦","Gemini"=>"◆","Moja strona"=>"WWW","CMS"=>"⚙","Gmail"=>"M","GitHub"=>"GH","Supabase"=>"⚡","Vercel"=>"▲","Stripe"=>"S","Klienci i zlecenia"=>"♟","Zlecenia i klienci"=>"♟","Koszty firmy"=>"PLN","Ustawienia"=>"⚙","Pulpit"=>"⌂","Moje programy"=>"▦","Live Chat (niepodłączony)"=>"✉","Folder danych"=>"▰","Dodaj"=>"＋","Usuń"=>"×","Edytuj"=>"✎","Odśwież"=>"↻","Zamknij"=>"×","Przejdź"=>"›","Logowanie zewn."=>"↗",_=>"◇"};
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(Parent?.BackColor??BackColor);if(Width<10||Height<10)return;int y=pressed?3:0;var r=new Rectangle(2,2+y,Width-5,Height-7);using var shape=Round(r,7);using var shadow=Round(new Rectangle(2,5,Width-5,Height-6),7);using var sb=new SolidBrush(Color.FromArgb(3,8,5));g.FillPath(sb,shadow);using var fill=new LinearGradientBrush(r,Night?Color.FromArgb(21,35,27):hover?Color.FromArgb(51,107,48):Color.FromArgb(22,39,42),Color.FromArgb(5,15,17),90);g.FillPath(fill,shape);using var pen=new Pen(hover?Color.FromArgb(170,255,95):Color.FromArgb(70,101,103),1.2f);g.DrawPath(pen,shape);using var shine=new Pen(Color.FromArgb(100,174,120),1);g.DrawLine(shine,10,5+y,Width-12,5+y);bool icon=Width>=145;int left=9;if(icon){var ir=new Rectangle(9,7+y,24,24);using var ip=Round(ir,6);using var ib=new LinearGradientBrush(ir,Night?Color.FromArgb(101,143,80):Color.FromArgb(183,255,36),Color.FromArgb(28,92,20),45);g.FillPath(ib,ip);using var edge=new Pen(Color.FromArgb(198,255,150));g.DrawPath(edge,ip);using var font=new Font("Segoe UI",8,FontStyle.Bold);TextRenderer.DrawText(g,Symbol(Text),font,ir,Color.FromArgb(4,26,8),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding);left=38;}TextRenderer.DrawText(g,Text,Font,new Rectangle(left,4+y,Math.Max(1,Width-left-8),Height-9),Enabled?ForeColor:Color.Gray,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|(icon?TextFormatFlags.Left:TextFormatFlags.HorizontalCenter));if(Focused)ControlPaint.DrawFocusRectangle(g,new Rectangle(5,5,Width-11,Height-11));}
 public static GraphicsPath Round(Rectangle r,int radius){int d=radius*2;var p=new GraphicsPath();p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;}
}
class GlowFrame:Panel{
 public GlowFrame(){DoubleBuffered=true;ResizeRedraw=true;}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);if(Width<24||Height<24)return;e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;for(int i=5;i>=0;i--){using var p=NeonButton.Round(new Rectangle(2+i,2+i,Width-5-2*i,Height-5-2*i),11);using var pen=new Pen(Color.FromArgb(i==0?220:22,156,255,0),i==0?1.5f:2);e.Graphics.DrawPath(pen,p);}}
}
class BrandHeader:Control {
 public BrandHeader(){DoubleBuffered=true;ResizeRedraw=true;AccessibleName="CCTVG – Konto Google (otwórz logowanie)";Cursor=Cursors.Hand;}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;var r=ClientRectangle;if(r.Width<100||r.Height<50)return;using var bg=new LinearGradientBrush(r,Color.FromArgb(3,10,14),Color.FromArgb(4,27,13),90);g.FillRectangle(bg,r);
 using var curve=new GraphicsPath();curve.AddBezier(0,r.Height-5,r.Width*.23f,r.Height*1.25f,r.Width*.18f,0,r.Width*.30f,0);curve.StartFigure();curve.AddBezier(r.Width*.27f,r.Height-3,r.Width*.55f,r.Height*.46f,r.Width*.78f,r.Height*1.35f,r.Width*.86f,0);
 for(int i=20;i>=2;i-=3){using var glow=new Pen(Color.FromArgb(i==2?220:18,133,255,0),i);g.DrawPath(glow,curve);}
 using var logo=new Font("Segoe UI Symbol",34,FontStyle.Bold);TextRenderer.DrawText(g,"▣",logo,new Rectangle(8,10,145,78),Color.FromArgb(168,255,0),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
 using var title=new Font("Segoe UI",26,FontStyle.Bold);using var sub=new Font("Segoe UI",14,FontStyle.Regular);TextRenderer.DrawText(g,"CCTVG CENTRUM DOWODZENIA",title,new Rectangle(150,13,Math.Max(1,r.Width-350),45),Color.FromArgb(160,255,0),TextFormatFlags.HorizontalCenter|TextFormatFlags.EndEllipsis);TextRenderer.DrawText(g,"6.1.1 PRO FIX  •  AI WORKSPACE",sub,new Rectangle(150,58,Math.Max(1,r.Width-350),32),Color.FromArgb(184,229,29),TextFormatFlags.HorizontalCenter|TextFormatFlags.EndEllipsis);
 var badge=new Rectangle(r.Width-190,22,180,52);using var path=NeonButton.Round(badge,18);using var fill=new SolidBrush(Color.FromArgb(13,25,29));g.FillPath(fill,path);using var line=new Pen(Color.FromArgb(72,96,98));g.DrawPath(line,path);using var bf=new Font("Segoe UI",10,FontStyle.Bold);TextRenderer.DrawText(g,"G   Konto Google  ▾",bf,badge,Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);if(NeonButton.Night){using var dim=new SolidBrush(Color.FromArgb(100,10,12,8));g.FillRectangle(dim,r);}}
}


// Native tab control leaves the unused header strip in the system light color.
internal sealed class DarkTabControl : TabControl {
 protected override void WndProc(ref Message m){
  base.WndProc(ref m);
  if(m.Msg!=0x000F||!IsHandleCreated||IsDisposed||TabCount==0||Alignment!=TabAlignment.Top)return;
  var last=GetTabRect(TabCount-1);
  if(last.Right>=ClientSize.Width||last.Height<=0)return;
  using var graphics=Graphics.FromHwnd(Handle);
  using var brush=new SolidBrush(BackColor==SystemColors.Control?Color.FromArgb(3,12,14):BackColor);
  graphics.FillRectangle(brush,last.Right,last.Top,ClientSize.Width-last.Right,last.Height);
 }
}

using Microsoft.Web.WebView2.WinForms;
using System.Text;
using System.Text.Json;

partial class Workspace {
 TableLayoutPanel? mainLayout; FlowLayoutPanel? navigation;
 bool navHidden, fullScreen, night;
 FormBorderStyle previousBorder;
 record NightSettings(bool Enabled,bool Auto,int From,int To,int Brightness);
 NightSettings nightSettings=new(false,false,21,6,75);
 System.Windows.Forms.Timer? nightTimer;
 readonly string[] providers={"ChatGPT","Claude","Gemini"};
 readonly Dictionary<string,AiConfig> configs=new();
 readonly Dictionary<string,List<AiMessage>> conversations=new();
 readonly Dictionary<string,CancellationTokenSource> running=new();
 readonly Dictionary<string,RichTextBox> transcripts=new();
 readonly Dictionary<string,CheckBox> receivers=new();
 readonly Dictionary<string,Label> states=new();
 readonly Dictionary<string,Panel> columns=new();
 readonly Dictionary<string,(long Input,long Output,decimal Cost)> usage=new();
 TableLayoutPanel? hubGrid;
 TextBox? composer; Label? attachmentLabel;
 string attachedText="",attachedName="";
 string? focused; readonly float[] widths={34,33,33};
 record SavedChat(string Provider,List<AiMessage> Messages);
 record SavedConfig(string Provider,AiConfig Config);
 void SetupPro(){
  foreach(var n in providers){conversations[n]=new();usage[n]=(0,0,0);}
  foreach(var item in Load<SavedChat>("pro-chats"))if(conversations.ContainsKey(item.Provider))conversations[item.Provider]=item.Messages??new();
  foreach(var item in Load<SavedConfig>("pro-api"))if(providers.Contains(item.Provider))configs[item.Provider]=item.Config;
  nightSettings=Load<NightSettings>("pro-night").FirstOrDefault()??nightSettings;
  KeyDown+=(_,e)=>{if(e.KeyCode==Keys.F10){ToggleNavigation();e.Handled=true;}else if(e.KeyCode==Keys.F11){ToggleFullScreen();e.Handled=true;}};
  tabs.SelectedIndexChanged+=(_,_)=>BeginInvoke((Action)ApplyNight);
  nightTimer=new(){Interval=30000};nightTimer.Tick+=(_,_)=>UpdateNight();nightTimer.Start();
  Shown+=(_,_)=>UpdateNight();FormClosing+=(_,_)=>{nightTimer.Stop();foreach(var c in running.Values)c.Cancel();};
 }
 void ToggleNavigation(){navHidden=!navHidden;if(mainLayout!=null){mainLayout.ColumnStyles[0].Width=navHidden?0:270;if(navigation!=null)navigation.Visible=!navHidden;}}
 void ToggleFullScreen(){if(!fullScreen){previousBorder=FormBorderStyle;FormBorderStyle=FormBorderStyle.None;WindowState=FormWindowState.Normal;WindowState=FormWindowState.Maximized;fullScreen=true;}else{FormBorderStyle=previousBorder;WindowState=FormWindowState.Maximized;fullScreen=false;}}
 void ToggleNight(){
  using var f=new Form{Text="CCTVG • NIGHT MODE",Width=470,Height=330,StartPosition=FormStartPosition.CenterParent,BackColor=panel,ForeColor=green};
  var l=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(16),AutoScroll=true};f.Controls.Add(l);
  var enabled=new CheckBox{Text="Włącz tryb nocny ręcznie",Checked=nightSettings.Enabled,AutoSize=true};
  var auto=new CheckBox{Text="Włącz automatycznie według godzin",Checked=nightSettings.Auto,AutoSize=true};
  var from=new NumericUpDown{Minimum=0,Maximum=23,Value=nightSettings.From};var to=new NumericUpDown{Minimum=0,Maximum=23,Value=nightSettings.To};
  var brightness=new TrackBar{Minimum=35,Maximum=100,Value=Math.Clamp(nightSettings.Brightness,35,100),Width=360};
  l.Controls.Add(enabled);l.Controls.Add(auto);l.Controls.Add(new Label{Text="Od godziny (0–23)",AutoSize=true});l.Controls.Add(from);l.Controls.Add(new Label{Text="Do godziny (0–23)",AutoSize=true});l.Controls.Add(to);l.Controls.Add(new Label{Text="Jasność kolorów aplikacji",AutoSize=true});l.Controls.Add(brightness);
  l.Controls.Add(B("Zapisz",()=>{nightSettings=new(enabled.Checked,auto.Checked,(int)from.Value,(int)to.Value,brightness.Value);Save("pro-night",new List<NightSettings>{nightSettings});UpdateNight();f.Close();},180));f.ShowDialog(this);
 }
 void UpdateNight(){var h=DateTime.Now.Hour;bool scheduled=nightSettings.From==nightSettings.To|| (nightSettings.From<nightSettings.To?h>=nightSettings.From&&h<nightSettings.To:h>=nightSettings.From||h<nightSettings.To);night=nightSettings.Auto?scheduled:nightSettings.Enabled;ApplyNight();}
 void ApplyNight(){
  NeonButton.Night=night;
  var dark=night?Color.FromArgb(13,17,13):bg;
  int level=night?Math.Clamp(nightSettings.Brightness,35,100):100;
  Color text=night?Color.FromArgb(110+level,120+level,100+level):green;
  void Paint(Control c){
   if(c is WebView2)return;
   if(c is NeonButton){c.ForeColor=night?text:Color.FromArgb(220,255,225);}
   else if(c is TextBoxBase){c.BackColor=night?Color.FromArgb(22,28,21):Color.FromArgb(12,24,26);c.ForeColor=night?text:Color.White;}
   else if(c is Panel||c is TabPage||c is Form||c is TabControl){c.BackColor=dark;c.ForeColor=text;}
   else if(c is Label||c is CheckBox){c.ForeColor=text;}
   c.Invalidate();foreach(Control child in c.Controls)Paint(child);
  }
  Paint(this);
 }
 void OpenProHub(){
  var page=Page("AI 3-W-1 PRO");if(hubGrid!=null)return;
  var frame=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Padding=new Padding(6),BackColor=bg};
  frame.RowStyles.Add(new(SizeType.Absolute,49));frame.RowStyles.Add(new(SizeType.Percent,100));frame.RowStyles.Add(new(SizeType.Absolute,156));page.Controls.Add(frame);
  var toolbar=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,AutoScroll=true,BackColor=panel};
  toolbar.Controls.Add(B("Klucze API",ConfigureApi,140));toolbar.Controls.Add(B("3 okna",()=>FocusProvider(null),100));toolbar.Controls.Add(B("Dwa okna",ShowTwo,120));toolbar.Controls.Add(B("Szerokość",ConfigureWidths,120));toolbar.Controls.Add(B("Nowa rozmowa",ClearAll,155));toolbar.Controls.Add(B("Eksport MD",ExportChats,130));toolbar.Controls.Add(B("Tryb nocny",ToggleNight,130));toolbar.Controls.Add(B("Panel F10",ToggleNavigation,115));toolbar.Controls.Add(B("Ekran F11",ToggleFullScreen,115));
  frame.Controls.Add(toolbar,0,0);
  hubGrid=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=1,BackColor=bg};hubGrid.RowStyles.Add(new(SizeType.Percent,100));
  foreach(var n in providers){
   hubGrid.ColumnStyles.Add(new(SizeType.Percent,100f/3));var pane=new Panel{Dock=DockStyle.Fill,Margin=new Padding(3),BackColor=panel};columns[n]=pane;
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,RowCount=4,ColumnCount=1,Padding=new Padding(7)};
   layout.RowStyles.Add(new(SizeType.Absolute,38));layout.RowStyles.Add(new(SizeType.Absolute,32));layout.RowStyles.Add(new(SizeType.Percent,100));layout.RowStyles.Add(new(SizeType.Absolute,80));pane.Controls.Add(layout);
   layout.Controls.Add(new Label{Text=n,Font=new Font("Segoe UI",18,FontStyle.Bold),Dock=DockStyle.Fill,ForeColor=green},0,0);
   var status=new Label{Dock=DockStyle.Fill,Text="Gotowy",AutoEllipsis=true};states[n]=status;layout.Controls.Add(status,0,1);
   var output=new RichTextBox{Dock=DockStyle.Fill,ReadOnly=true,DetectUrls=false,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Segoe UI",11),BackColor=bg,ForeColor=Color.White};transcripts[n]=output;layout.Controls.Add(output,0,2);
   var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=true,AutoScroll=true};
   actions.Controls.Add(B("Stop",()=>{if(running.TryGetValue(n,out var c))c.Cancel();},75));
   actions.Controls.Add(B("Powiększ",()=>FocusProvider(focused==n?null:n),100));
   actions.Controls.Add(B("Kopiuj",()=>{var last=Last(n);if(last!="")Clipboard.SetText(last);},85));
   actions.Controls.Add(B("Przekaż",()=>Forward(n),105));
   layout.Controls.Add(actions,0,3);hubGrid.Controls.Add(pane,Array.IndexOf(providers,n),0);RefreshChat(n);
  }
  frame.Controls.Add(hubGrid,0,1);
  var bottom=new TableLayoutPanel{Dock=DockStyle.Fill,RowCount=3,ColumnCount=1,Padding=new Padding(4)};bottom.RowStyles.Add(new(SizeType.Absolute,33));bottom.RowStyles.Add(new(SizeType.Percent,100));bottom.RowStyles.Add(new(SizeType.Absolute,40));
  var select=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false};select.Controls.Add(new Label{Text="Odbiorcy:",AutoSize=true,Margin=new Padding(2,7,10,0)});
  foreach(var n in providers){var cb=new CheckBox{Text=n,Checked=true,AutoSize=true,Margin=new Padding(5,5,10,0)};receivers[n]=cb;select.Controls.Add(cb);}
  bottom.Controls.Add(select,0,0);
  composer=new TextBox{Dock=DockStyle.Fill,Multiline=true,ScrollBars=ScrollBars.Vertical,Font=new Font("Segoe UI",12),PlaceholderText="Jedno pole wiadomości • wybierz odbiorców"};bottom.Controls.Add(composer,0,1);
  composer.KeyDown+=async (_,e)=>{if(e.Control&&e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;await SendSelected();}};
  var controls=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false};var send=new NeonButton{Text="Wyślij  ↗",Width=130,Height=35};send.Click+=async (_,_)=>await SendSelected();controls.Controls.Add(send);controls.Controls.Add(B("Załącz tekst",Attach,135));controls.Controls.Add(B("Usuń plik",()=>{attachedText=attachedName="";if(attachmentLabel!=null)attachmentLabel.Text="";},110));
  attachmentLabel=new Label{AutoSize=true,Margin=new Padding(5,9,0,0)};controls.Controls.Add(attachmentLabel);bottom.Controls.Add(controls,0,2);frame.Controls.Add(bottom,0,2);ApplyNight();
 }
 string Last(string n)=>conversations[n].LastOrDefault(m=>m.Role=="assistant")?.Text??"";
 void RefreshChat(string n){if(!transcripts.TryGetValue(n,out var t))return;t.Text=string.Join("\n\n",conversations[n].Select(m=>(m.Role=="user"?"TY":n)+"\n"+m.Text));t.SelectionStart=t.TextLength;t.ScrollToCaret();}
 void SaveChats()=>Save("pro-chats",conversations.Select(x=>new SavedChat(x.Key,x.Value)).ToList());
 void FocusProvider(string? n){focused=n;if(hubGrid==null)return;for(int i=0;i<providers.Length;i++){var name=providers[i];bool visible=n==null||name==n;columns[name].Visible=visible;hubGrid.ColumnStyles[i].Width=visible?(n==null?widths[i]:100):0;}}
 void ShowTwo(){
  if(hubGrid==null)return;var selected=providers.Where(n=>receivers[n].Checked).ToArray();
  if(selected.Length!=2){MessageBox.Show("Zaznacz dokładnie dwóch odbiorców.");return;}
  focused=null;for(int i=0;i<providers.Length;i++){bool visible=selected.Contains(providers[i]);columns[providers[i]].Visible=visible;hubGrid.ColumnStyles[i].Width=visible?50:0;}
 }
 void ConfigureWidths(){
  using var f=new Form{Text="Szerokość okien • proporcje",Width=390,Height=245,StartPosition=FormStartPosition.CenterParent};
  var l=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(12)};f.Controls.Add(l);
  var inputs=new List<NumericUpDown>();
  for(int i=0;i<providers.Length;i++){var r=new FlowLayoutPanel{Width=345,Height=35};r.Controls.Add(new Label{Text=providers[i],Width=135});var number=new NumericUpDown{Minimum=15,Maximum=70,Value=(decimal)widths[i],Width=120};inputs.Add(number);r.Controls.Add(number);l.Controls.Add(r);}
  l.Controls.Add(B("Zastosuj",()=>{float sum=inputs.Sum(x=>(float)x.Value);for(int i=0;i<3;i++)widths[i]=(float)inputs[i].Value*100/sum;FocusProvider(null);f.Close();},160));f.ShowDialog(this);
 }
 void Forward(string from){var last=Last(from);if(last==""){MessageBox.Show("Brak odpowiedzi do przekazania.");return;}if(composer==null)return;composer.Text="Odpowiedź "+from+" do dalszej pracy:\r\n\r\n"+last;foreach(var n in providers)receivers[n].Checked=n!=from;composer.Focus();}
 void Attach(){using var f=new OpenFileDialog{Filter="Pliki tekstowe|*.txt;*.md;*.csv;*.json;*.log;*.cs;*.py;*.js;*.html;*.css",CheckFileExists=true};if(f.ShowDialog()!=DialogResult.OK)return;if(new FileInfo(f.FileName).Length>128*1024){MessageBox.Show("Limit pliku: 128 KB.");return;}attachedText=File.ReadAllText(f.FileName);attachedName=Path.GetFileName(f.FileName);attachmentLabel!.Text=attachedName;}
 void ClearAll(){if(running.Count>0){MessageBox.Show("Najpierw zatrzymaj aktywne odpowiedzi.");return;}if(MessageBox.Show("Usunąć lokalne rozmowy w module API?","CCTVG",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;foreach(var n in providers){conversations[n].Clear();RefreshChat(n);}SaveChats();}
 void ExportChats(){using var f=new SaveFileDialog{Filter="Markdown|*.md",FileName="CCTVG-AI.md"};if(f.ShowDialog()!=DialogResult.OK)return;File.WriteAllText(f.FileName,string.Join("\n\n",providers.Select(n=>"# "+n+"\n\n"+string.Join("\n\n",conversations[n].Select(m=>"## "+m.Role+"\n"+m.Text)))));}
 async Task SendSelected(){
  if(composer==null)return;var message=composer.Text.Trim();if(message==""&&attachedText=="")return;
  var targets=providers.Where(n=>receivers[n].Checked).ToArray();if(targets.Length==0){MessageBox.Show("Wybierz odbiorców.");return;}
  if(targets.Any(n=>running.ContainsKey(n)||!configs.ContainsKey(n))){MessageBox.Show("Zatrzymaj zajęty czat lub skonfiguruj klucze wybranych odbiorców.");return;}
  if(attachedName!=""){if(MessageBox.Show("Przesłać plik "+attachedName+" do: "+string.Join(", ",targets)+"?","Potwierdzenie",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;message+="\n\nZałącznik: "+attachedName+"\n"+attachedText;}
  composer.Clear();attachedText=attachedName="";attachmentLabel!.Text="";
  await Task.WhenAll(targets.Select(n=>RunProvider(n,message)));
 }
 async Task RunProvider(string n,string message){
  using var cancel=new CancellationTokenSource();running[n]=cancel;states[n].Text="Generowanie…";
  var history=conversations[n];var cfg=configs[n];history.Add(new("user",message));RefreshChat(n);
  try{
   var result=await ProApi.Send(n,cfg,history.ToArray(),cancel.Token);
   history.Add(new("assistant",result.Text));var u=usage[n];usage[n]=(u.Input+result.Input,u.Output+result.Output,u.Cost+(result.Input*cfg.InputPrice+result.Output*cfg.OutputPrice)/1000000m);
   states[n].Text=$"Tokeny: {usage[n].Input+usage[n].Output:N0} | koszt sesji: "+(cfg.InputPrice>0||cfg.OutputPrice>0?$"${usage[n].Cost:F4} (szac.)":"nieustalony");
  }catch(OperationCanceledException){history.RemoveAt(history.Count-1);states[n].Text="Zatrzymano / przekroczono czas.";}
   catch(Exception ex){history.RemoveAt(history.Count-1);states[n].Text=ex is InvalidOperationException?ex.Message:"Błąd połączenia lub odpowiedzi API.";}
  finally{running.Remove(n);RefreshChat(n);try{SaveChats();}catch{states[n].Text+=" | Nie zapisano historii.";} }
 }
 void ConfigureApi(){
  if(running.Count>0){MessageBox.Show("Najpierw zakończ generowanie.");return;}
  using var f=new Form{Text="CCTVG API Manager",Width=700,Height=650,StartPosition=FormStartPosition.CenterParent,BackColor=panel,ForeColor=green};
  var l=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(15)};f.Controls.Add(l);
  var rows=new Dictionary<string,(TextBox Model,TextBox Key,NumericUpDown In,NumericUpDown Out,CheckBox Remove)>();
  foreach(var n in providers){
   configs.TryGetValue(n,out var cfg);l.Controls.Add(new Label{Text=n+" — model API",Font=new Font("Segoe UI",13,FontStyle.Bold),AutoSize=true});
   var model=new TextBox{Width=620,Text=cfg?.Model??"",PlaceholderText="Dokładny identyfikator modelu udostępniony na koncie API"};
   var key=new TextBox{Width=620,UseSystemPasswordChar=true,PlaceholderText=cfg==null?"Wprowadź klucz API":"Klucz zapisany — pozostaw puste, aby zachować"};
   var price=new FlowLayoutPanel{Width=620,Height=33};var ip=new NumericUpDown{DecimalPlaces=4,Maximum=10000,Value=cfg?.InputPrice??0,Width=95};var op=new NumericUpDown{DecimalPlaces=4,Maximum=10000,Value=cfg?.OutputPrice??0,Width=95};
   price.Controls.Add(new Label{Text="USD / 1M wej.",AutoSize=true});price.Controls.Add(ip);price.Controls.Add(new Label{Text="USD / 1M wyj.",AutoSize=true});price.Controls.Add(op);
   var remove=new CheckBox{Text="Usuń zapisany klucz",AutoSize=true};rows[n]=(model,key,ip,op,remove);
   l.Controls.Add(model);l.Controls.Add(key);l.Controls.Add(price);l.Controls.Add(remove);
  }
  l.Controls.Add(new Label{Text="Klucze: DPAPI bieżącego użytkownika Windows. Historia rozmów jest lokalna, nieszyfrowana. Test API może naliczyć koszt.",Width=620,Height=50});
  l.Controls.Add(B("Zapisz",()=>{var next=new Dictionary<string,AiConfig>();foreach(var n in providers){var row=rows[n];if(row.Remove.Checked)continue;var secret=row.Key.Text.Trim();if(secret!="")secret=ProApi.Protect(secret);else if(configs.TryGetValue(n,out var old))secret=old.Secret;if(secret=="")continue;if(row.Model.Text.Trim()==""){MessageBox.Show("Podaj model dla "+n);return;}next[n]=new(row.Model.Text.Trim(),secret,row.In.Value,row.Out.Value);}Save("pro-api",next.Select(x=>new SavedConfig(x.Key,x.Value)).ToList());configs.Clear();foreach(var x in next)configs[x.Key]=x.Value;f.Close();},170));
  var test=new Button{Text="Test zapisanych API",Width=220,Height=35};test.Click+=async (_,_)=>{if(configs.Count==0){MessageBox.Show("Najpierw zapisz konfigurację.");return;}test.Enabled=false;try{var tests=await Task.WhenAll(configs.ToArray().Select(async x=>{try{using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(40));await ProApi.Send(x.Key,x.Value,new[]{new AiMessage("user","Odpowiedz OK.")},timeout.Token);return x.Key+": połączenie OK";}catch{return x.Key+": błąd lub limit";}}));MessageBox.Show(string.Join("\n",tests));}finally{if(!test.IsDisposed)test.Enabled=true;}};l.Controls.Add(test);
  f.ShowDialog(this);
 }
}

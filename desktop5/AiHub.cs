using System.Text.Json;
using Microsoft.Web.WebView2.WinForms;

partial class Workspace
{
    const string TripleName = "3 AI W 1";
    static readonly string[] TripleProviders = {"Gemini","Claude","ChatGPT"};
    readonly Dictionary<string,Panel> tripleHosts = new();
    readonly Dictionary<string,Label> tripleStatus = new();
    readonly Dictionary<string,CheckBox> tripleRecipients = new();
    TabPage? tripleTab;
    TextBox? tripleMessage;
    Button? tripleSend, triplePaste;
    Label? tripleSummary;
    SplitContainer? tripleOuter, tripleInner;
    bool changingAI, dispatching, initialSplit;
    readonly Color hubMint = Color.FromArgb(110,240,196);
    readonly Color hubBg = Color.FromArgb(16,21,28);
    readonly Color hubPanel = Color.FromArgb(25,33,43);

    void BuildTripleTab()
    {
        tripleTab = new TabPage(TripleName){BackColor=hubBg,ForeColor=Color.White};
        aiTabs!.TabPages.Add(tripleTab);
        var root = new TableLayoutPanel{Dock=DockStyle.Fill,BackColor=hubBg,Padding=new Padding(8),ColumnCount=1,RowCount=3};
        root.RowStyles.Add(new RowStyle(SizeType.Absolute,42));
        root.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute,160));
        tripleTab.Controls.Add(root);
        root.Controls.Add(new Label{Text="CCTVG AI HUB   •   3 AI W 1",Dock=DockStyle.Fill,ForeColor=hubMint,Font=new Font("Segoe UI",15,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft},0,0);
        tripleOuter = NewHubSplit(); tripleInner = NewHubSplit();
        tripleOuter.Panel1.Controls.Add(BuildHubCard("Gemini",Color.FromArgb(66,133,255)));
        tripleInner.Panel1.Controls.Add(BuildHubCard("Claude",Color.FromArgb(255,137,112)));
        tripleInner.Panel2.Controls.Add(BuildHubCard("ChatGPT",hubMint));
        tripleOuter.Panel2.Controls.Add(tripleInner);
        root.Controls.Add(tripleOuter,0,1);
        tripleOuter.SizeChanged+=(_,_)=>SetInitialHubSplit();
        tripleTab.Enter+=(_,_)=>SetInitialHubSplit();
        var composer=new TableLayoutPanel{Dock=DockStyle.Fill,BackColor=hubPanel,Padding=new Padding(7),ColumnCount=1,RowCount=4,Margin=new Padding(0,7,0,0)};
        composer.RowStyles.Add(new RowStyle(SizeType.Absolute,29));
        composer.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        composer.RowStyles.Add(new RowStyle(SizeType.Absolute,37));
        composer.RowStyles.Add(new RowStyle(SizeType.Absolute,22));
        var opts=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,AutoScroll=true,BackColor=hubPanel};
        opts.Controls.Add(new Label{Text="Wspólna wiadomość",ForeColor=Color.White,AutoSize=true,Margin=new Padding(2,5,10,0),Font=new Font("Segoe UI",10,FontStyle.Bold)});
        foreach(var n in TripleProviders){var c=new CheckBox{Text=n,Checked=true,ForeColor=hubMint,AutoSize=true,Margin=new Padding(5,3,7,0)};tripleRecipients.Add(n,c);opts.Controls.Add(c);}
        composer.Controls.Add(opts,0,0);
        tripleMessage=new TextBox{Dock=DockStyle.Fill,Multiline=true,ScrollBars=ScrollBars.Vertical,PlaceholderText="Wpisz wspólne polecenie dla wybranych asystentów…",ForeColor=Color.White,BackColor=hubBg,Font=new Font("Segoe UI",12),MaxLength=50000};
        composer.Controls.Add(tripleMessage,0,1);
        var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft,WrapContents=false,AutoScroll=true};
        tripleSend=HubButton("Wyślij do wybranych",()=>_ = DispatchHub(true),175,hubMint);
        triplePaste=HubButton("Wklej do wybranych",()=>_ = DispatchHub(false),160);
        actions.Controls.Add(tripleSend);actions.Controls.Add(triplePaste);
        actions.Controls.Add(HubButton("Kopiuj tekst",()=>{if(!string.IsNullOrEmpty(tripleMessage.Text))Clipboard.SetText(tripleMessage.Text);},115));
        composer.Controls.Add(actions,0,2);
        tripleSummary=new Label{Dock=DockStyle.Fill,Text="Załączniki dodawaj bezpośrednio w poszczególnych czatach.",ForeColor=Color.FromArgb(174,190,204),AutoEllipsis=true};
        composer.Controls.Add(tripleSummary,0,3);root.Controls.Add(composer,0,2);
    }
    SplitContainer NewHubSplit()=>new(){Dock=DockStyle.Fill,Orientation=Orientation.Vertical,SplitterWidth=7,BackColor=hubBg,Panel1MinSize=0,Panel2MinSize=0};
    void SetInitialHubSplit()
    {
        if(initialSplit||tripleOuter==null||tripleInner==null||tripleOuter.Width<360||tripleInner.Width<200)return;
        tripleOuter.SplitterDistance=(tripleOuter.Width-tripleOuter.SplitterWidth)/3;
        tripleInner.SplitterDistance=(tripleInner.Width-tripleInner.SplitterWidth)/2;
        initialSplit=true;
    }
    Button HubButton(string text,Action action,int width,Color? accent=null)
    {
        var b=new Button{Text=text,Width=width,Height=29,FlatStyle=FlatStyle.Flat,BackColor=accent??hubPanel,ForeColor=accent.HasValue?hubBg:Color.White,Margin=new Padding(2),Cursor=Cursors.Hand};
        b.FlatAppearance.BorderColor=accent??Color.FromArgb(70,86,100);
        b.Click+=(_,_)=>{try{action();}catch(Exception e){MessageBox.Show(e.Message);}};
        return b;
    }
    Control BuildHubCard(string name,Color accent)
    {
        var card=new TableLayoutPanel{Dock=DockStyle.Fill,BackColor=hubPanel,ColumnCount=1,RowCount=4,Padding=new Padding(3),Margin=new Padding(0)};
        card.RowStyles.Add(new RowStyle(SizeType.Absolute,4));card.RowStyles.Add(new RowStyle(SizeType.Absolute,40));card.RowStyles.Add(new RowStyle(SizeType.Percent,100));card.RowStyles.Add(new RowStyle(SizeType.Absolute,26));
        card.Controls.Add(new Panel{Dock=DockStyle.Fill,BackColor=accent,Margin=new Padding(0)},0,0);
        var head=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoScroll=true,WrapContents=false,BackColor=hubPanel};
        head.Controls.Add(new Label{Text=name,AutoSize=true,ForeColor=accent,Font=new Font("Segoe UI",13,FontStyle.Bold),Margin=new Padding(4,5,3,0)});
        head.Controls.Add(HubButton("↻",()=>ReloadHub(name),35));
        head.Controls.Add(HubButton("⛶",()=>AIWorkspace(name),35));
        head.Controls.Add(HubButton("Otwórz",()=>External(aiUrls[Array.IndexOf(aiNames,name)]),70));
        card.Controls.Add(head,0,1);
        var host=new Panel{Dock=DockStyle.Fill,BackColor=hubBg,Margin=new Padding(0)};
        tripleHosts.Add(name,host);card.Controls.Add(host,0,2);
        var status=new Label{Dock=DockStyle.Fill,Text="Oczekiwanie na otwarcie",ForeColor=accent,AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft};
        tripleStatus.Add(name,status);card.Controls.Add(status,0,3);return card;
    }
    void SetHubStatus(string name,string status){if(tripleStatus.TryGetValue(name,out var label)&&!label.IsDisposed)label.Text=status;}
    void ReloadHub(string name){if(dispatching)return;if(aiViews.TryGetValue(name,out var v)&&v.CoreWebView2!=null)v.CoreWebView2.Reload();else EnsureAI(name,tripleHosts[name]);}
    void RefreshAI()
    {
        if(dispatching)return;
        var names=aiDual?new[]{aiLeft!.Text,aiRight!.Text}:aiTabs?.SelectedTab==tripleTab?TripleProviders:new[]{aiTabs?.SelectedTab?.Text??"ChatGPT"};
        foreach(var n in names)if(aiViews.TryGetValue(n,out var v)&&v.CoreWebView2!=null)v.CoreWebView2.Reload();
        else if(tripleHosts.ContainsKey(n)&&aiTabs?.SelectedTab==tripleTab)EnsureAI(n,tripleHosts[n]);
    }
    async Task DispatchHub(bool send)
    {
        if(dispatching||tripleMessage==null)return;
        var text=tripleMessage.Text;
        if(string.IsNullOrWhiteSpace(text)){tripleSummary!.Text="Wpisz wiadomość.";return;}
        var targets=TripleProviders.Where(n=>tripleRecipients[n].Checked).ToArray();
        if(targets.Length==0){tripleSummary!.Text="Wybierz co najmniej jednego asystenta.";return;}
        if(send&&MessageBox.Show(this,"Wyślij tę samą wiadomość do: "+string.Join(", ",targets)+"?","CCTVG AI HUB",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
        dispatching=true;tripleSend!.Enabled=triplePaste!.Enabled=false;tripleMessage.ReadOnly=true;
        foreach(var c in tripleRecipients.Values)c.Enabled=false;
        try{
            var results=await Task.WhenAll(targets.Select(n=>DispatchOne(n,text,send)));
            for(int i=0;i<targets.Length;i++)if(results[i]=="clicked")tripleRecipients[targets[i]].Checked=false;
            tripleSummary!.Text=string.Join(" | ",targets.Select((n,i)=>n+": "+DescribeDispatch(results[i])));
        }finally{
            dispatching=false;tripleSend.Enabled=triplePaste.Enabled=true;tripleMessage.ReadOnly=false;foreach(var c in tripleRecipients.Values)c.Enabled=true;
        }
    }
    static string DescribeDispatch(string r)=>r switch{
        "clicked"=>"kliknięto Wyślij", "filled"=>"wklejono – wyślij ręcznie", "occupied"=>"istnieje szkic – bez zmian", "missing"=>"nie znaleziono pola – wklej ręcznie", "origin"=>"otwórz właściwy czat", "notready"=>"czat nie jest gotowy", "unknown"=>"sprawdź czat przed ponowieniem", _=>"wklej ręcznie"
    };
    async Task<string> DispatchOne(string name,string text,bool send)
    {
        string result="unknown";
        try{
            if(!aiViews.TryGetValue(name,out var view)||view.CoreWebView2==null){result="notready";return result;}
            var uri=view.Source;
            var expected=new Uri(aiUrls[Array.IndexOf(aiNames,name)]);
            if(uri==null||uri.Scheme!="https"||!string.Equals(uri.Host,expected.Host,StringComparison.OrdinalIgnoreCase)){result="origin";return result;}
            var script=BuildDispatchScript(name,text,send);
            var raw=await view.CoreWebView2.ExecuteScriptAsync(script).WaitAsync(TimeSpan.FromSeconds(15));
            result=JsonSerializer.Deserialize<string>(raw)??"unknown";return result;
        }catch{return result;}
        finally{SetHubStatus(name,DescribeDispatch(result));}
    }
    // Only explicit user actions; no credential reads, chat-history scraping or background retries.
    internal static string BuildDispatchScript(string name,string text,bool send)
    {
        string host=name switch{"Gemini"=>"gemini.google.com","Claude"=>"claude.ai","ChatGPT"=>"chatgpt.com",_=>""};
        string[] fields=name switch{
            "ChatGPT"=>new[]{"#prompt-textarea[contenteditable=true]","#prompt-textarea"},
            "Claude"=>new[]{"div.ProseMirror[contenteditable=true]","[contenteditable=true][data-placeholder]"},
            "Gemini"=>new[]{"rich-textarea .ql-editor[contenteditable=true]","rich-textarea [contenteditable=true]"},
            _=>Array.Empty<string>()};
        string[] buttons=name switch{
            "ChatGPT"=>new[]{"button[data-testid=send-button]","#composer-submit-button[aria-label='Send prompt']","#composer-submit-button[aria-label='Wyślij wiadomość']"},
            "Claude"=>new[]{"button[aria-label='Send message']","button[aria-label='Wyślij wiadomość']"},
            "Gemini"=>new[]{"button.send-button[aria-label='Send message']","button[aria-label='Send message']","button[aria-label='Wyślij wiadomość']"},
            _=>Array.Empty<string>()};
        var args=JsonSerializer.Serialize(new{host,fields,buttons,text,send});
        return """
        ((a)=>{
          if(location.protocol!=='https:'||location.hostname!==a.host)return 'origin';
          const visible=e=>e&&e.getClientRects().length>0&&!e.closest('[inert],[aria-hidden=true]');
          const unique=(sels)=>{for(const s of sels){const found=[...document.querySelectorAll(s)].filter(visible);if(found.length===1)return found[0];if(found.length>1)return null;}return null;};
          const e=unique(a.fields);if(!e||!(e.isContentEditable||e instanceof HTMLTextAreaElement))return 'missing';
          const value=()=>e instanceof HTMLTextAreaElement?e.value:e.innerText;
          const norm=s=>(s||'').replace(/\r\n/g,'\n').trim();
          if(norm(value()))return 'occupied';
          e.focus();
          if(e instanceof HTMLTextAreaElement){Object.getOwnPropertyDescriptor(HTMLTextAreaElement.prototype,'value').set.call(e,a.text);e.dispatchEvent(new Event('input',{bubbles:true}));}
          else {const sel=getSelection(),range=document.createRange();range.selectNodeContents(e);sel.removeAllRanges();sel.addRange(range);if(!document.execCommand('insertText',false,a.text))return 'unknown';}
          if(norm(value())!==norm(a.text))return 'unknown';
          if(!a.send)return 'filled';
          const b=unique(a.buttons);
          if(!b||b.disabled||b.getAttribute('aria-disabled')==='true'||!b.isConnected)return 'filled';
          if(norm(value())!==norm(a.text))return 'unknown';
          b.click();return 'clicked';
        })(
        """+args+")";
    }
}

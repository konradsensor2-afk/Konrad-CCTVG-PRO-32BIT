import tkinter as tk
from tkinter import ttk, filedialog, simpledialog, messagebox
import os,json,webbrowser,struct
from pathlib import Path
DATA=Path(os.getenv("LOCALAPPDATA",str(Path.home())))/"KonradCCTVG"
DATA.mkdir(parents=True,exist_ok=True)
FILE=DATA/"workspace.json"
try: data=json.loads(FILE.read_text(encoding="utf-8"))
except (OSError,ValueError): data={"apps":[],"firma":[],"subskrypcje":[]}
def save(): FILE.write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding="utf-8")
def launch(p):
    try:
        if p.startswith(("https://","http://")): webbrowser.open(p)
        else: os.startfile(p)
    except OSError as e: messagebox.showerror("Błąd",str(e))
root=tk.Tk()
root.title("KONRAD CCTVG PRO 2.0")
root.geometry("1400x850")
root.state("zoomed")
root.configure(bg="#101610")
style=ttk.Style(); style.theme_use("clam")
style.configure(".",background="#18231c",foreground="#e5f4e7",fieldbackground="#18231c")
style.configure("TButton",padding=12,foreground="#65ff75")
style.configure("Treeview",rowheight=32)
style.configure("Treeview.Heading",foreground="#65ff75")
header=tk.Label(root,text="KONRAD CCTVG PRO  /  BUSINESS & AI WORKSPACE",bg="#101610",fg="#65ff75",font=("Segoe UI",22,"bold"),pady=20)
header.pack(fill="x")
shell=tk.Frame(root,bg="#101610");shell.pack(fill="both",expand=True)
sidebar=tk.Frame(shell,bg="#121d16",width=230);sidebar.pack(side="left",fill="y");sidebar.pack_propagate(False)
tk.Label(sidebar,text="⚙  MANAGER",bg="#121d16",fg="#65ff75",font=("Segoe UI",18,"bold"),pady=24).pack(fill="x")
tabs=ttk.Notebook(shell);tabs.pack(side="left",fill="both",expand=True,padx=12,pady=10)
def tab(name):
    f=ttk.Frame(tabs,padding=20);tabs.add(f,text=name)
    tk.Button(sidebar,text=name,anchor="w",bg="#18271e",fg="#65ff75",activebackground="#304b35",activeforeground="#ffffff",relief="flat",font=("Segoe UI",12),padx=20,pady=14,command=lambda:tabs.select(f)).pack(fill="x",padx=8,pady=3)
    return f
home=tab("Pulpit")
ttk.Label(home,text="WORKSPACE   /   NOWA KARTA",font=("Segoe UI",11)).pack(anchor="w",pady=10)
nav=ttk.Frame(home);nav.pack(fill="x")
address=tk.StringVar(value="https://www.google.com")
def navigate():
    from urllib.parse import quote_plus
    q=address.get().strip()
    if not q.startswith(("https://","http://")):q="https://www.google.com/search?q="+quote_plus(q)
    launch(q)
ttk.Button(nav,text="⌂",command=lambda:launch("https://www.google.com")).pack(side="left")
entry=ttk.Entry(nav,textvariable=address);entry.pack(side="left",fill="x",expand=True,padx=8)
entry.bind("<Return>",lambda e:navigate())
ttk.Button(nav,text="Otwórz",command=navigate).pack(side="left")
center=tk.Frame(home,bg="#101610");center.pack(fill="both",expand=True,pady=16)
tk.Label(center,text="Google",font=("Segoe UI",48,"bold"),bg="#101610",fg="#f1f5f2").pack(pady=(75,20))
search=tk.Entry(center,textvariable=address,font=("Segoe UI",16),bg="#25332a",fg="white",insertbackground="white",relief="flat",width=45)
search.pack(ipady=12,padx=20);search.bind("<Return>",lambda e:navigate())
ttk.Button(center,text="Szukaj w Google",command=navigate).pack(pady=12)
tiles=tk.Frame(center,bg="#101610");tiles.pack(pady=20)
for i,(name,url) in enumerate([("ChatGPT","https://chatgpt.com"),("Claude","https://claude.ai"),("Gemini","https://gemini.google.com"),("Google Drive","https://drive.google.com"),("Gmail","https://mail.google.com"),("GitHub","https://github.com"),("Supabase","https://supabase.com/dashboard"),("Google","https://google.com")]):
    tk.Button(tiles,text=name,width=15,height=3,bg="#1b2b20",fg="#65ff75",activebackground="#304b35",relief="flat",font=("Segoe UI",11,"bold"),command=lambda u=url:launch(u)).grid(row=i//4,column=i%4,padx=6,pady=6)
ttk.Label(center,text="Strony otwierają się w domyślnej przeglądarce").pack(pady=8)
def records(title,key,cols):
    f=tab(title); tree=ttk.Treeview(f,columns=cols,show="headings",selectmode="browse")
    for c in cols: tree.heading(c,text=c);tree.column(c,width=170)
    tree.pack(fill="both",expand=True)
    def refresh():
        tree.delete(*tree.get_children())
        for i,row in enumerate(data[key]): tree.insert("", "end",iid=str(i),values=row)
    def add():
        row=[]
        for c in cols:
            v=simpledialog.askstring(title,c,parent=root)
            if v is None:return
            row.append(v)
        data[key].append(row);save();refresh()
    def remove():
        s=tree.selection()
        if s and messagebox.askyesno("Usuń","Usunąć wpis?"):data[key].pop(int(s[0]));save();refresh()
    bar=ttk.Frame(f);bar.pack(fill="x",pady=8)
    ttk.Button(bar,text="Dodaj",command=add).pack(side="left")
    ttk.Button(bar,text="Usuń",command=remove).pack(side="left")
    refresh();return tree
apps=tab("Moje programy")
tree=ttk.Treeview(apps,columns=("name","path"),show="headings")
tree.heading("name",text="Nazwa");tree.heading("path",text="Ścieżka / URL");tree.pack(fill="both",expand=True)
def refresh_apps():
    tree.delete(*tree.get_children())
    for i,row in enumerate(data["apps"]):tree.insert("","end",iid=str(i),values=row)
def add_app(url=False):
    p=simpledialog.askstring("Adres","URL HTTPS") if url else filedialog.askopenfilename()
    if not p:return
    if url and not p.startswith("https://"):messagebox.showerror("Błąd","Wymagany HTTPS");return
    n=simpledialog.askstring("Program","Nazwa",initialvalue=Path(p).stem)
    if n:data["apps"].append([n,p]);save();refresh_apps()
def open_app():
    s=tree.selection()
    if s:launch(data["apps"][int(s[0])][1])
def del_app():
    s=tree.selection()
    if s:data["apps"].pop(int(s[0]));save();refresh_apps()
for label,fn in [("Podłącz program EXE",add_app),("Dodaj stronę / chmurę",lambda:add_app(True)),("Uruchom",open_app),("Usuń skrót",del_app)]:
    ttk.Button(apps,text=label,command=fn).pack(side="left",pady=8)
tree.bind("<Double-1>",lambda e:open_app());refresh_apps()
records("Moja firma","firma",("Klient","Zlecenie","Przychód PLN","Koszt PLN","Status"))
records("Subskrypcje","subskrypcje",("Usługa","Koszt PLN","Termin płatności","Status"))
settings=tab("Ustawienia")
ttk.Label(settings,text="Dane lokalne: "+str(DATA)).pack(anchor="w")
ttk.Label(settings,text="Architektura: "+str(struct.calcsize("P")*8)+" bit").pack(anchor="w")
ttk.Button(settings,text="Otwórz folder danych",command=lambda:launch(str(DATA))).pack(anchor="w")
ttk.Label(settings,text="Usługi internetowe korzystają z sesji domyślnej przeglądarki.").pack(anchor="w")
ttk.Button(sidebar,text="+ Podłącz mój program",command=lambda:(tabs.select(apps),add_app())).pack(fill="x",padx=8,pady=15)
tk.Label(root,text="KONRAD CCTVG MANAGER  •  2.1  •  Windows x86",bg="#101610",fg="#65ff75",anchor="w",padx=15,pady=8).pack(fill="x")
root.mainloop()

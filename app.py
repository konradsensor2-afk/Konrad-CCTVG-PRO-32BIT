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
root.geometry("1200x760")
root.configure(bg="#101610")
style=ttk.Style(); style.theme_use("clam")
style.configure(".",background="#18231c",foreground="#e5f4e7",fieldbackground="#18231c")
style.configure("TButton",padding=12,foreground="#65ff75")
style.configure("Treeview",rowheight=32)
style.configure("Treeview.Heading",foreground="#65ff75")
header=tk.Label(root,text="KONRAD CCTVG PRO  /  BUSINESS & AI WORKSPACE",bg="#101610",fg="#65ff75",font=("Segoe UI",22,"bold"),pady=20)
header.pack(fill="x")
tabs=ttk.Notebook(root);tabs.pack(fill="both",expand=True,padx=20,pady=10)
def tab(name):
    f=ttk.Frame(tabs,padding=20);tabs.add(f,text=name);return f
home=tab("Pulpit")
ttk.Label(home,text="Twoje centrum dowodzenia",font=("Segoe UI",20)).pack(anchor="w",pady=10)
for name,url in [("ChatGPT","https://chatgpt.com"),("Claude","https://claude.ai"),("Gemini","https://gemini.google.com"),("Google Drive","https://drive.google.com"),("Gmail / konto Google","https://accounts.google.com"),("GitHub","https://github.com"),("Supabase","https://supabase.com/dashboard")]:
    ttk.Button(home,text=name,command=lambda u=url:launch(u)).pack(fill="x",pady=3)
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
root.mainloop()

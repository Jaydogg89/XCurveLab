using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Linq;

[assembly: System.Reflection.AssemblyTitle("XCurveLab")]
[assembly: System.Reflection.AssemblyProduct("XCurveLab")]
[assembly: System.Reflection.AssemblyVersion("0.9.2.0")]

[StructLayout(LayoutKind.Sequential)]
struct Pad {public ushort buttons;public byte lt,rt;public short x,y,u,v;}
[StructLayout(LayoutKind.Sequential)]
struct State {public uint packet;public Pad pad;}
sealed class Tween:IDisposable{
 readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer{Interval=15};
 readonly Stopwatch clock=new Stopwatch();
 Action<double> frame;int duration;
 public Tween(){timer.Tick+=delegate{Advance(clock.Elapsed.TotalMilliseconds/duration);};}
 public void Start(int ms,Action<double> draw){
 timer.Stop();frame=draw;duration=ms;clock.Restart();timer.Start();}
 public void Advance(double t){
 if(frame==null)return;
 if(t>=1){var finish=frame;Stop();finish(1);return;}
 frame(t*t*(3-2*t));}
 public void Stop(){timer.Stop();clock.Stop();frame=null;}
 public void Dispose(){Stop();timer.Dispose();}
 public static Color Mix(Color a,Color b,double t){
 if(t<=0)return a;if(t>=1)return b;
 return Color.FromArgb((int)Math.Round(a.R+(b.R-a.R)*t),(int)Math.Round(a.G+(b.G-a.G)*t),(int)Math.Round(a.B+(b.B-a.B)*t));}
}
static class Theme{public static Font micro=new Font("Bahnschrift",8.5f);
 public static Color bg,rail,card,field,mint,amber,logo,selected,grid,muted;
 public static int index;
 public static readonly string[] names={"Glacier","Volt","Ember"};
 static readonly string[] codes={
 "071322 0A1C30 10263D 1C3853 51CEFF 9CA8FF B5E6FF 154667 294864 9CB8D0",
 "101210 181B18 20241F 30362D C0F95B 68E4C7 F5F7E8 39492A 40493C B3C3A9",
 "191315 23191C 302125 432E31 FF9360 FFD071 FFD071 583429 594045 D9BFB5"};
 public static Color[] Colors(int n){return codes[n].Split(' ').Select(c=>ColorTranslator.FromHtml("#"+c)).ToArray();}
 static string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"XCurveLab","theme.txt");
 static Theme(){int n=-1;try{n=Array.IndexOf(names,File.ReadAllText(file).Trim());}catch{}Set(n<0?2:n);}
 static readonly Tween transition=new Tween();static Color[] palette;
  public static void Finish(){transition.Advance(1);}
 public static void TestMotion(Form f){
 int home=index,n=(index+1)%3;var first=bg;
 Change(f,n,false);transition.Advance(.5);var mid=bg;
 if(mid==first||mid==Colors(n)[0]||f.BackColor!=mid)throw new Exception("theme blend");
 Change(f,home,false);if(bg!=mid)throw new Exception("theme jump");
 Finish();if(bg!=first||f.BackColor!=first)throw new Exception("theme end");}
 static void Set(int n){index=n;Apply(Colors(n));}
 static void Apply(Color[] c){palette=c;bg=c[0];rail=c[1];card=c[2];field=c[3];mint=c[4];amber=c[5];logo=c[6];selected=c[7];grid=c[8];muted=c[9];}
 static void PaintTree(Control c,Color[] old,Color[] next){
 int k=Array.IndexOf(old,c.BackColor);if(k>=0&&k!=6)c.BackColor=next[k];
 k=Array.IndexOf(old,c.ForeColor);if(k>=0&&k!=6)c.ForeColor=next[k];
 foreach(Control child in c.Controls)PaintTree(child,old,next);
 c.Invalidate();}
 public static void Change(Form f,int n,bool save){
  if(n==index)return;
 var from=palette;var target=Colors(n);index=n;
 transition.Start(260,delegate(double t){
 if(f.IsDisposed||f.Disposing){transition.Stop();return;}
 var old=palette;var next=new Color[target.Length];
 for(int i=0;i<next.Length;i++)next[i]=Tween.Mix(from[i],target[i],t);
 Apply(next);PaintTree(f,old,next);});
 if(save)try{Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllText(file,names[n]);}catch(Exception e){MessageBox.Show(e.Message);}
 }
 public static Font bold=new Font("Bahnschrift",10,FontStyle.Bold),small=new Font("Bahnschrift",9);
 public static void Style(Control c){
 if(c is ComboBox||c is NumericUpDown){c.BackColor=field;c.ForeColor=Color.White;}
 if(c is ComboBox)((ComboBox)c).FlatStyle=FlatStyle.Flat;
 if(c is NumericUpDown){var n=(NumericUpDown)c;n.TextAlign=HorizontalAlignment.Center;n.BorderStyle=BorderStyle.FixedSingle;}
 if(c is Button)c.Cursor=Cursors.Hand;
 if(c is CheckBox)c.Cursor=Cursors.Hand;
 foreach(Control q in c.Controls)Style(q);}
}
class Swatch:Button{
 public int number;Color accent;bool hover;
 public Swatch(int n){number=n;accent=Theme.Colors(n)[4];AccessibleName=Theme.names[n];FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;DoubleBuffered=true;}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.Clear(Theme.rail);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var fill=new SolidBrush(accent))g.FillEllipse(fill,10,10,18,18);
 if(Theme.index==number||hover||Focused&&ShowFocusCues)using(var p=new Pen(Theme.index==number?accent:Theme.muted,Theme.index==number?2:1))g.DrawEllipse(p,5,5,28,28);
 }}
class KeyButton:Button{
 public int kind;public bool selected;bool hover,down;
 public KeyButton(){DoubleBuffered=true;Font=Theme.bold;}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=down=false;Invalidate();}
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);down=true;Invalidate();}
 protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);down=false;Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 g.Clear(BackColor==Theme.card?Theme.card:Parent.BackColor);
 Color bg=kind==1?(selected?Theme.selected:Parent.BackColor):kind==2&&Enabled?(selected?Theme.amber:Theme.mint):Theme.field;
 Color fg=!Enabled?Theme.muted:kind==1&&selected?Theme.mint:kind==2?Theme.bg:Color.WhiteSmoke;
 if(Enabled&&hover)bg=down?ControlPaint.Dark(bg,.05f):ControlPaint.Light(bg,.12f);
 using(var path=new System.Drawing.Drawing2D.GraphicsPath())using(var b=new SolidBrush(bg)){
 int r=12;path.AddArc(0,0,r,r,180,90);path.AddArc(Width-r-1,0,r,r,270,90);path.AddArc(Width-r-1,Height-r-1,r,r,0,90);path.AddArc(0,Height-r-1,r,r,90,90);path.CloseFigure();g.FillPath(b,path);}
 if(kind==1&&selected)using(var line=new SolidBrush(Theme.mint))g.FillRectangle(line,4,11,3,Height-22);
  if(kind==1){
 
 using(var p=new Pen(fg,1.7f)){
 if(Text==Lang.Get(43)){g.DrawArc(p,20,14,18,18,190,160);g.DrawLine(p,29,23,35,17);g.DrawLine(p,20,29,38,29);}
 else{g.DrawEllipse(p,19,13,19,19);g.DrawEllipse(p,Text==Lang.Get(44)?22:27,18,8,8);}}
 TextRenderer.DrawText(g,Text,Font,new Rectangle(49,0,Width-52,Height),fg,TextFormatFlags.Left|TextFormatFlags.VerticalCenter);}
 else TextRenderer.DrawText(g,Text,Font,ClientRectangle,fg,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);
 if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,new Rectangle(4,4,Width-8,Height-8));}
}
class Brand:Control{
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.ScaleTransform(Width/100f,Height/100f);
 using(Pen p=new Pen(Theme.mint,13))using(Pen w=new Pen(Theme.logo,13)){
 p.StartCap=p.EndCap=w.StartCap=w.EndCap=System.Drawing.Drawing2D.LineCap.Round;
 g.DrawBezier(w,12,17,46,17,54,83,88,83);g.DrawBezier(p,12,83,46,83,54,17,88,17);}}
}
static class Art{ public static void Card(Graphics g,int x,int y,int w,int h,Color color){
 using(var path=new System.Drawing.Drawing2D.GraphicsPath())using(var b=new SolidBrush(color)){
 int r=30;path.AddArc(x,y,r,r,180,90);path.AddArc(x+w-r,y,r,r,270,90);path.AddArc(x+w-r,y+h-r,r,r,0,90);path.AddArc(x,y+h-r,r,r,90,90);path.CloseFigure();g.FillPath(b,path);}}
 public static void Cards(Graphics g){g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 for(int i=0;i<2;i++)Card(g,22+436*i,4,420,511,Theme.card);}
} class Deck:Panel{
 public Deck(){DoubleBuffered=true;}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);Art.Cards(e.Graphics);}
}
class Selector:ComboBox{
 public Selector(){DrawMode=DrawMode.OwnerDrawFixed;ItemHeight=25;FlatStyle=FlatStyle.Flat;SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint,true);Cursor=Cursors.Hand;}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 g.Clear(Parent is Stick?Theme.card:Theme.rail);
 Art.Card(g,0,0,Width-1,Height-1,Focused?Theme.selected:Theme.field);
 TextRenderer.DrawText(g,Text,Font,new Rectangle(9,0,Width-36,Height),Enabled?Color.WhiteSmoke:Theme.muted,TextFormatFlags.Left|TextFormatFlags.VerticalCenter);
 int x=Width-17,y=Height/2;
 using(var p=new Pen(Focused?Theme.mint:Theme.muted,1.8f))g.DrawLines(p,new[]{new Point(x-5,y-2),new Point(x,y+3),new Point(x+5,y-2)});}
 protected override void OnDrawItem(DrawItemEventArgs e){if(e.Index<0)return;
 using(var b=new SolidBrush((e.State&DrawItemState.Selected)!=0?Theme.selected:Theme.field))e.Graphics.FillRectangle(b,e.Bounds);
 var r=e.Bounds;r.X+=7;TextRenderer.DrawText(e.Graphics,Items[e.Index].ToString(),Font,r,Color.WhiteSmoke,TextFormatFlags.Left|TextFormatFlags.VerticalCenter);}
 protected override void OnSelectedIndexChanged(EventArgs e){base.OnSelectedIndexChanged(e);Invalidate();}
 protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}
 protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}
}
class Toggle:CheckBox{
 bool hover;
 public Toggle(){AutoSize=false;DoubleBuffered=true;Cursor=Cursors.Hand;SetStyle(ControlStyles.UserPaint|ControlStyles.ResizeRedraw,true);}
  readonly Tween slide=new Tween();double position;
 protected override void OnCheckedChanged(EventArgs e){
 double start=position,end=Checked?1:0;
 slide.Stop();
 if(!IsHandleCreated||!Visible||start==end)position=end;
 else slide.Start(165,delegate(double t){position=start+(end-start)*t;Invalidate();});
 base.OnCheckedChanged(e);Invalidate();}
 protected override void Dispose(bool disposing){if(disposing)slide.Dispose();base.Dispose(disposing);}
 public static void TestMotion(Form form){
 using(var b=new Toggle()){
 form.Controls.Add(b);b.BringToFront();b.Checked=true;b.slide.Advance(.5);
 if(!b.Checked||Math.Abs(b.position-.5)>.001)throw new Exception("midpoint");
 b.Checked=false;b.slide.Advance(.5);if(Math.Abs(b.position-.25)>.001)throw new Exception("reverse");
 b.slide.Advance(1);if(b.position!=0||b.Checked)throw new Exception("end");}}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.Clear(Theme.card);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 int y=(Height-18)/2;
 Color track=Tween.Mix(Theme.grid,Theme.mint,position);
 if(hover&&Enabled)track=ControlPaint.Light(track,.16f);
 using(var p=new Pen(track,18)){
 p.StartCap=p.EndCap=System.Drawing.Drawing2D.LineCap.Round;g.DrawLine(p,11,y+9,27,y+9);}
 using(var b=new SolidBrush(Tween.Mix(Color.WhiteSmoke,Theme.bg,position)))g.FillEllipse(b,(float)(4+16*position),y+2,14,14);
 TextRenderer.DrawText(g,Text,Font,new Rectangle(42,0,Width-42,Height),Tween.Mix(Color.WhiteSmoke,Theme.mint,position),TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.NoPrefix);
 if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,new Rectangle(0,0,Width-1,Height-1),Theme.mint,Theme.card);}
}
class ActionTile:Button{
 public string command;bool hover;
 public ActionTile(string cmd){command=cmd;FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;DoubleBuffered=true;Cursor=Cursors.Hand;AccessibleName=cmd;}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 bool language=command=="EN"||command=="RU",chosen=language&&(Lang.ru==(command=="RU"));
 bool win=command=="Close"||command=="Minimize";
 var bg=win?Theme.rail:Theme.field;
 if(hover||Focused&&ShowFocusCues)bg=command=="Close"?Color.FromArgb(194,54,64):Theme.selected;
 if(chosen)bg=Theme.mint;
 g.Clear(Parent.BackColor);
 if(language){Art.Card(g,0,0,Width-1,Height-1,bg);TextRenderer.DrawText(g,Text,Theme.bold,ClientRectangle,chosen?Theme.bg:Color.WhiteSmoke,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);return;}
 using(var b=new SolidBrush(bg))g.FillRectangle(b,ClientRectangle);
 int x=Width/2,y=Height/2;
 using(var p=new Pen(win?Color.WhiteSmoke:Enabled?Theme.mint:Theme.muted,win?1.5f:2f)){
 if(command=="Close"){g.DrawLine(p,x-5,y-5,x+5,y+5);g.DrawLine(p,x-5,y+5,x+5,y-5);}
 else{g.DrawLine(p,x-5,y,x+5,y);if(command=="+")g.DrawLine(p,x,y-5,x,y+5);}}}
}
class Stepper:Panel{
 readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
 public Stepper(NumericUpDown n){
 var parent=n.Parent;SetBounds(n.Left,n.Top-3,n.Width,30);BackColor=Theme.field;parent.Controls.Add(this);
 var clip=new Panel{BackColor=Theme.field};clip.SetBounds(27,4,Width-54,23);Controls.Add(clip);
 clip.Controls.Add(n);n.BorderStyle=BorderStyle.None;n.SetBounds(0,1,clip.Width+SystemInformation.VerticalScrollBarWidth,22);
 ActionTile held=null;bool repeated=false;
 Action<ActionTile> step=b=>{if(b.command=="+")n.UpButton();else n.DownButton();};
 timer.Tick+=delegate{if(held==null||!held.Capture){timer.Stop();return;}repeated=true;timer.Interval=65;step(held);};
 foreach(string cmd in new[]{"-","+"}){
 var button=new ActionTile(cmd);button.TabStop=false;button.SetBounds(cmd=="-"?0:Width-27,0,27,30);Controls.Add(button);
 button.MouseDown+=delegate(object o,MouseEventArgs e){if(e.Button!=MouseButtons.Left)return;held=button;repeated=false;timer.Interval=400;timer.Start();};
 button.Click+=delegate{if(!repeated)step(button);};
 button.MouseUp+=delegate{timer.Stop();held=null;repeated=false;};}
 BringToFront();}
 protected override void Dispose(bool disposing){if(disposing)timer.Dispose();base.Dispose(disposing);}
 public static void Wrap(Control root){
 foreach(Control c in root.Controls.Cast<Control>().ToArray()){if(c is NumericUpDown)new Stepper((NumericUpDown)c);else Wrap(c);}}
}
class WindowBar:Panel{
 [DllImport("user32.dll")]static extern bool ReleaseCapture();
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr hwnd,int msg,IntPtr w,IntPtr l);
 public WindowBar(Form f){
 DoubleBuffered=true;SetBounds(0,0,f.ClientSize.Width,34);BackColor=Theme.rail;
 var close=new ActionTile("Close");var minimize=new ActionTile("Minimize");
 close.SetBounds(Width-46,0,46,33);minimize.SetBounds(Width-92,0,46,33);Controls.Add(close);Controls.Add(minimize);
 close.Click+=delegate{f.Close();};minimize.Click+=delegate{f.WindowState=FormWindowState.Minimized;};
 MouseDown+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left){ReleaseCapture();var pt=Cursor.Position;SendMessage(f.Handle,0xA1,(IntPtr)2,(IntPtr)((pt.Y<<16)|(pt.X&65535)));}};}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);
 TextRenderer.DrawText(e.Graphics,"XCurveLab   /   0.9.2",Theme.small,new Rectangle(19,0,220,33),Theme.muted,TextFormatFlags.Left|TextFormatFlags.VerticalCenter);
 using(var p=new Pen(Theme.grid))e.Graphics.DrawLine(p,0,33,Width,33);}
}
static class Lang{
 public static bool ru;
 static string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"XCurveLab","language.txt");
 static Lang(){try{ru=File.ReadAllText(path).Trim()=="ru";}catch{}}
 static string[] english={" — check the driver and available slots.","Run GetClient.cmd in the application folder.","Client error","Virtual controller error","Double-click to add • Right-click to remove","Points  ","Point {0}   •   {1:0.0}%  →  {2:0.0}%","Response  /  travel %","Input","Test","Radial","Per axis","X axis","Y axis","Linear","Soft start","Quick","Inner zone %","Max input %","Anti-deadzone %","Center X","Center Y","Invert X","Invert Y","Recenter","Reset stick","Input       X ","No signal","Output    X ","LT    Left trigger","RT    Right trigger","Dead zone %","Max input %","Linear","Soft start","Quick","Find","Select XInput mode and try again.","Save","Enable game mode","Searching…","Check the settings file.","Drag points in either direction. Hold the mouse button away from a point to preview.\nSelect the virtual controller in your game and keep XCurveLab running.","Triggers","Left stick","Right stick","No signal. Select XInput mode and click Find.","Game mode","Preview"," polls/s","Disconnect","Enable game mode","Smooth"},russian={" — проверьте драйвер и свободный слот.","Запустите GetClient.cmd в папке программы.","Ошибка клиента","Ошибка Xbox 360","Дважды — добавить • ПКМ — удалить","Точек  ","Точка {0}   •   {1:0.0}%  →  {2:0.0}%","Чувствительность  /  ход в %","Вход","Тест","Радиальный","По осям","Ось X","Ось Y","Линейная","Плавный старт","Быстрая","Внутренняя %","Максимум %","Антизона %","Центр X","Центр Y","Инверсия X","Инверсия Y","По центру","Сбросить весь стик","Вход       X ","Нет сигнала","Выход    X ","LT    Левый триггер","RT    Правый триггер","Мёртвая зона %","Максимум %","Линейная","Плавный старт","Быстрая","Найти","Выберите режим XInput и повторите поиск.","Сохранить","Включить для игры","Поиск…","Проверьте файл настроек.","Тяните точки по X и Y. Зажмите мышь вне точек для проверки кривой.\nДля игры выберите виртуальный контроллер. Оставьте XCurveLab открытым.","Триггеры","Левый стик","Правый стик","Нет сигнала. Выберите XInput и нажмите «Найти».","Игра","Просмотр"," опросов/с","Отключить","Включить для игры","Сгладить"};
 public static string Get(int i){return (ru?russian:english)[i];}
 static string ConvertText(string s){int i=Array.IndexOf(ru?english:russian,s);return i<0?s:Get(i);}
 static void Apply(Control p){
 foreach(Control c in p.Controls){
 if(c is Label||c is Button||c is CheckBox)c.Text=ConvertText(c.Text);
 ComboBox b=c as ComboBox;if(b!=null&&b.Tag as string=="local"){int idx=b.SelectedIndex;for(int i=0;i<b.Items.Count;i++)b.Items[i]=ConvertText(b.Items[i].ToString());b.SelectedIndex=idx;}
 Apply(c);}
 p.Invalidate();}
 public static void Change(Form f,bool useRussian,bool save){
 ru=useRussian;Apply(f);
 if(save)try{Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,ru?"ru":"en");}catch(Exception ex){MessageBox.Show(ex.Message);}}
}
class Bridge:IDisposable{
 const string lib="ViGEmClient.dll";
 [DllImport(lib)] static extern IntPtr vigem_alloc();
 [DllImport(lib)] static extern uint vigem_connect(IntPtr c);
 [DllImport(lib)] static extern IntPtr vigem_target_x360_alloc();
 [DllImport(lib)] static extern uint vigem_target_add(IntPtr c,IntPtr t);
 [DllImport(lib)] static extern uint vigem_target_x360_update(IntPtr c,IntPtr t,Pad p);
 [DllImport(lib)] static extern uint vigem_target_remove(IntPtr c,IntPtr t);
 [DllImport(lib)] static extern void vigem_target_free(IntPtr t);
 [DllImport(lib)] static extern void vigem_disconnect(IntPtr c);
 [DllImport(lib)] static extern void vigem_free(IntPtr c);
 IntPtr c,t;bool connected,added;
 static void Check(uint r){if(r!=0x20000000)throw new Exception("ViGEm 0x"+r.ToString("X")+Lang.Get(0));}
 public void Open(){
 if(!File.Exists(Path.Combine(Application.StartupPath,lib)))throw new Exception(Lang.Get(1));
 c=vigem_alloc();if(c==IntPtr.Zero)throw new Exception(Lang.Get(2));
 Check(vigem_connect(c));connected=true;t=vigem_target_x360_alloc();if(t==IntPtr.Zero)throw new Exception(Lang.Get(3));
 Check(vigem_target_add(c,t));added=true;}
 public void Send(Pad p){Check(vigem_target_x360_update(c,t,p));}
 public void Dispose(){if(added)vigem_target_remove(c,t);if(t!=IntPtr.Zero)vigem_target_free(t);if(connected)vigem_disconnect(c);if(c!=IntPtr.Zero)vigem_free(c);}
}
class Curve:Control{
  // Heights in thirds of one percent preserve all old quarter points.
 public static int[] Expand(int a,int b,int c){
 int[] old={0,a,b,c,100},p=new int[13];
 for(int i=0;i<12;i++)p[i]=old[i/3]*(3-i%3)+old[i/3+1]*(i%3);
 p[12]=300;return p;}
 public static int[] Decode(int[] data){
 int[] p=data.Length==3?Expand(data[0],data[1],data[2]):new[]{0}.Concat(data).Concat(new[]{300}).ToArray();
 if(p.Length!=13||!p.SequenceEqual(p.OrderBy(v=>v)))throw new FormatException();
 return p;}
 public int[] points=Expand(25,50,75);public int dead,full=100;
 readonly PointF[] linePoints=new PointF[256],areaPoints=new PointF[257];public volatile byte[] map;public Action changed;public int anti;public int raw;int drag=-1,preview=-1;bool second;Color ink{get{return second?Theme.amber:Theme.mint;}}
 CheckBox box=new Toggle();bool smooth;double[] slopes;
 public Curve(Color color){box.SetBounds(263,264,123,22);box.ForeColor=Color.White;box.Font=Theme.micro;box.Text=Lang.Get(52);Controls.Add(box);box.CheckedChanged+=delegate{if(smooth==box.Checked)return;smooth=box.Checked;UpdateNodes();};second=color==Theme.amber;DoubleBuffered=true;Size=new Size(386,300);BackColor=Theme.card;Build();}
 public int[] pos=Uniform();
 static int[] Uniform(){return Enumerable.Range(0,13).Select(i=>i*1000).ToArray();}
 int startX,startY,initialX,initialY;
 public void ResetCurve(int a,int b,int c){pos=Uniform();points=Expand(a,b,c);}
  int Last {get{return pos.Length-1;}}
 public int[] Pack(){int n=Last-1;return new[]{smooth?-6:-5,n}.Concat(points.Skip(1).Take(n)).Concat(pos.Skip(1).Take(n)).ToArray();}
 public void Restore(int[] p){
 smooth=p.Length>=2&&p[0]==-6;box.Checked=smooth;if(p.Length>=2&&(smooth||p[0]==-5)){
 int n=p[1];if(n<0||n>11999||p.Length!=2+n*2)throw new FormatException();
 int[] xx=new int[n+2],yy=new int[n+2];xx[n+1]=12000;yy[n+1]=300;
 Array.Copy(p,2,yy,1,n);Array.Copy(p,2+n,xx,1,n);
 for(int i=1;i<n+2;i++)if(xx[i]<=xx[i-1]||yy[i]<yy[i-1])throw new FormatException();
 pos=xx;points=yy;return;}
 var xs=Uniform();
 if(p.Length==22){Array.Copy(p,11,xs,1,11);p=p.Take(11).ToArray();}
 for(int j=1;j<=12;j++)if(xs[j]<=xs[j-1])throw new FormatException();
 points=Decode(p);pos=xs;}
 public double Value(double fraction,ref int k){
 double x=Math.Max(0,Math.Min(12000,fraction*12000));
 while(k<Last-1&&x>pos[k+1])k++;
  double h=pos[k+1]-pos[k],t=(x-pos[k])/h;
 if(!smooth)return points[k]+(points[k+1]-points[k])*t;
 double delta=points[k+1]-points[k];
 return points[k]+t*t*(3-2*t)*delta+h*t*(1-t)*((1-t)*slopes[k]-t*slopes[k+1]);}
 // Weighted harmonic tangents keep the cubic monotone between knots.
 void Prepare(){
 if(!smooth)return;
 slopes=new double[Last+1];double[] d=new double[Last];
 for(int i=0;i<Last;i++)d[i]=(points[i+1]-points[i])/(double)(pos[i+1]-pos[i]);
 slopes[0]=d[0];slopes[Last]=d[Last-1];
 for(int i=1;i<Last;i++){
 if(d[i-1]==0||d[i]==0)continue;
 double a=pos[i]-pos[i-1],b=pos[i+1]-pos[i];
 slopes[i]=3*(a+b)/((a+2*b)/d[i-1]+(2*a+b)/d[i]);}}
 public static void TestSmooth(){
 using(var c=new Curve(Color.White)){
 c.Restore(new[]{-5,4,20,200,200,260,150,3500,4200,11999});c.Build();var linear=c.map;
 c.box.Checked=true;if(linear.SequenceEqual(c.map))throw new Exception("toggle");
 int k=0;double prev=0;
 for(int i=0;i<=12000;i++){double y=c.Value(i/12000.0,ref k);if(y+1e-8<prev||y>300.000001)throw new Exception("overshoot");prev=y;}
 for(int i=0;i<=c.Last;i++){k=0;if(Math.Abs(c.Value(c.pos[i]/12000.0,ref k)-c.points[i])>1e-7)throw new Exception("knot");}
 var save=c.Pack();c.box.Checked=false;c.Restore(save);c.Build();if(!c.smooth||!c.box.Checked)throw new Exception("persist");
 c.Restore(new[]{-6,0});c.Build();for(int i=0;i<256;i++)if(c.map[i]!=i)throw new Exception("identity");}}
 void MoveNode(int mx,int my){
 int dx=(int)Math.Round((mx-startX)*1200000.0/(328*(full-dead)));
 pos[drag]=Math.Max(pos[drag-1]+1,Math.Min(pos[drag+1]-1,initialX+dx));
 if(anti<100){
 int dy=(int)Math.Round((startY-my)*150.0/(100-anti));
 points[drag]=Math.Max(points[drag-1],Math.Min(points[drag+1],initialY+dy));}
 if(changed!=null)changed();else Build();Invalidate();}
 public static void TestXY(){
 using(var c=new Curve(Color.White)){
 for(int j=1;j<=11;j++){
 c.ResetCurve(25,50,75);c.drag=j;c.startX=c.startY=0;c.initialX=c.pos[j];c.initialY=c.points[j];
 c.MoveNode(12,0);int h=(int)Math.Round(j*255.0/12);
 if(c.map[h]>=h||c.points[j]!=25*j)throw new Exception("horizontal");
 c.MoveNode(-10,-5);if(c.map[h]<=h||c.points[j]<=25*j)throw new Exception("diagonal");
 int[] saved=c.Pack();c.ResetCurve(25,50,75);c.Restore(saved);if(!saved.SequenceEqual(c.Pack()))throw new Exception("restore");
 c.MoveNode(999,999);if(c.pos[j]>=c.pos[j+1]||c.points[j]<c.points[j-1])throw new Exception("limit");
 for(int i=1;i<256;i++)if(c.map[i]<c.map[i-1])throw new Exception("order");}
 }}
 public void Build(){Prepare();
 byte[] m=new byte[256];int k=0;
 for(int i=0;i<256;i++){
 m[i]=(byte)Math.Round(Value((100.0*i/255-dead)/(full-dead),ref k)*255/300);}
 if(anti>0)for(int j=1;j<256;j++)if(j*100>dead*255)m[j]=(byte)Math.Round(anti*2.55+m[j]*(100-anti)/100.0);for(int j=0;j<256;j++)linePoints[j]=areaPoints[j]=new PointF(36+j*328f/255,246-m[j]*200f/255);areaPoints[256]=new PointF(364,246);map=m;Invalidate();}
 int X(int k){return 36+(int)Math.Round(3.28*(dead+(full-dead)*pos[k]/12000.0));}
 int Y(int k){return 246-(int)Math.Round(2*(anti+points[k]*(100-anti)/300.0));}
  int Hit(int x,int y){
 int best=-1,dist=82;
 for(int i=1;i<Last;i++){int dx=X(i)-x,dy=Y(i)-y,d=dx*dx+dy*dy;
 if(d<dist){best=i;dist=d;}}return best;}
 void UpdateNodes(){
 drag=preview=-1;if(changed!=null)changed();else Build();Invalidate();}
 public void RemoveNode(int i){
 if(i<=0||i>=Last)return;
 pos=pos.Where((v,k)=>k!=i).ToArray();points=points.Where((v,k)=>k!=i).ToArray();UpdateNodes();}
 void InsertNode(int mx,int my){
 if(mx<=X(0)||mx>=X(Last)||my<46||my>246)return;
 int x=(int)Math.Round(((mx-36)*100.0/328-dead)*12000/(full-dead));
 int i=Array.BinarySearch(pos,x);if(i>=0)return;i=~i;if(i<=0||i>Last)return;
 int y=anti==100?points[i-1]:(int)Math.Round(((246-my)*150.0-anti*300)/(100-anti));
 y=Math.Max(points[i-1],Math.Min(points[i],y));
 var xx=pos.ToList();var yy=points.ToList();xx.Insert(i,x);yy.Insert(i,y);
 pos=xx.ToArray();points=yy.ToArray();UpdateNodes();}
 protected override void OnMouseDown(MouseEventArgs e){
 int hit=Hit(e.X,e.Y);
 if(e.Button==MouseButtons.Right){if(drag<0)RemoveNode(hit);return;}
 if(e.Button!=MouseButtons.Left)return;
 if(e.Clicks==2){if(hit<0)InsertNode(e.X,e.Y);return;}
 drag=hit;Capture=true;if(drag<0)OnMouseMove(e);else{startX=e.X;startY=e.Y;initialX=pos[drag];initialY=points[drag];Invalidate();}}
 public static void TestEdit(){
 using(var c=new Curve(Color.White)){
 c.OnMouseDown(new MouseEventArgs(MouseButtons.Left,2,50,230,0));
 if(c.Last!=13||c.map[11]<=11)throw new Exception("insert");
 c.OnMouseDown(new MouseEventArgs(MouseButtons.Right,1,c.X(1),c.Y(1),0));
 if(c.Last!=12)throw new Exception("delete");
 while(c.Last>1)c.RemoveNode(1);
 c.RemoveNode(0);c.RemoveNode(1);c.Restore(c.Pack());c.Build();
 for(int i=0;i<256;i++)if(c.map[i]!=i)throw new Exception("empty");
 c.InsertNode(200,100);c.Restore(c.Pack());c.Build();
 if(c.Last!=2||c.map[128]<180)throw new Exception("single");
 c.Restore(Expand(25,50,75).Skip(1).Take(11).Concat(Uniform().Skip(1).Take(11)).ToArray());
 if(c.Last!=12)throw new Exception("legacy");}}
 protected override void OnMouseMove(MouseEventArgs e){if(!Capture)return;
 if(drag>0)MoveNode(e.X,e.Y);
 else preview=Math.Max(0,Math.Min(255,(e.X-36)*255/328));Invalidate();}
 protected override void OnMouseUp(MouseEventArgs e){Capture=false;}
 protected override void OnMouseCaptureChanged(EventArgs e){drag=preview=-1;Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
 Graphics g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 int a=preview<0?raw:preview,b=map[a];g.DrawString(Lang.Get(4),Theme.micro,Brushes.LightGray,36,265);g.DrawString(Lang.Get(5)+(Last-1),Theme.micro,Brushes.LightGray,306,14);
 using(Pen grid=new Pen(Theme.grid))using(Pen pen=new Pen(ink,3))using(Brush fill=new SolidBrush(ink)){
 if(drag>0)g.DrawString(String.Format(Lang.Get(6),drag,dead+(full-dead)*pos[drag]/12000.0,anti+points[drag]*(100-anti)/300.0),Font,fill,34,9);else if(changed!=null&&preview<0)g.DrawString(Lang.Get(7),Font,fill,34,9);else g.DrawString((preview<0?Lang.Get(8):Lang.Get(9))+"   "+a+"    →    "+b+"    ("+Math.Round(b/2.55)+" %)",Font,fill,34,9);
 using(var shade=new SolidBrush(Theme.bg))g.FillRectangle(shade,36,46,328,200);for(int i=0;i<=4;i++){int x=36+82*i,y=246-50*i;g.DrawLine(grid,x,46,x,246);g.DrawLine(grid,36,y,364,y);
 g.DrawString((25*i).ToString(),Theme.micro,Brushes.LightGray,x-8,252);g.DrawString((25*i).ToString(),Theme.micro,Brushes.LightGray,4,y-7);}
 using(var guide=new Pen(Theme.muted,1)){guide.DashStyle=System.Drawing.Drawing2D.DashStyle.Dash;g.DrawLine(guide,36,246,364,46);}
  using(var shade=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(36,46,328,200),Color.FromArgb(65,ink),Color.FromArgb(3,ink),90f)){
 g.FillPolygon(shade,areaPoints);}
 if(changed!=null||smooth){g.DrawLines(pen,linePoints);}else{g.DrawLine(pen,36,246,X(0),246);g.DrawLine(pen,X(Last),46,364,46);
 for(int i=1;i<=Last;i++)g.DrawLine(pen,X(i-1),Y(i-1),X(i),Y(i));}
 using(var rim=new Pen(ink,2))using(var core=new SolidBrush(Theme.card))for(int i=1;i<Last;i++){g.FillEllipse(core,X(i)-5,Y(i)-5,10,10);g.DrawEllipse(rim,X(i)-5,Y(i)-5,10,10);}
 if(drag>0){int dx=X(drag),dy=Y(drag);g.DrawLine(Pens.White,dx,dy,dx,246);g.DrawLine(Pens.White,36,dy,dx,dy);g.FillEllipse(Brushes.White,dx-6,dy-6,12,12);return;}int px=36+a*328/255,py=246-b*200/255;g.DrawLine(Pens.White,px,246,px,py);g.FillEllipse(Brushes.White,px-5,py-5,10,10);
 }}
}
class Stick:Panel{
 class Filter{
 public bool axes,ix,iy;public int cx,cy;
 public int[] x,y;
 public static int[] Table(Curve curve,int dead,int full,int anti){
 var a=new int[32769];int k=0;
 for(int i=1;i<=32768;i++){
 double f=(i*100.0/32768-dead)/(full-dead);
 if(f<=0)continue;
 double v=curve.Value(f,ref k)/3;
 a[i]=(int)Math.Round(32768*(anti+(100-anti)*v/100)/100);}
 return a;}
 static int Shift(int v,int c){return c==0?v:(int)Math.Round((v-c)*32768.0/(32768+(v<c?c:-c)));}
 static short Clip(int n){return (short)Math.Max(-32768,Math.Min(32767,n));}
 public void Apply(ref short a,ref short b){
 int u=Shift(a,cx),v=Shift(b,cy);
 if(axes){u=Math.Sign(u)*x[Math.Abs(u)];v=Math.Sign(v)*y[Math.Abs(v)];}
 else{
 double r=Math.Sqrt((double)u*u+(double)v*v);
 if(r>0){double gain=x[Math.Min(32768,(int)Math.Round(r))]/r;
 u=(int)Math.Round(u*gain);v=(int)Math.Round(v*gain);}}
 a=Clip(ix?-u:u);b=Clip(iy?-v:v);}
 }
 volatile Filter filter;
 long sample;
 // Only the input thread accesses these fields. Each settings update publishes a new Filter.
 Filter previous;short inputA,inputB,outputA,outputB;
 sealed class TableCache{
 int[] key,table;int dead,full,anti;
 public int[] Get(Curve g,int d,int f,int a){
 var next=g.Pack();
 if(table==null||d!=dead||f!=full||a!=anti||!key.SequenceEqual(next)){
 table=Filter.Table(g,d,f,a);key=next;dead=d;full=f;anti=a;}
 return table;}}
 TableCache[] tables={new TableCache(),new TableCache(),new TableCache()};
 public void Process(ref short a,ref short b){
 var current=filter;if(current==previous&&a==inputA&&b==inputB){a=outputA;b=outputB;return;}inputA=a;inputB=b;long data=(ushort)a|((long)(ushort)b<<16);
 current.Apply(ref a,ref b);previous=current;outputA=a;outputB=b;
 Interlocked.Exchange(ref sample,data|((long)(ushort)a<<32)|((long)(ushort)b<<48));}
 Curve[] graphs={new Curve(Theme.mint),new Curve(Theme.mint),new Curve(Theme.amber)};
 ComboBox mode=new Selector(),axis=new Selector();
 NumericUpDown[] num=new NumericUpDown[5];
 CheckBox invX=new Toggle(),invY=new Toggle();
 Button center;
 bool busy=true;int index;long last;bool online;
 T Add<T>(T c,string s,int x,int y,int w,int h)where T:Control{c.Text=s;c.SetBounds(x,y,w,h);Controls.Add(c);return c;}
 Button ButtonAt(string s,int x,int y,int w,Action f){
 var b=Add(new KeyButton(),s,x,y,w,33);b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.BackColor=Color.FromArgb(46,62,82);b.Click+=delegate{f();};return b;}
 int N(int i){return (int)num[i].Value;}
 void RefreshMap(){
 if(busy)return;
 num[0].Maximum=N(1)-1;num[1].Minimum=N(0)+1;
 bool split=mode.SelectedIndex==1;axis.Visible=split;
 index=split?1+axis.SelectedIndex:0;
 for(int i=0;i<3;i++){
 var g=graphs[i];g.Visible=i==index;g.dead=N(0);g.full=N(1);g.anti=N(2);g.Build();}
 var t=tables[split?1:0].Get(graphs[split?1:0],N(0),N(1),N(2));
 filter=new Filter{x=t,y=split?tables[2].Get(graphs[2],N(0),N(1),N(2)):t,axes=split,ix=invX.Checked,iy=invY.Checked,cx=N(3),cy=N(4)};
 Invalidate();}
 void Preset(int a,int b,int c){graphs[index].ResetCurve(a,b,c);RefreshMap();}
 public string Export(){return String.Join(",",new[]{mode.SelectedIndex,invX.Checked?1:0,invY.Checked?1:0}.Concat(num.Select(n=>(int)n.Value)).Concat(graphs.SelectMany(g=>g.Pack())));}
 void LoadData(int[] p){
 if((p.Length!=17&&p.Length!=41&&p.Length!=74&&(p.Length<14||(p[8]!=-5&&p[8]!=-6)))||p.Take(3).Any(k=>k<0||k>1)||p[3]<0||p[4]>100||p[3]>=p[4]||p[5]<0||p[5]>100||p.Skip(6).Take(2).Any(k=>k< -16000||k>16000))throw new FormatException();
 int width=(p.Length-8)/3;
 busy=true;mode.SelectedIndex=p[0];invX.Checked=p[1]>0;invY.Checked=p[2]>0;
 num[0].Maximum=99;num[1].Minimum=1;
 for(int j=0;j<5;j++)num[j].Value=p[3+j];
  int offset=8;bool dynamicSize=p[8]==-5||p[8]==-6;
 for(int j=0;j<3;j++){
 if(dynamicSize){if(offset+2>p.Length||(p[offset]!=-5&&p[offset]!=-6)||p[offset+1]<0||p[offset+1]>11999)throw new FormatException();width=2+2*p[offset+1];}
 graphs[j].Restore(p.Skip(offset).Take(width).ToArray());offset+=width;}
 if(offset!=p.Length)throw new FormatException();
 busy=false;RefreshMap();}
 public Stick(string line){
 DoubleBuffered=true;Size=new Size(900,554);
 mode.Tag=axis.Tag="local";mode.DropDownStyle=axis.DropDownStyle=ComboBoxStyle.DropDownList;
 mode.Items.AddRange(new[]{Lang.Get(10),Lang.Get(11)});axis.Items.AddRange(new[]{Lang.Get(12),Lang.Get(13)});
 Add(mode,"",39,21,210,30);Add(axis,"",262,21,163,30);mode.SelectedIndex=axis.SelectedIndex=0;
 mode.SelectedIndexChanged+=delegate{RefreshMap();};axis.SelectedIndexChanged+=delegate{RefreshMap();};
 foreach(var g in graphs){Add(g,"",39,58,386,287);g.changed=RefreshMap;}
 ButtonAt(Lang.Get(14),39,354,112,delegate{Preset(25,50,75);});
 ButtonAt(Lang.Get(15),158,354,144,delegate{Preset(7,25,56);});
 ButtonAt(Lang.Get(16),309,354,116,delegate{Preset(55,80,94);});
 string[] labels={Lang.Get(17),Lang.Get(18),Lang.Get(19),Lang.Get(20),Lang.Get(21)};
 for(int i=0;i<5;i++){
 int x=i<3?39+132*i:475+131*(i-3);
 Add(new Label(),labels[i],x,402,131,24);
 var n=num[i]=Add(new NumericUpDown(),"0",x,429,120,28);
 n.Minimum=i>=3?-16000:0;n.Maximum=i>=3?16000:100;n.Value=i==1?100:0;
 n.ValueChanged+=delegate{RefreshMap();};}
 Add(invX,Lang.Get(22),39,469,174,30);Add(invY,Lang.Get(23),231,469,180,30);
 invX.CheckedChanged+=delegate{RefreshMap();};invY.CheckedChanged+=delegate{RefreshMap();};
 center=ButtonAt(Lang.Get(24),738,424,122,delegate{if(online){num[3].Value=Math.Max(-16000,Math.Min(16000,(int)(short)last));num[4].Value=Math.Max(-16000,Math.Min(16000,(int)(short)(last>>16)));}});
 center.Enabled=false;
 ButtonAt(Lang.Get(25),475,467,385,delegate{LoadData(new[]{0,0,0,0,100,0,0,0,25,50,75,25,50,75,25,50,75});});
 foreach(Control q in Controls)if(q is Label||q is CheckBox||q is KeyButton)q.BackColor=Theme.card;busy=false;RefreshMap();if(line!=null)LoadData(line.Split(',').Select(int.Parse).ToArray());}
 public void Tick(bool ok){
 long s=ok?Interlocked.Read(ref sample):0;
 if(last==s&&online==ok)return;last=s;online=ok;
 int x=(short)s,y=(short)(s>>16);center.Enabled=ok&&Math.Abs(x)<=16000&&Math.Abs(y)<=16000;
 Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
 base.OnPaint(e);Graphics g=e.Graphics;Art.Cards(g);g.TranslateTransform(46,12);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 int x=(short)last,y=(short)(last>>16),u=(short)(last>>32),v=(short)(last>>48);
 using(var bg=new SolidBrush(Theme.bg))g.FillEllipse(bg,486,25,272,272);
 for(int n=32;n<=128;n+=32)g.DrawEllipse(Pens.SlateGray,622-n,161-n,n*2,n*2);
 g.DrawLine(Pens.SlateGray,494,161,750,161);g.DrawLine(Pens.SlateGray,622,33,622,289);
 using(var pen=new Pen(Theme.amber,2))g.DrawEllipse(pen,614+x/256,153-y/256,16,16);
 using(var output=new SolidBrush(Theme.mint))g.FillEllipse(output,617+u/256,156-v/256,10,10);
 using(var input=new SolidBrush(Theme.amber))g.DrawString(online?Lang.Get(26)+x+"     Y "+y:Lang.Get(27),Font,input,470,305);
 if(online)using(var output=new SolidBrush(Theme.mint))g.DrawString(Lang.Get(28)+u+"     Y "+v,Font,output,470,332);
 }
 public static void Test(){
 var s=new Stick(null);short a=12000,b=0;s.Process(ref a,ref b);var tab=s.filter.x;s.invX.Checked=true;s.Process(ref a,ref b);if(a!=-12000||s.filter.x!=tab)throw new Exception("cached input");s.invX.Checked=false;a=b=0;
 for(int i=-32768;i<=32767;i++){a=(short)i;b=0;s.Process(ref a,ref b);if(a!=i||b!=0)throw new Exception("identity");}
 s.LoadData(new[]{0,0,0,10,80,15,0,0,25,50,75,25,50,75,25,50,75});
 a=2000;b=1000;s.Process(ref a,ref b);if(a!=0||b!=0)throw new Exception("dead");
 a=24000;b=18000;s.Process(ref a,ref b);if(Math.Abs(a-26214)>1||Math.Abs(b-19661)>1)throw new Exception("angle");
 a=3300;b=0;s.Process(ref a,ref b);if(a<4900)throw new Exception("anti");
 s.LoadData(new[]{1,1,0,0,100,0,100,-80,25,50,75,50,80,90,10,20,30});
 a=100;b=-80;s.Process(ref a,ref b);if(a!=0||b!=0)throw new Exception("center");
 a=8200;b=8200;s.Process(ref a,ref b);if(a> -15000||b<3000||b>4000)throw new Exception("axes");
 s.graphs[1].ResetCurve(25,50,75);s.graphs[1].pos[6]=6500;s.RefreshMap();if(s.filter.x[16384]>=16384)throw new Exception("stick X");s.graphs[0].Restore(new[]{-6,1,120,3000});s.RefreshMap();s.graphs[0].RemoveNode(1);s.graphs[2].RemoveNode(2);s.graphs[2].RemoveNode(3);using(var other=new Stick(s.Export()))if(other.Export()!=s.Export())throw new Exception("save");s.Dispose();}
}
class App:Form{
 protected override CreateParams CreateParams{get{var cp=base.CreateParams;cp.Style|=0x20000;return cp;}}
 Label title,device,nav,languageLabel,tip;Panel rail;
 int currentTab;
 Label themeName;ToolTip themeTips=new ToolTip();void Captions(){
 title.Text=Lang.Get(43+currentTab);
 device.Text=Lang.ru?"КОНТРОЛЛЕР":"CONTROLLER";
 nav.Text=Lang.ru?"НАСТРОЙКА":"TUNING";
 languageLabel.Text=Lang.ru?"ЯЗЫК":"LANGUAGE";
 tip.Text=currentTab==0?(Lang.ru?"Перетащите точку или удерживайте кнопку мыши рядом с кривой для проверки.":"Drag a point to adjust it. Hold the mouse away from a point to preview the response."):(Lang.ru?"Для калибровки отпустите стик и нажмите «По центру».":"To calibrate the center, release the stick and select Recenter.");}
 Stick[] sticks=new Stick[2];string stickFile=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"XCurveLab","sticks06.txt");
 Panel[] pages=new Panel[3];Button[] tabs=new Button[3];
 void ShowTab(int n){currentTab=n;Captions();for(int i=0;i<3;i++){pages[i].Visible=i==n;var key=(KeyButton)tabs[i];key.kind=1;key.selected=i==n;key.Invalidate();}}

 [DllImport("xinput1_4.dll")]static extern int XInputGetState(int i,out State s);
 [DllImport("winmm.dll")]static extern int timeBeginPeriod(int n);
 [DllImport("winmm.dll")]static extern int timeEndPeriod(int n);
 Curve[] curves={new Curve(Theme.mint),new Curve(Theme.amber)};
 volatile int slot,values=-1,hz;volatile bool quit,wanted,active;string error;
 Thread reader;Label status;Button play;ComboBox source;
 string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"XCurveLab","curves06.txt");
 T Put<T>(T c,string title,int x,int y,int w,int h) where T:Control{
 c.Text=title;c.SetBounds(x,y,w,h);Controls.Add(c);return c;}
 Button Btn(string s,int x,int y,int w,Action action){Button b=Put(new KeyButton(),s,x,y,w,34);b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.BackColor=Color.FromArgb(46,62,82);b.Click+=delegate{action();};return b;}
 void PanelFor(int i){
 int x=39+i*436;Curve c=curves[i];var heading=Put(new Label(),i==0?Lang.Get(29):Lang.Get(30),x,99,360,30);heading.ForeColor=i==0?Theme.mint:Theme.amber;heading.Font=new Font("Bahnschrift",12,FontStyle.Bold);
 Put(c,"",x,138,386,287);
 Put(new Label(),Lang.Get(31),x,490,186,24);Put(new Label(),Lang.Get(18),x+202,490,183,24);
 NumericUpDown d=Put(new NumericUpDown(),"0",x,519,183,28),f=Put(new NumericUpDown(),"0",x+202,519,183,28);
 d.Maximum=99;f.Minimum=1;d.Value=c.dead;f.Value=c.full;
 EventHandler change=delegate{if(d.Value>=f.Value)return;c.dead=(int)d.Value;c.full=(int)f.Value;d.Maximum=f.Value-1;f.Minimum=d.Value+1;c.Build();};
 change(null,null);d.ValueChanged+=change;f.ValueChanged+=change;
 Btn(Lang.Get(14),x,434,116,delegate{d.Value=0;f.Value=100;c.ResetCurve(25,50,75);c.Build();});
 Btn(Lang.Get(15),x+123,434,137,delegate{c.ResetCurve(7,25,56);c.Build();});
 Btn(Lang.Get(16),x+267,434,119,delegate{c.ResetCurve(55,80,94);c.Build();});}
 bool Save(){try{Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllLines(stickFile,sticks.Select(z=>z.Export()));File.WriteAllLines(file,curves.Select(c=>String.Join(",",new[]{c.dead,c.full}.Concat(c.Pack()))));return true;}catch(Exception ex){MessageBox.Show(ex.Message);return false;}}
 public App(bool test=false){
 Text="XCurveLab 0.9.2";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);Font=new Font("Bahnschrift",10);BackColor=Theme.bg;ForeColor=Color.White;ClientSize=new Size(1110,706);FormBorderStyle=FormBorderStyle.None;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
 DoubleBuffered=true;
 rail=Put(new Panel(),"",0,0,210,672);rail.BackColor=Theme.rail;
 title=Put(new Label(),"",232,16,382,43);title.Font=new Font("Bahnschrift",20,FontStyle.Bold);
 device=Put(new Label(),"",22,89,170,23);nav=Put(new Label(),"",22,227,170,23);languageLabel=Put(new Label(),"",22,571,170,23);
 foreach(var tag in new[]{device,nav,languageLabel}){tag.ForeColor=Theme.muted;tag.Font=new Font("Bahnschrift",9,FontStyle.Bold);}
 tip=Put(new Label(),"",234,625,849,36);tip.Font=Theme.small;tip.ForeColor=Theme.muted;
 Put(new Brand(),"",20,20,37,37);Put(new Label(),"XCurveLab",63,19,140,42).Font=new Font("Bahnschrift",17,FontStyle.Bold);
 source=Put(new Selector(),"",21,114,168,30);source.DropDownStyle=ComboBoxStyle.DropDownList;
 int first=-1;for(int j=0;j<4;j++){source.Items.Add("XInput   /   "+(j+1));State s;if(first<0&&XInputGetState(j,out s)==0)first=j;}
 source.SelectedIndex=slot=Math.Max(0,first);source.SelectedIndexChanged+=delegate{slot=source.SelectedIndex;values=-1;};
 Btn(Lang.Get(36),21,154,168,delegate{if(active||wanted)return;for(int n=0;n<4;n++){State probe;if(XInputGetState(n,out probe)==0){source.SelectedIndex=n;return;}}MessageBox.Show(Lang.Get(37));});var saved=new System.Windows.Forms.Timer{Interval=1500};Button saveButton=null;saveButton=Btn(Lang.Get(38),721,21,116,delegate{if(Save()){saveButton.Text=Lang.ru?"Сохранено":"Saved";saved.Stop();saved.Start();}});saved.Tick+=delegate{saved.Stop();saveButton.Text=Lang.Get(38);};play=Btn(Lang.Get(39),849,21,238,delegate{if(!wanted&&values<0)return;wanted=!wanted;source.Enabled=!wanted&&!active;});
 status=Put(new Label(),Lang.Get(40),235,61,478,28);
 try{string src=new[]{file,file.Replace("06.txt","05.txt"),file.Replace("06.txt","04.txt"),file.Replace("06.txt","03.txt")}.FirstOrDefault(File.Exists)??Path.Combine(Path.GetDirectoryName(file),"curves.txt");if(File.Exists(src)){var lines=File.ReadAllLines(src);for(int i=0;i<2;i++){int[] p=lines[i].Split(',').Select(int.Parse).ToArray();if(p[0]>=0&&p[0]<p[1]&&p[1]<=100){Curve c=curves[i];c.dead=p[0];c.full=p[1];c.Restore(p.Skip(2).ToArray());c.Build();}}}}catch{MessageBox.Show(Lang.Get(41));}
 bool installed;
 using(var service=Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\HidHide"))installed=service!=null;
 var hide=Put(new CheckBox(),"HidHide",21,422,174,30);
 hide.Checked=hideRequested=installed;
 hide.CheckedChanged+=delegate{hideRequested=hide.Checked;};
 var restore=Btn("Restore",21,458,168,delegate{
    if(wanted||active)return;
    try{HideSession.Local().Recover();MessageBox.Show(Lang.ru?"Нет незавершённых изменений XCurveLab.":"No pending XCurveLab changes.","HidHide");}
    catch(Exception e){MessageBox.Show(e.Message,"HidHide");}
 });
 var prior=Controls.Cast<Control>().ToArray();PanelFor(0);PanelFor(1);var triggers=Controls.Cast<Control>().Except(prior).ToArray();

 

 
 string[] data=new string[0];try{string src=new[]{stickFile,stickFile.Replace("06.txt","05.txt"),stickFile.Replace("06.txt","04.txt"),stickFile.Replace("06.txt","03.txt")}.FirstOrDefault(File.Exists)??Path.Combine(Path.GetDirectoryName(stickFile),"sticks.txt");if(File.Exists(src))data=File.ReadAllLines(src);}catch{}
 for(int i=0;i<3;i++){
 int n=i;tabs[i]=Btn(new[]{Lang.Get(43),Lang.Get(44),Lang.Get(45)}[i],14,255+54*i,182,delegate{ShowTab(n);});
 tabs[i].Height=46;if(i==0)pages[i]=new Deck();else{
 try{sticks[i-1]=new Stick(data.Length>=i?data[i-1]:null);}catch{sticks[i-1]=new Stick(null);}
 pages[i]=sticks[i-1];}
 Put(pages[i],"",210,93,900,525);}
 foreach(var q in triggers){q.Top-=80;pages[0].Controls.Add(q);if(q is Label||q is KeyButton)q.BackColor=Theme.card;}
 foreach(var q in Controls.Cast<Control>().Where(c=>c!=rail&&c.Left<210).ToArray())rail.Controls.Add(q);
 themeName=new Label{Text=Theme.names[Theme.index],Font=Theme.small,ForeColor=Theme.muted,TextAlign=ContentAlignment.MiddleRight};themeName.SetBounds(127,509,71,38);rail.Controls.Add(themeName);
 for(int j=0;j<3;j++){var dot=new Swatch(j);dot.SetBounds(14+37*j,509,38,38);rail.Controls.Add(dot);themeTips.SetToolTip(dot,Theme.names[j]);
 dot.Click+=delegate{Theme.Change(this,dot.number,!test);themeName.Text=Theme.names[dot.number];};}
 foreach(string code in new[]{"EN","RU"}){
 var choice=new ActionTile(code){Text=code=="EN"?"English":"Русский"};
 choice.SetBounds(code=="EN"?20:108,598,84,33);rail.Controls.Add(choice);
 choice.Click+=delegate{Lang.Change(this,choice.command=="RU",!test);Captions();rail.Invalidate(true);};}
 play.Height=42;foreach(var b in Controls.OfType<KeyButton>())b.Height=42;ShowTab(0);Theme.Style(this);Stepper.Wrap(this);foreach(Control top in Controls)top.Top+=34;Controls.Add(new WindowBar(this));((KeyButton)play).kind=2;status.Font=Theme.small;status.ForeColor=Theme.muted;play.Enabled=false;
 int lastHz=-1,lastMode=-1;bool lastLang=!Lang.ru,lastWanted=false;var timer=new System.Windows.Forms.Timer{Interval=33};timer.Tick+=delegate{
 hide.Enabled=installed&&!wanted&&!active;
 restore.Enabled=!wanted&&!active;
 hide.Text=installed?(Lang.ru?"Скрыть (HidHide)":"Hide pad (HidHide)"):(Lang.ru?"Нет HidHide":"HidHide missing");
 restore.Text=Lang.ru?"Вернуть доступ":"Restore";
 int v=values;foreach(var z in sticks)z.Tick(v>=0);for(int i=0;i<2;i++){Curve c=curves[i];int r=v<0?0:(v>>(8*i))&255;if(c.raw!=r){c.raw=r;c.Invalidate();}}
 int state=v<0?0:active?2:1;int rate=hz;if(state!=lastMode||lastHz!=rate||lastLang!=Lang.ru||lastWanted!=wanted){lastMode=state;lastHz=rate;lastLang=Lang.ru;lastWanted=wanted;status.ForeColor=v<0?Theme.amber:active?Theme.mint:Color.WhiteSmoke;status.Text=v<0?Lang.Get(46):(active?Lang.Get(47):Lang.Get(48))+"    •    "+hz+Lang.Get(49)+(guarded?"  •  HidHide":"");
 play.Enabled=wanted||v>=0;((KeyButton)play).selected=wanted;play.Text=wanted?Lang.Get(50):Lang.Get(39);play.Invalidate();}
 if(source.Enabled!=( !wanted&&!active))source.Enabled=!wanted&&!active;string msg=Interlocked.Exchange(ref error,null);if(msg!=null)MessageBox.Show(msg,"XCurveLab");};timer.Start();
 reader=new Thread(Read){IsBackground=true,Priority=ThreadPriority.AboveNormal};reader.Start();
 FormClosing+=delegate{timer.Stop();Theme.Finish();themeTips.Dispose();saved.Dispose();quit=true;reader.Join(6000);if(!test)Save();};}
 volatile bool hideRequested,guarded;
 string[] DetectPad(){
    State probe;
    if(Enumerable.Range(0,4).Count(n=>XInputGetState(n,out probe)==0)==1){
        var ids=GameDevices.Physical();
        if(ids.Length>0){
            if(!GameDevices.HasFilter(ids[0]))throw new IOException(Lang.ru?
                "HidHide ещё не подключён. Переподключите USB-геймпад или перезагрузите Windows.":
                "HidHide is not attached yet. Reconnect the USB controller or restart Windows.");
            return ids;
        }
    }
    throw new IOException(Lang.ru?"HidHide: нужен один USB-геймпад XInput. Для обычного режима снимите флажок.":"HidHide requires one USB XInput controller. Uncheck it for normal mode.");
 }
 void ReleaseGame(ref Bridge bridge,ref HideGuard guard){
    try{if(guard!=null)guard.Dispose();}
    catch(Exception e){error=e.Message;}
    finally{guard=null;guarded=false;if(bridge!=null)bridge.Dispose();bridge=null;active=false;}
 }
 void Read(){
 HideGuard guard=null;
 timeBeginPeriod(1);Bridge b=null;Stopwatch sw=Stopwatch.StartNew();int count=0;State old=new State();bool sent=false;
 try{while(!quit){
 State s;bool ok=XInputGetState(slot,out s)==0;
 if(!ok){values=-1;wanted=false;hz=count=0;sw.Restart();}
 if(!wanted&&b!=null)ReleaseGame(ref b,ref guard);
 if(!ok){Thread.Sleep(100);continue;}
 values=s.pad.lt|(s.pad.rt<<8);count++;if(sw.ElapsedMilliseconds>=1000){hz=(int)(count*1000L/sw.ElapsedMilliseconds);sw.Restart();count=0;}
 sticks[0].Process(ref s.pad.x,ref s.pad.y);sticks[1].Process(ref s.pad.u,ref s.pad.v);
 if(wanted)try{
 string[] ids=null;
 if(b==null){
    if(hideRequested)ids=DetectPad();
    b=new Bridge();b.Open();sent=false;
 }
 if(guard!=null && guard.Failed){
    HideSession.Local().Recover();
    throw new IOException("HidHide: "+(Lang.ru?"процесс восстановления остановлен":"watchdog stopped"));
 }
 s.pad.lt=curves[0].map[s.pad.lt];s.pad.rt=curves[1].map[s.pad.rt];
 if(!sent||s.packet!=old.packet||s.pad.lt!=old.pad.lt||s.pad.rt!=old.pad.rt||s.pad.x!=old.pad.x||s.pad.y!=old.pad.y||s.pad.u!=old.pad.u||s.pad.v!=old.pad.v){b.Send(s.pad);old=s;sent=true;}
 if(ids!=null && wanted && !quit){
    guard=new HideGuard(ids);
    if(XInputGetState(slot,out s)!=0)throw new IOException("HidHide: XInput disconnected");
    guarded=true;
 }
 active=true;
 }catch(Exception ex){wanted=false;error=ex.Message;ReleaseGame(ref b,ref guard);}
 Thread.Sleep(1);
 }}finally{ReleaseGame(ref b,ref guard);timeEndPeriod(1);}}
 [STAThread]static int Main(string[] args){
 if(args.Length==4 && args[0]=="--hide-guard")return HideGuard.Watch(args,HideSession.Local());
 Application.EnableVisualStyles();
 if(args.Length>0&&args[0]=="test"){
 Curve c=new Curve(Color.White);for(int i=0;i<256;i++)if(c.map[i]!=i)return 1;
 c.dead=10;c.full=80;c.ResetCurve(55,80,94);c.Build();
 for(int i=1;i<256;i++)if(c.map[i]<c.map[i-1])return 2;
 if(c.map[25]!=0||c.map[204]!=255||Marshal.SizeOf(typeof(Pad))!=12)return 3;
 for(int j=1;j<12;j++){c.ResetCurve(25,50,75);c.points[j]+=12;c.dead=0;c.full=100;c.Build();int h=(int)Math.Round(j*255.0/12);if(c.map[h]<=h||!Curve.Decode(c.points.Skip(1).Take(11).ToArray()).SequenceEqual(c.points))return 4;}Curve.TestSmooth();Curve.TestXY();Curve.TestEdit();Stick.Test();using(App a=new App(true)){a.StartPosition=FormStartPosition.Manual;a.Location=new Point(-5000,-5000);a.ShowInTaskbar=false;a.Show();Toggle.TestMotion(a);Theme.TestMotion(a);var step=a.pages[0].Controls.OfType<Stepper>().First();var num=step.Controls.OfType<Panel>().First().Controls.OfType<NumericUpDown>().First();var initial=num.Value;if(num.Maximum>num.Minimum){string dir=initial<num.Maximum?"+":"-";step.Controls.OfType<ActionTile>().First(b=>b.command==dir).PerformClick();if(Math.Abs(num.Value-initial)!=1)return 7;step.Controls.OfType<ActionTile>().First(b=>b.command!=dir).PerformClick();if(num.Value!=initial)return 8;}using(Bitmap img=new Bitmap(a.Width,a.Height)){for(int i=0;i<3;i++){a.rail.Controls.OfType<Swatch>().First(d=>d.number==i).PerformClick();Theme.Finish();if(Theme.index!=i||a.BackColor!=Theme.bg||a.curves[0].BackColor!=Theme.card)return 5;a.ShowTab(i);a.rail.Controls.OfType<ActionTile>().First(b=>b.command==(i%2==1?"RU":"EN")).PerformClick();if(Lang.ru!=(i%2==1))return 6;a.DrawToBitmap(img,new Rectangle(0,0,a.Width,a.Height));}}a.quit=true;a.reader.Join(1500);}return 0;}
 try{HideSession.Local().Recover();}catch(Exception e){MessageBox.Show("HidHide: "+e.Message,"XCurveLab");}
 Application.Run(new App());return 0;}
}






















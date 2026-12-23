using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Input;
using System.Globalization;
using System.Xml.Serialization;
using System.Threading;
using System.Reflection;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Check")]
public class Quest {
 public string Title;
 public DateTime Day;
 public int XP;
 public DateTime? Done;
}
class Veil {
 static readonly CultureInfo ru=CultureInfo.GetCultureInfo("ru-RU");
 static readonly string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Veil");
 static readonly string file=Path.Combine(dir,"plan.xml");
 static readonly XmlSerializer xml=new XmlSerializer(typeof(List<Quest>));
 internal Window w;
 List<Quest> tasks=new List<Quest>();
 DateTime day=DateTime.Today;
 string mode="Plan";
 Quest editing;
 int level;
 DispatcherTimer timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(2.4)};
 internal T Get<T>(string id) where T:class {return (T)w.FindName(id);}
 internal Button B(string id){return Get<Button>(id);}
 internal TextBlock T(string id){return Get<TextBlock>(id);}
 void Click(string id,Action action){B(id).Click+=delegate{action();};}
 static Brush Color(string value){return (Brush)new BrushConverter().ConvertFromString(value);}
 void Notice(string text){
  timer.Stop(); T("Message").Text=text; Get<Border>("Toast").Visibility=Visibility.Visible;timer.Start();
 }
 void Store(){
  Directory.CreateDirectory(dir);
  using(var s=File.Create(file+".tmp"))xml.Serialize(s,tasks);
  if(File.Exists(file))File.Replace(file+".tmp",file,file+".bak");else File.Move(file+".tmp",file);
 }
 void Load(){
  if(File.Exists(file))using(var s=File.OpenRead(file))tasks=(List<Quest>)xml.Deserialize(s);
 }
 void Change(Action action){
  try{action();Store();}
  catch(Exception ex){Load();MessageBox.Show("Не удалось сохранить изменения. "+ex.Message,"Veil");}
  Draw();
 }
 void Stats(){
  long total=tasks.Where(q=>q.Done.HasValue).Sum(q=>(long)q.XP);
  int goal=100;level=1;
  while(total>=goal){total-=goal;goal+=25;level++;}
  T("Rank").Text="Ранг "+"EDCBAS"[Math.Min(5,(level-1)/5)];
  T("Level").Text="Уровень "+level;
  T("Score").Text=total+" / "+goal+" XP   ·   Осталось "+(goal-total)+" XP";
  Get<Border>("Fill").Width=Get<Grid>("Track").ActualWidth*total/goal;
 }
 Button ButtonFor(object text,Action action){
  var b=new Button{Content=text};b.Click+=delegate{action();};return b;
 }
 void Editor(Quest q){
  editing=q;
  T("FormTitle").Text=q==null?"Новая задача":"Изменить задачу";
  B("Delete").Visibility=q==null?Visibility.Collapsed:Visibility.Visible;
  B("Delete").Content="Удалить задачу";
  Get<TextBox>("TaskName").Text=q==null?"":q.Title;
  Get<DatePicker>("Due").SelectedDate=q==null?day:q.Day;
  Get<ComboBox>("Points").SelectedIndex=q==null?1:Array.IndexOf(new[]{10,25,50},q.XP);
  T("Hint").Text="";
  Get<Border>("Toast").Visibility=Visibility.Collapsed;
  Get<Grid>("Overlay").Visibility=Visibility.Visible;
  Get<Grid>("Dashboard").IsEnabled=false;
  Get<TextBox>("TaskName").Focus();
 }
 void CloseEditor(){Get<Grid>("Overlay").Visibility=Visibility.Collapsed;Get<Grid>("Dashboard").IsEnabled=true;}
 void Save(){
  string title=Get<TextBox>("TaskName").Text.Trim();
  var due=Get<DatePicker>("Due").SelectedDate;
  if(title.Length==0||!due.HasValue){T("Hint").Text="Укажите задачу и дату";return;}
  day=due.Value.Date;mode="Plan";CloseEditor();
  Change(delegate{
   Quest q=editing??new Quest();
   if(editing==null)tasks.Add(q);
   q.Title=title;q.Day=day;q.XP=new[]{10,25,50}[Get<ComboBox>("Points").SelectedIndex];
  });
 }
 void Toggle(Quest q){
  int old=level;
  Change(delegate{q.Done=q.Done.HasValue?(DateTime?)null:DateTime.Now;});
  Notice(!q.Done.HasValue?"Выполнение отменено":level>old?"★  Новый уровень "+level+"   ·   +"+q.XP+" XP":"+"+q.XP+" XP   ·   Задача выполнена");
 }
 void Draw(){
  Stats();
  var week=Get<System.Windows.Controls.Primitives.UniformGrid>("Week");
  var rows=Get<StackPanel>("Rows");
  week.Children.Clear();rows.Children.Clear();
  foreach(string name in new[]{"Plan","All","History"}){
   B(name).Background=Color(mode==name?"#E5DEFF":"White");
   B(name).Foreground=Color(mode==name?"#5323DB":"#302C58");
  }
  week.Visibility=Get<StackPanel>("Arrows").Visibility=mode=="Plan"?Visibility.Visible:Visibility.Collapsed;
  IEnumerable<Quest> list=tasks.OrderBy(q=>q.Done.HasValue).ThenBy(q=>q.Day);
  if(mode=="Plan"){
   list=list.Where(q=>q.Day==day);
   T("Heading").Text=day.ToString("d MMMM yyyy",ru);
   var monday=day.AddDays(-(((int)day.DayOfWeek+6)%7));
   for(int i=0;i<7;i++){
    var d=monday.AddDays(i);
    var b=ButtonFor(d.ToString("ddd  d",ru)+(tasks.Any(q=>q.Day==d&&!q.Done.HasValue)?" •":""),delegate{day=d;Draw();});
    b.Margin=new Thickness(3,0,3,0);b.Padding=new Thickness(3,14,3,14);
    if(d==DateTime.Today)b.Background=Color("#C0F6E8");
    if(d==day){b.Background=Color("#5936F1");b.Foreground=Brushes.White;}
    week.Children.Add(b);
   }
  }else if(mode=="History"){
   T("Heading").Text="История";list=tasks.Where(q=>q.Done.HasValue).OrderByDescending(q=>q.Done);
  }else T("Heading").Text="Все задачи";
  int late=tasks.Count(q=>!q.Done.HasValue&&q.Day<DateTime.Today);
  T("Info").Text="Выполнено "+list.Count(q=>q.Done.HasValue)+" из "+list.Count()+(late>0?"    •    Просрочено "+late+" — см. «Все задачи»":"");
  if(!list.Any()){
   var b=ButtonFor(mode=="History"?"Здесь появятся выполненные задачи.  ＋ Создать задачу":"＋   Добавить первую задачу на этот день",delegate{Editor(null);});
   b.Background=Color("#E8E3FF");b.Foreground=Color("#5329DB");b.Padding=new Thickness(10,30,10,30);rows.Children.Add(b);
  }
  foreach(Quest item in list){
   Quest q=item;bool done=q.Done.HasValue;
   var row=new DockPanel();
   rows.Children.Add(new Border{Background=Brushes.White,CornerRadius=new CornerRadius(14),Padding=new Thickness(12,9,12,9),Margin=new Thickness(0,0,0,8),Child=row});
   var check=ButtonFor(done?"✓":"○",delegate{Toggle(q);});
   check.FontSize=21;check.Padding=new Thickness(10,4,10,4);check.VerticalAlignment=VerticalAlignment.Center;
   check.Background=Color(done?"#A8F5DF":"#EFEAFF");check.Foreground=Color(done?"#006554":"#5630E1");check.ToolTip=done?"Отменить выполнение":"Выполнить";
   row.Children.Add(check);
   var xp=new TextBlock{Text="+"+q.XP+" XP",VerticalAlignment=VerticalAlignment.Center,Foreground=Color("#6240D8"),FontWeight=FontWeights.Bold,Margin=new Thickness(9,0,9,0)};
   DockPanel.SetDock(xp,Dock.Right);row.Children.Add(xp);
   var title=new TextBlock{Text=q.Title,TextWrapping=TextWrapping.Wrap};
   if(done){title.Foreground=Color("#696B86");title.TextDecorations=TextDecorations.Strikethrough;}
   if(mode!="Plan")title.Text+="   ·   "+(mode=="History"?q.Done.Value:q.Day).ToString("d MMMM yyyy",ru);
   if(!done&&q.Day<DateTime.Today)title.Foreground=Color("#B12D55");
   var edit=ButtonFor(title,delegate{Editor(q);});edit.HorizontalContentAlignment=HorizontalAlignment.Left;edit.ToolTip="Изменить или перенести";row.Children.Add(edit);
  }
 }

 internal Veil(){
  using(var stream=typeof(Veil).Assembly.GetManifestResourceStream("Veil.xaml"))w=(Window)XamlReader.Load(stream);
  Load();
  timer.Tick+=delegate{timer.Stop();Get<Border>("Toast").Visibility=Visibility.Collapsed;};
  Get<Grid>("Track").SizeChanged+=delegate{Stats();};
  foreach(string n in new[]{"Plan","All","History"}){
   string name=n;Click(name,delegate{mode=name;Draw();});
  }
  Click("Prev",delegate{if(day>DateTime.MinValue.AddDays(7))day=day.AddDays(-7);Draw();});
  Click("Next",delegate{if(day<DateTime.MaxValue.AddDays(-7))day=day.AddDays(7);Draw();});
  Click("Today",delegate{day=DateTime.Today;Draw();});
  Click("Add",delegate{Editor(null);});
  Click("Cancel",CloseEditor);
  Click("Save",Save);
  Click("Delete",delegate{
   if((string)B("Delete").Content=="Удалить задачу"){
    B("Delete").Content="Подтвердить удаление";T("Hint").Text="Задача и полученный за неё опыт будут удалены.";return;
   }
   CloseEditor();Change(delegate{tasks.Remove(editing);});
  });
  w.PreviewKeyDown+=delegate(object sender,KeyEventArgs e){if(e.Key==Key.Escape)CloseEditor();};
  w.Activated+=delegate{Draw();};
  Draw();
 }
 [STAThread] static void Main(){
  bool first;
  using(var mutex=new Mutex(true,@"Local\VeilNativePlanner",out first)){
   if(!first){MessageBox.Show("Veil уже открыт.");return;}
   try{var app=new Application();var planner=new Veil();app.Run(planner.w);}
   catch(Exception ex){MessageBox.Show(ex.Message,"Veil");Environment.ExitCode=1;}
  }
 }
}

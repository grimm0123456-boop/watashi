using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
class Check {
 static Veil v;
 static void Assert(bool b,string name){if(!b)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static void Press(Button b){b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
 static void Click(string s){Press(v.B(s));}
 static void Pump(){
  v.w.UpdateLayout();
  v.w.Dispatcher.Invoke(DispatcherPriority.ApplicationIdle,new Action(delegate{}));
 }
 static Button Row(int i,int n){
  var border=(Border)v.Get<StackPanel>("Rows").Children[i];
  return (Button)((DockPanel)border.Child).Children[n];
 }
 static void Add(string title,int difficulty){
  Click("Add");v.Get<TextBox>("TaskName").Text=title;v.Get<ComboBox>("Points").SelectedIndex=difficulty;Click("Save");
 }
 static void Capture(string name){
  Pump();
  var root=(FrameworkElement)v.w.Content;
  int width=(int)root.ActualWidth,height=(int)root.ActualHeight;
  Assert(width>=720&&height>=540,"window size "+width+"x"+height);
  var image=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
  image.Render(root);
  var writer=new PngBitmapEncoder();writer.Frames.Add(BitmapFrame.Create(image));
  using(var f=File.Create("out/"+name+".png"))writer.Save(f);
 }
 [STAThread] static int Main(){
  try{
   var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
   v=new Veil();v.w.Show();Pump();
   Assert(v.T("Info").Text=="Выполнено 0 из 0","clean profile");
   Click("Add");Click("Save");Assert(v.T("Hint").Text.Length>0,"reject blank title");Click("Cancel");
   Add("Пройти 8 000 шагов",2);Add("Прочитать 20 страниц",1);
   Press(Row(0,0));Press(Row(0,0));
   Assert(v.T("Score").Text.StartsWith("75 / 100"),"score");
   Add("Подготовить презентацию проекта",2);Add("Позвонить родителям",0);
   Press(Row(0,0));Assert(v.T("Level").Text=="Уровень 2","level up");
   Press(Row(3,0));Assert(v.T("Score").Text.StartsWith("75 / 100"),"undo");
   Add("Проверка",1);
   Press(Row(2,2));v.Get<DatePicker>("Due").SelectedDate=DateTime.Today.AddDays(8);Click("Save");
   Assert(v.T("Info").Text=="Выполнено 0 из 1","reschedule");
   Press(Row(0,2));Click("Delete");Click("Delete");Click("Today");
   Click("History");Assert(v.T("Info").Text=="Выполнено 2 из 2","history");
   Click("All");Assert(v.T("Info").Text=="Выполнено 2 из 4","delete");
   v.w.Close();v=new Veil();v.w.Show();Pump();
   Assert(v.T("Score").Text.StartsWith("75 / 100")&&v.T("Info").Text=="Выполнено 2 из 4","reload");
   Capture("Veil");Click("Add");v.Get<TextBox>("TaskName").Text="Пробежать 3 км";Capture("New-task");
   v.w.Close();return 0;
  }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
 }
}
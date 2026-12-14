using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace Kyndryl.M365.ProactiveAdmin360;
public sealed class ModuleWindow : Window
{
 public ModuleWindow(string title,string content)
 {
  Title=title+" | Kyndryl M365 Proactive Admin 360"; Width=1120; Height=760; MinWidth=760; MinHeight=520;
  WindowStartupLocation=WindowStartupLocation.CenterScreen; Background=new SolidColorBrush(Color.FromRgb(10,17,27));
  var root=new DockPanel{Margin=new Thickness(22)}; var header=new StackPanel{Margin=new Thickness(0,0,0,14)};
  header.Children.Add(new TextBlock{Text=title,FontSize=24,FontWeight=FontWeights.SemiBold,Foreground=Brushes.White});
  header.Children.Add(new TextBlock{Text="Tenant SCA · Datos consultados desde Microsoft Graph o estado de implementación",Margin=new Thickness(0,6,0,0),Foreground=Brushes.LightGray});
  DockPanel.SetDock(header,Dock.Top); root.Children.Add(header);
  var body=new TextBox{Text=FormatContent(content),IsReadOnly=true,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,FontFamily=new FontFamily("Consolas"),FontSize=12,Padding=new Thickness(16),Background=new SolidColorBrush(Color.FromRgb(18,30,43)),Foreground=new SolidColorBrush(Color.FromRgb(220,230,238)),BorderBrush=new SolidColorBrush(Color.FromRgb(38,56,73))};
  root.Children.Add(body); Content=root;
 }
 private static string FormatContent(string content){try{using var json=System.Text.Json.JsonDocument.Parse(content);return System.Text.Json.JsonSerializer.Serialize(json.RootElement,new System.Text.Json.JsonSerializerOptions{WriteIndented=true});}catch{return content;}}
}
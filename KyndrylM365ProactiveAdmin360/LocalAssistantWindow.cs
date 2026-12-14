using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace Kyndryl.M365.ProactiveAdmin360;
public sealed class LocalAssistantWindow : Window
{
 private readonly string _context; private readonly TextBox _conversation; private readonly TextBox _question; private readonly Button _send;
 private readonly HttpClient _http=new(){Timeout=TimeSpan.FromMinutes(3)};
 private readonly List<Dictionary<string,string>> _messages=new();
 public LocalAssistantWindow(string context)
 {
  _context=string.IsNullOrWhiteSpace(context)?"Todavía no hay datos recopilados. Abre primero los módulos del panel.":context;
  Title="Asistente IA local · Kyndryl M365 Proactive Admin 360"; Width=980; Height=760; MinWidth=700; MinHeight=560;
  WindowStartupLocation=WindowStartupLocation.CenterScreen; Background=new SolidColorBrush(Color.FromRgb(10,17,27));
  var root=new DockPanel{Margin=new Thickness(22)}; var header=new StackPanel{Margin=new Thickness(0,0,0,14)};
  header.Children.Add(new TextBlock{Text="Asistente IA local",FontSize=25,FontWeight=FontWeights.SemiBold,Foreground=Brushes.White});
  header.Children.Add(new TextBlock{Text="Responde con los datos recopilados en esta sesión. No utiliza Internet ni envía el contexto fuera del equipo.",Foreground=Brushes.LightGray,Margin=new Thickness(0,5,0,0)});
  DockPanel.SetDock(header,Dock.Top);root.Children.Add(header);
  var inputPanel=new DockPanel{Margin=new Thickness(0,12,0,0)};
  _send=new Button{Content="Enviar",Width=110,Margin=new Thickness(10,0,0,0),Padding=new Thickness(12),Background=new SolidColorBrush(Color.FromRgb(255,106,0)),Foreground=Brushes.Black,FontWeight=FontWeights.Bold};
  _send.Click+=Send_Click;DockPanel.SetDock(_send,Dock.Right);inputPanel.Children.Add(_send);
  _question=new TextBox{MinHeight=54,Padding=new Thickness(12),AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Background=new SolidColorBrush(Color.FromRgb(18,30,43)),Foreground=Brushes.White,BorderBrush=new SolidColorBrush(Color.FromRgb(38,56,73))};
  inputPanel.Children.Add(_question);DockPanel.SetDock(inputPanel,Dock.Bottom);root.Children.Add(inputPanel);
  _conversation=new TextBox{IsReadOnly=true,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Padding=new Thickness(15),FontSize=13,Background=new SolidColorBrush(Color.FromRgb(18,30,43)),Foreground=new SolidColorBrush(Color.FromRgb(220,230,238)),BorderBrush=new SolidColorBrush(Color.FromRgb(38,56,73))};
  _conversation.Text="ASISTENTE LOCAL LISTO\n\nRequiere Ollama instalado y un modelo descargado en este equipo (por defecto llama3.2).\n";root.Children.Add(_conversation);Content=root;
 }
 private async void Send_Click(object sender,RoutedEventArgs e)
 {
  var question=_question.Text.Trim();if(question.Length==0)return;_question.Clear();_send.IsEnabled=false;
  _conversation.AppendText("\n\nTÚ: "+question+"\n\nIA: Procesando localmente…");
  try
  {
   if(_messages.Count==0)_messages.Add(new Dictionary<string,string>{{"role","system"},{"content","Eres el asistente técnico del centro Kyndryl M365 Proactive Admin 360 para SCA. Responde en español, técnico y claro. Usa exclusivamente este contexto, no inventes datos y reconoce cuando falte información. CONTEXTO RECOPILADO:\n"+_context}});
   _messages.Add(new Dictionary<string,string>{{"role","user"},{"content",question}});
   var payload=JsonSerializer.Serialize(new{model="llama3.2",stream=false,messages=_messages});
   using var response=await _http.PostAsync("http://localhost:11434/api/chat",new StringContent(payload,Encoding.UTF8,"application/json"));
   var body=await response.Content.ReadAsStringAsync();if(!response.IsSuccessStatusCode)throw new InvalidOperationException("Ollama HTTP "+(int)response.StatusCode+": "+body);
   using var doc=JsonDocument.Parse(body);var answer=doc.RootElement.GetProperty("message").GetProperty("content").GetString()??"No se recibió respuesta.";
   _messages.Add(new Dictionary<string,string>{{"role","assistant"},{"content",answer}});
   var marker="IA: Procesando localmente…";var index=_conversation.Text.LastIndexOf(marker,StringComparison.Ordinal);
   if(index>=0)_conversation.Text=_conversation.Text[..index]+"IA: "+answer;_conversation.CaretIndex=_conversation.Text.Length;_conversation.ScrollToEnd();
  }
  catch(HttpRequestException){_conversation.AppendText("\n\nNo se puede conectar con Ollama en localhost:11434. Instala Ollama y descarga el modelo previamente con: ollama pull llama3.2. La aplicación no consulta Internet.");}
  catch(Exception ex){_conversation.AppendText("\n\nError del asistente local: "+ex.Message);}
  finally{_send.IsEnabled=true;}
 }
}
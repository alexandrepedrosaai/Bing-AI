using Microsoft.UI.Xaml;
using System.Net.Http.Json;
namespace ZenithWinUI;
public sealed partial class MainWindow : Window {
 private readonly HttpClient client=new(){Timeout=TimeSpan.FromSeconds(10)};
 public MainWindow(){InitializeComponent(); _=InitializeViewer();}
 private async Task InitializeViewer(){try{await TerrainViewer.EnsureCoreWebView2Async();var root=System.IO.Path.Combine(AppContext.BaseDirectory,"web");if(!System.IO.Directory.Exists(root)){Output.Text="Copy web/ to the application output directory";return;}TerrainViewer.CoreWebView2.SetVirtualHostNameToFolderMapping("zenith.local",root,Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.DenyCors);TerrainViewer.Source=new Uri("https://zenith.local/terrain.html");}catch(Exception e){Output.Text=e.Message;}}
 private async void Health_Click(object sender,RoutedEventArgs e)=>await Request(async()=>await client.GetStringAsync("http://localhost:5000/health"));
 private async void Query_Click(object sender,RoutedEventArgs e)=>await Request(async()=>{using var r=await client.PostAsJsonAsync("http://localhost:5000/fusion/execute",new {query="Mars terrain"});r.EnsureSuccessStatusCode();return await r.Content.ReadAsStringAsync();});
 private async Task Request(Func<Task<string>> work){try{Output.Text=await work();}catch(Exception e){Output.Text=e.Message;}}
}

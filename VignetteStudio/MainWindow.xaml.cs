using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
namespace VignetteStudio;
public partial class MainWindow : Window {
 private readonly string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VignetteStudio", "settings.json");
 private bool loading = true; private Settings settings = new(); private readonly System.Collections.Generic.List<OverlayWindow> overlays = new();
 public MainWindow() { InitializeComponent(); try { if(File.Exists(path)) settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(path)) ?? new(); } catch {} Intensity.Value=settings.Intensity; Fade.Value=settings.Fade; EnabledToggle.IsChecked=settings.Enabled; Startup.IsChecked=settings.Startup; loading=false; UpdateEffect(); }
 private void Save() { try { Directory.CreateDirectory(Path.GetDirectoryName(path)!); File.WriteAllText(path,JsonSerializer.Serialize(settings)); } catch {} }
 private void ToggleChanged(object s,RoutedEventArgs e) { if(loading)return; settings.Enabled=EnabledToggle.IsChecked==true; UpdateEffect(); Save(); }
 private void IntensityChanged(object s,RoutedPropertyChangedEventArgs<double> e) { if(IntensityLabel==null||loading)return; settings.Intensity=(int)Intensity.Value; IntensityLabel.Text=settings.Intensity+"%"; UpdateEffect(); Save(); }
 private void FadeChanged(object s,RoutedPropertyChangedEventArgs<double> e) { if(FadeLabel==null||loading)return; settings.Fade=(int)Fade.Value; FadeLabel.Text=settings.Fade+"%"; UpdateEffect(); Save(); }
 private void PresetClick(object s,RoutedEventArgs e) { if(s is System.Windows.Controls.Button b && int.TryParse(b.Tag?.ToString(),out int v)) Intensity.Value=v; }
 private void StartupChanged(object s,RoutedEventArgs e) { if(loading)return; settings.Startup=Startup.IsChecked==true; try { using var k=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run",true); if(settings.Startup) k?.SetValue("VignetteStudio","\""+Environment.ProcessPath+"\" --background"); else k?.DeleteValue("VignetteStudio",false); } catch {} Save(); }
 private void UpdateEffect() { if(!settings.Enabled||settings.Intensity==0) { foreach(var o in overlays.ToArray())o.Close(); overlays.Clear(); return; } var screens=System.Windows.Forms.Screen.AllScreens; while(overlays.Count>screens.Length){overlays[^1].Close();overlays.RemoveAt(overlays.Count-1);} for(int i=0;i<screens.Length;i++){if(i>=overlays.Count)overlays.Add(new OverlayWindow()); overlays[i].SetBounds(screens[i].Bounds); overlays[i].SetEffect(settings.Intensity/100.0,settings.Fade/100.0); if(!overlays[i].IsVisible)overlays[i].Show();} }
 protected override void OnClosed(EventArgs e){foreach(var o in overlays)o.Close();base.OnClosed(e);}
}
public sealed class Settings { public bool Enabled{get;set;}=false; public int Intensity{get;set;}=18; public int Fade{get;set;}=55; public bool Startup{get;set;}=false; }
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
namespace VignetteStudio;
public sealed class OverlayWindow : Window {
 private readonly EdgeVisual visual=new();
 public OverlayWindow(){WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;Background=System.Windows.Media.Brushes.Transparent;ShowInTaskbar=false;Topmost=true;ShowActivated=false;Content=visual;}
 public void SetBounds(System.Drawing.Rectangle r){Left=r.Left;Top=r.Top;Width=r.Width;Height=r.Height;}
 public void SetEffect(double a,double f){visual.Alpha=a;visual.Fade=f;visual.InvalidateVisual();}
 protected override void OnSourceInitialized(EventArgs e){base.OnSourceInitialized(e);var h=new WindowInteropHelper(this).Handle;int ex=GetWindowLong(h,-20);SetWindowLong(h,-20,ex|0x20|0x80000|0x08000000|0x80);}
 [DllImport("user32.dll",EntryPoint="GetWindowLongW")] static extern int GetWindowLong(IntPtr h,int n);
 [DllImport("user32.dll",EntryPoint="SetWindowLongW")] static extern int SetWindowLong(IntPtr h,int n,int v);
}
public sealed class EdgeVisual : FrameworkElement {
 public double Alpha{get;set;}=.18; public double Fade{get;set;}=.55;
 protected override void OnRender(DrawingContext dc){double w=ActualWidth,h=ActualHeight;if(w<=0||h<=0)return;double x=w*Fade*.5,y=h*Fade*.5;Band(dc,new Rect(0,0,w,y),90);Band(dc,new Rect(0,h-y,w,y),270);Side(dc,new Rect(0,0,x,h),0);Side(dc,new Rect(w-x,0,x,h),180);}
 void Band(DrawingContext dc,Rect r,double angle){var b=new LinearGradientBrush(System.Windows.Media.Color.FromArgb((byte)(Alpha*255),0,0,0),System.Windows.Media.Color.FromArgb(0,0,0,0),angle);dc.DrawRectangle(b,null,r);}
 void Side(DrawingContext dc,Rect r,double angle){var b=new LinearGradientBrush(System.Windows.Media.Color.FromArgb((byte)(Alpha*255),0,0,0),System.Windows.Media.Color.FromArgb(0,0,0,0),angle);dc.DrawRectangle(b,null,r);}
}
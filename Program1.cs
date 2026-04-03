using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;

class Program
{
    [STAThread]
    public static void Main()
    {
        Application app = new Application();
        app.Run(new OverlayWindow());
    }
}

public class OverlayWindow : Window
{
    public OverlayWindow()
    {
        this.WindowStyle = WindowStyle.None;
        this.AllowsTransparency = true;
        this.Background = Brushes.Transparent;
        this.Topmost = true;
        this.ShowInTaskbar = false;

        BitmapImage image = new BitmapImage(
            new Uri("image.png", UriKind.Relative));

        this.Width = image.PixelWidth;
        this.Height = image.PixelHeight;

        this.Content = new System.Windows.Controls.Image
        {
            Source = image
        };

        this.MouseLeftButtonDown += (s, e) =>
        {
            this.DragMove();
        };

        this.KeyDown += (s, e) =>
        {
            if (e.Key == Key.Escape)
                this.Close();
        };
    }
}

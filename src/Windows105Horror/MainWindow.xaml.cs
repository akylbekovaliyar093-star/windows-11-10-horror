using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
namespace Windows105Horror;
public partial class MainWindow : Window
{
    private bool _started;
    public MainWindow() { InitializeComponent(); Loaded += async (_, _) => await RunStoryAsync(); }
    private async Task RunStoryAsync()
    {
        if (_started) return; _started = true; StatusText.Text = "SYSTEM READY";
        await Task.Delay(TimeSpan.FromMinutes(1)); ReadmeCard.Visibility = Visibility.Visible;
        await Task.Delay(TimeSpan.FromSeconds(10)); ReadmeCard.Visibility = Visibility.Collapsed;
        FlashOverlay.Visibility = Visibility.Visible; await Task.Delay(450); FlashOverlay.Visibility = Visibility.Collapsed;
        await Task.Delay(TimeSpan.FromSeconds(new Random().Next(10, 71)));
        Desktop.Background = new SolidColorBrush(Color.FromRgb(76, 8, 14)); Taskbar.Background = new SolidColorBrush(Color.FromArgb(235, 18, 8, 10));
        StartButton.Content = "DEAD"; SearchLabel.Text = "THE LAST ATTEMPT"; StatusText.Text = "SYSTEM INTEGRITY: UNKNOWN";
        await Task.Delay(TimeSpan.FromSeconds(30)); ShortcutPanel.Children.Clear();
        ShortcutPanel.Children.Add(new TextBlock { Text = "▧  CORRUPTED SHORTCUT\n▧  CORRUPTED SHORTCUT\n▧  CORRUPTED SHORTCUT", Foreground = Brushes.White, FontSize = 17, LineHeight = 48 });
        await Task.Delay(TimeSpan.FromSeconds(18)); ShortcutPanel.Visibility = Visibility.Collapsed; Taskbar.Visibility = Visibility.Collapsed; StatusText.Visibility = Visibility.Collapsed;
        Cookie.Visibility = Visibility.Visible; VirusCore.Visibility = Visibility.Visible;
        await Task.Delay(TimeSpan.FromSeconds(3)); Cookie.Text = "🍪🛡️"; Canvas.SetLeft(Cookie, 520);
        await Task.Delay(TimeSpan.FromSeconds(2)); VirusCore.Visibility = Visibility.Collapsed; Cookie.Text = "🍪⚔️";
        await Task.Delay(TimeSpan.FromSeconds(2)); Close();
    }
    private void Window_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Escape) Close(); }
}

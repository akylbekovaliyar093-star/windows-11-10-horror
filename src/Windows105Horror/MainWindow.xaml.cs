using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Windows105Horror;

public partial class MainWindow : Window
{
    private bool _started;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await RunStoryAsync();
    }

    private async Task RunStoryAsync()
    {
        if (_started) return;
        _started = true;
        StatusText.Text = "SYSTEM READY";

        await Task.Delay(TimeSpan.FromMinutes(1));
        ReadmeCard.Visibility = Visibility.Visible;

        await Task.Delay(TimeSpan.FromSeconds(10));
        ReadmeCard.Visibility = Visibility.Collapsed;
        await FlashAsync(450);

        await Task.Delay(TimeSpan.FromSeconds(Random.Shared.Next(10, 71)));
        TurnTheDesktopCorrupt();

        await Task.Delay(TimeSpan.FromSeconds(6));
        FakeNotificationTitle.Text = "Security warning";
        FakeNotificationBody.Text = "An unknown process is changing desktop settings.";
        FakeNotification.Visibility = Visibility.Visible;
        await Task.Delay(TimeSpan.FromSeconds(5));
        FakeNotification.Visibility = Visibility.Collapsed;

        await Task.Delay(TimeSpan.FromSeconds(7));
        ShowFakeWindow("Task Manager", "Apps (1)\\nWindows 10.5 Desktop\\n\\nBackground processes (1)\\nWIN105_CORE.exe     UNKNOWN     98% CPU\\n\\nThis is a fictional process shown only in this simulation.");
        await Task.Delay(TimeSpan.FromSeconds(8));
        FakeExplorerWindow.Visibility = Visibility.Collapsed;

        await Task.Delay(TimeSpan.FromSeconds(4));
        ShortcutPanel.Visibility = Visibility.Collapsed;
        FoodCorruptionPanel.Visibility = Visibility.Visible;

        await Task.Delay(TimeSpan.FromSeconds(18));
        FoodCorruptionPanel.Visibility = Visibility.Collapsed;
        Taskbar.Visibility = Visibility.Collapsed;
        StatusText.Visibility = Visibility.Collapsed;

        Cookie.Visibility = Visibility.Visible;
        VirusCore.Visibility = Visibility.Visible;
        CookieShield.Text = "🛡️";

        await Task.Delay(TimeSpan.FromSeconds(2));
        var movement = new DoubleAnimation(0, 520, TimeSpan.FromSeconds(3))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
        };
        Cookie.RenderTransform = new TranslateTransform();
        Cookie.RenderTransform.BeginAnimation(TranslateTransform.XProperty, movement);

        await Task.Delay(TimeSpan.FromSeconds(3));
        VirusCore.BeginAnimation(OpacityProperty,
            new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(650)));
        CookieShield.Text = "⚔️";

        await Task.Delay(TimeSpan.FromSeconds(2));
        Close();
    }

    private async Task FlashAsync(int milliseconds)
    {
        FlashOverlay.Visibility = Visibility.Visible;
        FlashOverlay.Opacity = 1;
        await Task.Delay(milliseconds);
        FlashOverlay.Visibility = Visibility.Collapsed;
    }

    private void TurnTheDesktopCorrupt()
    {
        var brush = new SolidColorBrush(Color.FromRgb(76, 8, 14));
        Wallpaper.Background = brush;
        brush.BeginAnimation(SolidColorBrush.ColorProperty,
            new ColorAnimation(Color.FromRgb(8, 74, 131), Color.FromRgb(76, 8, 14),
                TimeSpan.FromSeconds(2)));

        Taskbar.Background = new SolidColorBrush(Color.FromArgb(235, 18, 8, 10));
        StartButton.Content = "DEAD";
        StartButton.Foreground = Brushes.White;
        SearchLabel.Text = "THE LAST ATTEMPT";
        StatusText.Text = "SYSTEM INTEGRITY: UNKNOWN";
        StatusText.Foreground = new SolidColorBrush(Color.FromRgb(255, 110, 110));
    }


    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        StartMenu.Visibility = StartMenu.Visibility == Visibility.Visible
            ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OpenThisPc_Click(object sender, RoutedEventArgs e)
    {
        ShowFakeWindow("This PC", "📁  Desktop\\n📁  Documents\\n📁  Downloads\\n💽  Local Disk (C:)\\n💽  Local Disk (D:)");
    }

    private void OpenRecycleBin_Click(object sender, RoutedEventArgs e)
    {
        ShowFakeWindow("Recycle Bin", "The Recycle Bin is empty.");
    }

    private void OpenDocuments_Click(object sender, RoutedEventArgs e)
    {
        ShowFakeWindow("Documents", "📄  README.txt\\n📄  welcome.txt\\n📁  My files");
    }

    private void OpenTaskManager_Click(object sender, RoutedEventArgs e)
    {
        ShowFakeWindow("Task Manager", "Apps (1)\\nWindows 10.5 Desktop\\n\\nBackground processes (1)\\nWIN105_CORE.exe     UNKNOWN     98% CPU\\n\\nFictional process — no real processes are inspected.");
    }

    private void OpenSettings_Click(object sender, RoutedEventArgs e)
    {
        ShowFakeWindow("Settings", "System\\nDisplay\\nPersonalization\\nPrivacy\\n\\nThese are simulated settings. Windows settings are not changed.");
    }

    private void ShowFakeWindow(string title, string body)
    {
        FakeExplorerTitle.Text = title;
        FakeExplorerBody.Text = body.Replace("\\n", Environment.NewLine);
        FakeExplorerWindow.Visibility = Visibility.Visible;
        StartMenu.Visibility = Visibility.Collapsed;
    }

    private void CloseFakeWindow_Click(object sender, RoutedEventArgs e)
    {
        FakeExplorerWindow.Visibility = Visibility.Collapsed;
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
            Close();
    }
}
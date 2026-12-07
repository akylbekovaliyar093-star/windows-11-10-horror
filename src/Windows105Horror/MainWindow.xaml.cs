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
    private bool _wallpaperChangeScheduled;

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
        ReadmeShortcut.Visibility = Visibility.Visible;

        await Task.Delay(TimeSpan.FromSeconds(10));
        await FlashAsync(450);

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

    private void ScheduleWallpaperCorruption()
    {
        if (_wallpaperChangeScheduled) return;
        _wallpaperChangeScheduled = true;
        _ = TurnWallpaperAfterDelayAsync();
    }

    private async Task TurnWallpaperAfterDelayAsync()
    {
        var delaySeconds = Random.Shared.Next(10, 71);
        await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
        if (IsLoaded)
            TurnTheDesktopCorrupt();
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

    private string _currentFolder = "";

    private void OpenThisPc_Click(object sender, RoutedEventArgs e)
    {
        ShowFolderWindow("This PC", "", new[]
        {
            ("📁", "Desktop", true), ("📁", "Documents", true),
            ("📁", "Downloads", true), ("💽", "Local Disk (C:)", true),
            ("💽", "Local Disk (D:)", true)
        });
    }

    private void OpenRecycleBin_Click(object sender, RoutedEventArgs e)
    {
        ShowFakeWindow("Recycle Bin", "The Recycle Bin is empty.");
    }

    private void OpenDocuments_Click(object sender, RoutedEventArgs e)
    {
        ShowFolderWindow("Documents", "Documents", new[]
        {
            ("📄", "README.txt", false), ("📄", "welcome.txt", false),
            ("📁", "My files", true)
        });
    }

    private void OpenReadme_Click(object sender, RoutedEventArgs e)
    {
        ShowFakeWindow("README.txt", "In 10 seconds, you are finished.\\n\\nThis is a fictional README file inside the Windows 10.5 horror simulation.");
        ScheduleWallpaperCorruption();
    }

    private void FakeBackButton_Click(object sender, RoutedEventArgs e)
    {
        if (_currentFolder == "Desktop" || _currentFolder == "Documents" ||
            _currentFolder == "Downloads" || _currentFolder == "Local Disk (C:)" ||
            _currentFolder == "Local Disk (D:)" || _currentFolder == "Recycle Bin")
        {
            OpenThisPc_Click(sender, e);
            return;
        }

        if (_currentFolder == "My files")
        {
            OpenDocuments_Click(sender, e);
            return;
        }

        OpenThisPc_Click(sender, e);
    }

    private void OpenFolderItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string itemName) return;

        if (itemName == "README.txt")
        {
            ShowFakeWindow("README.txt", "Welcome to Windows 10.5.\\n\\nThis is a fictional file inside the horror simulation.");
            ScheduleWallpaperCorruption();
            return;
        }
        if (itemName == "welcome.txt")
        {
            ShowFakeWindow("welcome.txt", "There is nothing unusual here.\\n\\n...or is there?");
            return;
        }

        var entries = itemName switch
        {
            "Desktop" => new[] { ("📁", "Shortcuts", true), ("📄", "desktop.ini", false) },
            "Documents" => new[] { ("📄", "README.txt", false), ("📄", "welcome.txt", false), ("📁", "My files", true) },
            "Downloads" => new[] { ("📦", "setup.exe", false), ("📄", "download_log.txt", false) },
            "My files" => new[] { ("📄", "notes.txt", false), ("📁", "Archive", true) },
            "Shortcuts" => new[] { ("📄", "This PC.lnk", false), ("📄", "Recycle Bin.lnk", false) },
            "Archive" => new[] { ("📄", "old_backup.txt", false) },
            "Local Disk (C:)" => new[] { ("📁", "Program Files", true), ("📁", "Users", true), ("📁", "Windows", true) },
            "Local Disk (D:)" => new[] { ("📁", "Games", true), ("📁", "Backups", true) },
            "Program Files" => new[] { ("📁", "Windows 10.5", true) },
            "Users" => new[] { ("📁", "Public", true), ("📁", "Guest", true) },
            "Windows" => new[] { ("📁", "System32", true), ("📄", "win.ini", false) },
            "Games" => new[] { ("📁", "Horror", true) },
            _ => new[] { ("📄", "This folder is empty.", false) }
        };

        ShowFolderWindow(itemName, _currentFolder + "/" + itemName, entries);
    }

    private void ShowFolderWindow(string title, string path, (string Icon, string Name, bool IsFolder)[] entries)
    {
        FakeExplorerTitle.Text = title;
        FakeExplorerPath.Text = path == "" ? "This PC" : "This PC / " + path;
        _currentFolder = path;
        FakeExplorerContents.Children.Clear();
        FakeBackButton.Visibility = path == "" ? Visibility.Collapsed : Visibility.Visible;

        foreach (var entry in entries)
        {
            var button = new Button
            {
                Content = entry.Icon + "  " + entry.Name,
                Tag = entry.Name,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(9, 7, 9, 7),
                Margin = new Thickness(0, 2, 0, 2),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = new SolidColorBrush(Color.FromRgb(35, 35, 35)),
                FontSize = 15
            };
            button.Click += OpenFolderItem_Click;
            FakeExplorerContents.Children.Add(button);
        }

        FakeExplorerWindow.Visibility = Visibility.Visible;
        StartMenu.Visibility = Visibility.Collapsed;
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
        FakeExplorerPath.Text = title;
        _currentFolder = title;
        FakeExplorerContents.Children.Clear();
        FakeBackButton.Visibility = Visibility.Collapsed;
        FakeExplorerContents.Children.Add(new TextBlock
        {
            Text = body.Replace("\\n", Environment.NewLine),
            Foreground = new SolidColorBrush(Color.FromRgb(35, 35, 35)),
            FontSize = 16,
            TextWrapping = TextWrapping.Wrap
        });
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
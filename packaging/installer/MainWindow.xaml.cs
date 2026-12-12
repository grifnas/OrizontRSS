using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;

namespace OrizontSetup;

public partial class MainWindow : Window
{
    private static readonly string Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.6.0";
    private const string DownloadUrl = "https://github.com/grifnas/OrizontRSS/releases/download/v1.6.9.2/Orizont-RSS-1.6.9.2-win-x64.zip";
    private const string ExpectedSha256 = "0364622B366CED34DE6DD4D272224AF3142DF4A5A61EAA2C131BF13E004602C4";
    private const string EmbeddedPackageResource = "OrizontSetup.EmbeddedPackage.zip";
    private const string EmbeddedPackageHashResource = "OrizontSetup.EmbeddedPackage.sha256";
    private readonly bool _uninstallMode;
    private readonly InstallerTexts _texts;
    private int _lastAnnouncedProgress = -1;
    private readonly string _defaultInstallPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Programs",
        "Orizont RSS");

    public MainWindow(bool uninstallMode, string languageCode)
    {
        InitializeComponent();
        _uninstallMode = uninstallMode;
        _texts = InstallerLanguages.FromCode(languageCode);
        InstallPathBox.Text = _defaultInstallPath;
        ApplyTexts();
        Loaded += (_, _) =>
        {
            if (_uninstallMode)
            {
                Title = _texts.UninstallTitle;
                TitleText.Text = _texts.UninstallTitle;
                IntroText.Text = _texts.UninstallIntro;
                DataNoticeText.Text = _texts.UninstallDataNotice;
                InstallFolderGroup.Visibility = Visibility.Collapsed;
                DesktopShortcutCheckBox.Visibility = Visibility.Collapsed;
                BrowseButton.IsEnabled = false;
                PrimaryButton.Content = _texts.UninstallButton;
                PrimaryButton.SetValue(AutomationProperties.NameProperty, _texts.UninstallButton);
                InstallPathBox.Text = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
                PrimaryButton.Focus();
            }
            else
            {
                InstallPathBox.Focus();
                InstallPathBox.SelectAll();
            }
        };
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new System.Windows.Forms.FolderBrowserDialog
        {
            Description = _texts.FolderHeader,
            SelectedPath = InstallPathBox.Text
        };
        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            InstallPathBox.Text = dialog.SelectedPath;
        }
    }

    private async void PrimaryButton_Click(object sender, RoutedEventArgs e)
    {
        PrimaryButton.IsEnabled = false;
        CancelButton.IsEnabled = false;
        try
        {
            if (_uninstallMode)
            {
                await UninstallAsync();
            }
            else
            {
                await InstallAsync();
            }
        }
        catch (Exception ex)
        {
            SetStatus($"{_texts.FailedPrefix} {ex.Message}");
            PrimaryButton.IsEnabled = true;
            CancelButton.IsEnabled = true;
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e) => Close();

    private async Task InstallAsync()
    {
        var destination = InstallPathBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(destination))
        {
            throw new InvalidOperationException(_texts.FolderRequired);
        }

        if (!IsSafeInstallFolder(destination, forInstall: true))
        {
            throw new InvalidOperationException(_texts.UnsafeFolder);
        }

        Directory.CreateDirectory(destination);
        var tempZip = Path.Combine(Path.GetTempPath(), $"Orizont-RSS-{Version}.zip");
        ProgressBar.Value = 0;

        using var embeddedPackage = Assembly.GetExecutingAssembly().GetManifestResourceStream(EmbeddedPackageResource);
        if (embeddedPackage is null)
        {
            if (!Version.Equals("1.6.0", StringComparison.Ordinal))
            {
                throw new InvalidOperationException(_texts.PackageMissing);
            }

            await DownloadPackageAsync(tempZip);
        }
        else
        {
            SetStatus(_texts.Copying);
            try
            {
                await using var output = File.Create(tempZip);
                await embeddedPackage.CopyToAsync(output);
                ProgressBar.Value = 80;
            }
            catch
            {
                if (File.Exists(tempZip)) File.Delete(tempZip);
                throw;
            }
        }

        SetStatus(_texts.Verifying);
        var expectedHash = await GetExpectedPackageHashAsync(Assembly.GetExecutingAssembly(), embeddedPackage is not null);
        await using (var hashStream = File.OpenRead(tempZip))
        {
            var hash = Convert.ToHexString(await SHA256.HashDataAsync(hashStream));
            if (!hash.Equals(expectedHash, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(_texts.HashMismatch);
            }
        }

        SetStatus(_texts.Copying);
        ZipFile.ExtractToDirectory(tempZip, destination, overwriteFiles: true);
        var selfPath = Environment.ProcessPath;
        if (!string.IsNullOrWhiteSpace(selfPath))
        {
            File.Copy(selfPath, Path.Combine(destination, "OrizontSetup.exe"), overwrite: true);
        }

        SetStatus(_texts.CreatingShortcuts);
        CreateShortcuts(destination, DesktopShortcutCheckBox.IsChecked == true);
        ProgressBar.Value = 100;
        SetStatus(_texts.Completed);
        PrimaryButton.Content = _texts.StartButton;
        PrimaryButton.SetValue(AutomationProperties.NameProperty, _texts.StartButton);
        PrimaryButton.IsEnabled = true;
        PrimaryButton.Click -= PrimaryButton_Click;
        PrimaryButton.Click += (_, _) =>
        {
            Process.Start(new ProcessStartInfo(Path.Combine(destination, "Orizont.exe")) { UseShellExecute = true });
            Close();
        };
        CancelButton.Content = _texts.CloseButton;
        CancelButton.IsEnabled = true;
        File.Delete(tempZip);
    }

    private async Task DownloadPackageAsync(string tempZip)
    {
        SetStatus(_texts.Downloading);
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
            using var response = await client.GetAsync(DownloadUrl, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();
            var total = response.Content.Headers.ContentLength;
            await using var input = await response.Content.ReadAsStreamAsync();
            await using var output = File.Create(tempZip);
            var buffer = new byte[1024 * 128];
            long received = 0;
            int read;
            while ((read = await input.ReadAsync(buffer)) > 0)
            {
                await output.WriteAsync(buffer.AsMemory(0, read));
                received += read;
                if (total is > 0)
                {
                    var progress = received * 80d / total.Value;
                    ProgressBar.Value = progress;
                    var roundedProgress = Math.Clamp((int)(progress / 10) * 10, 0, 80);
                    if (roundedProgress != _lastAnnouncedProgress)
                    {
                        _lastAnnouncedProgress = roundedProgress;
                        SetStatus($"{_texts.Downloading} {roundedProgress}%");
                    }
                }
            }
        }
        catch
        {
            if (File.Exists(tempZip)) File.Delete(tempZip);
            throw;
        }
    }

    private async Task<string> GetExpectedPackageHashAsync(Assembly assembly, bool embeddedPackage)
    {
        using var hashStream = assembly.GetManifestResourceStream(EmbeddedPackageHashResource);
        if (hashStream is null)
        {
            if (embeddedPackage) throw new InvalidDataException(_texts.PackageMissing);
            return ExpectedSha256;
        }

        using var reader = new StreamReader(hashStream);
        var line = await reader.ReadLineAsync();
        var hash = line?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        if (hash is null || hash.Length != 64 || !hash.All(Uri.IsHexDigit))
        {
            throw new InvalidDataException(_texts.HashMismatch);
        }

        return hash;
    }

    private async Task UninstallAsync()
    {
        var destination = InstallPathBox.Text.TrimEnd(Path.DirectorySeparatorChar);
        if (!Directory.Exists(destination))
        {
            SetStatus(_texts.MissingFolder);
            Close();
            return;
        }

        if (!IsSafeInstallFolder(destination, forInstall: false))
        {
            SetStatus(_texts.UnsafeFolder);
            System.Windows.MessageBox.Show(_texts.UnsafeFolder, _texts.ConfirmTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            Close();
            return;
        }

        var answer = System.Windows.MessageBox.Show(
            _texts.ConfirmMessage,
            _texts.ConfirmTitle,
            MessageBoxButton.YesNo,
            MessageBoxImage.Question,
            MessageBoxResult.No);
        if (answer != MessageBoxResult.Yes)
        {
            SetStatus("Dezinstalarea a fost anulată.");
            PrimaryButton.IsEnabled = true;
            CancelButton.IsEnabled = true;
            return;
        }

        SetStatus(_texts.RemovingShortcuts);
        DeleteShortcuts();
        var currentSetup = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(currentSetup)) throw new InvalidOperationException(_texts.MissingInstaller);
        SetStatus(_texts.FinishingUninstall);
        var command = $"ping 127.0.0.1 -n 2 > nul & rmdir /s /q \"{destination}\"";
        Process.Start(new ProcessStartInfo("cmd.exe", $"/c {command}")
        {
            CreateNoWindow = true,
            UseShellExecute = false,
            WorkingDirectory = Path.GetTempPath(),
            WindowStyle = ProcessWindowStyle.Hidden
        });
        await Task.Delay(300);
        Close();
    }

    /// <summary>
    /// Protejează fișierele utilizatorului: un folder de sistem sau personal (rădăcina unei unități, profilul,
    /// Documente, Desktop, Descărcări, Program Files, Windows etc.) sau un folder care le conține nu este
    /// acceptat niciodată. Instalarea într-un folder existent și nevid, fără o instalare Orizont, este refuzată,
    /// iar dezinstalarea șterge numai un folder în care există Orizont.exe.
    /// </summary>
    private static bool IsSafeInstallFolder(string path, bool forInstall)
    {
        string full;
        try
        {
            full = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }
        catch (Exception)
        {
            return false;
        }

        if (full.Length == 0) return false;
        var root = (Path.GetPathRoot(full) ?? string.Empty).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        if (string.Equals(root, full, StringComparison.OrdinalIgnoreCase)) return false;

        var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var protectedFolders = new List<string>
        {
            profile,
            string.IsNullOrWhiteSpace(profile) ? string.Empty : Path.Combine(profile, "Downloads"),
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
            Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            Environment.GetFolderPath(Environment.SpecialFolder.Windows),
            Environment.GetFolderPath(Environment.SpecialFolder.System)
        };
        foreach (var candidate in protectedFolders.Where(item => !string.IsNullOrWhiteSpace(item)))
        {
            var folder = candidate.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (string.Equals(folder, full, StringComparison.OrdinalIgnoreCase)) return false;
            // Un folder-părinte al unui folder protejat (de exemplu C:\Users) nu este acceptat.
            if (folder.StartsWith(full + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) return false;
        }

        var hasOrizont = File.Exists(Path.Combine(full, "Orizont.exe"));
        if (!forInstall) return hasOrizont;
        if (hasOrizont || !Directory.Exists(full)) return true;
        return !Directory.EnumerateFileSystemEntries(full).Any();
    }

    private void CreateShortcuts(string destination, bool createDesktopShortcut)
    {
        var programs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), "Programs");
        Directory.CreateDirectory(programs);
        CreateShortcut(Path.Combine(programs, "Orizont RSS.lnk"), Path.Combine(destination, "Orizont.exe"), destination, "Orizont RSS");
        CreateShortcut(Path.Combine(programs, $"{_texts.UninstallShortcutName}.lnk"), Path.Combine(destination, "OrizontSetup.exe"), destination, _texts.UninstallShortcutName, "/uninstall");
        if (createDesktopShortcut)
        {
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            CreateShortcut(Path.Combine(desktop, "Orizont RSS.lnk"), Path.Combine(destination, "Orizont.exe"), destination, "Orizont RSS");
        }
    }

    private void CreateShortcut(string shortcutPath, string targetPath, string workingDirectory, string description, string arguments = "")
    {
        var shellType = Type.GetTypeFromProgID("WScript.Shell") ?? throw new InvalidOperationException(_texts.WindowsScriptHostUnavailable);
        dynamic shell = Activator.CreateInstance(shellType) ?? throw new InvalidOperationException(_texts.ShortcutCreationFailed);
        dynamic shortcut = shell.CreateShortcut(shortcutPath);
        shortcut.TargetPath = targetPath;
        shortcut.WorkingDirectory = workingDirectory;
        shortcut.Arguments = arguments;
        shortcut.Description = description;
        shortcut.IconLocation = targetPath;
        shortcut.Save();
    }

    private static void DeleteShortcuts()
    {
        var programs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), "Programs");
        foreach (var name in new[] { "Orizont RSS.lnk" }.Concat(InstallerLanguages.UninstallShortcutNames))
        {
            var path = Path.Combine(programs, name);
            if (File.Exists(path)) File.Delete(path);
        }
        var desktopShortcut = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Orizont RSS.lnk");
        if (File.Exists(desktopShortcut)) File.Delete(desktopShortcut);
    }

    private void ApplyTexts()
    {
        var uninstall = _uninstallMode;
        Title = uninstall ? _texts.UninstallTitle : _texts.InstallTitle;
        TitleText.Text = uninstall ? _texts.UninstallTitle : _texts.InstallTitle;
        IntroText.Text = uninstall ? _texts.UninstallIntro : _texts.InstallIntro;
        InstallFolderGroup.Header = _texts.FolderHeader;
        InstallFolderGroup.SetValue(AutomationProperties.NameProperty, _texts.FolderHeader);
        BrowseButton.Content = _texts.BrowseButton;
        BrowseButton.SetValue(AutomationProperties.NameProperty, _texts.BrowseButton);
        DesktopShortcutCheckBox.Content = _texts.DesktopShortcut;
        DesktopShortcutCheckBox.SetValue(AutomationProperties.NameProperty, _texts.DesktopShortcut);
        DesktopShortcutCheckBox.SetValue(AutomationProperties.HelpTextProperty, _texts.DesktopShortcut);
        DataNoticeText.Text = uninstall ? _texts.UninstallDataNotice : _texts.DataNotice;
        PrimaryButton.Content = uninstall ? _texts.UninstallButton : _texts.InstallButton;
        CancelButton.Content = _texts.CancelButton;
        PrimaryButton.SetValue(AutomationProperties.NameProperty, PrimaryButton.Content);
        CancelButton.SetValue(AutomationProperties.NameProperty, _texts.CancelButton);
        InstallPathBox.SetValue(AutomationProperties.NameProperty, _texts.FolderHeader);
        InstallPathBox.SetValue(AutomationProperties.HelpTextProperty, _texts.FolderHeader);
        StatusBarControl.SetValue(AutomationProperties.NameProperty, uninstall ? _texts.UninstallTitle : _texts.InstallTitle);
    }

    private void SetStatus(string message)
    {
        StatusText.Text = message;
        StatusText.SetValue(AutomationProperties.NameProperty, $"{(_uninstallMode ? _texts.UninstallTitle : _texts.InstallTitle)}: {message}");
        if (UIElementAutomationPeer.CreatePeerForElement(StatusText) is FrameworkElementAutomationPeer peer)
        {
            peer.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }
    }
}

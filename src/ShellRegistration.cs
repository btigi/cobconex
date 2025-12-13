using System.Diagnostics;
using System.Security.Principal;
using System.Windows;
using Microsoft.Win32;

namespace cobconex;

static class ShellRegistration
{
    private const string Extension = ".cob";
    private const string MenuName = "Extract";
    private const string MenuIcon = "shell32.dll,45";

    public static void Register()
    {
        if (!IsAdministrator())
        {
            RestartAsAdmin("--register");
            return;
        }

        try
        {
            var exePath = Process.GetCurrentProcess().MainModule?.FileName 
                ?? throw new InvalidOperationException("Could not determine executable path.");

            var command = $"\"{exePath}\" \"%1\"";

            // Create registry keys under SystemFileAssociations
            var sysAssocPath = $@"SystemFileAssociations\{Extension}\shell\{MenuName}";
            
            using var extractKey = Registry.ClassesRoot.CreateSubKey(sysAssocPath);
            if (extractKey == null)
                throw new InvalidOperationException("Failed to create registry key.");

            extractKey.SetValue("", MenuName);
            extractKey.SetValue("Icon", MenuIcon);

            using var commandKey = extractKey.CreateSubKey("command");
            if (commandKey == null)
                throw new InvalidOperationException("Failed to create command registry key.");

            commandKey.SetValue("", command);

            MessageBox.Show(
                $"Successfully registered '{MenuName}' context menu for {Extension} files.",
                "cobconex - Registration Complete",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to register shell extension:\n\n{ex.Message}",
                "cobconex - Registration Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    public static void Unregister()
    {
        if (!IsAdministrator())
        {
            RestartAsAdmin("--unregister");
            return;
        }

        try
        {
            var extractKeyPath = $@"SystemFileAssociations\{Extension}\shell\{MenuName}";
            
            // Try to delete the Extract key
            Registry.ClassesRoot.DeleteSubKeyTree(extractKeyPath, throwOnMissingSubKey: false);

            // Clean up empty parent keys
            CleanupEmptyKeys($@"SystemFileAssociations\{Extension}\shell");
            CleanupEmptyKeys($@"SystemFileAssociations\{Extension}");

            MessageBox.Show(
                $"Successfully unregistered '{MenuName}' context menu for {Extension} files.",
                "cobconex - Unregistration Complete",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to unregister shell extension:\n\n{ex.Message}",
                "cobconex - Unregistration Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private static void CleanupEmptyKeys(string keyPath)
    {
        try
        {
            using var key = Registry.ClassesRoot.OpenSubKey(keyPath);
            if (key != null && key.SubKeyCount == 0 && key.ValueCount == 0)
            {
                Registry.ClassesRoot.DeleteSubKey(keyPath, throwOnMissingSubKey: false);
            }
        }
        catch
        {
            // Ignore cleanup errors
        }
    }

    private static bool IsAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    private static void RestartAsAdmin(string argument)
    {
        var exePath = Process.GetCurrentProcess().MainModule?.FileName;
        if (exePath == null)
        {
            MessageBox.Show(
                "Could not determine executable path for elevation.",
                "cobconex - Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            return;
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = exePath,
            Arguments = argument,
            UseShellExecute = true,
            Verb = "runas"
        };

        try
        {
            Process.Start(startInfo);
        }
        catch (System.ComponentModel.Win32Exception)
        {
            // User cancelled UAC prompt
            MessageBox.Show(
                "Administrator privileges are required to modify shell extensions.",
                "cobconex - Elevation Required",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }
}


using System.IO;
using System.Linq;
using System.Windows;

namespace cobconex;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            MessageBox.Show(
                "Usage: Drag and drop a COB file onto the application, or use from the context menu.\n\n" +
                "Supported formats: .cob\n\n" +
                "Commands:\n" +
                "  --register     Add 'Extract' to the context menu for .cob files\n" +
                "  --unregister   Remove 'Extract' from the context menu",
                "cobconex",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        // Handle registration commands
        var command = args[0].ToLowerInvariant();
        if (command == "--register")
        {
            ShellRegistration.Register();
            return;
        }
        if (command == "--unregister")
        {
            ShellRegistration.Unregister();
            return;
        }

        var filePath = args[0].Trim('"');
        
        if (!File.Exists(filePath))
        {
            MessageBox.Show(
                $"File not found:\n{filePath}",
                "cobconex - Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            return;
        }

        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        string[] supportedExtensions = [".cob"];
        
        if (!supportedExtensions.Contains(extension))
        {
            MessageBox.Show(
                $"Unsupported file type: {extension}\n\nSupported formats: {string.Join(", ", supportedExtensions)}",
                "cobconex - Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            return;
        }

        var app = new Application();
        var window = new MainWindow(filePath);
        app.Run(window);
    }
}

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
                "Usage: Drag and drop an COB file onto the application, or use from the context menu.\n\n" +
                "Supported formats: .cob",
                "cobconex",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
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

using System.Configuration;
using System.Data;
using System.Windows;

namespace FlipClockScreensaver;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        string[] args = e.Args;

        if (args.Length > 0)
        {
            string firstArgument = args[0].ToLowerInvariant().Trim();
            string? secondArgument = null;

            // Handle cases where arguments are separated by colon, e.g., /c:1234567
            if (firstArgument.Length > 2)
            {
                secondArgument = firstArgument.Substring(3).Trim();
                firstArgument = firstArgument.Substring(0, 2);
            }
            else if (args.Length > 1)
            {
                secondArgument = args[1];
            }

            if (firstArgument == "/c")
            {
                // Configuration mode
                // Show configuration window (Not implemented yet, just exit for now or show a message)
                MessageBox.Show("This screensaver has no options that you can set.", "Flip Clock Screensaver", MessageBoxButton.OK, MessageBoxImage.Information);
                Application.Current.Shutdown();
            }
            else if (firstArgument == "/p")
            {
                // Preview mode
                // Second argument is the window handle of the preview window
                if (secondArgument != null)
                {
                    // For simplicity, just show the main window in preview mode but normally we'd dock it to the preview handle.
                    // A true implementation uses Win32 API SetParent to embed it in the preview pane.
                    MainWindow window = new MainWindow();
                    window.Show();
                }
            }
            else if (firstArgument == "/s")
            {
                // Full screen mode
                ShowScreensaver();
            }
            else
            {
                // Default to normal launch if argument is not recognized
                ShowScreensaver();
            }
        }
        else
        {
            // No arguments, just show the screensaver normally (e.g. double clicked)
            ShowScreensaver();
        }
    }

    private void ShowScreensaver()
    {
        MainWindow window = new MainWindow();
        window.Show();
    }
}

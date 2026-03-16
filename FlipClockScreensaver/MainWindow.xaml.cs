using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FlipClockScreensaver;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private Point? _lastMousePosition;

    private System.Windows.Threading.DispatcherTimer _timer;

    public MainWindow()
    {
        InitializeComponent();

        // Initialize timer to update clock
        _timer = new System.Windows.Threading.DispatcherTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += Timer_Tick;
        _timer.Start();

        // Initial update
        UpdateClock();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        UpdateClock();
    }

    private void UpdateClock()
    {
        DateTime now = DateTime.Now;
        HoursText.Text = now.ToString("HH");
        MinutesText.Text = now.ToString("mm");
        SecondsText.Text = now.ToString("ss");
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void Window_MouseDown(object sender, MouseButtonEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void Window_MouseMove(object sender, MouseEventArgs e)
    {
        Point currentPosition = e.GetPosition(this);

        if (_lastMousePosition == null)
        {
            _lastMousePosition = currentPosition;
        }
        else
        {
            // Allow a small threshold of movement to prevent false positives
            if (Math.Abs(_lastMousePosition.Value.X - currentPosition.X) > 5 ||
                Math.Abs(_lastMousePosition.Value.Y - currentPosition.Y) > 5)
            {
                Application.Current.Shutdown();
            }
        }
    }
}
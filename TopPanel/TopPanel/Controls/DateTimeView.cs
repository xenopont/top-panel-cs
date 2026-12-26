using System.Globalization;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace TopPanel.Controls;

public partial class DateTimeView
{
    private readonly DispatcherQueueTimer _timer;

    private long _lastTick = 0;
    private const int GuardMs = 25;

    public DateTimeView()
    {
        InitializeComponent();
        
        _timer = DispatcherQueue.CreateTimer();
        _timer.IsRepeating = false;
        _timer.Tick += (_, _) => OnTimerTick();

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }
    
    private void OnLoaded(object sender, RoutedEventArgs e) => OnTimerTick();
    
    private void OnUnloaded(object sender, RoutedEventArgs e) => _timer.Stop();

    private void OnTimerTick()
    {
        var now = DateTimeOffset.Now;
        var text = now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        if (DateTimeTextBlock.Text != text)
        {
            DateTimeTextBlock.Text = text;
        }

        var msIntoSecond = now.Ticks % TimeSpan.TicksPerSecond / (double)TimeSpan.TicksPerMillisecond;
        var delayMs = 1000.0 - msIntoSecond + GuardMs;

        _timer.Interval = TimeSpan.FromMilliseconds(delayMs);
        _timer.Start();
    }
}

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace LocalAssetSearch.Services;

/// <summary>
/// 给任意 <see cref="ScrollViewer"/> 用的平滑滚轮：
/// 每个 delta 先换算成一小段目标位移，再由 16ms 定时器缓动追上去，
/// 参数和主界面结果列表的滚动一致（每个 delta 0.7px、60% 收敛、单帧最多 24px）。
/// </summary>
public sealed class SmoothScroller
{
    private readonly ScrollViewer _viewer;
    private readonly double _sensitivity;
    private readonly DispatcherTimer _timer;
    private double _target;
    private double _anim;
    private bool _animating;

    public SmoothScroller(ScrollViewer viewer, double sensitivity = 0.7)
    {
        _viewer = viewer;
        _sensitivity = sensitivity;
        _timer = new DispatcherTimer(DispatcherPriority.Render)
        {
            Interval = TimeSpan.FromMilliseconds(16),
        };
        _timer.Tick += (_, _) => Tick();
    }

    public void HandleWheel(MouseWheelEventArgs e)
    {
        if (e.Delta == 0 || _viewer.ScrollableHeight <= 0) return;
        e.Handled = true;

        if (!_animating)
        {
            _target = _viewer.VerticalOffset;
            _anim = _target;
        }
        _target = Math.Clamp(_target - e.Delta * _sensitivity, 0, _viewer.ScrollableHeight);
        _animating = true;
        if (!_timer.IsEnabled) _timer.Start();
    }

    private void Tick()
    {
        _target = Math.Clamp(_target, 0, _viewer.ScrollableHeight);
        var diff = _target - _anim;
        if (Math.Abs(diff) < 0.5)
        {
            _anim = _target;
            _viewer.ScrollToVerticalOffset(_anim);
            _timer.Stop();
            _animating = false;
            return;
        }

        var step = Math.Clamp(diff * 0.6, -24, 24);
        if (Math.Abs(diff) < 8) step = diff;
        _anim += step;
        _viewer.ScrollToVerticalOffset(_anim);
    }
}

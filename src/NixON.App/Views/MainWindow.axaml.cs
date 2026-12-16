using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using LibVLCSharp.Shared;
using NixON.ViewModels;

namespace NixON.Views;

public partial class MainWindow : Window
{
    private LibVLC? _libVlc;
    private MediaPlayer? _mediaPlayer;

    public MainWindow()
    {
        InitializeComponent();
        Opened += async (_, _) => await PlayIntroAsync();
        Closed += (_, _) => DisposeIntroPlayer();
        DataContextChanged += (_, _) =>
        {
            if (DataContext is MainWindowViewModel viewModel)
            {
                viewModel.PropertyChanged += async (_, args) =>
                {
                    if (args.PropertyName == nameof(MainWindowViewModel.SelectedPage))
                    {
                        PageContent.Opacity = 0.55;
                        await Task.Delay(35);
                        PageContent.Opacity = 1;
                    }
                };
            }
        };
    }

    private void OnSidebarPointerEntered(object? sender, PointerEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel)
            viewModel.SetSidebarExpanded(true);
    }

    private void OnSidebarPointerExited(object? sender, PointerEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel)
            viewModel.SetSidebarExpanded(false);
    }

    private async Task PlayIntroAsync()
    {
        var introPath = Path.Combine(AppContext.BaseDirectory, "Assets", "nixon-intro.mp4");

        try
        {
            if (!File.Exists(introPath))
                throw new FileNotFoundException("The bundled NixON intro video was not found.", introPath);

            Core.Initialize();
            _libVlc = new LibVLC("--no-audio", "--quiet", "--no-video-title-show");
            _mediaPlayer = new MediaPlayer(_libVlc) { Volume = 0 };
            IntroVideoView.MediaPlayer = _mediaPlayer;

            var finished = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            EventHandler<EventArgs> endedHandler = (_, _) =>
                Dispatcher.UIThread.Post(() => finished.TrySetResult(true));
            EventHandler<EventArgs> errorHandler = (_, _) =>
                Dispatcher.UIThread.Post(() => finished.TrySetResult(false));

            _mediaPlayer.EndReached += endedHandler;
            _mediaPlayer.EncounteredError += errorHandler;

            using var media = new Media(_libVlc, new Uri(introPath));
            if (!_mediaPlayer.Play(media))
                throw new InvalidOperationException("LibVLC could not start the NixON intro.");

            var completedNormally = await finished.Task.WaitAsync(TimeSpan.FromSeconds(20));
            _mediaPlayer.EndReached -= endedHandler;
            _mediaPlayer.EncounteredError -= errorHandler;

            if (!completedNormally)
                throw new InvalidOperationException("The NixON intro playback reported an error.");

            IntroVideoView.IsVisible = false;
            await FadeOutIntroAsync();
        }
        catch
        {
            IntroVideoView.IsVisible = false;
            SplashFallback.IsVisible = true;
            await PlayFallbackIntroAsync();
        }
    }

    private async Task FadeOutIntroAsync()
    {
        SplashOverlay.Opacity = 0;
        await Task.Delay(400);
        SplashOverlay.IsVisible = false;
        _mediaPlayer?.Stop();
    }

    private async Task PlayFallbackIntroAsync()
    {
        const int durationMs = 2600;
        const int frameDelayMs = 26;
        var frames = durationMs / frameDelayMs;

        for (var frame = 0; frame <= frames; frame++)
        {
            SplashProgress.Width = 150d * frame / frames;
            await Task.Delay(frameDelayMs);
        }

        await FadeOutIntroAsync();
    }

    private void DisposeIntroPlayer()
    {
        IntroVideoView.MediaPlayer = null;
        _mediaPlayer?.Stop();
        _mediaPlayer?.Dispose();
        _mediaPlayer = null;
        _libVlc?.Dispose();
        _libVlc = null;
    }
}

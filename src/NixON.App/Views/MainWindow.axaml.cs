using Avalonia.Controls;
using Avalonia.Input;
using NixON.ViewModels;

namespace NixON.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Opened += async (_, _) => await PlayIntroAsync();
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
        // The opening sequence lasts three seconds, including its final fade.
        const int animationDurationMs = 2600;
        const int frameDelayMs = 26;
        var frames = animationDurationMs / frameDelayMs;

        for (var frame = 0; frame <= frames; frame++)
        {
            SplashProgress.Width = 150d * frame / frames;
            await Task.Delay(frameDelayMs);
        }

        SplashOverlay.Opacity = 0;
        await Task.Delay(400);
        SplashOverlay.IsVisible = false;
    }
}

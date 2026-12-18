using Avalonia.Controls;
using NixON.ViewModels;

namespace NixON.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Opened += (_, _) =>
        {
            if (DataContext is MainWindowViewModel viewModel)
                viewModel.StartMonitoring();
        };
        Closed += (_, _) =>
        {
            if (DataContext is MainWindowViewModel viewModel)
                viewModel.StopMonitoring();
        };
    }
}

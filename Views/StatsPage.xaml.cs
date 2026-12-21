using Myst3ry.ViewModels;

namespace Myst3ry.Views;

public partial class StatsPage : ContentPage
{
    private readonly StatsViewModel _viewModel;

    public StatsPage(StatsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _viewModel.Refresh();
    }

    private async void OnClearClicked(object? sender, EventArgs e)
    {
        bool clear = await DisplayAlert("Clear history?",
            "This permanently deletes all saved games and statistics.",
            "Clear", "Cancel");

        if (clear)
            _viewModel.ClearStats();
    }
}

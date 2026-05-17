using Travel_Journal.ViewModels;
namespace Travel_Journal.Views;
public partial class EntriesPage : ContentPage
{
    private readonly EntriesViewModel vm;
    public EntriesPage(EntriesViewModel viewModel)
    {
        InitializeComponent();
        vm = viewModel;
        BindingContext = vm;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await vm.LoadAsync();
    }
}
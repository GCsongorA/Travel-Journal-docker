using Travel_Journal.ViewModels;
namespace Travel_Journal.Views;
public partial class EntryDetailPage : ContentPage
{
    private async void OnTestApiClicked(object sender, EventArgs e)
    {
        try
        {
            var client = new HttpClient();
            var result = await client.GetStringAsync("http://10.0.2.2:5050/api/journal");
            await DisplayAlert("API OK", $"Response received: {result.Length} chars", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("API FAILED", ex.Message, "OK");
        }
    }
    public EntryDetailPage(EntryDetailViewModel vm)
    {

        InitializeComponent();
        BindingContext = vm;
    }
}
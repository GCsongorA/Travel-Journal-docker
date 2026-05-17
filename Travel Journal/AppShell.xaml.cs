using Travel_Journal.Views;
namespace Travel_Journal
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("entrydetail", typeof(EntryDetailPage));
            Routing.RegisterRoute("map", typeof(MapPage));
        }
    }
}
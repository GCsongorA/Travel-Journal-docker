using Mapsui;
using Mapsui.Extensions;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Styles;
using Mapsui.UI.Maui;
using Travel_Journal.Models;
using Travel_Journal.Services;
using Color = Mapsui.Styles.Color;

namespace Travel_Journal.Views;

public partial class MapPage : ContentPage
{
    private readonly IJournalApi api;

    public MapPage(IJournalApi apiService)
    {
        InitializeComponent();
        api = apiService;

        LoadMapAsync();
    }

    private async void LoadMapAsync()
    {
        var mapControl = new MapControl();
        mapControl.Map?.Layers.Add(Mapsui.Tiling.OpenStreetMap.CreateTileLayer());

        mapControl.Map?.Widgets.Add(new Mapsui.Widgets.ScaleBar.ScaleBarWidget(mapControl.Map)
        {
            TextAlignment = Mapsui.Widgets.Alignment.Center,
            HorizontalAlignment = Mapsui.Widgets.HorizontalAlignment.Center,
            VerticalAlignment = Mapsui.Widgets.VerticalAlignment.Top
        });

        mapControl.Map?.Widgets.Add(new Mapsui.Widgets.ButtonWidgets.ZoomInOutWidget
        {
            Margin = new MRect(20, 40)
        });

        Location? currentLocation = await GetCurrentLocationAsync();
        if (currentLocation != null)
        {
            var currentPos = SphericalMercator.FromLonLat(currentLocation.Longitude, currentLocation.Latitude).ToMPoint();
            mapControl.Map.Navigator.CenterOn(currentPos);
            mapControl.Map.Navigator.ZoomTo(2000000);

            var currentLocationLayer = new MemoryLayer("Current Location");
            var currentFeature = new PointFeature(currentPos);
            currentFeature.Styles.Add(new SymbolStyle
            {
                SymbolScale = 0.7,
                Fill = new Mapsui.Styles.Brush(Color.Blue),
                Outline = new Pen(Color.White, 2),
                SymbolType = SymbolType.Ellipse
            });
            currentLocationLayer.Features = new[] { currentFeature };
            mapControl.Map.Layers.Add(currentLocationLayer);
        }

        var entries = await api.GetEntriesAsync();
        var pinLayer = new MemoryLayer("Entry Pins");
        var features = new List<IFeature>();

        foreach (var entry in entries)
        {
            if (entry.Latitude is not double lat || entry.Longitude is not double lon)
                continue;
            if (lat == 0 && lon == 0)
                continue;

            var worldPos = SphericalMercator.FromLonLat(lon, lat);
            var feature = new PointFeature(worldPos)
            {
                Data = entry
            };

            feature.Styles.Add(new SymbolStyle
            {
                SymbolScale = 0.6,
                Fill = new Mapsui.Styles.Brush(Color.Red),
                SymbolType = SymbolType.Ellipse
            });

            features.Add(feature);
        }

        pinLayer.Features = features;
        mapControl.Map.Layers.Add(pinLayer);

        mapControl.MapPointerPressed += async (s, e) =>
        {
            var mapInfo = mapControl.GetMapInfo(e.ScreenPosition, mapControl.Map.Layers);
            if (mapInfo?.Feature?.Data is JournalEntry clickedEntry)
            {
                await Shell.Current.GoToAsync($"entrydetail?id={clickedEntry.Id}");
            }
        };

        Content = mapControl;
    }

    private async Task<Location?> GetCurrentLocationAsync()
    {
        try
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            }

            if (status != PermissionStatus.Granted)
            {
                return null;
            }

            var location = await Geolocation.GetLastKnownLocationAsync();
            if (location == null)
            {
                location = await Geolocation.GetLocationAsync(new GeolocationRequest
                {
                    DesiredAccuracy = GeolocationAccuracy.Medium,
                    Timeout = TimeSpan.FromSeconds(10)
                });
            }

            return location;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Location Error", $"Unable to get current location: {ex.Message}", "OK");
            return null;
        }
    }
}

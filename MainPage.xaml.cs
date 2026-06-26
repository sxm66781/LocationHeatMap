using LocationHeatMapApp.Models;
using LocationHeatMapApp.Services;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace LocationHeatMapApp;

public partial class MainPage : ContentPage
{
    private readonly LocationDatabase _database = new();

    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadSavedLocationsAsync();
        await CenterMapOnUserAsync();
    }

    private async Task CenterMapOnUserAsync()
    {
        try
        {
            PermissionStatus status =
                await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
                return;

            Location? location = await Geolocation.GetLastKnownLocationAsync();

            location ??= await Geolocation.GetLocationAsync(
                new GeolocationRequest
                {
                    DesiredAccuracy = GeolocationAccuracy.High,
                    Timeout = TimeSpan.FromSeconds(10)
                });

            if (location == null)
                return;

            LocationMap.MoveToRegion(
                MapSpan.FromCenterAndRadius(
                    new Location(location.Latitude, location.Longitude),
                    Distance.FromKilometers(1)
                ));
        }
        catch
        {
            await DisplayAlert("Location Error", "Unable to access your location.", "OK");
        }
    }

    private async void OnSaveLocationClicked(object sender, EventArgs e)
    {
        try
        {
            PermissionStatus status =
                await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
            {
                await DisplayAlert("Permission Needed", "Location permission is required.", "OK");
                return;
            }

            Location? location = await Geolocation.GetLocationAsync(
                new GeolocationRequest
                {
                    DesiredAccuracy = GeolocationAccuracy.High,
                    Timeout = TimeSpan.FromSeconds(10)
                });

            if (location == null)
            {
                await DisplayAlert("Error", "Location not found.", "OK");
                return;
            }

            LocationRecord record = new()
            {
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                CreatedAt = DateTime.Now
            };

            await _database.SaveLocationAsync(record);
            await LoadSavedLocationsAsync();

            LocationMap.MoveToRegion(
                MapSpan.FromCenterAndRadius(
                    new Location(record.Latitude, record.Longitude),
                    Distance.FromKilometers(1)
                ));

            await DisplayAlert("Saved", "Current location saved successfully.", "OK");
        }
        catch
        {
            await DisplayAlert("Error", "Unable to save location.", "OK");
        }
    }

    private async void OnAddDemoPointClicked(object sender, EventArgs e)
    {
        Random random = new();

        LocationRecord demoLocation = new()
        {
            Latitude = -1.286389 + (random.NextDouble() - 0.5) * 0.02,
            Longitude = 36.817223 + (random.NextDouble() - 0.5) * 0.02,
            CreatedAt = DateTime.Now
        };

        await _database.SaveLocationAsync(demoLocation);
        await LoadSavedLocationsAsync();

        LocationMap.MoveToRegion(
            MapSpan.FromCenterAndRadius(
                new Location(demoLocation.Latitude, demoLocation.Longitude),
                Distance.FromKilometers(2)
            ));
    }

    private async void OnClearLocationsClicked(object sender, EventArgs e)
    {
        await _database.ClearLocationsAsync();

        LocationMap.MapElements.Clear();

        CounterLabel.Text = "Saved locations: 0";
    }

    private async Task LoadSavedLocationsAsync()
    {
        List<LocationRecord> locations = await _database.GetLocationsAsync();

        LocationMap.MapElements.Clear();

        foreach (LocationRecord location in locations)
        {
            Circle heatCircle = new()
            {
                Center = new Location(location.Latitude, location.Longitude),
                Radius = Distance.FromMeters(120),
                StrokeColor = Colors.Red,
                StrokeWidth = 2,
                FillColor = Color.FromRgba(255, 0, 0, 80)
            };

            LocationMap.MapElements.Add(heatCircle);
        }

        CounterLabel.Text = $"Saved locations: {locations.Count}";
    }
}
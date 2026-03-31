namespace CustomGPS;

public partial class MainPage : ContentPage
{
    private GeolocationRequest request;
    
    public MainPage()
    {
        InitializeComponent();
        request = new GeolocationRequest(GeolocationAccuracy.Default, TimeSpan.FromSeconds((10)));
    }

    async void UpdateLocation_OnClicked(object sender, EventArgs e)
    {
        Location location = await Geolocation.Default.GetLocationAsync(request);

        lblLong.Text = "Lon: " + location.Longitude.ToString();
        lblLatt.Text = "Lat: " + location.Latitude.ToString();

        var placemarks = await Geocoding.Default.GetPlacemarksAsync(location.Latitude, location.Longitude);
        var placemark = placemarks?.FirstOrDefault();
        
        lblAddress1.Text = placemark.SubThoroughfare + " " + placemark.Thoroughfare;
        lblAddress2.Text = placemark.Locality + " " + placemark.AdminArea + " " + placemark.PostalCode;
    }
}
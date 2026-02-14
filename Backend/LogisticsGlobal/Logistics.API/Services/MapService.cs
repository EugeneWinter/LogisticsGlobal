using System.Globalization;
using System.Text.Json;

namespace Logistics.API.Services
{
    public class MapService
    {
        private readonly HttpClient _httpClient;

        public MapService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "LogisticsStudentProject/1.0");
        }

        public async Task<(double Lat, double Lon)?> GetCoordinatesAsync(string city)
        {
            try
            {
                var url = $"https://nominatim.openstreetmap.org/search?q={city}&format=json&limit=1";
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    if (root.GetArrayLength() > 0)
                    {
                        var element = root[0];
                        var lat = double.Parse(element.GetProperty("lat").GetString()!, CultureInfo.InvariantCulture);
                        var lon = double.Parse(element.GetProperty("lon").GetString()!, CultureInfo.InvariantCulture);
                        return (lat, lon);
                    }
                }
            }
            catch
            {
            }
            return null;
        }

        public async Task<double?> CalculateDistanceAsync(string fromCity, string toCity)
        {
            var coordsFrom = await GetCoordinatesAsync(fromCity);
            var coordsTo = await GetCoordinatesAsync(toCity);

            if (coordsFrom == null || coordsTo == null)
            {
                return null;
            }

            return CalculateHaversineDistance(coordsFrom.Value.Lat, coordsFrom.Value.Lon, coordsTo.Value.Lat, coordsTo.Value.Lon);
        }

        private double CalculateHaversineDistance(double lat1, double lon1, double lat2, double lon2)
        {
            var R = 6371;
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            var distance = R * c;

            return Math.Round(distance * 1.3, 2);
        }

        private double ToRadians(double angle) => angle * Math.PI / 180.0;
    }
}
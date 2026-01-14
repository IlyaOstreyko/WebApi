using System.Text.Json.Serialization;

namespace WebApp2.ModelsForJSON
{
    public class СoordinatesForGeom
    {
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }
        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
        public СoordinatesForGeom(double latitude, double longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }

        public override string ToString()
        {
            return $"Point(Latitude: {Latitude}, Longitude: {Longitude})";
        }
    }
}

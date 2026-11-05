namespace RazorViewsProject.Models
{
    public class CityWeather
    {
        internal string CityUniqueCode { get;set; }
        internal string CityName { get;set; }
        internal DateTime? DateAndTime { get;set; }
        internal int TemperatureFahrenheit;
    }
}

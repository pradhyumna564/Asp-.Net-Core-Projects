namespace Entities
{
    /// <summary>
    /// Represents a country entity with an ID and name.
    /// </summary>
    public class Country
    {
        public Guid CountryID { get; set; }
        public string? CountryName { get; set; }
    }
}

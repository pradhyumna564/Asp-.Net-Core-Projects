using System.ComponentModel.DataAnnotations;

namespace Entities
{
    /// <summary>
    /// Represents a country entity with an ID and name.
    /// </summary>
    public class Country
    {
        [Key]
        public Guid CountryID { get; set; }
        public string? CountryName { get; set; }
    }
}

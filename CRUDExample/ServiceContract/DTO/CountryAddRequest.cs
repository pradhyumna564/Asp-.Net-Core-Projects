using System;
using Entities;

namespace ServiceContract.DTO
{
    /// <summary>
    /// Represents the request DTO for adding a new country, containing the country name.
    /// </summary>
    public class CountryAddRequest
    {
        public string? CountryName { get; set; }

        public Country ToCountry()
        {
            return new Country
            {
                CountryName = CountryName,
            };
        }
    }
}

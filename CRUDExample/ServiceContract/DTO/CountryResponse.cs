using System;
using Entities;

namespace ServiceContract.DTO
{

    /// <summary>
    /// Represents the response DTO for a country, containing its ID and name.
    /// </summary>
    public class CountryResponse
    {
        public Guid CountryID { get; set; }
        public string? CountryName { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj == null) return false;

            if (obj.GetType() != typeof(CountryResponse)) return false;

            CountryResponse country = (CountryResponse)obj;
            return CountryID == country.CountryID && CountryName == country.CountryName;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }

    /// <summary>
    /// Extension methods for converting Country entities to CountryResponse DTOs.
    /// </summary>
    public static class CountryAddResponseExtensions
    {
        public static CountryResponse ToCountryAddResponse(this Country country)
        {
            return new CountryResponse
            {
                CountryID = country.CountryID,
                CountryName = country.CountryName,
            };
        }
    }
}

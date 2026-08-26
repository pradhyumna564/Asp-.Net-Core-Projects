using ServiceContract;
using Entities;
using ServiceContract.DTO;
using System.CodeDom.Compiler;

namespace Services
{
    /// <summary>
    /// Represents a service for managing countries, providing methods to add and retrieve country information.
    /// </summary>
    public class CountriesService : ICountriesService
    {
        private readonly List<Country> _countries;
        public CountriesService()
        {
            _countries = new List<Country>();
        }

        public CountryResponse AddCountry(CountryAddRequest? countryAddRequest)
        {
            if (countryAddRequest == null)
            {
                throw new ArgumentNullException(nameof(countryAddRequest));
            }

            //Validation: CountryName can't be null
            if (countryAddRequest.CountryName == null)
            {
                throw new ArgumentException(nameof(countryAddRequest.CountryName));
            }

            //Validation: CountryName can't be duplicate
            if (_countries.Where(temp => temp.CountryName == countryAddRequest.CountryName).Count() > 0)
            {
                throw new ArgumentException("Given country name already exists");
            }

            //convert object from countryaddrequest to country
            Country? country = countryAddRequest.ToCountry();

            //generate new guid for countryid
            country.CountryID = Guid.NewGuid();

            //add country to list
            _countries.Add(country);

            return country.ToCountryAddResponse();
        }

        public List<CountryResponse> GetAllCountries()
        {
            return _countries.Select(country => country.ToCountryAddResponse()).ToList();
        }

        public CountryResponse? GetCountryByCountryID(Guid? countryID)
        {
            if (countryID == null) {
                throw new ArgumentNullException(nameof(countryID));
            }
            
            Country? country_response_from_list = _countries.FirstOrDefault(country=>country.CountryID == countryID);
            if(country_response_from_list == null)
            {
                return null;
            }
            return country_response_from_list?.ToCountryAddResponse();
        }
    }
}

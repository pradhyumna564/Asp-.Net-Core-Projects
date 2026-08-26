using ServiceContract.DTO;

namespace ServiceContract
{
    public interface ICountriesService
    {
        public CountryResponse AddCountry(CountryAddRequest? request);

        public List<CountryResponse> GetAllCountries();

        public CountryResponse? GetCountryByCountryID(Guid? countryID);
    }
}

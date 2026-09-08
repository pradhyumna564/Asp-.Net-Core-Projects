using ServiceContract.DTO;

namespace ServiceContract
{
    public interface ICountriesService
    {
        public Task<CountryResponse> AddCountry(CountryAddRequest? request);

        public Task<List<CountryResponse>> GetAllCountries();

        public Task<CountryResponse?> GetCountryByCountryID(Guid? countryID);
    }
}

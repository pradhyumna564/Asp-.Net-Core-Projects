using ServiceContract.DTO;
using Microsoft.AspNetCore.Http;

namespace ServiceContract
{
    public interface ICountriesService
    {
        /// <summary>
        /// Adds a new country to the database and returns the added country as a response.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<CountryResponse> AddCountry(CountryAddRequest? request);

        /// <summary>
        /// Gets all countries from the database.
        /// </summary>
        /// <returns></returns>
        public Task<List<CountryResponse>> GetAllCountries();

        /// <summary>
        /// Gets a country by its ID. Returns null if the country is not found.
        /// </summary>
        /// <param name="countryID"></param>
        /// <returns></returns>
        public Task<CountryResponse?> GetCountryByCountryID(Guid? countryID);

        /// <summary>
        /// Uploads countries from an Excel file and returns the number of countries added to the database.
        /// </summary>
        /// <param name="excelFile"></param>
        /// <returns></returns>
        public Task<int> UploadCountriesFromExcel(IFormFile excelFile);
    }
}

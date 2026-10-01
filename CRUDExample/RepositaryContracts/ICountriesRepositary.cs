using Entities;

namespace RepositaryContracts
{
    public interface ICountriesRepositary
    {
        /// <summary>
        ///     Gets all countries from the data source.
        /// </summary>
        /// <param name="country"></param>
        /// <returns>country</returns>
        Task<Country> AddCountry(Country country);

        /// <summary>
        ///    Gets all countries from the data source.
        /// </summary>
        /// <returns>List of countries</returns>
        public Task<List<Country>> GetAllCountries();

        /// <summary>
        ///   Gets a country by its ID from the data source.
        /// </summary>
        /// <param name="countryID"></param>
        /// <returns>Country or null if not found</returns>
        Task<Country?> GetCountryByCountryID(Guid? countryID);

        /// <summary>
        /// Returns a country object based on the given country id; otherwise, it returns null
        /// </summary>
        /// <param name="countryID">CountryID to search</param>
        /// <returns>Matching country or null</returns>
        Task<Country?> GetCountryByCountryName(string countryName);


    }
}

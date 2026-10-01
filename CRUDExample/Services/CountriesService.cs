using ServiceContract;
using Entities;
using ServiceContract.DTO;
using RepositaryContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;

namespace Services
{
    /// <summary>
    /// Represents a service for managing countries, providing methods to add and retrieve country information.
    /// </summary>
    public class CountriesService : ICountriesService
    {
        private readonly ICountriesRepositary _countriesRepositary;
        public CountriesService(ICountriesRepositary countriesRepositary)
        {
            _countriesRepositary = countriesRepositary;
        }

        public async Task<CountryResponse> AddCountry(CountryAddRequest? countryAddRequest)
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
            if(await _countriesRepositary.GetCountryByCountryName(countryAddRequest.CountryName) != null)
            {
                throw new ArgumentException("Given country name already exists");
            }

            //convert object from countryaddrequest to country
            Country? country = countryAddRequest.ToCountry();

            //generate new guid for countryid
            country.CountryID = Guid.NewGuid();

            //add country to list

            await _countriesRepositary.AddCountry(country);

            return country.ToCountryAddResponse();
        }

        public async Task<List<CountryResponse>> GetAllCountries()
        {
            return (await _countriesRepositary.GetAllCountries()).Select(country => country.ToCountryAddResponse()).ToList();
        }

        public async Task<CountryResponse?> GetCountryByCountryID(Guid? countryID)
        {
            if (countryID == null)
            {
                throw new ArgumentNullException(nameof(countryID));
            }

            Country? country_response_from_list = await _countriesRepositary.GetCountryByCountryID(countryID);
            if (country_response_from_list == null)
            {
                return null;
            }
            return country_response_from_list?.ToCountryAddResponse();
        }

        public async Task<int> UploadCountriesFromExcel(IFormFile excelFile)
        {
            MemoryStream memoryStream = new MemoryStream();
            await excelFile.CopyToAsync(memoryStream);
            int countriesCount = 0;

            using (ExcelPackage excel = new ExcelPackage(memoryStream))
            {
                ExcelWorksheet worksheet = excel.Workbook.Worksheets["Countries"];

                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++)
                {
                    string? cellValue = Convert.ToString(worksheet.Cells[row, 1]);

                    if (!string.IsNullOrEmpty(cellValue))
                    {
                        string? countryName = cellValue;
                        if(await _countriesRepositary.GetCountryByCountryName(countryName) == null)
                        {
                            Country country= new Country() { CountryName = countryName };
                            await _countriesRepositary.AddCountry(country);
                            countriesCount++;
                        }
                    }
                }
            }

            return countriesCount;
        }
    }
}

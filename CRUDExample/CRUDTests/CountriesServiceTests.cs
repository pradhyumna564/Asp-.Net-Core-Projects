using Entities;
using Microsoft.EntityFrameworkCore;
using RepositaryContracts;
using ServiceContract;
using Repositaries;
using ServiceContract.DTO;
using Services;
using Xunit;
using Reppositary;

namespace CRUDTests
{
    public class CountriesServiceTests
    {
        private readonly ICountriesService _countriesService;

        public CountriesServiceTests()
        {
            var dbContext = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().Options);
            ICountriesRepositary repository = new CountriesRepositary(dbContext);  // Create repository first
            _countriesService = new CountriesService(repository);  // Pass repository to service
        }

        [Fact]
        public async Task AddCountry_IsNull()
        {
            CountryAddRequest? request = null;

            await Assert.ThrowsAsync<ArgumentNullException>(async() =>
            {
                //Act
                await _countriesService.AddCountry(request);
            });
        }

        [Fact]
        public async Task AddCountry_CountryNameIsNull()
        {
            //Arrange
            CountryAddRequest? request = new CountryAddRequest() { CountryName = null };

            //Assert
            await Assert.ThrowsAsync<ArgumentException>(async() =>
            {
                //Act
                _countriesService.AddCountry(request);
            });
        }


        //When the CountryName is duplicate, it should throw ArgumentException
        [Fact]
        public async Task AddCountry_DuplicateCountryName()
        {
            //Arrange
            CountryAddRequest? request1 = new CountryAddRequest() { CountryName = "USA" };
            CountryAddRequest? request2 = new CountryAddRequest() { CountryName = "USA" };

            //Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                //Act
                await _countriesService.AddCountry(request1);
                await _countriesService.AddCountry(request2);
            });
        }


        //When you supply proper country name, it should insert (add) the country to the existing list of countries
        [Fact]
        public async Task AddCountry_ProperCountryDetails()
        {
            //Arrange
            CountryAddRequest? request = new CountryAddRequest() { CountryName = "Japan" };

            //Act
            CountryResponse response = await _countriesService.AddCountry(request);

            //Assert
            Assert.True(response.CountryID != Guid.Empty);
        }

        [Fact]
        public async Task GetCountryByCountryID_IsNull()
        {
            Guid? countryID = null;
            await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            {
                //Act
                _countriesService.GetCountryByCountryID(countryID);
            });
        }

        [Fact]
        public async Task GetCountryByCountryID_CountryNotFound()
        {
            //Arrange
            Guid? countryID = Guid.NewGuid();

            //Act
            CountryResponse? response = await _countriesService.GetCountryByCountryID(countryID);

            //Assert
            Assert.Null(response);
        }

        [Fact]
        public async Task GetCountryByCountryID_ValidCountryID()
        {
            //Arrange
            CountryAddRequest countryAddRequest = new CountryAddRequest() { CountryName = "India" };
            CountryResponse? addedCountry = await _countriesService.AddCountry(countryAddRequest);
            Guid? countryID = addedCountry.CountryID;

            //Act
            CountryResponse? response = await _countriesService.GetCountryByCountryID(countryID);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(countryID, response.CountryID);
        }
    }
}

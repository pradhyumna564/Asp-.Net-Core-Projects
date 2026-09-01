using ServiceContract;
using ServiceContract.DTO;
using Services;
using Xunit;

namespace CRUDTests
{
    public class CountriesServiceTests
    {
        private readonly ICountriesService _countriesService;

        public CountriesServiceTests()
        {
            _countriesService = new CountriesService(false);
        }

        [Fact]
        public void AddCountry_IsNull()
        {
            CountryAddRequest? request = null;

            Assert.Throws<ArgumentNullException>(() =>
            {
                //Act
                _countriesService.AddCountry(request);
            });
        }

        [Fact]
        public void AddCountry_CountryNameIsNull()
        {
            //Arrange
            CountryAddRequest? request = new CountryAddRequest() { CountryName = null };

            //Assert
            Assert.Throws<ArgumentException>(() =>
            {
                //Act
                _countriesService.AddCountry(request);
            });
        }


        //When the CountryName is duplicate, it should throw ArgumentException
        [Fact]
        public void AddCountry_DuplicateCountryName()
        {
            //Arrange
            CountryAddRequest? request1 = new CountryAddRequest() { CountryName = "USA" };
            CountryAddRequest? request2 = new CountryAddRequest() { CountryName = "USA" };

            //Assert
            Assert.Throws<ArgumentException>(() =>
            {
                //Act
                _countriesService.AddCountry(request1);
                _countriesService.AddCountry(request2);
            });
        }


        //When you supply proper country name, it should insert (add) the country to the existing list of countries
        [Fact]
        public void AddCountry_ProperCountryDetails()
        {
            //Arrange
            CountryAddRequest? request = new CountryAddRequest() { CountryName = "Japan" };

            //Act
            CountryResponse response = _countriesService.AddCountry(request);

            //Assert
            Assert.True(response.CountryID != Guid.Empty);
        }

        [Fact]
        public void GetCountryByCountryID_IsNull()
        {
            Guid? countryID = null;
            Assert.Throws<ArgumentNullException>(() =>
            {
                //Act
                _countriesService.GetCountryByCountryID(countryID);
            });
        }

        [Fact]
        public void GetCountryByCountryID_CountryNotFound()
        {
            //Arrange
            Guid? countryID = Guid.NewGuid();

            //Act
            CountryResponse? response = _countriesService.GetCountryByCountryID(countryID);

            //Assert
            Assert.Null(response);
        }

        [Fact]
        public void GetCountryByCountryID_ValidCountryID()
        {
            //Arrange
            CountryAddRequest countryAddRequest = new CountryAddRequest() { CountryName = "India" };
            CountryResponse? addedCountry = _countriesService.AddCountry(countryAddRequest);
            Guid? countryID = addedCountry.CountryID;

            //Act
            CountryResponse? response = _countriesService.GetCountryByCountryID(countryID);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(countryID, response.CountryID);
        }
    }
}

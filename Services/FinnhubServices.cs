using ServiceContracts;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace Services
{
    public class FinnhubServices : IFinnhubService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public FinnhubServices(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<Dictionary<string, object>?> GetCompanyProfile(string stockSymbol)
        {
            using (HttpClient httpClient = _httpClientFactory.CreateClient())
            {
                HttpRequestMessage httpRequest = new HttpRequestMessage()
                {
                    RequestUri = new Uri($"https://finnhub.io/api/v1/stock/profile2?symbol={stockSymbol}&token={_configuration["FinnhubToken"]}"),
                    Method = HttpMethod.Get,
                };

                HttpResponseMessage httpResponse = await httpClient.SendAsync(httpRequest);

                Stream responseStreamstream = await httpResponse.Content.ReadAsStreamAsync();

                StreamReader streamReader = new StreamReader(responseStreamstream);

                string responseContent = await streamReader.ReadToEndAsync();

                Dictionary<string, object>? companyProfile = JsonSerializer.Deserialize<Dictionary<string, object>>(responseContent);

                if (companyProfile == null)
                    throw new InvalidOperationException("No Response from finnhub server");

                if (companyProfile.ContainsKey("Error"))
                    throw new InvalidOperationException("No Response from finnhub server");

                return companyProfile;
            }
        }

        public async Task<Dictionary<string, object>?> GetStockPriceQuote(string stockSymbol)
        {
            using (HttpClient httpClient = _httpClientFactory.CreateClient())
            {
                HttpRequestMessage httpRequest = new HttpRequestMessage()
                {
                    RequestUri = new Uri($"https://finnhub.io/api/v1/quote?symbol={stockSymbol}&token={_configuration["FinnhubToken"]}"),
                    Method = HttpMethod.Get,
                };

                HttpResponseMessage httpResponse = await httpClient.SendAsync(httpRequest);

                Stream responseStream = await httpResponse.Content.ReadAsStreamAsync();

                StreamReader streamReader = new StreamReader(responseStream);   

                string responseContent = await streamReader.ReadToEndAsync();

                Dictionary<string, object>? stockData = JsonSerializer.Deserialize<Dictionary<string, object>>(responseContent);
                if (stockData == null)
                    throw new InvalidOperationException("No Response from finnhub server");

                if (stockData.ContainsKey("Error"))
                    throw new InvalidOperationException($"Error from finnhub server: {stockData["Error"]}");

                return stockData;
            }
        }
    }
}

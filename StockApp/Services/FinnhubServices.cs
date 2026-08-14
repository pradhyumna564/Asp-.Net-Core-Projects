using StockApp.ServiceContract;
using System.Text.Json;

namespace StockApp.Services
{
    public class FinnhubServices : IFinnhubService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public FinnhubServices(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<Dictionary<string, object>?> GetStockDataAsync(string stockSymbol)
        {
            using (HttpClient httpClient = _httpClientFactory.CreateClient())
            {
                HttpRequestMessage httpRequest = new HttpRequestMessage()
                {
                    RequestUri = new Uri($"https://finnhub.io/api/v1/quote?symbol={stockSymbol}&token=d9ut4u1r01qv408i2bugd9ut4u1r01qv408i2bv0"),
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

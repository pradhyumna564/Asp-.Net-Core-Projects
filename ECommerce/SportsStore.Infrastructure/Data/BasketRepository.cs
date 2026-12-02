using SportsStore.Core.Entities;
using SportsStore.Core.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;

namespace SportsStore.Infrastructure.Data
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDistributedCache _cache;
        public BasketRepository(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task<CustomerBasket> GetBasketAsync(string basketId)
        {
            var json = await _cache.GetStringAsync(basketId);
            if(json.IsNullOrEmpty())
            {
                return null;
            }
            return JsonSerializer.Deserialize<CustomerBasket>(json);
        }

        public async Task<CustomerBasket> UpdateBasketAsync(CustomerBasket basket)
        {
            var json = JsonSerializer.Serialize(basket);
            var options = new DistributedCacheEntryOptions { 
                SlidingExpiration = TimeSpan.FromDays(30)
            };
            await _cache.SetStringAsync(basket.Id, json, options);
            return await GetBasketAsync(basket.Id);
        }

        public async Task<bool> DeleteBasketAsync(string basketId)
        {
            await _cache.RemoveAsync(basketId);
            return true;
        }
    }
}

using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.eShopWeb.ApplicationCore.Interfaces;

public interface IBasketService
{
    public Task TransferBasketAsync(string anonymousId, string userName);
    public Task AddItemToBasket(int basketId, int catalogItemId, decimal price, int quantity = 1);
    public Task SetQuantities(int basketId, Dictionary<string, int> quantities);
    public Task DeleteBasketAsync(int basketId);
}

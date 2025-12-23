using System.Threading.Tasks;
using Microsoft.eShopWeb.Web.Pages.Basket;

namespace Microsoft.eShopWeb.Web.Interfaces;

public interface IBasketViewModelService
{
    public Task<BasketViewModel> GetOrCreateBasketForUser(string userName);
}

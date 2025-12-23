using System.Collections.Generic;
using System.Threading.Tasks;
using BlazorShared.Models;

namespace BlazorShared.Interfaces;

public interface ICatalogBrandService
{
    public Task<List<CatalogBrand>> List();
    public Task<CatalogBrand> GetById(int id);
}

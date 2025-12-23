using BlazorShared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlazorShared.Interfaces;

public interface ICatalogTypeService
{
    public Task<List<CatalogType>> List();
    public Task<CatalogType> GetById(int id);
}

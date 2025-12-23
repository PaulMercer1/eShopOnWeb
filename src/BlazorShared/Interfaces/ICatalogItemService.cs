using System.Collections.Generic;
using System.Threading.Tasks;
using BlazorShared.Models;

namespace BlazorShared.Interfaces;

public interface ICatalogItemService
{
    public Task<CatalogItem> Create(CreateCatalogItemRequest catalogItem);
    public Task<CatalogItem> Edit(CatalogItem catalogItem);
    public Task<string> Delete(int id);
    public Task<CatalogItem> GetById(int id);
    public Task<List<CatalogItem>> ListPaged(int pageSize);
    public Task<List<CatalogItem>> List();
}

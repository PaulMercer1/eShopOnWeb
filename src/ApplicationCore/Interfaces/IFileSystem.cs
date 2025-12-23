using System.Threading.Tasks;

namespace Microsoft.eShopWeb.ApplicationCore.Interfaces;

public interface IFileSystem
{
    public Task<bool> SavePicture(string pictureName, string pictureBase64);
}

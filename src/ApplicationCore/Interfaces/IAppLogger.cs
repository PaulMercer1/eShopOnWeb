namespace Microsoft.eShopWeb.ApplicationCore.Interfaces;

/// <summary>
/// This type eliminates the need to depend directly on the ASP.NET Core logging types.
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IAppLogger<T>
{
    public void LogInformation(string message, params object[] args);
    public void LogWarning(string message, params object[] args);
}

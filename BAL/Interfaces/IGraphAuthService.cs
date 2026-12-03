
namespace MarkantEmailAnalyzer.API.BAL.Interfaces
{
    public interface IGraphAuthService
    {
        Task<string> GetAccessTokenAsync();
    }
}


namespace MarkantEmailAnalyzer.API.BAL.Interfaces
{
    public interface IGraphService
    {
        Task<string> GetInboxEmailsAsync(string accessToken);
    }
}

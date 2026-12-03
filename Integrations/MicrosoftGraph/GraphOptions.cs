
namespace MarkantEmailAnalyzer.API.Integrations.MicrosoftGraph
{
    public class GraphOptions
    {
        public string TenantId { get; set; } = string.Empty;

        public string ClientId { get; set; } = string.Empty;

        public string ClientSecret { get; set; } = string.Empty;

        public string SharedMailbox { get; set; } = string.Empty;
    }
}

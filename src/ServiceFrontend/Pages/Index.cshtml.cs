using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel(IHttpClientFactory factory) : PageModel
{
    public List<ServiceInfo> Services { get; set; } = [];
    public string? Error { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            var http = factory.CreateClient("ServiceApi");
            Services = await http.GetFromJsonAsync<List<ServiceInfo>>(
                "api/services") ?? [];
        }
        catch (Exception ex)
        {
            Error = $"Unable to connect to API: {ex.Message}";
        }
    }
}

public class ServiceInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Environment { get; set; } = "";
    public string Status { get; set; } = "";
    public string Version { get; set; } = "";
}

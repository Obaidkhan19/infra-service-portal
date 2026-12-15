namespace ServiceApi.Models;

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Environment { get; set; } = "Development";
    public string Status { get; set; } = "Healthy";
    public string Version { get; set; } = "1.0.0";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

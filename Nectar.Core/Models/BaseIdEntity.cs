namespace Nectar.Core.Models;

public class BaseIdEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
}
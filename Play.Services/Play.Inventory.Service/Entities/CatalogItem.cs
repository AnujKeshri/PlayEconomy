using Play.Common;

namespace Play.Inventory.Service.Entities;

public class CatalogItem : IEntitiy
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public static implicit operator Task<object>(CatalogItem v)
    {
        throw new NotImplementedException();
    }
}
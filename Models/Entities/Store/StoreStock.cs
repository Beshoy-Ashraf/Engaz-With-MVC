
using ITIProject.Models.Entities.Items;

namespace ITIProject.Models.Entities.Stores;

public class StoreStock
{
      public Guid Id { get; set; }
      public Guid StoreId { get; set; }
      public Guid ItemId { get; set; }
      public int Quantity { get; set; }
      public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
      public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
      public DateTime? DeletedDate { get; set; }
      public required Store Store { get; set; }
      public required Item Item { get; set; }
}

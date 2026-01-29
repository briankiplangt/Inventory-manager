using System.ComponentModel.DataAnnotations;

namespace InventoryManager.Models
{
    public class Stock
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        public int WarehouseId { get; set; }
        public virtual Warehouse Warehouse { get; set; } = null!;

        public int Quantity { get; set; } = 0;
        public int ReservedQuantity { get; set; } = 0;

        [StringLength(100)]
        public string? Location { get; set; }

        [StringLength(50)]
        public string? Batch { get; set; }

        public DateTime? ExpiryDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Computed properties
        public int AvailableQuantity => Quantity - ReservedQuantity;
        public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.Now;
        public bool IsExpiringSoon => ExpiryDate.HasValue && ExpiryDate.Value <= DateTime.Now.AddDays(30);
    }

    public class StockMovement
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        public int WarehouseId { get; set; }
        public virtual Warehouse Warehouse { get; set; } = null!;

        public StockMovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public int PreviousQuantity { get; set; }
        public int NewQuantity { get; set; }

        [StringLength(200)]
        public string? Reason { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public int? ReferenceId { get; set; }

        [StringLength(50)]
        public string? ReferenceType { get; set; }

        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public DateTime MovementDate { get; set; } = DateTime.UtcNow;

        // Computed properties
        public string MovementDescription => $"{MovementType}: {Quantity} units - {Reason}";
        public bool IsInbound => MovementType == StockMovementType.In || MovementType == StockMovementType.Purchase;
        public bool IsOutbound => MovementType == StockMovementType.Out || MovementType == StockMovementType.Sale;
    }
}
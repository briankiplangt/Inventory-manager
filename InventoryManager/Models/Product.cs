using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManager.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(50)]
        public string SKU { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Barcode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal SellingPrice { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? RetailPrice { get; set; }

        public int MinimumStock { get; set; } = 0;
        public int ReorderLevel { get; set; } = 0;
        public int ReorderQuantity { get; set; } = 0;

        [StringLength(20)]
        public string Unit { get; set; } = "PCS";

        [Column(TypeName = "decimal(10,3)")]
        public decimal? Weight { get; set; }

        [StringLength(100)]
        public string? Dimensions { get; set; }

        [StringLength(500)]
        public string? ImagePath { get; set; }

        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;

        public int SupplierId { get; set; }
        public virtual Supplier Supplier { get; set; } = null!;

        public bool IsActive { get; set; } = true;
        public bool IsTrackingStock { get; set; } = true;
        public bool AllowNegativeStock { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();

        // Computed properties
        [NotMapped]
        public int TotalStock => Stocks.Sum(s => s.Quantity);

        [NotMapped]
        public bool IsLowStock => TotalStock <= MinimumStock;

        [NotMapped]
        public bool NeedsReorder => TotalStock <= ReorderLevel;

        [NotMapped]
        public decimal TotalValue => TotalStock * CostPrice;

        [NotMapped]
        public decimal ProfitMargin => SellingPrice > 0 ? ((SellingPrice - CostPrice) / SellingPrice) * 100 : 0;

        public int GetStockForWarehouse(int warehouseId)
        {
            return Stocks.FirstOrDefault(s => s.WarehouseId == warehouseId)?.Quantity ?? 0;
        }
    }
}
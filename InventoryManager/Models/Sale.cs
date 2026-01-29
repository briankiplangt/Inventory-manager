using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManager.Models
{
    public class Sale
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;

        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string? CustomerName { get; set; }

        [StringLength(100)]
        public string? CustomerEmail { get; set; }

        [StringLength(20)]
        public string? CustomerPhone { get; set; }

        [StringLength(200)]
        public string? CustomerAddress { get; set; }

        public int WarehouseId { get; set; }
        public virtual Warehouse Warehouse { get; set; } = null!;

        [StringLength(20)]
        public string Status { get; set; } = "Draft";
        
        [StringLength(20)]
        public string PaymentStatus { get; set; } = "Pending";

        [StringLength(20)]
        public string PaymentMethod { get; set; } = "Cash";

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; } = 0;

        [StringLength(500)]
        public string? Notes { get; set; }

        [StringLength(100)]
        public string? Reference { get; set; }

        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();

        // Computed properties
        public int TotalItems => Items.Count;
        public int TotalQuantity => Items.Sum(i => i.Quantity);
        public decimal BalanceAmount => TotalAmount - PaidAmount;
        public bool IsFullyPaid => PaidAmount >= TotalAmount;
        public decimal ProfitAmount => Items.Sum(i => (i.UnitPrice - i.Product.CostPrice) * i.Quantity);

        public void CalculateTotals()
        {
            SubTotal = Items.Sum(i => i.Quantity * i.UnitPrice);
            TotalAmount = SubTotal + TaxAmount - DiscountAmount;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public class SaleItem
    {
        public int Id { get; set; }

        public int SaleId { get; set; }
        public virtual Sale Sale { get; set; } = null!;

        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [StringLength(200)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Computed properties
        public decimal NetPrice => TotalPrice - DiscountAmount;
        public decimal ProfitAmount => (UnitPrice - Product.CostPrice) * Quantity;
        public decimal ProfitMargin => UnitPrice > 0 ? ((UnitPrice - Product.CostPrice) / UnitPrice) * 100 : 0;

        public void CalculateTotal()
        {
            TotalPrice = Quantity * UnitPrice;
        }
    }
}
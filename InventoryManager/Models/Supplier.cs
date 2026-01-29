using System.ComponentModel.DataAnnotations;

namespace InventoryManager.Models
{
    public class Supplier
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Code { get; set; }

        [StringLength(100)]
        public string? ContactPerson { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(20)]
        public string? Mobile { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(50)]
        public string? State { get; set; }

        [StringLength(20)]
        public string? PostalCode { get; set; }

        [StringLength(50)]
        public string? Country { get; set; }

        [StringLength(50)]
        public string? Website { get; set; }

        [StringLength(30)]
        public string? TaxNumber { get; set; }

        public decimal CreditLimit { get; set; } = 0;
        public int PaymentTermsDays { get; set; } = 30;

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
        public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();

        // Computed properties
        public string FullAddress => $"{Address}, {City}, {State} {PostalCode}, {Country}".Trim(' ', ',');
        public int ActiveProductsCount => Products.Count(p => p.IsActive);
        public decimal TotalPurchaseAmount => PurchaseOrders.Where(po => po.Status == "Delivered").Sum(po => po.TotalAmount);
    }
}
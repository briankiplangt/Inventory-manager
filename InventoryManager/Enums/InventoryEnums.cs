namespace InventoryManager.Models
{
    public enum StockMovementType
    {
        In = 1,
        Out = 2,
        Adjustment = 3,
        Transfer = 4,
        Sale = 5,
        Purchase = 6,
        Return = 7,
        Damage = 8,
        Loss = 9
    }

    public enum PurchaseOrderStatus
    {
        Draft = 1,
        Pending = 2,
        Approved = 3,
        Ordered = 4,
        PartiallyReceived = 5,
        Completed = 6,
        Cancelled = 7
    }

    public enum SaleStatus
    {
        Draft = 1,
        Pending = 2,
        Confirmed = 3,
        Shipped = 4,
        Delivered = 5,
        Completed = 6,
        Cancelled = 7,
        Returned = 8
    }

    public enum PaymentStatus
    {
        Pending = 1,
        Partial = 2,
        Paid = 3,
        Overdue = 4,
        Cancelled = 5
    }

    public enum UserRole
    {
        SuperAdmin = 1,
        Admin = 2,
        Manager = 3,
        Supervisor = 4,
        Staff = 5,
        Viewer = 6
    }

    public enum ReportType
    {
        InventoryValuation = 1,
        StockMovement = 2,
        LowStock = 3,
        SalesReport = 4,
        PurchaseReport = 5,
        ProfitLoss = 6,
        UserActivity = 7,
        AuditTrail = 8
    }

    public enum ExportFormat
    {
        PDF = 1,
        Excel = 2,
        CSV = 3,
        Word = 4
    }
}
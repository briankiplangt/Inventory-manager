using System.Collections.ObjectModel;
using System.Windows.Input;
using InventoryManager.Commands;

namespace InventoryManager.ViewModels
{
    public class ReportsViewModel : BaseViewModel
    {
        private string _selectedReportType = "Sales Report";
        private DateTime _startDate = DateTime.Today.AddDays(-30);
        private DateTime _endDate = DateTime.Today;
        private string _reportResults = string.Empty;

        public ObservableCollection<string> ReportTypes { get; } = new()
        {
            "Sales Report",
            "Inventory Report",
            "Purchase Orders Report",
            "Supplier Report",
            "Low Stock Report",
            "User Activity Report",
            "Financial Summary",
            "Product Performance"
        };

        public ObservableCollection<string> ExportFormats { get; } = new()
        {
            "PDF",
            "Excel",
            "CSV",
            "Word"
        };

        public string SelectedReportType
        {
            get => _selectedReportType;
            set => SetProperty(ref _selectedReportType, value);
        }

        public DateTime StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        public DateTime EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        public string ReportResults
        {
            get => _reportResults;
            set => SetProperty(ref _reportResults, value);
        }

        // Commands
        public ICommand GenerateReportCommand { get; }
        public ICommand ExportReportCommand { get; }
        public ICommand PrintReportCommand { get; }
        public ICommand SaveReportCommand { get; }
        public ICommand ClearReportCommand { get; }

        public ReportsViewModel()
        {
            GenerateReportCommand = new AsyncRelayCommand(GenerateReportAsync);
            ExportReportCommand = new RelayCommand(param => ExportReport(param?.ToString() ?? "PDF"));
            PrintReportCommand = new RelayCommand(() => PrintReport());
            SaveReportCommand = new RelayCommand(() => SaveReport());
            ClearReportCommand = new RelayCommand(() => ClearReport());

            // Generate a sample report on startup
            _ = GenerateReportAsync();
        }

        private async Task GenerateReportAsync()
        {
            try
            {
                ReportResults = "Generating report...";
                
                // Simulate report generation
                await Task.Delay(1000);

                var report = GenerateSampleReport();
                ReportResults = report;
            }
            catch (Exception ex)
            {
                ReportResults = $"Error generating report: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Error generating report: {ex.Message}");
            }
        }

        private string GenerateSampleReport()
        {
            return SelectedReportType switch
            {
                "Sales Report" => GenerateSalesReport(),
                "Inventory Report" => GenerateInventoryReport(),
                "Purchase Orders Report" => GeneratePurchaseOrdersReport(),
                "Supplier Report" => GenerateSupplierReport(),
                "Low Stock Report" => GenerateLowStockReport(),
                "User Activity Report" => GenerateUserActivityReport(),
                "Financial Summary" => GenerateFinancialSummary(),
                "Product Performance" => GenerateProductPerformanceReport(),
                _ => "Report type not implemented yet."
            };
        }

        private string GenerateSalesReport()
        {
            return $@"SALES REPORT
Period: {StartDate:yyyy-MM-dd} to {EndDate:yyyy-MM-dd}
Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}

SUMMARY
=======
Total Sales: $12,450.75
Total Transactions: 156
Average Sale: $79.81
Top Payment Method: Credit Card (65%)

DAILY BREAKDOWN
===============
{EndDate.AddDays(-6):yyyy-MM-dd}: $1,250.50 (18 transactions)
{EndDate.AddDays(-5):yyyy-MM-dd}: $1,890.25 (24 transactions)
{EndDate.AddDays(-4):yyyy-MM-dd}: $2,150.00 (28 transactions)
{EndDate.AddDays(-3):yyyy-MM-dd}: $1,750.75 (22 transactions)
{EndDate.AddDays(-2):yyyy-MM-dd}: $2,450.50 (31 transactions)
{EndDate.AddDays(-1):yyyy-MM-dd}: $1,950.25 (25 transactions)
{EndDate:yyyy-MM-dd}: $1,007.50 (8 transactions)

TOP CUSTOMERS
=============
1. John Smith - $450.75 (6 purchases)
2. Jane Doe - $389.50 (4 purchases)
3. Bob Johnson - $325.25 (3 purchases)
4. Alice Brown - $298.00 (5 purchases)
5. Charlie Wilson - $275.50 (2 purchases)

PAYMENT METHODS
===============
Credit Card: $8,092.99 (65%)
Cash: $2,490.15 (20%)
Debit Card: $1,867.61 (15%)";
        }

        private string GenerateInventoryReport()
        {
            return $@"INVENTORY REPORT
Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}

INVENTORY SUMMARY
=================
Total Products: 125
Total Stock Value: $45,750.25
Low Stock Items: 8
Out of Stock Items: 2

STOCK STATUS
============
Good Stock (>50 units): 95 products
Low Stock (10-50 units): 28 products
Critical Stock (<10 units): 2 products

TOP VALUE PRODUCTS
==================
1. Laptop Pro 15"" - $25,000.00 (50 units @ $500.00)
2. Wireless Headphones - $4,500.00 (150 units @ $30.00)
3. Smartphone Case - $3,750.00 (250 units @ $15.00)
4. USB Cable - $2,400.00 (400 units @ $6.00)
5. Power Bank - $2,250.00 (75 units @ $30.00)

LOW STOCK ALERTS
================
⚠️ Laptop Pro 15"" - 5 units remaining
⚠️ Gaming Mouse - 8 units remaining
⚠️ Keyboard Wireless - 3 units remaining
⚠️ Monitor 24"" - 7 units remaining

OUT OF STOCK
============
❌ Tablet Stand - 0 units
❌ Phone Charger - 0 units";
        }

        private string GeneratePurchaseOrdersReport()
        {
            return $@"PURCHASE ORDERS REPORT
Period: {StartDate:yyyy-MM-dd} to {EndDate:yyyy-MM-dd}
Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}

SUMMARY
=======
Total Purchase Orders: 24
Total Amount: $18,750.50
Pending Orders: 6
Approved Orders: 12
Completed Orders: 6

STATUS BREAKDOWN
================
Pending: $4,250.75 (6 orders)
Approved: $8,950.25 (12 orders)
Completed: $5,549.50 (6 orders)

TOP SUPPLIERS
=============
1. TechCorp Solutions - $6,750.25 (8 orders)
2. Office Supplies Inc - $4,890.50 (7 orders)
3. Global Electronics Ltd - $3,250.75 (5 orders)
4. Hardware Plus - $2,450.00 (3 orders)
5. Software Solutions - $1,409.00 (1 order)

RECENT ORDERS
=============
PO-2024-024 | TechCorp Solutions | $1,250.00 | Pending
PO-2024-023 | Office Supplies Inc | $890.50 | Approved
PO-2024-022 | Global Electronics | $2,100.75 | Completed
PO-2024-021 | Hardware Plus | $750.25 | Approved
PO-2024-020 | TechCorp Solutions | $1,850.00 | Pending";
        }

        private string GenerateSupplierReport()
        {
            return $@"SUPPLIER REPORT
Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}

SUPPLIER SUMMARY
================
Total Suppliers: 12
Active Suppliers: 10
Inactive Suppliers: 2
Average Response Time: 2.5 days

SUPPLIER PERFORMANCE
====================
1. TechCorp Solutions
   - Orders: 15 | Total: $12,450.75
   - On-time Delivery: 95%
   - Quality Rating: 4.8/5

2. Office Supplies Inc
   - Orders: 12 | Total: $8,750.50
   - On-time Delivery: 88%
   - Quality Rating: 4.6/5

3. Global Electronics Ltd
   - Orders: 8 | Total: $6,250.25
   - On-time Delivery: 92%
   - Quality Rating: 4.7/5

4. Hardware Plus
   - Orders: 6 | Total: $4,150.00
   - On-time Delivery: 85%
   - Quality Rating: 4.4/5

CONTACT INFORMATION
===================
TechCorp Solutions
Contact: John Anderson
Email: john@techcorp.com
Phone: (555) 123-4567

Office Supplies Inc
Contact: Sarah Wilson
Email: sarah@officesupplies.com
Phone: (555) 987-6543";
        }

        private string GenerateLowStockReport()
        {
            return $@"LOW STOCK ALERT REPORT
Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}

CRITICAL ALERTS (< 5 units)
============================
❌ Laptop Pro 15"" - 2 units remaining
❌ Gaming Mouse Pro - 1 unit remaining
❌ Wireless Keyboard - 3 units remaining
❌ Monitor 27"" 4K - 4 units remaining

LOW STOCK WARNINGS (5-10 units)
================================
⚠️ Smartphone Case - 8 units remaining
⚠️ USB-C Cable - 6 units remaining
⚠️ Power Bank 20000mAh - 7 units remaining
⚠️ Bluetooth Speaker - 9 units remaining
⚠️ Webcam HD - 5 units remaining

REORDER RECOMMENDATIONS
=======================
1. Laptop Pro 15"" - Reorder 50 units (Cost: $25,000)
2. Gaming Mouse Pro - Reorder 25 units (Cost: $1,250)
3. Wireless Keyboard - Reorder 30 units (Cost: $1,800)
4. Monitor 27"" 4K - Reorder 20 units (Cost: $8,000)

TOTAL REORDER VALUE: $36,050.00

SUPPLIER CONTACTS
=================
Laptops: TechCorp Solutions - john@techcorp.com
Peripherals: Hardware Plus - support@hardwareplus.com
Monitors: Global Electronics - mike@globalelectronics.com";
        }

        private string GenerateUserActivityReport()
        {
            return $@"USER ACTIVITY REPORT
Period: {StartDate:yyyy-MM-dd} to {EndDate:yyyy-MM-dd}
Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}

USER SUMMARY
============
Total Users: 8
Active Users: 6
Login Sessions: 145
Average Session: 2.5 hours

USER ACTIVITY
=============
admin (SuperAdmin)
- Logins: 25 | Total Time: 45.5 hours
- Last Login: {DateTime.Now.AddHours(-2):yyyy-MM-dd HH:mm}
- Actions: 156 (Products: 45, Sales: 67, Reports: 44)

manager1 (Manager)
- Logins: 18 | Total Time: 32.0 hours
- Last Login: {DateTime.Now.AddHours(-4):yyyy-MM-dd HH:mm}
- Actions: 89 (Products: 23, Sales: 45, Reports: 21)

staff1 (Staff)
- Logins: 22 | Total Time: 28.5 hours
- Last Login: {DateTime.Now.AddHours(-1):yyyy-MM-dd HH:mm}
- Actions: 67 (Products: 12, Sales: 55, Reports: 0)

staff2 (Staff)
- Logins: 15 | Total Time: 22.0 hours
- Last Login: {DateTime.Now.AddDays(-1):yyyy-MM-dd HH:mm}
- Actions: 45 (Products: 8, Sales: 37, Reports: 0)

SYSTEM USAGE
============
Most Active Hours: 9:00 AM - 11:00 AM
Peak Day: Wednesday
Most Used Feature: Sales Management (45%)
Least Used Feature: Reports (15%)";
        }

        private string GenerateFinancialSummary()
        {
            return $@"FINANCIAL SUMMARY
Period: {StartDate:yyyy-MM-dd} to {EndDate:yyyy-MM-dd}
Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}

REVENUE
=======
Total Sales Revenue: $45,750.25
Average Daily Revenue: $1,525.01
Best Day: {EndDate.AddDays(-3):yyyy-MM-dd} ($2,450.50)
Worst Day: {EndDate.AddDays(-6):yyyy-MM-dd} ($890.25)

EXPENSES
========
Purchase Orders: $18,750.50
Operating Costs: $2,500.00
Total Expenses: $21,250.50

PROFIT ANALYSIS
===============
Gross Profit: $24,499.75
Profit Margin: 53.5%
Net Profit: $21,999.75
ROI: 48.1%

CASH FLOW
=========
Opening Balance: $15,000.00
Total Inflow: $45,750.25
Total Outflow: $21,250.50
Closing Balance: $39,499.75

PAYMENT BREAKDOWN
=================
Credit Card: $29,737.66 (65%)
Cash: $9,150.05 (20%)
Debit Card: $6,862.54 (15%)

MONTHLY COMPARISON
==================
This Month: $45,750.25
Last Month: $38,250.75
Growth: +19.6%

PROJECTIONS
===========
Next Month Forecast: $52,000.00
Quarterly Target: $150,000.00
Annual Projection: $550,000.00";
        }

        private string GenerateProductPerformanceReport()
        {
            return $@"PRODUCT PERFORMANCE REPORT
Period: {StartDate:yyyy-MM-dd} to {EndDate:yyyy-MM-dd}
Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}

TOP SELLING PRODUCTS
====================
1. Wireless Headphones
   - Units Sold: 45 | Revenue: $1,350.00
   - Profit Margin: 40% | Profit: $540.00

2. Smartphone Case
   - Units Sold: 38 | Revenue: $570.00
   - Profit Margin: 60% | Profit: $342.00

3. USB-C Cable
   - Units Sold: 67 | Revenue: $402.00
   - Profit Margin: 50% | Profit: $201.00

4. Power Bank
   - Units Sold: 22 | Revenue: $660.00
   - Profit Margin: 45% | Profit: $297.00

5. Bluetooth Speaker
   - Units Sold: 18 | Revenue: $900.00
   - Profit Margin: 35% | Profit: $315.00

SLOW MOVING PRODUCTS
====================
❌ Tablet Stand - 2 units sold
❌ Phone Mount - 3 units sold
❌ Cable Organizer - 4 units sold
❌ Screen Protector - 5 units sold

CATEGORY PERFORMANCE
====================
Electronics: $15,750.25 (65% of sales)
Accessories: $8,250.50 (34% of sales)
Cables: $1,749.50 (1% of sales)

INVENTORY TURNOVER
==================
High Turnover (>10x): 15 products
Medium Turnover (5-10x): 25 products
Low Turnover (<5x): 8 products

RECOMMENDATIONS
===============
1. Increase stock for Wireless Headphones
2. Promote slow-moving Tablet Stands
3. Consider discontinuing Cable Organizers
4. Expand Electronics category
5. Review pricing for low-margin items";
        }

        private void ExportReport(string format)
        {
            if (string.IsNullOrWhiteSpace(ReportResults))
            {
                System.Windows.MessageBox.Show("Please generate a report first.", "No Report", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            System.Windows.MessageBox.Show($"Report will be exported to {format} format.\n\nExport functionality will be implemented.", "Export Report", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private void PrintReport()
        {
            if (string.IsNullOrWhiteSpace(ReportResults))
            {
                System.Windows.MessageBox.Show("Please generate a report first.", "No Report", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            System.Windows.MessageBox.Show("Print functionality will be implemented.", "Print Report", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private void SaveReport()
        {
            if (string.IsNullOrWhiteSpace(ReportResults))
            {
                System.Windows.MessageBox.Show("Please generate a report first.", "No Report", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            System.Windows.MessageBox.Show("Save functionality will be implemented.", "Save Report", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private void ClearReport()
        {
            ReportResults = string.Empty;
        }
    }
}
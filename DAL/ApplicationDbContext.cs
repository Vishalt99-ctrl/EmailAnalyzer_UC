using MarkantEmailAnalyzer.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MarkantEmailAnalyzer.API.DAL
{
    public class ApplicationDbContext : DbContext
    {

        public DbSet<EmailCase> EmailCases { get; set; }
        public DbSet<CustomerVendor> CustomerVendors { get; set; }
        public DbSet<SalesPurchaseOrder> SalesPurchaseOrders { get; set; }
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
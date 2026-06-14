using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OMSApp.DAL.Entities;

namespace OMSApp.DAL.Data
{
    public class OMSDbContext:IdentityDbContext
    {
        public OMSDbContext(DbContextOptions<OMSDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
    }
}

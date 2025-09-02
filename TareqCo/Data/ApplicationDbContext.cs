using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TareqCo.Models;
using TareqCo.Web.Models;

namespace TareqCo.Data
{
  
        public class ApplicationDbContext : IdentityDbContext<IdentityUser>
        {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
         : base(options)
        {
        }

        // يمكنك لاحقاً إضافة جداولك هنا
        public DbSet<Project> Projects { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
    
}

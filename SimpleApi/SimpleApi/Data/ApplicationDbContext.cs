using Microsoft.EntityFrameworkCore;
using SimpleApi.Entities;

namespace SimpleApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ExternalObjectEntity> ExternalObjects => Set<ExternalObjectEntity>();

        public DbSet<UserEntity> Users { get; set; }
    }
}

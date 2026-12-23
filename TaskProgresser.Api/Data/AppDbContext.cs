using Microsoft.EntityFrameworkCore;
using TaskProgresser.Core.Models;
using TaskProgresser.Api.Data.DbContextExtensions;
using TaskProgresser.Api.Data.Configurations;

namespace TaskProgresser.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        #region --- TABLES ---

        public DbSet<User> Users { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
       // public DbSet<EventItem> Events { get; set; }

        #endregion --- TABLES ---


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new TaskItemConfiguration());
            //modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly); - быстрый путь: ищет все вхождения IEntityTypeConfiguration<T> в сборке и применяет их
            modelBuilder.NormilizeGuidColumnsForTiDB();
        }
    }
}
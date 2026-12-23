using Microsoft.EntityFrameworkCore;

namespace TaskProgresser.Api.Data.DbContextExtensions
{
    public static class ModelBuilderExtensions
    {
        public static void NormilizeGuidColumnsForTiDB(this ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(Guid) || property.ClrType == typeof(Guid?))
                    {
                        property.SetColumnType("char(36)");
                        property.SetCollation("utf8mb4_bin");
                    }
                }
            }
        }
    }
}

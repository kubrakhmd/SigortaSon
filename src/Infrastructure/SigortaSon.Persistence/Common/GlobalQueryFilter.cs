using Azure;
using Microsoft.EntityFrameworkCore;
using SigortaSon.Domain.Entities;

namespace SigortaSon.Persistence.Common
{
    internal static class GlobalQueryFilter
    {
        public static void ApplyFilter<T>(this ModelBuilder modelBuilder) where T : BaseEntity, new()
        {
            modelBuilder.Entity<T>().HasQueryFilter(c => c.IsDeleted == false);
        }

        
             public static void ApplyQueryFilters(this ModelBuilder modelBuilder)
        {
            
        }

    }
}


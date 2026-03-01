
using SigortaSon.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
namespace SigortaSon.Persistence.Configuration
{
    
        internal class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
        {
            public void Configure(EntityTypeBuilder<AppUser> builder)
            {
                builder.Property(u => u.FullName).IsRequired().HasColumnType("nvarchar(150)");

            }
        }
    }


using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication3.Entities;

namespace WebApplication3.Data.Configurations
{
    public class OrdersConfiguration : IEntityTypeConfiguration<Orders>
    {
        public void Configure(EntityTypeBuilder<Orders> builder)
        {
            builder.HasData(
                new Orders()
                {
                    Id = 1,
                    UserId = 1
                },
                new Orders()
                {
                    Id = 2,
                    UserId = 2
                },
                new Orders()
                {
                    Id = 3,
                    UserId = 3
                }
            );
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication3.Entities;

namespace WebApplication3.Data.Configurations
{
    public class UserConfigurations : IEntityTypeConfiguration<Users>
    {
        public void Configure(EntityTypeBuilder<Users> builder)
        {
            builder.HasData(
                new Users()
                {

                    Id = 1,
                    Email = "John.Doe@gmail.com",
                    FirstName = "John",
                    LastName = "Doe"
                },
                new Users()
                {
                    Id = 2,
                    Email = "Jane.Smith@gmail.com",
                    FirstName = "Jane",
                    LastName = "Smith"
                },
                new Users()
                {
                    Id = 3,
                    Email = "Alice.Johnson@gmail.com",
                    FirstName = "Alice",
                    LastName = "Johnson"
                }
            );
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoAPI.Domain.Models.UserModels;

namespace TodoAPI.Domain.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Email).IsRequired().HasMaxLength(100);

            builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(200);

            builder.Property(u => u.Role).IsRequired().HasMaxLength(50);

            builder.Property(u => u.Role)
                .HasDefaultValue("user");

            builder.HasMany(u => u.Todos)
                   .WithOne(t => t.user)
                   .HasForeignKey(t => t.UserId);
        }
    }
}

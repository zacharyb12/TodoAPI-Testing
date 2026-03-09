using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoAPI.Domain.Models.TodoModels;

namespace TodoAPI.Domain.Data.Configurations
{
    public class TodoConfiguration : IEntityTypeConfiguration<Todo>
    {

        public void Configure(EntityTypeBuilder<Todo> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name).IsRequired().HasMaxLength(100);

            builder.Property(t => t.Description).HasMaxLength(500);

            builder.Property(t => t.isComplete).IsRequired();

            builder.HasOne(t => t.user)
                   .WithMany(u => u.Todos)
                   .HasForeignKey(t => t.UserId);
        }
    }
}

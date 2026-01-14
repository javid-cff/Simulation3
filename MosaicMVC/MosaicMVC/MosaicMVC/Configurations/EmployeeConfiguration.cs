using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MosaicMVC.Models;

namespace MosaicMVC.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(e => e.FullName).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Description).IsRequired(false).HasMaxLength(500);
            builder.Property(e => e.ImagePath).IsRequired();

            builder.HasOne(e => e.Position).WithMany(p => p.Employees).HasForeignKey(e => e.PositionID).OnDelete(DeleteBehavior.Cascade);
        }
    }
}

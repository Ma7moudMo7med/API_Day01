using Microsoft.EntityFrameworkCore;
using API_Day01.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API_Day01.Configurations
{
    public class CourseConfig : IEntityTypeConfiguration<Courses>
    {

        public void Configure(EntityTypeBuilder<Courses> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Crs_name)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(c => c.Crs_desc)
                .IsRequired()
                .HasMaxLength(150);
        }
    }
}

using Doccure.SearchService.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Doccure.SearchService.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.ToTable("Doctors");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Speciality)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.BranchName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.City)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Rating)
                .IsRequired();

            builder.Property(x => x.ExperienceYear)
                .IsRequired();

            builder.Property(x => x.IsAvailable)
                .IsRequired();
        }
    }
}
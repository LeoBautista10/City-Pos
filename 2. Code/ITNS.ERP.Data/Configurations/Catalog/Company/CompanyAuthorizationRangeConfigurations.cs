
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CompanyAuthorizationRangeConfigurations : EntityTypeConfiguration<CompanyAuthorizationRange>
    {
        public CompanyAuthorizationRangeConfigurations()
        {
            this.ToTable("Tb_Cat_CompanyAuthorizationRange");
            this.HasKey(m => m.Cat_CompanyId_FK);

            this.HasRequired(m => m.User1)
                .WithMany(m => m.CompanyAuthorizationRange1)
                .HasForeignKey(m => m.Admin_UserId1_FK);

            this.HasRequired(m => m.User2)
                .WithMany(m => m.CompanyAuthorizationRange2)
                .HasForeignKey(m => m.Admin_UserId2_FK);

            this.HasRequired(m => m.User3)
                .WithMany(m => m.CompanyAuthorizationRange3)
                .HasForeignKey(m => m.Admin_UserId3_FK);

            this.Property(u => u.Start1).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.End1).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Start2).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.End2).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Start3).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.End3).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

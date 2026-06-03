using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class AppoimentConfigurations : EntityTypeConfiguration<Appoiment>
    {
        public AppoimentConfigurations()
        {
            this.ToTable("Tb_Sv_Appoiment");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Company)
               .WithMany(a => a.Appoiment)
               .HasForeignKey(a => a.CompanyId_Fk);

            this.HasRequired(a => a.AppoimentStatus)
              .WithMany(a => a.Appoiment)
              .HasForeignKey(a => a.AppoimentStatusId_Fk);

            this.Property(u => u.NameCustomer).IsRequired().HasMaxLength(300);
            this.Property(u => u.Phone).IsRequired();
            this.Property(u => u.Email).IsRequired();
            this.Property(u => u.Direction).IsRequired();
            this.Property(u => u.Date).IsRequired();
            this.Property(u => u.Folio).IsOptional();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}

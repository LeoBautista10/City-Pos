using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Catalog
{
    public class CostCenterConfigurations : EntityTypeConfiguration<CostCenter>
    {
        public CostCenterConfigurations()
        {
            this.ToTable("Tb_Cat_CostCenter");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
               ,
                m.Code
            }).IsUnique();

            this.HasRequired(m => m.Company)
                .WithMany(m => m.CostCenter)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.HasRequired(m => m.Department)
                .WithMany(m => m.CostCenter)
                .HasForeignKey(m => m.Cat_DepartamentId_FK);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.Description).IsOptional().HasMaxLength(250);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}

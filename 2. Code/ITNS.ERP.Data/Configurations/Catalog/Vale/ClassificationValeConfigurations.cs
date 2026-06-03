using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class ClassificationValeConfigurations : EntityTypeConfiguration<ClassificationVale>
    {
        public ClassificationValeConfigurations()
        {
            this.ToTable("Tb_Cat_ClassificationVale");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
              ,
                m.Code
            }).IsUnique();

            this.HasRequired(a => a.Company)
            .WithMany(a => a.ClassificationVale)
            .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasOptional(a => a.GroupVale)
           .WithMany(a => a.ClassificationVale)
           .HasForeignKey(a => a.Cat_GroupValeId_FK);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

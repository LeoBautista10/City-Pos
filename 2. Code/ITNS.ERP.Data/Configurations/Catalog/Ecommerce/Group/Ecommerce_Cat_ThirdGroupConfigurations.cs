using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class Ecommerce_Cat_ThirdGroupConfigurations : EntityTypeConfiguration<Ecommerce_Cat_ThirdGroup>
    {
        public Ecommerce_Cat_ThirdGroupConfigurations()
        {
            this.ToTable("Tb_Ecommerce_Cat_ThirdGroup");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Ecommerce_Cat_SubGroupId_FK
                ,
                m.Code
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Ecommerce_Cat_ThirdGroup)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Ecommerce_Cat_SubGroup)
                .WithMany(a => a.Ecommerce_Cat_ThirdGroup)
                .HasForeignKey(a => a.Ecommerce_Cat_SubGroupId_FK);

    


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

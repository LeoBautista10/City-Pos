using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class Ecommerce_GroupLogConfigurations : EntityTypeConfiguration<Ecommerce_GroupLog>
    {
        public Ecommerce_GroupLogConfigurations()
        {
            this.ToTable("Tb_Ecommerce_GroupLog");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Ecommerce_GroupLog)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.Property(a => a.GroupId).IsRequired();
            this.Property(a => a.CodeOriginal).HasMaxLength(20);
            this.Property(a => a.NameOriginal).HasMaxLength(120);
            this.Property(a => a.CodeActual).HasMaxLength(20);
            this.Property(a => a.NameActual).HasMaxLength(120);
            this.Property(a => a.Group).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

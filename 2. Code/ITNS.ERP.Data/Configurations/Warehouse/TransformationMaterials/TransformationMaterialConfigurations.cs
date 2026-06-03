using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class TransformationMaterialConfigurations : EntityTypeConfiguration<TransformationMaterial>
    {
        public TransformationMaterialConfigurations()
        {
            this.ToTable("Tb_TransformationMaterial");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,
                m.Folio
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.TransformationMaterial)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.TransformationMaterial)
                .HasForeignKey(a => a.WarehouseId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.TransformationMaterial)
                .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Comments).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

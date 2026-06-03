using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class TransformationMaterialItemConfigurations : EntityTypeConfiguration<TransformationMaterialItem>
    {
        public TransformationMaterialItemConfigurations()
        {
            this.ToTable("Tb_TransformationMaterialItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.TransformationMaterial)
                .WithMany(a => a.TransformationMaterialItem)
                .HasForeignKey(a => a.TransformationMaterialId_FK);

            this.HasRequired(a => a.Article)
                .WithMany(a => a.TransformationMaterialItem)
                .HasForeignKey(a => a.ArticleId_FK);

            this.HasRequired(a => a.UnitOfMeasureConversion)
                .WithMany(a => a.TransformationMaterialItem)
                .HasForeignKey(a => a.UnitOfMeasurementId_FK);



            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Comments).IsOptional().HasMaxLength(300);
            this.Property(u => u.ItIsMaterialRaw).IsRequired();
            this.Property(u => u.UnitCost).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.PercentageUnitCost).IsOptional().HasPrecision(18, 6);// required  PT

            this.Property(u => u.ReceptionDate).IsOptional();
            this.Property(u => u.ExpireDate).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}

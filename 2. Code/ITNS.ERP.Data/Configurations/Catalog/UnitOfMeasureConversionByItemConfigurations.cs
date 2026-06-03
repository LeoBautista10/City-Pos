using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class UnitOfMeasureConversionByItemConfigurations: EntityTypeConfiguration<UnitOfMeasureConversionByItem>
    {
        public UnitOfMeasureConversionByItemConfigurations()
        {
            this.ToTable("Tb_Cat_UnitOfMeasureConversionByItem");
            this.HasKey(m => m.Cat_UnitOfMeasureConversionId_FK);


            this.HasRequired(s => s.Items)
                .WithMany(c => c.UnitOfMeasureConversionByItem)
                .HasForeignKey(c => c.Cat_ItemId_FK);
        }

    }
}

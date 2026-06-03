
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class UnitOfMeasureConversionConfigurations : EntityTypeConfiguration<UnitOfMeasureConversion>
    {
        public UnitOfMeasureConversionConfigurations()
        {
            this.ToTable("Tb_Cat_UnitOfMeasureConversion");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.UM_Base_UnitOfMeasure)
                .WithMany(c => c.UMC_Base_UnitOfMeasureConversion)
                .HasForeignKey(c => c.UM_Base_UnitOfMeasureId_FK);

            this.HasRequired(s => s.UM_Convert_UnitOfMeasure)
                .WithMany(c => c.UMC_Convert_UnitOfMeasureConversion)
                .HasForeignKey(c => c.UM_Convert_UnitOfMeasureId_FK);

            this.HasOptional(m => m.UnitOfMeasureConversionByItem)
                .WithRequired(m => m.UnitOfMeasureConversion);



            this.Property(c => c.Equivalent).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Active).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
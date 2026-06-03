using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ReceptionItem_DataLabelConfigurations: EntityTypeConfiguration<ReceptionItem_DataLabel>
    {
        public ReceptionItem_DataLabelConfigurations()
        {

            this.ToTable("Tb_RE_ReceptionItem_DataLabel");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.ReceptionItem)
                .WithMany(a => a.ReceptionItem_DataLabel)
                .HasForeignKey(a => a.RE_ReceptioItemId_FK);

            this.Property(a => a.Weight).HasPrecision(18, 2).IsRequired();
            this.Property(a => a.ValueLabel).HasMaxLength(60).IsRequired();
            this.Property(a => a.ProductionDate).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

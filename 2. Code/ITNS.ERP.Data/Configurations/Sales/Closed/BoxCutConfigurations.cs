using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class BoxCutConfigurations : EntityTypeConfiguration<BoxCut>
    {
        public BoxCutConfigurations()
        {
            this.ToTable("Tb_POS_BoxCut");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.BoxCut)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);


            this.HasRequired(a => a.User)
                .WithMany(a => a.BoxCut)
                .HasForeignKey(a => a.Created_User);

            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.Difference).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Complet).IsRequired();
            this.Property(c => c.Status).IsRequired();
            this.Property(c => c.Comment).IsOptional();

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
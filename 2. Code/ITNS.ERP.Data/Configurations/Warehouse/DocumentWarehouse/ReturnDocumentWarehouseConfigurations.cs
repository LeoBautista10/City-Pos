
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ReturnDocumentWarehouseConfigurations : EntityTypeConfiguration<ReturnDocumentWarehouse>
    {
        public ReturnDocumentWarehouseConfigurations()
        {
            this.ToTable("Tb_DcW_ReturnDocumentWarehouse");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.DocumentWarehouse)
                .WithMany(a => a.ReturnDocumentWarehouse)
                .HasForeignKey(a => a.DcW_DocumentWarehouseId_FK);

            this.Property(u => u.Folio).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class POConsignacionLogConfiguration : EntityTypeConfiguration<POConsignacionLog>
    {
        public POConsignacionLogConfiguration()
        {
            this.ToTable("Tb_PO_ConsignacionLog");
            this.HasKey(m => m.Id);  
             
            this.HasRequired(m => m.PurchaseOrder)
                .WithMany(m => m.POConsignacionLog)
                .HasForeignKey(m => m.PO_PurchaseOrderId_FK);

            this.HasRequired(m => m.User)
                .WithMany(m => m.POConsignacionLog)
                .HasForeignKey(m => m.Created_User);

            this.Property(u => u.Last_Total).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.New_Total).IsRequired().HasPrecision(18, 6); 

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired(); 
        }
    }
}
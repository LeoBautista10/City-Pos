using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Trav_re_Invoice_ItemConfigurations : EntityTypeConfiguration<Trav_re_Invoice_Item>
    {
        public Trav_re_Invoice_ItemConfigurations()
        {
            this.ToTable("Tb_Trav_Re_Invoice_Item");
            this.HasKey(m => new { m.Trav_ItemId_FK, m.Trav_InvoiceId_FK });


            this.HasRequired(a => a.Trav_Item)
                .WithMany(a => a.Trav_re_Invoice_Item)
                .HasForeignKey(a => a.Trav_ItemId_FK);

            this.HasRequired(a => a.Trav_Invoice)
                .WithMany(a => a.Trav_re_Invoice_Item)
                .HasForeignKey(a => a.Trav_InvoiceId_FK);
             
            this.Property(u => u.Total).IsRequired().HasPrecision(18, 6);
        }
    }
}
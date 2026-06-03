using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Trav_Invoice_FileConfigurations : EntityTypeConfiguration<Trav_Invoice_File>
    {
        public Trav_Invoice_FileConfigurations()
        {
            this.ToTable("Tb_Trav_Invoice_File");
            this.HasKey(m => m.Id);
             
            this.HasRequired(a => a.Trav_Invoice)
                .WithMany(a => a.Trav_Invoice_File)
                .HasForeignKey(a => a.Trav_InvoiceId_FK);
             

            this.Property(u => u.Name).IsRequired(); 

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired(); 
        }
    }
}
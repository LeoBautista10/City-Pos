using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Folios_SparePartsConfigurations : EntityTypeConfiguration<Folios_SpareParts>
    {
        public Folios_SparePartsConfigurations()
        {
            this.ToTable("Tb_Sv_Folios_SpareParts");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Folios)
               .WithMany(a => a.Folios_SpareParts)
               .HasForeignKey(a => a.FolioId_Fk);


            this.HasRequired(a => a.Sale)
               .WithMany(a => a.Folios_SpareParts)
               .HasForeignKey(a => a.SaleOrderId_FK);


            this.HasRequired(a => a.User)
               .WithMany(a => a.Folios_SpareParts)
               .HasForeignKey(a => a.Created_User);



            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Contract_SeriesConfigurations : EntityTypeConfiguration<Contract_Series>
    {
        public Contract_SeriesConfigurations()
        {
            this.ToTable("Tb_Sv_Contract_Series");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Contract)
               .WithMany(a => a.Contract_Series)
               .HasForeignKey(a => a.ContractIf_Fk);

            this.HasRequired(a => a.Warehouse_LotItem)
               .WithMany(a => a.Contract_Series)
               .HasForeignKey(a => a.WarehouseLotItemId_FK);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

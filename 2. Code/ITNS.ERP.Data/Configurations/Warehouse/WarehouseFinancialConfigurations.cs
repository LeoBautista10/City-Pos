
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class WarehouseFinancialConfigurations : EntityTypeConfiguration<WarehouseFinancial>
    {
        public WarehouseFinancialConfigurations()
        {
            this.ToTable("Tb_WHS_WarehouseFinancial");
            this.HasKey(m => m.Id);
            //this.HasIndex(m => new
            //{
            //    m.WHS_WarehouseId_FK
            //    ,
            //    m.Cat_FinancialId_FK
            //}).IsUnique();

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.WarehouseFinancial)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasOptional(a => a.Financial)
                .WithMany(a => a.WarehouseFinancial)
                .HasForeignKey(a => a.Cat_FinancialId_FK);


            this.HasOptional(a => a.Retail_FinancialKeys)
                .WithMany(a => a.WarehouseFinancial)
                .HasForeignKey(a => a.Cat_RetailFinancialKeysId_FK);

            this.Property(u => u.Credential).IsOptional();
             
        }
    }
}
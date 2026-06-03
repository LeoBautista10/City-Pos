
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ConvertMPConfigurations : EntityTypeConfiguration<ConvertMP>
    {
        public ConvertMPConfigurations()
        {
            this.ToTable("Tb_Tran_ConvertMP");
            this.HasKey(m => m.Id);
            //this.HasIndex(m => new
            //{
            //    m.Cat_CompanyId_FK
            //    ,m.Folio
            //}).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.ConvertMP)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Warehouse_LotItem_Start)
                .WithMany(a => a.ConvertMP_Start)
                .HasForeignKey(a => a.WHS_Start_WarehouseLotItemId_FK);

            this.HasRequired(a => a.Warehouse_LotItem_End)
                .WithMany(a => a.ConvertMP_End)
                .HasForeignKey(a => a.WHS_End_WarehouseLotItemId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.ConvertMP)
                .HasForeignKey(a => a.Admin_UserId_FK);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
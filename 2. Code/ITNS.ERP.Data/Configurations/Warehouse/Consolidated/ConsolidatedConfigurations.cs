
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ConsolidatedConfigurations : EntityTypeConfiguration<Consolidated>
    {
        public ConsolidatedConfigurations()
        {
            this.ToTable("Tb_WHS_Warehouse_Consolidated");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Consolidated)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.Consolidated)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasRequired(a => a.Article)
                .WithMany(a => a.Consolidated)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.Consolidated)
                .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
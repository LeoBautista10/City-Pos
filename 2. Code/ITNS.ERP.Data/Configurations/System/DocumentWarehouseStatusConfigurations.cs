
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class DocumentWarehouseStatusConfigurations : EntityTypeConfiguration<DocumentWarehouseStatus>
    {
        public DocumentWarehouseStatusConfigurations()
        {
            this.ToTable("Tb_Sys_DocumentWarehouseStatus");
            this.HasKey(m => m.Id);
            this.Property(m => m.Id).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);

            this.Property(u => u.Name).IsRequired().HasMaxLength(120);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();;
        }
    }
}
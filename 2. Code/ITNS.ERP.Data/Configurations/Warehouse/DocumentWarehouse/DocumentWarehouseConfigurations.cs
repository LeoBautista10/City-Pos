
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class DocumentWarehouseConfigurations : EntityTypeConfiguration<DocumentWarehouse>
    {
        public DocumentWarehouseConfigurations()
        {
            this.ToTable("Tb_DcW_DocumentWarehouse");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.DocumentWarehouse)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.DocumentWarehouseStatus)
                .WithMany(a => a.DocumentWarehouse)
                .HasForeignKey(a => a.Sys_DocumentWarehouseStatusId_FK);

            this.HasRequired(a => a.Location)
                .WithMany(a => a.DocumentWarehouse)
                .HasForeignKey(a => a.Cat_LocationId_FK);

            this.HasOptional(a => a.Department)
                .WithMany(a => a.DocumentWarehouse)
                .HasForeignKey(a => a.Cat_DepartmentId_FK);

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.DocumentWarehouse)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasOptional(a => a.PlanningHead)
                .WithMany(a => a.DocumentWarehouse)
                .HasForeignKey(a => a.Pln_PlanningHeadId_FK);

            this.HasOptional(a => a.Maintenance)
                .WithMany(a => a.DocumentWarehouse)
                .HasForeignKey(a => a.MA_MaintenanceId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.DocumentWarehouse)
                .HasForeignKey(a => a.Created_User);

            this.HasOptional(a => a.SampleApplication)
               .WithMany(a => a.DocumentWarehouse)
               .HasForeignKey(a => a.SA_SampleId_FK);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Observations).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
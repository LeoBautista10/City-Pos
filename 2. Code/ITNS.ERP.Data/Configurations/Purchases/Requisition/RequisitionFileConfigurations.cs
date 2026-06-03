using ITNS.ERP.Model.Purchases;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations.Purchases.Requisition
{
    public class RequisitionFileConfigurations : EntityTypeConfiguration<RequisitionFile>
    {
        public RequisitionFileConfigurations()
        {
            this.ToTable("Tb_Req_RequisitionFile");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(m => m.Requisition)
                .WithMany(m => m.RequisitionFile)
                .HasForeignKey(m => m.Req_RequisitionId_FK);

            this.Property(m => m.Req_RequisitionId_FK).IsRequired();
            this.Property(m => m.Name).IsOptional().HasMaxLength(60);
            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}

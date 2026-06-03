
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class MassTransferAdjustmentConfigurations : EntityTypeConfiguration<MassTransferAdjustment>
    {
        public MassTransferAdjustmentConfigurations()
        {
            this.ToTable("Tb_Tran_MassTransferAdjustment");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.MassTransferItem)
                .WithMany(a => a.MassTransferAdjustment)
                .HasForeignKey(a => a.Tran_MassTransferItemId_FK);

            this.HasOptional(a => a.Reason)
                .WithMany(a => a.MassTransferAdjustment)
                .HasForeignKey(a => a.Cat_ReasonId_FK);

            this.Property(u => u.Return).IsRequired();
            this.Property(u => u.Comments).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
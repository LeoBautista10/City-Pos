
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class MassTransferItemSolConfigurations : EntityTypeConfiguration<MassTransferItemSol>
    {
        public MassTransferItemSolConfigurations()
        {
            this.ToTable("Tb_Tran_MassTransferItemSol");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.MassTransfer)
                .WithMany(a => a.MassTransferItemSol)
                .HasForeignKey(a => a.Tran_MassTransferId_FK);

            this.HasRequired(a => a.Article)
                .WithMany(a => a.MassTransferItemSol)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasRequired(a => a.TypeProductMassTransfer)
                .WithMany(a => a.MassTransferItemSol)
                .HasForeignKey(a => a.Sys_TypeProductMassTransferId_FK);

            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6); 

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
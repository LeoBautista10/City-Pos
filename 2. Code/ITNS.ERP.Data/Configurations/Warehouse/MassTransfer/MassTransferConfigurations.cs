
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class MassTransferConfigurations : EntityTypeConfiguration<MassTransfer>
    {
        public MassTransferConfigurations()
        {
            this.ToTable("Tb_Tran_MassTransfer");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                , m.Folio
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.MassTransfer)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.MassTransferStatus)
                .WithMany(a => a.MassTransfer)
                .HasForeignKey(a => a.Sys_MassTransferStatusId_FK);

            this.HasRequired(a => a.Warehouse_Start)
                .WithMany(a => a.MassTransfer_Start)
                .HasForeignKey(a => a.WHS_Start_WarehouseId_FK);

            this.HasRequired(a => a.Warehouse_End)
                .WithMany(a => a.MassTransfer_End)
                .HasForeignKey(a => a.WHS_End_WarehouseId_FK);

            this.HasRequired(a => a.User_Created)
                .WithMany(a => a.MassTransfer_Created)
                .HasForeignKey(a => a.Created_User);

            this.HasOptional(a => a.User_Received)
                .WithMany(a => a.MassTransfer_Received)
                .HasForeignKey(a => a.Admin_Received_UserId_FK);

            this.HasOptional(a => a.User_Adjust)
                .WithMany(a => a.MassTransfer_Adjust)
                .HasForeignKey(a => a.Admin_Adjust_UserId_FK);

            this.HasOptional(a => a.User_Send)
                .WithMany(a => a.MassTransfer_Send)
                .HasForeignKey(a => a.Admin_Send_UserId_FK);

            this.HasOptional(a => a.User_Reception)
                .WithMany(a => a.MassTransfer_Reception)
                .HasForeignKey(a => a.UserReceptionId_FK);

            this.HasRequired(a => a.TypeMassTransfer)
                .WithMany(a => a.MassTransfer)
                .HasForeignKey(a => a.Sys_TypeMassTransferId_FK);


            this.HasOptional(a => a.Provider)
                .WithMany(a => a.MassTransfer)
                .HasForeignKey(a => a.Cat_ProviderId_FK);
             
            this.HasOptional(a => a.TypeInvoiceProvider)
                .WithMany(a => a.MassTransfer)
                .HasForeignKey(a => a.Cat_TypeInvoiceProviderId_FK);

            this.HasOptional(m => m.MassTransferInvoiceTraslate)
                .WithRequired(m => m.MassTransfer);


            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.IsInReception).IsRequired();

            this.Property(u => u.TrackingNumber).IsOptional();
            this.Property(u => u.Received_Date).IsOptional();
            this.Property(u => u.Adjust_Date).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class SaleConfigurations : EntityTypeConfiguration<Sale>
    {
        public SaleConfigurations()
        {
            this.ToTable("Tb_SA_Sale");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
            });

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Sale)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.Sale)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasRequired(a => a.Customer)
                .WithMany(a => a.Sale)
                .HasForeignKey(a => a.Cat_CustomerId_FK);

            this.HasRequired(a => a.Currency)
                .WithMany(a => a.Sale)
                .HasForeignKey(a => a.Cat_CurrencyId_FK);

            this.HasRequired(a => a.Incoterm)
                .WithMany(a => a.Sale)
                .HasForeignKey(a => a.Cat_IncotermId_FK);

            this.HasRequired(a => a.PaymentTerms)
                .WithMany(a => a.Sale)
                .HasForeignKey(a => a.Cat_PaymentTermsId_FK);

            this.HasRequired(a => a.CustomerShipTo)
                .WithMany(a => a.Sale)
                .HasForeignKey(a => a.Cat_CustomerShipToId_FK);

            this.HasRequired(a => a.User_Created_User)
                .WithMany(a => a.Sa_Created_User)
                .HasForeignKey(a => a.Created_User);

            this.HasOptional(a => a.User_Authorized_User)
                .WithMany(a => a.Sa_Authorized_User)
                .HasForeignKey(a => a.Authorized_Admin_UserId_FK);

            this.HasOptional(a => a.User_Cancelled_User)
                .WithMany(a => a.Sa_Cancelled_User)
                .HasForeignKey(a => a.Cancelled_Admin_UserId_FK);

            this.HasOptional(a => a.User_Seller)
                .WithMany(a => a.Sa_Seller_User)
                .HasForeignKey(a => a.SellerId_FK);

            this.HasRequired(a => a.Sale_Status)
                .WithMany(a => a.Sale)
                .HasForeignKey(a => a.SA_StatusId_FK);

            this.HasRequired(a => a.TypeSale)
                .WithMany(a => a.Sale)
                .HasForeignKey(a => a.Sys_TypeSaleId_FK);

            this.HasOptional(a => a.ValueTaxes)
                .WithMany(a => a.Sale)
                .HasForeignKey(a => a.Cat_ValueTaxesId_FK);

            this.HasOptional(m => m.SaleParent)
                 .WithMany(m => m.SaleChildren)
                 .HasForeignKey(m => m.SaleReferenceId_FK);

            this.HasOptional(m => m.PurchaseOrder_Ref)
                .WithMany(m => m.Sale)
                .HasForeignKey(m => m.PursherOrderId_FK);

            this.HasOptional(m => m.Sale_InvoiceTo)
                .WithRequired(m => m.Sale);

            this.HasOptional(m => m.Sale_ManifiestoDiscount)
              .WithRequired(m => m.Sale);



            #region Progrmacion de carga (logistica por camion)

            this.HasOptional(m => m.IdentificacionVehicular)
             .WithMany(m => m.Sale)
             .HasForeignKey(m => m.Cat_IdentificacionVehicularId_FK);

            this.HasOptional(m => m.User_PrograminLoad)
             .WithMany(m => m.SaleProgramLoad)
             .HasForeignKey(m => m.PLUser);

            this.Property(c => c.PLDate).IsOptional();
            this.Property(c => c.ProgramLoadDate).IsOptional();

            #endregion

            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.PurchaseOrder).IsOptional().HasMaxLength(120);
            this.Property(c => c.PurchaseOrderFileName).IsOptional();
            this.Property(c => c.CommitmentDate).IsRequired();
            this.Property(c => c.DateExchangeRate).IsRequired();
            this.Property(c => c.ExchangeRate).IsRequired();
            this.Property(c => c.Observations).IsOptional().HasMaxLength(300);
            this.Property(c => c.ObservationsForCustomer).IsOptional().HasMaxLength(300);
            this.Property(c => c.SoldOut).IsOptional();
            this.Property(c => c.Invoiced).IsOptional();
            this.Property(c => c.SendMail).IsRequired();
            this.Property(c => c.Authorized_Date).IsOptional();
            this.Property(c => c.Authorized_Comments).IsOptional().HasMaxLength(300);
            this.Property(c => c.Cancelled_Date).IsOptional();
            this.Property(c => c.Cancelled_Comments).IsOptional().HasMaxLength(300);
            this.Property(c => c.IVA).IsRequired().HasPrecision(18,2);
            this.Property(c => c.ProfitPercentage).IsOptional().HasPrecision(18, 2);
            this.Property(c => c.ResponsibleClient).IsOptional().HasMaxLength(120);
            this.Property(c => c.Close).IsOptional();
            this.Property(c => c.Retention).IsOptional();
            this.Property(c => c.AutCreditLimit).IsOptional();
            this.Property(c => c.RetentionRate).IsOptional().HasPrecision(18, 6);

            this.Property(c => c.SaleReference).IsRequired();
            this.Property(c => c.ZeroRate).IsRequired();

            this.Property(c => c.OrderReference).IsRequired();
            this.Property(c => c.ExtraData).IsOptional();

            this.Property(c => c.Reference).IsOptional().HasMaxLength(200);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
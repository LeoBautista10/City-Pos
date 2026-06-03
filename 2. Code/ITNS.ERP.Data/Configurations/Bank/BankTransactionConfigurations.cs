using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class BankTransactionConfigurations : EntityTypeConfiguration<BankTransaction>
    {
        public BankTransactionConfigurations()
        {
            this.ToTable("Tb_Bk_Transaction");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Bank)
              .WithMany(a => a.BankTransaction)
              .HasForeignKey(a => a.Cat_BankId_FK);

            this.HasRequired(a => a.TypeTransaction)
              .WithMany(a => a.BankTransaction)
              .HasForeignKey(a => a.Cat_TypeTransactionId_FK);
             
            this.HasOptional(a => a.UserCon)
              .WithMany(a => a.BankTransaction)
              .HasForeignKey(a => a.User_ConcilationId_FK);
             
            this.HasOptional(a => a.CFDI_Invoice)
              .WithMany(a => a.BankTransaction)
              .HasForeignKey(a => a.CFDI_InvoiceId_FK);
 
            this.HasOptional(a => a.Account)
              .WithMany(a => a.BankTransaction)
              .HasForeignKey(a => a.Cat_AccountId_FK);
             
            this.HasOptional(a => a.BankDes)
              .WithMany(a => a.BankTransactionDes)
              .HasForeignKey(a => a.Cat_BankDesId_FK);

            this.HasOptional(a => a.Provider)
              .WithMany(a => a.BankTransaction)
              .HasForeignKey(a => a.Cat_ProviderId_FK);


            this.HasOptional(m => m.BankTransactionOrigin)
                .WithMany(m => m.BankTransactionDestinations)
                .HasForeignKey(m => m.BankTrasactionDestinationId_FK);


            this.HasOptional(a => a.SAT_WayToPay)
              .WithMany(a => a.BankTransaction)
              .HasForeignKey(a => a.Sys_SAT_WayToPayId_FK);

            this.HasOptional(a => a.RetailPaymentMethod)
              .WithMany(a => a.BankTransaction)
              .HasForeignKey(a => a.Cat_RetailPaymentMethodId_FK);


            this.HasOptional(a => a.UserAuthorization)
              .WithMany(a => a.BankTransactionAut)
              .HasForeignKey(a => a.UserAuthorizationId_Fk);

            this.HasOptional(m => m.PurchaseOrder)
                .WithMany(m => m.BankTransaction)
                .HasForeignKey(m => m.PO_PurchaseOrderId_FK);

            this.HasOptional(m => m.Vales)
                .WithMany(m => m.BankTransaction)
                .HasForeignKey(m => m.Val_ValeId_FK);

            this.HasOptional(a => a.Pol_Diario)
              .WithMany(a => a.BankTransaction)
              .HasForeignKey(a => a.Pol_DiarioId_FK);

            this.Property(u => u.Concept).IsRequired().HasMaxLength(300);
            this.Property(u => u.BankReferent).IsRequired().HasMaxLength(50);
            this.Property(u => u.OperationNumber).IsOptional().HasMaxLength(50);

            this.Property(u => u.Deposit).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Withdraw).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Balance).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ExchangeRate).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Concilation).IsOptional();
            this.Property(u => u.User_ConcilationId_FK).IsOptional();
            this.Property(u => u.Date_Concilation).IsOptional();
            this.Property(u => u.Date_Bank).IsOptional();
            this.Property(u => u.Ch_Cancel).IsRequired();

            this.Property(u => u.Cat_BankId_FK).IsRequired();
            this.Property(u => u.Cat_TypeTransactionId_FK).IsRequired();
            this.Property(u => u.Status).IsRequired();

            this.Property(u => u.StatusEX).IsRequired();
            this.Property(u => u.Observation).IsOptional();

            this.Property(u => u.CommentsAuthorization).IsOptional();
            this.Property(u => u.DateAuthorization).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
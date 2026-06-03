
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CompanyStartFolioConfigurations : EntityTypeConfiguration<CompanyStartFolio>
    {
        public CompanyStartFolioConfigurations()
        {
            this.ToTable("Tb_Cat_CompanyStartFolio");
            this.HasKey(m => m.Cat_CompanyId_FK);


            this.Property(c => c.Requisition).IsRequired();
            this.Property(c => c.PrefixRequisition).IsRequired().HasMaxLength(3);
            this.Property(c => c.Quotation).IsRequired();
            this.Property(c => c.PrefixQuotation).IsRequired().HasMaxLength(3);
            this.Property(c => c.DirectQuotation).IsRequired();
            this.Property(c => c.PrefixDirectQuotation).IsRequired().HasMaxLength(3);
            this.Property(c => c.PurchaseOrder).IsRequired();
            this.Property(c => c.PrefixPurchaseOrder).IsRequired().HasMaxLength(3);
            this.Property(c => c.Sale).IsRequired();
            this.Property(c => c.PrefixSale).IsRequired().HasMaxLength(3);
            this.Property(c => c.PickingList).IsRequired();
            this.Property(c => c.PrefixPickingList).IsRequired().HasMaxLength(3);
            this.Property(c => c.Reception).IsRequired();
            this.Property(c => c.PrefixReception).IsRequired().HasMaxLength(3);
            this.Property(c => c.Invoice).IsRequired();
            this.Property(c => c.PrefixInvoice).IsRequired().HasMaxLength(3);
            this.Property(c => c.Adjust).IsRequired();
            this.Property(c => c.PrefixAdjust).IsRequired().HasMaxLength(3);
            this.Property(c => c.BankTran).IsRequired();
            this.Property(c => c.PrefixBankTran).IsRequired().HasMaxLength(3);
            this.Property(c => c.Planning).IsRequired();
            this.Property(c => c.PrefixPlanning).IsRequired().HasMaxLength(3);
            this.Property(c => c.DocumentWarehouse).IsRequired();
            this.Property(c => c.PrefixDocumentWarehouse).IsRequired().HasMaxLength(3);
            this.Property(c => c.CreditNote).IsRequired();
            this.Property(c => c.PrefixCreditNote).IsRequired().HasMaxLength(3);
            this.Property(c => c.ConvertMP).IsRequired();
            this.Property(c => c.PrefixConvertMP).IsRequired().HasMaxLength(3);
            this.Property(c => c.Maintenance).IsRequired();
            this.Property(c => c.PrefixMaintenance).IsRequired().HasMaxLength(3);
            this.Property(c => c.PrefixINCPO).IsOptional().HasMaxLength(3);
            this.Property(c => c.Contract).IsOptional();
            this.Property(c => c.PrefixContract).IsOptional().HasMaxLength(3);
            this.Property(c => c.HelpDesk).IsOptional();
            this.Property(c => c.PrefixHelpDesk).IsOptional().HasMaxLength(3);
            this.Property(c => c.HelpDeskAppoiment).IsOptional();
            this.Property(c => c.PrefixHelpDeskAppoiment).IsOptional().HasMaxLength(3);
            this.Property(c => c.PrefixInvoiceTraslate).IsRequired().HasMaxLength(3);
            this.Property(c => c.PettyCashRequests).IsRequired();
            this.Property(c => c.PrefixPettyCashRequests).IsRequired().HasMaxLength(3);
            this.Property(c => c.PerDiemFormat).IsOptional();
            this.Property(c => c.PrefixPerDiemFormat).IsOptional().HasMaxLength(3);
            this.Property(c => c.Voucher).IsOptional();
            this.Property(c => c.PrefixVoucher).IsOptional().HasMaxLength(3);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

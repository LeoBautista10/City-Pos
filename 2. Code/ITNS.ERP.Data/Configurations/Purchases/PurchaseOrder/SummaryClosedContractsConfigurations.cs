using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SummaryClosedContractsConfigurations : EntityTypeConfiguration<SummaryClosedContracts>
    {
        public SummaryClosedContractsConfigurations()
        {
            this.ToTable("Tb_PO_SummaryClosedContracts");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Company)
                 .WithMany(a => a.SummaryClosedContracts)
                 .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.PurchaseOrderExternal)
                 .WithMany(a => a.SummaryClosedContracts)
                 .HasForeignKey(a => a.PurchaseOrderExternalId_FK);

            this.HasRequired(a => a.Article)
                 .WithMany(a => a.SummaryClosedContracts)
                 .HasForeignKey(a => a.ArticleId_FK);

            this.HasRequired(a => a.UnitOfMeasureConversion)
                 .WithMany(a => a.SummaryClosedContracts)
                 .HasForeignKey(a => a.PO_UnitMeasurementId_FK);

            this.HasRequired(a => a.Currency)
                .WithMany(a => a.SummaryClosedContracts)
                .HasForeignKey(a => a.PO_CurrencyId_FK);


            this.Property(u => u.PO_ExchangeRate).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.PO_Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.PO_Total).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.PO_SubtotalMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.PO_TaxMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.PO_TotalMXN).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.LastSaleDate).IsRequired();
            this.Property(u => u.DateLastPaidSale).IsRequired();
            this.Property(u => u.SaleCurrency_USD).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.TotalSales_USD_Weighted).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.SaleCurrency_EUR).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.TotalSales_EUR_Weighted).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.SaleCurrency_MXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.TotalSales_MXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.NumberOfSales).IsRequired();
            this.Property(u => u.TotalSalesPaidFull).IsRequired();
            this.Property(u => u.NumberPaidSales).IsRequired();
            this.Property(u => u.AverageCollectionDays).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.CostKG).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.CostTotalKG).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.WeightedSalPriceKGMXN).IsRequired().HasPrecision(18, 6);


            this.Property(u => u.Utility_percentage).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Utility_Money).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.UtilityKG).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.SaleQuantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Invoiced).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Charged).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.SA_Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Adjustment).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.RemainingInventory).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Income_SubtotalMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Income_TaxMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Income_TotalMXN).IsRequired().HasPrecision(18, 6);


            this.Property(u => u.OE_SubtotalMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.OE_TaxMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.OE_TotalMXN).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.MI_SubtotalMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.MI_TaxMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.MI_TotalMXN).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.FinanceIn).IsRequired().HasPrecision(18, 4);
            this.Property(u => u.FinanceOut).IsRequired().HasPrecision(18, 4);
            this.Property(u => u.FC_SubtotalMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.FC_TaxMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.FC_TotalMXN).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.LossGain_Money).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.CreditInsurance_SubtotalMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.CreditInsurance_TaxMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.CreditInsurance_TotalMXN).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ProfitEstimated).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.ValorKG_Mxn).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.DistributionCost_SubtotalMXN).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.DistributionCost_TaxMXN).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.DistributionCost_TotalMXN).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

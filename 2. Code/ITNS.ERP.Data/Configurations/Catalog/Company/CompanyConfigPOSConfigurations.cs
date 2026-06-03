
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CompanyConfigPOSConfigurations : EntityTypeConfiguration<CompanyConfigPOS>
    {
        public CompanyConfigPOSConfigurations()
        {
            this.ToTable("Tb_Cat_CompanyConfigPOS"); 
            this.HasKey(m => m.Cat_CompanyId_FK);


            this.Property(u => u.Arq_Postponed).IsRequired();
            this.Property(u => u.Arq_Time1).IsRequired();
            this.Property(u => u.Arq_Time2).IsRequired();
            this.Property(u => u.Arq_Time3).IsRequired();
            this.Property(u => u.BC_Time1).IsOptional();
            this.Property(u => u.BC_Time2).IsOptional();
            this.Property(u => u.MassTransferDay).IsRequired();

            this.Property(u => u.MaximumDaysSwapPayJoy).IsRequired();
            this.Property(u => u.DownPaymentPercentage).IsRequired();
            this.Property(u => u.DaysToPayOffTheDebt).IsRequired();

            this.Property(u => u.TimePreInventory).IsRequired();
            this.Property(u => u.InventoryDesviationPercentage).IsRequired();
            this.Property(u => u.MassTransferRepositionDay).IsRequired();
            this.Property(u => u.MassTransferSaleDay).IsRequired();
            this.Property(u => u.MassTransferJsonGroupId).IsOptional();
            this.Property(a => a.MaximumPaymentAmount_PayJoy).IsRequired().HasPrecision(18,2);


            this.Property(u => u.MaximumDaysCancel).IsRequired();
            this.Property(u => u.MaximumDaysReturn).IsRequired();
            this.Property(u => u.MaximumDaysCancelPayjoy).IsRequired();
            this.Property(u => u.MaximumItemAutoSave).IsOptional();

            this.Property(u => u.IsBranchBlocked).IsRequired();
            this.Property(u => u.DayBlocked).IsOptional();
            this.Property(a => a.MaximumAdjust_Audit).IsOptional().HasPrecision(18, 2);

            this.Property(u => u.Label_Sale).IsOptional();
            this.Property(u => u.IsPrice_Fijo).IsRequired();
            this.Property(u => u.Label_LeyendTicket).IsOptional();
            this.Property(u => u.MaximumBoxCutVal).IsOptional();
            this.Property(u => u.MinimBoxCutVal).IsOptional();

            this.Property(u => u.MaxCouponAmount).IsRequired().HasPrecision(18, 2);
            this.Property(u => u.MaxCouponPercentage).IsRequired().HasPrecision(18, 2);
            this.Property(u => u.SendCupon_WhatsApp).IsRequired();
            this.Property(u => u.SendTicket_WhatsApp).IsRequired();
            this.Property(u => u.WHS_WarehouseIdOnline_FK).IsOptional();
            this.Property(u => u.OnlineOrderOverdueWarningDays).IsOptional();

            
            this.Property(u => u.ClosingPreinventory).IsRequired();
            this.Property(u => u.PercentagePreinventory).IsOptional();
            this.Property(u => u.PercentagePreinventory2).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

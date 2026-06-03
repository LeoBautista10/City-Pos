using ITNS.ERP.Model.System.enums.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class RetailTypeSale : CommonCat
    {
        public RetailTypeSale()
        {
            this.RetailTypeSalePaymentMethods = new HashSet<RetailTypeSalePaymentMethods>();
            this.RetailTypeSaleSpecificItems = new HashSet<RetailTypeSaleSpecificItems>();
            this.RetailTypeSaleFiles = new HashSet<RetailTypeSaleFiles>();
            this.SA_POS = new HashSet<SA_POS>();
            this.RetailTypeSaleGroupOne=new HashSet<RetailTypeSaleGroupOne>();
            this.RetailTypeSaleSubGroup = new HashSet<RetailTypeSaleSubGroup>();
            this.RetailTypeSaleSubGroupTwo = new HashSet<RetailTypeSaleSubGroupTwo>();
            this.RetailTypeSaleGroupOneDown = new HashSet<RetailTypeSaleGroupOneDown>();
            this.RetailTypeSaleSubGroupDown = new HashSet<RetailTypeSaleSubGroupDown>();
            this.RetailTypeSaleSubGroupTwoDown = new HashSet<RetailTypeSaleSubGroupTwoDown>();
            this.Creditos  = new HashSet<CreCredito>();
            this.Kpi_EDR_Log = new HashSet<Kpi_EDR_Log>();
            this.BranchTypeSales = new HashSet<BranchTypeSales>();

        }
        public int Order { get; set; }
        public bool SpecificCustomer { get; set; }
        public int?  Cat_CustomerId_Fk { get; set; }
        
        public FinancialCompanies? FinancialCompanyData { get; set; }


        public bool ItsAPayment { get; set; }
        public bool ItsACancel { get; set; }
        public bool ItsAReturn { get; set; }
        public bool ItsALayaway { get; set; }
        public bool ItsASwap { get; set; }
        public decimal? MaximumAmountPerPayment { get; set; }
        public bool IsChips { get; set; }
        public bool IsTag { get; set; }
        public bool Invoice { get; set; }
        public bool Insurance { get; set; }
        public bool IsItSellingTelephoneRecharges { get; set; }//Recargas o servicios
        public bool ShowPOS { get; set; }
        public bool Withdrawal { get; set; }
        public int? Cat_ArticleId_Insurance { get; set; }

        public bool IsTheSaleInSoriana { get; set; }
        public int? Cat_ExternalConnection_Id_FK { get; set; }
        //para manejos, cobro comisiones por transaccion
        public bool TransaccionFee { get; set; }
        public decimal? AmountTransaccionFee { get; set; }
        public int? Cat_ArticleFeeId_FK { get; set; }

        public bool ChipGiftOptional { get; set; }  /// para que el chip se pueda configurar como opcional al vender 0=requerido, 1 =opcional
        public bool IsMaxPaymentPerDay { get; set; } /// se agregga para contolar si la venta tendra un moto maximo de pagos por dia a realizar
        public int? MaxPaymentPerDay { get; set; } /// numero de pagos maximos por dia

        public virtual Company Company { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual ICollection<RetailTypeSaleTypeItems> RetailTypeSaleTypeItems { get; set; }
        public virtual ICollection<RetailTypeSalePaymentMethods> RetailTypeSalePaymentMethods { get; set; }

        public virtual ICollection<RetailTypeSaleSpecificItems> RetailTypeSaleSpecificItems { get; set; }
        public virtual ICollection<RetailTypeSaleFiles> RetailTypeSaleFiles { get; set; }
        public virtual ICollection<SA_POS> SA_POS { get; set; }
        public virtual ICollection<RetailTypeSaleGroupOne> RetailTypeSaleGroupOne { get; set; }
        public virtual ICollection<RetailTypeSaleSubGroup> RetailTypeSaleSubGroup { get; set; }
        public virtual ICollection<RetailTypeSaleSubGroupTwo> RetailTypeSaleSubGroupTwo { get; set; }
        public virtual ICollection<RetailTypeSaleGroupOneDown> RetailTypeSaleGroupOneDown { get; set; }
        public virtual ICollection<RetailTypeSaleSubGroupDown> RetailTypeSaleSubGroupDown { get; set; }
        public virtual ICollection<RetailTypeSaleSubGroupTwoDown> RetailTypeSaleSubGroupTwoDown { get; set; }
        public virtual ICollection<Kpi_EDR_Log> Kpi_EDR_Log { get; set; }

        // Créditos
        public virtual ICollection<CreCredito> Creditos { get; set; }

        public virtual Article Article { get; set; }
        public virtual Article Article_Fee { get; set; }
        public virtual ExternalConnection ExternalConnection { get; set; }
        public virtual ICollection<BranchTypeSales> BranchTypeSales { get; set; }
    }
}

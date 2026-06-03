using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POSReports
{
    public class POSByTagVM
    {
        public POSByTagVM() { }

        public int Id { get; set; }
        public string Tag { get; set; }
        public string TypeSale { get; set; }
        public string Date { get; set; }
        public string Name { get; set; }
        public string CellPhone { get; set; }
        public string Email { get; set; }
        public string Ticket { get; set; }
        public string BranchOffice { get; set; }
        public string Order { get; set; }
        public decimal Total { get; set; }
        public decimal Hitch { get; set; }
        public decimal Weekly { get; set; }
        public int Week { get; set; }
        public string IMEI { get; set; }
        public string Division { get; set; }
        public string Zone { get; set; }
        public string Plaza { get; set; }
        public string Seller { get; set; }
        public string DateFinal { get; set; }

        public List<POSByTagVM> SA_POSMonthlyPayment { get; set; }

        public decimal? OrdinaryFixedAnnualRate { get; set; }
        public decimal? CreaditAmount { get; set; }
        public decimal? TotalAmaountToPay { get; set; }

        public POSByTagVM(Model.SA_POS vm)
        {
            this.Id = vm.Id;
            this.TypeSale = vm.RetailTypeSale.Name;
            this.Date = vm.Created_Date.ToShortDateString();
            this.Ticket = vm.Folio;
            this.BranchOffice = vm.Warehouse.Name;

            if (vm.SA_POSCreditPayJoy != null)
            {
                this.Name = vm.Prospect?.Name;
                this.Email = vm.Prospect?.Email;
                this.CellPhone = vm.Prospect?.PhoneNumber;

                this.Tag = vm.SA_POSCreditPayJoy?.TAG;
                this.Order = vm.SA_POSCreditPayJoy.Folio;
                this.Total = vm.SA_POSCreditPayJoy.TotalAmount;
                this.Hitch = vm.SA_POSCreditPayJoy.DownPaymentAmount;
                this.Weekly = vm.SA_POSCreditPayJoy.WeeklyAmount;
                this.Week = vm.SA_POSCreditPayJoy.WeeksToSettlePayment;
                this.IMEI = vm.SA_POSCreditPayJoy.IMEI;
                this.DateFinal = vm.Created_Date.AddDays(this.Week * 7).ToString("dd/MM/yyyy");

                this.OrdinaryFixedAnnualRate = vm.SA_POSCreditPayJoy.OrdinaryFixedAnnualRate;
                this.CreaditAmount = vm.SA_POSCreditPayJoy.CreaditAmount;
                this.TotalAmaountToPay = vm.SA_POSCreditPayJoy.TotalAmaountToPay;
            }
            else if (vm.SA_POSMonthlyPayment != null)
            {
                this.Name = vm.UserCreated?.FullName;
                this.CellPhone = "";
                this.Email = "";

                this.Tag = vm.SA_POSMonthlyPayment?.Tag;
                this.Total = 0;
                this.Hitch = 0;
                this.Weekly = vm.Total;
                this.Week = 0;
                this.IMEI = "";
                this.DateFinal = " ";
            }
            

            if (vm.CreSA_POS_Credito.Any())
            {
                var cre = vm.CreSA_POS_Credito.FirstOrDefault();
                this.Name = cre.Credito.Cliente?.Nombre;
                this.CellPhone = cre.Credito.Cliente?.Telefono.Replace("*","");
                this.Email = cre.Credito.Cliente?.Email?.Replace("*", "");

                this.Tag = cre.Credito.Id.ToString("D8");
                 
            }
            this.Division = string.Format("{0} | {1}", vm.Warehouse.Division.Code, vm.Warehouse.Division.Name);
            this.Zone = string.Format("{0} | {1}", vm.Warehouse.Zone.Code, vm.Warehouse.Zone.Name);
            this.Plaza = string.Format("{0} | {1}", vm.Warehouse.Plaza.Code, vm.Warehouse.Plaza.Name);
            this.Seller = vm.UserCreated?.FullName;
        }
    }
}
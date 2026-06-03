using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class SearchCreditVM
    {

        public int? Id { get; set; }
        public int? NumberCredit { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal PendingAmount { get; set; }
        public DateTime NextPaymentDate { get; set; }
        public decimal Payment { get; set; }
        public string Clabe { get; set; }
        public string Date { get; set; }
        public decimal Monto { get; set; }
        public string CustomerName { get; set; }
        public string CURP { get; set; }
        public SearchCreditVM()
        {

        }
        public SearchCreditVM(CreCredito cr, DateTime Date, decimal Monto)
        {
            this.CustomerName = cr.Cliente.NombreCompleto;
            this.NumberCredit = cr.Id;
            this.CreditAmount = cr.TotalCredito;
            this.PendingAmount = cr.TotalCredito - cr.CapitalPagado - cr.InteresPagado;
            this.Clabe = cr.stpClabe;
            this.Date = Date.ToString("dd-MM-yyyy");
            this.Monto = Monto;
            

        }
    }
}
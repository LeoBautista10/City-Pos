using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.ModelHotspot
{
    class CustomerVM
    {
        public string CodigoCliente { get; set; }
        public string RFC { get; set; }
        public string Nombre { get; set; }
        public string CorreoElectronico { get; set; }
        public string Vendedor { get; set; }
        public string Dias { get; set; }
        public decimal Limite { get; set; }
        public string Pais { get; set; }
        public string Estado { get; set; }
        public string Ciudad { get; set; }
        public string CodigoPostal { get; set; }
        public DateTime FechaDeAlta { get; set; }
        public string Region { get; set; }
        public string TipoDeCliente { get; set; }
        public bool Activo { get; set; }
        //public List<CustomerShipToVM> DireccionesDeEnvio { get; set; }
        public CustomerVM() { }

        public CustomerVM(Customer c)
        {
            this.CodigoCliente = c.Code;
            this.RFC = c.RFC;
            this.Nombre = c.Name;
            this.CorreoElectronico = c.Email;
            this.Vendedor=c.User.FullName;
            this.Dias= c.PaymentTerms == null ? "" : string.Format("{0} | {1}", c.PaymentTerms.Code, c.PaymentTerms.Name);
            this.Limite=c.CreditLimitValue;
            this.Pais= c.City.State.Country.Name;
            this.Estado= c.City.State.Name;
            this.Ciudad= c.City.Name;
            this.CodigoPostal= c.PostalCode; 
            this.FechaDeAlta= c.Created_Date;
            this.Region = c.Region == null ? "NA" : c.Region.Name;
            this.TipoDeCliente=c.CustomerType == null ? "NA" : c.CustomerType.Name;
            this.Activo = c.Active;
            //if (c.CustomerShipTo != null)
            //{
            //    List<CustomerShipToVM> List = new List<CustomerShipToVM>();
            //    foreach (var item in c.CustomerShipTo)
            //    {
            //        List.Add(new CustomerShipToVM(item));
            //    }
            //    this.DireccionesDeEnvio = List;
            //}
        }

    }
}

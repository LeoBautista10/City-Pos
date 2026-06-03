using ITNS.ERP.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.ModelHotspot
{
    class CustomerShipToVM
    {
        [JsonIgnore]
        public int? Id { get; set; }
        [JsonIgnore]
        public int? Cat_CustomerId { get; set; }
        public string Nombre { get; set; }
        [JsonIgnore]
        public int? Cat_CountryId { get; set; }
        public string Pais { get; set; }
        [JsonIgnore]
        public int? Cat_StateId { get; set; }
        public string Estado { get; set; }
        [JsonIgnore]
        public int? Cat_CityId { get; set; }
        public string Ciudad { get; set; }
        public string Calle { get; set; }
        public string NumeroExterior { get; set; }
        public string NumeroInterior { get; set; }
        public string Referencia { get; set; }
        public string Colonia { get; set; }
        public string Cp { get; set; }
        [JsonIgnore]
        public string FullAddres { get; set; }
        [JsonIgnore]
        public string Phones { get; set; }
        [JsonIgnore]
        public bool Active { get; set; }
        [JsonIgnore]
        public string RFC { get; set; }
        [JsonIgnore]
        public string IMMEX { get; set; }
        [JsonIgnore]
        public int? TypeOperationId { get; set; }
        [JsonIgnore]
        public string TypeOperation { get; set; }
        [JsonIgnore]
        public int? LegendInvoiceId { get; set; }
        [JsonIgnore]
        public string LegendInvoice { get; set; }
        [JsonIgnore]
        public string Code { get; set; }
        [JsonIgnore]
        public int? Index { get; set; }
        [JsonIgnore]
        public string NumRegIdTrib { get; set; }
        [JsonIgnore]
        public int? SellerCenterId { get; set; }
        [JsonIgnore]
        public string SellerCenter { get; set; }

        public CustomerShipToVM(CustomerShipTo cst)
        {
            this.Id = cst.Id;
            this.Nombre = cst.Name;
            this.Cat_CustomerId = cst.Cat_CustomerId_FK;
            this.Cat_CountryId = cst.City?.State?.Cat_CountryId_FK;
            this.Pais = cst.City?.State?.Country?.Name;
            this.Cat_StateId = cst.City?.Cat_StateId_FK;
            this.Estado = cst.City?.State?.Name;
            this.Cat_CityId = cst.Cat_CityId_FK;
            this.Ciudad = cst.City?.Name;

            this.Colonia = cst.Colony;
            this.Calle = cst.Street;
            this.Referencia = cst.ReferenceStreet;
            this.NumeroExterior = cst.OutdoorNumber;
            this.NumeroInterior = cst.InteriorNumber;
            this.Cp = cst.PostalCode;
            this.Phones = cst.PhoneNumber;
            this.FullAddres = cst.FullAddres;
            this.Active = cst.Active;
            this.TypeOperationId = cst.TypeOperationId;
            if (cst.CustomsRegime != null)
                this.TypeOperation = string.Format("{0} | {1}", cst.CustomsRegime.Code, cst.CustomsRegime.Name);

            this.IMMEX = cst.CodeImmex;
            this.RFC = cst.TAxId;
            this.LegendInvoiceId = cst.Cat_LegentInvoiceId_FK;
            this.LegendInvoice = cst.LegendInvoice != null ? cst.LegendInvoice.Description : " ";
            this.SellerCenterId = cst.SellerCenterId_FK;


        }
    }
}

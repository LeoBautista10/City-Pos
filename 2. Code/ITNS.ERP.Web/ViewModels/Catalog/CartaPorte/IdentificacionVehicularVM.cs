using ITNS.ERP.Web.Validations.Catalog.CartaPorte;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.CartaPorte
{
    public class IdentificacionVehicularVM: IValidatableObject
    {
        public int? Id { get; set; }
        public int? Sys_ConfiguracionVehicularId { get; set; }
        public int? Cat_SegurosId { get; set; }
        public string ConfiguracionVehicular { get; set; }
        public string Placa { get; set; }              //placa del vehículo en el que se realiza el traslado de bienes y / o
                                                       //mercancías, se deben registrar solo los caracteres alfanuméricos, sin guiones y espacios
        public string AnioModelo { get; set; }
        public string Description { get; set; }
        public string Region { get; set; }
        public bool Active { get; set; }
        public int? Cat_RegionId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal? Max_Load { get; set; }
        public int? TiposFiguraTransporteId { get; set; }//Operador

        public IdentificacionVehicularVM(Model.IdentificacionVehicular v) 
        {
            this.Id = v.Id;
            this.Sys_ConfiguracionVehicularId = v.Sys_ConfiguracionVehicularId_FK;

            if (v.SAT_CPorte_ConfiguracionVehicular == null)
            {
                using (ERP.Data.ERPContext eRPContext = new Data.ERPContext())
                {
                    var COnfigvehi = eRPContext.SAT_CPorte_ConfiguracionVehicular.Where(a => a.Id == v.Sys_ConfiguracionVehicularId_FK).FirstOrDefault();

                    if (COnfigvehi != null)
                    {
                        this.ConfiguracionVehicular = string.Format("{0} | {1}", COnfigvehi?.Code, COnfigvehi?.Description);
                    }
                }
                    
               

            }else
                this.ConfiguracionVehicular = string.Format("{0} | {1}", v.SAT_CPorte_ConfiguracionVehicular?.Code, v.SAT_CPorte_ConfiguracionVehicular?.Description);
            
            
            this.Placa = v.Placa;
            this.AnioModelo = v.AnioModelo;
            this.Description = v.Description;
            this.Active = v.Active;
            this.Code = v.Code;
            this.Name = v.Name;
            this.Cat_RegionId = v.Cat_RegionId_FK;
            this.Cat_SegurosId = v.Cat_SegurosId_FK;
            this.Region = v.Region == null ? "" : v.Region.Name;
            this.Max_Load = v.Max_Load;
            this.TiposFiguraTransporteId = v.TiposFiguraId_FK;
        }
        public IdentificacionVehicularVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            return new IdentificacionVehicularVMValidator().Validate(this).Errors.Select(
                                                   item =>new ValidationResult(item.ErrorMessage,new[] { item.PropertyName }));


        }
    }
}
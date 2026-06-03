using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Contract;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Service.Folios
{
    public class Appoiment_FoliosVM
    {
        public int? Id { get; set; }
        public int? AppoimentId_Fk { get; set; }
        public int? FoliosId_Fk { get; set; }
        public string Ubication { get; set; }
        public string NameCustomer { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string StatusFolio { get; set; }
        public string Date { get; set; }
        public string NameCustomerExterior { get; set; }
        public string UbicationExterior { get; set; }

        public string DateNo { get; set; }
        public string Hours { get; set; }
        public int statusAppoimentId_Fk { get; set; }
        public string statusName { get; set; }
        public string nameTechincal { get; set; }
        public string NameTechincal { get; set; }
        public string Prefix { get; set; }
        public int AppoimentStatudId { get; set; }
        public string TypeFolio { get; set; }
        public string Comment { get; set; }
        public string StatusTechincal { get; set; }
        public string PrefixFolio { get; set; }

        public List<TechnicalAssigendVM> LstTechnicians { get; set; }
        public Appoiment_FoliosVM()
        {

        }
        public Appoiment_FoliosVM(Appoiment_Folios af)
        {
            List<TechnicalAssigendVM> LstTechnician = new List<TechnicalAssigendVM>();
            af.Appoiment.AssignedTechnicians.ToList().ForEach(coment => LstTechnician.Add(new TechnicalAssigendVM(coment)));
            this.LstTechnicians = LstTechnician;

            this.Id = af.Id;
            this.AppoimentId_Fk = af.AppoimentId_Fk;
            this.Prefix = string.Format("{0}{1}", af.Folios.Company.CompanyStartFolio.PrefixHelpDeskAppoiment, af.Appoiment?.Folio);
            this.PrefixFolio= string.Format("{0}{1}", af.Folios.Company.CompanyStartFolio.PrefixHelpDesk,af.Folios.Folio);
            this.FoliosId_Fk = af.FoliosId_Fk;
            this.Phone = af.Folios.Phone;
            this.Email = af.Folios.Email;
            this.StatusFolio = af.Appoiment.AppoimentStatus.Name;
            this.AppoimentStatudId = af.Appoiment.AppoimentStatusId_Fk;
            string format = "yyyy-MM-dd HH:mm";
            this.Date = af.Appoiment.Date.ToString(format);
            this.DateNo = af.Appoiment.Date.ToString("yyyy-MM-dd");
            this.Hours = af.Appoiment.Date.ToString("HH:mm");
            this.NameCustomerExterior = af.Appoiment.NameCustomer;
            this.UbicationExterior = af.Appoiment.Direction;
            this.statusAppoimentId_Fk = af.Appoiment.AppoimentStatusId_Fk;
            this.statusName = af.Appoiment.AppoimentStatus.Name;
            this.nameTechincal = af.Folios.AssignedTechnicians.Where(t => t.StatusId_Fk == 1 || t.StatusId_Fk == 2).Select(t => t.Technical.User.Name + " " + t.Technical.User.LastName).FirstOrDefault();


            var technicianNames = af.Folios.AssignedTechnicians
            .Where(t => t.StatusId_Fk == 1 || t.StatusId_Fk == 2)
            .Select(t => t.Technical.User.Name + " " + t.Technical.User.LastName)
            .ToList();

            this.NameTechincal = string.Join(", ", technicianNames);

            this.TypeFolio = af.Folios.TypeService.Name;
            //this.Comment = af.Folios.Folios_Diagnostics_Solution.Select(x => x.Diagnostic).FirstOrDefault().OrderByDescending(); 

            //var id=LstTechnician.fin

            this.Comment = af.Folios.Folios_Diagnostics_Solution.OrderByDescending(c=>c.Created_Date)
            .Select(x => x.Diagnostic).FirstOrDefault();

        


        }
    }
}
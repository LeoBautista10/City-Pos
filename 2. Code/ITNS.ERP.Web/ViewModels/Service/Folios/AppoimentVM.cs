using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Contract;
using ITNS.ERP.Web.ViewModels.Service.Folios;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels
{
    public class AppoimentVM
    {
        public int? Id { get; set; }
        public string NameCustomer { get; set; }
        public string Direction { get; set; }
        public DateTime Date { get; set; }
        public string DateString { get; set; }
        public string HourString { get; set; }
        public List<Appoiment_FoliosVM> Item { get; set; }
        public string PrefixAppoiment { get; set; }
        public string statusName { get; set; }

        public List<TechnicalAssigendVM> LstTechnicians { get; set; }
        public AppoimentVM()
        {

        }
        public AppoimentVM(Appoiment a)
        {

            List<TechnicalAssigendVM> LstTechnician = new List<TechnicalAssigendVM>();
            a.AssignedTechnicians.ToList().ForEach(coment => LstTechnician.Add(new TechnicalAssigendVM(coment)));
            this.LstTechnicians = LstTechnician;





            this.Id = a.Id;


            this.Date = a.Date;

            this.PrefixAppoiment = string.Format("{0}{1}", a.Company.CompanyStartFolio.PrefixHelpDeskAppoiment, a.Folio);
            this.Date = a.Date;


            this.NameCustomer = a.NameCustomer;
            this.Direction = a.Direction;
            this.DateString = a.Date.ToString("yyyy-MM-dd");
            this.HourString = a.Date.ToString("HH:mm");


            this.statusName = a.AppoimentStatus.Name;

            if (a.Appoiment_Folios != null)
            {
                List<Appoiment_FoliosVM> List = new List<Appoiment_FoliosVM>();
                foreach (var item in a.Appoiment_Folios)
                {
                    List.Add(new Appoiment_FoliosVM(item));
                }
                this.Item = List;
            }

        }
    }
}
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

namespace ITNS.ERP.Web.ViewModels
{
    public class TechnicalAssigendVM
    {
        public int? Id { get; set; }
        public int? FolioId_Fk { get; set; }
        public int? TechnicalId_Fk { get; set; }
        public string NameTecnichal { get; set; }
        public int StatusId_Fk { get; set; }
        public string StatusName { get; set; }
        public string Comment { get; set; }
        public string nameCustomer { get; set; }
        public string Direction { get; set; }
        public string NameLegal { get; set; }
        public string Code { get; set; }
        public string Serie { get; set; }
        public string Description { get; set; }
        public string StatusFolio { get; set; }
        public int? IdFolio { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Prefix { get; set; }
        public int UserId { get; set; }

        public List<TechnicalVM> LstTechnical { get; set; }
        public TechnicalAssigendVM() { }
        public TechnicalAssigendVM(Model.AssignedTechnicians ta)
        {
            this.Id = ta.Id;
            this.FolioId_Fk = ta.FolioId_Fk;
            this.TechnicalId_Fk = ta.TechnicalId_Fk;
            this.StatusId_Fk = ta.StatusId_Fk;
            this.NameTecnichal = string.Format("{0} {1}", ta.Technical.User.Name, ta.Technical.User.LastName);
            this.Comment = ta.Comment;
            this.StatusName = ta.TechnicalStatus.Name;
            this.Prefix = string.Format("{0}{1}", ta.Folios.Company.CompanyStartFolio.PrefixHelpDesk, ta.Folios.Folio);
            this.UserId = ta.Technical.User.Id;
        }
        public TechnicalAssigendVM(Model.AssignedTechnicians ta, bool isDataFolio)
        {
            this.Id = ta.Id;
            this.FolioId_Fk = ta.FolioId_Fk;
            this.TechnicalId_Fk = ta.TechnicalId_Fk;
            this.StatusId_Fk = ta.StatusId_Fk;
            this.NameTecnichal = string.Format("{0} {1}", ta.Technical.User.Name, ta.Technical.User.LastName);
            this.Comment = ta.Comment;
            this.StatusName = ta.TechnicalStatus.Name;
            this.nameCustomer = ta.Folios.Contract_Series == null ? "" : ta.Folios.Contract_Series.Contract.Customer.Name;

            this.Direction = ta.Folios.Contract_Series == null ? "" : ta.Folios.Contract_Series.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.FullAddres;
            this.NameLegal = ta.Folios.Contract_Series == null ? "" : ta.Folios.Contract_Series.Contract.Company.LegalName;
            this.Code = ta.Folios.Contract_Series == null ? "" : ta.Folios.Contract_Series.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code;
            this.Serie = ta.Folios.Contract_Series == null ? "" : ta.Folios.Contract_Series.Warehouse_LotItem.NoSerie;
            this.Description = ta.Folios.Contract_Series == null ? "" : ta.Folios.Contract_Series.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name;
            this.StatusFolio = ta.Folios.Estatus.Name == null ? "" : ta.Folios.Estatus.Name;
            this.IdFolio = ta.Folios.Id;
            this.Phone = ta.Folios.Phone == null ? "" : ta.Folios.Phone;
            this.Email = ta.Folios.Email == null ? "" : ta.Folios.Email;

            this.Prefix = string.Format("{0}{1}", ta.Folios.Company.CompanyStartFolio.PrefixHelpDesk, ta.Folios.Folio);

            //List<TechnicalVM> ListComents = new List<TechnicalVM>();
            //ta.Technical.ToList().ForEach(coment => ListComents.Add(new TechnicalVM(coment)));
            //this.Item = ListComents;
        }
    }
}
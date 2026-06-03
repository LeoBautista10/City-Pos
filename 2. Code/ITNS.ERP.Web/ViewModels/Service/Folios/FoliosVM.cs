using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.ViewModels.Service.Folios;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace ITNS.ERP.Web.ViewModels
{
    public class FoliosVM : IValidatableObject
    {
        public int? Id { get; set; }
        public int? Folio { get; set; }
        public string Prefix { get; set; }

        public ResponsibleDepartment? ResponsibleDepartment { get; set; }
        public int? ResponsibleDepartmentValue { get; set; }
        public int? CustomerId { get; set; }
        public List<BreathalysersVM> Lst_Breathalysers { get; set; }
        public string Full_Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Full_NameCustomer { get; set; }

        public int? ContractId { get; set; }
        public Contract_SeriesVM Contract_SeriesVM { get; set; }
        public string Serie { get; set; }

        public string Comment { get; set; }
        public int? ChannelId { get; set; }
        public string ChannelName { get; set; }
        public int? TypeServiceId { get; set; }
        public string TypeServiceName { get; set; }
        public string InitialDiagnostic { get; set; }
        public int? EstatusId { get; set; }
        public string Estatus { get; set; }
        public string SubStatus { get; set; }
        public int SubStatusId { get; set; }
        public string CreatedDate { get; set; }

        public string Apppoiment_id { get; set; }
        public string dateAppoiment { get; set; }
        public string cityApppoiment { get; set; }
        public string DateClosed { get; set; }
        public string HoursClosed { get; set; }
        public string PrefixAppoiment { get; set; }
        public string OfficeService { get; set; }
        public string CommentClosed { get; set; }
        public string SubStatusChange { get; set; }
        public string Article { get; set; }

        public List<string> ObservationsFiles { get; set; }
        public List<Folios_FileVM> Folio_Files { get; set; }
        public List<Folios_CommentsVM> Item { get; set; }
        public List<TechnicalAssigendVM> Technical { get; set; }
        public List<Folios_LogVM> Lst_logs { get; set; }
        public List<Folios_Diagnostics_SolutionVM> ItemDiagnostic { get; set; }
        public List<Folios_File_SupportVM> FileSupport { get; set; }

        public List<Appoiment_FoliosVM> AppoimentFolio { get; set; }
        public List<Folio_Questions_AnswerVM> Lst_Answers { get; set; }
        public bool ShowQuizTab { get; set; } = false;
        public bool IsMime { get; set; } = false;
        public bool IsShowEdit { get; set; }
        public bool IsShowAppoimentTechnical { get; set; }
        public bool Unfinished { get; set; } = false;
        public string NameUserString { get; set; }

        public bool Breathalysers { get; set; }

        public List<Folios_SparePartsVM> LstSpareParts { get; set; }

        public FoliosVM()
        {
            this.ShowQuizTab = false;
            this.ResponsibleDepartment = Model.System.enums.ResponsibleDepartment.Ingenieria;
            this.ResponsibleDepartmentValue = (int)Model.System.enums.ResponsibleDepartment.Ingenieria;
            this.Contract_SeriesVM = new Contract_SeriesVM();
        }


        public FoliosVM(Model.Folios f, int CurrentUserId)
        {
            this.Contract_SeriesVM = new Contract_SeriesVM();

            this.Id = f.Id;
            this.Folio = f.Folio;
            this.Prefix = string.Format("{0}{1}", f.Company.CompanyStartFolio.PrefixHelpDesk, f.Folio);
            this.Full_Name = f.Full_Name;
            this.EstatusId = f.EstatusId_Fk;
            this.Estatus = f.Estatus?.Name ?? "";
            this.SubStatus = f.SubEstatus.Name;
            this.Phone = f.Phone;
            this.Email = f.Email;
            this.ResponsibleDepartment = f.ResponsibleDepartment;
            this.ResponsibleDepartmentValue = (int)f.ResponsibleDepartment;

            this.CustomerId = f.Cat_CustomerId_FK;
            this.SubStatusId = f.SubEstatusId_Fk.Value;

            this.Full_NameCustomer = f.Customer == null ? f.Full_NameCustomer : string.Format("{0}|{1}", f.Customer.Code, f.Customer.Name);
            this.ContractId = f.Contract_SeriesId_Fk;

            if (f.Contract_Series != null)
                this.Contract_SeriesVM = new Contract_SeriesVM(f.Contract_Series);




            this.Comment = f.Comment;
            this.ChannelId = f.ChannelId_FK;
            this.ChannelName = f.Channel?.Name ?? "";
            this.TypeServiceId = f.Type_ServiceId_FK;
            this.TypeServiceName = f.TypeService?.Name ?? "";
            this.InitialDiagnostic = f.Initial_Diagnostic;
            this.Serie = this.Contract_SeriesVM?.Serie;
            this.Article = this.Contract_SeriesVM.Model == null ? "" : string.Format("{0}|{1}", this.Contract_SeriesVM?.Model, this.Contract_SeriesVM?.Description);

            List<Folios_CommentsVM> ListComents = new List<Folios_CommentsVM>();
            f.Folio_Comments.ToList().ForEach(coment => ListComents.Add(new Folios_CommentsVM(coment)));
            this.Item = ListComents;

            List<Folios_FileVM> ListFolioFiles = new List<Folios_FileVM>();
            f.Folio_File.ToList().ForEach(file => ListFolioFiles.Add(new Folios_FileVM(file)));
            this.Folio_Files = ListFolioFiles;

            List<Folios_File_SupportVM> ListFolioFilesSuport = new List<Folios_File_SupportVM>();
            f.Folios_File_Support.ToList().ForEach(file => ListFolioFilesSuport.Add(new Folios_File_SupportVM(file)));
            this.FileSupport = ListFolioFilesSuport;

            if (f.AssignedTechnicians != null)
            {
                List<TechnicalAssigendVM> List = new List<TechnicalAssigendVM>();
                foreach (var item in f.AssignedTechnicians)
                {
                    if (item.StatusId_Fk != 3)
                        List.Add(new TechnicalAssigendVM(item));
                }
                this.Technical = List;
            }


            this.CreatedDate = f.Created_Date.ToString("yyyy-MM-dd");


            var folio = f.Appoiment_Folios
                .OrderByDescending(z => z.Created_Date)
                .FirstOrDefault();



            //if (folio != null &&
            //(folio.Appoiment.AppoimentStatusId_Fk != 6 && folio.Appoiment.AppoimentStatusId_Fk != 7) &&
            //(folio.Appoiment.AppoimentStatusId_Fk == 5 && f.EstatusId_Fk == 7))
            //{
            //    this.PrefixAppoiment = string.Format("{0}{1}", f.Company.CompanyStartFolio.PrefixHelpDeskAppoiment, folio.Appoiment.Folio);
            //    this.dateAppoiment = folio.Appoiment.Date.ToString("yyyy-MM-dd HH:mm");
            //    this.cityApppoiment = string.Format("{0},{1}", folio.Folios.Contract_Series?.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.City.Name,
            //                                       folio.Folios.Contract_Series?.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.City.State.Name);
            //}
            //if (folio != null)
            //{
            //    if ((folio.Appoiment.AppoimentStatusId_Fk != 6 ) && (folio.Appoiment.AppoimentStatusId_Fk != 5 && f.EstatusId_Fk != 1))
            //    {
            //        this.PrefixAppoiment = string.Format("{0}{1}", f.Company.CompanyStartFolio.PrefixHelpDeskAppoiment, folio.Appoiment.Folio);
            //        this.dateAppoiment = folio.Appoiment.Date.ToString("yyyy-MM-dd HH:mm");
            //        this.cityApppoiment = string.Format("{0},{1}", folio.Folios.Contract_Series?.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.City.Name,
            //                                        folio.Folios.Contract_Series?.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.City.State.Name);
            //    }
            //}

            if (folio != null)
            {
                if (!(folio.Appoiment.AppoimentStatusId_Fk == 6 || folio.Appoiment.AppoimentStatusId_Fk == 7 ||(folio.Appoiment.AppoimentStatusId_Fk == 5 && f.EstatusId_Fk == 1)))
                {
                    this.PrefixAppoiment = string.Format("{0}{1}", f.Company.CompanyStartFolio.PrefixHelpDeskAppoiment, folio.Appoiment.Folio);
                    this.dateAppoiment = folio.Appoiment.Date.ToString("yyyy-MM-dd HH:mm");
                    this.cityApppoiment = string.Format("{0},{1}", folio.Folios.Contract_Series?.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.City.Name,
                                                        folio.Folios.Contract_Series?.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.City.State.Name);
                }
            }



            if (f.EstatusId_Fk == 7)
            {
                if (f.Modified_Date != null)
                {
                    var date = f.Modified_Date;
                    this.DateClosed = date.Value.ToString("yyyy-MM-dd");
                    this.HoursClosed = date.Value.ToString("HH:mm");

                    this.CommentClosed = f.Folio_Comments
                .OrderByDescending(z => z.Created_Date)
                .Select(z => z.Comment)
                .FirstOrDefault();
                } // OBTENGO EL ULTIMO COMENTARIO QUE QUE SERIA EL DE CIERRE

            }
            else
            {
                this.DateClosed = "";
                this.HoursClosed = "";
                this.CommentClosed = "";
            }

            this.SubStatusChange = f.SubEstatus.TypeChange;

            List<Folios_LogVM> ListLog = new List<Folios_LogVM>();
            f.Folios_Log.ToList().ForEach(log => ListLog.Add(new Folios_LogVM(log)));
            this.Lst_logs = ListLog;


            this.OfficeService = f.AssignedTechnicians.Where(t => t.StatusId_Fk == 1 || t.StatusId_Fk == 2).Select(t => t.Technical.ServiceOffice.Name).FirstOrDefault();

            if (f.Folios_Diagnostics_Solution != null)
            {
                List<Folios_Diagnostics_SolutionVM> List = new List<Folios_Diagnostics_SolutionVM>();
                foreach (var item in f.Folios_Diagnostics_Solution)
                {
                    List.Add(new Folios_Diagnostics_SolutionVM(item));
                }
                this.ItemDiagnostic = List;
            }




            if (f.Appoiment_Folios != null)
            {
                List<Appoiment_FoliosVM> ListFile = new List<Appoiment_FoliosVM>();
                foreach (var item in f.Appoiment_Folios)
                {
                    ListFile.Add(new Appoiment_FoliosVM(item));
                }
                this.AppoimentFolio = ListFile;
            }


            List<Folio_Questions_AnswerVM> ListQuestionsAnswers = new List<Folio_Questions_AnswerVM>();
            f.Folio_Questions_Answer.ToList().ForEach(questions => ListQuestionsAnswers.Add(new Folio_Questions_AnswerVM(questions)));
            this.Lst_Answers = ListQuestionsAnswers;


            List<BreathalysersVM> breathalysersVMs = new List<BreathalysersVM>();
            f.Folios_Breathalyser.ToList().ForEach(breathalyser => breathalysersVMs.Add(new BreathalysersVM(breathalyser)));
            this.Lst_Breathalysers = breathalysersVMs;

            this.ShowQuizTab = (this.ItemDiagnostic.Count >= 2 && this.AppoimentFolio.Count > 0 && this.FileSupport.Count > 0 && this.FileSupport.Any(c=>c.Active));

            this.IsMime = f.AssignedTechnicians.Any(a => a.Technical.UserId_Fk == CurrentUserId && (a.StatusId_Fk == 1 || a.StatusId_Fk == 2));
            this.IsShowEdit = f.AssignedTechnicians.Any(a => a.Technical.UserId_Fk == CurrentUserId && (a.StatusId_Fk == 2));
            this.IsShowAppoimentTechnical = f.Appoiment_Folios.Any(a => a.Folios.AssignedTechnicians.Any(b => b.Technical.UserId_Fk == CurrentUserId && b.Appoiment?.AppoimentStatusId_Fk==1));

            this.NameUserString = f.User.FullName;

            //this.Breathalysers = f.ResponsibleDepartment == Model.System.enums.ResponsibleDepartment.Alcoholimetros && f.AssignedTechnicians.Any(a => a.Technical.UserId_Fk == CurrentUserId && (a.StatusId_Fk == 1));
            this.Breathalysers = f.ResponsibleDepartment == Model.System.enums.ResponsibleDepartment.Alcoholimetros && f.AssignedTechnicians.Any();


            List<Folios_SparePartsVM> ListSpareParts = new List<Folios_SparePartsVM>();
            f.Folios_SpareParts.ToList().ForEach(SpareParts => ListSpareParts.Add(new Folios_SparePartsVM(SpareParts)));
            this.LstSpareParts = ListSpareParts;


        }

        public FoliosVM(Model.Folios f)
        {


            this.Id = f.Id;
            this.Folio = f.Folio;
            this.Prefix = string.Format("{0}{1}", f.Company.CompanyStartFolio.PrefixHelpDesk, f.Folio);
            this.Full_Name = f.Full_Name;
            this.EstatusId = f.EstatusId_Fk;
            this.Estatus = f.Estatus?.Name ?? "";
            this.SubStatus = f.SubEstatus.Name;
            this.Phone = f.Phone;
            this.Email = f.Email;
            this.ResponsibleDepartment = f.ResponsibleDepartment;
            this.ResponsibleDepartmentValue = (int)f.ResponsibleDepartment;
            this.CustomerId = f.Cat_CustomerId_FK;


            this.Full_NameCustomer = f.Customer == null ? f.Full_NameCustomer : string.Format("{0}|{1}", f.Customer.Code, f.Customer.Name);
            this.ContractId = f.Contract_SeriesId_Fk;

            List<Folios_LogVM> ListLog = new List<Folios_LogVM>();
            f.Folios_Log.ToList().ForEach(log => ListLog.Add(new Folios_LogVM(log)));
            this.Lst_logs = ListLog;

            List<BreathalysersVM> breathalysersVMs = new List<BreathalysersVM>();
            f.Folios_Breathalyser.ToList().ForEach(breathalyser => breathalysersVMs.Add(new BreathalysersVM(breathalyser)));
            this.Lst_Breathalysers = breathalysersVMs;


            List<Folios_SparePartsVM> ListSpareParts = new List<Folios_SparePartsVM>();
            f.Folios_SpareParts.ToList().ForEach(SpareParts => ListSpareParts.Add(new Folios_SparePartsVM(SpareParts)));
            this.LstSpareParts = ListSpareParts;


        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new FoliosVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}
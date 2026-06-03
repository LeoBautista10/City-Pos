using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels
{
    public class LogVM
    {
        //public int? Cat_CompanyId { get; set; }
        public string Folio { get; set; }
        public bool AddModify { get; set; }//Add=true Modifi=false
        public bool OperationSuccessful { get; set; }
        public string Comments { get; set; }
        public LogType LogType { get; set; }
        public DateTime Date { get; set; }
        public List<LogItemVM> Items { get; set; }
        public LogVM(Model.Log l)
        {
            //this.Cat_CompanyId = l.Cat_CompanyId_FK;
            this.Folio = l.Folio;
            this.AddModify = l.AddModify;
            this.OperationSuccessful = l.OperationSuccessful;
            this.Comments = l.Comments;
            this.LogType = l.LogType;
            this.Date = l.Created_Date;

            if (l.LogItem != null)
            {
                List<LogItemVM> logItemsVm = new List<LogItemVM>();
                l.LogItem.ToList().ForEach(item => logItemsVm.Add(new LogItemVM(item)));
                this.Items = logItemsVm;
            }

           

           
        }
        public LogVM(string l, bool Add, bool OperationSuccessful, string error, LogType LogType)
        {
            //this.Cat_CompanyId = l.Cat_CompanyId_FK;
            this.Folio = l;
            this.AddModify = Add;
            this.OperationSuccessful = OperationSuccessful;
            this.Comments = error;
            this.LogType = LogType;
        }

        public LogVM(string l, bool Add, bool OperationSuccessful, string error, LogType LogType, List<LogItem> lstItems)
        {
            //this.Cat_CompanyId = l.Cat_CompanyId_FK;
            this.Folio = l;
            this.AddModify = Add;
            this.OperationSuccessful = OperationSuccessful;
            this.Comments = error;
            this.LogType = LogType;


            
            if (lstItems != null)
            {
                List<LogItemVM> logItemsVm = new List<LogItemVM>();
                lstItems.ToList().ForEach(item => logItemsVm.Add(new LogItemVM(item)));
                this.Items = logItemsVm;
            }

          
        }

        public LogVM() { }
    }
}
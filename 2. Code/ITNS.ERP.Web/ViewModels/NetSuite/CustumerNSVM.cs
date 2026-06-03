using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.NetSuite
{
    public class CustumerNSVM
    { 
        public CustumerNSVM() { rows = new List<CustumerItemNSVM>(); }
        public List<CustumerItemNSVM> rows { get; set; }

        public string next_page { get; set; }
        public bool last_page { get; set; }
        public int  rows_retrieved { get; set; }
    }

    public class CustumerItemNSVM
    {
        public CustumerItemNSVM() { }
        public string basic_customfieldlist_customfield_custentityrfc { get; set; }
        public string basic_customfieldlist_customfield_custentity_cfdi_nombrefiscal { get; set; } 
        public int basic_internalid_searchvalue_internalid { get; set; }
    }
}
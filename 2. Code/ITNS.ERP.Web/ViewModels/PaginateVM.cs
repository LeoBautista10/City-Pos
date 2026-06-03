using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class PaginateVM<T>
    {
        public IEnumerable<T> rows { get; private set; }
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        public int DataPerPage { get; private set; }

        public int total { get; set; }

        public PaginateVM(IEnumerable<T> Data, int CurrentPage, int TotalPages, int DataPerPage,int Total)
        {
            this.rows = Data;
            this.CurrentPage = CurrentPage;
            this.TotalPages = TotalPages;
            this.DataPerPage = DataPerPage;
            this.total = Total;
        }

        public PaginateVM()
        {

        }
    }
}
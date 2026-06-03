using ITNS.ERP.Web.ViewModels.Warehouses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class HistoryPaginateVM : PaginateVM<HistoryVM>
    {
        public decimal TotalCargo { get; set; }
        public decimal TotalAbono { get; set; }
        public decimal GranTotal { get; set; }

        public HistoryPaginateVM(IEnumerable<HistoryVM> data, int currentPage, int totalPages, int dataPerPage, int total)
            : base(data, currentPage, totalPages, dataPerPage, total)
        {
            
        }

        public HistoryPaginateVM() { }
    }
}
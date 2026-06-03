using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels
{
    public class PaginateVM<T>
    {
        public IEnumerable<T> Data { get; private set; }
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        public int DataPerPage { get; private set; }


        public PaginateVM(IEnumerable<T> Data, int CurrentPage, int TotalPages, int DataPerPage)
        {
            this.Data = Data;
            this.CurrentPage = CurrentPage;
            this.TotalPages = TotalPages;
            this.DataPerPage = DataPerPage;
        }

        public PaginateVM()
        {

        }

    }
}

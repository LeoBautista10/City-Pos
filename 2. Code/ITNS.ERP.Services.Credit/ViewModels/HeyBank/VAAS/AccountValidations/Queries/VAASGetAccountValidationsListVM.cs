using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.VAAS.AccountValidations.Queries
{
    public class VAASGetAccountValidationsListVM
    {
        public List<VAASGetAccountValidationsVM> validationsList { get; set; }

    }
    public class VAASGetAccountValidationsVM
    {
        public string accountNumber { get; set; }
        public int accountTypeId { get; set; }
        public string status { get; set; }
        public string reasonRejection { get; set; }
        public List<VAASGetAccountValidationsAccountHolderVM> accountHolders { get; set; }
        public string cda { get; set; }
    }

    public class VAASGetAccountValidationsAccountHolderVM
    {
        public string name { get; set; }
        public string type { get; set; }
        public string rfc { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.MoonFlow
{
    public class ManageClientB2CMassiveVM
    {
        public bool sendEmail { get; set; }
        public List<ManageClientB2CMassiveDatumVM> data { get; set; }
    }
    public class ManageClientB2CMassiveDatumVM
    {
        public string cellphone1 { get; set; }
        public string cellphone1CountryCode { get; set; }
        public int documentTypeId { get; set; }
        public string documentNumber { get; set; }
        public string email1 { get; set; }
        public string externalClientId { get; set; }
        public string lastName { get; set; }
        public string name { get; set; }
        public string gender { get; set; }
        public bool active { get; set; }
        public bool lastPaymentStatus { get; set; }
        public int favoriteCommunicationChannelId { get; set; }
        public int favoritePaymentMethodId { get; set; }
        public string birthdate { get; set; }
        public bool deleted { get; set; }
    }
}

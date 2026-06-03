using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.Arcadial.TodoPuntos
{
   public class InscriptionDTO
    {
        public string name { get; set; }
        public string lastName { get; set; }
        public int phoneNumber { get; set; }
        public string birthDate { get; set; }
        public string email { get; set; }
        public int zipCode { get; set; }
        public string gender { get; set; }
        public string cardNumber { get; set; }
        public string storeId { get; set; }
        public AdditionalInfo additionalInfo { get; set; }
    }
    public class AdditionalInfo
    {
        public string favoriteBrand { get; set; }
    }

}

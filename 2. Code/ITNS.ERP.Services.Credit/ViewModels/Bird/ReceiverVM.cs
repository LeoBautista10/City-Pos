using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Bird
{
    public class ReceiverVM
    {
        public List<Contact> contacts { get; set; }

    }
    public class Contact
    {
        public string identifierValue { get; set; }
    }
}

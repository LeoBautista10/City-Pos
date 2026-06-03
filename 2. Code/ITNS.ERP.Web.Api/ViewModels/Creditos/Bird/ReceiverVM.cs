using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.Bird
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
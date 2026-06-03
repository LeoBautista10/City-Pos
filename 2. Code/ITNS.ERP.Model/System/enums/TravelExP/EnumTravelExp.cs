using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.TravelExP
{
    public enum TypeDep
    {
        [Display(ResourceType = typeof(Resource), Name = "Administrative")]
        Admin = 1,
        [Display(ResourceType = typeof(Resource), Name = "Sales")]
        Sales = 2 
    }
    public enum TypeRegion
    {
        [Display(ResourceType = typeof(Resource), Name = "National")]
        National = 1,
        [Display(ResourceType = typeof(Resource), Name = "Foreign")]
        Foreign = 2 
    }
     
    public enum StatusTravelExP
    {

        [Display(ResourceType = typeof(Resource), Name = "New2")]
        Created = 1,
        [Display(ResourceType = typeof(Resource), Name = "Complete")]
        Complete = 4,
        [Display(ResourceType = typeof(Resource), Name = "DeudoresDiversos")]
        DeudoresDiversos = 5,
        [Display(ResourceType = typeof(Resource), Name = "NoDeducible")]
        NoDeducible = 3,
        [Display(ResourceType = typeof(Resource), Name = "Authorized")]
        Authorized = 2,
    }
    public enum TravItemReject
    {
        [Display(ResourceType = typeof(Resource), Name = "Authorized")]
        Authorized = 1,
        [Display(ResourceType = typeof(Resource), Name = "Rejected")]
        Rejected = 2,
        [Display(ResourceType = typeof(Resource), Name = "Pending2")]
        Pendding = 3
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class SyncSellerCenterVM
    {

        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string APICode { get; set; }
        public string Description { get; set; }
        
        public bool ToSync { get; set; }
        public int? NewOrders { get; set; }
        public string Errors { get; set; }

        public DateTime? LastSync { get; set; }
        
        public List<SyncSellerCenterVM> SyncSellerCenters { get; set; }
        

        public SyncSellerCenterVM(Model.ExternalConnection c) {
            
            this.Id = c.Id;
            this.Name = c.Name;
            this.Description = c.Description;
            
            this.Code = c.Code;
            this.LastSync = c.LastSynchronization;
            this.APICode = c.ApiCode;
        }
        public SyncSellerCenterVM() {
            
            
        }
    }
}
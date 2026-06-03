using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POSSwapVM
    {
        public int? SA_POSId { get; set; }
        public int? SA_POSOriginId { get; set; }
        public string Sa_POSOriginFolio { get; set; }
        public string TAG { get; set; }
        public string ReasonForReturn { get; set; }

        public POSSwapVM(Model.SA_POSSwap s)
        {

            this.SA_POSId = s.SA_POSId_FK;
            this.SA_POSOriginId = s.SA_POS.SwapOriginPOSId_FK;
            this.Sa_POSOriginFolio = s.SA_POS?.POS_Origin?.Folio;

            this.TAG = s.TAG;
            this.ReasonForReturn = s.ReasonForReturn;

        }

        public POSSwapVM()
        {

        }
    }
}
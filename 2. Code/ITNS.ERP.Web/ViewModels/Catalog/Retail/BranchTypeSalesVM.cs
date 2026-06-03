using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Retail
{
    public class BranchTypeSalesVM
    {
        
        public string BranchOffice { get; set; }
        public int? BranchOfficeId { get; set; }

        //public int? BranchClasificationId { get; set; }
        //public int? TypeBranchId { get; set; }
        //public int? DivisionId { get; set; }
        //public int? ZoneId { get; set; }
        //public int? CityId { get; set; }
        //public int?  PlazaId { get; set; }
        //public int? StateId { get; set; }
        public List<BranchTypeSalesItemsVM> BranchTypeSalesItems { get; set; }         
        public BranchTypeSalesVM(Model.Warehouse w) {
            this.BranchOffice = string.Format("{0} | {1}", w.Code, w.Name);
            this.BranchOfficeId = w.Id;
      
            this.BranchTypeSalesItems = w.BranchTypeSales.Select(a => new BranchTypeSalesItemsVM(a))
                                              .ToList();
        }
        public BranchTypeSalesVM() { }

    }
    public class BranchTypeSalesItemsVM { 
    
        public int? RetailTypeSaleId { get; set; }
        public bool IsSelected { get; set; }


        public BranchTypeSalesItemsVM(Model.BranchTypeSales t)
        {
            this.RetailTypeSaleId = t.Cat_Retail_TypeSaleId_FK;
            this.IsSelected = true;

        }

        public BranchTypeSalesItemsVM() {
            
            
        }
        

    }
}
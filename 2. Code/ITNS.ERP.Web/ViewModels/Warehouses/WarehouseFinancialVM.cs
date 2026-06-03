using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class WarehouseFinancialVM
    {
        public WarehouseFinancialVM() { }

        public int? Id { get; set; }
        public int? WHS_WarehouseId { get; set; }
        public int? Cat_FinancialId { get; set; }
        public string Credential { get; set; }
        public string CredentialId { get; set; }
        public  string Warehouse { get; set; }
        public  string Financial { get; set; }
        public int? Retail_FinancialKeyId { get; set; }

        public WarehouseFinancialVM(WarehouseFinancial m)
        {
            this.Id = m.Id;
            this.WHS_WarehouseId = m.WHS_WarehouseId_FK;

            if (m.Cat_RetailFinancialKeysId_FK == null)
            {
                this.Cat_FinancialId = m.Cat_FinancialId_FK;
                this.Credential = m.Credential;
                this.Warehouse = m.Warehouse.Code + " | " + m.Warehouse.Name;
                this.Financial = m.Financial.Code + " | " + m.Financial.Name;
            }
            else
            {
                this.Retail_FinancialKeyId = m.Cat_RetailFinancialKeysId_FK;
                this.Financial = m.Retail_FinancialKeys.Financial.GetDisplayName();
                this.CredentialId = m.Retail_FinancialKeys.CredentialId;
                this.Credential = string.Format("{0} ({1})", m.Retail_FinancialKeys.Credential, m.Retail_FinancialKeys.CredentialId);
            }

            
            
        }


        public WarehouseFinancialVM(UserFinancial m)
        {
            this.Id = m.Id;
            this.WHS_WarehouseId = m.Adm_UserId_FK;
            this.Cat_FinancialId = m.Cat_FinancialId_FK;
            this.Credential = m.Credential;
            this.Warehouse =  m.User.Name;
            this.Financial = m.Financial.Code + " | " + m.Financial.Name;
        }
    }
}
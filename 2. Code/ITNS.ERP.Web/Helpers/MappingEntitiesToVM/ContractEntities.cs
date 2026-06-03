using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;
using ITNS.ERP.Web.ViewModels.Catalog.Taxes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class ContractEntities
    {
        public static void UpdateContract(this Contract mi, ContractVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.NoContract = vm.NoContract;
            mi.StartDate = vm.StartDate.Value;
            mi.EndDate = vm.EndDate.Value;
            mi.PreventiveVisits = vm.PreventiveVisits.Value;
            mi.CorrectVisits = vm.CorrectVisits.Value;
            mi.TypeContractId_FK = vm.TypeContractId_FK.Value;
            mi.CustomerId_FK = vm.CustomerId_FK.Value;
           // mi.WarehouseLotItemId_FK = vm.WarehouseLotItemId_FK.Value;
            mi.ContractStatusId_FK = vm.ContractStatusId_FK;

            ICollection<Contract_Contact> Items = new List<Contract_Contact>();
            if (vm.Item != null)
            {
                foreach (var item in vm.Item)
                {
                    if(item.Id==null)
                    {
                        Contract_Contact _item = new Contract_Contact()
                        {
                            ContractId_FK = mi.Id,
                            Name = item.Name,
                            Phone = item.Phone,
                            Emails = item.Emails,
                            Created_User = UserId,
                            Created_Date = DateTime.Now

                        };

                        mi.Contract_Contact.Add(_item);
                    }
                    
                } 
            }

            var existingIds = mi.Contract_Series.Select(cs => cs.Id).ToList();

            ICollection<Contract_Series> Serie = new List<Contract_Series>();
            if (vm.Series != null)
            {
                foreach (var item in vm.Series)
                {
                   
                        // Verificar si el WarehouseLotItemId_FK no existe en la lista de existentes antes de agregarlo
                        if (!existingIds.Contains((int)item.Id))
                        {
                            Contract_Series _Series = new Contract_Series()
                            {
                                ContractIf_Fk = mi.Id,
                                WarehouseLotItemId_FK = (int)item.Id,
                                Created_User = UserId,
                                Created_Date = DateTime.Now
                            };
                            mi.Contract_Series.Add(_Series);
                        }
                    
                }
            }


            //ICollection<Contract_Series> Serie = new List<Contract_Series>();
            //if (vm.Series != null)
            //{
            //    foreach (var item in vm.Series)
            //    {
            //        if (item.Id == null)
            //        { 
            //            Contract_Series _Series = new Contract_Series()
            //            {
            //                ContractIf_Fk = mi.Id,
            //                WarehouseLotItemId_FK = (int)item.Id,
            //                Created_User = UserId,
            //                Created_Date = DateTime.Now
            //            };
            //        mi.Contract_Series.Add(_Series);
            //        }
            //    }
            //}




            //ICollection<Contract_File> Files = new List<Contract_File>();
            //if(vm.File!=null)
            //{
            //    foreach (var item in vm.File)
            //    {
            //        Contract_File _file = new Contract_File()
            //        {
            //           // ContractId_FK=mi.Id,
            //            Name=item.Name,
            //            Comment=item.Comment
            //        };
            //       // mi.Contract_File.Add(_file);
            //    } 
            //}


            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Companyd_FK = CompanyId;
                mi.ContractStatusId_FK = 1;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
    }
}
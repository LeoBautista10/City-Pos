using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Model.System.enums.Services;
using ITNS.ERP.Web.ViewModels;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class ANPEntities
    {
        public static void UpdateANP(this ANP mi, ANPVM vm, int? Folio, int UserId, int CompanyId, bool Create)
        {

            mi.Folio = Folio.Value;//prov
            mi.SampleId_FK = vm.SampleId.Value;
            mi.Cat_CustomerId_FK = vm.CustomerIdval.Value;
            mi.Cat_TypeDocuemntApprovalId_FK = vm.Cat_TypeDocuemntApprovalId.Value;
            mi.Sys_ANPStausId_FK = 2;
            mi.PartNumber = vm.PartNumber;
            mi.ProjectManager = vm.ProjectManager;
            mi.Observation = vm.Observation;

            ICollection<ANP_Materials> Items = new List<ANP_Materials>();
            if (vm.LstMaterials != null)
            {
                foreach (var item in vm.LstMaterials)
                {

                    ANP_Materials _item = new ANP_Materials()
                    {
                        ANP_ApprovalNewProductsId_FK = mi.Id,
                        ArticleId_FK=item.MaterialId,
                        Code=item.Code,
                        Name=item.Name,
                        ConsumedAmount=item.Amoount.Value,
                        Created_User = UserId,
                        Created_Date = DateTime.Now
                    };
                    mi.ANP_Materials.Add(_item);
                    


                }
            }


            if (Create)
            {


                mi.Cat_CompanyId_FK = CompanyId;
                mi.DateApproval= DateTime.Now;
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
               
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }

        }

        public static void UpdatePlanning(this ANP_Planning mi, ANP_PlanningVM vm, int? Id_ANP, int UserId, bool Create)
        {
            mi.ANP_ApprovalNewProductsId_FK = Id_ANP.Value;
            mi.DateScheduled = vm.DateScheduled;
            mi.Observation = vm.Observation;


            ICollection<ANP_Planning_Machines> Items = new List<ANP_Planning_Machines>();
            if (vm.LstMachines != null)
            {
                foreach (var item in vm.LstMachines)
                {

                    ANP_Planning_Machines _item = new ANP_Planning_Machines()
                    {
                        ANP_PlanningId_FK = mi.Id,
                        MachineId_FK = item.MachineId,
                        Location=item.Location,
                        Order=item.Order,
                        Created_User = UserId,
                        Created_Date = DateTime.Now
                    };
                    mi.ANP_Planning_Machines.Add(_item);



                }
            }



            if (Create)
            {



                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;

            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }

        }

        public static void UpdateQuality(this ANP_Quality mi, ANP_QualityVM vm, int? Id_ANP, int UserId, bool Create)
        {
            mi.ANP_ApprovalNewProductsId_FK = Id_ANP.Value;
            mi.FolioRelease = vm.FolioRelase;
            mi.SpecialInidication = vm.SpecialIndcation;
            mi.PPAP = vm.PPAP;
            mi.Observation = vm.Observation;
            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;

            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }

        }
        public static void UpdateEngineering(this ANP_Engineering mi, ANP_EngineeringVM vm, int? Id_ANP, int UserId, bool Create)
        {
            mi.ANP_ApprovalNewProductsId_FK = Id_ANP.Value;
            mi.FolioTooling = vm.FolioTooling;
            mi.Observation = vm.Observation;
            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;

            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }

        }

        public static void UpdateProduction(this ANP_Production mi, ANP_ProductionVM vm, int? Id_ANP, int UserId, bool Create)
        {
            mi.ANP_ApprovalNewProductsId_FK = Id_ANP.Value;
            mi.Production_Drawing = vm.Production_Drawing;
            mi.Produiction_Suaje = vm.Produiction_Suaje;
            mi.Observation = vm.Observation;
            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;

            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }

        }

        public static void UpdateProcess(this ANP_Process mi, ANP_ProcessVM vm, int? Id_ANP, int UserId, bool Create)
        {
            mi.ANP_ApprovalNewProductsId_FK = Id_ANP.Value;
            mi.TypeProcess = vm.TypeProcess;
            mi.FolioInstructionProcess = vm.FolioInstructionProcess;
            mi.TypePackingId_FK = vm.TypePackingId.Value;
            mi.QuantityPacking = vm.QuantityPacking.Value;
            mi.ReleaseDate = vm.ReleaseDate;
            mi.Observation = vm.Observation;
            


            ICollection<ANP_Process_Machines> Items = new List<ANP_Process_Machines>();
            if (vm.LstMachines != null)
            {
                foreach (var item in vm.LstMachines)
                {

                    ANP_Process_Machines _item = new ANP_Process_Machines()
                    {
                        ANP_ProcessId_FK = mi.Id,
                        MachineId_FK = item.MachineId,
                        Location = item.Location,
                        Name=item.Name,
                        Order = item.Order,
                        Hours = item.Hours,
                        Created_User = UserId,
                        Created_Date = DateTime.Now
                    };
                    mi.ANP_Process_Machines.Add(_item);



                }
            }



            if (Create)
            {



                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;

            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }

        }



    }
}
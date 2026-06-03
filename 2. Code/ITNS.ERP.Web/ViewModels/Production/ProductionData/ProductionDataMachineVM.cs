using ITNS.ERP.Model;
using ITNS.ERP.Localization;
using static ITNS.ERP.Web.Helpers.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Production.ProductionData
{
    public class ProductionDataMachineVM
    {
        public string Process { get; set; }
        public int MachineId { get; set; }
        public string Machine { get; set; }
        public int? OptionalMachineId { get; set; }
        public string OptionalMachine { get; set; }
        public decimal? Hours { get; set; }
        public int Order { get; set; }
        public string ArticleCode { get; set; }
        public decimal? ManHourCost { get; set; }
        public decimal? MachineHourCost { get; set; }
        public decimal? ManHourCost_Total { get; set; }
        public decimal? MachineHourCost_Total { get; set; }

        public ProductionDataMachineVM(ProductionDataMachine pdm)
        {
            this.Process = string.Format("{0} - {1}", pdm.Machine.Process.Code, pdm.Machine.Process.Name);
            this.MachineId = pdm.Cat_MachineId_FK;
            this.Machine = string.Format("{0} - {1}", pdm.Machine.Code, pdm.Machine.Name);

            if (pdm.Cat_OptionalMachineId_FK != null)
            {
                this.OptionalMachineId = pdm.Cat_OptionalMachineId_FK;
                this.OptionalMachine = string.Format("{0} - {1}", pdm.OptionalMachine.Code, pdm.OptionalMachine.Name);
            }
            else
                this.OptionalMachine = "N/A";

            this.Hours = pdm.Hours;
            this.Order = pdm.Order;
            this.ManHourCost = pdm.Machine.LaborAndIndirectCosts.ManHourCost;
            this.MachineHourCost = pdm.Machine.LaborAndIndirectCosts.MachineHourCost;
            this.ManHourCost_Total = this.ManHourCost * this.Hours;
            this.MachineHourCost_Total = this.MachineHourCost * this.Hours;

        }

        public ProductionDataMachineVM(ProductionData_HistoryMachine pdhm)
        {
            this.Process = string.Format("{0} - {1}", pdhm.Machine.Process.Code, pdhm.Machine.Process.Name);
            this.MachineId = pdhm.Cat_MachineId_FK;
            this.Machine = string.Format("{0} - {1}", pdhm.Machine.Code, pdhm.Machine.Name);

            if (pdhm.Cat_OptionalMachineId_FK != null)
            {
                this.OptionalMachineId = pdhm.Cat_OptionalMachineId_FK;
                this.OptionalMachine = string.Format("{0} - {1}", pdhm.OptionalMachine.Code, pdhm.OptionalMachine.Name);
            }
            else
                this.OptionalMachine = "N/A";

            this.Hours = pdhm.Hours;
            this.Order = pdhm.Order;
        }

        public ProductionDataMachineVM() { }

        public IDictionary<string, string> GetDataName()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Process)] = Resource.Process,
                [MemberInfoGetting.GetMemberName(() => this.MachineId)] = Resource.Machine,
                [MemberInfoGetting.GetMemberName(() => this.Hours)] = Resource.Hours
            };

            return Dic;
        }
    }
}
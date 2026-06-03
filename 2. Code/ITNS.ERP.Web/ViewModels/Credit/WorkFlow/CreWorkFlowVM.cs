using ITNS.ERP.Model.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit.WorkFlow
{
    public class CreWorkFlowVM
    {
        public string TipoWorkFlow { get; set; }
        public int TipoWorkFlowId { get; set; }
        public DateTime FechaIni { get; set; }
        public DateTime? FechaFin { get; set; }
        public string WorkFlowTipoEvento { get; set; }
        public int WorkFlowTipoEventoId { get; set; }
        public DateTime FechaIniTipoEvento { get; set; }
        public DateTime? FechaFinTipoEvento { get; set; }
        public CreWorkFlowVM(Cre_WorkFlow_Event_Measurement WorkFlowEventMeasurement)
        {
            this.TipoWorkFlow = WorkFlowEventMeasurement.Cre_WorkFlow_Measurement.Cre_WorkFlowType.Name;
            this.TipoWorkFlowId = WorkFlowEventMeasurement.Cre_WorkFlow_Measurement.Id;
            this.FechaIni = WorkFlowEventMeasurement.Cre_WorkFlow_Measurement.FechaInicio;
            this.FechaFin = WorkFlowEventMeasurement.Cre_WorkFlow_Measurement.FechaFin;

            this.WorkFlowTipoEvento = WorkFlowEventMeasurement.Cre_WorkFlow_TypeEvent.Name;
            this.WorkFlowTipoEventoId = WorkFlowEventMeasurement.Id;
            this.FechaIniTipoEvento = WorkFlowEventMeasurement.FechaInicio;
            this.FechaFinTipoEvento = WorkFlowEventMeasurement.FechaFin;
        }
        public CreWorkFlowVM( ) { }
    }
}







//public class CreWorkFlowVM
//{
//    public string TipoWorkFlow { get; set; }
//    public int TipoWorkFlowId { get; set; }
//    public DateTime FechaIni { get; set; }
//    public DateTime? FechaFin { get; set; }

//    public List<CreWorkFlowEventVM> CreWorkFlowEvent { get; set; }
//    public CreWorkFlowVM(Cre_WorkFlow_Measurement WorkFlowEventMeasurement)
//    {
//        this.TipoWorkFlow = WorkFlowEventMeasurement.Cre_WorkFlowType.Name;
//        this.TipoWorkFlowId = WorkFlowEventMeasurement.Id;
//        this.FechaIni = WorkFlowEventMeasurement.FechaInicio;
//        this.FechaFin = WorkFlowEventMeasurement.FechaFin;

//        this.CreWorkFlowEvent = WorkFlowEventMeasurement.Cre_WorkFlowEventMeasurement.Select(x => new CreWorkFlowEventVM(x)).ToList();


//    }
//    public CreWorkFlowVM() { }
//}

//public class CreWorkFlowEventVM
//{
//    public string WorkFlowTipoEvento { get; set; }
//    public int WorkFlowTipoEventoId { get; set; }
//    public DateTime FechaIniTipoEvento { get; set; }
//    public DateTime? FechaFinTipoEvento { get; set; }
//    public CreWorkFlowEventVM(Cre_WorkFlow_Event_Measurement Cre_WorkFlowMeasurement)
//    {
//        this.WorkFlowTipoEvento = Cre_WorkFlowMeasurement.Cre_WorkFlow_TypeEvent.Name;
//        this.WorkFlowTipoEventoId = Cre_WorkFlowMeasurement.Id;
//        this.FechaIniTipoEvento = Cre_WorkFlowMeasurement.FechaInicio;
//        this.FechaFinTipoEvento = Cre_WorkFlowMeasurement.FechaFin;
//    }
//}
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Model.System.enums.Services;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Contract;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Service.Folios
{
    public class Folios_LogBreathalyserVM
    {
        
        public int? Id { get; set; }
        public int? FolioLogId { get; set; }
        public int? Folio_BreathalyserId { get; set; }
        public string Serie { get; set; }
        public BreathalyzerStatus? EntryStatus { get; set; }
        public string EntryStatusText { get; set; }
        public BreathalyzerStatus ExitStatus { get; set; }
        public string ExitStatusText { get; set; }
        public bool Warning { get; set; }

        public Folios_LogBreathalyserVM() { }
        public Folios_LogBreathalyserVM(Model.Folios_Log_Breathalyser l)
        {
            this.Id = l.Id;
            this.FolioLogId = l.FolioLogId_FK;
            this.Folio_BreathalyserId = l.FolioBreathalyserId_FK;
            this.Serie = l.Folios_Breathalyser?.NoSerie;

            this.EntryStatus = l.EntryStatus;
            this.EntryStatusText =l.EntryStatus!=null? GetTextStatus(l.EntryStatus.Value):"";
            this.ExitStatus = l.ExitStatus;
            this.ExitStatusText = GetTextStatus(l.ExitStatus);
            this.Warning = false;
            if (l.ExitStatus== BreathalyzerStatus.Detenido)
            {
                this.Warning = true;
            }
        }

        private string GetTextStatus(BreathalyzerStatus status)
        {
            switch (status)
            {
                case BreathalyzerStatus.Recibido:
                    return Resource.Received;
                case BreathalyzerStatus.Calibracion:
                    return Resource.Calibration;
                case BreathalyzerStatus.ADesecho:
                    return "Scrap";
                case BreathalyzerStatus.Terminado:
                    return Resource.Finished;
                case BreathalyzerStatus.Detenido:
                    return Resource.Stopped;
                default:
                    return "N/A";
            }
        }
    }
}
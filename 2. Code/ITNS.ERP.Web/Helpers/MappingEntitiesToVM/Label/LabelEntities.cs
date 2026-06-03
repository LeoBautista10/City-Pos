using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Label
{
   class LabelEntities
    {
        [LabelFieldAttribute("Den_Distin")]
        public string Den_Distin { get; set; }

        [LabelFieldAttribute("Den_General")]
        public string Den_General { get; set; }

        [LabelFieldAttribute("Referencia")]
        public string Referencia { get; set; }

        [LabelFieldAttribute("Serie")]
        public string Serie { get; set; }

        [LabelFieldAttribute("Caducidad")]
        public string Caducidad { get; set; }

        [LabelFieldAttribute("Conteint")]
        public string Conteint { get; set; }

        [LabelFieldAttribute("QR")]
        public string QR { get; set; }

        [LabelFieldAttribute("ImportData")]
        public string ImportData { get; set; }

        [LabelFieldAttribute("ImportDataFullAddres")]
        public string ImportDataFullAddres { get; set; }

        [LabelFieldAttribute("Icon1")]
        public string Icon1 { get; set; }

        [LabelFieldAttribute("DirecctionProv")]
        public string DirecctionProv { get; set; }

        [LabelFieldAttribute("Register")]
        public string Register { get; set; }

        [LabelFieldAttribute("Icon2")]
        public string Icon2 { get; set; }

        [LabelFieldAttribute("LotItemFolio")]
        public string LotItemFolio { get; set; }

        [LabelFieldAttribute("Legend")]
        public string Legend { get; set; }


    }
}
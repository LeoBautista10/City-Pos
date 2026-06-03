using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class LabelInfoVM
    {
        public LabelInfoVM() { }
        public LabelInfoVM(Label_Info label_Info) 
        {

            this.DirecctionProv = label_Info.DirecctionProv; 
            this.DirecctionAc = label_Info.DirecctionAc; 

            this.Label_DesingId_FK = label_Info.Label_DesingId_FK;

            this.Den_Distin = label_Info.Den_Distin;
            this.Den_General = label_Info.Den_General;
            this.Conteint = label_Info.Conteint;
            this.Register = label_Info.Register;
            this.Import = label_Info.Import;
            this.Leyend = label_Info.Leyend;
            this.Import_String = label_Info.Import_String;
            this.Leyend_String = label_Info.Leyend_String;
            this.Quantity = label_Info.Quantity;
            this.QuantityBox = label_Info.QuantityBox;
        }

        public string DirecctionProv { get; set; } 
        public string DirecctionAc { get; set; } 
        public List<int> labelIcon { get; set; }

        public int? Label_DesingId_FK { get; set; }

        public string Den_Distin { get; set; }
        public string Den_General { get; set; }
        public string Conteint { get; set; }
        public string Register { get; set; }
        public bool Import { get; set; }
        public bool Leyend { get; set; }
        public string Import_String { get; set; }
        public string Leyend_String { get; set; }
        public bool Quantity { get; set; }
        public string QuantityBox { get; set; }

    }
}
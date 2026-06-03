using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Production.ProductionData
{
    public class ProductionDataImagesVM
    {

        public int? Id { get; set; }
        public int? ProductionDataId { get; set; }
        public string NameFile { get; set; }
        public bool Active { get; set; }
        public string Extension { get; set; }

        public ProductionDataImagesVM(ProductionDataImages AI)
        {
            this.Id = AI.Id;
            this.ProductionDataId = AI.ProductionDataId_FK;
            this.NameFile = AI.NameFile;
            this.Active = AI.Active;
            this.Extension = new FileInfo(AI.NameFile).Extension;
        }
        public ProductionDataImagesVM()
        {

        }
    }
}
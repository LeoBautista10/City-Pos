using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class VideoTutorialItemVM
    {
        public int Id { get; set; }
        public int Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string NameFile { get; set; }
        public bool Active { get; set; }
        public int? ParentId { get; set; }
        public int Order { get; set; }
        public bool InDB { get; set; }
        public VideoTutorialItemVM(VideoTutorials vt)
        {
            this.Id = vt.Id;
            this.ParentId = vt.ParentId;
            this.Name = vt.Name;
            this.Description = vt.Description;
            this.NameFile = vt.NameFile;
            this.Active = vt.Active;
            this.Order = vt.Order;
            this.Code = vt.Code;
            this.InDB = true;
        }

        public VideoTutorialItemVM()
        {

        }
    }
}
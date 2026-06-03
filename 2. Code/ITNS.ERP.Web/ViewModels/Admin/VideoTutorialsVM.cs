using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Admin;

namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class VideoTutorialsVM:IValidatableObject
    {
        public int Id { get; set; }
        public int Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string NameFile { get; set; }
        public bool Active { get; set; }
        public int? ParentId { get; set; }
        public int Order { get; set; }
        
        public List<VideoTutorialItemVM> Items { get; set; }
        public VideoTutorialsVM(VideoTutorials vt)
        {
            this.Id = vt.Id;
            this.Code = vt.Code;
            this.ParentId = vt.ParentId;
            this.Name = vt.Name;
            this.Description = vt.Description;
            this.NameFile = vt.NameFile;
            this.Active = vt.Active;
            this.Order = vt.Order;

            if (vt.ChildrenVideoTutorials.Any())
            {
                List<VideoTutorialItemVM> lst = new List<VideoTutorialItemVM>();

                foreach(var item in vt.ChildrenVideoTutorials)
                    lst.Add(new VideoTutorialItemVM(item));

                this.Items = lst;
            }

            
        }

       public VideoTutorialsVM(VideoTutorialItemVM vt)
        {

            this.Code = vt.Code;
            this.Name = vt.Name;
            this.Description = vt.Description;
            this.NameFile = vt.NameFile;
            this.Active = vt.Active;
            this.Order = vt.Order;
            

        }

        public VideoTutorialsVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new VideoTutorialVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Notification.Entities
{
   public class NewIndirectItem
    {
        [NotificationEmailField("Id")]
        public int Id { get; set; }
        [NotificationEmailField("Code")]
        public string Code { get; set; }
        [NotificationEmailField("Name")]
        public string Name { get; set; }
        [NotificationEmailField("Description")]
        public string Description { get; set; }

        public NewIndirectItem(Model.Article i) {
            this.Id = i.Id;
            this.Code = i.Code;
            this.Name = i.Name;
            this.Description = i.Description;
        }
        public NewIndirectItem() { }
    }
}

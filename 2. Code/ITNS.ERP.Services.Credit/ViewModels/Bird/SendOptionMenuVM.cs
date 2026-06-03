using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Bird
{
    public class SendOptionMenuVM
    {
        public ReceiverVM receiver { get; set; }
        public BodyOpMenuVM body { get; set; }
    }
    public class BodyOpMenuVM
    {
        public string type { get; set; }
        public ListOpMenuVM list { get; set; }
    }
    public class ListOpMenuVM
    {
        public List<ItemOpMenuVM> items { get; set; }
        public string title { get; set; }
        public string altText { get; set; }
        public string text { get; set; }
        public ListMetadataOpMenu metadata { get; set; }
    }
    public class ItemOpMenuVM
    {
        public string title { get; set; }
        public List<ActionOpMenuVM> actions { get; set; }
    }
    public class ActionOpMenuVM
    {
        public string type { get; set; }
        public PostbackOpMenuVM postback { get; set; }
    }
    public class PostbackOpMenuVM
    {
        public string payload { get; set; }
        public string text { get; set; }
        public MetadataOpMenuVM metadata { get; set; }
    }
    public class MetadataOpMenuVM
    {
        public DescriptionOpMenuVM description { get; set; }
    }
    public class DescriptionOpMenuVM
    {
        public string label { get; set; }
    }
    public class ListMetadataOpMenu
    {
        public ButtonOpMenuVM button { get; set; }
    }
    public class ButtonOpMenuVM
    {
        public string label { get; set; }
    }

}

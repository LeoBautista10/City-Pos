using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Helpers
{
    public static class BootstrapTabHelper
    {
        public static HtmlString BootstrapTab(this HtmlHelper helper, string Tabs, string Content, int Active = 0, string Id = "", string CssClass = "")
        {
            string id = string.IsNullOrEmpty(Id) ? "myTab" : Id;
            string cssClass = string.IsNullOrEmpty(CssClass) ? string.Empty : CssClass;

            string content = string.Empty;

            string[] separatingStrings = { "||"};

            int i = -1;
            var arrTabs = Tabs.Split(separatingStrings, System.StringSplitOptions.RemoveEmptyEntries);
            content += "<ul class='nav nav-tabs " + cssClass + "' id='" + id + "' role='tablist'>";
            foreach (var tab in arrTabs)
            {
                i++;
                content += BootstrapTabTab(helper, tab, i, i == Active);
            }
            content += "</ul>";

            i = -1;
            var arrContent = Content.Split(separatingStrings, System.StringSplitOptions.RemoveEmptyEntries);
            content += "<div class='tab-content'>";
            foreach (var item in arrContent)
            {
                i++;
                content += BootstrapTabPane(helper, item, i, i == Active);
            }
            content += "</div>";

            return (HtmlString)helper.Raw(content);
        }

        public static HtmlString BootstrapTab(this HtmlHelper helper, List<string> Tabs, List<string> Content, int Active = 0, string Id = "", string CssClass = "")
        {
            string id = string.IsNullOrEmpty(Id) ? "myTab" : Id;
            string cssClass = string.IsNullOrEmpty(CssClass) ? string.Empty : CssClass;

            string content = string.Empty;
            content += "<ul class='nav nav-tabs " + cssClass + "' id='" + id + "' role='tablist'>";

            int i = 0;
            foreach (var tab in Tabs)
            {
                content += BootstrapTabTab(helper, tab, i, i == Active);
            }
            i = 0;
            foreach (var item in Content)
            {
                content += BootstrapTabPane(helper, item, i, i == Active);
            }
            content += "</ul>";

            return (HtmlString)helper.Raw(content);
        }

        public static HtmlString BootstrapTabTab(this HtmlHelper helper, string Label, int Index, bool Active = false)
        {
            string active = Active ? "active" : string.Empty;
            string aria_selected = Active.ToString().ToLower();
            string content = string.Empty;
            content += "<li class='nav-item'>";
            content += "<a class='nav-link " + active + "' id='tab-" + Index + "' data-toggle='tab' href='#tab_" + Index + "' role='tab' aria-controls='products' aria-selected='" + aria_selected + "'>";
            content += Label;
            content += "</a>";
            content += "</li>";
            return (HtmlString)helper.Raw(content);
        }

        public static HtmlString BootstrapTabPane(this HtmlHelper helper, string Content, int Index, bool Active = false)
        {
            string active = Active ? "active show" : string.Empty;
            string content = string.Empty;
            content += "<div class='tab-pane fade " + active + "' id='tab_" + Index + "' role='tabpanel' aria-labelledby='general-tab'>";
            content += Content;
            content += "</div>";
            return (HtmlString)helper.Raw(content);
        }

    }


}
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Helpers
{
    public static class BootstrapCardHelper
    {
        public static HtmlString BootstrapCard(this HtmlHelper helper, string Body = "", string Css = "", string Title = "Crédito Total")
        {

            string content = @"
    <div class='card {css}'>
        <div class='card-header bg-dark text-white'>
            {Title}
        </div>
        <div class='card-body'>
            {Body}
		</div>
	</div>
                ";


            content = content.Replace("{Title}", Title);
            content = content.Replace("{Body}", Body);
            content = content.Replace("{css}", Css);
            return (HtmlString)helper.Raw(content);
        }


    }
}
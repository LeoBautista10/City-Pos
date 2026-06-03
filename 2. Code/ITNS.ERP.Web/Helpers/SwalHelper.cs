using Newtonsoft.Json;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Helpers
{
    public static class SwalHelper
    {
        public static HtmlString SwalConfirm(this HtmlHelper helper, string Message, string ConfirmAction, string CancelAction = "", string Title = "Crédito Total", string ConfirmText = "SI", string CancelText = "NO", int Width = 0)
        {

            string content = @"
                Swal.fire({
                    icon : 'warning',
                    title: '{Title}',
                    showCancelButton: true,
                    allowOutsideClick: false,
                    allowEscapeKey: false,
                    showCancelButton: true,
                    confirmButtonColor: 'green',
                    cancelButtonColor: '#d33',
                    confirmButtonText: '{ConfirmText}',
                    cancelButtonText: '{CancelText}',
                    reverseButtons: true,
                    html: `{Message}`,
                    animation: false,
                ";

            content += Width < 1 ? string.Empty : "width: " + Width + ",";
            content += "})";

            content = content.Replace("{Title}", Title);
            content = content.Replace("{ConfirmText}", ConfirmText);
            content = content.Replace("{CancelText}", CancelText);
            content = content.Replace("{Message}", Message);

            if (!string.IsNullOrEmpty(ConfirmAction))
            {
                content += @".then((result) => { if (result.isConfirmed) { {ConfirmAction} }";
                if (!string.IsNullOrEmpty(CancelAction))
                {
                    content += @" else { {CancelAction} }";
                }
                content += "});";
            }
            else
            {
                content += ";";
            }
            content = content.Replace("{CancelAction}", CancelAction);
            content = content.Replace("{ConfirmAction}", ConfirmAction);
            return (HtmlString)helper.Raw(content);
        }

        public static HtmlString SwalWarning(this HtmlHelper helper, string Message, string Title = "Crédito Total", string Action = "")
        {
            string content = @"
                    Swal.fire({
                        icon: 'warning',
                        title: '{Title}',
                        allowOutsideClick: false,
                        allowEscapeKey: false,
                        html: `{Message}`,
                        reverseButtons: true,
                        animation: false,
                    }).then(function (e) {
                        {Action}
                    });
            ";
            content = content.Replace("{Title}", Title);
            content = content.Replace("{Message}", Message);
            content = content.Replace("{Action}", Action);

            return (HtmlString)helper.Raw(content);
        }

        public static HtmlString SwalSuccess(this HtmlHelper helper, string Message, string Title = "Crédito Total", string Action = "", string CancelAction = "")
        {
            string content = @"
                    Swal.fire({
                        icon: 'success',
                        title: '{Title}',
                        allowOutsideClick: false,
                        allowEscapeKey: false,
                        html: `{Message}`,
                        reverseButtons: true,
                        animation: false,
                    }).then(function (e) {
                        {Action}
                    });
            ";
            content = content.Replace("{Title}", Title);
            content = content.Replace("{Message}", Message);
            content = content.Replace("{Action}", Action);

            return (HtmlString)helper.Raw(content);
        }

        public static HtmlString SwalError(this HtmlHelper helper, string Message, string Title = "Crédito Total", string Action = "")
        {
            string content = @"
                    Swal.fire({
                        icon: 'error',
                        title: '{Title}',
                        allowOutsideClick: false,
                        allowEscapeKey: false,
                        html: `{Message}`,
                        reverseButtons: true,
                        animation: false,
                    }).then(function (e) {
                        {Action}
                    });
            ";
            content = content.Replace("{Title}", Title);
            content = content.Replace("{Message}", Message);
            content = content.Replace("{Action}", Action);

            return (HtmlString)helper.Raw(content);
        }
        public static HtmlString SwalErrorV2(this HtmlHelper helper, string message, string title = "Crédito Total", string action = "")
        {
            var messageJs = JsonConvert.SerializeObject(message ?? "");
            var titleJs = JsonConvert.SerializeObject(title ?? "");

            var content = $@"
                Swal.fire({{
                    icon: 'error',
                    title: {titleJs},
                    allowOutsideClick: false,
                    allowEscapeKey: false,
                    html: {messageJs},
                    reverseButtons: true,
                    animation: false
                }}).then(function(e) {{
                    {action}
                }});
            ";

            return new HtmlString(content);
        }
        public static HtmlString SwalInfo(this HtmlHelper helper, string Message, string Title = "Crédito Total", string Action = "")
        {
            string content = @"
                    Swal.fire({
                        icon: 'info',
                        title: '{Title}',
                        allowOutsideClick: false,
                        allowEscapeKey: false,
                        html: `{Message}`,
                        reverseButtons: true,
                        animation: false,
                    }).then(function (e) {
                        {Action}
                    });
            ";
            content = content.Replace("{Title}", Title);
            content = content.Replace("{Message}", Message);
            content = content.Replace("{Action}", Action);

            return (HtmlString)helper.Raw(content);
        }

    }
}
using System.Web.Mvc;

namespace ITNS.ERP.Web.Helpers.Credit
{
    public class CreditModelStateError
    {
        public static string ErrorTable(ModelStateDictionary ModelState) 
        {
            string result = string.Empty;
            string table = string.Empty;
            foreach (var modelStateKey in ModelState.Keys)
            {
                var modelStateVal = ModelState[modelStateKey];
                foreach (var error in modelStateVal.Errors)
                {
                    var key = modelStateKey;
                    var errorMessage = error.ErrorMessage;
                    var exception = error.Exception;
                    table += "<tr>";
                    table += "<td>" + key + "</td>";
                    table += "<td>" + errorMessage + "</td>";
                    table += "<td>" + exception + "</td>";
                    table += "</tr>";
                }
            }
            if (!string.IsNullOrEmpty(table)) {
                result += "<table>";
                result += "<thead>";
                result += "<tr><th>Key</th><th>Error Message</th><th>Exception</th>";
                result += "<tbody>";
                result += table;
                result += "</tbody>";
                result += "</table>";
            }
            return result;
        }

        public static string ModelErrors(ModelStateDictionary ModelState)
        {
            string result = string.Empty;
            foreach (var modelStateKey in ModelState.Keys)
            {
                var modelStateVal = ModelState[modelStateKey];
                foreach (var error in modelStateVal.Errors)
                {
                    var key = modelStateKey;
                    var errorMessage = error.ErrorMessage;
                    var exception = error.Exception;
                    result += key + ", " + errorMessage + ", " + exception + "|";
                }
            }
            return result;
        }

    }


}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels
{
    public class ResponseServiceSuccessVM
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
    public class ResponseServiceSuccessDecimalVM
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public decimal Value { get; set; }
    }
    public class ResponseServiceSuccessObjectVM
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Value { get; set; }
    }
    public class ResponseServiceSuccessVM<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Value { get; set; }
    }
}

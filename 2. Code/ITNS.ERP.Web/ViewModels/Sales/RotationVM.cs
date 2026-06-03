using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class RotationVM
    {
        public int WarehouseId { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public int ArticleId { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string Class { get; set; }
        public string UM { get; set; }
        public List<string> _Customers { get; set; }
        public decimal Quantity { get; set; }
        public decimal DeparturesPerPeriod { get; set; }
        public decimal Start { get; set; }
        public decimal End { get; set; }
        public decimal AverageCost { get; set; }
        public decimal Total { get; set; }

        public decimal InvPromedio { get; set; }
        public decimal Rotation { get; set; }
        public decimal InvDays { get; set; }


        public string Customers
        {
            get
            {
                if (_Customers != null)
                {
                    string _customers = "";
                    foreach (var item in this._Customers)
                        _customers = string.Format("{0}; ", item);

                    return _customers;

                }
                else
                    return "";
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ResponseWebHookVM
    {
        public O_P_P_Data Data { get; set; }
        public string Webhook_Status { get; set; }
        public string Type { get; set; }
        public long Created_At { get; set; }

    }

    public class O_P_P_Shipping_LineData
    {
        public string Carrier { get; set; }
    }
    public class O_P_P_Shipping_Line
    {
        public List<O_P_P_Shipping_LineData> Data { get; set; }
    }

    public class O_P_P_Payment_Method
    {
        public string Service_Name { get; set; }
        public string Type { get; set; }
        public long Expires_At { get; set; }
        public string Store_Name { get; set; }
    }



    public class O_P_P_Charge
    {
        public List<O_P_P_DataCharges> Data { get; set; }
    }
    public class O_P_P_Order
    {
        public bool Livemode { get; set; }
        public int Amount { get; set; }
        public string Currency { get; set; }
        public string Payment_Status { get; set; }
        public Metadata Metadata { get; set; }
        public O_P_P_Shipping_Line Shipping_Lines { get; set; }
        public O_P_P_Charge Charges { get; set; }
    }

    public class O_P_P_Data
    {
        public O_P_P_Order Object { get; set; }
    }

    public class O_P_P_DataCharges
    {
        public string Id { get; set; }
        public bool Livemode { get; set; }
        public long Created_At { get; set; }
        public string Currency { get; set; }
        public O_P_P_Payment_Method Payment_Method { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public int Amount { get; set; }
        public int Fee { get; set; }
        public string Customer_Id { get; set; }
        public string Order_Id { get; set; }
    }

}

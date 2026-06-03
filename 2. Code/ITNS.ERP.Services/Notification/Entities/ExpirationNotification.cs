using ITNS.ERP.Model;
using System;
using System.Linq;
using System.Collections.Generic;

namespace ITNS.ERP.Services.Notification.Entities
{
    class ExpirationNotification
    {
        [NotificationEmailField("Customer")]
        public string Customer { get; set; }

        [NotificationEmailField("ContractOrder")]
        public string ContractOrder { get; set; }

        [NotificationEmailField("DueDate")]
        public string DueDate { get; set; }

        [NotificationEmailField("ModelEquipment")]
        public string ModelEquipment { get; set; }

        [NotificationEmailField("SerialEquipment")]
        public string SerialEquipment { get; set; }

        public ExpirationNotification() { }
        public ExpirationNotification(Contract c)
        {
            this.Customer = c.Customer.Name;
            this.ContractOrder = c.NoContract;
            this.DueDate = string.Format("{0:dd/MM/yyyy}", c.EndDate);
            this.DueDate = string.Format("{0:dd/MM/yyyy}", c.EndDate);
            //this.ModelEquipment = 
            //this.SerialEquipment = 

            var listModel = c.Contract_Series.Select(cs => cs.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name).ToList();
            var lisSeries = c.Contract_Series.Select(cs => cs.Warehouse_LotItem.NoSerie).ToList();
            this.ModelEquipment = string.Join(",\n", listModel);
            this.SerialEquipment = string.Join(",\n", lisSeries);

        }
    }
}

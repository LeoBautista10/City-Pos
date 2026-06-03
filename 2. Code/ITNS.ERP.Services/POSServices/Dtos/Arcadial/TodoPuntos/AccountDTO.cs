using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.Arcadial.TodoPuntos
{
   public class AccountDTO
    {
        public string accountId { get; set; }
        public int balance { get; set; }
        public List<Coupon> coupons { get; set; }
        public List<Promotion> promotions { get; set; }
        public User user { get; set; }
        public bool canRedeem { get; set; }
    }
    public class Coupon
    {
        public string id { get; set; }
        public string description { get; set; }
        public int remainUses { get; set; }
    }

    public class Promotion
    {
        public string id { get; set; }
        public string description { get; set; }
    }

    public class User
    {
        public string userId { get; set; }
        public string name { get; set; }
    }
}

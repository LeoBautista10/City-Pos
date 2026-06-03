using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SPAccountBalance
    {
        public SPAccountBalance()
        {
        }
        public decimal Balance { get; set; }
        public string Description { get; set; }
        public string Account { get; set; }
        public string ResponsibleUser { get; set; }
    }
} 

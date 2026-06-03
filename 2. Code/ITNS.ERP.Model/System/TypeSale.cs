using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeSale
    {
        public TypeSale()
        {
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual ICollection<Sale> Sale { get; set; }
    }
}
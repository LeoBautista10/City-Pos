using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Group_SpecialOffer:CommonCat
    {
        public Group_SpecialOffer()
        {
            this.Group_SpecialOfferItems = new HashSet<Group_SpecialOfferItems>();
            this.SpecialOfferItems = new HashSet<SpecialOfferItems>();
            this.SpecialOfferItemsGift = new HashSet<SpecialOfferItemsGift>();
        }
        public bool IsItAGiftGroup { get; set; }//Grupo Regalo=True Grupo Promocion =false
        public virtual Company Company { get; set; }
        public virtual ICollection<Group_SpecialOfferItems> Group_SpecialOfferItems { get; set; }
        public virtual ICollection<SpecialOfferItems> SpecialOfferItems { get; set; }
        public virtual ICollection<SpecialOfferItemsGift> SpecialOfferItemsGift { get; set; }
    }
}

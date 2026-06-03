using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers
{
    public class SpecialOfferDaysVM
    {
        public DayOfWeek Day { get; set; }
        public string DayName { get; set; }
        public bool Enable { get; set; } = false;

        public SpecialOfferDaysVM(Model.SpecialOfferDays day)
        {
            this.Day = day.Day;
            this.DayName = Helpers.Utilities.GetDayByDayOfWeek(day.Day);
            this.Enable = true;
        }
        public SpecialOfferDaysVM()
        {

        }
    }
}
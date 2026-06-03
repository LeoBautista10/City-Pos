using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Contract_File : CommonTableTrackingWithId
    {
        public Contract_File()
        { }

        public int Contract_SeriesId_FK { get; set; } 
        public string Name { get; set; }
        public string Comment { get; set; }
        public virtual Contract_Series Contract_Series { get; set; }
        
    }
}

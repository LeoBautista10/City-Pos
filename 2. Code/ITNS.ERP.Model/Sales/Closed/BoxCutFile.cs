using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class BoxCutFile : CommonTableTrackingWithId
    {
        public BoxCutFile()
        { }

        public int POS_BoxCutId_FK { get; set; }
        public string Name { get; set; }

        public virtual BoxCut BoxCut { get; set; }
    }
}

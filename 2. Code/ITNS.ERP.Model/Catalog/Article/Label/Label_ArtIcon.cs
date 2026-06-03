using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Label_ArtIcon : CommonTableTracking
    {
        public Label_ArtIcon()
        {
        }

        public int Cat_ArticleId_FK { get; set; }
        public int Cat_Label_IconId_FK { get; set; }

        public virtual Article Article { get; set; }
        public virtual Label_Icon Label_Icon { get; set; }
    }
}

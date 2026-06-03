using ITNS.ERP.Model.System.enums.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Folios_Questions_Answer
    {
        public Folios_Questions_Answer() { }
        public int FolioId_FK { get; set; }
        public int QuestionId_Fk { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public TypeAnswer TypeAnswer { get; set; } 

        public virtual Folios Folios { get; set; }
        public virtual Questions Questions { get; set; }

    }
}

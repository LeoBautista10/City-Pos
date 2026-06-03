using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class AssetsFile : CommonTableTrackingWithId
    {
        public AssetsFile()
        { }

        public int AssetsId_FK { get; set; }
        public string Name { get; set; }
        public bool IsXML { get; set; }
        public bool IsDown { get; set; } // se va a utilizar para los archivos de tipo baja en los asset

        public virtual Assets Assets { get; set; }
    }
}

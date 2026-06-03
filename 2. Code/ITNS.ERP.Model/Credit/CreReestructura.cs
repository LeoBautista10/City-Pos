using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{

    public class CreReestructura : CommonTableTrackingWithId
    {
        /*            
        Propiedades comunes a todas las tablas

        public int Id { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public int? Modified_User { get; set; }
        public DateTime? Modified_Date { get; set; }

        */

        public TipoReestructuraCredito TipoReestructura { get; set; }
        public int PlazoOriginal { get; set; }
        public decimal MontoOriginal { get; set; }
        public decimal CapitalOriginal { get; set; }
        public decimal InteresOriginal { get; set; }

        public int NuevoPlazo { get; set; }
        public decimal NuevoMonto { get; set; }
        public decimal NuevoCapital { get; set; }
        public decimal NuevoInteres { get; set; }

        public string FotoCliente { get; set; }
        public bool AprobacionFolio { get; set; }
        public DateTime? FechaRestructura { get; set; } // null al crear el registro. Se guarda fecha solo en caso de aprobarse.

        public string Created_User_Name { get; set; }
        public string Modified_User_Name { get; set; }

        // Llaves foráneas
        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito{ get; set; }

        public int WarehouseId_FK { get; set; }
        public virtual Warehouse Warehouse { get; set; }

        public int FolioAutorizacionId_FK { get; set; }
        public virtual CreFoliosAutorizacion FolioAutorizacion { get; set; }

    }


}

using System;
using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreReestructuraVM
    {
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

        public int Created_User { get; set; }
        public int? Modified_User { get; set; }

        public DateTime Created_Date { get; set; }
        public DateTime? Modified_Date { get; set; }

        // Llaves foráneas
        public int CreditoId_FK { get; set; }
        public int WarehouseId_FK { get; set; }
        public int FolioAutorizacionId_FK { get; set; }

        public CreReestructuraVM() { }

        public CreReestructuraVM(CreReestructura m) 
        {
            TipoReestructura = m.TipoReestructura;
            PlazoOriginal = m.PlazoOriginal;
            MontoOriginal = m.MontoOriginal;
            CapitalOriginal = m.CapitalOriginal;
            InteresOriginal = m.InteresOriginal;

            NuevoPlazo = m.NuevoPlazo;
            NuevoMonto = m.NuevoMonto;
            NuevoCapital = m.NuevoCapital;
            NuevoInteres = m.NuevoInteres;

            FotoCliente = m.FotoCliente;
            AprobacionFolio = m.AprobacionFolio;
            FechaRestructura = m.FechaRestructura;

            Created_Date = m.Created_Date;
            Modified_Date = m.Modified_Date;

            Created_User = m.Created_User;
            Modified_User = m.Modified_User;

            Created_User_Name = m.Created_User_Name;
            Modified_User_Name = m.Modified_User_Name;

            // Llaves foráneas
            CreditoId_FK = m.CreditoId_FK;
            WarehouseId_FK = m.WarehouseId_FK;
            FolioAutorizacionId_FK = m.FolioAutorizacionId_FK;

        }

    }
}
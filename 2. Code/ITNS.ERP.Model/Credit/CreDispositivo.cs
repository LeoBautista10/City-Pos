using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreDispositivo : CommonTableTrackingWithId
    {
        public CreDispositivo()
        {
            this.CelFotos = new HashSet<CreCelFotos>();
            this.EvaluacionCredito = new HashSet<CreEvaluacion>();
            this.CelBateria = string.Empty;
            this.CelCamaraFrontal = string.Empty;
            this.CelCamaraTrasera = string.Empty;
            this.CelCapacidad = string.Empty;
            this.CelColor = string.Empty;
            this.CelHuella = string.Empty;
            this.CelMarca = string.Empty;
            this.CelModelo = string.Empty;
            this.CelPantalla = string.Empty;
            this.CelProcesador = string.Empty;
            this.CelRAM = string.Empty;
            this.CelRed = string.Empty;
            this.CelSistemaOperativo = string.Empty;
        }

        public int InventarioId_FK { get; set; }
        public PropiedadDispositivo Propiedad { get; set; }
        public EstatusDispositivo Estatus { get; set; }
        public EstatusBloqueo EstatusBloqueo { get; set; }
        public TipoCel TipoCel { get; set; }
        public string IMEI1 { get; set; }
        public string IMEI2 { get; set; }
        public string NumSerie { get; set; }
        public string CelMarca { get; set; }
        public string CelModelo { get; set; }
        public string CelColor { get; set; }
        public string CelCapacidad { get; set; }
        public decimal CostoOriginal { get; set; }
        public decimal PrecioOriginal { get; set; }
        public decimal? PrecioLista { get; set; } = 0;
        public string DescripcionPOS { get; set; } = string.Empty;

        public string CelPantalla { get; set; } = string.Empty;
        public string CelRAM { get; set; } = string.Empty;
        public string CelCamaraFrontal { get; set; } = string.Empty;
        public string CelCamaraTrasera { get; set; } = string.Empty;
        public string CelSistemaOperativo { get; set; } = string.Empty;
        public string CelProcesador { get; set; } = string.Empty;
        public string CelRed { get; set; } = string.Empty;
        public string CelBateria { get; set; } = string.Empty;
        public string CelHuella { get; set; } = string.Empty;

        public string CelArticulo { get; set; }

        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }

        public int? CandadoId_FK { get; set; }
        public virtual CreCandado Candado { get; set; }

        public virtual ICollection<CreCelFotos> CelFotos { get; set; }
        public virtual ICollection<CreEvaluacion> EvaluacionCredito { get; set; }


    }



}

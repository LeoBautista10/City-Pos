using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ETL.Services.Cty.ViewModels
{
    public class CreDispositivoVM
    {
        public CreDispositivoVM(CreDispositivo creDispositivo,DateTime fechaProceso)
        {
            this.Id = creDispositivo.Id;
            this.InventarioId_FK = creDispositivo.InventarioId_FK;
            this.Propiedad = creDispositivo.Propiedad;
            this.Estatus = creDispositivo.Estatus;
            this.EstatusBloqueo = creDispositivo.EstatusBloqueo;
            this.TipoCel = creDispositivo.TipoCel;
            this.IMEI1 = creDispositivo.IMEI1;
            this.IMEI2 = creDispositivo.IMEI2;
            this.NumSerie = creDispositivo.NumSerie;
            this.CelMarca = creDispositivo.CelMarca;
            this.CelModelo = creDispositivo.CelModelo;
            this.CelColor = creDispositivo.CelColor;
            this.CelCapacidad = creDispositivo.CelCapacidad;
            this.CostoOriginal = creDispositivo.CostoOriginal;
            this.PrecioOriginal = creDispositivo.PrecioOriginal;
            this.PrecioLista = creDispositivo.PrecioLista;
            this.DescripcionPOS = creDispositivo.DescripcionPOS;
            this.CelPantalla = creDispositivo.CelPantalla;
            this.CelRAM = creDispositivo.CelRAM;
            this.CelCamaraFrontal = creDispositivo.CelCamaraFrontal;
            this.CelCamaraTrasera = creDispositivo.CelCamaraTrasera;
            this.CelSistemaOperativo = creDispositivo.CelSistemaOperativo;
            this.CelProcesador = creDispositivo.CelProcesador;
            this.CelRed = creDispositivo.CelRed;
            this.CelBateria = creDispositivo.CelBateria;
            this.CelHuella = creDispositivo.CelHuella;
            this.CelArticulo = creDispositivo.CelArticulo;
            this.CreditoId_FK = creDispositivo.CreditoId_FK;
            this.CandadoId_FK = creDispositivo.CandadoId_FK;
            this.Created_User = creDispositivo.Created_User;
            this.Created_Date = creDispositivo.Created_Date;
            this.Modified_User = creDispositivo.Modified_User;
            this.Modified_Date = creDispositivo.Modified_Date;
            this.FechaProceso = fechaProceso;

        }
        public int Id { get; set; }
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
        public decimal? PrecioLista { get; set; }
        public string DescripcionPOS { get; set; } 
        public string CelPantalla { get; set; } 
        public string CelRAM { get; set; } 
        public string CelCamaraFrontal { get; set; } 
        public string CelCamaraTrasera { get; set; }
        public string CelSistemaOperativo { get; set; }
        public string CelProcesador { get; set; }
        public string CelRed { get; set; }
        public string CelBateria { get; set; }
        public string CelHuella { get; set; }
        public string CelArticulo { get; set; }
        public int CreditoId_FK { get; set; }
        public int? CandadoId_FK { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public int? Modified_User { get; set; }
        public DateTime? Modified_Date { get; set; }
        public DateTime FechaProceso { get; set; }
    }
}

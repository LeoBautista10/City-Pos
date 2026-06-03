using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreServicesStatusVM
    {
        public NameService NameService { get; set; }
        public EstatusService EstatusService { get; set; }
        public string Descripcion { get; set; } = "";
    }
    public enum NameService
    {
        Api_Puente_VPN = 0,
        STP =1,
        CirculoCredito =2,
        SMS = 3,
        Moffin = 4,
        Api_ITNS =5,
        SuperCreditos = 6,
        MetaMap = 7,
        Conekta = 8,
        Bird = 9,
        Trustonic = 10,
        DataCultr = 11,
        ConektaEfectivo = 12,

    }
    public enum EstatusService
    {
        Pendiente = 0,
        Activa = 1,
        NoActiva = 2
    }
}
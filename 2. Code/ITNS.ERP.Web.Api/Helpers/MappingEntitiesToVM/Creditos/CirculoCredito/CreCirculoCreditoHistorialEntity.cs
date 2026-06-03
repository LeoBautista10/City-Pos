using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.CirculoCredito
{
    public static class CreCirculoCreditoHistorialEntity
    {
        public static void AddBuroCreditoHistorial(this CreHstoriaConsultaBuro HistorialBuro, decimal CalifBuro, int ClienteId, int CurrentID)
        {
            HistorialBuro.CalificacionBuro = CalifBuro;
            HistorialBuro.ClienteId_FK = ClienteId;
            HistorialBuro.Created_User = CurrentID;
            HistorialBuro.Created_Date = DateTime.Now;
        }
    }
}
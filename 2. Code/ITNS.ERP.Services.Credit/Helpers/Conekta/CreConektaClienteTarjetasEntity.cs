using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.Conekta;
using ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Conekta
{
    public static class CreConektaClienteTarjetasEntity
    {
        public static void AddTarjeta(this Cre_ConektaClienteTarjetas ClienteTarjetas, ResponseAddCardCustomerVM ResponseAddCardCustomer,int ClienteId, int UserId)
        {
            var PaymentSource = ResponseAddCardCustomer.payment_sources.data.FirstOrDefault();

            ClienteTarjetas.ConektaClienteId_FK = ClienteId;
            ClienteTarjetas.PaymentSourceId = PaymentSource.id;
            ClienteTarjetas.Ultimos4 = PaymentSource.last4;
            ClienteTarjetas.Bin = PaymentSource.bin;
            ClienteTarjetas.TipoTarjeta = PaymentSource.card_type == "credit"? TipoTarjeta.Credito : TipoTarjeta.Debito;
            ClienteTarjetas.MesExpiracion = PaymentSource.exp_month;
            ClienteTarjetas.AnioExpiracion = PaymentSource.exp_month;
            ClienteTarjetas.MarcaTarjeta = PaymentSource.brand;
            ClienteTarjetas.Domiciliada = true;

            ClienteTarjetas.Created_Date = DateTime.Now;
            ClienteTarjetas.Created_User = UserId;
        }
    }
}

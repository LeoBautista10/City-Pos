using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.ViewModels.Motores;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IMotoresCreditosService
    {
        CreEstadoCuentaVM EstadosCuenta(int IdCredito, int CompanyId);
        Task<CreReciboPagoConektaVM> ReciboPagoConekta(int IdCredito, int? UserId, int CompanyId);

    }
    public class MotoresCreditosService : IMotoresCreditosService
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IConektaService _ConektaService;
        private readonly ICreditInfoService _CreditInfoService;
        private readonly IOXXOPayService _OXXOPayService;

        protected readonly IUnitOfWork _UnitOfWork;
        #endregion

        public MotoresCreditosService(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IConektaService ConektaService
            , ICreditInfoService CreditInfoService
            , IOXXOPayService OXXOPayService
            , IUnitOfWork unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _ParameterRepository = ParameterRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _ConektaService = ConektaService;
            _CreditInfoService = CreditInfoService;
            _OXXOPayService = OXXOPayService;
            _UnitOfWork = unitOfWork;
        }
        public CreEstadoCuentaVM EstadosCuenta(int IdCredito, int CompanyId)
        {

            var Credito = _CreCreditoRepository.GetSingle(s => s.Id == IdCredito && s.CompanyId_FK == CompanyId);

            CreEstadoCuentaVM Resultado = new CreEstadoCuentaVM();

            Resultado.nombrCliente = Credito.Cliente.NombreCompleto;
            Resultado.montoCredito = Credito.TotalCredito;
            Resultado.pendientePago = Credito.TotalCredito - (Credito.CapitalPagado + Credito.InteresPagado);
            Resultado.fechaCredito = Credito.Created_Date;
            Resultado.numCredito = Credito.Id.ToString("D8");
            Resultado.banco = "STP";
            Resultado.clabe = Credito.stpClabe;

            Resultado.amortizaciones = new List<CreECAmortizacionesVM>();
            int index = 1;
            foreach (var am in Credito.Amortizaciones)
            {
                CreECAmortizacionesVM item = new CreECAmortizacionesVM();
                item.numPago = index;
                item.fechaVencimiento = am.FechaVencim;
                item.Pendiente = am.PagosAmortizacion.Count() == 0 ? true : false;
                item.Estatus = am.PagosAmortizacion.Count() == 0 ? Resource.Pending2 : "Pagado";
                item.montoAPagar = am.MontoTotal;

                if (item.Pendiente == false)
                {
                    item.montoPagado = am.PagosAmortizacion.Sum(s => s.MontoPago);
                    item.fechaPago = am.PagosAmortizacion.Max(s => s.FechaPago);
                }
                Resultado.amortizaciones.Add(item);
                index++;
            }

            string FilePath = _ParameterRepository.GetSingle(w => w.Name == "ProofOfAddress" && w.Category == "Credit").Value + "/" + Credito.CompanyId_FK + "/";
            string BaseApi = _CreParametrosRepository.GetSingle(x => x.Categoria == "Web" && x.Nombre == "WebBaseAddress").Valor;


            Resultado.respPDF = BaseApi + FilePath.Remove(0, 1) + "/EstadoDeCuenta/" + Resultado.numCredito + ".pdf";
            Resultado.respPDF_FULL = BaseApi + FilePath.Remove(0, 1) + "/EstadoDeCuenta/FULL_" + Resultado.numCredito + ".pdf";

            var webRequest = WebRequest.Create(BaseApi + "credit/Motores/GetPDFEstadocuenta/" + Credito.Id);

            using (var response = webRequest.GetResponse())
            {
            }

            return Resultado;
        }

        public async Task<CreReciboPagoConektaVM> ReciboPagoConekta(int IdCredito, int? UserId,int CompanyId)
        {
            string NumReferencia = null;
            string FechaExpira = null;
            string MontoPagar = null;
            CreReciboPagoConektaVM Resultado = new CreReciboPagoConektaVM();

            var Credito = _CreCreditoRepository.GetSingle(s => s.Id == IdCredito && s.CompanyId_FK == CompanyId);

            decimal MontoaPagar = _CreditInfoService.MontoPendientePago(IdCredito);

            var responseOrderPayment = _OXXOPayService.GetReferenceOXXO(IdCredito, UserId.Value);//

            if (!responseOrderPayment.Success)
            {
                return Resultado;
            }


            NumReferencia = responseOrderPayment.Value.Referencia;
            FechaExpira = responseOrderPayment.Value.Referencia.ToString();
            MontoPagar = MontoaPagar.ToString("C2");


            Resultado.NumCredito = Credito.Id.ToString("D8");
            Resultado.NombreCliente = Credito.Cliente.NombreCompleto;
            Resultado.NumReferencia = NumReferencia;
            Resultado.MontoPagar = MontoPagar;
            Resultado.FechaVencimiento = FechaExpira;


            string FilePath = _ParameterRepository.GetSingle(w => w.Name == "ProofOfAddress" && w.Category == "Credit").Value + "/" + Credito.CompanyId_FK + "/";
            string BaseApi = _CreParametrosRepository.GetSingle(x => x.Categoria == "Web" && x.Nombre == "WebBaseAddress").Valor;

            Resultado.respPDF = BaseApi + FilePath.Remove(0, 1) + "/ReciboPagoConekta/" + Resultado.NumCredito + ".pdf";

            var webRequest = WebRequest.Create(BaseApi + "credit/Motores/GetReciboPagoConekta/" + Credito.Id);

            using (var response = webRequest.GetResponse())
            {
            }

            return Resultado;
        }


    }
}

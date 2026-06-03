using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.ViewModels.Convenios;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IContratosService
    {
        // Genera un contrato de convenio en formato HTML y PDF.
        ContratoConvenioVM ContratoConvenio(int ConvenioId, Controller controlador, string View);

        // Genera la ruta completa de un contrato de convenio.
        string FullPathContratoConvenio(int ContratoConvenioId, int CompanyId);
    }
    public class ContratosService : IContratosService
    {
        #region Propierties
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<CreInversionistaEnConvenio> _CreInversionistaEnConvenioRepository;
        private readonly IEntityBaseRepository<CreContratosConvenios> _CreContratosConveniosRepository;

        protected readonly IUnitOfWork _UnitOfWork;
        #endregion

        #region Constructor
        public ContratosService(
              IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<CreInversionistaEnConvenio> CreInversionistaEnConvenioRepository
            , IEntityBaseRepository<CreContratosConvenios> CreContratosConveniosRepository
            , IUnitOfWork unitOfWork)
        {
            _CreParametrosRepository = CreParametrosRepository;
            _CreInversionistaEnConvenioRepository = CreInversionistaEnConvenioRepository;
            _CreContratosConveniosRepository = CreContratosConveniosRepository;

            _UnitOfWork = unitOfWork;
        }
        #endregion

        #region Actions
        public string FullPathContratoConvenio(int ContratoConvenioId,int CompanyId)
        {
            try
            {
                var Contract = _CreContratosConveniosRepository.GetSingle(x => x.Id == ContratoConvenioId);
                if (Contract == null)
                    return null;

                string BaseApi = _CreParametrosRepository.GetSingle(x => x.Categoria == "Web" && x.Nombre == "WebBaseAddress").Valor;
                if (BaseApi == null)
                    return null;

                string PathContract = _CreParametrosRepository.GetSingle(x => x.Categoria == "RutaArchivos" && x.Nombre == "RutaArchivosConvenio").Valor;
                PathContract = PathContract.Replace("[CompanyId]", CompanyId.ToString());
                PathContract = PathContract.Replace("[ConvenioId]", Contract.Cre_ConvenioId_FK.ToString());
                PathContract = PathContract.Replace("~","");

                string FullPath = $"{BaseApi}{PathContract}/{Contract.NombreContrato}";
                return FullPath;
            }
            catch (Exception)
            {

                return null;
            }
        }
        public ContratoConvenioVM ContratoConvenio(int ConvenioId, Controller controlador,string View)
        {
            try
            {
                string template = string.Empty;
                ContratoConvenioVM CreditContratoConvenioVM = new ContratoConvenioVM();
                var Contrato = _CreParametrosRepository.GetSingle(a => a.Categoria == "Contratos" && a.Nombre == "ContratoConvenio");
                if (Contrato == null)
                    return null;

                template = Contrato.Valor;

                var InversionistaEnConvenio = _CreInversionistaEnConvenioRepository.FindBy(a => a.Cre_ConvenioId_FK == ConvenioId).ToList();

                PlantillaConvenioVM PlantillaConvenio = new PlantillaConvenioVM();

                PlantillaConvenio.Fecha = DateTime.Now.ToString("G");
                PlantillaConvenio.NombreConvenio = InversionistaEnConvenio.FirstOrDefault().Cre_Convenio.Name;

                PlantillaConvenio.InversionistasNombre = string.Join("<br/>", InversionistaEnConvenio.Select(x=>x.Cre_Inversionista.Name));
                PlantillaConvenio.InversionistasCapital = string.Join("<br/>", InversionistaEnConvenio.Select(x => x.CapitalInversionista.ToString("C")));
                PlantillaConvenio.InversionistasParticipacion = string.Join("<br/>", InversionistaEnConvenio.Select(x => $"{x.PorcentajeParticipacion}%"));


                template = Utilities.ReplacePlaceholders(PlantillaConvenio, template);
                string NameWithoutSpace = PlantillaConvenio.NombreConvenio.Replace(" ", "");

                CreditContratoConvenioVM.HtmlContent = template;
                CreditContratoConvenioVM.NombrePDF = $"{NameWithoutSpace}{DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")}.pdf";
                PDFResult Builder;
                Builder = new PDFResult(controlador, View, CreditContratoConvenioVM);
                CreditContratoConvenioVM.PDFResult = Builder;

                return CreditContratoConvenioVM;
            }
            catch (Exception)
            {
                return null;
            }

        }
        #endregion
    }
}

using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.ViewModels.AppMovil;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IAppMovilService
    {
        //Obtiene código QR para descarga de la App de CityCell, dependiendo del tipo de dispositivo(Android o IOS) asignado al dispositivo más reciente relacionado al crédito.
        ResponseServiceSuccessVM<GenerateQrCodeResultVM> GetStoreDownloadQrCode(int CreditoId);
    }
    public class AppMovilService:IAppMovilService
    {

        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly ICreditInfoService _CreditInfoService;

        protected readonly IUnitOfWork _unitOfWork;
        #endregion

        #region Constructor
        public AppMovilService(IEntityBaseRepository<CreCredito> CreCreditoRepository
                             , IEntityBaseRepository<CreParametros> CreParametrosRepository
                             , ICreditInfoService CreditInfoService
                             , IUnitOfWork unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreditInfoService = CreditInfoService;
            _unitOfWork = unitOfWork;
        }
        #endregion


        #region Actions
        public ResponseServiceSuccessVM<GenerateQrCodeResultVM> GetStoreDownloadQrCode(int CreditoId)
        {
            string linkUrlStore = string.Empty;
            int qrImageWidth = 400,
                qrImageHeight = 400;
            ResponseServiceSuccessVM<GenerateQrCodeResultVM> serviceResponse = new ResponseServiceSuccessVM<GenerateQrCodeResultVM>();
            serviceResponse.Value = new GenerateQrCodeResultVM();
            serviceResponse.Value.QrCodeImageBase64 = string.Empty;
            serviceResponse.Message = string.Format("{0} {1}", Resource.Without, Resource.Data);
            serviceResponse.Success = false;

            try
            {
                if (CreditoId <= 0)
                {
                    serviceResponse.Value.QrCodeImageBase64 = string.Empty;
                    serviceResponse.Message = string.Format("{0} {1}",Resource.Without,Resource.Parameter);
                    return serviceResponse;
                }

                CreCredito creCredito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                CreDispositivo creDispositivo = creCredito.Dispositivos.OrderByDescending(x => x.Created_Date).FirstOrDefault();

                if (creDispositivo != null)
                {
                    switch (creDispositivo.TipoCel)
                    {
                        case TipoCel.iOS:
                            linkUrlStore = _CreditInfoService.ParamValueString("ParametrosGenerales", "URLAppStoreAppCityCell");
                            break;
                        case TipoCel.Android:
                            linkUrlStore = _CreditInfoService.ParamValueString("ParametrosGenerales", "URLPlayStoreAppCityCell");
                            break;
                        default:
                            linkUrlStore = string.Empty;
                            break;
                    }
                }

                if (!string.IsNullOrEmpty(linkUrlStore))
                {
                    serviceResponse.Value.QrCodeImageBase64 = Convert.ToBase64String(GenerateQR(linkUrlStore, qrImageWidth, qrImageHeight));
                    serviceResponse.Success = true;
                    serviceResponse.Message = Resource.Ok;
                }
            }
            catch (Exception ex)
            {
                serviceResponse.Value.QrCodeImageBase64 = string.Empty;
                serviceResponse.Success = false;
                serviceResponse.Message = Resource.Error;
            }

            return serviceResponse;
        }
        #endregion

        #region privates
        private byte[] GenerateQR(string content, int width, int height)
        {
            byte[] bmpBytes = null;
            var test1 = new ZXing.BarcodeWriter();
            test1.Format = ZXing.BarcodeFormat.QR_CODE;
            test1.Options.Width = width;
            test1.Options.Height = height;

            var qrWriter = test1.Write(content);

            using (var ms = new MemoryStream())
            {
                qrWriter.Save(ms, ImageFormat.Png);
                bmpBytes = ms.ToArray();
            }
            return bmpBytes;
        }
        #endregion

    }
}

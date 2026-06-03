using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Notification.ViewModels.SMS;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Notification
{
    public interface INotificationSMSService
    {
        /// <summary>
        /// Envia un mensaje SMS a un numero de telefonico utilizando la configuracion del servicio de SMS masivos.
        /// </summary>
        /// <param name="TelCliente">Numero telefonico(sin incluir el codigo del pais).</param>
        /// <param name="Message">
        /// Mensaje de texto a enviar.  
        /// La longitud maxima permitida es de <b>160 caracteres</b> por mensaje.
        /// </param>
        /// <param name="CountryCode">Codigo del pais (Ejemplo: 52 para Mexico).</param>
        /// <param name="ActiveSandBox">
        /// Indica si usar el entorno de pruebas (Sandbox).  
        /// <c>true</c> para enviar en modo prueba <c>false</c> para produccion.
        /// </param>
        /// <param name="ConexionData">
        /// Nombre de la configuración de conexión para el proveedor de SMS.
        /// Valor predeterminado: <c>"SMS"</c>.
        /// </param>
        /// <returns>
        /// <c>True</c> si el SMS fue enviado exitosamente de lo contrario <c>False</c>.
        /// </returns>
        bool SendNotificationSMS(string TelCliente, string Message, int CountryCode, int CompanyId, bool ActiveSandBox = true, string ConexionData = "SMS");

        /// <summary>
        /// Obtiene la cantidad de creditos disponibles para el envío de mensajes SMS,
        /// utilizando la configuración asignada a la compañía solicitante.
        /// </summary>
        /// <param name="CompanyId"></param>
        /// <param name="ConexionData">
        /// Nombre de la configuración de conexión para el proveedor de SMS.
        /// Valor predeterminado: <c>"SMS"</c>.
        /// </param>
        /// <returns>
        /// Cantidad de creditos disponibles en la cuenta asociada.
        /// Si ocurre un error en la consulta, el valor devuelto sera <c>null</c>.</returns>
        decimal? GetAvailableCredits(int CompanyId, string ConexionData = "SMS");


        /// <summary>
        /// Envia una notificacion SMS de voz a un numero de telefonico utilizando la configuracion del servicio de SMS masivos.
        /// </summary>
        /// <param name="TelCliente">Numero telefonico(sin incluir el codigo del pais).</param>
        /// <param name="Message">
        /// Mensaje de texto a enviar.  
        /// La longitud maxima permitida es de <b>160 caracteres</b> por mensaje.
        /// </param>
        /// <param name="CountryCode">Codigo del pais (Ejemplo: 52 para Mexico).</param>
        /// <param name="ActiveSandBox">
        /// Indica si usar el entorno de pruebas (Sandbox).  
        /// <c>true</c> para enviar en modo prueba <c>false</c> para produccion.
        /// </param>
        /// <param name="ConexionData">
        /// Nombre de la configuración de conexión para el proveedor de SMS.
        /// Valor predeterminado: <c>"SMS"</c>.
        /// </param>
        /// <param name="FormalTone">Define si el tono de voz del mensaje será formal. Valor predeterminado: false.</param>
        /// <returns>
        /// <c>True</c> si el SMS de voz fue enviado exitosamente de lo contrario <c>False</c>.
        /// </returns>
        bool SendNotificationVoiceSMS(string TelCliente, string Message, int CountryCode, int CompanyId, bool ActiveSandBox = true, bool FormalTone = false, string ConexionData = "SMS");
    }
    public class NotificationSMSService : INotificationSMSService
    {
        #region Propierties
        private readonly IEntityBaseRepository<ExternalConnection> _ExternalConnectionRepository;

        protected readonly IUnitOfWork _UnitOfWork;
        #endregion

        #region Constructor
        public NotificationSMSService(
              IEntityBaseRepository<ExternalConnection> ExternalConnectionRepository
            , IUnitOfWork unitOfWork)

        {
            _ExternalConnectionRepository = ExternalConnectionRepository;

            _UnitOfWork = unitOfWork;
        }
        #endregion

        #region Actions
        public bool SendNotificationSMS(string TelCliente, string Message,int CountryCode,int CompanyId, bool ActiveSandBox = true,string ConexionData = "SMS")
        {
            try
            {
                var DataConexion = _ExternalConnectionRepository.GetConexionData(ConexionData, CompanyId);

                SMS SMS = new SMS(DataConexion);

                var ResultSMS = SMS.SendSMS(Message, TelCliente, CountryCode, ActiveSandBox);

                if (!ResultSMS.Estatus)
                    return false;

                return ResultSMS.Estatus;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public decimal? GetAvailableCredits(int CompanyId, string ConexionData = "SMS")
        {
            try
            {
                var DataConexion = _ExternalConnectionRepository.GetConexionData(ConexionData, CompanyId);

                SMS SMS = new SMS(DataConexion);

                var ResultSMS = SMS.AvailableCredits();

                if (!ResultSMS.Estatus)
                    return null;
                dynamic responseJson = JsonConvert.DeserializeObject(ResultSMS.Content);

                bool success = responseJson.success;
                if (!success)
                    throw new Exception(Resource.AnUnexpectedError);

                decimal? Credits = responseJson.credit;
                if (Credits == null)
                    throw new Exception($"{Resource.AnUnexpectedError}: {Resource.Credits} {Resource.Empty}");

                return Credits;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool SendNotificationVoiceSMS (string TelCliente, string Message, int CountryCode, int CompanyId, bool ActiveSandBox = true,bool FormalTone = false, string ConexionData = "SMS")
        {
            try
            {
                var DataConexion = _ExternalConnectionRepository.GetConexionData(ConexionData, CompanyId );

                SMS SMS = new SMS(DataConexion);

                var ResultSMS = SMS.SendVoiceSMS(Message, TelCliente, CountryCode, FormalTone);

                if (!ResultSMS.Estatus)
                    return false;

                return ResultSMS.Estatus;

            }
            catch (Exception ex)
            {
                return false;
            }

        }


        #endregion
    }
}

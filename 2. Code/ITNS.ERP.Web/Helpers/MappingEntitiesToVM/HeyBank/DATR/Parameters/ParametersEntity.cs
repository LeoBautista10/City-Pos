using ITNS.ERP.Model.HeyBank.CAAS;
using ITNS.ERP.Model.HeyBank.DAAS;
using ITNS.ERP.Model.HeyBank.DATR;
using ITNS.ERP.Model.HeyBank.TAAS;
using ITNS.ERP.Model.HeyBank.VAAS;
using ITNS.ERP.Services;
using ITNS.ERP.Web.ViewModels.HeyBank;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.HeyBank.DATR.Parameters
{
    public static class ParametersEntity
    {
        public static void NewParameters(this HeyBankDATRConfig Config, ParametersVM ParametersVM, bool New, int UserId)
        {
            if (New)
            {
                Config.Nombre = ParametersVM.Nombre;
                Config.Valor = ParametersVM.Encrypt ? EncryptionService.Encrypt(ParametersVM.Valor) : ParametersVM.Valor;
                Config.Encrypt = ParametersVM.Encrypt;

                Config.Created_Date = DateTime.Now;
                Config.Created_User = UserId;
            }
            else
            {
                Config.Id = ParametersVM.Id;
                Config.Nombre = ParametersVM.Nombre;
                Config.Valor = ParametersVM.Encrypt? EncryptionService.Encrypt(ParametersVM.Valor) : ParametersVM.Valor;
                Config.Encrypt = ParametersVM.Encrypt;

                Config.Modified_Date = DateTime.Now;
                Config.Modified_User = UserId;
            }
        }
        public static void NewParameters(this HeyBankTAASConfig Config, ParametersVM ParametersVM, bool New, int UserId)
        {
            if (New)
            {
                Config.Nombre = ParametersVM.Nombre;
                Config.Valor = ParametersVM.Encrypt ? EncryptionService.Encrypt(ParametersVM.Valor) : ParametersVM.Valor;
                Config.Encrypt = ParametersVM.Encrypt;

                Config.Created_Date = DateTime.Now;
                Config.Created_User = UserId;
            }
            else
            {
                Config.Id = ParametersVM.Id;
                Config.Nombre = ParametersVM.Nombre;
                Config.Valor = ParametersVM.Encrypt ? EncryptionService.Encrypt(ParametersVM.Valor) : ParametersVM.Valor;
                Config.Encrypt = ParametersVM.Encrypt;

                Config.Modified_Date = DateTime.Now;
                Config.Modified_User = UserId;
            }
        }
        public static void NewParameters(this HeyBankVAASConfig Config, ParametersVM ParametersVM, bool New, int UserId)
        {
            if (New)
            {
                Config.Nombre = ParametersVM.Nombre;
                Config.Valor = ParametersVM.Encrypt ? EncryptionService.Encrypt(ParametersVM.Valor) : ParametersVM.Valor;
                Config.Encrypt = ParametersVM.Encrypt;

                Config.Created_Date = DateTime.Now;
                Config.Created_User = UserId;
            }
            else
            {
                Config.Id = ParametersVM.Id;
                Config.Nombre = ParametersVM.Nombre;
                Config.Valor = ParametersVM.Encrypt ? EncryptionService.Encrypt(ParametersVM.Valor) : ParametersVM.Valor;
                Config.Encrypt = ParametersVM.Encrypt;

                Config.Modified_Date = DateTime.Now;
                Config.Modified_User = UserId;
            }
        }

        public static void NewParameters(this HeyBankDAASConfig Config, ParametersVM ParametersVM, bool New, int UserId)
        {
            if (New)
            {
                Config.Nombre = ParametersVM.Nombre;
                Config.Valor = ParametersVM.Encrypt ? EncryptionService.Encrypt(ParametersVM.Valor) : ParametersVM.Valor;
                Config.Encrypt = ParametersVM.Encrypt;

                Config.Created_Date = DateTime.Now;
                Config.Created_User = UserId;
            }
            else
            {
                Config.Id = ParametersVM.Id;
                Config.Nombre = ParametersVM.Nombre;
                Config.Valor = ParametersVM.Encrypt ? EncryptionService.Encrypt(ParametersVM.Valor) : ParametersVM.Valor;
                Config.Encrypt = ParametersVM.Encrypt;

                Config.Modified_Date = DateTime.Now;
                Config.Modified_User = UserId;
            }
        }
        public static void NewParameters(this HeyBankCAASConfig Config, ParametersVM ParametersVM, bool New, int UserId)
        {
            if (New)
            {
                Config.Nombre = ParametersVM.Nombre;
                Config.Valor = ParametersVM.Encrypt ? EncryptionService.Encrypt(ParametersVM.Valor) : ParametersVM.Valor;
                Config.Encrypt = ParametersVM.Encrypt;

                Config.Created_Date = DateTime.Now;
                Config.Created_User = UserId;
            }
            else
            {
                Config.Id = ParametersVM.Id;
                Config.Nombre = ParametersVM.Nombre;
                Config.Valor = ParametersVM.Encrypt ? EncryptionService.Encrypt(ParametersVM.Valor) : ParametersVM.Valor;
                Config.Encrypt = ParametersVM.Encrypt;

                Config.Modified_Date = DateTime.Now;
                Config.Modified_User = UserId;
            }
        }

    }
}
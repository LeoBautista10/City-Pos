using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class CreditEntities
    {
        public static void SetData(this CreParametros m, CreParametrosVM vm, int UserId, bool Create)
        {
            m.Id = vm.Id;
            m.Valor = vm.Valor;
            m.Nombre = vm.Nombre;
            m.Categoria = string.IsNullOrWhiteSpace(vm.Categoria) ? vm.Nombre : vm.Categoria;
            m.Activo = vm.Activo;
            m.Tipo = string.IsNullOrWhiteSpace(vm.Tipo) ? "string" : vm.Tipo;
            m.Descripcion = vm.Descripcion;
            m.CantidadDecimales = vm.CantidadDecimales;
            m.Descripcion = vm.Descripcion;
            m.Created_User = vm.Created_User;
            m.Created_Date = vm.Created_Date;
            m.ValorMaximo = vm.ValorMaximo;
            m.ValorMinimo = vm.ValorMinimo;

            if (Create)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserId;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreCliente m, CreClienteVM vm, int UserID, bool Create)
        {
            m.Id = vm.Id;
            m.Activo = vm.Activo;
            m.Nombre = vm.Nombre.Trim().ToUpper();
            m.ApMaterno = vm.ApMaterno.Trim().ToUpper();
            m.ApPaterno = vm.ApPaterno.Trim().ToUpper();
            m.CalleReferencia = vm.CalleReferencia == null ? string.Empty : vm.CalleReferencia.Trim();
            m.Cat_CityId_FK = vm.Cat_CityId;
            m.CodigoPostal = vm.CodigoPostal;
            m.CompanyId_FK = vm.CompanyId_FK;
            m.Email = vm.Email?.Trim();
            m.Telefono = vm.Telefono.Trim();
            m.CURP = vm.CURP.Trim().ToUpper();
            m.INE = vm.INE.Trim().ToUpper();
            m.RFC = vm.RFC == null ? string.Empty : vm.RFC.Trim().ToUpper();
            m.DirCalle = vm.DirCalle;
            m.DirCiudad = vm.DirCiudad;
            m.DirCol = vm.DirCol;
            m.DirEstado = vm.DirEstado;
            m.NumeroExterior = vm.NumeroExterior;
            m.NumeroInterior = vm.NumeroInterior;
            m.FechaNacimiento = vm.FechaNacimiento;
            m.Genero = vm.Genero;
            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
                m.CompanyId_FK = vm.Cat_CompanyId;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreCliente m, CreClienteExVM vm, int UserID, bool Create)
        {
            m.Id = vm.Id;
            m.Activo = vm.Activo;
            m.Nombre = vm.Nombre.Trim().ToUpper();
            m.ApMaterno = vm.ApMaterno == null ? string.Empty : vm.ApMaterno.Trim().ToUpper();
            m.ApPaterno = vm.ApPaterno.Trim().ToUpper();
            m.CalleReferencia = vm.CalleReferencia == null ? string.Empty : vm.CalleReferencia.Trim();
            m.Cat_CityId_FK = vm.Cat_CityId;
            m.CodigoPostal = vm.CodigoPostal;
            m.CompanyId_FK = vm.CompanyId_FK;
            m.Email = vm.Email?.Trim();
            m.Telefono = vm.Telefono.Trim();
            m.CURP = vm.CURP.Trim().ToUpper();
            m.INE = vm.INE.Trim().ToUpper();
            m.RFC = vm.RFC == null ? string.Empty : vm.RFC.Trim().ToUpper();
            m.DirCalle = vm.DirCalle;
            m.DirCiudad = vm.DirCiudad;
            m.DirCol = vm.DirCol;
            m.DirEstado = vm.DirEstado;
            m.NumeroExterior = vm.NumeroExterior;
            m.NumeroInterior = vm.NumeroInterior;
            m.FechaNacimiento = vm.FechaNacimiento;
            m.Genero = vm.Genero;
            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
                m.CompanyId_FK = vm.Cat_CompanyId;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreCliente m, CreClienteMVM vm, int UserID, bool Create)
        {
            m.Id = vm.Id;
            m.Activo = vm.Activo;
            m.Nombre = vm.Nombre.Trim().ToUpper();
            m.ApMaterno = vm.ApMaterno == null ? string.Empty : vm.ApMaterno.Trim().ToUpper();
            m.ApPaterno = vm.ApPaterno.Trim().ToUpper();
            m.CalleReferencia = vm.CalleReferencia == null ? string.Empty : vm.CalleReferencia.Trim();
            m.Cat_CityId_FK = vm.Cat_CityId;
            m.CodigoPostal = vm.CodigoPostal;
            m.CompanyId_FK = vm.CompanyId_FK;
            m.Email = vm.Email?.Trim();
            m.Telefono = vm.Telefono.Trim();
            m.CURP = vm.CURP.Trim().ToUpper();
            m.INE = vm.INE.Trim().ToUpper();
            m.RFC = vm.RFC == null ? string.Empty : vm.RFC.Trim().ToUpper();
            m.DirCalle = vm.DirCalle;
            m.DirCiudad = vm.DirCiudad;
            m.DirCol = vm.DirCol;
            m.DirEstado = vm.DirEstado;
            m.NumeroExterior = vm.NumeroExterior;
            m.NumeroInterior = vm.NumeroInterior;
            m.FechaNacimiento = vm.FechaNacimiento;
            m.Genero = vm.Genero;
            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
                m.CompanyId_FK = vm.Cat_CompanyId;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreProducto m, CreProductoVM vm, int UserID, bool Create)
        {
            m.Activo = vm.Activo;
            m.CompanyId_FK = vm.CompanyId_FK;
            m.DiasFraude = vm.DiasFraude;
            m.DiasGracia = vm.DiasGracia;
            m.Enganche = vm.Enganche;
            m.Id = vm.Id;
            m.InteresOrdinarioAnual = vm.InteresOrdinarioAnual;
            m.MontoMaximoCredito = vm.MontoMaximoCredito;
            m.NombreProducto = vm.NombreProducto;
            m.ReactivacionLinea = vm.ReactivacionLinea == null ? 0 : vm.ReactivacionLinea.Value;
            m.TipoCredito = vm.TipoCredito;
            m.DescripcionProducto = vm.DescripcionProducto;
            m.DiasAceptacionSwap = vm.DiasAceptacionSwap;
            m.DiasCancelacion = vm.DiasCancelacion;
            m.DiasDevolucion = vm.DiasDevolucion;
            m.MaxMontoPago = vm.MaxMontoPago;
            m.Origen = vm.Origen;
            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
                m.CompanyId_FK = vm.CompanyId_FK;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreRangoBuro m, CreRangoBuroVM vm, int UserID, bool Create) {
            m.CalifMax = vm.CalifMax;
            m.CalifMin = vm.CalifMin;
            m.MaxCredito = vm.MaxCredito;
            m.Nombre = vm.Nombre;
            m.Profit = vm.Profit;
            m.Interest = vm.Interest;
            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
                m.ProductoId_FK = vm.ProductoId_FK;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreProdComisiones m, CreProdComisionesVM vm, int UserID, bool Create)
        {
            m.Activo = vm.Activo;
            m.Nombre = vm.Nombre;
            m.Costo = vm.Costo;
            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
                m.ProductoId_FK = vm.ProductoId_FK;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreProdPlazos m, CreProdPlazosVM vm, int UserID, bool Create)
        {
            m.Activo = vm.Activo;
            m.SemanasPlazo = vm.SemanasPlazo;
            m.InteresOrdinarioAnual = vm.InteresOrdinarioAnual;
            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
                m.ProductoId_FK = vm.ProductoId_FK;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreReferencias m, CreReferenciasVM vm, int UserID, bool Create) {
            m.ApMaterno = vm.ApMaterno;
            m.ApPaterno = vm.ApPaterno;
            m.Calle = vm.Calle;
            m.Cat_CityId_FK = vm.Cat_CityId;
            m.CodigoPostal = vm.CodigoPostal;
            m.Colonia = vm.Colonia;
            m.Email = vm.Email;
            m.Id = vm.Id;
            m.Nombre = vm.Nombre;
            m.NumeroExterior = vm.NumeroExterior;
            m.NumeroInterior = vm.NumeroInterior;
            m.Telefono = vm.Telefono;
            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
                m.ClienteId_FK = vm.ClienteId_FK;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreReferencias m, CreReferenciasExVM vm, int UserID, bool Create)
        {
            m.ApMaterno = string.IsNullOrEmpty(vm.ApMaterno) ? "-" : vm.ApMaterno;
            m.ApPaterno = string.IsNullOrEmpty(vm.ApPaterno) ? "-" : vm.ApPaterno;
            m.Calle = string.IsNullOrEmpty(vm.Calle) ? "-" : vm.Calle;
            m.Cat_CityId_FK = vm.Cat_CityId;
            m.CodigoPostal = string.IsNullOrEmpty(vm.CodigoPostal) ? "-" : vm.CodigoPostal;
            m.Colonia = string.IsNullOrEmpty(vm.Colonia) ? "-" : vm.Colonia;
            m.Email = string.IsNullOrEmpty(vm.Email) ? "-" : vm.Email;
            m.Id = vm.Id;
            m.Nombre = string.IsNullOrEmpty(vm.Nombre) ? "-" : vm.Nombre;
            m.NumeroExterior = string.IsNullOrEmpty(vm.NumeroExterior) ? "-" : vm.NumeroExterior;
            m.NumeroInterior = string.IsNullOrEmpty(vm.NumeroInterior) ? "-" : vm.NumeroInterior;
            m.Telefono = string.IsNullOrEmpty(vm.Telefono) ? "-" : vm.Telefono;
            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
                m.ClienteId_FK = vm.ClienteId_FK;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreCelularEvaluacion m, CreCelularEvaluacionVM vm, int UserID, bool Create) {
            m.Activo = vm.Activo;
            m.Id = vm.Id;
            m.Nombre = vm.Nombre;
            m.Reduccion = vm.Reduccion;
            m.Created_Date = vm.Created_Date;
            m.Created_User = vm.Created_User;
            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void FillProduct(this CreCredito credito, CreProducto producto) {

            credito.NombreProducto = producto.NombreProducto;
            credito.DescripcionProducto = producto.DescripcionProducto;
            credito.InteresOrdinarioAnual = producto.InteresOrdinarioAnual;
            credito.DiasFraude = producto.DiasFraude;
            credito.DiasGracia = producto.DiasGracia;
            credito.TipoCredito = producto.TipoCredito;
            credito.ReactivacionLinea = producto.ReactivacionLinea;
            credito.Enagnche = producto.Enganche;
            //credito.SemanasPlazo = producto.Plazos.Count();
            //  2025-12-18
            // Valor no necesario en este momento del flujo
            credito.SemanasPlazo = 0;
            credito.MontoMaximoCredito = producto.MontoMaximoCredito;

            var RangoBajo = producto.RangoBuro.FirstOrDefault(a => a.Nombre == "Rango Bajo");
            var RangoMedio = producto.RangoBuro.FirstOrDefault(a => a.Nombre == "Rango Medio");
            var RangoAlto = producto.RangoBuro.FirstOrDefault(a => a.Nombre == "Rango Alto");

            if (RangoAlto != null) {
                credito.AltoCalifMax = Convert.ToDecimal(RangoAlto.CalifMax);
                credito.AltoCalifMin = Convert.ToDecimal(RangoAlto.CalifMin);
                credito.AltoCreditoMax = Convert.ToDecimal(RangoAlto.MaxCredito);
            }
            if (RangoMedio != null) {
                credito.MedCalifMax = Convert.ToDecimal(RangoMedio.CalifMax);
                credito.MedCalifMin = Convert.ToDecimal(RangoMedio.CalifMin);
                credito.MedCreditoMax = Convert.ToDecimal(RangoMedio.MaxCredito);
            }
            if(RangoBajo != null)
            {
                credito.MinCalifMax = Convert.ToDecimal(RangoBajo.CalifMax);
                credito.MinCalifMin = Convert.ToDecimal(RangoBajo.CalifMin);
                credito.MinCreditoMax = Convert.ToDecimal(RangoBajo.MaxCredito);
            }
        }

        public static void SetData(this CreContratos m, CreContratosVM vm, int UserID, bool Create) {
            m.Activo = vm.Activo;
            m.Created_Date = vm.Created_Date;
            m.Created_User = vm.Created_User;
            m.FilePath = vm.FilePath;
            m.Id = vm.Id;
            m.Nombre = vm.Nombre;
            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void AddCrePagoAmortizacion(this CrePagoAmortizacion PagoAmortizacion, CreDatosPago Pago)
        {
            PagoAmortizacion.FechaPago = Pago.FechaPago;
            PagoAmortizacion.MontoPago = Pago.MontoPago;
            PagoAmortizacion.CanalPago = (CanalPago)Enum.ToObject(typeof(CanalPago), Pago.CanalPago);
            PagoAmortizacion.PagoCobertura = (PagoCobertura)Enum.ToObject(typeof(PagoCobertura), Pago.CoberturaPago);
            PagoAmortizacion.AmortizacionId_FK = Pago.AmortizacionId;
            PagoAmortizacion.Created_Date = DateTime.Now;
            PagoAmortizacion.Created_User = Pago.UserId;
            PagoAmortizacion.PagoId_FK = Pago.TablaPagosId_FK;
        }

        public static void SetData(this CreCandado m, CreCandadoVM vm, int UserId, bool Create)
        {
            m.Activo = vm.Activo;
            m.Descripcion = vm.Descripcion;
            m.Id = vm.Id;
            m.Nombre = vm.Nombre;
            m.QR = vm.QR;
            m.API = vm.API;
            m.Vinculacion = vm.Vinculacion;
            m.QRImagen = vm.QRImagen;
            m.SistemaOperativo = vm.SistemaOperativo;
            if (Create)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserId;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreMarca m, CreMarcaVM vm, int UserId, bool Create)
        {
            m.Activo = vm.Activo;
            m.Id = vm.Id;
            m.Nombre = vm.Nombre;
            if (Create)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserId;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static bool Existe(this IEntityBaseRepository<CreMarca> _CreMarcaRepository, string Nombre, int? Id)
        {
            bool Exists = false;

            Exists = _CreMarcaRepository.GetAll()
                .Any(a => a.Nombre == Nombre && (Id == null || a.Id != Id));

            return Exists;

        }

        public static bool ExisteNombre(this IEntityBaseRepository<CreCandado> _CreCandadoRepository, string Nombre, int? Id)
        {
            bool Exists = false;

            Exists = _CreCandadoRepository.GetAll()
                .Any(a => (a.Nombre == Nombre ) && (Id == null || a.Id != Id));

            return Exists;

        }

        public static bool ExisteDescripcion(this IEntityBaseRepository<CreCandado> _CreCandadoRepository, string Descripcion, int? Id)
        {
            bool Exists = false;

            Exists = _CreCandadoRepository.GetAll()
                .Any(a => (a.Descripcion == Descripcion) && (Id == null || a.Id != Id));

            return Exists;

        }

        public static bool ExisteCodigo(this IEntityBaseRepository<CreArticulo> _CreArticuloRepository, string Codigo, int? Id)
        {
            bool Exists = false;

            Exists = _CreArticuloRepository.GetAll()
                .Any(a => (a.Codigo == Codigo) && (Id == null || a.Id != Id));

            return Exists;

        }

        public static bool ExisteModelo(this IEntityBaseRepository<CreArticulo> _CreArticuloRepository, string Modelo, int? Id)
        {
            bool Exists = false;

            Exists = _CreArticuloRepository.GetAll()
                .Any(a => (a.Modelo == Modelo) && (Id == null || a.Id != Id));

            return Exists;

        }

        public static bool ExisteCodigo(this IEntityBaseRepository<CreTipoProducto> _CreTipoProductoRepository, string Codigo, int? Id)
        {
            bool Exists = false;

            Exists = _CreTipoProductoRepository.GetAll()
                .Any(a => (a.Codigo == Codigo) && (Id == null || a.Id != Id));

            return Exists;

        }

        public static bool ExisteNombre(this IEntityBaseRepository<CreTipoProducto> _CreTipoProductoRepository, string Nombre, int? Id)
        {
            bool Exists = false;

            Exists = _CreTipoProductoRepository.GetAll()
                .Any(a => (a.Nombre == Nombre) && (Id == null || a.Id != Id));

            return Exists;

        }

        public static void SetData(this CreArticulo m, CreArticuloVM vm, int UserId, bool Create)
        {
            m.Activo = vm.Activo;
            m.Id = vm.Id;
            m.Codigo = vm.Codigo;
            m.MarcaId_FK = vm.MarcaId_FK;
            m.Modelo = vm.Modelo;
            m.CandadoId_FK = vm.CandadoId_FK;
            m.SistemaOperativo = vm.SistemaOperativo;
            m.PrecioMaximo = vm.PrecioMaximo;
            m.PrecioMinimo = vm.PrecioMinimo;
            m.PrecioListaSugerido = vm.PrecioListaSugerido;
            m.RequiereCandado = vm.RequiereCandado;
            m.TipoProductoId_FK = vm.TipoProductoId_FK;
            m.PorcentajeEnganche = vm.PorcentajeEnganche;
            m.Imagen = vm.Imagen;
            m.CreProductoId_FK = vm.ProductoCreditoId_FK;
            if (Create)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserId;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreTipoProducto m, CreTipoProductoVM vm, int UserId, bool Create)
        {
            m.Activo = vm.Activo;
            m.Id = vm.Id;
            m.Codigo = vm.Codigo;
            m.Nombre = vm.Nombre;
            m.Descripcion = vm.Descripcion;
            if (Create)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserId;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreTipoProductoCaracteristica m, CreTipoProductoCaracteristicasVM vm, int UserId, bool Create)
        {
            m.Id = vm.Id;
            m.Nombre = vm.Nombre.Trim();
            m.Descripcion = vm.Descripcion.Trim();
            m.TipoProductoId_FK = vm.TipoProductoId_FK;
            if (Create)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserId;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreArticuloCaracteristica m, CreArticuloCaracteristicasVM vm, int UserId, bool Create)
        {
            m.Id = vm.Id;
            m.Valor = vm.Valor;
            m.ArticuloId_FK = vm.ArticuloId_FK;
            m.TipoProductoCaracteristicaId_FK = vm.TipoProductoCaracteristicaId_FK;
            if (Create)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserId;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CreTemplateCredito m, CreTemplateCreditoVM vm, int UserId, bool Create)
        {
            m.Id = vm.Id;
            m.Name = vm.Name;
            m.Code = vm.Code;
            m.Active = vm.Active;
            m.Enganche = vm.Enganche;
            m.Interes = vm.Interes;
            m.CompanyId_FK = vm.CompanyId_FK;

            if (Create)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserId;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this CrePlazosTemplateCredito m, CreTemplatePlazosVM vm, int UserId, int TemplateCreditoId_FK)
        {
            m.Id = vm.Id;
            m.Enganche = vm.Enganche;
            m.Interes = vm.Interes;
            m.Semanas = vm.Semanas;
            m.TemplateCreditoId_FK = TemplateCreditoId_FK;
            m.Enganche = vm.Enganche;
            m.Interes = vm.Interes;

            m.Created_User = UserId;
            m.Created_Date = DateTime.Now;
        }


    }
}
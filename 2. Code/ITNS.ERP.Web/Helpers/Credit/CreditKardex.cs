using ITNS.ERP.Data;
using ITNS.ERP.Services.Credit.Info;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.Credit
{
    public class CreditKardex
    {
        /// <summary>
        /// Información detallada del crédito solicitado
        /// </summary>
        /// <param name="CreditoId">Id Interno del crédito </param>
        public static CreditKardexVM Info(int CreditoId)
        {
            using (ERPContext _context = new ERPContext())
            {
                List<string> Errores = new List<string>();
                CreditKardexVM Result = new CreditKardexVM();

                try
                {
                    var Credito = _context.CreCredito.Single(a => a.Id == CreditoId);

                    if (Credito == null)
                    {
                        return Result;
                    }

                    //if (Credito.Estatus == Model.EstatusCredito.PreAutorizado && DateTime.Now > Credito.FehaVigenciaPre)
                    //{
                    //    Credito.Estatus = Model.EstatusCredito.Caducado;
                    //    _context.SaveChanges();
                    //}

                    var Cliente = _context.CreCliente.Single(a => a.Id == Credito.ClienteId_FK);


                    Result.Cliente_Id = Cliente.Id.ToString();
                    Result.Cliente_Celular = Cliente.Telefono;
                    Result.Cliente_Correo = Cliente.Email;
                    Result.Cliente_DireccionCalle = Cliente.DirCalle;
                    Result.Cliente_DireccionCodigoPostal = Cliente.CodigoPostal;
                    Result.Cliente_DireccionColonia = Cliente.DirCol;
                    Result.Cliente_DireccionEstado = Cliente.City?.State?.Name;
                    Result.Cliente_DireccionNumeroExterior = Cliente.NumeroExterior;
                    Result.Cliente_DireccionNumeroInterior = Cliente.NumeroInterior;
                    Result.Cliente_CURP = Cliente.CURP;
                    Result.Cliente_Nombre = string.Format("{0} {1} {2}", Cliente.Nombre, string.IsNullOrWhiteSpace(Cliente.ApPaterno) ? string.Empty : Cliente.ApPaterno, string.IsNullOrWhiteSpace(Cliente.ApMaterno) ? string.Empty : Cliente.ApMaterno);
                    foreach (var referencia in Cliente.Referencias)
                    {
                        ContactoCliente contacto = new ContactoCliente
                        {
                            Celular = referencia.Telefono,
                            Correo = referencia.Email,
                            Nombre = string.Format("{0} {1} {2}", referencia.Nombre, string.IsNullOrWhiteSpace(referencia.ApPaterno) ? string.Empty : referencia.ApPaterno, string.IsNullOrWhiteSpace(referencia.ApMaterno) ? string.Empty : referencia.ApMaterno)
                        };
                        Result.ContactosCliente.Add(contacto);
                    }

                    var truora = _context.Cre_TruoraReferencia.Where(a => a.CreClienteId_Ref == Cliente.Id).FirstOrDefault();
                    if (truora != null)
                    {
                        Result.Cliente_ProveedorIdentidad = "Truora";
                    }

                    var metamap = _context.CreClienteMetaMap.Where(a => a.Cliente.Id == Cliente.Id).FirstOrDefault();
                    if (metamap != null)
                    {
                        Result.Cliente_ProveedorIdentidad = "MetaMap";
                    }

                    if (truora != null)
                    {
                        Result.Cliente_ProveedorIdentidad = "Truora";
                    }

                    /*
                     * Buró Interno Personas
                     */
                    if (_context.CreBuroInternoPersona.Any(a => a.ClienteId_FK == Credito.ClienteId_FK && a.EstatusBuro == Model.TipoEstatusBuroPersona.EnBuro))
                    {
                        Result.Buro_InternoPersonas = true;
                    }

                    /*
                     * Buró Interno Celulares
                     */
                    if (_context.CreBuroInternoCelular.Any(a => a.ClienteId_FK == Credito.ClienteId_FK && a.EstatusBuro == Model.TipoEstatusBuroCelular.EnBuro))
                    {
                        Result.Buro_InternoCelulares = true;
                    }

                    /*
                     * Producto
                     */
                    Result.Producto_DiasFraude = Credito.DiasFraude;
                    Result.Producto_DiasGracia = Credito.DiasGracia;
                    Result.Producto_MontoMaximo = Credito.MontoMaximoCredito;
                    Result.Producto_Nombre = Credito.NombreProducto;
                    Result.Producto_PorcentajeEnganche = Credito.Enagnche;
                    Result.Producto_Tipo = Credito.TipoCredito.ToString();

                    /*
                     * Crédito
                     */
                    Result.Credito_Activo = Credito.Activo;
                    Result.Credito_Estatus = Credito.Estatus.ToString();
                    Result.Credito_FechaAlta = Credito.Created_Date;
                    Result.Credito_FechaVigencia = Credito.FehaVigenciaPre;
                    Result.Credito_Id = Credito.Id;
                    Result.Credito_Monto = Credito.TotalCredito;
                    Result.Credito_PreAutorizado = Credito.MontoPreAutorizado;
                    Result.Credito_Pendiente = (Credito.TotalCapital - Credito.CapitalPagado) + (Credito.TotalIntereses - Credito.InteresPagado);
                    Result.Credito_PlazoSemanas = Credito.SemanasPlazo;
                    Result.Credito_TotalPagado = (Credito.CapitalPagado + Credito.InteresPagado);
                    Result.Credito_Sucursal_Id = Credito.WarehouseId_FK;
                    Result.Credito_Sucursal_Nombre = Credito.Warehouse.Code + " | " + Credito.Warehouse.Name;
                    Result.Credito_Origen = Credito.OrigenCredito.ToString();
                    if (Credito.ConvenioId != null)
                    {
                        Result.Credito_Convenio_Id = Credito.ConvenioId;
                        Result.Credito_Convenio_Nombre = Credito.ConvenioNombre;
                    }
                    if (Credito.SocioId != null)
                    {
                        Result.Credito_Socio_Id = Credito.SocioId;
                        Result.Credito_Socio_Nombre = Credito.SocioNombre;
                    }

                    if (Credito.RetailTypeSaleId_FK !=null)
                    {
                        Result.Credito_RetailTypeSaleId_FK = Credito.RetailTypeSaleId_FK;
                        if (Credito.RetailTypeSale != null)
                        {
                            Result.Credito_RetailTypeSaleName = Credito.RetailTypeSale.Name;
                        }
                    }

                    if (!string.IsNullOrEmpty( Credito.ClubPagoReferencia))
                    {
                        Result.Credito_ClubPagoReferencia = Credito.ClubPagoReferencia;
                    }

                    if (Credito.MontoPagoAutorizado != null)
                    {
                        Result.Credito_MontoPagoAutorizado = Credito.MontoPagoAutorizado;
                    }
                    if (Credito.VigenciaMontoPagoAutorizado != null)
                    {
                        Result.Credito_VigenciaMontoPagoAutorizado = Credito.VigenciaMontoPagoAutorizado;
                    }
                    if (Credito.Amortizaciones != null)
                    {
                        if (Credito.Amortizaciones.Count > 0)
                        {
                            var amortizacion = Credito.Amortizaciones.LastOrDefault();
                            if (amortizacion != null)
                            {
                                Result.Credito_FechaTermino = amortizacion.FechaVencim;
                            }
                        }
                    }

                    var buro = Cliente.EvaluacionHistorico.Where(a => a.ClienteId_FK == Cliente.Id).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                    if (buro != null)
                    {
                        Result.CalificacionBuroCredito = buro.CalificacionBuro;
                        Result.Buro_FechaUltimaVerificacion = buro.Created_Date;
                    }
                    Result.CalificacionBuro = Credito.CalifBuro;
                    Result.CalificacionCirculoCredito = Credito.CalifiCirculoCredito;

                    Result.Credito_CLABESTP = Credito.stpClabe;
                    if(Credito.FechaActivacionCredito !=null)
                    {
                        Result.Credito_FechaActivacion = Credito.FechaActivacionCredito;
                    }
                    if (Credito.Modified_Date != null)
                    {
                        Result.Credito_FechaModificacion = Convert.ToDateTime(Credito.Modified_Date);
                    }

                    ICreditInfoService CreditInfo = new CreditInfoService();
                    if (Credito.SA_POS != null)
                    {
                        Result.Credito_EquipoAdquirido = CreditInfo.DescripcionEquipoCredito(Credito.Id);
                        Result.EquipoAdquirido_Descripcion = Result.Credito_EquipoAdquirido;
                        Result.EquipoAdquirido_PrecioVenta = Credito.SA_POS.Total;
                    }

                    //var rel = Credito.CreSA_POS_Credito.Where(a => a.CreditoId == Credito.Id).FirstOrDefault();
                    //if (rel != null)
                    //{
                    //    ICreditInfoService CreditInfo = new CreditInfoService();
                    //    Result.Credito_EquipoAdquirido = CreditInfo.DescripcionEquipoCredito(Credito.Id);
                    //    Result.EquipoAdquirido_Descripcion = Result.Credito_EquipoAdquirido;
                    //}

                    /*
                     * Equipo adquirido
                     */
                    Result.EquipoAdquirido_Estatus = Model.EstatusDispositivo.Inactivo.ToString();
                    var equipo = _context.CreDispositivo.Where(a => a.CreditoId_FK == Credito.Id).OrderBy(a => a.Created_Date).FirstOrDefault();
                    if (equipo != null)
                    {
                        Result.EquipoAdquirido_Estatus = equipo.Estatus.ToString();
                        Result.EquipoAdquirido_EstatusBloqueo = equipo.EstatusBloqueo.ToString();
                        Result.EquipoAdquirido_PrecioVenta = equipo.PrecioOriginal;
                        Result.EquipoAdquirido_IMEI = string.IsNullOrEmpty(equipo.IMEI1) ? equipo.NumSerie : equipo.IMEI1;
                        Result.EquipoAdquirido_Marca = string.IsNullOrEmpty(equipo.CelMarca) ? string.Empty: equipo.CelMarca;
                        Result.EquipoAdquirido_Modelo = string.IsNullOrEmpty(equipo.CelModelo) ? string.Empty : equipo.CelModelo;
                        Result.EquipoAdquirido_Articulo = string.IsNullOrEmpty(equipo.CelArticulo) ? string.Empty : equipo.CelArticulo;
                        Result.EquipoAdquirido_Candado = equipo.CandadoId_FK == null ? string.Empty : equipo.Candado.Descripcion;
                        Result.EquipoAdquirido_Descripcion = equipo.CelArticulo;
                    }
                    else
                    {
                        var EquipoCredito = CreditInfo.EquipoCredito(Credito.Id);
                        if (EquipoCredito != null)
                        {
                            Result.EquipoAdquirido_Estatus = "Indeterminado";
                            Result.EquipoAdquirido_EstatusBloqueo = "Indeterminado";
                            Result.EquipoAdquirido_IMEI = string.IsNullOrEmpty(EquipoCredito.NoSerie) ? string.Empty : EquipoCredito.NoSerie;
                            Result.EquipoAdquirido_Marca = string.IsNullOrEmpty(EquipoCredito.Cat_Brand_Name) ? string.Empty : EquipoCredito.Cat_Brand_Name;
                            Result.EquipoAdquirido_Modelo = string.IsNullOrEmpty(EquipoCredito.Name) ? string.Empty : EquipoCredito.Name;
                            if (string.IsNullOrEmpty(Result.EquipoAdquirido_Articulo))
                            {
                                Result.EquipoAdquirido_Articulo = equipo == null ? string.Empty : equipo.CelArticulo;
                            }
                            if (string.IsNullOrEmpty(Result.EquipoAdquirido_Candado))
                            {
                                Result.EquipoAdquirido_Candado = equipo == null ? string.Empty : equipo.Candado.Descripcion;
                            }
                        }
                    }
                    if (Credito.PrecioOriginalEquipo != null)
                    {
                        Result.EquipoAdquirido_PrecioVenta = Convert.ToDecimal(Credito.PrecioOriginalEquipo);
                    }

                    /*
                     * Historial
                     */
                    Result.Historial = GetHistory(Credito, _context);



                    Result.Error = Errores;
                    if (Result.Error.Count() == 0)
                    {
                    }

                }
                catch(Exception ex) { Result = null; }
                 
                return Result;
            }
        }

        public static CreditKardexVM History(int CreditoId)
        {
            using (ERPContext _context = new ERPContext())
            {
                List<string> Errores = new List<string>();
                CreditKardexVM Result = new CreditKardexVM();

                try
                {
                    var Credito = _context.CreCredito.Single(a => a.Id == CreditoId);

                    if (Credito == null)
                    {
                        return Result;
                    }

                    /*
                     * Crédito
                     */
                    Result.Credito_Activo = Credito.Activo;
                    Result.Credito_Estatus = Credito.Estatus.ToString();
                    Result.Credito_FechaAlta = Credito.Created_Date;
                    Result.Credito_FechaVigencia = Credito.FehaVigenciaPre;
                    Result.Credito_Id = Credito.Id;
                    Result.Credito_Monto = Credito.TotalCredito;
                    Result.Credito_Pendiente = (Credito.TotalCapital - Credito.CapitalPagado) + (Credito.TotalIntereses - Credito.InteresPagado);
                    Result.Credito_PlazoSemanas = Credito.SemanasPlazo;
                    Result.Credito_TotalPagado = (Credito.CapitalPagado + Credito.InteresPagado);
                    Result.Credito_CLABESTP = Credito.stpClabe;
                    Result.Credito_Origen = Credito.OrigenCredito.ToString();
                    if (Credito.FechaActivacionCredito != null)
                    {
                        Result.Credito_FechaActivacion = Credito.FechaActivacionCredito;
                    }
                    if (Credito.Modified_Date != null)
                    {
                        Result.Credito_FechaModificacion = Convert.ToDateTime(Credito.Modified_Date);
                    }

                    /*
                     * Historial
                     */
                    Result.Historial = GetHistory(Credito, _context);

                }
                catch { Result = null; }

                return Result;
            }
        }

        private static List<Historial> GetHistory(ITNS.ERP.Model.CreCredito Credito, ERPContext _context)
        {
            List<Historial> Historial = new List<Historial>();
            Historial inicio = new Historial
            {
                EventoId = 0,
                Descripcion = "CREDITO OTORGADO",
                Fecha = Credito.Created_Date,
                Monto = Credito.MontoPreAutorizado,
                CambioEquipo = false,
                Tipo = "PREAUTORIZADO",
                Estatus = ITNS.ERP.Model.EstatusCredito.PreAutorizado.ToString()
            };
            Historial.Add(inicio);


            /*
             * Historial
             */


            switch(Credito.OrigenCredito)
            {
                case Model.OrigenCredito.Financiero:

                    if (Credito.FechaActivacionCredito != null)
                    {
                        Historial h = new Historial
                        {
                            EventoId = 0,
                            Descripcion = "ACTIVACION",
                            Fecha = Credito.FechaActivacionCredito,
                            Monto = Credito.TotalCredito,
                            CambioEquipo = false,
                            Tipo = "ACT_CRD_FN",
                            Estatus = "Crédito activo"
                        };
                        Historial.Add(h);
                    }

                    break;

                case Model.OrigenCredito.POS:
                    var transacciones = _context.CreSAPOSCredito.Where(a => a.CreditoId == Credito.Id).OrderBy(a => a.SA_POSId);
                    if (transacciones != null)
                    {
                        foreach (var evento in transacciones)
                        {
                            Historial e = new Historial
                            {
                                EventoId = evento.SA_POSId,
                                Descripcion = evento.SA_POS.RetailTypeSale.Name,
                                Fecha = evento.SA_POS.Created_Date,
                                Monto = evento.SA_POS.Total,
                                CambioEquipo = evento.SA_POS.SwapOriginPOSId_FK == null ? false : true,
                                Tipo = evento.SA_POS.RetailTypeSale.Code,
                                Estatus = evento.SA_POS.Status.ToString()

                            };
                            if (evento.SA_POS.SwapOriginPOSId_FK != null)
                            {
                                e.Tipo = "SWAP";
                            }
                            Historial.Add(e);
                        }
                    }
                    break;
            }


            var folios = _context.CreFoliosAutorizacion.Where(a => a.CancelacionCredito.CreditoId_FK == Credito.Id);
            if (folios != null)
            {
                foreach(var folio in folios)
                {
                    Historial e = new Historial
                    {
                        EventoId = folio.Id,
                        Descripcion = "FOLIO AUTORIZACION",
                        Fecha = folio.Created_Date,
                        Monto = 0,
                        CambioEquipo = false,
                        Tipo = "FOLIO",// + folio.Tipo.ToString().ToUpper(),
                        Estatus = folio.EstatusAprobacion.ToString()

                    };
                    Historial.Add(e);

                }
            }

            // Pagos recibidos fuera de POS
            var pagos = _context.CrePagos.Where(a => a.CreditoId_FK == Credito.Id && a.CanalPago != Model.CanalPago.POS);
            if (pagos != null)
            {
                foreach(var pago in pagos)
                {
                    Historial e = new Historial
                    {
                        EventoId = pago.Id,
                        Descripcion = pago.CanalPago.ToString(),
                        Fecha = pago.Created_Date,
                        Monto = pago.MontoPago,
                        CambioEquipo = false,
                        Tipo = pago.CanalPago.ToString(),
                        Estatus = "RECIBIDO"

                    };
                    Historial.Add(e);

                }
            }

            int Idx = 0;
            foreach(var item in Historial.OrderBy(a => a.Fecha).ToList())
            {
                Idx++;
                item.Idx = Idx;
            }

            return Historial;

        }

    }
}
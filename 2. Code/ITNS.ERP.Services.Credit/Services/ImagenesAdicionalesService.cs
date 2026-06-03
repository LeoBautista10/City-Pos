using ITNS.ERP.Data;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Creditos;
using ITNS.ERP.Services.Credit.ViewModels.ImagenesAdicionales;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IImagenesAdicionalesService
    {
        // Genera una nueva referencia para las imagenes y realiza registro en BD de los elementos recibidos de la lista
        ImagenAdicionalResponseVM GetIdImagenAdicional(List<ImagenesAdicionalesTagEnum> imagenesAdicionalesTags);
        //Obtiene la lista de imagenes por la referencia recibida
        ImagenAdicionalResponseVM GetImagenesAdicionales(string idReferencia);
        //Realiza el guardado de imagenes de la lista de imagenes recibida
        ImagenAdicionalResponseVM GrabaImagenes(ImagenAdicionalSaveVM imagenesTemporalSaveVM);
    }
    public class ImagenesAdicionalesService: IImagenesAdicionalesService
    {
        #region Actions

        public ImagenAdicionalResponseVM GetIdImagenAdicional(List<ImagenesAdicionalesTagEnum> imagenesAdicionalesTags)
        {
            ImagenAdicionalResponseVM imagenesTemporalesResponseVM = new ImagenAdicionalResponseVM();
            imagenesTemporalesResponseVM.Valido = false;

            try
            {
                if (imagenesAdicionalesTags.Count==0)
                {
                    imagenesTemporalesResponseVM.Mensaje = "Lista de tags sin elementos";
                    return imagenesTemporalesResponseVM;
                }

                using (ERPContext _context = new ERPContext())
                {
                    int minutosVigenciaLectura = int.Parse(GetValorParametro(_context, "MinutosVigenciaLecturaImagen", "ParametrosGenerales"));
                    string rutaImagenesTemporales = GetValorParametro(_context, "UrlPaginaLecturaImagenes", "ParametrosGenerales");
                    string idReferencia = Guid.NewGuid().ToString("N");

                    foreach (var item in imagenesAdicionalesTags)
                    {
                        CreImagenesAdicionales creImagenAdicional = new CreImagenesAdicionales()
                        {
                            Referencia = idReferencia,
                            ImagenTag = item,
                            HoraLimite = DateTime.Now.AddMinutes(minutosVigenciaLectura),
                            Created_Date = DateTime.Now
                        };
                        _context.CreImagenesAdicionales.Add(creImagenAdicional);
                    }

                    _context.SaveChanges();

                    imagenesTemporalesResponseVM.IdReferencia = idReferencia;
                    imagenesTemporalesResponseVM.UrlRuta = rutaImagenesTemporales;
                    imagenesTemporalesResponseVM.Mensaje = "Exitoso";
                    imagenesTemporalesResponseVM.Valido = true;

                    return imagenesTemporalesResponseVM;
                }
            }
            catch (Exception ex)
            {
                imagenesTemporalesResponseVM.Mensaje = ex.Message;
                return imagenesTemporalesResponseVM;
            }
        }

        public ImagenAdicionalResponseVM GetImagenesAdicionales(string idReferencia)
        {
            ImagenAdicionalResponseVM imagenesTemporalesResponseVM = new ImagenAdicionalResponseVM();
            imagenesTemporalesResponseVM.Valido = false;

            try
            {
                if (string.IsNullOrWhiteSpace(idReferencia))
                {
                    imagenesTemporalesResponseVM.Mensaje = "Referencia vacía";
                    return imagenesTemporalesResponseVM;
                }

                using (ERPContext _context = new ERPContext())
                {
                    List<CreImagenesAdicionales> creImagenesAdicionales = _context.CreImagenesAdicionales.Where(x => x.Referencia == idReferencia).ToList();

                    if (creImagenesAdicionales.Count == 0)
                    {
                        imagenesTemporalesResponseVM.Mensaje = "Referencia no encontrada";
                        return imagenesTemporalesResponseVM;
                    }

                    imagenesTemporalesResponseVM.ImagenAdicionalItemResponseList = new List<ImagenAdicionalItemResponseVM>();
                    foreach (var item in creImagenesAdicionales)
                    {
                        imagenesTemporalesResponseVM.ImagenAdicionalItemResponseList.Add(new ImagenAdicionalItemResponseVM() 
                                                                                             {ImagenTag = item.ImagenTag,
                                                                                              ImagenReferencia = item.ImagenReferencia});
                    }

                    imagenesTemporalesResponseVM.IdReferencia = creImagenesAdicionales.FirstOrDefault().Referencia;
                    imagenesTemporalesResponseVM.Mensaje = "Exitoso";
                    imagenesTemporalesResponseVM.Valido = true;
                    return imagenesTemporalesResponseVM;
                }
            }
            catch(Exception ex)
            {
                imagenesTemporalesResponseVM.Mensaje = ex.Message;
                return imagenesTemporalesResponseVM;
            }
        }

        public ImagenAdicionalResponseVM GrabaImagenes(ImagenAdicionalSaveVM imagenesTemporalSaveVM)
        {
            ImagenAdicionalResponseVM imagenesTemporalesResponseVM = new ImagenAdicionalResponseVM();
            imagenesTemporalesResponseVM.Valido = false;

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    List<CreImagenesAdicionales> creImagenesAdicionales = _context.CreImagenesAdicionales.Where(x => x.Referencia == imagenesTemporalSaveVM.IdReferencia).ToList();

                    if (creImagenesAdicionales.Count == 0)
                    {
                        imagenesTemporalesResponseVM.Mensaje = "Referencia no encontrada";
                        return imagenesTemporalesResponseVM;
                    }

                    if (creImagenesAdicionales.Any(x => x.ReferenciaUsada))
                    {
                        imagenesTemporalesResponseVM.Mensaje = "Referencia ya utilizada para grabar imagenes";
                        return imagenesTemporalesResponseVM;
                    }

                    if (creImagenesAdicionales.Any(x => x.HoraLimite <= DateTime.Now))
                    {
                        imagenesTemporalesResponseVM.Mensaje = "Tiempo de lectura agotado";
                        return imagenesTemporalesResponseVM;
                    }

                    if (creImagenesAdicionales.Any(x => !string.IsNullOrWhiteSpace(x.ImagenReferencia)))
                    {
                        imagenesTemporalesResponseVM.Mensaje = "ID referencia ya utilizada para grabar imagenes";
                        return imagenesTemporalesResponseVM;
                    }

                    foreach (var item in imagenesTemporalSaveVM.ImagenesAdicionalesList)
                    {
                        CreImagenesAdicionales creImagenAdicional = creImagenesAdicionales.FirstOrDefault(x => x.Referencia == imagenesTemporalSaveVM.IdReferencia && x.ImagenTag == item.ImagenTag);
                        string nombreReferencia = Guid.NewGuid().ToString() +".jpg";

                        if (!GuardarImagen(_context, item.Imagen, nombreReferencia))
                        {
                            imagenesTemporalesResponseVM.Mensaje = "Error al guardar las imagenes";
                            imagenesTemporalesResponseVM.Valido = false;
                            break;
                        }

                        creImagenAdicional.ImagenReferencia = nombreReferencia;
                        creImagenAdicional.Modified_Date = DateTime.Now;
                        creImagenAdicional.ReferenciaUsada = true;
                        imagenesTemporalesResponseVM.Valido = true;
                    }

                    if (imagenesTemporalesResponseVM.Valido)
                    {
                        imagenesTemporalesResponseVM.Mensaje = "Exitoso";
                        _context.SaveChanges();
                    }

                    return imagenesTemporalesResponseVM;
                }
            }
            catch (Exception ex)
            {
                imagenesTemporalesResponseVM.Mensaje = ex.Message;
                return imagenesTemporalesResponseVM;
            }
        }

        #endregion

        #region privates

        private bool GuardarImagen(ERPContext _context, System.Web.HttpPostedFileBase Archivo, string nombreArchivo)
        {
            bool result = true;
            try
            {
                string rutaImagenesTemporales = GetValorParametro(_context, "RutaImagenesTemporales", "RutaArchivos");

                Directory.CreateDirectory(rutaImagenesTemporales);
                string fullPath = rutaImagenesTemporales + nombreArchivo;

                Archivo.SaveAs(fullPath);

            }
            catch { result = false; throw; }
            return result;
        }

        private string GetValorParametro(ERPContext _context, string nombre, string categoria)
        {
            return _context.CreParametros.FirstOrDefault(x => x.Nombre == nombre && x.Categoria == categoria).Valor;
        }

        public void EliminaImagenesAdicionales()
        {
            using (ERPContext _context = new ERPContext())
            {
                List<CreImagenesAdicionales> creImagenesAdicionales = _context.CreImagenesAdicionales.Where(x => x.HoraLimite <= DateTime.Now).ToList();
                string rutaImagenesTemporales = _context.CreParametros.FirstOrDefault(x => x.Nombre == "RutaImagenesTemporales" && x.Categoria == "RutaArchivos").Valor;
                if (rutaImagenesTemporales != null)
                {
                    foreach (var item in creImagenesAdicionales)
                    {
                        _context.CreImagenesAdicionales.Remove(item);
                        string rutaImagen = Path.Combine(rutaImagenesTemporales, item.ImagenReferencia);
                        if (File.Exists(rutaImagen))
                        {
                            File.Delete(rutaImagen);
                        }
                    }
                    _context.SaveChanges();
                }
            }
        }


        #endregion
    }
}

using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IValidacionColumnaService
    {
        CreValidacionColumna LeerValidacion(int Id);
        CreValidacionColumna LeerValidacionPorContexto(string Contexto);
        List<CreValidacionColumna> LeerValidaciones();
        List<CreValidacionColumna> LeerValidaciones(string Contexto = "");
        ResponseServiceSuccessVM EliminarValidacion(int Id);
        ResponseServiceSuccessVM CrearValidacion(string Columna, string Contexto, ValidacionTipoColumna TipoValidacion, int CurrentUserId);
        ResponseServiceSuccessVM ActualizarValidacion(int Id, string Columna, string Contexto, ValidacionTipoColumna TipoValidacion, int CurrentUserId);
        IEnumerable<SelectListItem> Contextos();
        IEnumerable<SelectListItem> TipoValidacion();
    }

    public class ValidacionColumnaService : IValidacionColumnaService
    {
        #region Properties
        protected readonly IUnitOfWork _unitOfWork;
        private readonly IEntityBaseRepository<CreValidacionColumna> _ValidacionColumnaRepository;
        #endregion

        #region Constructor

        public ValidacionColumnaService(IUnitOfWork unitOfWork
            , IEntityBaseRepository<CreValidacionColumna> ValidacionColumnaRepository
            )
        {
            _unitOfWork = unitOfWork;
            _ValidacionColumnaRepository = ValidacionColumnaRepository;
        }

        #endregion

        #region Actions

        public CreValidacionColumna LeerValidacion(int Id)
        {
            try
            {
                return _ValidacionColumnaRepository.All.AsNoTracking().Where(a => a.Id == Id).FirstOrDefault();
            }
            catch { }

            return null;
        }

        public CreValidacionColumna LeerValidacionPorContexto(string Contexto)
        {
            try
            {
                return _ValidacionColumnaRepository.All.AsNoTracking().Where(a => a.Contexto == Contexto).FirstOrDefault();
            }
            catch { }

            return null;
        }

        public List<CreValidacionColumna> LeerValidaciones()
        {
            try
            {
                return _LeerValidaciones();
            }
            catch { }

            return null;
        }

        public List<CreValidacionColumna> LeerValidaciones(string Contexto = "")
        {
            try
            {
                var validaciones = _LeerValidaciones();
                if (validaciones != null)
                {
                    if (string.IsNullOrEmpty(Contexto))
                    {
                        return validaciones;
                    }
                    return validaciones.Where(a => a.Contexto == Contexto).ToList();
                }
            }
            catch { }

            return null;
        }

        public ResponseServiceSuccessVM EliminarValidacion(int Id)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM()
            {
                Success = true
            };
            try
            {
                var validacion = _ValidacionColumnaRepository.GetSingle(a => a.Id == Id);
                if (validacion != null)
                {
                    _ValidacionColumnaRepository.Delete(validacion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; }

            return result;
        }

        public ResponseServiceSuccessVM CrearValidacion(string Columna, string Contexto, ValidacionTipoColumna TipoValidacion, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM()
            {
                Success = true
            };
            try
            {
                CreValidacionColumna ValidacionColumna = new CreValidacionColumna
                {
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                    Columna = Columna,
                    Contexto = Contexto,
                    TipoValidacion = TipoValidacion
                };
                _ValidacionColumnaRepository.Add(ValidacionColumna);
                _unitOfWork.Commit();
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; }

            return result;
        }

        public ResponseServiceSuccessVM ActualizarValidacion(int Id, string Columna, string Contexto, ValidacionTipoColumna TipoValidacion, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM()
            {
                Success = true
            };
            try
            {
                var validacion = _ValidacionColumnaRepository.GetSingle(a => a.Id == Id);
                if (validacion != null)
                {
                    validacion.Columna = Columna;
                    validacion.Contexto = Contexto;
                    validacion.TipoValidacion = TipoValidacion;
                    validacion.Modified_Date = DateTime.Now;
                    validacion.Modified_User = CurrentUserId;
                }
                _ValidacionColumnaRepository.Edit(validacion);
                _unitOfWork.Commit();
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; }

            return result;
        }

        public IEnumerable<SelectListItem> Contextos()
        {

            var contextos = _ValidacionColumnaRepository.All.AsNoTracking().Select(a => a.Contexto).OrderBy(a=>a).Distinct().ToList();

            foreach (var item in contextos)
            {
                yield return new SelectListItem
                {
                    Text = item
                    ,
                    Value = item,
                };
            }
        }

        public IEnumerable<SelectListItem> TipoValidacion()
        {
            return Enum.GetValues(typeof(ValidacionTipoColumna)).Cast<ValidacionTipoColumna>().Select(v => new SelectListItem
            {
                Text = v.ToString(),
                Value = ((int)v).ToString()
            }).ToList();

        }


        private List<CreValidacionColumna> _LeerValidaciones()
        {
            return _ValidacionColumnaRepository.All.AsNoTracking().ToList();
        }

        private List<CreValidacionColumna> _LeerValidacion(int Id)
        {
            return _ValidacionColumnaRepository.All.AsNoTracking().ToList();
        }

        #endregion

        #region Privates
        #region Funtions 

        #endregion
        #endregion

    }


}

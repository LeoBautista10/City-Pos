using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Services.Credit.Services
{

    public interface ICreditCatalogService
    {
        #region MotivoVentaCancelada

        string CatMotivoVentaCancelada();
        string MotivoVentaCancelada(int Id);
        bool GuardarMotivoVentaCancelada(string JsonData, int UserId, bool IsNew);
        bool ExisteRegistroVentaCancelada(string Code, string CausaCancelacion);

        #endregion
    }
    public class CreditCatalogService: ICreditCatalogService
    {
        protected readonly IUnitOfWork _unitOfWork;
        private readonly IEntityBaseRepository<CreCatMotivoVentaCancelada> _MotivoVentaCanceladaRepository;
    
        public CreditCatalogService(IUnitOfWork unitOfWork
            , IEntityBaseRepository<CreCatMotivoVentaCancelada> MotivoVentaCanceladaRepository
        )
        {
            _unitOfWork = unitOfWork;
            _MotivoVentaCanceladaRepository = MotivoVentaCanceladaRepository;
        }

        #region MotivoVentaCancelada

        public string CatMotivoVentaCancelada()
        {
            List<CatMotivoCancelacionVentaVM> vm = new List<CatMotivoCancelacionVentaVM>();
            foreach (var item in _MotivoVentaCanceladaRepository.All.AsNoTracking().ToList())
            {
                vm.Add(new CatMotivoCancelacionVentaVM(item));
            }
            return JsonConvert.SerializeObject(vm);
        }

        public string MotivoVentaCancelada(int Id)
        {
            CatMotivoCancelacionVentaVM vm = new CatMotivoCancelacionVentaVM(_MotivoVentaCanceladaRepository.All.AsNoTracking().Where(a => a.Id == Id).FirstOrDefault());
            return JsonConvert.SerializeObject(vm);
        }

        public bool GuardarMotivoVentaCancelada(string JsonData, int UserId, bool IsNew)
        {
            bool result = true;
            try
            {
                DateTime dt = DateTime.Now;
                CreCatMotivoVentaCancelada m = JsonConvert.DeserializeObject<CreCatMotivoVentaCancelada>(JsonData);
                if (IsNew)
                {
                    m.Created_Date = dt;
                    m.Created_User = UserId;
                    _MotivoVentaCanceladaRepository.Add(m);
                    _unitOfWork.Commit();
                }
                else
                {
                    m.Modified_Date = dt;
                    m.Modified_User = UserId;
                    _MotivoVentaCanceladaRepository.Edit(m);
                    _unitOfWork.Commit();
                }
            }
            catch(Exception) { result = false; }
            return result;
        }

        public bool ExisteRegistroVentaCancelada(string Code, string CausaCancelacion)
        {
            bool result = false;
            try
            {
                Code = Code.Trim();
                CausaCancelacion = CausaCancelacion.Trim();
                var item =_MotivoVentaCanceladaRepository.All.AsNoTracking().Where(a => a.Code == Code || a.CausaCancelacion == CausaCancelacion).FirstOrDefault();
                if (item != null)
                    result = true;
            }
            catch (Exception) { result = true; }
            return result;
        }

        internal class CatMotivoCancelacionVentaVM
        {
            public int Id { get; set; }
            public int Created_User { get; set; }
            public DateTime Created_Date { get; set; }
            public int? Modified_User { get; set; }
            public DateTime? Modified_Date { get; set; }

            public string Code { get; set; }
            public string CausaCancelacion { get; set; }

            public CatMotivoCancelacionVentaVM() { }

            public CatMotivoCancelacionVentaVM(CreCatMotivoVentaCancelada m)
            {
                Id = m.Id;
                Created_User = m.Created_User;
                Created_Date = m.Created_Date;
                Modified_User = m.Modified_User;
                Modified_Date = m.Modified_Date;
                Code = m.Code;
                CausaCancelacion = m.CausaCancelacion;
            }

        }

        #endregion

    }




}

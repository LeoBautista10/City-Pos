using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{

    public interface ICodigoPostalService
    {
        UbicacionVM UbicacionPorCodigoPostal(int CodigoPostal);
        UbicacionVM UbicacionPorDireccion(string DireccionCompleta);
    }


    public class CodigoPostalService : ICodigoPostalService
    {

        private readonly IEntityBaseRepository<City> _City;
        private readonly IEntityBaseRepository<CreCodigoPostal> _CreCodigoPostal;

        public CodigoPostalService (
            IEntityBaseRepository<City> City
            ,IEntityBaseRepository<CreCodigoPostal> CreCodigoPostal
        )
        {
            _City = City;
            _CreCodigoPostal = CreCodigoPostal;
        }

        
        public UbicacionVM UbicacionPorCodigoPostal(int CodigoPostal)
        {
            return Ubicacion(CodigoPostal);
        }

        public UbicacionVM UbicacionPorDireccion(string DireccionCompleta)
        {
            UbicacionVM result = new UbicacionVM { CodigoPostalExiste = false };
            try
            {
                string Direccion = DireccionCompleta.Replace(",", string.Empty);
                var ArrDireccion = Direccion.Split(' ');
                foreach (var test in ArrDireccion.Where(a => a.Length == 5))
                {
                    if (!test.Contains(','))
                    {
                        if (!string.IsNullOrEmpty(test.Trim()))
                        {
                            int CodigoPostal = -1;
                            if (int.TryParse(test.Trim(), out CodigoPostal))
                            {
                                result = Ubicacion(CodigoPostal);
                            }
                        }
                    }
                }

            }
            catch { result = new UbicacionVM { CodigoPostalExiste = false }; }
            return result;
        }

        private UbicacionVM Ubicacion(int CodigoPostal)
        {
            UbicacionVM result = new UbicacionVM
            {
                CodigoPostalExiste = false,
                CodigoPostal = CodigoPostal
            };

            var data = _CreCodigoPostal.FindBy(a => a.CodigoPostal == CodigoPostal).ToList();
            if (data != null)
            {
                if (data.Count > 0)
                {
                    result = new UbicacionVM
                    {
                        CodigoPostalExiste = true,
                        CodigoPostal = CodigoPostal
                    };
                    var city = data.FirstOrDefault();
                    if (city != null)
                    {
                        var CatCity = _City.FindBy(a => a.Code == city.Cat_CityId_FK.Value.ToString() && a.Cat_StateId_FK == city.Cat_StateId_FK).ToList().FirstOrDefault();
                        if (CatCity != null)
                        {
                            result.Cat_CityId_FK = CatCity.Id;
                            result.Cat_StateId_FK = CatCity.Cat_StateId_FK;
                            result.Cat_City_Name = CatCity.Name;
                            result.Cat_State_Name = CatCity.State.Name;
                            foreach (var item in data)
                            {
                                result.Colonias.Add(new Colonia
                                {
                                    ColoniaId = item.ColoniaId,
                                    ColoniaNombre = item.ColoniaNombre,
                                });
                            }
                        }
                    }
                }
            }
            return result;
        }

    }


    public class UbicacionVM
    {
        public int CodigoPostal { get; set; }
        public bool CodigoPostalExiste { get; set; } = false;
        public int Cat_CityId_FK { get; set; }
        public int Cat_StateId_FK { get; set; }
        public string Cat_City_Name { get; set; }
        public string Cat_State_Name { get; set; }

        public List<Colonia> Colonias { get; set; }

        public UbicacionVM() { CodigoPostalExiste = false; Colonias = new List<Colonia>(); }
    }

    public class Colonia
    {
        public int ColoniaId { get; set; }
        public string ColoniaNombre { get; set; }
    }
}

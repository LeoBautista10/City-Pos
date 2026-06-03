using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.BuroCredito
{
    public class ConsultaCreditoVM
    {
        public Consulta consulta { get; set; }

    }
    public class Consulta
    {
        public Persona persona { get; set; }
    }
    public class Domicilio
    {
        public string ciudad { get; set; }
        public string codPais { get; set; }
        public string coloniaPoblacion { get; set; }
        public string cp { get; set; }
        public string delegacionMunicipio { get; set; }
        public string direccion1 { get; set; }
        public string direccion2 { get; set; }
        public string estado { get; set; }
        public string extension { get; set; }
        public string fax { get; set; }
        public string fechaResidencia { get; set; }
        public string indicadorEspecialDomicilio { get; set; }
        public string numeroTelefono { get; set; }
        public string tipoDomicilio { get; set; }
    }

    public class Empleo
    {
        public string baseSalarial { get; set; }
        public string cargo { get; set; }
        public string ciudad { get; set; }
        public string claveMonedaSalario { get; set; }
        public string codPais { get; set; }
        public string coloniaPoblacion { get; set; }
        public string cp { get; set; }
        public string delegacionMunicipio { get; set; }
        public string direccion1 { get; set; }
        public string direccion2 { get; set; }
        public string estado { get; set; }
        public string extension { get; set; }
        public string fax { get; set; }
        public string fechaContratacion { get; set; }
        public string fechaUltimoDiaEmpleo { get; set; }
        public string nombreEmpresa { get; set; }
        public string numeroEmpleado { get; set; }
        public string numeroTelefono { get; set; }
        public string salario { get; set; }
    }

    public class Encabezado
    {
        public string clavePais { get; set; }
        public string claveUnidadMonetaria { get; set; }
        public string identificadorBuro { get; set; }
        public string idioma { get; set; }
        public string importeContrato { get; set; }
        public string numeroReferenciaOperador { get; set; }
        public string productoRequerido { get; set; }
        public string tipoConsulta { get; set; }
        public string tipoContrato { get; set; }
    }

    public class Nombre
    {
        public string apellidoAdicional { get; set; }
        public string apellidoMaterno { get; set; }
        public string apellidoPaterno { get; set; }
        public string claveImpuestosOtroPais { get; set; }
        public string claveOtroPais { get; set; }
        public string edadesDependientes { get; set; }
        public string estadoCivil { get; set; }
        public string fechaNacimiento { get; set; }
        public string nacionalidad { get; set; }
        public string numeroCedulaProfesional { get; set; }
        public string numeroDependientes { get; set; }
        public string numeroLicenciaConducir { get; set; }
        public string numeroRegistroElectoral { get; set; }
        public string prefijo { get; set; }
        public string primerNombre { get; set; }
        public string residencia { get; set; }
        public string rfc { get; set; }
        public string segundoNombre { get; set; }
        public string sexo { get; set; }
        public string sufijo { get; set; }
    }

    public class Persona
    {
        public List<Domicilio> domicilios { get; set; }
        public List<Empleo> empleos { get; set; }
        public Encabezado encabezado { get; set; }
        public Nombre nombre { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ITNS.ERP.Services.POSServices.Dtos.TiempoAire
{
	[XmlRoot(ElementName = "respuesta")]
    public	class ServiceResponseEntity
    {

		[XmlElement(ElementName = "codigoRespuesta")]
		public int CodigoRespuesta { get; set; }

		[XmlElement(ElementName = "descripcionRespuesta")]
		public string DescripcionRespuesta { get; set; }
	}

	// using System.Xml.Serialization;
	// XmlSerializer serializer = new XmlSerializer(typeof(Envelope));
	// using (StringReader reader = new StringReader(xml))
	// {
	//    var test = (Envelope)serializer.Deserialize(reader);
	// }

	


	[XmlRoot(ElementName = "sku")]
	public class Sku
	{

		[XmlElement(ElementName = "categoria")]
		public string Categoria { get; set; }

		[XmlElement(ElementName = "descripcion")]
		public string Descripcion { get; set; }

		[XmlElement(ElementName = "giro")]
		public object Giro { get; set; }

		[XmlElement(ElementName = "grupo")]
		public string Grupo { get; set; }

		[XmlElement(ElementName = "informacionAdicional")]
		public object InformacionAdicional { get; set; }

		[XmlElement(ElementName = "montoMaximo")]
		public double MontoMaximo { get; set; }

		[XmlElement(ElementName = "montoMinimo")]
		public double MontoMinimo { get; set; }

		[XmlElement(ElementName = "operador")]
		public string Operador { get; set; }

		[XmlElement(ElementName = "precio")]
		public double Precio { get; set; }

		[XmlElement(ElementName = "sku")]
		public string Item_Sku { get; set; }

		[XmlElement(ElementName = "tipoProducto")]
		public string TipoProducto { get; set; }

		[XmlElement(ElementName = "vigencia")]
		public string Vigencia { get; set; }
	}

	[XmlRoot(ElementName = "return")]
	public class Return
	{

		[XmlElement(ElementName = "respuesta")]
		public ServiceResponseEntity Respuesta { get; set; }

		[XmlElement(ElementName = "sku")]
		public List<Sku> Sku { get; set; }
	}

	[XmlRoot(ElementName = "catalogoServiciosResponse")]
	public class CatalogoServiciosResponse
	{

		[XmlElement(ElementName = "return")]
		public Return Return { get; set; }

		[XmlAttribute(AttributeName = "ns2")]
		public string Ns2 { get; set; }

		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "Body")]
	public class Body
	{

		[XmlElement(ElementName = "catalogoServiciosResponse")]
		public CatalogoServiciosResponse CatalogoServiciosResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope")]
	public class Envelope
	{

		[XmlElement(ElementName = "Body")]
		public Body Body { get; set; }

		[XmlAttribute(AttributeName = "S")]
		public string S { get; set; }

		[XmlAttribute(AttributeName = "SOAP-ENV")]
		public string SOAPENV { get; set; }

		[XmlText]
		public string Text { get; set; }
	}


}

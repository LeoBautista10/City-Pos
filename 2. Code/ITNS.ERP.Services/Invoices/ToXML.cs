using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace ITNS.ERP.Services.Stamped
{
	[XmlRoot(ElementName="usuario")]
	public class Usuario {
		[XmlAttribute(AttributeName="xmlns")]
		public string Xmlns { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName="contrasena")]
	public class Contrasena {
		[XmlAttribute(AttributeName="xmlns")]
		public string Xmlns { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName="cfdi")]
	public class Cfdi {
		[XmlAttribute(AttributeName="xmlns")]
		public string Xmlns { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName="timbrar", Namespace="http://service.timbrado.xpd.mx/")]
	public class Timbrar {
		[XmlElement(ElementName="usuario")]
		public Usuario Usuario { get; set; }
		[XmlElement(ElementName="contrasena")]
		public Contrasena Contrasena { get; set; }
		[XmlElement(ElementName="cfdi")]
		public Cfdi Cfdi { get; set; }
		[XmlAttribute(AttributeName="xmlns")]
		public string Xmlns { get; set; }
	}

	[XmlRoot(ElementName="Body", Namespace="http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body {
		[XmlElement(ElementName="timbrar", Namespace="http://service.timbrado.xpd.mx/")]
		public Timbrar Timbrar { get; set; }
	}

	[XmlRoot(ElementName="Envelope", Namespace="http://schemas.xmlsoap.org/soap/envelope/")]
	public class Envelope {
		[XmlElement(ElementName="Body", Namespace="http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }
		[XmlAttribute(AttributeName="xmlns")]
		public string Xmlns { get; set; }
	}

}

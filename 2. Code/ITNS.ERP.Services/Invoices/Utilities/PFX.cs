using System.IO;
using System.Web;

namespace ITNS.ERP.Services.Stamped.Utilities
{
    public  class PFX
    {
         string Cer = "";
         string Key = "";
         string ClavePrivada = "";
         string ArchivoPFX = "";
         string ArchivoKPEM = "";
         string ArchivoCPEM = "";

        public string error = "";
        public string mensajeExito = "";
        static private readonly string DefaulFolderXSLT = HttpContext.Current.Server.MapPath("~/Files/SAT_Files/");


        ///
        /// <param name="cer_">archivo cer a utilizar</param>
        /// <param name="key_">archivo key a utilizar</param>
        /// <param name="clavePrivada_">clave para el archivo pfx</param>
        /// <param name="archivoPfx_">ruta del archivo pfx</param>
        /// <param name="path">ruta para archivos temporales PEM</param>
        /// 


        public ResponseStamped GeneratePFX(string cer_, string key_, string clavePrivada_,int CompanyId,string DirectoryOPenSSL)
        {
            ResponseStamped responseStamped = new ResponseStamped();

            Cer =Path.Combine(DefaulFolderXSLT, cer_);
            Key = Path.Combine(DefaulFolderXSLT, key_);
            ClavePrivada = clavePrivada_;

            ArchivoKPEM = DefaulFolderXSLT + "k.pem";
            ArchivoCPEM = DefaulFolderXSLT + "c.pem";
            ArchivoPFX = DefaulFolderXSLT +"/"+ CompanyId + "/" +CompanyId +".pfx";





            //validaciones
            if (!File.Exists(Cer))
            {
                error = "No existe el archivo cer en el sistema";
                responseStamped.Error = true;
                responseStamped.Msj = error;
                return responseStamped;
            }

            if (!File.Exists( Key))
            {
                error = "No existe el archivo cer en el sistema";
                responseStamped.Error = true;
                responseStamped.Msj = error;
                return responseStamped;
            }


            //creamos objetos Process
            System.Diagnostics.Process proc = new System.Diagnostics.Process();
            System.Diagnostics.Process proc2 = new System.Diagnostics.Process();
            System.Diagnostics.Process proc3 = new System.Diagnostics.Process();
            proc.EnableRaisingEvents = false;
            proc2.EnableRaisingEvents = false;
            proc3.EnableRaisingEvents = false;

            //openssl x509 -inform DER -in certificado.cer -out certificado.pem
            proc.StartInfo.FileName = "openssl";
            proc.StartInfo.Arguments = "x509 -inform DER -in \"" + Cer + "\" -out \"" + ArchivoCPEM + "\"";
            proc.StartInfo.WorkingDirectory = DirectoryOPenSSL;//@"C:\Program Files\OpenSSL-Win64\bin";
            proc.Start();
            proc.WaitForExit();

            //openssl pkcs8 -inform DER -in llave.key -passin pass:a0123456789 -out llave.pem
            proc2.StartInfo.FileName = "openssl";
            proc2.StartInfo.Arguments = "pkcs8 -inform DER -in \"" + Key + "\" -passin pass:" + ClavePrivada + " -out \"" + ArchivoKPEM + "\"";
            proc2.StartInfo.WorkingDirectory = DirectoryOPenSSL;//@"C:\Program Files\OpenSSL-Win64\bin";
            proc2.Start();
            proc2.WaitForExit();

            //openssl pkcs12 -export -out archivopfx.pfx -inkey llave.pem -in certificado.pem -passout pass:clavedesalida
            proc3.StartInfo.FileName = "openssl";
            proc3.StartInfo.Arguments = "pkcs12 -export -out \"" + ArchivoPFX + "\" -inkey \"" + ArchivoKPEM + "\" -in \"" + ArchivoCPEM + "\" -passout pass:" + ClavePrivada;
            proc3.StartInfo.WorkingDirectory = DirectoryOPenSSL;// @"C:\Program Files\OpenSSL-Win64\bin";
            proc3.Start();
            proc3.WaitForExit();

            proc.Dispose();
            proc2.Dispose();
            proc3.Dispose();

         


            //enviamos mensaje exitoso
            if (File.Exists(ArchivoPFX))
                mensajeExito = "Se ha creado el archivo PFX ";
            else
            {
                error = "Error al crear el archivo PFX, puede ser que el cer o el key no sean archivos con formato correcto";
                responseStamped.Error = true;
                responseStamped.Msj = error;
                return responseStamped;
            }

            //eliminamos los archivos pem
            if (File.Exists(ArchivoCPEM)) File.Delete(ArchivoCPEM);
            if (File.Exists(ArchivoKPEM)) File.Delete(ArchivoKPEM);




            responseStamped.Error = false;
            responseStamped.Msj = "OK";
            return responseStamped;
        }

    }
}

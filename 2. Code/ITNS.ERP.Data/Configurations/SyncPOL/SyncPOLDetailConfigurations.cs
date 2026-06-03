
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class SyncPOLDetailConfigurations : EntityTypeConfiguration<SyncPOLDetail>
    {
        public SyncPOLDetailConfigurations()
        {
            this.ToTable("Tb_Pol_SyncPOLDetail");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.SyncPOL)
                .WithMany(a => a.SyncPOLDetail)
                .HasForeignKey(a => a.Sys_SyncPOLId_FK);

            this.HasOptional(a => a.Account)
                .WithMany(a => a.SyncPOLDetail)
                .HasForeignKey(a => a.IdCuentaContable);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();


            this.Property(u => u.IDEMPRESA).IsRequired();
            this.Property(u => u.NOMEMPRESA).IsRequired();



            /*  **********************************
                ENCABEZADO POLIZA
                *************************************/
            //      REQUERIDOS
            this.Property(u => u.ENCIDPOLIZA).IsRequired();
            this.Property(u => u.ENCCLASE).IsRequired();
            this.Property(u => u.ENCCONCEPTO).IsRequired();
            this.Property(u => u.ENCFECHA).IsRequired();
            this.Property(u => u.ENCSISTORIGEN).IsRequired();
            this.Property(u => u.ENCTIPO).IsRequired();
            //      OPCIONALES
            this.Property(u => u.ENCAJUSTE).IsOptional();
            this.Property(u => u.ENCDIARIO).IsOptional();
            this.Property(u => u.ENCIMPRESA).IsOptional();
            this.Property(u => u.ENCNUMERO).IsOptional();
            this.Property(u => u.ENCUUID).IsOptional();
            this.Property(u => u.ENCUUIDADIC).IsOptional();


            /*  **********************************
                MOVIMIENTOS POLIZA
                *************************************/
            //      REQUERIDOS
            this.Property(u => u.DETCTACODIGO).IsRequired();
            this.Property(u => u.DETTIPOMOVTO).IsRequired();
            this.Property(u => u.DETCTADEMAYOR).IsRequired();
            this.Property(u => u.DETCONCEPTO).IsRequired();
            this.Property(u => u.DETIMPORTE).IsRequired();
            this.Property(u => u.DETCTANOMBRE).IsRequired();
            this.Property(u => u.DETCTATIPO).IsRequired();
            //      OPCIONALES
            this.Property(u => u.DETCTACODIGOCTAACUMULADA).IsOptional();
            this.Property(u => u.DETCTAAPLICASEGNEGOCIO).IsOptional();
            this.Property(u => u.DETCTAAGRUPADORSAT).IsOptional();
            this.Property(u => u.DETCTADIGITOAGRUPADOR).IsOptional();
            this.Property(u => u.DETCTADIGITOFISCAL1).IsOptional();
            this.Property(u => u.DETCTADIGITOFISCAL2).IsOptional();
            this.Property(u => u.DETCTABAJA).IsOptional();
            this.Property(u => u.DETCTAMONEDA).IsOptional();
            this.Property(u => u.DETCTASEGMENTONEGOCIO).IsOptional();
            this.Property(u => u.DETCTASISTEMAORIGEN).IsOptional();
            this.Property(u => u.DETCODIGODIARIO).IsOptional();
            this.Property(u => u.DETDIARIO).IsOptional();
            this.Property(u => u.DETIMPORTEME).IsOptional();
            this.Property(u => u.DETREFERENCIA).IsOptional();
            this.Property(u => u.DETSEGMENTONEGOCIO).IsOptional();
            this.Property(u => u.DETUUID).IsOptional();
            this.Property(u => u.DETUUIDADIC).IsOptional();

            /*  **********************************
                EGRESOS
                *************************************/
            this.Property(u => u.EGRFOLIO).IsOptional();
            this.Property(u => u.EGRORIGEN).IsOptional();
            this.Property(u => u.EGRFECHA).IsOptional();
            this.Property(u => u.EGRCODIGOPERSONA).IsOptional();
            this.Property(u => u.EGRBENEFICIARIOPAGADOR).IsOptional();
            this.Property(u => u.EGRIDCUENTACHEQUES).IsOptional();
            this.Property(u => u.EGRCODIGOMONEDATIPOCAMBIO).IsOptional();
            this.Property(u => u.EGRTOTAL).IsOptional();
            this.Property(u => u.EGRREFERENCIA).IsOptional();
            this.Property(u => u.EGREJERCICIO).IsOptional();
            this.Property(u => u.EGRPERIODO).IsOptional();
            this.Property(u => u.EGRMETODOPAGO).IsOptional();
            this.Property(u => u.EGRBANCODESTINO).IsOptional();
            this.Property(u => u.EGRCTADESTINO).IsOptional();
            this.Property(u => u.EGRTIPOCAMBIO).IsOptional();

            /*  **********************************
                CHEQUES
                *************************************/
            this.Property(u => u.CHQFOLIO).IsOptional();
            this.Property(u => u.CHQFECHA).IsOptional();
            this.Property(u => u.CHQCODIGOPERSONA).IsOptional();
            this.Property(u => u.CHQBENEFICIARIOPAGADOR).IsOptional();
            this.Property(u => u.CHQIDCUENTACHEQUES).IsOptional();
            this.Property(u => u.CHQCODIGOMONEDATIPOCAMBIO).IsOptional();
            this.Property(u => u.CHQTOTAL).IsOptional();
            this.Property(u => u.CHQREFERENCIA).IsOptional();
            this.Property(u => u.CHQEJERCICIO).IsOptional();
            this.Property(u => u.CHQPERIODO).IsOptional();
            this.Property(u => u.CHQTIPOCAMBIO).IsOptional();

            /*  **********************************
                INGRESOS
                *************************************/
            this.Property(u => u.INGFOLIO).IsOptional();
            this.Property(u => u.INGORIGEN).IsOptional();
            this.Property(u => u.INGFECHA).IsOptional();
            this.Property(u => u.INGCODIGOPERSONA).IsOptional();
            this.Property(u => u.INGBENEFICIARIOPAGADOR).IsOptional();
            this.Property(u => u.INGIDCUENTACHEQUES).IsOptional();
            this.Property(u => u.INGCODIGOMONEDATIPOCAMBIO).IsOptional();
            this.Property(u => u.INGTOTAL).IsOptional();
            this.Property(u => u.INGREFERENCIA).IsOptional();
            this.Property(u => u.INGEJERCICIO).IsOptional();
            this.Property(u => u.INGPERIODO).IsOptional();
            this.Property(u => u.INGMETODOPAGO).IsOptional();
            this.Property(u => u.INGBANCOORIGEN).IsOptional();
            this.Property(u => u.INGCTAORIGEN).IsOptional();
            this.Property(u => u.INGTIPOCAMBIO).IsOptional();
            this.Property(u => u.INGNUMEROCHEQUE).IsOptional();

        }
    }
}
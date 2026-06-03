using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    public class Cre_AuditoriaScriptsConfiguration : EntityTypeConfiguration<CreAuditoriaScripts>
    {
        public Cre_AuditoriaScriptsConfiguration()
        {
            this.ToTable("Tb_Cre_AuditoriaScripts");

            this.HasKey(m => m.Id);

            this.Property(c => c.NombreScript).IsRequired().HasMaxLength(500);
            this.Property(c => c.NombreTabla).IsRequired().HasMaxLength(30);
            this.Property(c => c.TipoScriptAuditoria).IsRequired();
            this.Property(c => c.ScriptSQL).IsRequired();
            this.Property(c => c.Campos).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}

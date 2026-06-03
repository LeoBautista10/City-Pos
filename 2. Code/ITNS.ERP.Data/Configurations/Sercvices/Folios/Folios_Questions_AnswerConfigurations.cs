using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;
namespace ITNS.ERP.Data.Configurations
{
    public class Folios_Questions_AnswerConfigurations : EntityTypeConfiguration<Folios_Questions_Answer>
    {
        public Folios_Questions_AnswerConfigurations() 
        {
            


            this.ToTable("Tb_Sv_Folios_Questions_Answer");
            this.HasKey(m => new { m.FolioId_FK , m.QuestionId_Fk});

            this.HasRequired(a => a.Folios)
                .WithMany(a => a.Folio_Questions_Answer)
                .HasForeignKey(a => a.FolioId_FK);

            this.HasRequired(a => a.Questions)
                .WithMany(a => a.Folio_Questions_Answer)
                .HasForeignKey(a => a.QuestionId_Fk);

            this.Property(u => u.Question).IsRequired().HasMaxLength(300);
            this.Property(c => c.Answer).IsRequired().HasMaxLength(300);
            this.Property(c => c.TypeAnswer).IsRequired();

        }
    }
}

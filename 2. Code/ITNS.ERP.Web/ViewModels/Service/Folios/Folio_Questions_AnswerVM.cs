using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Services;

namespace ITNS.ERP.Web.ViewModels
{
    public class Folio_Questions_AnswerVM
    {
        public int? FolioId { get; set; }
        public int? QuestionId{ get; set; }
        public string Question { get; set; }
        public TypeAnswer TypeAnswer { get; set; }
        public dynamic Answer { get; set; }

        public Folio_Questions_AnswerVM() { }
        public Folio_Questions_AnswerVM(Model.Folios_Questions_Answer fqa)
        {
            this.FolioId = fqa.FolioId_FK;
            this.QuestionId = fqa.QuestionId_Fk;
            this.Question = fqa.Question;
            this.Answer = fqa.Answer;
            this.TypeAnswer = fqa.TypeAnswer;
            //switch (fqa.TypeAnswer)
            //{
            //    case TypeAnswer.Cerrado:
            //        this.Answer =bool.Parse( fqa.Answer);
            //        break;
            //    case TypeAnswer.Puntuacion:
            //        this.Answer = int.Parse(fqa.Answer);
            //        break;
            //    case TypeAnswer.Abierto:
            //    default:
            //        this.Answer = fqa.Answer;
            //        break;
            //}
          
        }

        public Folio_Questions_AnswerVM(Model.Questions q)
        {
            
            this.QuestionId = q.Id;
            this.Question = q.Name;
            this.TypeAnswer = q.TypeAnswer;
            this.Answer = "";
        }



    }
}
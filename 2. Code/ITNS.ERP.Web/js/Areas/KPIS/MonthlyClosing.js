'use stric';
$(start);

function start() {

    $('#btnSave').click(QuestionSave);
    $('#aceptedClosedKPI').click(save);
    $('#btnSearch').click(Search)
}

function save() {
    $('#modalQuestionFinish').appendTo('body').modal('hide');
    showLoading(labels.processing);
    $("#btnSave").hide();
    $("#MonthlyClosingForm").submit();
}

function QuestionSave() {
   
    $('#modalQuestionFinish').appendTo('body').modal('show');

}

function Search()
{
    showLoading(labels.processing);
    $("#btnSave").hide();
    $('#btnSearch').hide();
    $("#MonthlyClosingFormSearh").submit();
    
}
'use stric';
$(start);

function start() {
    $('.UnitOfMeasure').change(unitOfMeasure);
    $('.UnitOfMeasure2').prop('disabled', true);
    unitOfMeasure();
    $("#btnSave").click(saveUM);
}
function saveUM() {
    showLoading(labels.processing);
    $('.UnitOfMeasure2').prop('disabled', false);
    $("#btnSave").hide();
    $("#catalogForm").submit();
};

function unitOfMeasure() {
    var val = $(".UnitOfMeasureBase").val();
    var val1 = $(".UnitOfMeasureConvert").val();
   
       
    if (val !== "" && val1 !== "") {

        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetConversionExist
            , method: 'POST'
            , data: {
                Id_1: val,
                Id_2: val1
            }
            , cache: false
            , async: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            if (data === true) 
                alertModal(labels.error, labels.ErrorDuplicate, 'fa fa-times-circle');
            
            else {
                $(".UnitOfMeasureBase2").val(val1).change();
                $('.UnitOfMeasureConvert2').val(val).change();
            }
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });

 
    }
}



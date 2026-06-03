
'use stric';
$(start);

function start() {
    //$('#btnSaveClone').click(saveCloneParameters);
    $('#btnSearch').click(search);
    $('#btnGeneric').click(openModalCLone);
    $('#YearClone').change(function () {
        var YearClone = $(this).val();
        if ($.isNumeric(YearClone)) {
            $('#NewYear').val(parseInt(YearClone) + 1);
        }
    });
}



function search () {

    showLoading(labels.processing);
    $("#btnNew").hide();
    $("#btnSearch").hide();
    $("#frmObjetives").submit();

 

};

function openModalCLone() {
    $('#CloneKPIModal').appendTo('body').modal('show');
}


function saveCloneParameters(close) {

    var YearClone = $('#YearClone').val();
    var NewYear = $('#NewYear').val();

    var valid = true;
    if (YearClone === "" || YearClone === null) {
        $('#span_YearClone').addClass('field-validation-error');
        $('#YearClone').addClass('input-validation-error');
        $('#span_YearClone').show();
        valid = false;
    } else {
        $('#span_YearClone').hide();
        $('#span_YearClone').removeClass('field-validation-error');
        $('#YearClone').removeClass('input-validation-error');
    }

    if (NewYear === "" || NewYear === null) {
        $('#span_NewYear').addClass('field-validation-error');
        $('#NewYear').addClass('input-validation-error');
        $('#span_NewYear').show();
        valid = false;
    } else {
        $('#span_NewYear').hide();
        $('#span_NewYear').removeClass('field-validation-error');
        $('#NewYear').removeClass('input-validation-error');
    }

    if (valid == false)
        return;

    showLoading(labels.processing);
    
    var request = $.ajax({
        url: urls.CloneKPIByYear
        , method: 'POST'
        , data:
        {
            YearClone: YearClone,
            NewYear: NewYear,
            Close: close
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        $('#CloneKPIModal').appendTo('body').modal('hide');

        Alert(labels.successfullyProcessed, 'success');
        
        hideLoading();
        search();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
        //
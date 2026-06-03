'use strict';
$(start_Returns);

function start_Returns() {
    $("#btnReturn").click(openModalReturn);
    $('#btnReturnnModal').click(returnRequest);



    $(".readOnly :input").prop('disabled', false);
    $(".readOnly").prop('disabled', false);
    
}


function openModalReturn() {

   console.log( $('#Id').val());
   // clearModalReturn();

    
    var ANPId = $("#Id").val();

    if (ANPId === "" || ANPId === null || ANPId === undefined)
        return;
    var request = $.ajax({
        url: urls.GetANP,
        method: 'POST',
        data: { ANPId: ANPId },
        cache: false
    });
    request.done(function (data) {
        if (data == 0) {
            hideLoading();
            return;
        } else {

            //$("#modalFolio").val(data.Folio);
            $("#modalReturnFolio").val(data.Folio);
        }
    });




   // var folio = $("#Folio").val();
   // $("#modalReturnFolio").val(folio);
    $("#modalReturn :input").prop('disabled', false);
    $("#modalReturn").appendTo("body").modal("show");
}

function clearModalReturn() {

    $("#modalReturnFolio").val('');
    $("#modalReturnObservation").val('');

    $("#cmbReturns").select2().val(null).change();
    $("#cmbCauseRejections").val(null).change();
    $("#cmbCauseRejections").select2().val(null).change() 
    $("#modalReturnFolio").prop("readonly", true);
}

function changeModalReturnFolio() {
    $("#returnModal").modal("toggle");
}

function returnRequest() {

   /* showLoading(labelsR.processing);*/
    var inputs = ['cmbReturns', 'cmbCauseRejections', 'modalReturnObservation'];
    if (!validateInputRequired(inputs))
        return;

    var returns = $("#cmbReturns").val();
    var causeRejection = $('#cmbCauseRejections').val();
    var observation = $('#modalReturnObservation').val();


    


    var request = $.ajax({
        url: urls.ReturnRequest
        , method: 'POST'
        , data: {
            Id: $("#Id").val()
            , returnStatus: returns
            , CauseRejectionId: causeRejection
            , Observation: observation
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        $("#modalReturn").appendTo("body").modal("hide");
        hideLoading();

        alertModal(labels.successfullyProcessed, labels.successfullyProcessed, 'fa fa-check-circle');

        setTimeout(function () {
            window.location.href = urls.UrlReturn;
        }, 3000);
        
        
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}



function validateInputRequired(Inputs) {
    var valid = true;
    
    //var Inputs = $('form#frmReturnRquestQuotation input[required]')

    $.each(Inputs, function (index, data) {
        var data_value = $('#' + data).val();
        if (data_value == "" || data_value == null || data_value == undefined) {
            $('#' + data).addClass('input-validation-error');
            valid = false;
            AddClassValidation(valid, data, labels.required)
        }
        else {
            $('#' + data).removeClass('input-validation-error');
            AddClassValidation(valid, data, labels.required)
        }
    });


    return valid;
}


function AddClassValidation(Valid, Id, text) {
    if (Valid) {
        $('#' + Id + 'Val').removeClass("input-validation-error");
        $("#" + Id + 'Val').removeClass("field-validation-error");
        $('#' + Id + 'Val').text('');
    } else {
        $("#" + Id).addClass("input-validation-error");
        $("#" + Id+'Val').addClass("field-validation-error");
        
        $("#" + Id + "Val").text(text);
    }
}
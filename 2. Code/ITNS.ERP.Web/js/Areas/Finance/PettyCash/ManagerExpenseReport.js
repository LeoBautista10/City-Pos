'use stric';
$(start);

function start() {
    $('#PettyCashId').change(getPettyCashRequestFolios);
    totalExpenseReport();
    $('.authorization').change(totalExpenseReport);

    $('#btnGeneric').html('<i class="fas fa-paper-plane"></i> ' + labels.Send);
    $('#btnGeneric').removeClass('btn-outline-warning');
    $('#btnSave').click(save);
    $('#btnGeneric').click(saveSend);

    switch (dataValues.Action) {
        case "Create":
       
            break;
        case "Edit":
            $('#PettyCashManagerForm :input').prop('disabled', true);
        case "Detail":

            $('#PettyCashManagerForm :input').prop('disabled', true);
            $('#btnSave').hide();
            break;
        case "Authorize":
            $('#PettyCashManagerForm :input').prop('disabled', true);
            $('#cardAuthorize :input').prop('disabled', false);

            
            break;
    }

}

function saveSend() {
    $('#btnGeneric').hide();
    $('#SaveAndSend').val(true);
    save();
}

function save() {

    if (dataValues.Action === "Authorize") {
        var status = $('input[name="Authorize"]:checked').val();
        var CommentsAuthorization = $('#CommentsAuthorization').val();
        if (status === "") {
            alertModal(labels.error, labels.customerRequestError, 'fa fa-times-circle');
            return;
        }

        if (status === "Rejected") {
            if (CommentsAuthorization === "") {
                alertModal(labels.error, labels.customerRequestError2, 'fa fa-times-circle');
                $('#CommentsAuthorization').addClass("input-validation-error");
                $('#CommentsAuthorization').parent().find("span[data-valmsg-for]").removeClass("field-validation-valid").addClass("field-validation-error").text(labels.Required);
                return;
            }

        }
    }

    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#PettyCashManagerForm :input').prop('disabled', false);
    $('#PettyCashManagerForm').submit();
}


function getToken() {

    return $('input[name="__RequestVerificationToken"]').val();
    
}

function getPettyCashRequestFolios() {

    let PettyCashId = $('#PettyCashId').val();
    
    $('#dtManagerCheckExpenses>tbody').html("");

    if (PettyCashId === "" || PettyCashId === null || PettyCashId == undefined)
        return;

    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.GetTransactionByPettyCashId
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            PettyCashId: PettyCashId,
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fas fa-exclamation-circle');
            hideLoading();
            return;
        }
        hideLoading();
        $('#dtManagerCheckExpenses>tbody').append(data);
        $('.authorization').change(totalExpenseReport);
        totalExpenseReport();

        //totalesDistributeExpenses();
        
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });
}

function totalExpenseReport() {
    let total = 0;
    let trs = $('#dtManagerCheckExpenses>tbody>tr');
    $.each(trs, function (index, value) {
        let status = $(value).find('input[class="authorization"]:checked').val();
        if (status === true || status === 'True' || status === 'true') {
            let _amount = $(value).find('input[data-amount]').val();
            if (_amount !== "" && _amount !== null && _amount !== undefined)
                total += parseFloat(_amount);
        }

      
    });
    $('#TfootTotal').html("$ " + total);
}
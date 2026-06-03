'use stric';
$(start);


function start() {
    $('#btnSearch').click(search);
    $('#btnCancelInvoice').click(cancelInvoice);
    $('#btnCancelInvoicePayment').click(cancelPayment);
    if (DataJs.lstStatus != "") 
        $('#StatusId').val(JSON.parse(DataJs.lstStatus)).change();

    $('#btnCancelInvoice').hide();
    $('#btnCancelInvoicePayment').hide();
    
}

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#FormPayments').submit();

}

function cancelInvoice() {

    var Id = $('#IDCancelInvoice').val();

    if (Id == null || Id == "")
        return;

    var status = $('input[name="StatusInvoice"]:checked').val();
    if (status == null || status == "") {
        Alert(labels.selectAnOption, "error");
        AddClassValidation(false, 'StatusInvoice', labels.Required);
        return;
    }

    if (status == 'False') {
        $('#modalCancelInvoice').appendTo('body').modal('hide');
        return;
    }


    var Comments = $('#Comments').val();

    if (status == 'True' && (Comments == null || Comments == " ")) {
        Alert(labels.Comments + " " + labels.Required2, "error");
        AddClassValidation(false, 'Comments', labels.Required);
        return;
    }


    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.CancelInvoice
        , method: 'POST'
        , data: {
              Id: Id
            , Observations: Comments
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }

        if (data.Error) {
            Alert(data.Msj, "error");
            hideLoading();
        } else {
            Alert(labels.SuccessfullyProcessed, "success");
            $('#modalCancelInvoice').appendTo('body').modal('hide');
            //location.reload();
            search();
        }

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
}

function getDataInvoice(Id) {

    if (Id != "" && Id != null) {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetDataInvoice
            , method: 'POST'
            , data: {
                Id: Id
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }
            $('#FolioInvoice').html(data);
            if (data.CancelInvoice) {
                $('#OperationModal').html(labels.cancel)
                $('#lblStatusInvoice').text(labels.cancel);
            } else {
                $('#OperationModal').html(labels.creditNote);
                $('#lblStatusInvoice').text(labels.issueCreditNote);
            }
            $('#IDCancelInvoice').val(Id); 
            $('#modalCancelInvoice').appendTo('body').modal('show');
            $('#btnCancelInvoice').show();
            $('#btnCancelInvoicePayment').hide();
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }

}

function getDataPayment(Id, data) {

    if (Id != "" && Id != null) {
        showLoading(labels.processing);  
        $('#FolioInvoice').html(data);
        $('#IDCancelInvoice').val(Id);
        $('#modalCancelInvoice').appendTo('body').modal('show');
        $('#btnCancelInvoice').hide();
        $('#btnCancelInvoicePayment').show();
        hideLoading();
    } 
}

function cancelPayment() {

    var Id = $('#IDCancelInvoice').val();

    if (Id == null || Id == "")
        return;

    var status = $('input[name="StatusInvoice"]:checked').val();
    if (status == null || status == "") {
        Alert(labels.selectAnOption, "error");
        AddClassValidation(false, 'StatusInvoice', labels.Required);
        return;
    }

    if (status == 'False') {
        $('#modalCancelInvoice').appendTo('body').modal('hide');
        return;
    }


    var Comments = $('#Comments').val();

    if (status == 'True' && (Comments == null || Comments == " ")) {
        Alert(labels.Comments + " " + labels.Required2, "error");
        AddClassValidation(false, 'Comments', labels.Required);
        return;
    }


    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.CancelPago
        , method: 'POST'
        , data: {
            Id: Id
            , Observations: Comments
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }

        if (data.Error) {
            Alert(data.Msj, "error");
            hideLoading();
        } else {
            Alert(labels.SuccessfullyProcessed, "success");
            $('#modalCancelInvoice').appendTo('body').modal('hide'); 
            search();
        }

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
}


function AddClassValidation(Valid, Id, text) {
    if (Valid) {
        $('#' + Id).removeClass("input-validation-error");
        $('#' + Id + 'Val').text('');
    } else {
        $("#" + Id).addClass("input-validation-error");
        $("#" + Id + "Val").text(text);
    }
}
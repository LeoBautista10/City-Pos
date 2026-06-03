'use stric';
$(start);

function start() {
    $('#btnCancelInvoice').click(saveCancelInvoice);
    $('#btnSearch').click(search);

}

function cancelInvoice(Id, Folio) {
    
    $('#IDCancelInvoice').val(Id);

    $('#OperationModal').html(labels.cancel + " "  + labels.Transfert + ": " + Folio);
    $('#lblStatusInvoice').text(labels.cancel);

    $('#modalCancelInvoice').appendTo('body').modal('show');
}

function saveCancelInvoice() {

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

    if (status == 'True' && (Comments === null || Comments === "" || Comments===" ")) {
        Alert(labels.Comments + " " + labels.Required2, "error");
        AddClassValidation(false, 'Comments', labels.Required);
        return;
    }

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.CancelInvoice
        , method: 'POST'
        , data: {
            InvoiceId: Id
            , Comments: Comments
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

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#FormInvoices').submit();

}

function SendPacTraslateWitOutUUID(traslateId, parentId) {

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.SendPacTraslateWitOutUUID
        , method: 'POST'
        , data: {
            IdTraslate: traslateId
            , Id_InvoiceParent: parentId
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
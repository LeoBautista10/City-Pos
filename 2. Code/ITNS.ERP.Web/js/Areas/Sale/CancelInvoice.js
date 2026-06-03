'use stric';
$(start);


function start() {
    $('#btnSearch').click(search);
    $('#btnCancelInvoice').click(cancelInvoice);
 

    if (labels.JsonStatus != "") {
        var companies = JSON.parse(labels.JsonStatus);
        $("#CmbStatus").val(companies).change();
    }
}

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#FormInvoices').submit();
    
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

    if (status == 'True' && (Comments == null || Comments == "")) {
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
            $('#FolioInvoice').html(data.Folio);
            if (data.CancelInvoice) {
                $('#OperationModal').html(labels.cancel)
                $('#lblStatusInvoice').text(labels.cancel);
            } else {
                $('#OperationModal').html(labels.creditNote);
                $('#lblStatusInvoice').text(labels.issueCreditNote);
            }
            $('#IDCancelInvoice').val(Id);

            $('#modalCancelInvoice').appendTo('body').modal('show');
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }
   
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

function TestInvoiceTraslate(Id) {

    

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.TranferInvoice
        , method: 'POST'
        , data: {
            InvoiceId: Id
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }
        Alert(labels.SuccessfullyProcessed, "succes");
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });

}
 
function DeleteInvoice(Id) {
     
    if (Id == null || Id == "")
        return;
  
    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.DeleteInvoice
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

        if (data.Error) {
            Alert(data.Msj, "error");
            hideLoading();
        } else {
            Alert(labels.SuccessfullyProcessed, "success"); 
            search();
        }

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
}
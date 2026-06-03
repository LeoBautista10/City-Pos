'use stric';
$(start);

function start() {


    $('#FileUpload').change(fileSelected);
    $('#btnSave').click(save);
    $('#btnSearch').click(searchClick);
    $('#checkAllToProcess').change(checkAllToProcessChange);
    $('#btnSync').click(syncLessPago);

    if (dataValues.JsonStatus!=undefined &&dataValues.JsonStatus != "" && dataValues.JsonStatus!="null") {
        var status = JSON.parse(dataValues.JsonStatus);
        $("#Filters_Status").val(status).change();
    }

    if (dataValues.JsonTransactionType != undefined&& dataValues.JsonTransactionType != "") {
        var transactionType = JSON.parse(dataValues.JsonTransactionType);
        $("#Filters_TransactionType").val(transactionType).change();
    }
}

function save() {
    $('#btnSave').hide();
    showLoading(labels.processing);
    $('#POSLessPagoBalanceForm :input').prop('disabled', false);
    $('#POSLessPagoBalanceForm').submit();

  
}

function fileSelected(e) {
    if (!e.target.files) {
        $(groupInput).find('input[data-voucherfilename]').val("");
        hideLoading();
        return;
    }

    if (e.target.files.length === 0) {
        $(groupInput).find('input[data-voucherfilename]').val("");
        hideLoading();
        return;
    }

    let file = e.target.files;
    let fileName = file[0].name;
    let fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);

    let extensionValid = ['xlsx', 'xls'];

    if (!validateImage(fileExtension, extensionValid)) {

        $(groupInput).find('input[data-auditfilename]').val("");
        $(this).val(null);
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.OnlyFile + ": " + extensionValid.join(','),
            timer: 5000,
        });

        return;
    }


    $('#FileUploadName').val(fileName);
    hideLoading();

}


function searchClick() {
    $('#dtMesaControLessPago>Tbody>tr').remove();
    showLoading(labels.processing);

    search().then((response) => {
        if (response == 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }
        if (response == 3)//3 no hya items
            hideLoading();
            else
            DataAppentToBody(response).then((response) => {
                hideLoading();
            });
    }).catch((error) => {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });

    })
}
        

function search() {

    return new Promise((resolve, reject) => {
        let filters = {
            BranchTypeId: $('#Filters_BranchTypeId').val(),
            BranchId: $('#Filters_BranchId').val(),
            Status: $('#Filters_Status').val(),
            //TransactionType: $('#Filters_TransactionType').val()
        };
        let LessPagoBalanceId = $('#Id').val();
        let _token = getToken();
        let request = $.ajax({
            url: urls.Search
            , method: 'POST'
            , data: {
                __RequestVerificationToken: _token,
                LessPagoBalanceId,
                filters
            }
            , cache: false
        });

        request.done(function (data) {

 
            resolve(data);

        });

        request.fail(function (jqXHR, textStatus) {
           
            reject(textStatus);
        });
    });



   


}

function DataAppentToBody(dataToAppend) {

    return new Promise((resolve, reject) => {
        $('#dtMesaControLessPago>Tbody').append(dataToAppend);
        resolve(true);
    });
}

function checkAllToProcessChange(e) {
    let ToProcessAllChecked = $(this).is(':checked');

    if (ToProcessAllChecked) {
        $('.toProcess').prop('checked', true);
    } else {
        $('.toProcess').prop('checked', false);
    }
}

function syncLessPago() {
    showLoading(labels.processing);
    $('#dtMesaControLessPago>Tbody>tr').remove();
    let LessPagoId = $('#Id').val();
    let _token = getToken();
    let request = $.ajax({
        url: urls.SyncConciliation
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            LessPagoId,
            ReturnTBody:true
        }
        , cache: false
    });

    request.done(function (data) {

        hideLoading();
        if (data == 0) {
            
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 6000,
            });
            return;
        }

        
        $('#dtMesaControLessPago>Tbody').append(data);

    });

    request.fail(function (jqXHR, textStatus) {

        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 6000,
        });
    });
}
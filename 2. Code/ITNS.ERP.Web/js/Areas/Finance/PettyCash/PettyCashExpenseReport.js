'use stric';
$(start);

function start() {

    $('#btnGeneric').html('<i class="fas fa-paper-plane"></i> ' + labels.Send);
    $('#btnGeneric').removeClass('btn-outline-warning');
    $('#btnSave').click(save);
    $('#btnGeneric').click(saveSend);

    $('#PettyCashId').change(pettyCashChange);
    pettyCashChange();
    $('#PettyCashRequestId').change(pettyCashRequestChange);
    $('.amount').keydown(amountExpenseReportKeyDown);
    $('.amount').change(amountExpenseReportChange);
    totalExpenseReport();
    $('.btnDeleteExpense').click(DeleteExpenseFromTb);
    $('.voucherFile').change(fileSelected);
    totalesDistributeExpenses();
    $('.foliosPercentage').change(foliosPercentageChange);

    switch (dataValues.Action) {
        case "Create":
            $('#Bt_addRowDTExpenseReport').hide();
            break;
        case "Edit":
            $('#CardParent :input').prop('disabled', true);
            $('#cardExpenseReportDataGral :input').prop('disabled', true);
            $('#Description').prop('disabled', false);
            break;
        case "Detail":
            
            $('#PettyCashExpenseReportForm :input').prop('disabled', true);
            $('#btnGeneric').hide();
            $('#btnSave').hide();
            break;
        case "Authorize":
            $('#PettyCashExpenseReportForm :input').prop('disabled', true);
            $('#cardAuthorize :input').prop('disabled', false);
            
            $('#btnGeneric').hide();
            break;
    }

    $('.ReturnCash').change(returnCashChange);
    returnCashChange();

}

function saveSend() {
    $('#btnGeneric').hide();
    $('#SendExpense').val(true);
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
    $('#PettyCashExpenseReportForm :input').prop('disabled', false);
    $('#PettyCashExpenseReportForm').submit();
}

function getToken() {

    let token = $('input[name="__RequestVerificationToken"]').val();
    return token;
}

function pettyCashChange() {

    let _pettyCashId = $('#PettyCashId').val();
    $('#PettyCashRequestId').html('');
    if (_pettyCashId === "" || _pettyCashId === "" || _pettyCashId === null)
        return;

    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.GetPettyCashRequests
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            PettyCashId: _pettyCashId,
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
        
        $('#PettyCashRequestId').append($('<option>', { value: '', text: labels.select }));
        $.each(data, function (index, val) {
            $('#PettyCashRequestId').append($('<option>', {
                value: val.Value
                , text: val.Text
        //        , selected: val.Selected
            }));
        });

        
        if (dataValues.PettyCashRequestId !== "0") {
            $('#PettyCashRequestId').val(dataValues.PettyCashRequestId).change();
        } else {
            if (data.length === 1)
                $('#PettyCashRequestId').val(data[0].Value).change();
        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });
}

function addRowDTExpenseReport(amount="") {
    let index = $('#dtExpenseReport>tbody>tr').length;
    let tbody = $('#dtExpenseReport tbody');
    let html = htmlRowDTExpenseReport(index, amount);
    $(html).appendTo(tbody);
    $('.amount').keydown(amountExpenseReportKeyDown);
    $('.amount').change(amountExpenseReportChange);
    comboBox();
    numeric();
    datepicker();
    $('.btnDeleteExpense').click(DeleteExpenseFromTb);
    $('.voucherFile').change(fileSelected);
}

function htmlRowDTExpenseReport(Index, amount) {
    let html = '<tr data-index=' + Index + '>';
    html += '<td>';
    html += '<div class="form-group">';
    html += '<div class="input-group">'
    html += '<input name="Lst_ExpenseReportItems[' + Index + '].VoucherFile" class="form-control" data-voucherfilename="" readonly/>'
    html += '<div class="input-group-prepend ">';
    html += '<div class="input-group-text btn btn-primary btn-file btn-xs">';
    html += '<span class=" fa fa-folder"></span>';
    html += '<input type="file" name="Lst_ExpenseReportItems[' + Index + '].FileV" class="form-control voucherFile" readonly />'
    html += '</div >';
    html += '</div >';
    html += '</div >';
    html += '</div >';
    html += '</td>';

    html += '<td>';
    html += '<div class="form-group">';
    html += '<div class="input-group date">';
    html += '<input name="Lst_ExpenseReportItems[' + Index + '].VoucherDate" class="form-control" readonly/>';
    html += '<div class="input-group-append add-on">';
    html += '<span class="input-group-text">';
    html += '<i class="far fa-calendar-alt"></i>';
    html += '</span>';
    html += '</div>';
    html += '</div>';
    html += '</div>';

    html += '</td>';

    html += '<td>';
    html += '<select name="Lst_ExpenseReportItems[' + Index + '].Cat_ExpenseTypeId" class="form-control comboBox">';
    html += '<option value="">' + labels.select + '</option>'
    if (dataValues.ExpenseTypes !== "") {
        $.each(dataValues.ExpenseTypes, function (i, item) {
            html += '<option value="' + item.Value + '">' + item.Text + '</option>'
        });
    }

    html += '</select>';
    html += '</td>';

    html += '<td>';
    html += '<textarea name="Lst_ExpenseReportItems['+Index+'].Description" rows="3" cols="3" class="form-control" maxlength="256"></textarea>'
    html += '</td>';

    html += '<td>';
    html += '<input name="Lst_ExpenseReportItems[' + Index + '].Amount" type="number" class="form-control numeric text-right amount" data-amount="" min="1" value=' + amount + ' />';
    html += '</td>';

    html += '<td>';
    html += '<button type="button"  class="btn btn-outline-danger btn-xs btnDeleteExpense"><i class="far fa-trash-alt"></i></button>'
    html += '</td>';

    

    html += '</tr>';
    return html;
}

function DeleteExpenseFromTb(e) {
    e.preventDefault();

    var parent = $(this).parent().parent();
    parent.remove();

    var index = 0;
    var tbody = $("#dtExpenseReport tbody tr");


    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.attr('data-index', index);

        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]/g, index);
            }

            input.attr('id', id).attr('name', name);
        });

        tr.find('textarea').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]/g, index);
            }

            input.attr('id', id).attr('name', name);
        });

        tr.find('select').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]/g, index);
            }

            input.attr('id', id).attr('name', name);
        });

        index++;
    });

    totalExpenseReport();
    distributionExpenses();
}

function amountExpenseReportKeyDown(e) {
   
    if (e.keyCode === 9 || e.keyCode == 13) {
        
        let currentTr = $(this).parent().parent();
        let MaxIndex = $('#dtExpenseReport>tbody>tr').length;
        let CurrentIndex = $(currentTr).attr('data-index')

        if (parseInt(CurrentIndex) === (MaxIndex - 1))
            addRowDTExpenseReport();
    }
}

function amountExpenseReportChange(e) {
    let currentValue = $(this).val();
    if (parseFloat(currentValue) < 1) {
        $(this).val(1);
    }

    totalExpenseReport();
    distributionExpenses();
}

function totalExpenseReport() {
    let total = 0;
    let trs = $('#dtExpenseReport>tbody>tr');
    $.each(trs, function (index, value) {
        let _amount = $(value).find('input[data-amount]').val();
        if (_amount !== "" && _amount !== null && _amount !== undefined)
            total += parseFloat(_amount);
    });
    $('#TotalValue').html("$ " + total);
}

function pettyCashRequestChange() {

    let PettyCashRequestId = $('#PettyCashRequestId').val();

    if (dataValues.FoliosWithData === "false" || dataValues.FoliosWithData === "False" && dataValues.CountItems === "0") {
        $('#TotalRequest').val(0);
        $('#dtExpenseReportFolios>tbody').html("");
        $('#dtExpenseReport>tbody').html("");
        totalesDistributeExpenses();
        $('#TotalValue').html("$ 0.00");
    }

    if (PettyCashRequestId === "" || PettyCashRequestId === null || PettyCashRequestId === undefined)
        return;
    $('#Bt_addRowDTExpenseReport').show();

    if (dataValues.FoliosWithData === "false" || dataValues.FoliosWithData === "False" && dataValues.CountItems==="0") {
        $('#TotalRequest').val(0);
        getPettyCashRequestTotal(PettyCashRequestId);
        let FoliosRequire = $('#FoliosRequired').val();

        if (FoliosRequire === true || FoliosRequire === 'True' || FoliosRequire === 'true') {
            getPettyCashRequestFolios(PettyCashRequestId);
        }

        
    }
    
}

function getPettyCashRequestTotal(PettyCashRequestId) {

    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.GetPettyCashRequestTotal
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            PettyCashRequestId: PettyCashRequestId,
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

        $('#TotalRequest').val(data.AmountRequest);
        $('#VerifiedAmount').val(data.TotalExpenseReport);
        $('#AmountToVerify').val(data.RemainingToReport);

        addRowDTExpenseReport(data.RemainingToReport);
        totalExpenseReport();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });
}

function getPettyCashRequestFolios(PettyCashRequestId) {

    $('#dtExpenseReportFolios>tbody').html("");
    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.GetPettyCashRequestFolios
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            PettyCashRequestId: PettyCashRequestId,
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
        $('#dtExpenseReportFolios>tbody').append(data);
        totalesDistributeExpenses();
        $('.foliosPercentage').change(foliosPercentageChange);
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });
}

function fileSelected(e) {

   
    let groupInput = $(this).parent().parent().parent().parent();

    showLoading(labels.processing);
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

    var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);

    let extensionValid = ['pdf', 'jpg', 'png', 'jpeg'];

    if (!validateImage(fileExtension, extensionValid)) {

        $(groupInput).find('input[data-voucherfilename]').val("");
        $(this).val(null);

        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.OnlyFile + ": " + extensionValid.join(','),

        });

    } else {
        $(groupInput).find('input[data-voucherfilename]').val(fileName);
    }
    hideLoading();
}

function totalesDistributeExpenses() {
    let trs = $('#dtExpenseReportFolios>tbody>tr');
    let totalAmount = 0, totaPercentage=0;
    $.each(trs, function (i, row) {
        let percentage = $(row).find('input[data-percentage]').val();
        if (percentage !== "" && percentage !== null && percentage !== undefined)
            totaPercentage += parseFloat(percentage);

        let amount = $(row).find('input[data-amount]').val();
        if (amount !== "" && amount !== null && amount !== undefined)
            totalAmount += parseFloat(amount);
    });
    $('#ExpenseReportFoliosTotalPercentage').html(totaPercentage + "%");
    $('#ExpenseReportFoliosTotalAmount').html("$"+totalAmount);
    

}

function distributionExpenses() {
    let total = 0;
    let trsExpenseReport = $('#dtExpenseReport>tbody>tr');
    $.each(trsExpenseReport, function (index, value) {
        let _amount = $(value).find('input[data-amount]').val();
        if (_amount !== "" && _amount !== null && _amount !== undefined)
            total += parseFloat(_amount);
    });

    let trsExpenseReportFolios = $('#dtExpenseReportFolios>tbody>tr');

    $.each(trsExpenseReportFolios, function (index, row) {
        let percentage = $(row).find('input[data-percentage]').val();
        if (percentage !== "" && percentage !== null && percentage !== undefined) {
            let amountTr = (percentage * total) / 100;
            $(row).find('input[data-amount]').val(amountTr);
        }
    });
    totalesDistributeExpenses();

}

function foliosPercentageChange(e) {
    let trsExpenseReportFolios = $('#dtExpenseReportFolios>tbody>tr');

    if (trsExpenseReportFolios.length === 1) {
        $(this).val(100);
        return;
    }


    let currentValue = $(this).val();
    if (parseFloat(currentValue) < 1) {
        $(this).val(1);
    }

    



    let totalPercentage = 0;

    $.each(trsExpenseReportFolios, function (index, row) {
        let percentage = $(row).find('input[data-percentage]').val();
        if (percentage !== "" && percentage !== null && percentage !== undefined) {
            totalPercentage += parseFloat(percentage);
        }
    });

    if (totalPercentage > 100) {
        let percentageIncreased = 100 - totalPercentage;
        $(this).val((totalPercentage + percentageIncreased));
    }

    distributionExpenses();
}

function returnCashChange() {

    
    var status = $('input[name="ReturnCash"]:checked').val();

    if (status === 'True' || status === 'true' || status === true) {
        $('#divAmountToBeReturned').show('slow');
        $('#CardFolios').hide('slow');
        $('#cardExpenses').hide('slow');
        
    } else {
        $('#divAmountToBeReturned').hide('slow');
        $('#CardFolios').show('slow');
        $('#cardExpenses').show('slow')
    }
}


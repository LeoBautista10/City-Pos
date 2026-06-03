'use stric';

$(start);


function start() {
    $('.btnDeleteExpenseAmount').click(DeleteRowTbVoucherFiles);
    $('.voucherFileExpenseAmount').change(fileSelected);
    $('.expenseAccountAmount').change(expenseAccountAmountChange);
    expensereportTotal();
    $('#TravelExpense_ExpenseAccountVM_FileVoucher').change(fileVoucherAdminSelected);
    //$('.AdjustTotal').change(adjustTotalChange);
    $('.ExpenseAccount_Authorization').change(expenseAccountAuthorizationChange);
    
}

function DeleteRowTbVoucherFiles(e) {
    e.preventDefault();

    var parent = $(this).parent().parent();
    parent.remove();
  
    var index = 0;
    var tbody = $("#dtVoucherFilesExpenseAmount tbody tr");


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
    expensereportTotal();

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
        alertModal(labels.error, labels.OnlyFile + ": " + extensionValid.join(','), 'fa fa-times-circle');

    } else {
        $(groupInput).find('input[data-voucherfilename]').val(fileName);
    }
    hideLoading();
}

function addRowdtVoucherFilesExpenseAmount() {
    
    let index = $('#dtVoucherFilesExpenseAmount>tbody>tr').length;
    let tbody = $('#dtVoucherFilesExpenseAmount tbody');
    let html = htmlRowdtVoucherFiles(index);
    $(html).appendTo(tbody)
    comboBox();
    $('.btnDeleteExpenseAmount').click(DeleteRowTbVoucherFiles);
    $('.voucherFileExpenseAmount').change(fileSelected);
    $('.expenseAccountAmount').change(expenseAccountAmountChange);
}

function htmlRowdtVoucherFiles(Index) {
    let html = '<tr data-index=' + Index + '>';
    html += '<td>';
    html += '<div class="form-group">';
    html += '<div class="input-group">'
    html += '<input type="text" name="TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM[' + Index + '].FileName" class="form-control" data-voucherfilename="" readonly/>'
    html += '<div class="input-group-prepend ">';
    html += '<div class="input-group-text btn btn-primary btn-file btn-xs">';
    html += '<span class=" fa fa-folder"></span>';
    html += '<input type="file" name="TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM[' + Index + '].File" class="form-control voucherFile" readonly data-voucherfile="" />'
    html += '</div >';
    html += '</div >';
    html += '</div >';
    html += '<span class="field-validation-valid" data-valmsg-for="TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM[' + Index + '].File" data-valmsg-replace="true"></span>';
    html += '</div >';
    html += '</td>';



    html += '<td>';
    html += '<select name="TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM[' + Index + '].TypeFile" class="form-control comboBox" data-typefile>';
    html += '<option value="">' + labels.select + '</option>'
    if (dataValues.TypeFilesExpenseAccount !== "") {
        $.each(dataValues.TypeFilesExpenseAccount, function (i, item) {
            html += '<option value="' + item.Value + '">' + item.Text + '</option>'
        });
    }

    html += '</select>';
    html += '<span class="field-validation-valid" data-valmsg-for="TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM[' + Index + '].TypeFile" data-valmsg-replace="true"></span>';
    html += '</td>';

    html += '<td>';
    html += '<div class="form-group">';
    html += '<div class="input-group">';
    html += '<div class="input-group-append">';
    html += '<span class="input-group-text">$</span>';
    html += '</div>';
    html += '<input class="form-control numeric text-right expenseAccountAmount " data-amount=""   name="TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM[' + Index + '].Amount"  type="number" value="0">';
    html += '</div>';
    html += '<div></div></div>';
    html += '</td>';
    html += '<td>';
    html += '<textarea name="TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM[' + Index + '].Comments" rows="3" cols="3" class="form-control" maxlength="300"></textarea>'
    html += '</td>';
    html += '<td>';
    html += '<button type="button"  class="btn btn-outline-danger btn-xs btnDeleteExpenseAmount"><i class="far fa-trash-alt"></i></button>'
    html += '</td>';



    html += '</tr>';
    return html;
}

function expenseAccountAmountChange(e) {
    e.preventDefault();

    let amount = $(this).val();

    if (amount < 0)
        $(this).val(0);

    expensereportTotal();
    
}

function expensereportTotal() {
    //TotalValue
    let trs = $('#dtVoucherFilesExpenseAmount>tbody>tr');
    let total = 0;
    $.each(trs, function (index, tr) {
        let amount = $(tr).find('input[data-amount]').val();
        if (amount != "" && amount != undefined && amount != null) {
            total += parseFloat(amount);
        }

    });
    let TotalRequest = $('#TotalRequest').val();
    $('#TravelExpense_ExpenseAccountVM_VerifiedAmount').val(total.toFixed(2));
    $('#TravelExpense_ExpenseAccountVM_AmountToVerify').val(parseFloat( TotalRequest) - total.toFixed(2));

    $('#TotalValue').text("$ " + total.toFixed(2));
}

////function adjustTotalChange(e) {
////    let adjustTotal = $(this).val();
////    if (adjustTotal === true || adjustTotal === true || adjustTotal === "True" || adjustTotal==="true" ) {
////        $('.AdjustTotalClass').show('slow');
////    } else {
////        $('.AdjustTotalClass').hide('slow');
////    }
    
////}
function fileVoucherAdminSelected(e) {


    

    showLoading(labels.processing);
    if (!e.target.files) {
        $('#TravelExpense_ExpenseAccountVM_FileNameTrasacction').val("");
        hideLoading();
        return;
    }

    if (e.target.files.length === 0) {
        $('#TravelExpense_ExpenseAccountVM_FileNameTrasacction').val("");
        hideLoading();
        return;
    }

    var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);

    let extensionValid = ['pdf', 'jpg', 'png', 'jpeg'];

    if (!validateImage(fileExtension, extensionValid)) {

        $('#TravelExpense_ExpenseAccountVM_FileNameTrasacction').val("");
        $(this).val(null);
        alertModal(labels.error, labels.OnlyFile + ": " + extensionValid.join(','), 'fa fa-times-circle');

    } else {
        $('#TravelExpense_ExpenseAccountVM_FileNameTrasacction').val(fileName);
    }
    hideLoading();
}

function expenseAccountAuthorizationChange(e) {
    console.warn('si mllega');
    let status = $(this).val();
    if (status === 'TravelExpensesAuthorized' && dataValues.ShowAdjustDivs === 'True' || dataValues.ShowAdjustDivs==='true') {
        $('.divAdjustTotal').show('slow');
    } else {
        $('.divAdjustTotal').hide('slow');
    }

    
}
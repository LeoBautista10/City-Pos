'use stric';
$(start);


function start() {
    $('.btnDeleteExpense').click(DeleteRowTbVoucherFiles);
    $('.voucherFile').change(fileSelected);
}

function DeleteRowTbVoucherFiles(e) {
    e.preventDefault();

    var parent = $(this).parent().parent();
    parent.remove();

    var index = 0;
    var tbody = $("#dtReservationVoucherFiles tbody tr");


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

function addRowdtReservationVoucherFiles() {
    let index = $('#dtReservationVoucherFiles>tbody>tr').length;
    let tbody = $('#dtReservationVoucherFiles tbody');
    let html = htmlRowdtReservatinVoucherFiles(index);
    $(html).appendTo(tbody)
    comboBox();
    $('.btnDeleteExpense').click(DeleteRowTbVoucherFiles);
    $('.voucherFile').change(fileSelected);
}

function htmlRowdtReservatinVoucherFiles(Index) {
    let html = '<tr data-index=' + Index + '>';
    html += '<td>';
    html += '<div class="form-group">';
    html += '<div class="input-group">'
    html += '<input type="text" name="Lst_TravelExpensesReservationFilesVM[' + Index + '].FileName" class="form-control" data-voucherfilename="" readonly/>'
    html += '<div class="input-group-prepend ">';
    html += '<div class="input-group-text btn btn-primary btn-file btn-xs">';
    html += '<span class=" fa fa-folder"></span>';
    html += '<input type="file" name="Lst_TravelExpensesReservationFilesVM[' + Index + '].File" class="form-control voucherFile" readonly data-voucherfile="" />'
    html += '</div >';
    html += '</div >';
    html += '</div >';
    html += '<span class="field-validation-valid" data-valmsg-for="Lst_TravelExpensesReservationFilesVM[' + Index + '].File" data-valmsg-replace="true"></span>';
    html += '</div >';
    html += '</td>';



    html += '<td>';
    html += '<select name="Lst_TravelExpensesReservationFilesVM[' + Index + '].TypeFile" class="form-control comboBox" data-typefile>';
    html += '<option value="">' + labels.select + '</option>'
    if (dataValues.TypeFiles !== "") {
        $.each(dataValues.TypeFiles, function (i, item) {
            html += '<option value="' + item.Value + '">' + item.Text + '</option>'
        });
    }

    html += '</select>';
    html += '<span class="field-validation-valid" data-valmsg-for="Lst_TravelExpensesReservationFilesVM[' + Index + '].TypeFile" data-valmsg-replace="true"></span>';
    html += '</td>';

    html += '<td>';
    html += '<textarea name="Lst_TravelExpensesReservationFilesVM[' + Index + '].Comments" rows="3" cols="3" class="form-control" maxlength="300"></textarea>'
    html += '</td>';

    html += '<td>';
    html += '<input type="hidden" name="Lst_TravelExpensesReservationFilesVM[' + Index + '].CanBeRemoved" class="form-control" data-CanBeRemoved="" value="true"/>'
    html += '<button type="button"  class="btn btn-outline-danger btn-xs btnDeleteExpense"><i class="far fa-trash-alt"></i></button>'
    html += '</td>';



    html += '</tr>';
    return html;
}

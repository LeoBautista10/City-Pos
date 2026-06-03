'use strict';
$(start);

function start() {
    $('.fileToUploadValidationTypeProyectPdf').change(UploadFilesValidationInfoTypeProjectPdf);
    $('#btn_DeleteCofirmPdf').click(PdfDelete);
}

function UploadFilesValidationInfoTypeProjectPdf(e) {

    if (!e.target.files)
        return;

    showLoading(labels.processing);

    var files = e.target.files;
    var fileName = files[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);
    var extensionIsValid = false;
    var extensions = ['pdf'];

    extensionIsValid = validatePdf(fileExtension, extensions);

    if (extensionIsValid) {

        var tbody = $('#Tb_filesValidationTypeProjectPdf tbody');
        var index = tbody.children().length + 1;
        var html = '<tr><td><i class="fas fa-file-pdf" style="font-size: 24px; color: #dc3545; margin-right: 10px;"></i>' + fileName + '</td>';
        html = html + "<td><div class='widget-toolbar' role='menu'><a href='#' class='btn btn-outline-danger btn-xs' id='btnUploadDeletePdf[" + index + "]'>";
        html = html + '<i class="fa fa-trash-alt"></i></a></div></td></tr>';

        var inputFile = $('#inputsFileValidationTypeProyectPdf');
        var inputHtml = "<input name='fileToUploadValidationTypeProyectPdf' id='fileToUploadValidationTypeProyectPdf[" + index + "]' accept='.pdf' type='file' class='fileToUploadValidationTypeProyectPdf'/>";

        $(inputHtml).appendTo(inputFile);
        $(html).appendTo(tbody).show(800);

        $(this).hide();
        var inputAdd = document.getElementById('fileToUploadValidationTypeProyectPdf[' + index + ']');
        $(inputAdd).change(UploadFilesValidationInfoTypeProjectPdf);

        var buttonDelete = document.getElementById('btnUploadDeletePdf[' + index + ']');
        $(buttonDelete).click(function (e) {
            e.preventDefault();
            var tbody = $('#Tb_filesValidationTypeProjectPdf tbody');
            var MaxIndex = tbody.children().length;

            var parent = $(this).parent().parent().parent();

            var stringId = $(this)[0].id;
            var index = stringId.replace(/\D+/g, '');

            var input = document.getElementById('fileToUploadValidationTypeProyectPdf[' + index + ']');

            parent.remove();
            $(input).remove();

            $('.fileToUploadValidationTypeProyectPdf').last().show();

            updateIndexesTb_filesValidationTypeProjectPdf(MaxIndex);
        });

        hideLoading();

    } else {
        hideLoading();
        $(this).val(null);
        return alertModal(labels.fileExtensionError, labels.OnlyPdfFile, 'fa fa-times-circle');
    }
}

function validatePdf(extension, extensions) {
    var valid = false;

    $.each(extensions, function (index, value) {
        if (extension.toLowerCase() === value) {
            valid = true;
            return false;
        }
    });
    return valid;
}


function updateIndexesTb_filesValidationTypeProjectPdf(MaxIndex) {
    var index = 1;
    var tbody = $('#Tb_filesValidationTypeProjectPdf tbody tr');

    $.each(tbody, function (a, b) {
        var c = $(b);
        c.find('a').each(function (i, element) {
            var a = $(element);

            var id = a.attr('id');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            a.attr('id', id);
        });
        c.find('.btnAddUploadDirectPdf').each(function (i, element) {
            var a = $(element);

            var id = a.attr('id');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            a.attr('id', id);
        });
        index++;
    });

    var index2 = 0;
    var inputsFile = $('.fileToUploadValidationTypeProyectPdf');
    $.each(inputsFile, function (a, b) {
        var c = $(b);
        c.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index2);
            }

            input.attr('id', id);
            index2++;

            if (index2 === MaxIndex) {
                input.show();
            }
        });
    });
}


function OpenModalConfirmDeletePdf(Id) {
    $('#IdDeletePdf').val(Id);
    $('#modalQuestionDeletePDF').appendTo('body').modal('show');
}

function PdfDelete() {

    var Id = $('#IdDeletePdf').val();

    if (Id == null || Id == "")
        return;
    $('#modalQuestionDeletePDF').appendTo('body').modal('hide');

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.DeletePdf
        , method: 'POST'
        , cache: false
        , data: { Id: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        hideLoading();

        alertModal(labels.successfullyProcessed, labels.successfullyProcessed, 'far fa-check-circle');
        location.reload();

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
}
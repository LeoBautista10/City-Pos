'use strict';

$(start);

function start() {
    $('.btnAddUploadDirect').change(doReCreateDirect);
}



function doReCreateDirect(e) {
    if (!e.target.files)
        return;

    var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);
    var extensionIsValid = false;
    var extensions = ['jpg', 'png', 'pdf', 'jpeg', 'xlsx', 'xls', 'doc', 'docx'];

    extensionIsValid = validateImage(fileExtension, extensions);

    if (!extensionIsValid) {
        $(this).val(null);
        var msj = labels.OnlyFile;
        $.each(extensions, function (index, itemData) {
            msj += ", " + itemData;
        });

        return alertModal(labels.error, msj, 'fa fa-times-circle');
    }

    var tbody = $('#selectedFiles tbody');
    var index = tbody.children().length + 1;
    var html = '';
    html += '<tr> <td>' + fileName + '</td>';
    html += "<td><div class='widget-toolbar' role='menu'><a  class='btn btn-outline-danger btn-xs' id='btnUploadDelete[" + index + "]'>";
    html += '<i class="far fa-trash-alt"></i></a></div></td></tr>';

    var inputFile = $('#inputsFile');
    var inputHtml = "<input name='fileUpload' id='fileToUpload[" + index + "]' type='file' class='btnAddUploadDirect'/>";

    $(inputHtml).appendTo(inputFile);
    $(html).appendTo(tbody).show('slow');;

    $(this).hide();
    var inputAdd = document.getElementById('fileToUpload[' + index + ']');
    $(inputAdd).change(doReCreateDirect);

    var buttonDelete = document.getElementById('btnUploadDelete[' + index + ']');
    $(buttonDelete).click(function (e) {
        e.preventDefault();
        var tbody = $('#selectedFiles tbody');
        var MaxIndex = tbody.children().length;

        var parent = $(this).parent().parent().parent();
        var stringId = $(this)[0].id;
        var index = stringId.replace(/\D+/g, '');

        var input = document.getElementById('fileToUpload[' + index + ']');

        parent.remove();
        $(input).remove();

        updateIndexDirectAnexes(MaxIndex);
    });
}

function updateIndexDirectAnexes(MaxIndex) {
    var index = 1;
    var tbody = $('#selectedFiles tbody tr');

    $.each(tbody, function (a, b) {
        var c = $(b);

        // Actualizamos los botones de eliminación y los inputs
        c.find('a').each(function (i, element) {
            var a = $(element);
            var id = a.attr('id');

            if (id !== undefined) {
                id = id.replace(/\d+/, index); // Reemplazar el número con el nuevo índice
            }

            a.attr('id', id);
        });

        c.find('.btnAddUploadDirect').each(function (i, element) {
            var a = $(element);
            var id = a.attr('id');

            if (id !== undefined) {
                id = id.replace(/\d+/, index); // Reemplazar el número con el nuevo índice
            }

            a.attr('id', id);
        });

        index++;
    });

    var index2 = 0;
    var inputsFile = $('#inputsFile');
    $.each(inputsFile, function (a, b) {
        var c = $(b);
        c.find('input').each(function (i, element) {
            var input = $(element);
            var id = input.attr('id');

            if (id !== undefined) {
                id = id.replace(/\d+/, index2); // Reemplazar el número con el nuevo índice
            }

            input.attr('id', id);
            index2++;

            if (index2 === MaxIndex) {
                input.show();
            }
        });
    });
}

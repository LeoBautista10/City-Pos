'use strict';
 

$(startLog);

function startLog() {
    $('.btnAddUploadLogDirect').change(doReCreateDirectLog);
}



function doReCreateDirectLog(e) {

    if (!e.target.files)
        return;
    $.each(e.target.files, function (a, row) {
        var file = row;
        var fileName = file.name;
        var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);
        var extensionIsValid = false;
        var extensions = ['jpg', 'png', 'pdf', 'jpeg', 'xlsx', 'xls', 'doc', 'docx'];

        extensionIsValid = validateImage(fileExtension, extensions);

        if (!extensionIsValid) {
            $(this).val(null);
            var msj = labels.OnlyFile;
            $.each(extensions, function (index, itemData) {
                msj += ", " + itemData
            });

            return alertModal(labels.error, msj, 'fa fa-times-circle');
        }

        var tbody = $('#selectedFilesLog tbody');
        var index = tbody.children().length + 1;
        var html = '';
        html += '<tr> <td>' + fileName + '</td>';
        html += '<td><select id="TypeFile" name="TypeFile"  class="form-control">'
        $.each(datalog, function (a, row) {
            html += '<option value="' + row.Value + '" data-select2-id="31">' + row.Text + '</option>'
        });

        html += '</select></td>'
        html += '<td><textarea id="ObservationsFilesLog" name="ObservationsFilesLog" rows="3" cols="1" class="form-control"></textarea></td>'
        html += "<td><div class='widget-toolbar' role='menu'><a href='#' class='btn btn-outline-danger btn-xs' id='btnUploadDeleteLog[" + index + "]'>";

        html += '<i class="far fa-trash-alt"></i></a></div></td></tr>';

        var inputFile = $('#inputsFileLog');
        var inputHtml = '<input type="file" id="fileToUploadLog[' + index + ']" name="fileUploadLog" class="btnAddUploadLogDirect" />';

        $(inputHtml).appendTo(inputFile);
        $(html).appendTo(tbody).show('slow');;

        $(this).hide();
        var inputAdd = document.getElementById('fileToUploadLog[' + index + ']');
        $(inputAdd).change(doReCreateDirectLog);

        var buttonDelete = document.getElementById('btnUploadDeleteLog[' + index + ']');
        $(buttonDelete).click(function (e) {
            e.preventDefault();
            var tbody = $('#selectedFilesLog tbody');
            var MaxIndex = tbody.children().length;

            var parent = $(this).parent().parent().parent();

            var stringId = $(this)[0].id;
            var index = stringId.replace(/\D+/g, '');

            var input = document.getElementById('fileToUploadLog[' + index + ']');

            parent.remove();
            $(input).remove();

            updateIndexDirectAnexesLog(MaxIndex);
        });
    });
}


function updateIndexDirectAnexesLog(MaxIndex) {
    var index = 1;
    var tbody = $('#selectedFilesLog tbody tr');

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
        c.find('.btnAddUploadLogDirect').each(function (i, element) {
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
    var inputsFile = $('#inputsFileLog');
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


'use strict';

$(start);

function start() {
    $('.btnAddUploadDirect').change(folioFiles);
    $('.btnAddUploadDirectSupport').change(folioFilesSupport);
    
}



$(document).ready(function () {
    // Manejar el clic en el botón Support
    $("#inputsFileSupport").click(function () {
        // Cambiar el nombre del campo fileUpload para que apunte a Support
        $("input[name='fileUpload']").attr("name", "fileUploadSupport");
    });

    // Manejar el clic en el botón Repository
    $("#inputsFileRepository").click(function () {
        // Cambiar el nombre del campo fileUpload para que apunte a Repository
        $("input[name='fileUpload']").attr("name", "fileUploadRepository");
    });
});


function folioFiles(e) {

    if (!e.target.files)
        return;
    showLoading(labels.processing);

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
            msj += ", " + itemData
        });
        hideLoading();
        return alertModal(labels.error, msj, 'fa fa-times-circle');
    }

    var tbody = $('#selectedFiles tbody');
    var index = tbody.children().length;

    var html = '';
    html += '<tr> <td>' + fileName + '</td>';
    html += '<td><textarea id="Folio_Files[' + index + '].Comment" name="Folio_Files[' + index + '].Comment" rows="3" cols="1" class="form-control"></textarea></td>'
    html += "<td><div class='widget-toolbar' role='menu'><a href='#' class='btn btn-outline-danger btn-xs' id='btnUploadDelete[" + index + "]'>";

    html += '<i class="far fa-trash-alt"></i></a></div></td></tr>';
    $(html).appendTo(tbody).show();

    let inputFile = $('#inputsFileRepository');
    let index2 = tbody.children().length;
    var inputHtml = "<input name='Folio_Files[" + index2 + "].File' id='Folio_Files[" + index2 + "].File' type='file' class='btnAddUploadDirect'/>";


    $(inputHtml).appendTo(inputFile);
    $('.btnAddUploadDirect').change(folioFiles);


   

    $(this).hide();
    //var inputAdd = document.getElementById('Folio_Files[' + index + '].File');
    //$(inputAdd).change(folioFiles);

    var buttonDelete = document.getElementById('btnUploadDelete[' + index + ']');
    $(buttonDelete).click(function (e) {
        e.preventDefault();
        var tbody = $('#selectedFiles tbody');
        var MaxIndex = tbody.children().length;

        var parent = $(this).parent().parent().parent();

        var stringId = $(this)[0].id;
        var index = stringId.replace(/\D+/g, '');

        var input = document.getElementById('Folio_Files[' + index + '].File');

        parent.remove();
        $(input).remove();

        updateIndexDirectAnexes(MaxIndex);
    });
    hideLoading();
}

function updateIndexDirectAnexes(MaxIndex) {
    var index = 1;
    var tbody = $('#selectedFiles tbody tr');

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
        c.find('.btnAddUploadDirect').each(function (i, element) {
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
    var inputsFile = $('#inputsFileRepository');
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

function folioFilesSupport(e) {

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
            msj += ", " + itemData
        });

        return alertModal(labels.error, msj, 'fa fa-times-circle');
    }

    
    var tbody = $('#selectedFilesSupport tbody');
    var index = tbody.children().length;

    var html = '';
    html += '<tr> <td>' + fileName + '</td>';
    html += '<td><textarea id="FileSupport[' + index + '].Comment" name="FileSupport[' + index + '].Comment" rows="3" cols="1" class="form-control"></textarea></td>'
    html += "<td><div class='widget-toolbar' role='menu'><a href='#' class='btn btn-outline-danger btn-xs' id='btnUploadDelete[" + index + "]'>";

    html += '<i class="far fa-trash-alt"></i></a></div></td></tr>';
    $(html).appendTo(tbody).show();

    let inputFile = $('#inputsFileSupport');
    let index2 = tbody.children().length;
    var inputHtml = "<input name='FileSupport[" + index2 + "].File' id='FileSupport[" + index2 + "].File' type='file' class='btnAddUploadDirectSupport'/>";

    $(inputHtml).appendTo(inputFile);
    $('.btnAddUploadDirectSupport').change(folioFilesSupport);
  

    

    $(this).hide();
    //var inputAdd = document.getElementById('fileToUploadSupport[' + index + ']');
    //$(inputAdd).change(doReCreateDirectSupport);

    var buttonDelete = document.getElementById('btnUploadDelete[' + index + ']');
    $(buttonDelete).click(function (e) {
        e.preventDefault();
        var tbody = $('#selectedFilesSupport tbody');
        var MaxIndex = tbody.children().length;

        var parent = $(this).parent().parent().parent();

        var stringId = $(this)[0].id;
        var index = stringId.replace(/\D+/g, '');

        var input = document.getElementById('FileSupport[' + index + ']');

        parent.remove();
        $(input).remove();

        updateIndexDirectAnexesSupport(MaxIndex);
    });
}

function updateIndexDirectAnexesSupport(MaxIndex) {
    var index = 1;
    var tbody = $('#selectedFilesSupport tbody tr');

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
        c.find('.btnAddUploadDirectSupport').each(function (i, element) {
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
    var inputsFile = $('#inputsFileSupport');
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



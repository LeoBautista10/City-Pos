function fileUpload(dataFiles) {
    'use strict';

    $(start);

    function start() {
        $('.btnAddUpload').change(doReCreate);
        $('#btnSaveFiles').click(saveFiles);
        $('#btnCloseFile').click(close);
    }

    function doReCreate(e) {
        if (!e.target.files)
            return;

        var files = e.target.files;
        var fileName = files[0].name;
        var fileExtension = fileName.substr(fileName.length - 4);
        var fileExtensionLong = fileName.substr(fileName.length - 5);
        var extensionIsValid = false;

        switch (dataFiles.action) {
            case 'Contract':
                if (fileExtension == '.pdf' || fileExtension == '.doc' || fileExtension == '.xls')
                    extensionIsValid = true;
                if (!extensionIsValid) {
                    if (fileExtensionLong == '.docx' || fileExtensionLong == '.xlsx')
                        extensionIsValid = true;
                    else
                        return alertModal(dataFiles.fileExtensionError, dataFiles.fileExtensionErrorMessage, 'fa fa-times-circle');
                }
                break;

            case 'Example':
                if (fileExtension == '.pdf' || fileExtension == '.doc' || fileExtension == '.xls')
                    extensionIsValid = true;
                if (!extensionIsValid) {
                    if (fileExtensionLong == '.docx' || fileExtensionLong == '.xlsx')
                        extensionIsValid = true;
                    else
                        return alertModal(dataFiles.fileExtensionError, dataFiles.fileExtensionErrorMessage, 'fa fa-times-circle');
                }
                break;
        }

        var tbody = $('#selectedFiles tbody');
        var index = tbody.children().length + 1;
        var html = '<tr><td>' + fileName + '</td>';
        html = html + "<td><div class='widget-toolbar' role='menu'><a href='#' class='btn btn-danger btn-xs' id='btnUploadDelete[" + index + "]'>"
        html = html + "<i class='fa fa-close'></i>" + dataFiles.lDelete + "</a></div></td></tr>"

        var inputFile = $('#inputsFile');
        var inputHtml = "<input name='fileUpload' id='fileToUpload[" + index + "]' type='file' class='btnAddUpload'/>";

        $(inputHtml).appendTo(inputFile);
        $(html).appendTo(tbody);

        $(this).hide();
        var inputAdd = document.getElementById('fileToUpload[' + index + ']');
        $(inputAdd).change(doReCreate);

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

            updateIndex(MaxIndex);
        });
    }

    function updateIndex(MaxIndex) {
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
                    id = id.replace(/[0-9]/g, index2);
                }

                input.attr('id', id);
                index2++;

                if (index2 == MaxIndex) {
                    input.show();
                }
            });
        });
    }

    function saveFiles() {
        $('#btnSaveFiles').hide();
        showLoading(dataFiles.processing);
        $('#frmFiles').submit();
    }

    function close() {
        if (dataFiles.urlReturn != '')
            window.location.href = dataFiles.urlReturn;
        else
            $("#fileModal").modal("hide");
    }
}
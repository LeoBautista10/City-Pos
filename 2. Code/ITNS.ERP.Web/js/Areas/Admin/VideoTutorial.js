'use strict';
$(start);

function start() {
    $('#Add').click(showModalAdd);
    $('#btnOK').click(addVideoData);
    $('#btnSave').click(save);
    $('.ProductionDataFile').change(UploadFile);
    $(".btnDeleteItemSale").click(deleteArticle);
    $(".integer").forceInteger();
}

function save() {
    showLoading(labels.processing);
    ///$('.infoReadOnly :input').prop('disabled', false);
    $("#btnSave").hide();
    $("#videoForm").submit();
}

function showModalAdd() {
   // $('#mdl_VideoTutorialsData').appendTo("body").modal().show();
    addVideoData();
}


function addVideoData() {
    //var Order = $("#MOrder").val();
    var Code = "";// $("#MCode").val();
    var Name = "";// $("#MName").val();
    var Description = "";//$("#MDescription").val();
    var Video = "";// $("#FileNameVideo").val();
    var Active = "";// $("#MActive").val();

    var tbody = $('#dtVideos tbody');
    var index = tbody.children().length;

    var html = htmlToAddVideoTutorials(
        index
        , (index+1)
        , Code
        , Name
        , Description
        , Video
        , Active
    );

    $(html).appendTo(tbody);
    $('.ProductionDataFile').change(UploadFile);
    $(".btnDeleteItemSale").click(deleteArticle);
    $(".integer").forceInteger();

  
}



function htmlToAddVideoTutorials(
     index
    , Order
    , Code
    , Name
    , Description
    , Video
    , Active
) {
    var html = "<tr>";

    html += '<td>';
    html += ' <input type="hidden" id="Items[' + index + '].InDB" name="Items[' + index + '].InDB" value="false">'
    html += '<input type="number" id="Items[' + index + '].Order" name="Items[' + index + '].Order" class="form-control text-center integer" value="' + Order + '" >';
    html += '</td>';
    html += '<td>';
    html += '<input   type="number" id="Items[' + index + '].Code" name="Items[' + index + '].Code" class="form-control integer"  value="' + Code + '">';
    html += '</td>';
    html += '<td>';
    html += '<input   type="text" id="Items[' + index + '].Name" name="Items[' + index + '].Name" class="form-control"  value="' + Name + '">';
    html += '</td>';
    html += '<td>';
    html += '<input type="text"  id="Items[' + index + '].Description" name="Items[' + index + '].Description" class="form-control"  value="' + Description + '">';
    html += '</td>';
    html += '<td>';
    

    html += '<div class="form-group form-group-sm" id="wrapper"><div id="image-holder"></div>';
    html += ' <div class="input-group" >';
    html += '<input type="text" id="Items[' + index + '].NameFile" class="form-control" readonly data-File="" />';
    html += '<div class="input-group-addon" style="background-color:#5cb85c;">';
    html += '<span class=" btn-upload" id="inputFileSales">';
    html += '<i class="fas fa-cloud-upload-alt fa-lg"></i>';
    html += '<input type="file" id="File" name="File" class="ProductionDataFile" />';
    html += '</span> ';
    html +='</div>';
    html += '</div>';
    html += '<span id="ImageVal" class="field-validation-error"></span>';
    html += '</div>';
    html += '</td>';
    html += '<td >';
    html += '<div class="RadioCheckboxStyle">';
    html += '<div class="radio">';
    html += '<input type="radio" id="YesActive[' + index + '].Active" name="Items[' + index + '].Active" class="form-control" value="true" checked="checked"> ';
    html += '<label for="YesActive[' + index + '].Active">'+ labels.Yes +'</label>';
    html += '<input type="radio" id="NoActive[' + index + '].Active" name="Items[' + index + '].Active" class="form-control" value="false"> ';
    html += '<label for="NoActive[' + index + '].Active">No</label>';
    html += '</div>';
    html += '</div>';

    //html += '<input type="checkbox"  id="Items[' + index + '].Active" name="Items[' + index + '].Active" class="form-control" checked ">';

    html += '</td>';
    html += '<td><button type="button"  class="btn btn-outline-danger btn-xs btnDeleteItemSale"><i class="far fa-trash-alt"></i></button> </td>'
    html += '</tr>';
    return html;
}

function deleteArticle(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();
    //SubtotalForArticle();
    updateIndexTableEvaluation();
}


function updateIndexTableEvaluation() {
    var index = 0;
    var tbody = $("#dtVideos tbody tr");

    //if (tbody.length <= 0)
        //$('#CustomerId').prop('disabled', false);

    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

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
        index++;
    });

}

function UploadFile(e) {
    
    var tr = $(this).parent().parent().parent().parent().parent().parent();

    if (!e.target.files) {
        $(this).val(null);
        hideLoading();
        return;
    }

    if (e.target.files.length === 0) {
        $(this).val(null);
        hideLoading();
        return;
    }
    var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);
    var extensionIsValid = false;
    var extensions = ['avi', 'mp4', 'mkw'];

    extensionIsValid = validateImage(fileExtension, extensions);

    if (!extensionIsValid) {
        $(this).val(null);
        $(tr).find("input[data-file]").val("");
        hideLoading();
        var msj = labels.OnlyFile;

        $.each(extensions, function (index, val) {
            msj += ', ' + val;
        });
        return alertModal(labels.fileExtensionError, msj, 'fa fa-times-circle');
    } else {
        $(tr).find("input[data-file]").val(fileName);
    }
    hideLoading();
}


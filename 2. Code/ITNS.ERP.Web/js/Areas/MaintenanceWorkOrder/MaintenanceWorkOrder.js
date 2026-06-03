'use strict';
$(start);

function start() {
    $('#btnSave').click(save);
    $('#btnAddComments').click(openModal);
    $('#btnModalSaveAdd').click(addComments);

    $('.btnAddUpload').change(doReCreateDirect);
    $('.btnDeleteEdit').click(deleteArticle);
    $('#ProcessId').change(getMachinebyPorcees);

    $('#myTabContent :input')
        .prop('readonly', false)
        .prop('disabled', false);

    $('#myTabContent :input').prop('disabled', true);
    switch (dataValues.Action) {
        case 'Create':
            $('.general-section :input').prop('disabled', false);
            $('input[type="file"]').prop('disabled', false);
            break;

        case 'Detail':
            $('.readonly-section :input').prop('disabled', true);
            $('.tecnicos-section :input').prop('disabled', true);
            $('.infoReadOnly :input').prop('disabled', true);
            break;

        case 'AddTecnico':
            $('.tecnicos-section :input').prop('disabled', false);
            break;
        case 'AddEvent':
            $('.operation-section :input').prop('disabled', false);
            $('#EventTypeEnum').prop('disabled', false);
            $('input[type="file"]').prop('disabled', false);

            switch (Number(dataValues.LastEventType)) {
                case EVENT_TYPES.PAUSE:

                    $('#btnSave').html("Reanudar");

                    $('#btnGeneric').hide();

                    $('#btnSave')
                        .off('click')
                        .on('click', function (e) {

                            e.preventDefault();

                            $('#EventTypeEnum').val(EVENT_TYPES.RESUME);

                            $('#MaintenanceForm').submit();
                        });

                    break;
                case EVENT_TYPES.START:
                default:

                    $('#btnSave').html("Pausar");

                    $('#btnGeneric')
                        .show()
                        .html("Cerrar");
                    $('#btnSave')
                        .off('click')
                        .on('click', function (e) {

                            e.preventDefault();

                            $('#EventTypeEnum').val(EVENT_TYPES.PAUSE);

                            $('#MaintenanceForm').submit();
                        });
                    $('#btnGeneric')
                        .off('click')
                        .on('click', function (e) {

                            e.preventDefault();

                            $('#EventTypeEnum').val(EVENT_TYPES.CLOSE);

                            $('#MaintenanceForm').submit();
                        });

                    break;
            }

            break;
        case 'ProcessEvaluation':
            $('.eval-section :input').prop('disabled', false);
            $('input[type="file"]').prop('disabled', false);
            break;
        case 'ApproveReview':
            $('.approvereview-section :input').prop('disabled', false);
            $('#ApproveOption').prop('disabled', false);
            $('input[type="file"]').prop('disabled', false);

            $('#btnSave')
                .show()
                .html("Aprobar")
                .off('click')
                .on('click', function (e) {

                    e.preventDefault();

                    // true = aprobar
                    $('#ApproveOption').val(true);

                    $('#MaintenanceForm').submit();
                });

     
            $('#btnGeneric')
                .show()
                .html("Retrabajo")
                .off('click')
                .on('click', function (e) {

                    e.preventDefault();

                    // false = retrabajo
                    $('#ApproveOption').val(false);

                    $('#MaintenanceForm').submit();
                });

            break;
        case 'Finish':
            $('.finish-section :input').prop('disabled', false);
            $('#btnSave').html("Finalizar");
            $('input[type="file"]').prop('disabled', false);
            break;

        default:
            break;
    }

    getMachinebyPorcees();

 
    var tabs = {
        1: '#general-tab',
        2: '#tech-tab',
        3: '#operation-tab',
        4: '#eval-tab',
        5: '#approvereview-tab',
        6: '#finish-tab',
        7: '#documentwarehouse-tab',
        8: '#images-tab',
        9: '#log-tab'
    };

    var tab = parseInt(dataValues.Tab);

    
    if (!tab || !tabs[tab]) {
        tab = 1;
    }

   
    $(tabs[tab]).tab('show');
}

function save() {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#MaintenanceForm').submit();
}

function getMachinebyPorcees() {
    $('#MachineId').html('');
    var group = $('#ProcessId').val();
    if (group === null || group === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetMachineByProcessId
        , method: 'POST'
        , cache: false
        , data: { ProcessId: group }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#MachineId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#MachineId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.Machine !== '0')
            $('#MachineId').val(dataValues.Machine).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}


function openModal() {
    clean();
    $('#LogModal').appendTo('body').modal('show');
}

function clean() {
    $('#modalStatus').val(null).change();
    $('#modalComments').val(null);

    cleanSpan();
}

function cleanSpan() {
    $('#spanStatus').hide();
    $('#spanComments').hide();
}

function addComments() {
    cleanSpan();

    var model = {
        Id: dataValues.Id
        , Status: $('#modalStatus').val()
        , Comments: $('#modalComments').val()
    };

    if (!validations(model))
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.AddComments
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        if (data === 2) {
            alertModal(labels.error, labels.MaintenanceError1, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        window.location.href = window.location.pathname;

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function validations(model) {
    var isValid = true;

    if (model.Status === null && model.Status === '') {
        $('#modalStatus').show();
        isValid = true;
    }

    if (model.Comments === null && model.Comments === '') {
        $('#spanComments').show();
        isValid = true;
    }

    return isValid;
}

//upload files
function doReCreateDirect(e) {
    if (!e.target.files)
        return;

    var files = e.target.files;
    var fileName = files[0].name;
    var fileExtension = fileName.substr(fileName.length - 4);
    var fileExtensionLong = fileName.substr(fileName.length - 5);
    var extensionIsValid = false;

    var tbody = $('#selectedFiles tbody');
    var index = tbody.children().length + 1;
    var html = '<tr><td>' + fileName + '</td>';
    html = html + "<td><div class='widget-toolbar' role='menu'><a href='#' class='btn btn-danger btn-xs' id='btnUploadDelete[" + index + "]'>";
    html = html + "<i class='fa fa-close'></i>" + "Eliminar" + "</a></div></td></tr>";

    var inputFile = $('#inputsFile');
    var inputHtml = "<input name='fileUpload' id='fileToUpload[" + index + "]' type='file' class='btnAddUpload'/>";

    $(inputHtml).appendTo(inputFile);
    $(html).appendTo(tbody);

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

        updateIndexDirect(MaxIndex);
    });
}

function updateIndexDirect(MaxIndex) {
    var index = 1;
    var tbody = $('#selectedFiles tbody tr');

    $.each(tbody, function (a, b) {
        var c = $(b);
        c.find('a').each(function (i, element) {
            var a = $(element);

            var id = a.attr('id');

            if (id !== undefined) {
                id = id.replace(/\d+/g, index);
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
                id = id.replace(/\d+/g, index2);
            }

            input.attr('id', id);
            index2++;

            if (index2 === MaxIndex) {
                input.show();
            }
        });
    });
}



function configRequiredDate() {
    var date = new Date(dataValues.StartRequiredDate);

    $('.input-group.date.todayConfig').datepicker({
        autoclose: true
        , language: Language
        , format: 'yyyy-mm-dd'
    });

    $(".input-group.date.todayConfig").datepicker('setStartDate', date);
}

function changeOrderReference() {
    var OrderReference = $('input[name="OrderReference"]:checked').val();
    if (OrderReference === "True")
        $('.divReference').show();
    else {
        $('.divReference').hide();
        $('#Reference').val('');
        $('#SaleId').val('');
        $('#Customer').val('');
    }
}

function changeReference() {
    var model = {
        Sale: $('#Reference').val()
    };

    if (model.Sale !== null && model.Sale !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.ValidateSale
            , method: 'POST'
            , cache: false
            , data: model
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            if (data === 2) {
                alertModal(labels.error, labels.RequisitionError3, 'fa fa-times-circle');
                $('#Reference').val('');
                $('#SaleId').val('');
                $('#Customer').val('');
                hideLoading();
                return;
            }

            $('#SaleId').val(data.Id);
            $('#Customer').val(data.Customer);

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
    else {
        $('#Reference').val('');
        $('#SaleId').val('');
        $('#Customer').val('');
    }
}

function changeLocationId() {
    $('#DepartmentId').html('');
    var model = {
        LocationId: $('#LocationId').val()
    };

    if (model.LocationId === null || model.LocationId === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDepartments
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        //$('#DepartmentId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#DepartmentId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.DepartmentId !== null && dataValues.DepartmentId !== '')
            $('#DepartmentId').val(dataValues.DepartmentId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function changeGroup() {
    $('#modalArticleId').html('');
    var model = {
        GroupId: $('#GroupId').val()
    };

    $('#divOpenModal').hide();

    if (model.GroupId === null || model.GroupId === '')
        return;

    var request = $.ajax({
        url: urls.GetArticlesByGroup
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#modalArticleId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#modalArticleId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.Action === 'Detail' || dataValues.Action === 'Authorization')
            $('#divOpenModal').hide();
        else
            $('#divOpenModal').show();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function changeCheckManual() {
    var checked = document.getElementById('checkManual').checked;
    if (checked) {
        $('#divModalArticle').hide();
        $('#modalManualArticle').show();
        $('#divModalUnitOfMeasure').show();
        $('#modalUnitCost').prop('readonly', false);
    }
    else {
        $('#divModalArticle').show();
        $('#modalManualArticle').hide();
        $('#divModalUnitOfMeasure').hide();
        $('#modalUnitCost').prop('readonly', true);
    }

}

function changeModalArticleId() {
    var model = {
        ArticleId: $('#modalArticleId').val()
    };

    $('#modalArticleCode').val(null);
    $('#modalArticleName').val(null);
    $('#modalArticleUnitOfMeasure').val(null);
    $('#modalUnitCost').val(null);

    if (model.ArticleId === null || model.ArticleId === '')
        return;

    $('#btnModalAddArticle').hide();

    var request = $.ajax({
        url: urls.GetInfoArticle
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#modalArticleCode').val(data.Code);
        $('#modalArticleName').val(data.Name);
        $('#modalArticleUnitOfMeasure').val(data.UnitOfMeasure);
        $('#modalUnitCost').val(data.AverageCost);

        $('#btnModalAddArticle').show();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function addArticle() {
    cleanSpan();

    var ArticleId = $('#modalArticleId').val();
    var ArticleCode = $('#modalArticleCode').val();
    var ArticleName = $('#modalArticleName').val();
    var modalArticleUnitOfMeasure = $('#modalArticleUnitOfMeasure').val();
    var ManualArticle = $('#modalManualArticle').val();
    var UnitOfMeasureId = $('#modalUnitOfMeasure').val();
    var UnitOfMeasure = $('#modalUnitOfMeasure option:selected').text();
    var Quantity = $('#modalQuantity').val();
    var UnitCost = $('#modalUnitCost').val();
    var Observations = $('#modalObservations').val();

    if (!validationAddArticle(ArticleId, ManualArticle, UnitOfMeasureId, Quantity))
        return;

    showLoading(labels.processing);

    var tbody = $('#dtArticle tbody');
    var index = tbody.children().length;
    var html = htmlToAdd(index, ArticleId, ArticleCode, ArticleName, modalArticleUnitOfMeasure, ManualArticle, UnitOfMeasureId, UnitOfMeasure, Quantity, UnitCost, Observations);

    $(html).appendTo(tbody);

    $('.btnDeleteArticle').click(deleteArticle);

    $('#ArticleModal').modal('hide');
    clean();
    setTimeout(function () {
        $('#ArticleModal').appendTo('body').modal('show');
    }, 500);

    $('#GroupId').prop('disabled', true);

    hideLoading();
}

function validationAddArticle(ArticleId, ManualArticle, UnitOfMeasureId, Quantity) {
    var valid = true;
    var checked = document.getElementById('checkManual').checked;
    if (checked) {
        if (ManualArticle === null || ManualArticle === '') {
            valid = false;
            $('#spanModalArticle').show();
        }

        if (UnitOfMeasureId === null || UnitOfMeasureId === '') {
            valid = false;
            $('#spanModalUnitOfMeasure').show();
        }
    }
    else {
        if (ArticleId === null || ArticleId === '') {
            valid = false;
            $('#spanModalArticle').show();
        }
    }

    if (Quantity === null || Quantity === '' || Quantity === '0') {
        valid = false;
        $('#spanModalQuantity').show();
    }

    if (!ExistArticle(ArticleId)) {
        valid = false;
        $('#spanExist').show();
    }

    return valid;
}

function ExistArticle(ArticleId) {
    var valid = true;
    var tr = $('#dtArticle tbody tr');

    $.each(tr, function (i, e) {
        var _ArticleId = $(e).find('input[data-ArticleId]').val();
        if (ArticleId === _ArticleId) {
            valid = false;
            return false;
        }
    });

    return valid;
}

function htmlToAdd(index, ArticleId, ArticleCode, ArticleName, modalArticleUnitOfMeasure, ManualArticle, UnitOfMeasureId, UnitOfMeasure, Quantity, UnitCost, Observations) {
    var html = '';
    var checked = document.getElementById('checkManual').checked;
    if (checked) {
        html += '<tr><input type="hidden" name="Item[' + index + '].ArticleId" value="-1" data-ArticleId="" />';
        html += '<input type="hidden" name="Item[' + index + '].Manual" value="True" />';
        html += '<td><input type="hidden" name="Item[' + index + '].Code" value="' + labels.Manual + '" />';
        html += labels.Manual + '</td>';
        html += '<td><input type="hidden" name="Item[' + index + '].Name" value="' + ManualArticle + '" />';
        html += ManualArticle + '</td>';
        html += '<td><input type="hidden" name="Item[' + index + '].UnitOfMeasureId" value="' + UnitOfMeasureId + '" />';
        html += '<input type="hidden" name="Item[' + index + '].UnitOfMeasure" value="' + UnitOfMeasure + '" />';
        html += UnitOfMeasure + '</td>';
        html += '<td><input type="number" name="Item[' + index + '].Quantity" value="' + Quantity + '" class="form-control text-right numeric" />';
        html += '</td>';
        html += '<td><input type="number" name="Item[' + index + '].UnitCost" value="' + UnitCost + '" class="form-control text-right numeric" />';
        html += '</td>';
    }
    else {
        html += '<tr><input type="hidden" name="Item[' + index + '].ArticleId" value="' + ArticleId + '" data-ArticleId="" />';
        html += '<input type="hidden" name="Item[' + index + '].Manual" value="False" />';
        html += '<td><input type="hidden" name="Item[' + index + '].Code" value="' + ArticleCode + '" />';
        html += ArticleCode + '</td>';
        html += '<td><input type="hidden" name="Item[' + index + '].Name" value="' + ArticleName + '" />';
        html += ArticleName + '</td>';
        html += '<td><input type="hidden" name="Item[' + index + '].UnitOfMeasureId" value="-1" />';
        html += '<input type="hidden" name="Item[' + index + '].UnitOfMeasure" value="' + modalArticleUnitOfMeasure + '" />';
        html += modalArticleUnitOfMeasure + '</td>';
        html += '<td><input type="number" name="Item[' + index + '].Quantity" value="' + Quantity + '" class="form-control text-right numeric" />';
        html += '</td>';
        html += '<td><input type="number" name="Item[' + index + '].UnitCost" value="' + UnitCost + '" class="form-control text-right numeric" readonly />';
        html += '</td>';
    }

    html += '<td><textarea name="Item[' + index + '].Observations" rows="1" cols="1" class="form-control">' + Observations + '</textarea>';
    html += '</td>';
    html += '<td>';
    html += '<a href="#" class="btn btn-outline-danger btn-xs btnDeleteArticle">';
    html += '<i class="far fa-trash-alt"></i></a>';
    html += '</td>';
    html += '</tr>';

    return html;
}

function deleteArticle(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();

    updateIndexTableArticle();
}

function updateIndexTableArticle() {
    var index = 0;
    var tbody = $("#dtArticle tbody tr");

    $.each(tbody, function (a, b) {
        var tr = $(b);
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
        index++;
    });
}

$('.week').datepicker({
    format: 'yyyy-mm-dd',
    autoclose: true,
    startDate: new Date(),
    todayHighlight: true
});
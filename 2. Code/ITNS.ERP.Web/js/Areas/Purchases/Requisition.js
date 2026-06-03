'use strict';
$(start);

function start() {
    $('#btnSave').click(save);
    $('#btnOpenModal').click(openModal);
    $('#btnModalAddArticle').click(addArticle);
    $('#LocationId').change(changeLocationId);
    $('#GroupId').change(changeGroup);
    $('#modalArticleId').change(changeModalArticleId);
    $('#checkManual').change(changeCheckManual);
    $('input[name="OrderReference"]').change(changeOrderReference);
    $('#Reference').change(changeReference);
    $('.btnAddUpload').change(doReCreateDirect);
    $('#modalUnitOfMeasure').change(modalUnitOfMeasureChange);

    changeOrderReference();
    changeLocationId();
    changeGroup();
    configRequiredDate();

    $('.btnDeleteArticle').click(deleteArticle);
    $('.btnDeleteEdit').click(deleteArticle);
    
    if (dataValues.ForClone === 'True')
        $('#GroupId').prop('disabled', true);

    if (dataValues.Action === 'Edit')
        $('#GroupId').prop('disabled', true);

    if (dataValues.Action === 'Detail' || dataValues.Action === 'Authorization') {
        $('.infoReadOnly :input').prop('disabled', true);
        $('#divOpenModal').hide();
    }
    $('#th_SuggestedPrice').hide();
    $('#col_SuggestedPrice').hide();


 
}

function save() {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#GroupId').prop('disabled', false);
    $('.infoReadOnly :input').prop('disabled', false);
    $('#RequisitionForm').submit();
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
    html = html + "<td><div class='widget-toolbar' role='menu'><a href='#' class='btn btn-outline-danger btn-xs' id='btnUploadDelete[" + index + "]'>";
    html = html + "<i class='far fa-trash-alt' title=" + labels.Delete + "></i>" + "</a></div></td></tr>";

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
                id = id.replace(/\d+/g, index);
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
        ,format: 'yyyy-mm-dd'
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
        SaleFolio: $('#Reference').val()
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

function openModal() {
    clean();
    $('#ArticleModal').appendTo('body').modal('show');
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
        ,method: 'POST'
        ,cache: false
        ,data: model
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
                ,text: item.Text
            }));
        });


        if (data.length <= 1) {
            if ((dataValues.isThisUserAdmin === "false" || dataValues.isThisUserAdmin === "False") && (dataValues.disableDepartament === "true" || dataValues.disableDepartament === "True"))
                $('#DepartmentId').prop('disabled', true);
        }

        if (dataValues.DepartmentId !== null && dataValues.DepartmentId !== '') {
            $('#DepartmentId').val(dataValues.DepartmentId).change();

            if (dataValues.isThisUserAdmin === "false" && dataValues.disableDepartament === "true")
                $('#DepartmentId').prop('disabled', true);
        }

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function changeGroup() {
    $('#modalArticleId').html('');
    GetSuggestPriceOnRequestByGroup();
    GetItemsByGroup();
}

function GetSuggestPriceOnRequestByGroup() {
    var model = {
        GroupId: $('#GroupId').val()
    };

    $('#divOpenModal').hide();

    if (model.GroupId === null || model.GroupId === '')
        return;

    var request = $.ajax({
        url: urls.GetSuggestPriceOnRequestByGroup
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

        $('#SuggestedPriceByGroup').val(data);

        if (data == true) {
            $('#col_UnitOfMeasure').removeClass("col-md-12");
            $('#col_UnitOfMeasure').addClass("col-md-6");
            $('#col_SuggestedPrice').show();
            $('#th_SuggestedPrice').show();
        } else {
            $('#col_UnitOfMeasure').removeClass("col-md-6");
            $('#col_UnitOfMeasure').addClass("col-md-12");
            $('#col_SuggestedPrice').hide();
            $('#th_SuggestedPrice').hide();
        }
        
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
function GetItemsByGroup() {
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
        //$('#divModalUnitOfMeasure').show();
        $('#modalUnitCost').prop('readonly', false);
    }
    else {
        $('#divModalArticle').show();
        $('#modalManualArticle').hide();
        //$('#divModalUnitOfMeasure').hide();
        $('#modalUnitCost').prop('readonly', true);
    }
        
}

function changeModalArticleId() {
    var model = {
        ArticleId: $('#modalArticleId').val()
    };
    $('#modalUnitOfMeasure').html('');
    $('#modalArticleCode').val(null);
    $('#modalArticleName').val(null);
    $('#modalArticleUnitOfMeasure').val(null);
    $('#modalUnitCost').val(null);

    if (model.ArticleId === null || model.ArticleId === '')
        return;

    showLoading(labels.processing);
    $('#btnModalAddArticle').hide();

    var request = $.ajax({
        url: urls.GetInfoArticle
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        if (data.ConversionsUnitMeasurement !== "" && data.ConversionsUnitMeasurement !== null) {
            $.each(data.ConversionsUnitMeasurement, function (index, value) {
                $('#modalUnitOfMeasure').append($('<option>', {
                    value: value.Value
                    , text: value.Text
                    , Selected: value.Selected
                }));
            });
        }

        $('#modalArticleCode').val(data.Code);
        $('#modalArticleName').val(data.Name);
        $('#modalArticleUnitOfMeasure').val(data.UnitOfMeasure);
        $('#modalUnitCost').val(data.AverageCost);

        $('#btnModalAddArticle').show();
        hideLoading();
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
    var SuggestedPrice = $('#modalSuggestedPrice').val();
    var CostCenterId = $('#modalCostCenterId').val();


    if (!validationAddArticle(ArticleId, ManualArticle, UnitOfMeasureId, Quantity))
        return;

    showLoading(labels.processing);

    var tbody = $('#dtArticle tbody');
    var index = tbody.children().length;
    var html = htmlToAdd(index, ArticleId, ArticleCode, ArticleName, modalArticleUnitOfMeasure, ManualArticle, UnitOfMeasureId, UnitOfMeasure, Quantity, UnitCost, Observations, SuggestedPrice, CostCenterId);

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

function htmlToAdd(index, ArticleId, ArticleCode, ArticleName, modalArticleUnitOfMeasure, ManualArticle, UnitOfMeasureId, UnitOfMeasure, Quantity, UnitCost, Observations, SuggestedPrice, CostCenterId) {
    var html = '';
    var checked = document.getElementById('checkManual').checked;
    var suggestedPriceBygroup = $('#SuggestedPriceByGroup').val();
    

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
        html += '<td><input type="hidden" name="Item[' + index + '].Name" value="' + ArticleName + ' | ' + modalArticleUnitOfMeasure +'" />';
        html += ArticleName + ' | ' + modalArticleUnitOfMeasure  + '</td>';
        html += '<td><input type="hidden" name="Item[' + index + '].UnitOfMeasureId" value="' + UnitOfMeasureId + '" />';
        html += '<input type="hidden" name="Item[' + index + '].UnitOfMeasure" value="' + UnitOfMeasure + '" />';
        html += UnitOfMeasure + '</td>';
        html += '<td><input type="number" name="Item[' + index + '].Quantity" value="' + Quantity + '" class="form-control text-right numeric" />';
        html += '</td>';
        html += '<td><input type="number" name="Item[' + index + '].UnitCost" value="' + UnitCost + '" class="form-control text-right numeric" readonly />';
        html += '</td>';
        if (suggestedPriceBygroup === true || suggestedPriceBygroup === "True" || suggestedPriceBygroup === "true") {
            html += '<td><input type="number" name="Item[' + index + '].SuggestPrice" value="' + SuggestedPrice + '" class="form-control text-right numeric"  />';
            html += '</td>';
        }

        if (dataValues.CostCenterActive === 'True' || dataValues.CostCenterActive === 'true' || dataValues.CostCenterActive === true) {

            html += '<td>';
            
            html += '<input type="hidden" name="Item[' + index + '].CostCenterActive" value="True" />';
            html += '<select id="Item[' + index + '].CostCenterId" name="Item[' + index + '].CostCenterId" data-CostCenterId="" class="form-control comboBox CostCenter_cbx">';
            html += '<option value = "" selected> ' + labels.select + '</option>';
            $.each(JSON.parse(dataValues.lst_Costcenter), function (index, data) {
                if (data.Value === CostCenterId)
                    html += '<option value = "' + data.Value + '" selected> ' + data.Text + '</option>';
                else
                    html += '<option value = "' + data.Value + '" > ' + data.Text + '</option>';
            });
            html += '</select > ';
            html += '</td>';
        } else {
            html += '<input type="hidden" name="Item[' + index + '].CostCenterActive" value="False" />';
        }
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
                id = id.replace(/\d+/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/\d+/g, index);
            }

            input.attr('id', id).attr('name', name);
        });

        tr.find('textarea').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/\d+/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/\d+/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
        index++;
    });
}

function clean() {
    document.getElementById('checkManual').checked = false;
    changeCheckManual();
    $('#modalArticleId').val(null).change();
    $('#modalArticleCode').val(null);
    $('#modalArticleName').val(null);
    $('#modalArticleUnitOfMeasure').val(null);
    $('#modalManualArticle').val(null);
    $('#modalUnitOfMeasure').val(1).change();
    $('#modalQuantity').val(1);
    $('#modalUnitCost').val(null);
    $('#modalObservations').val(null);
    $('#modalSuggestedPrice').val('');

    cleanSpan();
}

function cleanSpan() {
    $('#spanExist').hide();
    $('#spanModalArticle').hide();
    $('#spanModalUnitOfMeasure').hide();
    $('#spanModalQuantity').hide();
}

function modalUnitOfMeasureChange() {
    var UM = $('#modalUnitOfMeasure').val();
    var Article = $('#modalArticleId').val();

    if (UM === "" || UM === null || Article === "" || Article === null)
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetArticleCost
        , method: 'POST'
        , cache: false
        , data:
        {
            ArticleId: Article,
            ConversionUM_Id: UM
        }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        
        $('#modalUnitCost').val(data);
        hideLoading();
    });+

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
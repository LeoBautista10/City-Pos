'use strict';
$(start);

function start() {
    $('#btnSave').click(save);
    $('#btnOpenModal').click(openModal);
    $('#btnModalAddArticle').click(addArticle);
    $('#LocationId').change(changeLocation);
    $('#WarehouseId').change(changeWarehouse);

    $('.btnDeleteArticle').click(deleteArticle);

    changeLocation();
    changeWarehouse();

    if (dataValues.Action === 'Detail') {
        $('.infoReadOnly :input').prop('disabled', true);
        $('#divOpenModal').hide();
    }
    if (dataValues.Action === 'Edit') {
        $('.infoReadOnly :input').prop('disabled', true);
        $('#divOpenModal').hide();
        $('.infoRead').prop('disabled', false);
    }
}

function save() {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#WarehouseId').prop('disabled', false);
    $('.infoReadOnly :input').prop('disabled', false);
    $('#DocumentWarehouseForm').submit();
}

function changeLocation() {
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

        if (dataValues.DepartmentId !== null && dataValues.DepartmentId !== '')
            $('#DepartmentId').val(dataValues.DepartmentId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function changeWarehouse() {
    $('#modalArticleId').html('');
    var model = {
        Warehouse: $('#WarehouseId').val()
    };

    if (model.Warehouse === null || model.Warehouse === '')
        $('#divOpenModal').hide();
    else {
        $('#divOpenModal').show();

        var request = $.ajax({
            url: urls.GetWarehouseItem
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

            $('#modalArticleId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#modalArticleId').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));
            });
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
        
}

function openModal() {
    clean();
    $('#ArticleModal').appendTo('body').modal('show');
}

function clean() {
    $('#modalArticleId').val(null).change();
    $('#modalQuantity').val(null);
    $('#modalObservations').val(null);

    cleanSpan();
}

function cleanSpan() {
    $('#spanExist').hide();
    $('#spanArticleId').hide();
    $('#spanQuantity').hide();
    $('#spanObservations').hide();
}

function addArticle() {
    cleanSpan();

    var ArticleId = $('#modalArticleId').val();
    var Article = $('#modalArticleId option:selected').text();
    var Quantity = $('#modalQuantity').val();
    var Observations = $('#modalObservations').val();

    if (!validationAddArticle(ArticleId, Quantity))
        return;

    showLoading(labels.processing);

    var tbody = $('#dtArticle tbody');
    var index = tbody.children().length;
    var html = htmlToAdd(index, ArticleId, Article, Quantity, Observations);

    $(html).appendTo(tbody);

    $('.btnDeleteArticle').click(deleteArticle);

    $('#ArticleModal').modal('hide');
    clean();
    setTimeout(function () {
        $('#ArticleModal').appendTo('body').modal('show');
    }, 500);

    $('#WarehouseId').prop('disabled', true);

    hideLoading();
}

function validationAddArticle(ArticleId, Quantity) {
    var valid = true;

    if (ArticleId === null || ArticleId === '') {
        valid = false;
        $('#spanArticleId').show();
    }

    if (Quantity === null || Quantity === '' || Quantity === '0') {
        valid = false;
        $('#spanQuantity').show();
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

function htmlToAdd(index, ArticleId, Article, Quantity, Observations) {
    var html = '';
    html += '<tr><td>';
    html += '<input type="hidden" name="Item[' + index + '].ArticleId" value="' + ArticleId + '" data-ArticleId="" />';
    html += '<input type="hidden" name="Item[' + index + '].Article" value="' + Article + '" />';
    html += Article + '</td>';
    html += '<td><input type="number" name="Item[' + index + '].Quantity" value="' + Quantity + '" class="form-control text-right numeric" />';
    html += '</td>';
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




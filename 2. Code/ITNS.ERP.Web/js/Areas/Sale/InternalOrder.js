'use stric';
$(start);

function start() {
    $('#btnOpenModalArticle').click(openArticles);
    $('#btnModalAddArticle').click(addArticle);
    $('#btnSave').click(save);

    $('#cmbArticles').change(changeCmbArticles);
    $('#CustomerId').change(GetArticles);
    $('#WarehouseId').change(changeWarehouse);

    if (dataValues.Action === 'CreateInternalOrder' || dataValues.Action === 'EditInternalOrder') {
        changeWarehouse();
        disabledWarehouseCustomer();

        $('.btnDeleteArticle').click(deleteArticle);
    }   

    if (dataValues.Action === 'DetailInternalOrder' || dataValues.Action === 'AuthorizeInternalOrder')
        $('.infoReadOnly :input').prop('disabled', true);
}

function changeWarehouse() {
    var Warehouse = $('#WarehouseId').val();
    if (Warehouse !== null && Warehouse !== '')
        $('#btnOpenModalArticle').show();
    else
        $('#btnOpenModalArticle').hide();

    GetArticles();
}

function disabledWarehouseCustomer() {
    var tbody = $('#dtArticle tbody');
    var index = tbody.children().length;

    if (index > 0) {
        $('#WarehouseId').prop('disabled', true);
        $('#CustomerId').prop('disabled', true);
    }
}

function GetArticles() {
    var model = {
        CustomerId: $('#CustomerId').val()
        ,WarehouseId: $('#WarehouseId').val()
    };

    if (model.WarehouseId !== null && model.WarehouseId !== '') {
        $('#cmbArticles').html('');

        var request = $.ajax({
            url: urls.GetInternalOrderArticles
            ,method: 'POST'
            ,data: model
            ,cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }


            $('#cmbArticles').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#cmbArticles').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                    ,Selected: item.Selected
                }));
            });

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function openArticles() {
    cleanModal();

    $('#modalArticles').appendTo('body').modal('show');
}

function cleanModal() {
    $('#cmbArticles').val('').change();
    $('#UnitMeasureId').html('');
    $('#Quantity').val('');
    $('#DateRequiredModal').val('');
    $('#Comments').val('');

    $('#spancmbArticles').hide();
    $('#spanUnitMeasureId').hide();
    $('#spanQuantity').hide();
    $('#spanDateRequiredModal').hide();

}

function changeCmbArticles() {
    var val = $("#cmbArticles").val();
    $('#UnitMeasureId').html('');
    if (val !== null && val !== '') {
        getUnitMeasurement(val);
    }
}

function getUnitMeasurement(Id) {
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetUnitMeasurement
        ,method: 'POST'
        ,data: { Id: Id }
        ,cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }


        $('#UnitMeasureId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#UnitMeasureId').append($('<option>', {
                value: item.Value
                ,text: item.Text
                ,Selected: item.Selected
            }));
        });

        $("#UnitMeasureId").prop('disabled', true);
        
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function addArticle() {
    var model = {
        ArticleId: $('#cmbArticles').val()
        ,Article: $('#cmbArticles option:selected').text()
        ,UnitMeasureId: $('#UnitMeasureId').val()
        ,UnitOfMeasure: $('#UnitMeasureId option:selected').text()
        ,Quantity: $('#Quantity').val()
        ,RequiredDate: $('#DateRequiredModal').val()
        ,Comments: $('#Comments').val()
    };

    if (!modalValidation(model))
        return;

    var tbody = $('#dtArticle tbody');
    var index = tbody.children().length;

    var html = htmlToAdd(index, model);
    $(html).appendTo(tbody);

    $('#modalArticles').modal('hide');
    cleanModal();
    configDate();
    $(".numeric").forceNumeric();
    $('.btnDeleteArticle').click(deleteArticle);

    $('#WarehouseId').prop('disabled', true);
    $('#CustomerId').prop('disabled', true);

    setTimeout(function () {
        $("#modalArticles").appendTo("body").modal("show");
    }, 500);
}

function modalValidation(model) {
    var isValid = true;
    
    if (model.ArticleId !== null && model.ArticleId !== '')
        $('#spancmbArticles').hide();
    else {
        $('#spancmbArticles').show();
        isValid = false;
    }

    if (model.UnitMeasureId !== null && model.UnitMeasureId !== '')
        $('#spanUnitMeasureId').hide();
    else {
        $('#spanUnitMeasureId').show();
        isValid = false;
    }

    if (model.Quantity !== null && model.Quantity !== '')
        $('#spanQuantity').hide();
    else {
        $('#spanQuantity').show();
        isValid = false;
    }

    if (model.RequiredDate !== null && model.RequiredDate !== '')
        $('#spanDateRequiredModal').hide();
    else {
        $('#spanDateRequiredModal').show();
        isValid = false;
    }

    return isValid;
}

function htmlToAdd(index, model) {
    var html = '<tr>';
    html += '<td>';
    html += '<input type="hidden" name="Item[' + index + '].ArticleId" value="' + model.ArticleId + '" />';
    html += '<input type="hidden" name="Item[' + index + '].Article" value="' + model.Article + '" />';
    html += model.Article;
    html += '</td>';
    html += '<td>';
    html += '<input type="hidden" name="Item[' + index + '].UMId" value="' + model.UnitMeasureId + '" />';
    html += '<input type="hidden" name="Item[' + index + '].UM" value="' + model.UnitOfMeasure + '" />';
    html += model.UnitOfMeasure;
    html += '</td>';
    html += '<td>';
    html += '<input type="number" name="Item[' + index + '].Quantity" class="form-control text-right numeric" step="0.01" value="' + model.Quantity + '" />';
    html += '</td>';
    html += '<td>';
    html += ' <div class="input-group date today" >';
    html += '<input type="text" readonly="readonly" name="Item[' + index + '].RequiredDate" class="form-control"  value="' + model.RequiredDate + '" />';
    html += '<div class="input-group-append add-on"><span class="input-group-text"><i class="far fa-calendar-alt"></i></span></div></div >';
    html += '</td>';
    html += '<td>';
    html += '<textarea rows="1" cols="1" name="Item[' + index + '].Comments" class="form-control">' + model.Comments + '</textarea>';
    html += '</td>';
    html += '<td>';
    html += '<button type="button" class="btn btn-outline-danger btn-xs btnDeleteArticle">';
    html += '<i class="far fa-trash-alt"></i></button>';
    html += '</td>';
    html += '</tr>';

    return html;
}

function configDate() {
    var date = new Date();

    $('.input-group.date.today').datepicker({
        autoclose: true
        , language: Language
        ,format: 'yyyy-mm-dd'
    });

    $(".input-group.date.today").datepicker('setStartDate', date);
}

function deleteArticle(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();

    updateIndexTableArticle();
}

function updateIndexTableArticle() {
    var index = 0;
    var tbody = $('#dtArticle tbody tr');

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

        tr.find('select').each(function (i, element) {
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

function save() {
    showLoading(labels.processing);
    $('.infoReadOnly :input').prop('disabled', false);
    $('#WarehouseId').prop('disabled', false);
    $('#CustomerId').prop('disabled', false);

    $('#InternalOrderForm').submit();
}
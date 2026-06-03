'use strict';
$(start);

function start() {



    $('#btnSave').click(save);
    $('#btnOpenModalAgreement').click(openModalAgreement);
    document.getElementById('btnModalAddAgreement').onclick = function () { addAgreement(); };
    $('.btnDeleteAgreement').click(deleteAgreement);

    $('#GroupId').change(changeGroup);
    $('#SubgroupId').change(changeSubGroup);
    $('#modalExpirest').change(changeModalExpirest);
    $('.Expire').change(changeTableExpirest);
    $('.priceActive').change(changeActivePrice);
    $('#TypeProduct').val(dataValues.TypeProduct).trigger('change');
    $('#TypeProduct').change(changeTypeProduct);

    $('input[name="Inventory"]').change(changeInventory);

    if (dataValues.Action === "Edit") {
        $('#AverageCost').prop("disabled", true);
        if (dataValues.Branch === "True") {
            $('#Code').prop("disabled", true);
        }
    }

    if (dataValues.Action === "Detail") {
        $('.infoReadOnly :input').prop("disabled", true);
        
        $('#btnSave').remove();
    }

    if (dataValues.Action === "EditM") {
        $('.infoReadOnly :input').prop("disabled", true);
        $('.fileToUploadValidationTypeProyect').prop("disabled", false);
        $('#Name').prop("disabled", false);
        $('#NameUS').prop("disabled", false);
        $('#Description').prop("disabled", false);
        $('#DescriptionUS').prop("disabled", false);
        
    }

   
    $('#ProductSpecificationIds').val(dataValues.ProductSpecificationIds).change();
    $('#SAT_CustomsUnitOfMeasureId').change(changeCustomsUnitOfMeasureId);
    $('#ValueTaxesIds').val(dataValues.Taxes).change();
    changeCustomsUnitOfMeasureId();

    $('#divKit').hide();
    changeGroup();
    changeSubGroup();
    changeInventory();
    getProviders();
    configAgreementDates();
    configGroupPrice();
    changeTypeProduct();

    if (dataValues.Action == "Edit" && dataValues.ArticlePrice == 'False')
        $('.cardPrice :input').prop('disabled', true);

    $('.btn_dowload_img').prop('disabled', false);
    $('.btn_delete_img').prop('disabled', false);

    $('.btn_dowload_pdf').prop('disabled', false);
    $('.btn_delete_pdf').prop('disabled', false);

    $('#SafetyStock_col').hide();
    $('.SafetyStock').change(safetyStock);
    safetyStock();
    $('#UnitOfMeasureId').change(unitOfMeasureChange);
    unitOfMeasureChange();
    $('.btnDeleteArticle').click(deleteArticle);
    $('.HazardousMaterial').change(hazardousMaterialChange)
    hazardousMaterialChange();
    LoadIcon();

    $('#ProviderBarCodesId').val(dataValues.ProviderBarCodes).change();

}

function changeGroup() {
    $('#SubgroupId').html('');
    var group = $('#GroupId').val();
    if (group === null || group === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetSubgroupByGroup
        ,method: 'POST'
        ,cache: false
        ,data: { GroupId: group }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#SubgroupId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#SubgroupId').append($('<option>', {
                value: item.Value
                ,text: item.Text
            }));
        });

        if (dataValues.subgroup !== '0')
            $('#SubgroupId').val(dataValues.subgroup).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}


function changeSubGroup() {
    $('#ThirdgroupId').html('');
    var group = $('#SubgroupId').val();
    if (group === null || group === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetThirdGroupBySubGroup
        , method: 'POST'
        , cache: false
        , data: { SubGroupId: group }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#ThirdgroupId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#ThirdgroupId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.subgroup !== '0')
            $('#ThirdgroupId').val(dataValues.thirdgroup).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function save() {
    showLoading(labels.processing);
    GetJson();

    if (dataValues.Action === "EditM") {
        $('.infoReadOnly :input').prop("disabled", false);
    }
    $('.HeightResize :input').prop('disabled', false);
    $('.Inventory :input').prop('disabled', false);
    $('#AverageCost').prop('disabled', false);
    $('.groupPrice').prop('disabled', false);
    $('#btnSave').hide();
    $('#articleForm').submit();
}
 

function changeInventory() {
    var inventory = $('input[name="Inventory"]:checked').val();

    if (inventory === "False") {
        $('.Inventory :input').prop("disabled", true);

        document.getElementById("Lot_false").checked = true;
        document.getElementById("Serialized_false").checked = true;
        document.getElementById("Expire_false").checked = true;
    }
    else
        $('.Inventory :input').prop("disabled", false);
}

function changeTypeProduct() {
    $('#WarehouseIds').html('');
    var inventory = [$('#TypeProduct').val()];
    var TypeProduct = $('#TypeProduct').val();

    if (inventory[0] === undefined)
        return;

    switch (TypeProduct) {
        case '-5':
            inventory = [2, 1];
            break;
        case '-6':
            inventory = [2, 5];
            break;
        case '7':
            inventory = [2, 1];
            break;
    }

    if (TypeProduct === '5' || TypeProduct === '-6')
        $('#divAccount').show();
    else
        $('#divAccount').hide();


    if (TypeProduct === '7')
        $('#divKit').show();
    else
        $('#divKit').hide();

    var model = {
        TypeProductIds: inventory
    };

    if (model.TypeProductIds !== null && model.TypeProductIds !== '' && model.TypeProductIds.length > 0) {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetWarehouse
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

            $.each(data, function (i, item) {
                $('#WarehouseIds').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));
            });

            if (dataValues.Warehouse.length > 0)
                $('#WarehouseIds').val(dataValues.Warehouse).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });

    }
}


//************  Agreement ************
function configAgreementDates() {
    $('.Expire').each(function () {
        var Expirest = $(this);
        var tr = $(Expirest).parent().parent();

        var checked = $(this).is(':checked');

        var startDate = $(tr).find('.input-group.date.start');
        var endDate = $(tr).find('.input-group.date.end');

        if (checked) {
            $(startDate).datepicker({
                autoclose: true
                , language: Language
                ,format: 'yyyy-mm-dd'
            });

            $(endDate).datepicker({
                autoclose: true
                , language: Language
                ,format: 'yyyy-mm-dd'
            });
        }
        else {
            $(startDate).datepicker('destroy');
            $(endDate).datepicker('destroy');
        }
    });
}

function openModalAgreement() {
    cleanModalAgreement();
    $('#AgreementModal').appendTo('body').modal('show');
}

function cleanModalAgreement() {
    $('#modalProvider').val('').change();
    $('#modalCurrency').val('').change();
    $('#modalUnitCost').val('');
    document.getElementById('modalExpirest').checked = true;
    document.getElementById('modalActive').checked = true;
    $('#modalStartDate').val('');
    $('#modalEndDate').val('');

    $('.divAgreementDates').show();

    cleanSpanAgreement();
}

function cleanSpanAgreement() {
    $('#spanProvider').hide();
    $('#spanCurrency').hide();
    $('#spanUnitCost').hide();
    $('#spanUnitCost2').hide();
    $('#spanExpires').hide();
    $('#spanActive').hide();
    $('#spanStartDate').hide();
    $('#spanEndDate').hide();
    $('#spanEndDate2').hide();
    $('#spanAgreementExist').hide();
}

function changeModalExpirest() {
    var Expirest = document.getElementById('modalExpirest').checked;
    if (Expirest)
        $('.divAgreementDates').show();
    else
        $('.divAgreementDates').hide();
}

function getProviders() {
    var request = $.ajax({
        url: urls.GetProviders
        ,method: 'POST'
        ,cache: false
        //,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#modalProvider').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#modalProvider').append($('<option>', {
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

function addAgreement() {
    cleanSpanAgreement();

    var ProviderId = $('#modalProvider').val();
    var Provider = $('#modalProvider option:selected').text();
    var CurrencyId = $('#modalCurrency').val();
    var Currency = $('#modalCurrency option:selected').text();
    var UnitCost = $('#modalUnitCost').val();
    var Expirest = document.getElementById('modalExpirest').checked;
    var Active = document.getElementById('modalActive').checked;
    var StartDate = $('#modalStartDate').val();
    var EndDate = $('#modalEndDate').val();

    if (!validationAgreement(ProviderId, CurrencyId, UnitCost, Expirest, Active, StartDate, EndDate))
        return;

    showLoading(labels.processing);

    var tbody = $('#dtAgreement tbody');
    var index = tbody.children().length;
    var html = htmlAgreementToAdd(index, ProviderId, Provider, CurrencyId, Currency, UnitCost, Expirest, Active, StartDate, EndDate);

    $(html).appendTo(tbody);

    $('.btnDeleteAgreement').click(deleteAgreement);

    $(".numeric").forceNumeric();

    configAgreementAddDates(Expirest, index);

    $('#AgreementModal').modal('hide');
    cleanModalAgreement();
    setTimeout(function () {
        $('#AgreementModal').appendTo('body').modal('show');
    }, 500);

    hideLoading();
}

function validationAgreement(ProviderId, CurrencyId, UnitCost, Expirest, Active, StartDate, EndDate) {
    var valid = true;
    if (ProviderId === null || ProviderId === '') {
        valid = false;
        $('#spanProvider').show();
    }
    else if (!ExistAgreementProvider(ProviderId)) {
        valid = false;
        $('#spanAgreementExist').show();
    }

    if (CurrencyId === null || CurrencyId === '') {
        valid = false;
        $('#spanCurrency').show();
    }

    if (UnitCost === null || UnitCost === '') {
        valid = false;
        $('#spanUnitCost').show();
    }
    else if (UnitCost === '0') {
        valid = false;
        $('#spanUnitCost2').show();
    }


    if (Expirest === null || Expirest === '') {
        valid = false;
        $('#spanExpirest').show();
    }

    if (Active === null || Active === '') {
        valid = false;
        $('#spanActive').show();
    }

    if (Expirest) {
        if (StartDate === null || StartDate === '') {
            valid = false;
            //$('#spanStartDate').show();
            document.getElementById('spanStartDate').style.display = 'block';
        }

        if (EndDate === null || EndDate === '') {
            valid = false;
            $('#spanEndDate').show();
        }

        if (StartDate !== null && StartDate !== '' && EndDate !== null || EndDate !== '') {
            var _StartDate = new Date(StartDate);
            var _EndDate = new Date(EndDate);

            if (_StartDate > _EndDate) {
                valid = false;
                $('#spanEndDate2').show();
            }
        }
    }

    return valid;
}

function ExistAgreementProvider(ProviderId) {
    var valid = true;
    var tr = $('#dtAgreement tbody tr');

    $.each(tr, function (i, e) {
        var _ProviderId = $(e).find('input[data-ProviderId]').val();
        if (ProviderId === _ProviderId) {
            valid = false;
            return false;
        }
    });

    return valid;
}

function htmlAgreementToAdd(index, ProviderId, Provider, CurrencyId, Currency, UnitCost, Expirest, Active, StartDate, EndDate) {
    var html = '';
    html += '<tr>';
    html += '<td><input type="hidden" name="AgreementItem[' + index + '].ProviderId" value="' + ProviderId + '" data-ProviderId="" />';
    html += '<input type="hidden" name="AgreementItem[' + index + '].Provider" value="' + Provider + '" data-ProviderId="" />';
    html += Provider + '</td>';
    html += '<td><input type="hidden" name="AgreementItem[' + index + '].CurrencyId" value="' + CurrencyId + '" data-ProviderId="" />';
    html += '<input type="hidden" name="AgreementItem[' + index + '].Currency" value="' + Currency + '" />';
    html += Currency + '</td>';
    html += '<td><div class="input-group">';
    html += '<div class="input-group-append"><span class="input-group-text">$</span></div>';
    html += '<input type="number" name="AgreementItem[' + index + '].Cost" value="' + UnitCost + '" class="form-control text-right numeric" step="0.01" />';
    html += '</div></td>';

    html += '<td class="text-center">';
    if (Expirest)
        html += '<input type="checkbox" name="AgreementItem[' + index + '].Expire" value="' + Expirest + '" class="form-control Expire" checked="checked" />';
    else
        html += '<input type="checkbox" name="AgreementItem[' + index + '].Expire" value="' + Expirest + '" class="form-control Expire" />';
    html += '</td>';

    if (Expirest) {
        html += '<td><div class="input-group date start">';
        html += '<input type="text" name="AgreementItem[' + index + '].StartDate" value="' + StartDate + '" class="form-control" readonly />';
        html += ' <div class="input-group-append add-on"><span class="input-group-text"><i class="far fa-calendar-alt"></i></span></div></div >';
        html += '</td>';
        html += '<td><div class="input-group date end">';
        html += '<input type="text" name="AgreementItem[' + index + '].EndDate" value="' + EndDate + '" class="form-control" readonly />';
        html += ' <div class="input-group-append add-on"><span class="input-group-text"><i class="far fa-calendar-alt"></i></span></div></div >';
        html += '</td>';
    }
    else {
        html += '<td><div class="input-group date start">';
        html += '<input type="text" name="AgreementItem[' + index + '].StartDate" value="" class="form-control" readonly />';
        html += ' <div class="input-group-append add-on"><span class="input-group-text"><i class="far fa-calendar-alt"></i></span></div></div >';
        html += '</td>';
        html += '<td><div class="input-group date end">';
        html += '<input type="text" name="AgreementItem[' + index + '].EndDate" value="" class="form-control" readonly />';
        html += ' <div class="input-group-append add-on"><span class="input-group-text"><i class="far fa-calendar-alt"></i></span></div></div >';
        html += '</td>';
    }

    html += '<td class="text-center">';
    if (Active)
        html += '<input type="checkbox" name="AgreementItem[' + index + '].Active" value="' + Active + '" class="form-control" checked="checked" />';
    else
        html += '<input type="checkbox" name="AgreementItem[' + index + '].Active" value="' + Active + '" class="form-control" />';

    html += '<td class="text-center">';
    html += '<button type="button" class="btn btn-outline-danger btn-xs btnDeleteAgreement">';
    html += '<i class="far fa-trash-alt"></i></button>';
    html += '</td>';
    html += '</tr>';

    return html;
}

function deleteAgreement(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();

    updateIndexTableAgreement();
}

function updateIndexTableAgreement() {
    var index = 0;
    var tbody = $("#dtAgreement tbody tr");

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
        index++;
    });
}

function configAgreementAddDates(Expirest, index) {
    if (Expirest) {
        var table = document.getElementById("dtAgreement");
        var row = table.rows[index + 1];
        var startDate = $(row).find('.input-group.date.start');
        var endDate = $(row).find('.input-group.date.end');

        $(startDate).datepicker({
            autoclose: true
            , language: Language
            ,format: 'yyyy-mm-dd'
        });

        $(endDate).datepicker({
            autoclose: true
            , language: Language
            ,format: 'yyyy-mm-dd'
        });
    }
}

function changeTableExpirest() {
    var Expirest = $(this);
    var tr = $(Expirest).parent().parent();

    var checked = $(this).is(':checked');

    var startDate = $(tr).find('.input-group.date.start');
    var endDate = $(tr).find('.input-group.date.end');

    if (checked) {
        $(startDate).datepicker({
            autoclose: true
            , language: 'Language'
            ,format: 'yyyy-mm-dd'
        });

        $(endDate).datepicker({
            autoclose: true
            , language: Language
            ,format: 'yyyy-mm-dd'
        });
    }
    else {
        $(startDate).datepicker('destroy');
        $(endDate).datepicker('destroy');

        $(startDate).find('input').val('');
        $(endDate).find('input').val('');
    }
}


//************  List Price ************
function configGroupPrice() {
    $('.priceActive').each(function () {
        var activePrice = $(this);
        var tr = activePrice.parent().parent();

        if (activePrice.is(':checked'))
            $(tr).find('.groupPrice').prop('disabled', false);
        else
            $(tr).find('.groupPrice').prop('disabled', true);
    });
}

function changeActivePrice() {
    var activePrice = $(this);
    var tr = activePrice.parent().parent();

    if (activePrice.is(':checked'))
        $(tr).find('.groupPrice').prop('disabled', false);
    else
        $(tr).find('.groupPrice').prop('disabled', true);
}

function changeCustomsUnitOfMeasureId() {

    

    var UnitOfMeasure = $('#UnitOfMeasureId').val();
    var UnitOfMeasureText = $('#UnitOfMeasureId option:selected').html();
    var SAT_CustomsUnitOfMeasure = $('#SAT_CustomsUnitOfMeasureId').val();
    var SAT_CustomsUnitOfMeasureText = $('#SAT_CustomsUnitOfMeasureId option:selected').html();

    if (UnitOfMeasure !== "" && UnitOfMeasure !== null && SAT_CustomsUnitOfMeasure !== "" && SAT_CustomsUnitOfMeasure !== null) {
        var txtLbl = UnitOfMeasureText + "  " + labels.A + "  " + SAT_CustomsUnitOfMeasureText + "  " + labels.Equivalent;
        $('.StandardMeasurement').text(txtLbl);
    }
    
}

$("#btnAddPrice").click(function () {
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.AddPrice
        , method: 'POST'
        , cache: false
        , data: { Id: $("#Id").val() }
    });

    request.done(function (data) {
        window.location.reload();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
});

function safetyStock() {

    var status = $('input[name="SafetyStock"]:checked').val();

    if (status == "True")
        $('#SafetyStock_col').show('slow');
    else
        $('#SafetyStock_col').hide('slow');
}

function unitOfMeasureChange() {

    var id = $('#UnitOfMeasureId').val();

    if (id === null || id === "" || id === undefined)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetCodeUM
        , method: 'POST'
        , data: { Id: id }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        $('#stocksafeteum').html(data);

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}
 
function GetJson()
{  
    var o = {}; 
    $('#divExtrafield').find('input').each(function () {
        if (this.type != "hidden") {
            if (this.type != "checkbox") {
                if (o[this.name]) {
                    if (!o[this.name].push) {
                        o[this.name] = [o[this.name]];
                    }
                    o[this.name].push(this.value || '');
                } else {
                    o[this.name] = this.value || '';
                } 
            }
            else {
                if (o[this.name]) {
                    if (!o[this.name].push) {
                        o[this.name] = [o[this.name]];
                    }
                    o[this.name].push(this.checked);
                } else {
                    o[this.name] = this.checked;
                } 
            }
        }
    })  
    $("#JsonExtraField").val(JSON.stringify(o));
    console.log($("#JsonExtraField").val());
}


///Add Component Kit

$('#btnAddArticle').click(function () {
    cleanModalArticle();
    $('#ArticleModal').appendTo('body').modal("show");
});
 
function cleanModalArticle() {
    $('#modalArticle').val(null).change(); 
    $('#modalQuantity').val(null);
    $('#modalCost').val(null);

    cleanSpanModalArticle();
}

function cleanSpanModalArticle() {
    $('#spanModalArticle').hide();
    $('#spanModalProvider').hide();
    $('#spanModalQuantity').hide();
    $('#spanModalExistsArticle').hide();
}

$('#btnModalAddArticle').click(function () {
    cleanSpanModalArticle();

    var ArticleId = $('#modalArticle').val();
    var Article = $('#modalArticle option:selected').text();
    var Quantity = $('#modalQuantity').val();
    var Cost = $('#modalCost').val();

    if (!validationAddArticle(ArticleId, Quantity))
        return;

    showLoading(labels.processing);

    var tbody = $('#dtArticleComplement tbody');
    var index = tbody.children().length;
    var html = htmlToAddArticle(index, ArticleId, Article, Quantity, Cost);

    $(html).appendTo(tbody);

    $('.btnDeleteArticle').click(deleteArticle);

    $('#ArticleModal').modal('hide');
    cleanModalArticle();

    setTimeout(function () {
        $('#ArticleModal').appendTo('body').modal('show');
    }, 500);

    hideLoading();
});

function validationAddArticle(ArticleId, Quantity) {
    var valid = true;

    if (ArticleId === null || ArticleId === '') {
        valid = false;
        $('#spanModalArticle').show();
    }
     
    if (Quantity === null || Quantity === '' || Quantity === '0') {
        valid = false;
        $('#spanModalQuantity').show();
    } 

    return valid;
}
 
function htmlToAddArticle(index, ArticleId, Article, Quantity, Cost) {
    var html = '';
    html += '<tr>';
    html += '<td><input type="hidden" name="Article[' + index + '].Article" value="' + Article + '" />';
    html += '<input type="hidden" name="Article[' + index + '].ArticleId" value="' + ArticleId + '" data-ArticleId="" />';
    html += Article + '</td>';
    html += '<td><input type="number" name="Article[' + index + '].Cost" value="' + Cost + '" class="form-control text-right numeric" readonly />';
    html += '</td>';
    html += '<td><input type="number" name="Article[' + index + '].Quantity" value="' + Quantity + '" class="form-control text-right numeric" />';
    html += '</td>';
    html += '<td>';
    html += '<button type="button" class="btn btn-outline-danger btn-xs btnDeleteArticle" title="' + labels.Delete + '" >';
    html += '<i class="far fa-trash-alt"></i></button>';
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
    var tbody = $("#dtArticleComplement tbody tr");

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
        index++;
    });
}

$('#modalArticle').change(function() {

    if ($("#modalArticle").val() != null && $("#modalArticle").val() != '') {
        var request = $.ajax({
            url: urls.GetArticleCost
            , method: 'POST'
            , cache: false
            , data: { Id: $("#modalArticle").val() }
        });

        request.done(function (data) {

            $('#modalCost').val(data);

        });

        request.fail(function (jqXHR, textStatus) {
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
});

function hazardousMaterialChange() {
    let hazardousMaterial = $('input[name="HazardousMaterial"]:checked').val();

    if (hazardousMaterial == "True")
        $('.divHazardousMaterial').show('slow');
    else
        $('.divHazardousMaterial').hide('slow');
}

function LoadIcon() {

    var request = $.ajax({
        url: urls.GetLabelIcon
        , method: 'POST'
        , cache: false
    });

    request.done(function (data) {
        $('#LabelInfo_labelIcon').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#LabelInfo_labelIcon').append($('<option>', {
                value: item.Id
                , text: item.Comment
                , 'data-image': item.Url
            }));
        });

        $("#LabelInfo_labelIcon").select2({
            templateResult: formatState,
            templateSelection: formatState
        });


        $('#LabelInfo_labelIcon').val(dataValues.LabelIconId).change();
         
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function formatState(opt) {
    if (!opt.id) {
        return opt.text;
    }
    var optimage = $(opt.element).data('image');
    if (!optimage) {
        return opt.text;
    } else {
        var $opt = $(
            '<span><img src="' + optimage + '" width="23px" /> ' + opt.text + '</span>'
        );
        return $opt;
    }

};

$("#btnseelabel").click(function () {

});
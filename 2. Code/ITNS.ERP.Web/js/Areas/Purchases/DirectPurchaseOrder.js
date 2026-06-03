'use strict';
$(start);

var CurrentTaxIVA = [];
var CurrentRetentionTax = [];
let currentConvertion = '';
const isEnglish = String(dataValues.InEnglish).toLowerCase() === "true" && String(dataValues.DateConfig).toLowerCase() === "false";

function start() {

    $('#modalArticleId').select2({dropdownParent: $('#ArticleModalDP')});

    $('#ErrorCurrency').hide();
    $('#btnSave').click(save);
    $('#btnBasic').click(SaveDraft); 

    $('.retention_value').hide();
    $('.div_retention').hide(); 
    $('#ZeroRateYes,#ZeroRateNO').change();
    $("#ValueTaxesId").change(calTotal);
    $('.divReferenceLinkPO, .divReferenceLinkPO_PO').hide();

    if (dataValues.TaxesIdSelected)
        $('#TaxesId').val(JSON.parse(dataValues.TaxesIdSelected)).change();

    switch (dataValues.Action) {
        case "CreatePurchase":
            $('.POLinkToAnotherPO').change(POLinkToAnotherPOChange);
           

            $('#TaxesId').change(TaxesChange);
            TaxesChange();
            $('#modalQuantity').change(modalQuantityChange);
            $('#modalCases').change(modalChangeCases);
            break;
        case "DetailPODirect":
            $('#btnSave').hide();
            $('#btnBasic').hide();
            $('#purchaseOrderForm :input').prop('disabled', true);
            $('.pdfSee').prop('disabled', false);
            break;
        case 'EditPODirectAfterAutorization':
            $('#purchaseOrderForm :input').prop('disabled', true);
            $('#Observations').prop('disabled', false);
            $('.ArticleQuantity').prop('disabled', false);
            $('.UnitCostItem').prop('disabled', false);
            $('.ObservationsItem').prop('disabled', false);
            $('.BuyerId').prop('disabled', false);
            $(".comboBox").select2();
            $('.pdfSee').prop('disabled', false);
            $('#CustomAgentId').prop('disabled', false);
            $('input[name="ImportType"]').prop('disabled', false);
            $('#CustomerId').prop('disabled', false);
            $('#ReferenceId').prop('disabled', false);
            $('#RequiredDate').prop('disabled', false);
            $('#PO_PurchaseOrderExternalIncId').prop('disabled', false);
            $('#PO_PurchaseOrderExternalIncId').append($('<option>', { value: dataValues.IncPo_Id, text: dataValues.IncPo }));
            $('#PO_PurchaseOrderExternalIncId').val(dataValues.IncPo_Id).change();
            $('#EstimatedProfit').prop('disabled', false);
            $('.btnAddUploadDirect').prop('disabled', false);
            $('#CountryId').prop('disabled', false);
            $('#StateId').prop('disabled', false);
            $('#CityId').prop('disabled', false);
            $('#RegionDestinationId').prop('disabled', false);
            $('#References').prop('disabled', false);

            $('#Date').prop('disabled', false);

            if (dataValues.DateConfig === true || dataValues.DateConfig === "True" || dataValues.DateConfig === "true") {
                $('#Date, #ETD_E, #ETA_E').prop('disabled', false);
            }
            else if (dataValues.DateEdit === true || dataValues.DateEdit === "True" || dataValues.DateEdit === "true") {
                $('#Date, #ETD_E, #ETA_E,#ETD_S, #ETA_S').prop('disabled', false);
            }
            if (dataValues.TaxesIdSelected)
                $('#TaxesId').val(JSON.parse(dataValues.TaxesIdSelected)).change();

            break;
        case 'Clone':
            $('#CurrencyId').prop('disabled', true);
            $('.pdfSee').prop('disabled', false);
            break;
        case "AuthorizationPODirect":
            $('#purchaseOrderForm :input').prop('disabled', true);
            $('.cardAutorization :input').prop('disabled', false);
            $('.pdfSee').prop('disabled', false);
            break;

        case "UpdatePriceconsigned":
            $('#purchaseOrderForm :input').prop('disabled', true);
            $('.UnitCostItem').prop('disabled', false);
            break;
        case 'EditPODraft':
            //$('#purchaseOrderForm :input').prop('disabled', true);
            $('#WarehouseId').prop('disabled', true);
            $('#GroupId').prop('disabled', true);
            $('#ProviderId').prop('disabled', true);
            $('#CurrencyId').prop('disabled', true);
            $('#btnModalAddArticle').show();
            etdChange();
            etaChange();
            break;
    }

    $('#IncotermId').change();
    $('#btnOpenModalArticles').click(OpenModalArticles);
    $('#LocationId').change(getDepartament);
    $('#ProviderId').change(getDeafultDataProvider);
    $('.rbtOrderReference').change(orderchange);
    $('#GroupId').change(groupChange);
    $('#CustomerId').change(getSales);
    $('#modalArticleId').change(getInfoArticle);
    $('#btnModalAddArticle').click(addArticle);
    $('.rbt_TypePurchase').change(typePurchaseChange);
    $('#modalUnitOfMeasure').change(modalUnitOfMeasureChange);
    groupChange();
    typePurchaseChange();
    orderchange();
    getDeafultDataProvider();
    getDepartament();
    getSales();


    var tbody = $('#dtArticle>tbody');
    var index = tbody.children().length;
    if (index >= 1) {
        $('#GroupId').prop('disabled', true);
        $('.rbt_TypePurchase').prop('disabled', true);
    }

    $('.UnitCostItem').change(subtotalItem);
    $('.ArticleQuantity').change(subtotalItem);

    $('.Retention').change(changeRetention);
    changeRetention();
    getForeingProvider();
    $('.PO_External').change(externalFolioPO);
    externalFolioPO();


    $('.rbt_POProject').change(changePO_Project);
    changePO_Project();

    $('#modalBrand').change(changeBrand);
    $('.ZeroRate').change(changeZeroRate);
    changeZeroRate();
    //includeTaxesItem();

    $('.QuantityLoad').hide();

    $('.MultipleLoad').change(changeMultipleLoad);
    changeMultipleLoad();
    subtotalItem();

    $('#CurrencyId').change(currencyChange);
    currencyChange();

    $('.etd_r').change(etdChange);
    etdChange();

    $('.eta_r').change(etaChange);
    etaChange();


    $('#CountryId').change();
    $('#StateId').change();
    $('.btnDeleteArticle').click(deleteArticle);
    $('.Manifiesto').change(manifiestoChange);
    POLinkToAnotherPOChange();
}

$('#CountryId').change(function () {
    $('#StateId').html('');
    $('#CityId').html('');

    var country = $('#CountryId').val();
    if (country === null || country === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetStatesForCountry
        , method: 'POST'
        , data: { country: country }
        , cache: false
    });

    request.done(function (data) {
        $('#StateId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#StateId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (ids.stateId !== "")
            $("#StateId").val(ids.stateId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
});

$('#StateId').change(function () {
    $('#CityId').html('');

    var state = $('#StateId').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $('#CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#CityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.cityId !== "")
                $('#CityId').val(ids.cityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
});

function changeZeroRate() {
    subtotalItem();
}

function subtotalItem() {
    var $tr = $(this).parent().parent();
    var Quantity = $tr.find('input[data-quantity]').val();
    var UnitCost = $tr.find('input[data-unitcost]').val();
    var Subtotal = parseFloat(UnitCost) * parseFloat(Quantity);

    $tr.find('input[data-subtotal]').val(Subtotal.toFixed(6));

    calTotal();
}

function changeUnitCost() {
    var $tr = $(this).parent().parent().parent();
    var Quantity = $tr.find('input[data-quantity]').val();
    var UnitCost = $tr.find('input[data-unitcost]').val();
    var Subtotal = parseFloat(UnitCost) * parseFloat(Quantity);

    $tr.find('input[data-subtotal]').val(Subtotal.toFixed(6));

    calTotal();
}

function calTotal() {

    if (dataValues.Action === 'DetailPODirect' || dataValues.Action ==='AuthorizationPODirect')
        return;

    let subtotals = $('#dtArticle input[data-subtotal]');
    let quantities = $('#dtArticle input[data-quantity]');

    let totalQuantity = 0;
    let total = 0;
    let subtotal = 0;
    let totalIVA = 0;
    let ValIVA = GetIVA();
    let IVA = parseFloat(ValIVA) / 100;
    let Foreign = $('#ProviderForeign').val();
    let ZeroRate = $('input[name="ZeroRate"]:checked').val();

    let NoHandleTax = (Foreign === 'True' || Foreign === "true") || (ZeroRate === 'True' || ZeroRate === 'true')

    $('#TypeIVA').text(parseFloat(ValIVA).toFixed(2)+"%");

    for (const element of subtotals) {
        let item = $(element).val();
        if (item === null || item === '') 
            continue; 
        

        subtotal += parseFloat(item);
    }



    if (NoHandleTax)
        total = subtotal;
     else {
        totalIVA = subtotal * IVA;


        total = subtotal + totalIVA;

        if (CurrentRetentionTax.length > 0) {
            let totalRetention = 0;
            $.each(CurrentRetentionTax, function (index, tax) {

                let _amountRetention = subtotal * (tax.Value / 100)
                $(`#Total-taxId-${tax.Id}`).val(_amountRetention.toFixed(2));
                totalRetention += _amountRetention;
            });
            total -= totalRetention;
        }
        
    }

    if (dataValues.ManageCases === 'True' || dataValues.ManageCases === 'true') {
        let cases = $('#dtArticle>tbody>tr :input.cases');

        let TotalCases = 0;
        $.each(cases, function (i, val) {
            let _case = $(val).val();

            if (_case != "" && _case != undefined) {
                TotalCases += parseInt(_case);
            }


        });

        $('#totalCasesDisplay').text(TotalCases);
    }

    if (dataValues.InEnglish === "True" || dataValues.InEnglish === "true" || dataValues.InEnglish === true) {
        $.each(quantities, function (key, value) {
            var qty = $(value).val();
            if (qty !== null && qty !== '')
                totalQuantity += parseFloat(qty);
        });

       
        if (dataValues.DecimalPrecision !== null && dataValues.DecimalPrecision !== undefined) {
            $('#SumQuantityDisplay').text(
                parseFloat(totalQuantity).toFixed(dataValues.DecimalPrecision)
            );
        } else {
            $('#SumQuantityDisplay').text(totalQuantity.toFixed(6));
        }

    }




    $('#TotalIVA').val(totalIVA.toFixed(6));
    $('#Subtotal').val(subtotal.toFixed(6));
    $('#Total').val(total.toFixed(6));


    if (NoHandleTax)
        $('#TypeIVA').text("0%"); 
    

    applyDecimalPrecision();
}



function save() {

    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#btnBasic').hide();
    $("#SaveAndSend").val(0);
    $('.infoReadOnly :input').prop("disabled", false);
    $('.rbt_TypePurchase').prop('disabled', false);

    $('#purchaseOrderForm :input').prop('disabled', false);
    $('.cardAutorization :input').prop('disabled', false);
    $('#RetentionRate').prop('disabled', false);
    $('#purchaseOrderForm :input').prop('disabled', false);
    $('#purchaseOrderForm').submit();
}
function SaveDraft() {

    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#btnBasic').hide();
    $("#SaveAndSend").val(1);
    $('.infoReadOnly :input').prop("disabled", false);
    $('.rbt_TypePurchase').prop('disabled', false);

    $('#purchaseOrderForm :input').prop('disabled', false);
    $('.cardAutorization :input').prop('disabled', false);
    $('#RetentionRate').prop('disabled', false);

    $('#purchaseOrderForm').submit();
}

function OpenModalArticles() {

    
    var TypeProduct = $('input[name="TypePurchase"]:checked').val();
    if (TypeProduct === "False")
        $('.descriptionService').show('slow');
    else
        $('.descriptionService').hide('slow');
    var CurrencyId = $('#CurrencyId').val();

    if (CurrencyId === null || CurrencyId === '') {
        alertModal(labels.error, labels.CurrencyRequired, 'fa fa-times-circle');
        $('#ErrorCurrency').show();
        return;
    } else {
        $('#ErrorCurrency').hide();
    }

    $('#modalCases').val("");
    $('#modalQuantity').val("");
    $('#modalUnitCost').val("");
    currentConvertion = '';

    $('#ArticleModalDP').appendTo('body').modal('show');
}

function getDepartament() {
    var Id = $('#LocationId').val();
    $('#DepartmentId').html('');
    if (Id === null || Id === "")
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDepartament
        , method: 'POST'
        , cache: false
        , data: { LocationdId: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        var DepartmentId = '';
        $('#DepartmentId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#DepartmentId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
            if (item.Selected == true)
                DepartmentId = item.Value;


        });
        if (dataValues.DepartamentId !== "" && dataValues.DepartamentId !== null && dataValues.DepartamentId !== 0)
            $('#DepartmentId').val(dataValues.DepartamentId).change();
        else
            $('#DepartmentId').val(DepartmentId).change();


        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function getDeafultDataProvider() {
    var Id = $('#ProviderId').val();

    
    $('#modalArticleId').html('').change();

    if (Id === null || Id === "")
        return;

    getArticles();
    getForeingProvider();

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDeafultDataProvider
        , method: 'POST'
        , cache: false
        , data: { ProviderId: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#ProviderForeign').val(data.Foreign);

        if (data.Foreign) {
            $('.ProviderForeign').show('slow');
            $('.ZeroRateCompany').hide('slow');

        }
        else {
            $('.ProviderForeign').hide('slow');

            if ($('input[name="TypePurchase"]:checked').val() === 'True')
                $('.ZeroRateCompany').show('slow');
        }
        if (data.ReciveFrom) {
            $('.ProviderReciveFrom').show('slow');


            if (dataValues.ProviderReciveFromId !== "" && dataValues.ProviderReciveFromId !== null && dataValues.ProviderReciveFromId !== 0) {
                loadProviderReciveFrom(Id, dataValues.ProviderReciveFromId);
            } else {
                loadProviderReciveFrom(Id, data.ProviderReciveFromId);
            }
            

        } else {
            $('.ProviderReciveFrom').hide('slow');
        }
        if (dataValues.CurrencyId !== "" && dataValues.CurrencyId !== null && dataValues.CurrencyId !== 0)
            $('#CurrencyId').val(dataValues.CurrencyId).change();
        else
            $('#CurrencyId').val(data.CurrencyId).change();

        if (dataValues.PayTemrId !== "" && dataValues.PayTemrId !== null && dataValues.PayTemrId !== 0)
            $('#PaymentTermsId').val(dataValues.PayTemrId).change();
        else
            $('#PaymentTermsId').val(data.PaymentTermId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function loadProviderReciveFrom(providerId, selectedId) {
    $.ajax({
        url: urls.GetReciveFrom,
        method: 'GET',
        cache: false,
        data: { ProviderId: providerId },
        success: function (items) {
            var $dropdown = $('#ProviderReciveFromId');
            $dropdown.empty();
            $dropdown.append($('<option>').val('').text(labels.select + '...'));

            if (items && items.length > 0) {
                $.each(items, function (i, item) {
                    var $option = $('<option>').val(item.Value).text(item.Text);

                   
                    if (selectedId && item.Value == selectedId) {
                        $option.prop('selected', true);
                    }

                    $dropdown.append($option);
                });

              
                $dropdown.change();
            }
        },
        error: function (xhr, status, error) {
            console.error('Error al cargar ProviderReciveFrom:', error);
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        }
    });
}

function orderchange() {
    var data = $('input[name="OrderReference"]:checked').val();
    if (data === "True")
        $('.divReference').show('slow');
    else
        $('.divReference').hide('slow');
}

function groupChange() {
    var GroupId = $('#GroupId').val();
    if (GroupId !== null || GroupId !== "") {
        GetProviders();
        ///getArticles();
    }
}

function GetProviders() {
    $('#ProviderId').html('');
    $('.ProviderReciveFrom').hide('slow');
    var model = {
        Group: $('#GroupId').val()
    };

    if (model.Group !== null && model.Group !== "") {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetProviders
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

            $('#ProviderId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#ProviderId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (dataValues.ProviderId !== '0')
                $('#ProviderId').val(dataValues.ProviderId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function typePurchaseChange() {
    var TypeProduct = $('input[name="TypePurchase"]:checked').val();
    var PO_External = $('input[name="PO_External"]:checked').val();

    if (TypeProduct !== undefined) {
        if (TypeProduct === "False") {//Servicio
            $('.descriptionArticleTb').show('slow');
            $('.BranddTh').hide('slow');

            $('.IntegratedCostDiv').hide('slow');
            $('#ZeroRateNO').prop('checked', true);
            $('.ZeroRateCompany').hide('slow');
            $('.TypeInvoice_Id').show('slow');
           
        }
        else {//Producto
            $('.TypeInvoice_Id').hide('slow');
            $('.descriptionArticleTb').hide('slow');
            $('.BranddTh').show('slow');
            $('.IntegratedCostDiv').show('slow');
            //get_PO_ExternalFolio(false);
            if (dataValues.Action !== "DetailPODirect" && dataValues.Action !== "EditPODirectAfterAutorization" && dataValues.Action !== "AuthorizationPODirect") {
                $('#ZeroRateYes').prop('checked', true);
            }

            $('.ZeroRateCompany').show('slow');
        }

        if (PO_External === 'True' || PO_External === 'true')
            get_PO_ExternalFolio(false);

        getArticles();
        getWarehouses();
        getForeingProvider();
        changeZeroRate();
        manifiestoChange();
    }
}

function getSales() {

    var CustomerId = $('#CustomerId').val();
    $('#ReferenceId').html('');
    if (CustomerId === null || CustomerId === undefined || CustomerId === "")
        return;

    var PO_project = $('input[name="PO_Project"]:checked').val();





    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetSalesForCustomer
        , method: 'POST'
        , cache: false
        , data: { CustomerId: CustomerId, Project: PO_project }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#ReferenceId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#ReferenceId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });


        if (dataValues.ReferenceId !== "" && dataValues.ReferenceId !== null && dataValues.ReferenceId !== 0)
            $('#ReferenceId').val(dataValues.ReferenceId).change();
        else
            $('#ReferenceId').val('').change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function getArticles() {
    $('#modalArticleId').html('').change();
    
    var model = {
        Service: $('input[name="TypePurchase"]:checked').val()
        , Group: $('#GroupId').val()
        , ProviderId: $('#ProviderId').val()
        , Manifiesto: $('input[name="IsManifiesto"]:checked').val()
    };

    if (model.Service === null || model.Service === "" || model.Service === undefined
        || model.Group === "" || model.Group === null
    ) {
        $('#divOpenModal').hide();
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetArticlesByGroupTypePurchase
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

        $('#modalArticleId').html('');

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

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function getWarehouses() {
    $('#WarehouseId').html('').change();

    var model = {
        Service: $('input[name="TypePurchase"]:checked').val()
    };

    if (model.Service === null || model.Service === "" || model.Service === undefined) {
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetWarehouseByTypePurchase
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

        var WarehouseId = '';
        $('#WarehouseId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#WarehouseId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
            if (item.Selected == true)
                WarehouseId = item.Value;
        });



        if (dataValues.WarehouseId !== '0')
            $('#WarehouseId').val(dataValues.WarehouseId).change();
        else
            $('#WarehouseId').val(WarehouseId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function getInfoArticle() {

    var ArticleId = $('#modalArticleId').val();
    var CurrencyId = $('#CurrencyId').val();


    $('#modalArticleCode').val(null);
    $('#modalArticleName').val(null);
    $('#modalArticleUnitOfMeasure').val(null);
    $('#modalUnitOfMeasure').html('');
    $('#modalArticleDescription').html('');
    
    $('#modalUnitCost').val(null);
    $('#modalActualAverageCost').val(null);
    $('#modalLastPurchaseCost').val(null);
    $('#modalBrand').val(null);
    $('#modalBrand').val(null).change();
    $('#modalBuyer').val(null).change();
    $('#modalCaseAverageWeight').val("");
    currentConvertion = '';

    if (ArticleId === null || ArticleId === '' || CurrencyId === '' || CurrencyId === null)
        return;

    $('#btnModalAddArticle').hide();
    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetInfoArticle
        , method: 'POST'
        , cache: false
        , data: { ArticleId: ArticleId, CurrencyId: CurrencyId }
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
        $('#modalArticleDescription').val(data.GetFullName_POSAnalisis);
        $('#modalArticleUnitOfMeasure').val(data.UnitOfMeasure);
        if (dataValues.DecimalPrecision !== "" && dataValues.DecimalPrecision !== null && dataValues.DecimalPrecision !== undefined) {
            $('#modalUnitCost').val(
                parseFloat(data.AverageCost).toFixed(dataValues.DecimalPrecision)
            );
        } else {
            $('#modalUnitCost').val(data.AverageCost);
        }


        $('#modalBrand').val(data.Brand).change();
        $('#modalActualAverageCost').val(data.ActualAverageCost); 
        $('#modalInventory').val(data.Inventory);
        $('#modalLastPurchaseCost').val(data.LastPurchaseCost);


        $('#btnModalAddArticle').show();
        $('#modalCaseAverageWeight').val(data.CaseAverageWeight);

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function addArticle() {
    cleanSpan();

    let ArticleId = $('#modalArticleId').val();
    let ArticleCode = $('#modalArticleCode').val();
    let ArticleName = $('#modalArticleName').val();
    let ArticleDescription = $('#modalArticleDescription').val();
    let modalArticleUnitOfMeasure = $('#modalArticleUnitOfMeasure').val();
    let ManualArticle = $('#modalManualArticle').val();
    let UnitOfMeasureId = $('#modalUnitOfMeasure').val();
    let UnitOfMeasure = $('#modalUnitOfMeasure option:selected').text();
    let Quantity = $('#modalQuantity').val();
    let UnitCost = $('#modalUnitCost').val();

    let ActualAverageCost = $('#modalActualAverageCost').val();
    let LastPurchaseCost = $('#modalLastPurchaseCost').val();
    let modalCases = $('#modalCases').val();

    if (dataValues.ManageCases === 'True' || dataValues.ManageCases === 'true') {
        if (modalCases === "" || modalCases === undefined) {
            modalCases = parseFloat(modalCases);

            if (modalCases <= 0) {
                $('#spanModalCases').text(labels.required)
            }
        }
    }
    if (dataValues.DecimalPrecision != null) {
        ActualAverageCost = parseFloat(ActualAverageCost)
            .toFixed(dataValues.DecimalPrecision);

        LastPurchaseCost = parseFloat(LastPurchaseCost)
            .toFixed(dataValues.DecimalPrecision);
    }

  
    var Observations = $('#modalObservations').val();

    var Description = $('#modalDescription').val();

    var brand = "";//$('#modalBrand').val();
    var BrandId = "";//$('#modalBrand').val();

    var dataSelect = $('#modalBrand').select2('data');
    if (dataSelect.length > 0) {
        if (dataSelect[0].id.length > 0) {
            brand = dataSelect[0].text;
            BrandId = dataSelect[0].id;
        }
    }

    var Buyer = "";
    var BuyerId = "";

    var dataBuyer = $('#modalBuyer').select2('data');
    if (dataBuyer.length > 0) {
        if (dataBuyer[0].id.length > 0) {
            Buyer = dataBuyer[0].text;
            BuyerId = dataBuyer[0].id;
        }
    }


    var tr = $('#dtArticle tbody tr');
    var isItTheFirtsItem = false;
    if (tr.length <= 0)
        isItTheFirtsItem = true;




    var TypeProduct = $('input[name="TypePurchase"]:checked').val();

    var TypeProductVal = TypeProduct === 'True';

    if (!validationAddArticle(ArticleId, ManualArticle, UnitOfMeasureId, Quantity, TypeProductVal, Description))
        return;

    $('#ArticleModalDP').appendTo('body').modal('hide');
    showLoading(labels.processing);

    var tbody = $('#dtArticle tbody');
    var index = tbody.children().length;

    var html = htmlToAdd(
        index,
        ArticleId,
        ArticleCode,
        ArticleName,
        ArticleDescription,
        modalArticleUnitOfMeasure,
        ManualArticle,
        UnitOfMeasureId,
        UnitOfMeasure,
        Quantity,
        UnitCost,
        Observations,
        TypeProductVal,
        Description,
        TypeProduct,
        ActualAverageCost,
        LastPurchaseCost,
        brand,
        BrandId,
        Buyer,
        BuyerId,
        modalCases
    );

    $(html).appendTo(tbody);
    applyDecimalPrecision()
    $('.btnDeleteArticle').click(deleteArticle);

    $('.UnitCostItem').change(subtotalItem);
    $('.ArticleQuantity').change(subtotalItem);
    $('#GroupId').prop('disabled', true);
    $('.rbt_TypePurchase').prop('disabled', true);
    $('#CurrencyId').prop('disabled', true);
    integer();
    //
    if (isItTheFirtsItem == true) {
        var request = $.ajax({
            url: urls.getItemIcludeTaxes
            , method: 'POST'
            , cache: false
            , data: { ItemId: ArticleId }
            , async: false
        });

        request.done(function (data) {
            if (data === 0) {
                hideLoading();
                return;
            }

            //if (data.IncludeTaxes == true) {//Include Taxes
            //    $('#IncludeTaxesItem').val(true);

            //} else {
            //    $('#IncludeTaxesItem').val(false);
            //}
            //includeTaxesItem();
            calTotal();

            $('#ArticleModal').modal('hide');
            clean();
            setTimeout(function () {
                $('#ArticleModalDP').appendTo('body').modal('show');
            }, 500);




            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();

        });
    } else {
        calTotal();

        $('#ArticleModal').modal('hide');
        clean();
        setTimeout(function () {
            $('#ArticleModalDP').appendTo('body').modal('show');
        }, 500);




        hideLoading();
    }

}

function validationAddArticle(ArticleId, ManualArticle, UnitOfMeasureId, Quantity, ArticleService, Description) {
    var valid = true;

    var checked = document.getElementById('checkManual').checked;
    if (checked) {
        if (ManualArticle === null || ManualArticle === '') {
            valid = false;
            $('#spanModalArticle').show();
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

    if (UnitOfMeasureId === null || UnitOfMeasureId === '') {
        valid = false;
        $('#spanModalUnitOfMeasure').show();
    }

    if (ArticleService === false) {
        if (Description === "" || Description === null) {
            valid = false;
            $('#spanModalDescription').show();
        }
    }

    return valid;
}

function ExistArticle(ArticleId) {
    var valid = true;
    if ($("#modalInventory").val() == true || $("#modalInventory").val() == 'true' || $("#modalInventory").val() == 'True') {
        var tr = $('#dtArticle tbody tr');

        $.each(tr, function (i, e) {
            var _ArticleId = $(e).find('input[data-ArticleId]').val();
            if (ArticleId === _ArticleId) {
                valid = false;
                return false;
            }
        });
    }

    return valid;
}

function htmlToAdd(index, ArticleId, ArticleCode, ArticleName,ArticleDescription, modalArticleUnitOfMeasure, ManualArticle, UnitOfMeasureId, UnitOfMeasure, Quantity, UnitCost, Observations, TypeProductVal, Description, ProductService, ActualAverageCost, LastPurchaseCost, brand, BrandId, Buyer, BuyerId, Cases=0) {
    var html = '';

    html += '<tr>' +
        '<input type = "hidden" name = "Items[' + index + '].ProductService" value = "' + ProductService + '" /> ' +
        '<input type = "hidden" name = "Items[' + index + '].ArticleId" value = "' + ArticleId + '" data-ArticleId="" />';
    html += '<input type="hidden" name="Items[' + index + '].Manual" value="False" />';
    html += '<td><input type="hidden" name="Items[' + index + '].Code" value="' + ArticleCode + '" />';
    html += ArticleCode + '</td>';
    html += '<td><input type="hidden" name="Items[' + index + '].Name" value="' + ArticleName + '" />';
    html += ArticleName + "|" + modalArticleUnitOfMeasure + '</td>';

    if (dataValues.IsBranch==='True') {
        html += '<td><input type="hidden" name="Items[' + index + '].ItemDescriptionAnalisis" value="' + ArticleDescription + '" />';
        html += ArticleDescription + '</td>';
    }

   

    if (!TypeProductVal) {
        html += '<td><textarea name="Items[' + index + '].Description" rows="2" cols="1" class="form-control">' + Description + '</textarea>';
        html += '</td>';
    } else {
        html += '<td>'
        html += '<input type="hidden"  name="Items[' + index + '].BrandId" class="form-control" value="' + BrandId + '"  />';
        html += '<input type="text"  name="Items[' + index + '].Brand" class="form-control" value="' + brand + '" readonly />';
        html += '</td>';
        html += '<td>'
        html += '<input type="hidden"  name="Items[' + index + '].BuyerId" class="form-control" value="' + BuyerId + '"  />';
        html += '<input type="text"  name="Items[' + index + '].Buyer" class="form-control" value="' + Buyer + '" readonly />';
        html += '</td>';
    }

    html += '<td><input type="hidden" name="Items[' + index + '].UnitOfMeasureId"  value="' + UnitOfMeasureId + '"  />';
    html += '<input type="hidden" name="Items[' + index + '].UnitOfMeasure" value="' + UnitOfMeasure + '" />';
    html += UnitOfMeasure + '</td>';
    html += '<td>';
    html += '<input type="text" ' +
        'name="Items[' + index + '].Quantity" ' +
        'value="' + Quantity + '" ' +
        'class="form-control text-right numeric ArticleQuantity limit-2dec" ' +
        'data-quantity="" ' +
        'inputmode="decimal" />';
    html += '</td>';

    html += '<td>';
    html += '<input type="text" ' +
        'name="Items[' + index + '].UnitCost" ' +
        'value="' + UnitCost + '" ' +
        'class="form-control text-right numeric UnitCostItem UnitCost limit-2dec" ' +
        'data-unitcost="" ' +
        'inputmode="decimal" />';
    html += '</td>';

   


    html += '<td>';
    html += '<div class="input-group">';
    html += '<div class="input-group-append">';
    html += '<button type="button" class="btn btn-xs" data-IconColor>';
    html += '<i class="fas fa-circle"></i>';
    html += '</button>';
    html += '</div>';
    html += '<input type="number" name="Items[' + index + '].ActualAverageCost" value="' + ActualAverageCost + '" class="form-control text-right" readonly data-AverageCostItem />';
    html += '</div>';
    html += '</td>';

    html += '<td>';
    html += '<div class="input-group">';
    html += '<div class="input-group-append">';
    html += '<span class="input-group-text">';
    html += '$</span>';
    html += '</div>';
    html += '<input type="number" name="Items[' + index + '].LastPurchaseCost" value="' + LastPurchaseCost + '" class="form-control text-right" readonly />';
    html += '</div>';
    html += '</td>';
    html += '<td><input type="number" min="0" ' +
        'name="Items[' + index + '].SubTotal" ' +
        'value="' + (parseFloat(UnitCost) * parseFloat(Quantity)) + '" ' +
        'class="form-control text-right numeric UnitCostItem" ' +
        'data-decimal-precision="' + dataValues.DecimalPrecision + '" ' +
        'data-SubTotal readonly />';
    html += '</td>';

    html += '<td><input type="number" min="0" name="Items[' + index + '].TotalCases"  class="form-control text-right integer cases" value="' + Cases + '"/>';
    html += '</td>';



    html += '<td><textarea name="Items[' + index + '].Observations" rows="2" cols="1" class="form-control">' + Observations + '</textarea>';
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
    var trows = $("#dtArticle tbody tr");

    if (trows.length === 0) {
        $('#GroupId').prop('disabled', false);
        $('.rbt_TypePurchase').prop('disabled', false);
        $('#CurrencyId').prop('disabled', false);
    }

    calTotal();
    applyDecimalPrecision();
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
    //document.getElementById('checkManual').checked = false;
    //changeCheckManual();

    $('#modalArticleId').val(null).change();
    $('#modalArticleCode').val(null);
    $('#modalArticleName').val(null);
    $('#modalArticleUnitOfMeasure').val(null);
    $('#modalManualArticle').val(null);
    $('#modalUnitOfMeasure').val(1).change();
    $('#modalQuantity').val();
    $('#modalUnitCost').val(null);
    $('#modalActualAverageCost').val(null);
    $('#modalLastPurchaseCost').val(null);
    $('#modalObservations').val(null);
    $('#modalDescription').val('');
    $('#modalBrand').val('');
    $('#modalCases').val('');

    cleanSpan();
}

function cleanSpan() {
    $('#spanExist').hide();
    $('#spanModalArticle').hide();
    $('#spanModalUnitOfMeasure').hide();
    $('#spanModalQuantity').hide();
    $('#spanModalDescription').hide();
}

function UnitCostItemChange(e) {
    var UnitCost = this.value;
    var tr = $(this).parent().parent();
    var AverageCost = $(tr).find('input[data-AverageCostItem]').val();
    var cls = "";

    $(tr).find('button[data-IconColor]').removeClass('btn-outline-success');
    $(tr).find('button[data-IconColor]').removeClass('btn-outline-warning');
    $(tr).find('button[data-IconColor]').removeClass('btn-outline-danger');

    var UnitCostV = UnitCost === '' ? 0 : parseFloat(UnitCost);
    var AverageCostV = AverageCost === '' ? 0 : parseFloat(AverageCost);

    if (UnitCostV < AverageCostV)
        cls = "btn-outline-success";

    if (UnitCostV === AverageCostV)
        cls = "btn-outline-warning";

    if (UnitCostV > AverageCostV)
        cls = "btn-outline-danger";


    $(tr).find('button[data-IconColor]').addClass(cls);
}

function changeRetention() {

    var Retention = $('input[name="Retention"]:checked').val();

    if (Retention === "True") {
        //$('.trRetencion').show("slow");
        $('.retention_value').show("slow");
        ///$('#tfootTotalText').html(labels.Subtotal);
    }
    else {
        //$('.trRetencion').hide("slow");
        $('.retention_value').hide("slow");
        // $('#tfootTotalText').html(labels.Total);
    }


}

function getForeingProvider() {
    var Id = $('#ProviderId').val();

    if (Id === null || Id === "")
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetProviderForeing
        , method: 'POST'
        , cache: false
        , data: { ProviderId: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }


        var retention = true;
        if ($('input[name="TypePurchase"]:checked').val() === "False")
            retention = false;

        showHideDivRentention(data, retention);
        $('#ProviderForeign').val(data);
        //if (data == false)
        //    $('.withIVA').show();
        //else
        //    $('.withIVA').hide();


        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function showHideDivRentention(ProviderForeing, PuchaseProduct) {
    if (ProviderForeing === false && PuchaseProduct === false)
        $('.div_retention').show('slow');
    else
        $('.div_retention').hide('slow');

}

function externalFolioPO() {
    var TypeProduct = $('input[name="PO_External"]:checked').val();

    if (TypeProduct === "False")
        $('.div_PurchaseOrderExternalId').hide('slow');
    else
        $('.div_PurchaseOrderExternalId').show('slow');

}

function changePO_Project() {

    var PO_project = $('input[name="PO_Project"]:checked').val();


    if (PO_project === "True") {
        document.getElementById("OrderReference_true").checked = true;

        $('#div_OrderReference :input').prop('disabled', true)
    }
    else {
        var data = $('input[name="OrderReference"]:checked').val();
        if (data === "True") {
            document.getElementById("OrderReference_true").checked = true;
            $('#div_OrderReference :input').prop('disabled', false)
            return;
        }
        if (data !== undefined) {
            document.getElementById("OrderReference_false").checked = true;
            $('#div_OrderReference :input').prop('disabled', false)
        }

        
    }
    orderchange();

}

function modalUnitOfMeasureChange() {

    var UM = $('#modalUnitOfMeasure').val();
    var Article = $('#modalArticleId').val();
    var Currency = $('#CurrencyId').val();

    if (UM === "" || UM === null || Article === "" || Article === null || Currency === null || Currency === "")
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetArticleCost
        , method: 'POST'
        , cache: false
        , data:
        {
            ArticleId: Article,
            ConversionUM_Id: UM,
            Currency: Currency
        }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#modalUnitCost').val(data.AverageCost);
        $('#modalActualAverageCost').val(data.ActualAverageCost);
        $('#modalLastPurchaseCost').val(data.LastPurchaseCost);
        hideLoading();
    }); +

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
}

function get_PO_ExternalFolio(service) {
    if (service === null || service === "")
        return;


    showLoading(labels.processing);

    $('#PurchaseOrderExternalId').html('');

    var request = $.ajax({
        url: urls.GetFolioExternalPO
        , method: 'POST'
        , cache: false
        , data: { Service: service }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#PurchaseOrderExternalId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#PurchaseOrderExternalId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));

        });



        if (dataValues.ExternalPO !== '0' && dataValues.ExternalPO !== '')
            $('#PurchaseOrderExternalId').val(dataValues.ExternalPO).change();
        else
            $('#PurchaseOrderExternalId').val('').change();



        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function changeBrand() {

    var data = $('#modalBrand').val();

    if (data === "" || data === null)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetBuyerByBrand
        , method: 'POST'
        , cache: false
        , data: { BrandId: data }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#modalBuyer').val(data).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function changeMultipleLoad() {
    var ZeroRate = $('input[name="MultipleLoad"]:checked').val();

    if (ZeroRate === 'true' || ZeroRate === 'True') {
        $('.QuantityLoad').show('slow');
    } else {
        $('.QuantityLoad').hide('slow');
    }


}

function currencyChange() {
    var valueCurrency = $('#CurrencyId').val();

    if (valueCurrency == null || valueCurrency === "")
        return;


    var request = $.ajax({
        url: urls.GetCodeCurrency
        , method: 'POST'
        , cache: false
        , data: { CurrencyId: valueCurrency }
    });

    request.done(function (data) {
        if (data === 0) {
            hideLoading();
            return;
        }

        $('#lbl_EstimatedProfit').html(labels.EstimatedProfit + " ( " + data + " )")

        hideLoading();
    });

}

function etdChange() {
    if (dataValues.InEnglish === "True" || dataValues.InEnglish === "true" || dataValues.InEnglish === true)  {
        var texto = $("#IncotermId option:selected").text();

        // Palabra a buscar
        var palabra = "FOB";
        var palabra2 = "EXW";
        var palabra3 = "DAP";

        if (texto.toLowerCase().includes(palabra3.toLowerCase())) {
            $("#ETD_W_0").prop("checked", true);
            $(".etd_r").prop("disabled", true);

            // ETA siempre SI
            $("#ETA_W_1").prop("checked", true);
            $(".eta_r").prop("disabled", true);

            // Mostrar solo ETA End
            $(".div_Week_LE").hide();
            $(".div_AWeek_LE").show();

            return;
        }

        if (texto.toLowerCase().includes(palabra.toLowerCase()) || texto.toLowerCase().includes(palabra2.toLowerCase())) {
            $('.div_Week_LE').show();

            let ETD_W_1 = document.getElementById("ETD_W_1");
            if (ETD_W_1)
                document.getElementById("ETD_W_1").checked = true;

            let ETA_W_1 = document.getElementById("ETA_W_1");
            if (ETA_W_1)
                document.getElementById("ETA_W_1").checked = true;
        }
        else {
            var edtValue = $('input[name="ETD_W"]:checked').val();
            if (edtValue === 'true' || edtValue === 'True') {
                $('.div_Week_LE').show();
                let ETA_W_0 = document.getElementById("ETA_W_0");
                if (ETA_W_0)
                    document.getElementById("ETA_W_0").checked = true;
                $('.eta_r').prop('disabled', true);
            } else {
                $('.div_Week_LE').hide();
                $('.eta_r').prop('disabled', false);
            }

        }
    }
    else {
        var edtValue = $('input[name="ETD_W"]:checked').val(); 
        if (edtValue === 'true' || edtValue === 'True') {
            $('.div_Week').show();
            document.getElementById("ETA_W_0").checked = true;
            $('.eta_r').prop('disabled', true);
        } else {
            $('.div_Week').hide();
            $('.eta_r').prop('disabled', false);
        }
    }
}

function etaChange() {
    if (dataValues.InEnglish === "True" || dataValues.InEnglish === "true" || dataValues.InEnglish === true)
    {
        var texto = $("#IncotermId option:selected").text();

        // Palabra a buscar
        var palabra = "FOB";
        var palabra2 = "EXW";
        var palabra3 = "DAP";

        if (texto.toLowerCase().includes(palabra3.toLowerCase())) {
          
            $("#ETD_W_0").prop("checked", true);
            $(".etd_r").prop("disabled", true);

            $("#ETA_W_1").prop("checked", true);
            $(".eta_r").prop("disabled", true);

            $(".div_Week_LE").hide();
            $(".div_AWeek_LE").show();

            return;
        }

        if (texto.toLowerCase().includes(palabra.toLowerCase()) || texto.toLowerCase().includes(palabra2.toLowerCase())) { 
            $('.div_AWeek_LE').show();
            let ETD_W_1 = document.getElementById("ETD_W_1");

            if (ETD_W_1)
                document.getElementById("ETD_W_1").checked = true; 

            let ETA_W_1 = document.getElementById("ETA_W_1");
            if (ETA_W_1)
                  document.getElementById("ETA_W_1").checked = true;
        }
        else {
            var etaValue = $('input[name="ETA_W"]:checked').val();
            if (etaValue === 'true' || etaValue === 'True') {
                $('.div_AWeek_LE').show();

                let ETD_W_0 = document.getElementById("ETD_W_0");
                if (ETD_W_0)
                    document.getElementById("ETD_W_0").checked = true;

                $('.etd_r').prop('disabled', true);
            } else {
                $('.div_AWeek_LE').hide();
                $('.etd_r').prop('disabled', false); 
            }
            
        }
    }
    else {
        var etaValue = $('input[name="ETA_W"]:checked').val();
        if (etaValue === 'true' || etaValue === 'True') {
            $('.div_AWeek').show();
            let ETD_W_0 = document.getElementById("ETD_W_0");
            if (ETD_W_0)
                document.getElementById("ETD_W_0").checked = true;
            $('.etd_r').prop('disabled', true);
        } else {
            $('.div_AWeek').hide();
            $('.etd_r').prop('disabled', false);
        }
    }
}

$("#ETD_S").change(function () {
     
    var ETD_S = new Date($('#ETD_S').val());
    var ETD_E = new Date($('#ETD_E').val());
    var NETD_S = new Date(ETD_S.setDate(ETD_S.getDate() + 1));
    if (ETD_S > ETD_E) {
        $('#ETD_E').datepicker({
            autoclose: true
            , language: Language
            , format: 'yyyy-mm-dd'
        }).datepicker('setStartDate', NETD_S).datepicker("setDate", $('#ETD_S').val());
        $('#ETD_E').val($('#ETD_S').val());
    }
    else {
        $('#ETD_E').datepicker({
            autoclose: true
            , language: Language
            , format: 'yyyy-mm-dd'
        }).datepicker('setStartDate', NETD_S).datepicker("setDate", $('#ETD_E').val());

    }

});

$("#ETA_S").change(function () {

    var ETA_S = new Date($('#ETA_S').val());
    var ETA_E = new Date($('#ETA_E').val());
    var NETA_S = new Date(ETA_S.setDate(ETA_S.getDate() + 1));
    if (ETA_S > ETA_E) {
        $('#ETA_E').datepicker({
            autoclose: true
            , language: Language
            , format: 'yyyy-mm-dd'
        }).datepicker('setStartDate', NETA_S).datepicker("setDate", $('#ETA_S').val());
        $('#ETA_E').val($('#ETA_S').val());
    }
    else {
        $('#ETA_E').datepicker({
            autoclose: true
            , language: Language
            , format: 'yyyy-mm-dd'
        }).datepicker('setStartDate', NETA_S).datepicker("setDate", $('#ETA_E').val());

    }

});

function GetIVA() {

    

    var ValueTaxesId = $('#ValueTaxesId').val();

    if (CurrentTaxIVA.length > 0) {
        let anyTax = CurrentTaxIVA.find(tax => tax.TaxIvaId == ValueTaxesId);
        if (anyTax) {
            return anyTax.value;
        }
    }

    var IVA = 0;   
    var request = $.ajax({
        url: urls.GetValueTaxes
        , method: 'POST'
        , cache: false
        , data: { Id: ValueTaxesId }
        , async: false
    });

    request.done(function (data) {
        if (data === 0) {
            hideLoading();
            return 0;
        }
        CurrentTaxIVA.push({ TaxIvaId: ValueTaxesId, value:data });
        IVA = data;

        hideLoading();
    });

    return IVA;
}

$('#ZeroRateYes,#ZeroRateNO').change(function () {

    if ($('#ZeroRateYes').is(':checked')) {

        $('.withIVA_Select').hide();
    } else {
        $('.withIVA_Select').show();
    }
});

$('#IncotermId').change(function () {

    // Si es un <select>, obtén el texto de la opción seleccionada
    var texto = $("#IncotermId option:selected").text();

    // Palabra a buscar
    var palabra = "FOB";
    var palabra2 = "EXW";
     
    if (texto.toLowerCase().includes(palabra.toLowerCase())) {

        $("#ETD_S_Label").text('Pickup  ');
        $("#ETD_E_Label").text('Pickup  ');
        $("#ETD_S_Label_T").text('Pickup  ');

        $("#ETA_S_Label").text('Delivery   ');
        $("#ETA_E_Label").text('Delivery   ');
        $("#ETA_S_Label_T").text('Delivery   ');
    }
    else if (texto.toLowerCase().includes(palabra2.toLowerCase())) {


        $("#ETD_S_Label").text('Pickup  ');
        $("#ETD_E_Label").text('Pickup  ');
        $("#ETD_S_Label_T").text('Pickup  ');

        $("#ETA_S_Label").text('Delivery   ');
        $("#ETA_E_Label").text('Delivery   ');
        $("#ETA_S_Label_T").text('Delivery   ');
    }
    else
    {
        $("#ETD_S_Label").text('ETD ');
        $("#ETD_E_Label").text('ETD ');
        $("#ETD_S_Label_T").text('ETD  ');

        $("#ETA_S_Label").text('ETA ');
        $("#ETA_E_Label").text('ETA ');
        $("#ETA_S_Label_T").text('ETA ');

    }
    etdChange();
    etaChange();
});
 
$("#btnBasic").click(function () {
    $("#SaveAndSend").val(1);
    $('#LogisticsForm :input').prop('disabled', false);
    $("#LogisticsForm").submit();
});


$('.week').datepicker({
    format: "yyyy-mm-dd",
    autoclose: true,
    todayHighlight: true,
    calendarWeeks: true,
    startDate: isEnglish ? new Date() : null
});

function manifiestoChange() {

    let isManifiesto = $('input[name="IsManifiesto"]:checked').val();
    if (isManifiesto === 'true' || isManifiesto === 'True') {
        var typePurchase = $('input[name="TypePurchase"]:checked').val();
        if (typePurchase === 'false' || typePurchase === 'False')//servicio
        {
            $('#POLinkToAnotherPO_T').prop('checked', true);
            $('.divReferenceLinkPO').show('slow');
    

        } else {
            $('#POLinkToAnotherPO_F').prop('checked', false);
            $('.divReferenceLinkPO').hide('slow');
            
        }
        
        
    } else {
        $('#POLinkToAnotherPO_F').prop('checked', false);
        $('.divReferenceLinkPO').hide('slow');
        
    }

    POLinkToAnotherPOChange();
    
}
function POLinkToAnotherPOChange() {
    let POLinkToAnotherPO = $('input[name="POLinkToAnotherPO"]:checked').val();
    let isManifiesto = $('input[name="IsManifiesto"]:checked').val();
    var typePurchase = $('input[name="TypePurchase"]:checked').val();

    if (isManifiesto === 'True' && typePurchase === 'False' && POLinkToAnotherPO === 'True') {
$('.divReferenceLinkPO_PO').show('slow');
        getPurchaseOrdersToLink();
    } else {
        $('.divReferenceLinkPO_PO').hide('slow');
    }
}

function getPurchaseOrdersToLink() {
    $("#PO_LinkId").html('');

    var request = $.ajax({
        url: urls.GetPosToLink
        , method: 'POST'
        , cache: false
        , data: {  }
    });

    request.done(function (data) {
        if (data === 0) {
            hideLoading();
            return;
        }
        if (dataValues.PO_LinkId === "0") {
            $('#PO_ParentId').append($('<option>', { value: '', text: labels.select, Selected:true }));
        } else {
            $('#PO_ParentId').append($('<option>', { value: '', text: labels.select }));
        }
        
        $.each(data, function (i, item) {
            $('#PO_ParentId').append($('<option>', {
                value: item.Value
                , text: item.Text
                
            }));
        });

        if (dataValues.PO_LinkId !== "0")
            $("#PO_ParentId").val(dataValues.PO_LinkId).change();
     

    

        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 6000,
        });
    });




}

function applyDecimalPrecision(context) {
    var scope = context || document;

    setTimeout(function () {
        $(scope).find('input[data-decimal-precision]').each(function () {
            var decimals = parseInt($(this).data('decimal-precision'));

            if (!isNaN(decimals)) {
                var val = parseFloat($(this).val() || 0);
                $(this).val(val.toFixed(decimals));
            }
        });
    }, 0);
}


$(function () {
    applyDecimalPrecision();
});

$('#IncotermId').on('change', function () {  
    switch (dataValues.Action) {
        case "CreatePurchase":
            initDAP();
            break;
        case "DetailPODirect":
            initDAP();
            break; 
        case 'Clone':
            initDAP();
            break; 
    } 
});


function initDAP() {
    var texto = $("#IncotermId option:selected").text().toLowerCase();

    if (texto.includes("dap")) {
        $("#ETA_W_1").prop("checked", true);
        $("#ETD_W_0").prop("checked", true);
        $('.div_AWeek_LE').show();
        $('.div_Week_LE').hide();
        $('#ETD_E').val('');
    }
}


document.addEventListener('input', function (e) {
    if (e.target.classList.contains('limit-2dec')) {
        limit2dec(e.target);
    }
});

function limit2dec(el) {

    // SOLO si existe DecimalPrecision
    if (dataValues.DecimalPrecision !== "" && dataValues.DecimalPrecision !== null && dataValues.DecimalPrecision !== undefined) {

        let v = el.value;

        // Solo números y punto
        v = v.replace(/[^0-9.]/g, '');

        let parts = v.split('.');

        // Si hay decimales, limitar su longitud
        if (parts.length > 1) {
            parts[1] = parts[1].substring(0, dataValues.DecimalPrecision);
            v = parts[0] + '.' + parts[1];
        }

        el.value = v;
    }
}


$(document).ready(function () {
    etdChange();
    etaChange();
});

function TaxesChange() {
    CurrentRetentionTax = [];
    $('.trMultiTax').remove();
    var TaxesId = $("#TaxesId").val();

    if (TaxesId === null || TaxesId === "")
        return;


    var request = $.ajax({
        url: urls.GetTaxesById
        , method: 'POST'
        , cache: false
        , data: { TaxId: TaxesId}
    });

    request.done(function (data) {
        if (data === 0) {
            hideLoading();
            return;
        }
        console.log(data);

    
        let newTrs = '';
        $.each(data, function (index, tax) {
            newTrs +=
                    `<tr class="text-right trMultiTax retenciones" id="taxId-${tax.Id}" >
                        <th colspan="9"  >
                            <input type="hidden" id='input-taxvalue-${tax.Id}' class="input-taxvalue-${tax.Id}" value="${tax.Value}" />
                            <input type="hidden" id='input-taxvaluePercentage-${tax.Id}' class="input-taxvaluePercentage-${tax.Id}" value="${tax.Percentage}" />
                            <h5 class="no-margin no-padding">
                                <strong>
                                    ${tax.Name}
                                </strong>
                            </h5>
                        </th >
                        <th>
                            <input class="form-control text-right" data-decimal-precision=""  id="Total-taxId-${tax.Id}" name="Total-taxId-${tax.Id}" readonly="True" type="text"
                            value="${tax.Value}">
                        </th>
                    </tr>`;
        });
        $('#trTotal').before(newTrs);
        CurrentRetentionTax = data;
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 6000,
        });
    });


}

function modalQuantityChange() {

    if (currentConvertion === "case")
        return;

    currentConvertion = 'lib';
    let modalQuantity = $('#modalQuantity').val();
    let caseAverageWeight = $('#modalCaseAverageWeight').val();

    if (modalQuantity === "" || modalQuantity === null || modalQuantity === undefined ||
        caseAverageWeight === "" || caseAverageWeight === null || caseAverageWeight === undefined
    )
        return;

    modalQuantity = parseFloat(modalQuantity);
    caseAverageWeight = parseFloat(caseAverageWeight);
    if (caseAverageWeight > 0) {
        let quantityCases = modalQuantity / caseAverageWeight;

        $("#modalCases").val(Math.round(quantityCases));
    }

}

function modalChangeCases() {
    if (currentConvertion === "lib")
        return;

    currentConvertion = 'case';
    let cases = $("#modalCases").val();
    let caseAverageWeight = $('#modalCaseAverageWeight').val();

    if (cases === "" || cases === null || caseAverageWeight === "" || caseAverageWeight === null)
        return;
    caseAverageWeight = parseFloat(caseAverageWeight);
    if (caseAverageWeight <= 0)
        return;

    cases = parseInt(cases);
    let totalQty = caseAverageWeight * cases;
    $('#modalQuantity').val(totalQty.toFixed(2));
}
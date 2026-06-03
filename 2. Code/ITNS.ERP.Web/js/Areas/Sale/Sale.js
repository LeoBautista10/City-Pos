'use stric';
$(start);
let currentConvertion = '';

function start() {
    $('#liDiscountList').hide();
    $('.divReference').hide();
    $('#DivSaleReferenceId').hide();
    $('#AutCreditLimit').val(false);
    $('#btnSave').click(save);
    $('#btnAddItem').click(openArticles);
    $('#CustomerId').change(changeCustomer);
    $('input[name=Status]').change(changeAuthorize);
    $('#CurrencyId').change(changeCurrency);
    $('#IncotermId').change(GetIncotermSHipto);
    $(".btnDeleteItemSale").click(deleteArticle);
    $('#CommitmentDate').change(changeCommitmentDate);

    $('#btnSaveSend').click(saveSend);
 
    $("#add_articles").click(modalAdd);


    $('#SaveSent').val("False");
    $('#cmbArticles').change(changeCmbArticles);
    $('#Amount').change(Subtotal);
    
    $('#Cost').change(Subtotal);
    $('#WHS_WarehouseId').change(GetArticlesForCompany);
    $('#fileToUpload').change(doReCreate);
    $('#CustomerShipTo').prop('disabled', true);
    $('.AmountArticleTable').change(SubtotalForArticle);
    $('.CasesArticleTable').change(SubtotalForArticle);
    $('#CustomerShipToId').change(changeShipto);

    $('#divCreditLimit').hide();
    $('#divCreditUsed').hide();

    GetArticlesForCompany();
    $('.tdi_UnitPrice').change(changeUnitPrice);

    FormaetDatetimeArticle();
    SubtotalTable();
    GetIncotermSHipto();
    changeCustomer();

    if (dataValues.FronSellerCenter == "true" || dataValues.FronSellerCenter == "True") {
        $('#PurchaseOrder').prop('disabled', true);
        $('#CardTerm').css({ "border-top-width": "0px!important" });

        $('#CustomerShipToVM_Cat_CountryId').change(changeCountry_Shipto);
        changeCountry_Shipto();
        $('#CustomerShipToVM_Cat_StateId').change(changeState_Shipto);
        changeState_Shipto();
        $('#Sale_InvoiceToVM_Cat_CountryId').change(changeCountry_Invoiceto);
        changeCountry_Invoiceto();
        $('#Sale_InvoiceToVM_Cat_StateId').change(changeState_Invoiceto);
        changeState_Invoiceto();
        $('#Sale_InvoiceToVM_RFC').change(readOnlyInvoiceTo);
        readOnlyInvoiceTo();

    }

    switch (ids.action) {
        case "Create": 
            $('.ZeroRate').change(changeZeroRate);
            $('.divCreditLimit').hide();
            $("#TotalCases").change(modalChangeCases);
            break;
        case "Edit":
            $('.infoReadOnly :input').prop('disabled', false);
            $('#CustomerId').prop('disabled', true);
            $('#CurrencyId').prop('disabled', true);
            $('#CompanyId').prop('disabled', true);
            //$('#IncotermId').prop('disabled', true);
            $('#PaymentTermId').prop('disabled', true);
            $('#CustomerShipToId').prop('disabled', true);
            $('#WHS_WarehouseId').prop('disabled', true);
            $('.ZeroRate').change(changeZeroRate);
            break;
        case "Detail":
            $('.infoReadOnly :input').prop('disabled', true);
            $("#btnSave").hide();
            $('#btnSaveSend').hide();
  
            if (ids.currencyId != null && ids.currencyId != 0 && ids.currencyId != '')
                $('#CurrencyId').val(ids.currencyId).change();

            $('#invoice_to_readonly :input').prop('disabled', true);
           
            break;
        case "Authorize":
            $('.infoReadOnly :input').prop('disabled', true);
            $('#btnSaveSend').hide();
            $('.rStatus').change(autoriceChange);
            break;
        case "AuthorizeSuspend":
            $('.infoReadOnly :input').prop('disabled', true);
            $('#btnSaveSend').hide();
            $('.rStatus').change(autoriceChange);
            break;
        case "CancelCustomerRequest":
            $('#btnSaveSend').hide();
            $('.infoReadOnly :input').prop('disabled', true);
            break;
        case "Clone":
            $('#CurrencyId').prop('disabled', true); 
            trTaxes();
            break;
        case "EditOnlyInvoiceTo":
            $('.infoReadOnly :input').prop('disabled', true);
            $('#CardTerm :input').prop('disabled', true);
            $('#invoice_to_readonly :input').prop('disabled', false);
            break;
    }

    const manageCases =
        dataValues.ManageCases === true ||
        dataValues.ManageCases === 'True' || 
        dataValues.ManageCases === 'true';

    const colspan = manageCases ? 9 : 8;

    $('#tfootTotalText').attr('colspan', colspan);
    $('#tfootIva1').attr('colspan', colspan);
    $('#tfootSubTotalText').attr('colspan', colspan);

    $('.SaleReference').change(showHideSaleRefence);
    showHideSaleRefence();
    changeZeroRate();
    changeCurrency();
    $('.rbtOrderReference').change(orderchange);
    orderchange();
    $('#ProviderId').change(getPO);
    getPO();
    trTaxes();
    $('.IsManifiesto').change(GetDefaulValuesForCustomer);
    if (dataValues.ShowModalAlert === "True" || dataValues.ShowModalAlert === "true" ) {
        $("#add_articlesOverSelling").click(modalAddContinue);
        $("#Close_articlesOverSelling").click(Close_articlesOverSelling);
    }

    
}

function Close_articlesOverSelling() {
    $("#modalAlertaStock").modal("hide");
    $("#Amount").val(0);
    $("#Subtotal").val(0);
    $("#TotalCases").val(0);
}

function orderchange() {
    var data = $('input[name="OrderReference"]:checked').val();
    if (data === "True")
        $('.divReference').show('slow');
    else
        $('.divReference').hide('slow');
}

function getPO() {

    var ProviderId = $('#ProviderId').val();
    $('#PursherOrderId').html('');
    if (ProviderId === null || ProviderId === undefined || ProviderId === "")
        return; 

    var Id = $('#Id').val(); 
    if (Id === null || Id === undefined || Id === "")
        Id=0; 

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetPOForProvider
        , method: 'POST'
        , cache: false
        , data: { ProviderId: ProviderId, Id: Id}
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }  

        $.each(data, function (i, item) {
            $('#PursherOrderId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        }); 

        if (dataValues.PursherOrderId !== "" && dataValues.PursherOrderId !== null && dataValues.PursherOrderId !== 0)
            $('#PursherOrderId').val(dataValues.PursherOrderId).change();
        else
            $('#PursherOrderId').val('').change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function save() {

    if (ids.action === "Authorize") {
        var status = $('input[name="Status"]:checked').val();
        var CommentsAuthorization = $('#CommentsAuthorization').val();
        if (status === "") {
            alertModal(labels.error, labels.customerRequestError, 'fa fa-times-circle');
            return;
        }

        if (status === "False") {
            if (CommentsAuthorization === "") {
                alertModal(labels.error, labels.customerRequestError2, 'fa fa-times-circle');
                return;
            }

        }
    } else if (ids.action === "CancelCustomerRequest") {
        status = $('input[name="Cancelled"]:checked').val();
        var CommentsCancel = $('#CommentsCancellation').val();
        if (status === "True") {
            if (CommentsCancel === "") {
                alertModal(labels.error, labels.ErrorCancel, 'fa fa-times-circle');
                return;
            }

        }
    }
    if (ids.action === "Clone") { 
        var CommitmentDate = $('#CommitmentDate').val();
        if (CommitmentDate === '' || CommitmentDate === null) {
            Alert(labels.ErrorCommitmentDate, "error");
            AddClassValidation(false, 'CommitmentDate', labels.Required);
            return;
        }
    } 
    if ($("#ValCreditLimit").val() == 'true') {
        var tr = $('#dtCustomerRequest tbody tr');
        var subtotal = 0;
        var ExchangeRate = parseFloat($("#ExchangeRate").val());
        $.each(tr, function (i, val) { 
            subtotal += parseFloat($(val).find('input[data-SubTotal]').val());
        });
        var subtotalWithUsedCredi = subtotal * ExchangeRate;
        var CreditLimit = parseFloat($("#CreditLimit").val());
        var CreditLimitUsed = parseFloat($("#CreditUsed").val());
        var TotaltoEdit = 0;
        if ($("#TotaltoEdit").val() != "") {
              TotaltoEdit = parseFloat($("#TotaltoEdit").val()) * ExchangeRate;
        } 
        if (subtotalWithUsedCredi > (CreditLimit - (CreditLimitUsed - TotaltoEdit))) {
            $('#MAuthorize').appendTo('body').modal('show');
            return;
        }
        var Days = GetPaymentTerms();
        var DaysPayment_Client = parseFloat($("#DaysPayment_Client").val());
        if (Days > DaysPayment_Client) {
            $('#MAuthorize').appendTo('body').modal('show');
            return;
        }
    }

    showLoading(labels.processing);
    $('.infoReadOnly :input').prop('disabled', false);
    $('#CustomerId').prop('disabled', false);
    $("#btnSave").hide();
    //$("#Items_Json").val(JSON.stringify($("#dtArticles").bootstrapTable('getData')));
    $("#customerRequestForm").submit();
}

function saveSend() { 
    $('#SaveSent').val(true);
    save();
}

$('#btnAuthorize').click(function saveSend() { 

    showLoading(labels.processing);
    $('#AutCreditLimit').val(true);
    $('.infoReadOnly :input').prop('disabled', false);
    $('#CustomerId').prop('disabled', false);
    $("#btnSave").hide(); 
    $("#customerRequestForm").submit();
    $('#MAuthorize').modal('hide');
});

function changeCmbArticles() {

    $('#UnitMeasureId').html('');
    $('#UM_Convert').html('');
    $('#Amount').val('');
    $('#TotalCases').val('');
    $('#BoxAveragePromedio').val('');
    $('#IsService').val('');
    currentConvertion = '';
    var ItemId = $("#cmbArticles").val();
  
    var WHSid= $('#WHS_WarehouseId').val();
    if (ItemId === null || ItemId === undefined || ItemId === "")
        return;
    getUnitMeasurement(ItemId);
    if (dataValues.OverSelling === "True" || dataValues.OverSelling === "true" || dataValues.OverSelling === true) {
        getStockWarehouse(WHSid, ItemId)
    }
    

    
    
}

function getUnitMeasurement(ItemId) {
    $('#UnitMeasureId').html('');

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetConversionsUnitMeasurement
        ,method: 'POST'
        , data: { ItemId: ItemId }
        ,cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }


        $('#UnitMeasureId').append($('<option>', { value: '', text: labels.select}));
        $.each(data, function (i, item) {
            $('#UnitMeasureId').append($('<option>', {
                value: item.Value
                , text: item.Text
                , Selected: item.Selected
            }));
        });

        ////$("#UnitMeasureId").prop('disabled', true);
        $("#UnitMeasureId").trigger("change");
        GetPriceArticle();
        //hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}




$('#Amount').on('input', function () {
    recalcCases();
});


function openArticles() {
    var currency = $('#CurrencyId').val();
    var customer = $('#CustomerId').val();
    var CommitmentDate = $('#CommitmentDate').val();
    var WHS_WarehouseId = $('#WHS_WarehouseId').val();

    var valido = true;

    if (WHS_WarehouseId === '' || WHS_WarehouseId === null) {
        Alert(labels.ErrorWarehouse, "error");
        AddClassValidation(false, 'WHS_WarehouseId', labels.Required);
        valido = false;
    } else
        AddClassValidation(true, 'WHS_WarehouseId', "");

    if (customer === '' || customer === null) {
        Alert(labels.customerRequestWarning, "error");
        AddClassValidation(false, 'CustomerId', labels.Required);
        valido = false;
    } else
        AddClassValidation(true, 'CustomerId', "");
    
    if (currency === '' || currency === null) {
        AddClassValidation(false, 'CurrencyId', labels.Required);
        Alert(labels.SelectACurrency, "error");
        valido = false;
    } else 
        AddClassValidation(true, 'CurrencyId', "");
    
    if (CommitmentDate === '' || CommitmentDate === null) {
        Alert(labels.ErrorCommitmentDate, "error");
        AddClassValidation(false, 'CommitmentDate', labels.Required);
        valido = false;
    } else
        AddClassValidation(true, 'CommitmentDate', "");

   
    currentConvertion = '';

    if (valido) {
        $('#modalArticles').appendTo('body').modal('show');
    }

   }

function changeCustomer() {

    GetDefaulValuesForCustomer();
}
  
function changeCurrency() {

  

    //CleanInputsModal();


    if (ids.action === "Create" || ids.action==="Clone") {
        var CurrencyId = $("#CurrencyId").val();
        if (CurrencyId !== '' && CurrencyId !== null) {
            if ($('#CustomerId').val() !== '' && $('#CustomerId').val() !== null)
                GetCustomerCurrencyValues(CurrencyId);
        }
     
    } 


}

function GetCustomerCurrencyDetailAuto() {
    var FolioPurchase = $("#Folio").val();
    var request = $.ajax({
        url: urls.GetCustomerPaytermDetail
        , method: 'POST'
        , data: { FolioPurchase: FolioPurchase }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        $('#CurrencyId').val(data).change();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function GetCustomerCurrencyValues(idCurrency) {
    if (ids.action !== "Create" && ids.action !== "Clone")
        return;

    showLoading(labels.processing);
    $("#ExchangeRate").val("");
    $("#LastExchangeRate").val("");

    var request = $.ajax({
        url: urls.GetCustomerCurrencyValues
        , method: 'POST'
        , data: { idCurrency: idCurrency }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0 || data === null) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        $("#LastExchangeRate").val(data[0]);
        $("#ExchangeRate").val(data[1]);
        

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}

function GetPaymentTerms() {

    showLoading(labels.processing);
    var result = 0;
    var request = $.ajax({
        url: urls.GetPaymentTerms
        , method: 'POST'
        , async: false
        , data: { idPaymentTerms: $("#PaymentTermId").val() }
        , cache: false
    });

    request.done(function (data) {
        
        result = data;
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
    return result; 
}

function exitsJSON(obj, key, value) {
    for (var i = 0; i < obj.length; i++) {
        var row = obj[i];
        if (row[key] === value)
            return true;
    }
    return false;
}

function changeAuthorize() {
    var status = $('input[name=Status]:checked').val();

    if (status === "True") {
        $('.tdPrice').show();
        document.getElementById("tfootTotalText").colSpan = "8";
    }
    else {
        $('.tdPrice').hide();
        document.getElementById("tfootTotalText").colSpan = "7";
    }

}

function doReCreate(e) {
    showLoading(labels.processing);
    if (!e.target.files) {
        $("#fileToUpload").val(null);
        hideLoading();
        return;
    }

    if (e.target.files.length === 0) {
        $("#fileToUpload").val(null);
        hideLoading();
        return;
    }

    var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substr(fileName.length - 4);
    //var fileExtensionLong = fileName.substr(fileName.length - 5);
    var extensionIsValid = false;

    if (fileExtension === '.pdf')
        extensionIsValid = true;

    if (!extensionIsValid) {
        $("#fileToUpload").val(null);
        $("#PurchaseOrderFileName").val("");
        hideLoading();
        alertModal(labels.error, labels.customerRequestError4, 'fa fa-times-circle');
        //return alertModal(labels.fileExtensionError, 'Solo se admiten archivos con extención .pdf', 'fa fa-times-circle');
    } else {
        $("#NameImg").text("");
        $("#NameImg").text(fileName);
        $("#PurchaseOrderFileName").val("");
        $("#PurchaseOrderFileName").val(fileName);
    }
    hideLoading();
    //saveImage(file);
}

function saveImage(files) {
    showLoading(labels.processing);
    $("#customerRequestForm").submit();
    return;
}

function GetCustomerForeign() {
    showLoading(labels.processing);
    var customer = $('#CustomerId').val();
    var request = $.ajax({
        url: urls.GetCustomerForeign
        , method: 'POST'
        , data: { IdCustomer: customer }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        if (data) {
            $(".nacional").hide();
            document.getElementById("tfootSubTotalText").innerHTML = "Total";
        } else {
            if ($('#Sys_TypeTaxeId').val()!=="2")
                $(".nacional").show();

            document.getElementById("tfootSubTotalText").innerHTML = "SubTotal";
        }
        trTaxes();
        hideLoading();
       
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });




}

function GetIncotermSHipto() {

    var Incoterm = $('#IncotermId').val();
    if (Incoterm !== null && Incoterm !== '') {
        showLoading(labels.processing);
        var request = $.ajax({
            url: urls.GetIncotermSHipto
            , method: 'POST'
            , data: { IdIncoterm: Incoterm }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                // alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }
            if (!data) {
                $("#DivCustomerShipToId").css("display", "none");
                $("#CustomerShipToId").prop('disabled', true);
                $("#DivCustomerShip").css("display", "block");
            } else {
                $("#DivCustomerShipToId").css("display", "block");
                if (ids.action === "Create")
                    $("#CustomerShipToId").prop('disabled', false);
                $("#DivCustomerShip").css("display", "none");
            }
            hideLoading();

        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            //alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function CleanInputsModal() {
    $("#error").html("");
    $("#Code").val('');
    $("#Amount").val('');
    $("#LastPurchaseCost").val('');
    $("#Coments").val('');
    $("#Subtotal").val('');
    $("#Cost").val('');
    $("#cmbArticles").val('').change();
    $("#UnitMeasureId").html("");
    changeCommitmentDate();

    if (dataValues.ShowModalAlert === "True" || dataValues.ShowModalAlert === "true") {

        $("#Quantity").val('');
        $("#Cases").val('');
        $("#UM_Original").val('');
    }

}

function blockImputs() {
    $('#CustomerId').prop('disabled', true);

    //$("#CurrencyId").prop('disabled', true);
}

function changeCommitmentDate() {
    var commitmentDate = $('#CommitmentDate').val();
    $('#DateRequiredModal').val(commitmentDate);
    
    var date = new Date();
    $('.input-group.date.todaymodal').datepicker('destroy');
    $('.input-group.date.todaymodal').datepicker({
        autoclose: true
        , language: Language
        ,format: 'yyyy-mm-dd'
    });

    $(".input-group.date.todaymodal").datepicker('setStartDate', date);
}
let originalModalTitle = "";
let originalModalText = "";

$(document).ready(function () {
    originalModalTitle = $("#modalAlertaStock .modal-title").text();
    originalModalText = $("#modalAlertaStock .overselling-text").text();
});

function restoreOversellingTexts() {
    $("#modalAlertaStock .modal-title").text(originalModalTitle);
    $("#modalAlertaStock .overselling-text").text(originalModalText);
}
function modalAdd() {
    restoreOversellingTexts();
    var UnitOfMeasureId = $("#UM_Convert").val();
    var Amount = parseFloat($("#Amount").val()) || 0;
    var ArticleId = $("#cmbArticles").val();


    var UnitPrice = $("#Cost").val();

    
    if (UnitPrice === null || UnitPrice === "" || isNaN(UnitPrice)) {
        $("#CostVal").text(labels.Required);
        return; 
    } else {
        $("#CostVal").text(""); 
    }
    var isSerie = $("#IsService").val();
    if ((dataValues.ShowModalAlert === "True" || dataValues.ShowModalAlert === "true") && (isSerie === false || isSerie === "false" || isSerie === "false")) {

        var UM_Original = $("#UM_Original").val();
        var Quantity = parseFloat($("#Quantity").val()) || 0;
        var Cases = parseFloat($("#Cases").val()) || 0;

    
        if (UM_Original === UnitOfMeasureId) {

            if (Amount > Quantity) {
                $("#modalAlertaStock").appendTo("body").modal("show");
                return; 
            }

        } else {
           
            if (Amount > Cases) {
                $("#modalAlertaStock").appendTo("body").modal("show");
                return; 
            }
        }
    }



    if (dataValues.SOItemDuplicate === true || dataValues.SOItemDuplicate === "true" || dataValues.SOItemDuplicate === "True") {

        if (!ExistArticle(ArticleId)) {


            $("#modalAlertaStock .modal-title")
                .text(labels.IteamReady); // nuevo título


            $("#modalAlertaStock .overselling-text")
                .text(labels.AddItemSale);

            $("#modalAlertaStock").appendTo("body").modal("show");
            return;
        }
    }

   
    modalAddContinue();
}


function ExistArticle(ArticleId) {
    var valid = true;

    $('#dtCustomerRequest tbody tr').each(function () {
        var _ArticleId = $(this).find('input[data-ArticleId]').val();

        if (ArticleId == _ArticleId) {
            valid = false;
            return false; 
        }
    });

    return valid;
}


function modalAddContinue() {
    $('#spanExist').hide();
    if (ValidateData() === false)
        return;

    var ArticleId = $("#cmbArticles").val();

   
  


    if (dataValues.ShowModalAlert === "True" || dataValues.ShowModalAlert === "true") {
        $("#modalAlertaStock").appendTo("body").modal("hide");
    }
    $("#modalArticles").appendTo("body").modal("hide");

   

   
   

    var Code = $("#Code").val();
    var Article = $('#cmbArticles option:selected').html();

    var UnitOfMeasureId = $("#UnitMeasureId").val();
    var UnitOfMeasure = $('#UnitMeasureId option:selected').html();
    var LastPrice = $("#LastPurchaseCost").val();
    var Comments = $("#Coments").val();

    var Amount = parseFloat($("#Amount").val()) || 0;
    var UnitPrice = $("#Cost").val();
    var Gift = $("#Gift").val();
    var SubTotal = $("#Subtotal").val();
    var RequiredDate = $('#DateRequiredModal').val();
    var Produce = document.getElementById('modalProduce').checked;
    var FreePrice = $('#FreePriceArticle').val();
    var Cases = $("#TotalCases").val();

    var tbody = $('#dtCustomerRequest>tbody');
    var index = tbody.children().length;

    var html = htmlToAddItemSales(
        index, ArticleId, Code, Article,
        UnitOfMeasureId, UnitOfMeasure, LastPrice, Comments,
        Amount, Cases, UnitPrice, SubTotal,
        RequiredDate, Produce, FreePrice, Gift
    );

    $(html).appendTo(tbody);
    applyDecimalPrecision();
    $(".numeric").forceNumeric();
    CleanInputsModal();
    $('.AmountArticleTable').change(SubtotalForArticle);
    datepickerToday();
    FormaetDatetimeArticle();
    $('#CustomerId').prop('disabled', true);
    $('#CurrencyId').prop('disabled', true);
    $('#WHS_WarehouseId').prop('disabled', true);

    SubtotalForArticle();
    $('.tdi_UnitPrice').change(changeUnitPrice);
    $(".btnDeleteItemSale").click(deleteArticle);

    $('#carousel_body').html("");

    setTimeout(function () {
        $("#modalArticles").appendTo("body").modal("show");
    }, 500);
}


function htmlToAddItemSales(
    index
    , ArticleId
    , Code
    , Article
    , UnitOfMeasureId
    , UnitOfMeasure
    , LastPrice
    , Comments
    , Amount
    , Cases
    , UnitPrice
    , SubTotal
    , RequiredDate
    , Produce
    , FreePrice
    , Gift
) {

    var html = '<tr>';
    html += '<td class="text-center">';
    html += '<input type="hidden" name="SaleItemVM[' + index + '].Index" class="form-control text-center index" style="max-width: 80px; min-width: 50px;" value="' + (index + 1) + '" readonly="readonly">';
    html += '<input type="hidden" name="SaleItemVM[' + index + '].FreePrice" class="form-control " value="' + FreePrice + '" readonly="readonly">';
    html += '<input type="hidden" name="SaleItemVM[' + index + '].Gift" class="form-control " value="' + Gift + '" readonly="readonly">';
    html += '<span class="partida">' + (index + 1) + '</span>'
    html += '</td>';
    html += '<td>';
    html += '<input disabled  type="hidden" id="SaleItemVM[' + index + '].Article" name="SaleItemVM[' + index + '].Article" class="form-control"  value="' + Code+" | "+ Article + '">';
    html += '<input type="hidden" id="SaleItemVM[' + index + '].ArticleId" name="SaleItemVM[' + index + '].ArticleId" class="form-control numeric" data-ArticleId="" value="' + ArticleId + '">';
    html += '<span>' + Code + " | " + Article + '</span>'
    html += '</td>';
    html += '<td>';
    html += '<input disabled  type="hidden" id="SaleItemVM[' + index + '].UnitOfMeasure" name="SaleItemVM[' + index + '].UnitOfMeasure" class="form-control"  value="' + UnitOfMeasure + '">';
    html += '<input type="hidden" id="SaleItemVM[' + index + '].UnitOfMeasureId" name="SaleItemVM[' + index + '].UnitOfMeasureId" class="form-control numeric"  value="' + UnitOfMeasureId + '">';
    html += '<span>' + UnitOfMeasure + '</span>'
    html += '</td>';
    html += '<td>';
    html += ' <div class="input-group date todayArticle" >';
    html += '<input type="text" readonly id="SaleItemVM[' + index + '].RequiredDate" name="SaleItemVM[' + index + '].RequiredDate" class="form-control todaytbArtile"  value="' + RequiredDate + '">';
    html += '<div class="input-group-append add-on"><span class="input-group-text"><i class="far fa-calendar-alt"></i></span></div></div >';
    html += '</td>';
    html += '<td class="text-center">';
    if (Produce === true)
        html += '<input type="checkbox" name="SaleItemVM[' + index + '].Produce" value="' + Produce + '" checked="checked">';
    else
        html += '<input type="checkbox" name="SaleItemVM[' + index + '].Produce" value="' + Produce + '">';
    html += '</td>';
    html += '<td>';
    html += '<textarea  rows="3" type="text" id="SaleItemVM[' + index + '].Comments" name="SaleItemVM[' + index + '].Comments" class="form-control">' + Comments  + '</textarea>';
    html += '</td>';
    html += '<td>';
    html += '<input type="text" inputmode="decimal" id="SaleItemVM[' + index + '].Amount" name="SaleItemVM[' + index + '].Amount" class="form-control text-right AmountArticleTable" data-AmountArticle value="' + Amount + '" oninput="limit2dec(this)">';
    html += '</td>';
    if (dataValues.ManageCases === true || dataValues.ManageCases === 'True' || dataValues.ManageCases === 'true'  ) {
        html += '<td>';
        html += '<input type="text" inputmode="decimal" ' +
            'id="SaleItemVM[' + index + '].Cases" ' +
            'name="SaleItemVM[' + index + '].Cases" ' +
            'class="form-control text-right CasesArticleTable" ' +
            'data-CasesArticle ' +
            'value="' + Cases + '">';
        html += '</td>';
    }
   
    html += '<td>';
    html += ' <div class="input-group"> <div class="input-group-append" ><span class="input-group-text">$</span></div >';
    if (FreePrice === 'true') 
        html += '<input type="text" inputmode="decimal" id="SaleItemVM[' + index + '].UnitPrice" name="SaleItemVM[' + index + '].UnitPrice" class="form-control text-right tdi_UnitPrice" data-UnitPrice value="' + UnitPrice + '" oninput="limit2dec(this)">';
    else
        html += '<input disabled type="number"  id="SaleItemVM[' + index + '].UnitPrice" name="SaleItemVM[' + index + '].UnitPrice" class="form-control numeric text-right tdi_UnitPrice" data-UnitPrice=""  value="' + UnitPrice + '"></div >';
    html += '</td>';
    html += '<td>';
    html += ' <div class="input-group"> <div class="input-group-append" ><span class="input-group-text">$</span></div >';
    html += '<input disabled type="number" id="SaleItemVM[' + index + '].SubTotal" ' +
        'name="SaleItemVM[' + index + '].SubTotal" data-SubTotal="" ' +
        'data-decimal-precision="' + dataValues.DecimalPrecision + '" ' +
        'class="form-control numeric text-right" value="' + SubTotal + '"></div>';
    html += '</td>';

    html += '<td><button type="button"  class="btn btn-outline-danger btn-xs btnDeleteItemSale"><i class="far fa-trash-alt"></i></button> </td>'
    html += '</tr>';
    return html;
}

function updateIndexTableEvaluation() {
    var index = 0;
    var tbody = $("#dtCustomerRequest>tbody>tr");

    if (tbody.length <= 0) {
        $('#CustomerId').prop('disabled', false);
        $('#CurrencyId').prop('disabled', false);
        $('#WHS_WarehouseId').prop('disabled', false);
    }


    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('span.partida').text(index + 1);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]+/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]+/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
        tr.find('textarea').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]+/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]+/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
        index++;
    });

}

function ValidateData() {

    var ArticleId = $("#cmbArticles").val();
    var Amount = $("#Amount").val();
    var Id_UnitOfMeasure = $("#UnitMeasureId").val();
    var Cost = $("#Cost").val();
    var RequiredDate = $('#DateRequiredModal').val();
    var Gift = $('#Gift').val();

    var Valid = true;

    if (ArticleId === null || ArticleId === "") {
        AddClassValidation(false, 'cmbArticles',labels.Required);
        Valid = false;
    } else
        AddClassValidation(true, 'cmbArticles');

  
    if (Amount === null || Amount === "") {
        AddClassValidation(false, 'Amount');
        Valid = false;
    } else {
        if (parseFloat(Amount) <= 0) {
            AddClassValidation(false, 'Amount', labels.GreaterThan + " 0");
            Valid = false;
        } else
            AddClassValidation(true, 'Amount');
    }
        
    if (Id_UnitOfMeasure === null || Id_UnitOfMeasure === "") {
        AddClassValidation(false, 'UnitMeasureId', labels.Required);
        Valid = false;
    } else
        AddClassValidation(true, 'UnitMeasureId');

    if (Gift === 'false' || Gift == 'False' || Gift == false) { 
        if (Cost === null || Cost === "") {
            AddClassValidation(false, 'Cost', labels.Required);
            Valid = false;
        } else {
            if (parseFloat(Cost) <= 0) {
                AddClassValidation(false, 'Cost', labels.GreaterThan + " 0");
                Valid = false;
            } else
                AddClassValidation(true, 'Cost');
        }
    }


    if (RequiredDate === null || RequiredDate === "") {
        AddClassValidation(false, 'DateRequiredModal', labels.Required);
        Valid = false;
    } else
        AddClassValidation(true, 'DateRequiredModal');

    //var costInput = document.getElementById("Cost");
    //var inputValue = parseInt(costInput.value);
    //var min = parseFloat(costInput.value);
    var hiddenCostInput = document.getElementById("hiddenCost");
    var inputValue = parseFloat(hiddenCostInput.value);
    var costInput = document.getElementById("Cost");
    var min = parseFloat(costInput.value);
    if (min < inputValue  ) {
        Valid = false;
        AddClassValidation(false, 'Cost', labels.mayor + " " + inputValue);
    }
    

    return Valid;
}

function AddClassValidation(Valid, Id, text) {
    if (Valid) {
        $('#' + Id).removeClass("input-validation-error");
        $('#' + Id + 'Val').text('');
    } else {
        $("#" + Id).addClass("input-validation-error");
        $("#" + Id + "Val").text(text);
    }
}

function GetArticlesForCompany() {

    GetDefaulValuesForCustomer();
}

function GetDefaulValuesForCustomer() {

    $('#divCreditLimit').hide('slow');
    var CustomerId = $('#CustomerId').val();
    var WarehouseId = $('#WHS_WarehouseId').val();
    let Manifiesto = $('input[name="Manifiesto"]:checked').val()

    $('#CustomerShipToId').html("");
    $('#SaleReferenceId').html('');
    CleanInputsModal();

    if (CustomerId === '' || CustomerId === null || WarehouseId === "" || WarehouseId === null)
        return;


    
        showLoading(labels.processing);
        

        var request = $.ajax({
            url: urls.GetDefaulValuesForCustomer
            , method: 'POST'
            , data:
                {
                    CustomerId: CustomerId,
                WarehouseId: WarehouseId,
                IsManifiesto:Manifiesto
                }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }

            var SuspendedOVRequerid = 1;

            var SuspendedOVRequerid = 1;

            if (data.Suspended) {
                if (!data.SuspendedOVRequerid) {
                    SuspendedOVRequerid = 0;
                    $('#CustomerId').val('').change();
                    hideLoading();
                    if (data.CreditLimit) {
                        if (data.CreditLimitValue == data.CreditUsed)
                            alertModal(labels.notificacion, labels.ErrorLimitCreditSaleCustomer, 'fa fa-times-circle');
                        else
                            alertModal(labels.notificacion, labels.TextAlertCustomerSuspended, 'fa fa-times-circle');
                    } else
                        alertModal(labels.notificacion, labels.TextAlertCustomerSuspended, 'fa fa-times-circle');
                }
                else { SuspendedOVRequerid = 1; }
            }
            //if (SuspendedOVRequerid == false) {

            //    if (data.CreditLimit) {
            //        if (data.CreditLimitValue == data.CreditUsed)
            //            alertModal(labels.notificacion, labels.ErrorLimitCreditSaleCustomer, 'fa fa-times-circle');
            //        else {
                        
            //                alertModal(labels.notificacion, 'El Cliente no tiene activa el Crear Venta, Favor de Contactar a Administracion', 'fa fa-times-circle');
                        
            //        }
            //    }

                
            //    hideLoading();
            //    return;
            //}

            if (SuspendedOVRequerid == 1)
            { 
                if (data.CreditLimit === true) {
                    $('#CreditLimit').val(data.CreditLimitValue);
                    $('#CreditUsed').val(data.CreditUsed);
                }
            
                   

                if (data.CreditLimit === true) {
                    $('#CustomerWithCreditLimit').val(true);
                    $('#divCreditUsed').show('slow');
                    $('#ValCreditLimit').val(data.CreditLimit);
                }
                else
                    $('#divCreditUsed').hide('slow');


                if (ids.action === "Create") {

                    $('#PaymentTermId').val(data.CreditDays).change();
                    $('#DaysPayment_Client').val(data.DaysPayment_Client).change();
                }
                $('#CurrencyId').val(data.Currency).change();

                if (ids.IncotermId !== null && ids.IncotermId !== "" && ids.IncotermId !== '0')
                    $('#IncotermId').val(ids.IncotermId).change();
                else
                    $('#IncotermId').val(data.Incoterm).change();

                $('#cmbArticles').html('');

                $('#cmbArticles').append($('<option>', { value: '', text: labels.select + '...' }));
                $.each(data.Articles, function (i, item) {
                    $('#cmbArticles').append($('<option>', {
                        value: item.Value
                        , text: item.Text
                    }));
                });
                 
                if (data.Foreign) {
                    $(".nacional").hide('slow');
                    $(".ZeroRateCol").hide('slow');

                    document.getElementById("tfootSubTotalText").innerHTML = "Total";
                } else {
                    if ($('#Sys_TypeTaxeId').val() !== "2")
                        $(".nacional").show('slow');


                    $(".ZeroRateCol").show('slow');
                    document.getElementById("tfootSubTotalText").innerHTML = "SubTotal";
                }
                $('#Foreign').val(data.Foreign);



                $('#CustomerShipToId').append($('<option>', { value: '', text: labels.select + '...' }));
                $.each(data.ShipTo, function (i, item) {
                    $('#CustomerShipToId').append($('<option>', {
                        value: item.Id
                        , text: item.Name
                    }));
                });
                if (ids.customerShipTo !== "" && ids.customerShipTo !== null && ids.customerShipTo !== "0")
                {
                    $('#CustomerShipToId').val(ids.customerShipTo);//.change();
                    changeShipto(false);
                }
                else
                    $('#CustomerShipToId').val(data.ShipTo[0].Id).change();

                if (ids.currencyId != null && ids.currencyId != 0 && ids.currencyId != '')
                    $('#CurrencyId').val(ids.currencyId).change();

                $('#SaleReferenceId').html('');
                $('#SaleReferenceId').append($('<option>', { value: '', text: labels.select + '...' }));
                $.each(data.Sales, function (i, item) {
                    $('#SaleReferenceId').append($('<option>', {
                        value: item.Value
                        , text: item.Text
                    }));
                });

                if (ids.ReferenceSale !== "" && ids.ReferenceSale !== null && ids.ReferenceSale !== "0")
                    $('#SaleReferenceId').val(ids.ReferenceSale).change();

                GetCustomerCurrencyValues(data.Currency);



                if (ids.CounterSale === "true" || ids.CounterSale === "True" || ids.CounterSale === true) {
                    if (ids.SellerId !== "" && ids.SellerId !== null && ids.SellerId !== '0')
                        $('#SellerId').val(ids.SellerId).change();
                    else
                        $('#SellerId').val(data.SellerManager).change();
                } 

            }  

            if (data.CreditLimit === false) {
                $('.divCreditLimit').hide('slow');
            } else {
                $('.divCreditLimit').show('slow');
            }

            if (data.ManifiestoDiscount === true) {
                $('#liDiscountList').show('slow');
            }

            trTaxes();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });

    
}
//Get price and images
function GetPriceArticle() {

    var CustomerId = $('#CustomerId').val();
    var Article = $('#cmbArticles').val();
    var CurrencyId = $('#CurrencyId').val();
    $('#Cost').prop('disabled', true);
    $('#FreePriceArticle').val(false);
    $('#carousel_body').html('');
    $('#hiddenCost').val(null);

    if (CustomerId !== '' && CustomerId !== null && CurrencyId !== "" && CurrencyId !== null && Article !== null && Article !== "") {

        showLoading(labels.processing);
        

        var request = $.ajax({
            url: urls.GetPriceArticle
            , method: 'POST'
            , data:
                {
                    ArticleId: Article,
                    CustomerId: CustomerId,
                    CurrencyId: CurrencyId
                }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }
            
            if (data.FreePrice) {
                if (data.Price === 0) {
                    $('#Cost').prop('disabled', false);
                    $('#Cost').val('');
                    $('#Cost').prop('min', '1');
                    $('#FreePriceArticle').val(true);
                } 
            } 

            $('#Gift').val(data.Gift);
             
            if (data.Price > 0) {
                if (data.FreePrice) {
                    $('#Cost').prop('disabled', false);
                    $('#Cost').prop('min', data.Price.toFixed(6));
                    $('#Cost').val(data.Price.toFixed(6));
                }
                $('#Cost').val(data.Price.toFixed(6));
                $('#Cost').prop('min', data.Price.toFixed(6));
                //var hiddenCostInput = $("#hiddenCost");
                //hiddenCostInput.value = data.Price.toFixed(6);
                $('#hiddenCost').val(data.Price.toFixed(6));
               
            }
            
            if (data.ArticleImages != "") {

                var carouselBody = "";
                var imgFirts = true;
                $.each(data.ArticleImages, function (index, img) {
                    imagen = img.replace('~', '');
                    if (imgFirts)
                        carouselBody += '<div class="carousel-item active">';
                    else
                        carouselBody += '<div class="carousel-item">';
                    imgFirts = false;

                    carouselBody += '<div class="text-center"> <img  style="height: 300px !important;width: 300px !important;"  src="' + img.replace('~', '') + '" class="img-responsive center-block mh-50" alt = "...">';
                    carouselBody += '</div> </div> ';

                });

                $('#carousel_body').append(carouselBody);
                $('.carousel-item');

                

            }
      

            $('#Sys_TypeTaxeId').val(data.Sys_TypeTaxeInItem);
            trTaxes();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });

    }
}

function SubtotalForArticle() {

    var row = $('#dtCustomerRequest>tbody>tr');

    $.each(row, function (i, val) {

        let Amount = parseFloat($(val).find('input[data-AmountArticle]').val());
        if (Amount < 1) {
            Amount = 1;
            $(val).find('input[data-AmountArticle]').val(1);
        }

        let Price = parseFloat($(val).find('input[data-UnitPrice]').val());
        let TotalRow = Amount * Price;

        // obtener precisión
        let decimals = $(val).find('input[data-SubTotal]').data("decimal-precision");
        decimals = (decimals !== undefined && decimals !== null && decimals !== "")
            ? parseInt(decimals)
            : 6;

        $(val).find('input[data-SubTotal]').val(TotalRow.toFixed(decimals));
    });

    applyDecimalPrecision();
    SubtotalTable();
}


function SubtotalTable() {
    var tr = $('#dtCustomerRequest tbody tr');
    var subtotal = 0;
    var quantity = 0;
    var cases = 0;
    $.each(tr, function (i, val) {

        subtotal += parseFloat($(val).find('input[data-SubTotal]').val());
        quantity += parseFloat($(val).find('input[data-AmountArticle]').val());
        cases += toNumber($(val).find('input[data-CasesArticle]').val());
    });
    $("#tfootTotal").text(subtotal.toFixed(2));
    if (dataValues.InEnglish === "True" || dataValues.InEnglish === "true" || dataValues.InEnglish === true ) {
        $("#tfootTotalQuantity").text(quantity.toFixed(2));
        $("#tfootTotalCases").text(cases.toFixed(2));
    }
   
    UpdateTotalIVA(subtotal.toFixed(2));
    Total(subtotal);
}

function toNumber(val) {
    var n = parseFloat(val);
    return isNaN(n) ? 0 : n;
}

function UpdateTotalIVA(total) {
    var totaliva = 0;
    if ($.isNumeric(total))
        totaliva = total * parseFloat(ids.IVA) / 100;
    var data = $('#Foreign').val();
    var ZeroRate = $('input[name="ZeroRate"]:checked').val();
    var Sys_TypeTaxeInItem = $('#Sys_TypeTaxeId').val();

    if ((data === "false" || data === "False" || data == false) && ZeroRate === 'False' && Sys_TypeTaxeInItem !== '2' ) {
        $('#tfootIva').text(totaliva.toFixed(2));
    }
    else
        $('#tfootIva').text(0);


}

function Total(subtotal) {

    var totaliva = subtotal;
    var data = $('#Foreign').val();
    var ZeroRate = $('input[name="ZeroRate"]:checked').val();
    var Sys_TypeTaxeInItem = $('#Sys_TypeTaxeId').val();

    if ((data === "false" || data === "False" || data == false) && ZeroRate === 'False' && $.isNumeric(subtotal) && ZeroRate === 'False' &&
        Sys_TypeTaxeInItem !== '2' ) {
        totaliva += ((subtotal * ids.IVA)/100);
        $('#tfootTotalIVA').text(totaliva.toFixed(2));
    }
    else
        $('#tfootTotalIVA').text(subtotal.toFixed(2));   
}

function Subtotal() {
    applyDecimalPrecision();
    let Amount = $("#Amount").val();
    let Cost = $("#Cost").val();
    let Result = 0;
    if (Amount && Amount)
        Result = parseFloat(Amount) * parseFloat( Cost);

    $("#Subtotal").val(Result.toFixed(2));
}

function FormaetDatetimeArticle() {
    $('.input-group.date.todayArticle').datepicker({
        autoclose: true
        , language: Language
        ,format: 'yyyy-mm-dd'
    });

    var date = new Date();

    $('.input-group.date.todayArticle').datepicker('setStartDate', date);
}

function deleteArticle(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();
    SubtotalForArticle();
    updateIndexTableEvaluation();
    
}

function changeShipto(getManifiesto = true) {
    GetCustomerImmex();
    if (getManifiesto)
        getManifiestoDiscounts();
}
function GetCustomerImmex() {
    var Id = $('#CustomerShipToId').val();

    if (Id != null && Id != "") {
        showLoading(labels.processing);


        var request = $.ajax({
            url: urls.GetCustomerImmex
            , method: 'POST'
            , data: { Id:Id }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }

            if (data.immex) {
                $(".nacional").hide();
                $(".ZeroRateCol").hide('slow');
                document.getElementById("tfootSubTotalText").innerHTML = "Total";
            } else {
                
                if ($('#Sys_TypeTaxeId').val() !== "2")
                    $(".nacional").show();
                  $(".ZeroRateCol").show('slow');
                document.getElementById("tfootSubTotalText").innerHTML = "SubTotal";
            }
            $('#Foreign').val(data);
            trTaxes();


            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }
}

function changeUnitPrice(e) {
    
    var value = e.currentTarget.value;

    if (value != undefined) {
        if ($.isNumeric(value)) {
            if (parseFloat(value) > 0)
                SubtotalForArticle()
            else
                e.currentTarget.value=1;
        } 
    }
    
}

function showHideSaleRefence()
{
    var status = $('input[name=SaleReference]:checked').val();

    if (status === "True")
        $('#DivSaleReferenceId').show('slow');
    else
        $('#DivSaleReferenceId').hide('slow');
    
    //DivSaleReferenceId
}

function changeZeroRate(Sys_TypeTaxeInItem) {
    

    var ZeroRate = $('input[name="ZeroRate"]:checked').val();

    if (ZeroRate == 'True')
        $('#tfootIva1').html(labels.Iva + "( 0 %)");
    else 
        $('#tfootIva1').html(labels.Iva + "( " + ids.IVA + " %)");
      
    SubtotalTable();
    Subtotal();
    
}

function trTaxes() {
    //data.Sys_TypeTaxeInItem 
    //-1==>default no hace nada
    //1=>no hace nada
    //2=>impuestos incluidos, no se presenta filas de impuesto
    var Sys_TypeTaxeInItem=$('#Sys_TypeTaxeId').val();
    switch (Sys_TypeTaxeInItem) {
        case "-1":
        case "null":
        case "1":
            break;
        case "2":
            $('.tfoottrIva').hide();

            break;
    }
}

function changeCountry_Shipto() {
    $('#CustomerShipToVM_Cat_StateId').html('');
    $('#CustomerShipToVM_Cat_CityId').html('');

    var country = $('#CustomerShipToVM_Cat_CountryId').val();

    if (country === null | country === '')
        return;

        showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetStatesForCountry
            , method: 'POST'
            , data: { country: country }
            , cache: false
        });

        request.done(function (data) {
            $('#CustomerShipToVM_Cat_StateId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#CustomerShipToVM_Cat_StateId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (dataValues.Shiptto_stateId != 0)
                $("#CustomerShipToVM_Cat_StateId").val(dataValues.Shiptto_stateId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    


}

function changeState_Shipto() {
    $('#CustomerShipToVM_Cat_CityId').html('');

    
    var state = $('#CustomerShipToVM_Cat_StateId').val();
    if (state === null || state === '') 
        return;

        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetCityForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $('#CustomerShipToVM_Cat_CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#CustomerShipToVM_Cat_CityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (dataValues.Shiptto_CityId != 0)
                $('#CustomerShipToVM_Cat_CityId').val(dataValues.Shiptto_CityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    
}

function changeCountry_Invoiceto() {
    $('#Sale_InvoiceToVM_Cat_StateId').html('');
    $('#Sale_InvoiceToVM_Cat_CityId').html('');

    var country = $('#Sale_InvoiceToVM_Cat_CountryId').val();

    if (country === null | country === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetStatesForCountry
        , method: 'POST'
        , data: { country: country }
        , cache: false
    });

    request.done(function (data) {
        $('#Sale_InvoiceToVM_Cat_StateId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Sale_InvoiceToVM_Cat_StateId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.Invoiceto_stateId != 0)
            $("#Sale_InvoiceToVM_Cat_StateId").val(dataValues.Invoiceto_stateId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });



}

function changeState_Invoiceto() {
    $('#Sale_InvoiceToVM_Cat_CityId').html('');

    var state = $('#Sale_InvoiceToVM_Cat_StateId').val();
    if (state === null || state === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetCityForState
        , method: 'POST'
        , data: { state: state }
        , cache: false
    });

    request.done(function (data) {
        $('#Sale_InvoiceToVM_Cat_CityId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Sale_InvoiceToVM_Cat_CityId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.Invoiceto_CityId != 0)
            $('#Sale_InvoiceToVM_Cat_CityId').val(dataValues.Invoiceto_CityId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function readOnlyInvoiceTo() {
    var InvoiceTo = $('#Sale_InvoiceToVM_RFC').val();
    if ($.trim(InvoiceTo) === "XAXX010101000")
        $('#invoice_to_readonly :input').prop('disabled', true);
    else
        $('#invoice_to_readonly :input').prop('disabled', false);

    $('#Sale_InvoiceToVM_RFC').prop('disabled', false);
    $('#Sale_InvoiceToVM_SAT_WayToPayId').prop('disabled', false);
    
}

function autoriceChange() {
    var status = $('input[name="Status"]:checked').val();


    if (status === "True" || status === "true" || status === true) {
        let creditUsed = $('#CreditUsed').val();
        //let TotalSale=

    }
}


$("#UnitMeasureId").on("change", function () {
    $("#UM_Convert").val("");
    let selectedId = $(this).val(); 

    if (selectedId === "" || selectedId == null) {
        $("#UM_Convert").val("");
        return;
    }


    $.ajax({
        url: urls.GetUM_Convert_UnitOfMeasureId_FK,
        method: 'POST',
        data: { UMConversionId: selectedId },
        cache: false,
        success: function (data) {

            if (data === 0 || data == null) {
                $("#UM_Convert").val("");
                return;
            }

          
            $("#UM_Convert").val(data.UM_Convert_UnitOfMeasureId_FK);

            console.log("UM Convert Seleccionado: ", data.UM_Convert_UnitOfMeasureId_FK);
        },
        error: function () {
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        }
    });

});



document.addEventListener('input', function (e) {
    if (e.target.classList.contains('limit-2dec')) {
        limit2dec(e.target);
    }
});

function limit2dec(el) {

    
    if (dataValues.DecimalPrecision !== "" && dataValues.DecimalPrecision !== null && dataValues.DecimalPrecision !== undefined) {

        let v = el.value;

      
        v = v.replace(/[^0-9.]/g, '');

        let parts = v.split('.');

       
        if (parts.length > 1) {
            parts[1] = parts[1].substring(0, dataValues.DecimalPrecision);
            v = parts[0] + '.' + parts[1];
        }

        el.value = v;
    }
}
function getStockWarehouse(WarehouseId, ItemId) {

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetStockWarehouse
        , method: 'POST'
        , data: { WarehouseId: WarehouseId, ItemId: ItemId }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        $("#Quantity").val(data.totalLbs)
        $("#Cases").val(data.totalCases)
        $("#UM_Original").val(data._UM)
        $('#BoxAveragePromedio').val(data.boxAverageWeight || 0);
        $("#IsService").val(data.IsSerice)
        if (data.IsSerice === true || data.IsSerice === "true") {


            $("#divTotalCases").hide();
            $("#TotalCases").val("");

        } else {


            $("#divTotalCases").show();
        }


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}

function recalcCases() {

    if (currentConvertion === "case")
        return;

    currentConvertion = 'lib';

    let amount = parseFloat($('#Amount').val().replace(',', '.'));
    let boxAvg = parseFloat($('#BoxAveragePromedio').val());

    let UMOriginal = $('#UM_Original').val();
    let UMSelected = $('#UM_Convert').val();

    if (isNaN(amount) || amount <= 0) {
        $('#TotalCases').val(0);
        return;
    }


    if (UMOriginal !== UMSelected) {

        let cases = Math.round(amount);
        $('#TotalCases').val(cases);
        return;
    }


    if (isNaN(boxAvg) || boxAvg <= 0) {
        $('#TotalCases').val(0);
        return;
    }

    let totalCases = amount / boxAvg;


    totalCases = Math.round(totalCases);

    $('#TotalCases').val(totalCases);
}

function modalChangeCases() {
    if (currentConvertion === "lib")
        return;

    currentConvertion = 'case';

    let cases = $("#TotalCases").val();
    let caseAverageWeight = $('#BoxAveragePromedio').val();

    if (cases === "" || cases === null || caseAverageWeight === "" || caseAverageWeight === null)
        return;
    caseAverageWeight = parseFloat(caseAverageWeight);
    if (caseAverageWeight <= 0)
        return;

    cases = parseInt(cases);
    let totalQty = caseAverageWeight * cases;
    $('#Amount').val(totalQty.toFixed(2));
}




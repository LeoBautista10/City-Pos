'use stric';
$(start);

function start() {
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
    $('#WHS_WarehouseId').change(GetArticlesForCompany);
    $('#fileToUpload').change(doReCreate);
    $('#CustomerShipTo').prop('disabled', true);
    $('.AmountArticleTable').change(subTotalWeightForItem);
    $('.tare').change(subTotalWeightForItem);
    $('#CustomerShipToId').change(GetCustomerImmex);

    GetArticlesForCompany();
    totalWeight();
    subtotalTBPrice();
    
    GetIncotermSHipto();
    changeCustomer();

    switch (ids.action) {
        case "Create":
        case "OnlyCreate":
            configConnectionToHub();
            $('.ZeroRate').change(changeZeroRate);
            break;
        case "Edit":
            configConnectionToHub();
            $('.infoReadOnly :input').prop('disabled', false);
            $('#CustomerId').prop('disabled', true);
            $('#CurrencyId').prop('disabled', true);
            $('#CompanyId').prop('disabled', true);
            $('#IncotermId').prop('disabled', true);
            $('#PaymentTermId').prop('disabled', true);
            $('#CustomerShipToId').prop('disabled', true);
            $('#WHS_WarehouseId').prop('disabled', true);
            $('.ZeroRate').change(changeZeroRate);

            break;
        case "Detail":
            $('.infoReadOnly :input').prop('disabled', true);
            $("#btnSave").hide();
            $('#btnGeneric').hide();

            if (ids.currencyId != null && ids.currencyId != 0 && ids.currencyId != '')
                $('#CurrencyId').val(ids.currencyId).change();

            break;
        case "Authorize":
            $('.infoReadOnly :input').prop('disabled', true);
            $('#btnGeneric').hide();
            break;
        case "AddPrice":
            $('.infoReadOnly :input').prop('disabled', false);
            $('#CustomerId').prop('disabled', true);
            $('#CurrencyId').prop('disabled', true);
            $('#CompanyId').prop('disabled', true);
            $('#IncotermId').prop('disabled', true);
            $('#PaymentTermId').prop('disabled', true);
            $('#CustomerShipToId').prop('disabled', true);
            $('#WHS_WarehouseId').prop('disabled', true);
            $('.AmountArticleTable').prop('disabled', true);
            $('.Tare').prop('disabled', true);
            $('.ZeroRate').change(changeZeroRate);
            $('.UnitPrice').change(changeUnitPrice);
            $('#btnGeneric').hide();
            break;


   
    }

   


    changeZeroRate();
    changeCurrency();

    $('#DeviceId').change(deviceChange);
    deviceChange();
    $('.trToggle').click(toggleTRitems);

    $('.fileNetWeigthToUpload').change(netWeigthToUpload);
    $('.fileTareToUpload').change(tareToUpload);
    $('.tare').change(subTotalWeightForItem);

    $('#btnGeneric').click(saveSend);
    $('#btnGeneric').html(labels.saveSend);
}

function save() {



    showLoading(labels.processing);
    $('.infoReadOnly :input').prop('disabled', false);
    $('#CustomerId').prop('disabled', false);
    $("#btnSave").hide();
    $("#customerRequestForm").submit();
}

function saveSend() {
    $('#SaveSent').val(true);
    save();
}

function changeCmbArticles() {

    var val = $("#cmbArticles").val();
    $('#UnitMeasureId').html('');
    if (val !== null && val !== '') {

        //$("#Code").val("");
        getUnitMeasurement(val);
        //GetCodeProduct(val);
    }
}

function getUnitMeasurement(Id) {

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetConversionsUnitMeasurement
        , method: 'POST'
        , data: { Id: Id }
        , cache: false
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
                , text: item.Text
                , Selected: item.Selected
            }));
        });

        $("#UnitMeasureId").prop('disabled', true);
        GetPriceArticle();
        //hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}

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




    if (valido) {
        $('#modalItemsWithTare').appendTo('body').modal('show');
    }

}

function changeCustomer() {

    GetDefaulValuesForCustomer();
}

function changeCurrency() {



    //CleanInputsModal();


    if (ids.action === "Create" || ids.action === "Clone" || ids.action ==="OnlyCreate") {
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
    if (ids.action !== "Create" && ids.action !== "Clone" && ids.action !== "OnlyCreate")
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
            $(".nacional").show();
            document.getElementById("tfootSubTotalText").innerHTML = "SubTotal";
        }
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
        , format: 'yyyy-mm-dd'
    });

    $(".input-group.date.todaymodal").datepicker('setStartDate', date);
}


function modalAdd() {
    if (ValidateData() === false)
        return;

    $("#modalItemsWithTare").appendTo("body").modal("hide");

    var ArticleId = $("#cmbArticles").val();
    var Code = $("#Code").val();
    var Article = $('#cmbArticles option:selected').html();
    var UnitOfMeasureId = $("#UnitMeasureId").val();
    var UnitOfMeasure = $('#UnitMeasureId option:selected').html();
    
    var Comments = $("#Coments").val();
    var Amount = $("#Amount").val();
    var Tare = $('#Tare').val();

    var tbody = $('#dtCustomerRequest tbody');

    var index = tbody.children().length;


    var Tara = 0;

    if (Tare !== "" || Tare !== undefined)
        Tara = parseFloat(Tare);

    var SubTotalWeight = parseFloat(Amount) - Tara;


    var html = htmlToAddItemSales(
        index
        , ArticleId
        , Code
        , Article
        , UnitOfMeasureId
        , UnitOfMeasure
        , Comments
        , Amount
        , Tara
        , SubTotalWeight
    );

    $(html).appendTo(tbody);

    $(".numeric").forceNumeric();
    CleanInputsModal();
    $('.AmountArticleTable').change(subTotalWeightForItem);


    $('#CustomerId').prop('disabled', true);
    $('#CurrencyId').prop('disabled', true);
    $('#WHS_WarehouseId').prop('disabled', true);

    //subTotalWeightForItem();
    subTotalWeightForItem();

    $(".btnDeleteItemSale").click(deleteArticle);
    $('#carousel_body').html("");
    $('.fileNetWeigthToUpload').change(netWeigthToUpload);
    $('.fileTareToUpload').change(tareToUpload);
    $('.tare').change(subTotalWeightForItem);

    setTimeout(function () {
        $("#modalItemsWithTare").appendTo("body").modal("show");
    }, 500);
}

function htmlToAddItemSales(
    index
    , ArticleId
    , Code
    , Article
    , UnitOfMeasureId
    , UnitOfMeasure
    , Comments
    , Amount
    , Tare
    , SubTotalWeight
) {

    var html = '<tr>';
    html += '<td class="text-center">';
    html += '<input type="hidden" name="SaleItemVM[' + index + '].Index" class="form-control text-center index" style="max-width: 80px; min-width: 50px;" value="' + (index + 1) + '" readonly="readonly">';
    html += '<span>' + (index + 1) + '</span>'
    html += '</td>';
    html += '<td>';
    html += '<input disabled  type="hidden" id="SaleItemVM[' + index + '].Article" name="SaleItemVM[' + index + '].Article" class="form-control"  value="' + Code + " | " + Article + '">';
    html += '<input type="hidden" id="SaleItemVM[' + index + '].ArticleId" name="SaleItemVM[' + index + '].ArticleId" class="form-control numeric" data-ArticleId="" value="' + ArticleId + '">';
    html += '<span>' + Code + " | " + Article + '</span>'
    html += '</td>';
    html += '<td>';
    html += '<input disabled  type="hidden" id="SaleItemVM[' + index + '].UnitOfMeasure" name="SaleItemVM[' + index + '].UnitOfMeasure" class="form-control"  value="' + UnitOfMeasure + '">';
    html += '<input type="hidden" id="SaleItemVM[' + index + '].UnitOfMeasureId" name="SaleItemVM[' + index + '].UnitOfMeasureId" class="form-control numeric"  value="' + UnitOfMeasureId + '">';
    html += '<span>' + UnitOfMeasure + '</span>'
    html += '</td>';

    html += '<td>';
    html += '<textarea  rows="3" type="text" id="SaleItemVM[' + index + '].Comments" name="SaleItemVM[' + index + '].Comments" class="form-control">' + Comments + '</textarea>';
    html += '</td>';
    html += '<td>';
    html += '<input   type="number" id="SaleItemVM[' + index + '].Amount" name="SaleItemVM[' + index + '].Amount" class="form-control numeric text-right AmountArticleTable" readonly="readonly" data-AmountArticle=""  min="1" value="' + Amount + '">';
    html += '</td>';
    html += '<td>';
    html += '<input   type="number" id="SaleItemVM[' + index + '].Tare" name="SaleItemVM[' + index + '].Tare" class="form-control numeric text-right tare" data-tare=""  min="o" value="' + Tare + '">';
    html += '</td>';
    html += '<td>';
    html += '<input   type="number" id="SaleItemVM[' + index + '].SubTotalWeight" name="SaleItemVM[' + index + '].SubTotalWeight" class="form-control numeric text-right "readonly="readonly"  data-subtotalweight=""  min="1" value="' + SubTotalWeight.toFixed(2) + '">';
    html += '</td>';

    html += '<td>';
    html += '<div class="form-group">';
    html += '<div class="input-group">';
    html += '<input type="text" id="SaleItemVM[' + index + '].FileNetWeigth" name="SaleItemVM[' + index + '].FileNetWeigth" data-filenetweigth class="form-control" readonly="readonly">';
    html += '<div class="input-group-prepend ">';
    html += '<div class="input-group-text btn btn-primary btn-file btn-xs">';
    html += '<i class="fas fa-file-upload"></i>';
    html += '<input id="fileNetWeigthToUpload[' + index + ']" name="fileNetWeigthToUpload[' + index + ']" class="fileNetWeigthToUpload" type="file">';
    html += '</div>';
    html += '</div>';
    html += '</div>';
    html += '</div >';
    
    html += '</td>';

    html += '<td>';
    html += '<div class="form-group">';
    html += '<div class="input-group">';
    html += '<input type="text" id="SaleItemVM[' + index + '].FileTare" name="SaleItemVM[' + index + '].FileTare" data-filetare class="form-control" readonly="readonly" >';
    html += '<div class="input-group-prepend ">';
    html += '<div class="input-group-text btn btn-primary btn-file btn-xs">';
    html += '<i class="fas fa-file-upload"></i>';
    html += '<input id="fileTareToUpload[' + index + ']" name="fileTareToUpload[' + index + ']" class="fileTareToUpload" type="file">';
    html += '</div>';
    html += '</div>';
    html += '</div>';
    html += '</div >';

    html += '</td>';


    html += '<td><button type="button"  class="btn btn-outline-danger btn-xs btnDeleteItemSale"><i class="far fa-trash-alt"></i></button> </td>'
    html += '</tr>';
    return html;
}

function updateIndexTableEvaluation() {
    var index = 0;
    var tbody = $("#dtCustomerRequest tbody tr");

    if (tbody.length <= 0) {
        $('#CustomerId').prop('disabled', false);
        $('#CurrencyId').prop('disabled', false);
        $('#WHS_WarehouseId').prop('disabled', false);
    }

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
function ValidateData() {

    var ArticleId = $("#cmbArticles").val();
    var Amount = $("#Amount").val();
    var Id_UnitOfMeasure = $("#UnitMeasureId").val();
    var Cost = $("#Cost").val();
    var RequiredDate = $('#DateRequiredModal').val();

    var Valid = true;

    if (ArticleId === null || ArticleId === "") {
        AddClassValidation(false, 'cmbArticles', labels.Required);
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


    if (RequiredDate === null || RequiredDate === "") {
        AddClassValidation(false, 'DateRequiredModal', labels.Required);
        Valid = false;
    } else
        AddClassValidation(true, 'DateRequiredModal');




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
    $('#CustomerShipToId').html("");
    $('#SaleReferenceId').html('');
    CleanInputsModal();

    if (CustomerId !== '' && CustomerId !== null && WarehouseId !== "" && WarehouseId !== null) {
        showLoading(labels.processing);


        var request = $.ajax({
            url: urls.GetDefaulValuesForCustomer
            , method: 'POST'
            , data:
            {
                CustomerId: CustomerId,
                WarehouseId: WarehouseId
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }



            if (!data.Suspended) {

                if (data.CreditLimit === true) {
                    $('#divCreditLimit').show('slow');

                    $('#CreditLimit').val(data.CreditLimitValue);
                    $('#CreditUsed').val(data.CreditUsed);
                }
                else
                    $('#divCreditLimit').hide('slow');

                if (data.CreditLimit === true) {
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
                    if (ids.action === "AddPrice" || ids.action === "Detail") {
                        $(".nacional").show('slow');
                        $(".ZeroRateCol").show('slow');
                        document.getElementById("tfootSubTotalText").innerHTML = "SubTotal";
                    }
                   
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
                    $('#CustomerShipToId').val(ids.customerShipTo).change();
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




            } else {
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


        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });

    }
}
//Get price and images
function GetPriceArticle() {

    var CustomerId = $('#CustomerId').val();
    var Article = $('#cmbArticles').val();
    var CurrencyId = $('#CurrencyId').val();
    $('#Cost').prop('disabled', true);
    $('#FreePriceArticle').val(false);
    $('#carousel_body').html('');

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
                    $('#FreePriceArticle').val(true);
                }
            }



            if (data.Price > 0)
                $('#Cost').val(data.Price.toFixed(6));

            var imagen = "";
            if (data.ArticleImages != "") {

                var carouselBody = "";
                var imgFirts = true;
                $.each(data.ArticleImages, function (index, img) {
                    console.log(img);
                    imagen = img.replace('~', '');
                    if (imgFirts)
                        carouselBody += '<div class="carousel-item active">';
                    else
                        carouselBody += '<div class="carousel-item">';
                    imgFirts = false;

                    carouselBody += '<img src="' + img.replace('~', '') + '" class="d-block w-100" alt = "...">';
                    carouselBody += '</div> ';

                });

                $('#carousel_body').append(carouselBody);
                $('.carousel-item');



            }



            // $('#img_test').attr('src', imagen);

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });

    }
}
function subTotalWeightForItem() {


    var row = $('#dtCustomerRequest tbody tr');///$(this).parent().parent();


    $.each(row, function (i, val) {
        var Amount = $(val).find('input[data-amountarticle]').val();

     

        var tare = $(val).find('input[data-tare]').val();
        if (tare === undefined || tare == "")
            tare = 0;
        else {
            if (tare < 0)
                $(val).find('input[data-tare]').val(0)
        }
        
        var res = (parseFloat(Amount) - parseFloat(tare)).toFixed(4);

        if (res <= 0) {
            $(val).find('input[data-tare]').val(0);
            res = parseFloat(Amount);
        }

            $(val).find('input[data-subtotalweight]').val(res);
    });
    totalWeight();
}
function totalWeight() {
    var tr = $('#dtCustomerRequest tbody tr ');
    var subtotal = 0;
    $.each(tr, function (i, val) {
        var ItemVal = $(val).find('input[data-subtotalweight]').val();
        if ($.isNumeric( ItemVal))
            subtotal += parseFloat(ItemVal);
    });
    $("#tfootTotalItem").text(subtotal.toFixed(2));
   
}
function deleteArticle(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();
    subTotalWeightForItem();
    updateIndexTableEvaluation();
}
function GetCustomerImmex() {
    var Id = $('#CustomerShipToId').val();

    if (Id != null && Id != "") {
        showLoading(labels.processing);


        var request = $.ajax({
            url: urls.GetCustomerImmex
            , method: 'POST'
            , data: { Id: Id }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }

            if (data) {
                $(".nacional").hide();
                $(".ZeroRateCol").hide('slow');
                document.getElementById("tfootSubTotalText").innerHTML = "Total";
            } else {
                $(".nacional").show();
                $(".ZeroRateCol").show('slow');
                document.getElementById("tfootSubTotalText").innerHTML = "SubTotal";
            }
            $('#Foreign').val(data);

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

    if (value !== undefined || val!=="") {
        if ($.isNumeric(value)) {
            if (parseFloat(value) <= 0) {
                e.currentTarget.value = 1;
            }
        }
    }

    subtotalItemPrice()
}
function subtotalItemPrice() {


    var row = $('#dtCustomerRequest tbody tr');
    

    $.each(row, function (i, val) {
        var Amount = $(val).find('input[data-subtotalweight]').val();
        var Price = $(val).find('input[data-unitprice]').val();
        if ($.isNumeric(Amount) && $.isNumeric(Price)) {
            var subtotalPriceItem = (parseFloat(Amount) * parseFloat(Price)).toFixed(4);
            $(val).find('input[data-subtotal]').val(subtotalPriceItem);
            
        }
        
    });

    subtotalTBPrice();
    

}
function subtotalTBPrice() {


    var row = $('#dtCustomerRequest tbody tr');///$(this).parent().parent();
    var subTotalPrice = 0;

    $.each(row, function (i, val) {
        var subtotalPriceItem = $(val).find('input[data-subtotal]').val();

        if ($.isNumeric(subtotalPriceItem))
            subTotalPrice += parseFloat(subtotalPriceItem);
    });

    $('#tfootTotalPrice').text(subTotalPrice.toFixed(4));
    UpdateTotalIVA(subTotalPrice);

}
function UpdateTotalIVA(total) {
    var totaliva = 0;
    if ($.isNumeric(total))
        totaliva = total * parseFloat(ids.IVA) / 100;
    var data = $('#Foreign').val();
    var ZeroRate = $('input[name="ZeroRate"]:checked').val();

    if ((data === "false" || data === "False" || data == false) && ZeroRate === 'False') {
        $('#tfootIva').text(totaliva.toFixed(4));
    }
    else
        $('#tfootIva').text(0);

    var TotalWithIva = totaliva + total;

    TotalPrice(TotalWithIva);
}
function TotalPrice(TotalWithIva) {


    $('#tfootTotalIVA').text(TotalWithIva.toFixed(4));
}
function showHideSaleRefence() {
    var status = $('input[name=SaleReference]:checked').val();

    if (status === "True")
        $('#DivSaleReferenceId').show('slow');
    else
        $('#DivSaleReferenceId').hide('slow');

    //DivSaleReferenceId
}
function changeZeroRate() {


    var ZeroRate = $('input[name="ZeroRate"]:checked').val();

    if (ZeroRate == 'True')
        $('#tfootIva1').html(labels.Iva + "( 0 %)");
    else
        $('#tfootIva1').html(labels.Iva + "( " + ids.IVA + " %)");

    //SubtotalTable();
    //Subtotal();

}
function deviceChange() {


    var Id = $('#DeviceId').val();

    if (Id === null || Id === "")
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDataDevice
        , method: 'POST'
        , cache: false
        , data: { DeviceId: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#DeviceCode').val(data);

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
function configConnectionToHub() {
    //Referencia al proxy autogenerado para el hub (concentrador).
    var chat = $.connection.eRPHub;
    //-----PARTE 2 (Opcional): JQUERY PARA CONTAR LOS CLIENTES CONECTADOS-----/
    //Crear una función que el hub (concentrador) puede devolver la llamada para mostrar mensajes.
    //chat.client.mostrarConectados = function (contador) {
    //    $("#cantidad").html(contador);
    //}
    //-----FIN PARTE 2-----/
    //Crear una función que el hub (concentrador) puede devolver la llamada para mostrar mensajes.
    chat.client.addNuevoMensajeEnPagina = function (nombre, mensaje) {
        if (nombre == $('#DeviceCode').val()) {

            if ($("#Amount").is(":focus")) {
                $("#Amount").val(mensaje);
            } else {
                if ($("#Tare").is(":focus")) {
                    if (!$('#TareManual').is(":checked"))
                        $("#Tare").val(mensaje);
                }
                    
            }
        }
        
    };
    ;
    //Iniciar la conexión al Hub, Esto es muy importante, si no se inicializa no tenra conexion.
    $.connection.hub.start().done(function () {
        $('#enviarmensaje').click(function () {

        });
    });
}
function toggleTRitems (e) {

    $('.item_' + $(this).attr("data-itemid")).toggle();

    var icon = $(this).find("i");

    if (icon.hasClass("fas fa-angle-double-down")) {
        icon.removeClass("fas fa-angle-double-down");
        icon.addClass("fas fa-angle-double-up");

    } else {
        icon.removeClass("fas fa-angle-double-up");
        icon.addClass("fas fa-angle-double-down");
    }


};

function netWeigthToUpload(e) {
    showLoading(labels.processing);
    var td = $(this).parent().parent().parent().parent().parent().parent();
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

    var extensionsvalid = ['png', 'jpg', 'jpeg'];
    


    if (!validateImage(fileExtension, extensionsvalid)) {
        $(this).val(null);
        $(td).find('input[data-filenetweigth]').val("");
        //$("#PurchaseOrderFileName").val("");
        hideLoading();
        alertModal(labels.error, labels.OnlyExtension+" PNG, JPG, JPEG", 'fa fa-times-circle');
        //return alertModal(labels.fileExtensionError, 'Solo se admiten archivos con extención .pdf', 'fa fa-times-circle');
    } else {
        $(td).find('input[data-filenetweigth]').val(fileName);
  
    }
    hideLoading();
    //saveImage(file);
}

function tareToUpload(e) {
    showLoading(labels.processing);
    var td = $(this).parent().parent().parent().parent().parent().parent();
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

    var extensionsvalid = ['png', 'jpg', 'jpeg'];



    if (!validateImage(fileExtension, extensionsvalid)) {
        $(this).val(null);
        $(td).find('input[data-filetare]').val("");
        //$("#PurchaseOrderFileName").val("");
        hideLoading();
        alertModal(labels.error, labels.OnlyExtension + " PNG, JPG, JPEG", 'fa fa-times-circle');
        //return alertModal(labels.fileExtensionError, 'Solo se admiten archivos con extención .pdf', 'fa fa-times-circle');
    } else {
        $(td).find('input[data-filetare]').val(fileName);

    }
    hideLoading();
    
}

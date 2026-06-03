$(start);

var arrArticle = [];
var CurrentEditTr_Goods = '';
function start() {

    $('#btnAddItem').click(openArticles);
    $("#add_articles").click(modalAdd);
    $('#btnSave').click(save);
    $('#CustomerId').change(getDefaulValuesCustomer);
    getDefaulValuesCustomer();

    $('.ZeroRate').change(zeroRateChange);
    switch (dataValues.Action) {
        case "Create":
            $('.infoReadOnly :input').prop('disabled', false);
            SubtotalTable();
            break;
        case "Edit":
            $('.infoReadOnly :input').prop('disabled', false);
            SubtotalTable();
            break;
        case "Detail":
            $('.infoReadOnly :input').prop('disabled', true);
            $('.btnTabs').prop('disabled', false);
            $("#btnSave").hide();
            $('.ZeroRate').change();
            $('.Retention').change();
            break;
        case "ReplacementXML":
            $('.infoReadOnly :input').prop('disabled', false);
            $('.QuantityToBeSupplied').change(SubtotalForArticle);
            SubtotalTable();
            break;
    }

    
    $('.Retention').change(changeRetention);
    changeRetention();
    $('#TaxeId').change(changeCBXTaxes);
    changeCBXTaxes();
    
    //$('.btnDeleteItemSale').click(deteleItemTb);
    $('.rbtOrderReference').change(orderchange);
    orderchange();

    if (dataValues.ModelWithItems == "True" && dataValues.FromClone==="False") {
        $('#CustomerId').prop('disabled', true);
        $('#Cat_CurrencyId').prop('disabled', true);
        $('.Retention').prop('disabled', true);
        $('#TaxeId').prop('disabled', true);
    }

    if (dataValues.ModelCPWithItemss === "True") {
        $('.TranspInternac').prop('disabled', true);
    }
    $('#cmbArticles').change(cmbArticlesChange);

    //carta porte
    $('.TranspInternac').change(transpInternacionalChange);
    $('#InvoiceTransferInformationVM_IdentificacionVehicularId').change(ChangeIdentificacionVehicular);
    $('.divInternationalDatas').hide('slow');
    transpInternacionalChange();
    $('#nav-carta-porte-tab').hide();
    $('.WithCartaPorte').change(withCartaPorteChange);
    withCartaPorteChange();
    $('#btnAddLocation').click(openModalLocation);
    $('.TypeLocation').change(changeTypeLocation);
    $('.btnDeleteLocation').click(deteleLocationTb);
    $('.btnEditLocation').click(editLocation);

    $('#btnAddGoods').click(openModalGoods);
    $('.btnEditGoods').click(editGoods);
    $('.MaterialPeligroso').change(changeMaterialPligroso);
    $('.materialPeligrosoGroup').hide('slow');
    $('.btnDeleteGoods').click(deteleGoodsTb);
    $('#addOrigins').click(addOrigins);
    $('.btnDeleteOrigins').click(btnDeleteOrigins);
    $('.locationsQuantity').change(locationsQuantityChange);

    $('.timepicker').timepicker({
        timeFormat: 'h:mm p',
        interval: 30,
        minTime: '1',
        maxTime: '11:00pm',
        //defaultTime: '11',
        startTime: '7:00',
        dynamic: false,
        dropdown: true,
        scrollbar: true
    });
    $('.pesokg').change(calcularPesoBrutoTotal);
    
    $('.EntradaSalidaMerc').change(entradaSalidaMercChange);
    entradaSalidaMercChange();

    
    
} 

function save() { 
    showLoading(labels.processing);
    $('.infoReadOnly :input').prop('disabled', false);
    $('#CustomerId').prop('disabled', false);
    $("#btnSave").hide(); 
    $("#FormInvoice").submit();
} 

function openArticles() {
    var Retention = $('input[name="Retention"]:checked').val();

    var currency = $('#Cat_CurrencyId').val();
    var customer = $('#CustomerId').val();

    var valido = true;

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

    if (Retention === "True") {

        var taxe = $('#TaxeId').val();
        if (taxe === '' || taxe === null || taxe === undefined) {
            AddClassValidation(false, 'TaxeId', labels.Required);
            Alert(labels.RequiredTax, "error");
            valido = false;
        } else
            AddClassValidation(true, 'TaxeId', "");
    } 



    if (valido) {
        $('#modalArticles').appendTo('body').modal('show');
    }
}
  
function modalAdd() {

    if (ValidateData() == false)
        return;
    var ArticleId = $("#cmbArticles").val();
    
    $("#modalArticles").appendTo("body").modal("hide");

    var ArticleId = $("#cmbArticles").val(); 
    var Article = $('#cmbArticles option:selected').html(); 
    var Comments = $("#Coments").val();
    var Amount = $("#Amount").val();
    var UnitPrice = $("#UnitPrice").val();
    var SubTotal = Amount * UnitPrice;
    var ImportRequest = $('#ImportRequest').val();

    var tbody = $('#dtCustomerRequest tbody');

    var index = tbody.children().length;
     
    var html = htmlToAddItemSales(
          index
        , ArticleId
        , ""
        , Article
        , ""
        , ""
        , ""
        , Comments
        , Amount
        , UnitPrice
        , SubTotal
        , ""
        , ImportRequest
    );
     
    $(html).appendTo(tbody);

    $(".numeric").forceNumeric();
    CleanInputsModal();
    $('.AmountArticleTable').change(SubtotalForArticle);  

    $('#CustomerId').prop('disabled', true);
    $('#Cat_CurrencyId').prop('disabled', true);
    $('#ShipTo').prop('disabled', true);
    $('.Retention').prop('disabled', true);
    $('#TaxeId').prop('disabled', true);
    
     
    SubtotalForArticle();



    setTimeout(function () {
        $("#modalArticles").appendTo("body").modal("show");
    }, 500);
}


function deleteItemInvoiceTb(e) {

    let tr = $(e).parent().parent();
    if (tr === null || tr === undefined)
        return;
    tr.remove();

    

    var index = 0;
    let tbody = $('#dtCustomerRequest>tbody>tr');


    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);
            var name = input.attr('name');
       
            if (name !== undefined) {
          
                name = name.replace(/[0-9]+/g, index);
            
            }
            input.attr('name', name);
        });

        tr.find('textarea').each(function (i, element) {
            var input = $(element);
            var name = input.attr('name');
            if (name !== undefined)
                name = name.replace(/[0-9]+/g, index);
            input.attr('name', name);
        });

        index++;
    });
    SubtotalTable();
    if (tbody.length <= 0) {
        $('#CustomerId').prop('disabled', false);
        $('#Cat_CurrencyId').prop('disabled', false);
        $('#ShipTo').prop('disabled', false);
    }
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
    , UnitPrice
    , SubTotal
    , RequiredDate
    , ImportRequest
) {

    var html = '<tr>';
    html += '<td>';
    html += '<input disabled  type="text" id="Lst_items[' + index + '].Article" name="Lst_items[' + index + '].Article" class="form-control" dataComponentId  value="' + Code + " | " + Article + '">';
    html += '<input type="hidden" id="Lst_items[' + index + '].ArticleId" name="Lst_items[' + index + '].ArticleId" class="form-control numeric" data-ArticleId=""  value="' + ArticleId + '">';
    html += '</td>';
    html += '<td>';
    html += '<input disabled  type="text" id="Lst_items[' + index + '].UnitOfMeasure" name="Lst_items[' + index + '].UnitOfMeasure" class="form-control"  value="' + UnitOfMeasure + '">';
    html += '<input type="hidden" id="Lst_items[' + index + '].UnitOfMeasureId" name="Lst_items[' + index + '].UnitOfMeasureId" class="form-control numeric"    value="' + UnitOfMeasureId + '">';
    html += '</td>'; 
    html += '<td>';
    html += '<textarea  rows="3" type="text" id="Lst_items[' + index + '].Observation" name="Lst_items[' + index + '].Observation" class="form-control"  >' + Comments + '</textarea>';
    html += '</td>';
    html += '<td>';
    html += '<input   type="text" id="Lst_items[' + index + '].ImportRequest" name="Lst_items[' + index + '].ImportRequest" class="form-control" pattern="[0-9]{2} [0-9]{2} [0-9]{4} [0-9]{7}" value="' + ImportRequest + '">';
    html += '</td>';
    html += '<td>';
    html += '<input disabled   type="number" id="Lst_items[' + index + '].QuantityToBeSupplied" name="Lst_items[' + index + '].QuantityToBeSupplied" class="form-control numeric text-right AmountArticleTable" data-AmountArticle=""  min="1" value="' + Amount + '">';
    html += '</td>';
    html += '<td>';
    html += ' <div class="input-group"> <div class="input-group-append" ><span class="input-group-text">$</span></div >';
    html += '<input  disabled type="number" id="Lst_items[' + index + '].UnitPrice" name="Lst_items[' + index + '].UnitPrice" class="form-control numeric text-right" data-UnitPrice=""  value="' + UnitPrice + '"></div >';
    html += '</td>';
    html += '<td>';
    html += ' <div class="input-group"> <div class="input-group-append" ><span class="input-group-text">$</span></div >';
    html += '<input disabled  type="number" id="Lst_items[' + index + '].Importe" name="Lst_items[' + index + '].Importe" data-SubTotal="" class="form-control numeric text-right" value="' + SubTotal + '"></div >';
    html += '</td>';
    html += '<td><button type="button"  class="btn btn-outline-danger btn-xs "  onclick="deleteItemInvoiceTb(this,event)"><i class="far fa-trash-alt"></i></button> </td>'
    html += '</tr>';
    return html;
}

function SubtotalForArticle() {

   

    var row = $(this).parent().parent();

    $.each(row, function (i, val) {
        var Amount = $(val).find('input[data-AmountArticle]').val();

        if (parseFloat(Amount) < 1) {
            Amount = 1;
            $(val).find('input[data-AmountArticle]').val(1);
        }

        var Price = $(val).find('input[data-UnitPrice]').val();
        var subtotal = $(val).find('input[data-SubTotal]').val((parseFloat(Amount) * parseFloat(Price)).toFixed(6));
    });
    SubtotalTable();
}

function CleanInputsModal() {
    $("#error").html(""); 
    $("#Amount").val('');
    $("#UnitPrice").val('');
    $("#Coments").val(''); 
    $("#cmbArticles").val('').change();
    $('#ImportRequest').val('');
}
 
function ValidateData() {

    var ArticleId = $("#cmbArticles").val();
    var Amount = $("#Amount").val();
    var UnitPrice = $("#UnitPrice").val();
    let Coments = $('#Coments').val();
    var Valid = true;

    if (ArticleId == null || ArticleId == "") {
        AddClassValidation(false, 'cmbArticles', labels.Required);
        Valid = false;
    } else
        AddClassValidation(true, 'cmbArticles');
     
    if (Amount == null || Amount == "") {
        AddClassValidation(false, 'Amount');
        Valid = false;
    } else {
        if (parseFloat(Amount) <= 0) {
            AddClassValidation(false, 'Amount', labels.GreaterThan + " 0");
            Valid = false;
        } else
            AddClassValidation(true, 'Amount');
    }  

    if (UnitPrice == null || UnitPrice == "") {
        AddClassValidation(false, 'UnitPrice');
        Valid = false;
    } else {
        if (parseFloat(Amount) <= 0) {
            AddClassValidation(false, 'UnitPrice', labels.GreaterThan + " 0");
            Valid = false;
        } else
            AddClassValidation(true, 'UnitPrice');
    }


    if (Coments == null || Coments == "") {
        AddClassValidation(false, 'Coments', labels.Required);
        Valid = false;
    } else
        AddClassValidation(true, 'Coments');

    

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

function SubtotalTable() {
 
    var tr = $('#dtCustomerRequest tbody tr');
    var subtotal = 0;
    $.each(tr, function (i, val) {

        subtotal += parseFloat($(val).find('input[data-SubTotal]').val());
    });
    $("#tfootTotal").text(subtotal.toFixed(6));
    UpdateTotalIVA(subtotal.toFixed(6));
    Total(subtotal);
}

function UpdateTotalIVA(total) {

    var zeroRate = $('input[name="ZeroRate"]:checked').val();
    var totaliva = 0, totalRetencioIva = 0;
    var Retention = $('input[name="Retention"]:checked').val();
    var Foreign = $("#Foreign").val();

    if ($.isNumeric(total))
        totaliva = ((total * parseFloat(ids.IVA)) / 100);

    if ((Foreign === 'false' || Foreign === 'False' ) && (zeroRate === 'false' || zeroRate === 'False' || zeroRate === false))
    {
        $('#tfootIva').text(totaliva.toFixed(6));

        if (Retention === "True") {

            var taxRentention = $('#TaxValueRetention').val();
            if (taxRentention != null && taxRentention != "" && taxRentention != undefined) {

                if ($.isNumeric(total) && $.isNumeric(taxRentention))
                    totalRetencioIva = ((total * parseFloat(taxRentention)) / 100);

                $('#tfootRetentionIva').text(totalRetencioIva.toFixed(6));
            }
        }
    }
    else
    {
        $('#tfootIva').text(0);
    }
}

function Total(subtotal) {

    var totaliva = 0, totalRetencioIva=0;
    var Retention = $('input[name="Retention"]:checked').val();
    var zeroRate = $('input[name="ZeroRate"]:checked').val();

    if ($.isNumeric(subtotal) && ($("#Foreign").val() === 'false' || $("#Foreign").val() === 'False') && (zeroRate === 'false' || zeroRate === 'False' || zeroRate === false)) {
        totaliva = (subtotal * 1.16);

        if (Retention === "True") {

            var taxRentention = $('#TaxValueRetention').val();
            if (taxRentention != null && taxRentention != "" && taxRentention != undefined) {

                if ($.isNumeric(subtotal) && $.isNumeric(taxRentention))
                    totalRetencioIva = ((subtotal * parseFloat(taxRentention)) / 100);
            }
        }
    }
    else
        totaliva = (subtotal);
    $('#tfootTotalIVA').text(totaliva.toFixed(6));
    if (Retention === "True")
            totaliva -= totalRetencioIva;

    $('#tfootTotalIVAR').text(totaliva.toFixed(6));

}


function getDefaulValuesCustomer() {
    var CustomerId = $('#CustomerId').val();
    $('#ShipTo').html('');
    $('#ReferenceId').html('');
    if (CustomerId !== '' && CustomerId !== null) {
        showLoading(labels.Processing);  

        var request = $.ajax({
            url: urls.GetDefaulValuesForCustomer
            , method: 'POST'
            , data: { CustomerId: CustomerId }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.AnUnexpectedError, "error");
                hideLoading();
                return;
            }  


            if (dataValues.currencyId != null && dataValues.currencyId != "")
                $('#Cat_CurrencyId').val(dataValues.currencyId).change();
            else
                $('#Cat_CurrencyId').val(data.Currency).change();

            if (dataValues.wayToPay != null && dataValues.wayToPay != "")
                $('#Cat_SAT_WayToPayId').val(dataValues.wayToPay).change();
                else
                $('#Cat_SAT_WayToPayId').val(data.WayToPay).change();

            if (dataValues.paymentMethodId != null && dataValues.paymentMethodId != "")
                $('#Cat_SAT_PaymentMethodId').val(dataValues.paymentMethodId).change();
            else
                $('#Cat_SAT_PaymentMethodId').val(data.PayMethod).change();

            if (dataValues.UseCFDI != null && dataValues.UseCFDI != "")
                $('#Cat_SAT_UseCFDIId').val(dataValues.UseCFDI).change();
            else
                $('#Cat_SAT_UseCFDIId').val(data.UseCFDI).change();

           

            if (dataValues.PaymentTermsId != null && dataValues.PaymentTermsId != "")
                $('#Cat_PaymentTermsId').val(dataValues.PaymentTermsId).change();
            else
                $('#Cat_PaymentTermsId').val(data.CreditDays).change();


            $('#ShipTo').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data.ShipTo, function (i, item) {
                $('#ShipTo').append($('<option>', {
                    value: item.Id
                    , text: item.Name
                }));
            });

            if (dataValues.ShipToId != null && dataValues.ShipToId != "")
                $('#ShipTo').val(dataValues.ShipToId).change();
            else
                $('#ShipTo').val('').change();


            if (!data.Foreign) {
                $('.div_retention').show('slow');
            }
            else {
                $('.div_retention').hide('slow');
                $('#tfootTotalText').html(labels.Total);
            }


            $('#Foreign').val(data.Foreign);   

            $('#ReferenceId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data.SalesCustomer, function (i, item) {
                $('#ReferenceId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (dataValues.OV_ReferenceId != null && dataValues.OV_ReferenceId != "")
                $('#ReferenceId').val(dataValues.OV_ReferenceId).change();
            else
                $('#ReferenceId').val('').change();
        
            if (data.SuspendedBilling == true) {
                alertModal(labels.warning, labels.MSJ_SuspendedBilling, 'fa fa-exclamation-triangle');
                $('#btnAddItem').hide('slow');
                $('#btnSave').hide('slow');
            } else {
                $('#btnAddItem').show('slow');
                if (dataValues.Action !== "Detail") {
                    $('#btnSave').show('slow');
                }
                
            }

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.FailConnectServer, "error");
        });

    }
}


function changeRetention() {

    var Retention = $('input[name="Retention"]:checked').val();

    if (Retention === "True") {
        $('.trRetencion').show("slow");
        $('.retention_value').show("slow");
        $('#tfootTotalText').html(labels.Subtotal);
    }
    else {
        $('.trRetencion').hide("slow");
        $('.retention_value').hide("slow");
        $('#tfootTotalText').html(labels.Total);
    }

    
}

function changeCBXTaxes() {
    var Id = $('#TaxeId').val();

    if (labels.Action == "Detail") {

        $('#spanRetention').text(parseFloat($('#RetentionRate').val()).toFixed(2) + "%");
        return;
    }

    if (Id == null || Id == '' || Id == undefined)
        return;

    if (Id !== '' && Id !== null) {
        showLoading(labels.Processing);

        var request = $.ajax({
            url: urls.GetValueTax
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
            $('#TaxValueRetention').val(data);
            $('#spanRetention').text(data+"%")
            
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.FailConnectServer, "error");
        });

    }

}

function orderchange() {
    var data = $('input[name="OrderReference"]:checked').val();
    if (data === "True")
        $('.divReference').show('slow');
    else
        $('.divReference').hide('slow');
}

function cmbArticlesChange()
{
    var Article = $('#cmbArticles').val();

    if (Article != "" && Article != null) {

        var ArticleName = $("#cmbArticles option:selected").text().split('|');
        $("#Coments").text(ArticleName[1]); 
        GetPriceArticle();
    }
}

function GetPriceArticle() {

    var CustomerId = $('#CustomerId').val();
    var Article = $('#cmbArticles').val();
    var CurrencyId = $('#Cat_CurrencyId').val();
    $('#UnitPrice').prop('disabled', true);
    //$('#FreePriceArticle').val(false);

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
                
                    $('#UnitPrice').prop('disabled', false);

                if (data.Price == -1) 
                    $('#UnitPrice').val('');
                 else 
                    $('#UnitPrice').val(data.Price.toFixed(6));
                
            } else {
                if (data.Price==-1) {
                    $('#UnitPrice').prop('disabled', false);
                    $('#UnitPrice').val('');
                } else {
                    $('#UnitPrice').prop('disabled', true);
                    $('#UnitPrice').val(data.Price.toFixed(6));
                }   
            }
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });

    }
}

function zeroRateChange() {

    var zeroRate = $('input[name="ZeroRate"]:checked').val();

    if (zeroRate === 'true' || zeroRate === 'True' || zeroRate === true) { 
        $(".iva ").hide();
        $('#Retention_N').prop('checked', true);

    }
    else { 
        $(".iva ").show();
    }  
}

function withCartaPorteChange() {
    var withCartaPorte = $('input[name="WithCartaPorte"]:checked').val();

    if (withCartaPorte === 'true' || withCartaPorte === 'True' || withCartaPorte === true) 
        $('#nav-carta-porte-tab').show('slow');
    else 
        $('#nav-carta-porte-tab').hide('slow');
    
}

///datos carta porte 

function transpInternacionalChange() {
    let transpInternac = $('input[name="InvoiceTransferInformationVM.TranspInternac"]:checked').val();

    if (transpInternac === true || transpInternac === 'True' || transpInternac === 'true') {
        $('.divInternationalDatas').show('slow');
        $('#FraccionArancelaria').prop('disabled', false);
        //$('#UUIDComercioExt').prop('disabled', false);
        $('#Pedimentos').prop('disabled', false);
        
    } else {
        $('.divInternationalDatas').hide('slow');
        $('#FraccionArancelaria').prop('disabled', true);
        //$('#UUIDComercioExt').prop('disabled', false);
        $('#Pedimentos').prop('disabled', true);
        
    }


}

function entradaSalidaMercChange() {
    let entradaSalidaMerc = $('input[name="InvoiceTransferInformationVM.EntradaSalidaMerc"]:checked').val();
    if (entradaSalidaMerc === true || entradaSalidaMerc === 'True' || entradaSalidaMerc === 'true') 
        {
            getCporteRegimenAduanero(true, false);
        }else {
            getCporteRegimenAduanero(false, true);
        }
}
function getCporteRegimenAduanero(importacion, exportacion) {

    $('#InvoiceTransferInformationVM_RegimenAduaneroId').html('');
    showLoading(labels.Processing);
    var request = $.ajax({
        url: urls.GetCporteRegimenAduanero
        , method: "POST"
        , data: {
            Importacion: importacion,
            Exportacion: exportacion
        }
        , cache: false
    });

    request.done(function (data) {
        
        $.each(data, function (i, value) {
            $('#InvoiceTransferInformationVM_RegimenAduaneroId').append($('<option>').text(value.Text).attr('value', value.Value));
            
        });
        $('#InvoiceTransferInformationVM_RegimenAduaneroId').val(dataValues.RegimenAduaneroId).change();
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
    });
}

function openModalLocation() {
    cleanModalLocations();

    ids.CityId = CityId;
    ids.stateId = StateId;

    $('#locationAction').val('add');
    document.getElementById("TypeLocationYes").checked = true;
    changeTypeLocation();
    $('#add_Locations').html(labels.Add);
    $("#modalLocation").appendTo("body").modal("show");
    
}

function addLocations() {

    if (!validateLocationModal())
        return;

    $("#modalLocation").appendTo("body").modal("hide");

    let _TypeLocation = $('input[name="TypeLocation"]:checked').val();
    let _TypeLocationText = "";
    if (_TypeLocation === "0" || _TypeLocation === 0) {
        _TypeLocationText = labels.Origin;
        $('.divDistanciaRecorrida').hide('slow');
    }
    else {
        _TypeLocationText = labels.Destiny;
        $('.divDistanciaRecorrida').show('slow');
    }


    let TypeLocation = _TypeLocation;
    let TypeLocationText = _TypeLocationText;

    let IDLocation = $('#IDLocation').val();
    let RFC = $('#RFC').val();
    let Name = $('#Name').val();
    let numRegIdTrib = $('#numRegIdTrib').val();
    let ResidenciaFiscal = $('#cmbRecidenciaFiscal').val();
    let RecidenciaFiscalName = $('#cmbRecidenciaFiscal option:selected').html();

    if (ResidenciaFiscal === "" || ResidenciaFiscal === undefined || ResidenciaFiscal == null) {
        RecidenciaFiscalName = "";
    }
    let FechaHoraSalidaLlegada = $('#FechaHoraSalidaLlegada').val();
    let HoraSalidaLlegada = $('#HoraSalidaLlegada').val();

    let DistanciaRecorrida = $('#DistanciaRecorrida').val();


    let Street = $('#Street').val();
    let OutdoorNumber = $('#OutdoorNumber').val();
    let InteriorNumber = $('#InteriorNumber').val();
    let Colony = $('#Colony').val();
    let CountryId = $('#CountryId').val();
    let CountryName = $('#CountryId option:selected').html();
    if (CountryId === "" || CountryId === undefined || CountryId == null) {
        CountryName = "";
    }
    let StateId = $('#StateId').val();
    let StateName = $('#StateId option:selected').html();
    if (StateId === "" || StateId === undefined || StateId == null) {
        StateName = "";
    }
    let CityId = $('#CityId').val();
    let CityName = $('#CityId option:selected').html();
    if (CityId === "" || CityId === undefined || CityId == null) {
        CityName = "";
    }
    let PostalCode = $('#PostalCode').val();

    let tbody = $('#dtLocations tbody');
    let locationAction = $('#locationAction').val();

    if (locationAction == "add" || locationAction === undefined || locationAction == null) {
        let index = tbody.children().length;

        let html = locationsHtmlAdd(
            index,
            TypeLocation,
            TypeLocationText,
            IDLocation,
            RFC,
            Name,
            numRegIdTrib,
            ResidenciaFiscal,
            RecidenciaFiscalName,
            FechaHoraSalidaLlegada,
            HoraSalidaLlegada,
            DistanciaRecorrida,
            Street,
            OutdoorNumber,
            InteriorNumber,
            Colony,
            CountryId,
            CountryName,
            StateId,
            StateName,
            CityId,
            CityName,
            PostalCode
        );

        $(html).appendTo(tbody);
        setTimeout(function () {
            changeTypeLocation();
            $("#modalLocation").appendTo("body").modal("show");
        }, 500);

    } else {
        let rows = $('#dtLocations tbody tr');
        $.each(rows, function (index, columns) {
            let _IDLocation = $(columns).find('input[data-idlocation]').val();

            if (_IDLocation === IDLocation) {
                //let index = $(columns).find('input[data-index]').val();

                let html = locationsHtmlAdd(
                    index,
                    TypeLocation,
                    TypeLocationText,
                    IDLocation,
                    RFC,
                    Name,
                    numRegIdTrib,
                    ResidenciaFiscal,
                    RecidenciaFiscalName,
                    FechaHoraSalidaLlegada,
                    HoraSalidaLlegada,
                    DistanciaRecorrida,
                    Street,
                    OutdoorNumber,
                    InteriorNumber,
                    Colony,
                    CountryId,
                    CountryName,
                    StateId,
                    StateName,
                    CityId,
                    CityName,
                    PostalCode
                );
               $(columns).replaceWith(html);

                return true;

            }
        });
    }

    cleanModalLocations();

    $('.btnDeleteLocation').click(deteleLocationTb);
    $('.btnEditLocation').click(editLocation);
    datepickerToday();
    
    $('.timepicker').timepicker({
        timeFormat: 'h:mm p',
        interval: 30,
        minTime: '1',
        maxTime: '11:00pm',
       // defaultTime: '11',
        startTime: '7:00',
        dynamic: false,
        dropdown: true,
        scrollbar: true,
        
    });
    $('.timepicker').trigger('change');
}

function locationsHtmlAdd(
    index,
    TypeLocation,
    TypeLocationText,
    IDLocation, RFC, Name, numRegIdTrib,
    RecidenciaFiscalId,
    RecidenciaFiscalName,
    FechaHoraSalidaLlegada,
    HoraSalidaLlegada,
    DistanciaRecorrida,
    Street,
    OutdoorNumber,
    InteriorNumber,
    Colony,
    CountryId,
    CountryName,
    StateId,
    StateName,
    CityId,
    CityName,
    PostalCode) {

    var html = '<tr>';

    html += '<td>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].Index" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].Index" class="form-control numeric" data-index=""  value="' + index + '">';
    html += '<span>' + IDLocation + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].ID_Ubicacion" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].ID_Ubicacion" class="form-control numeric" data-idlocation=""  value="' + IDLocation + '">';
    html += '</td>';


    html += '<td>';
    html += '<span>' + TypeLocationText + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].TipoUbicacionText" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].TipoUbicacionText" class="form-control numeric" data-TipoUbicacionText=""  value="' + TypeLocationText + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].TipoUbicacion" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].TipoUbicacion" class="form-control numeric" data-typeLocation=""  value="' + TypeLocation + '">';
    html += '</td>';

    html += '<td>';
    html += '<span>' + RFC + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].RFC_RemitenteDestinatario" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].RFC_RemitenteDestinatario" class="form-control numeric" data-rfc=""  value="' + RFC + '">';
    html += '</td>';

    html += '<td>';
    html += '<span>' + Name + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].NombreRemitenteDestinatario" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].NombreRemitenteDestinatario" class="form-control numeric" data-name=""  value="' + Name + '">';
    html += '</td>';

    html += '<td>';
    html += '<span>' + numRegIdTrib + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].NumRegIdTrib" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].NumRegIdTrib" class="form-control numeric" data-numregidtrib=""  value="' + numRegIdTrib + '">';
    html += '</td>';

    html += '<td>';
    html += '<span>' + RecidenciaFiscalName + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].ResidenciaFiscalId" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].ResidenciaFiscalId" class="form-control numeric" data-residenciafiscalid=""  value="' + RecidenciaFiscalId + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].ResidenciaFiscal" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].ResidenciaFiscal" class="form-control numeric" data-residenciaFiscal=""  value="' + RecidenciaFiscalName + '">';
    html += '</td>';

    html += '<td>';
    //html += '<span>' + FechaHoraSalidaLlegada + '</span>';
    //html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].FechaHora_SalidaLlegada" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].FechaHora_SalidaLlegada" class="form-control numeric" data-fechahorasalidallegada=""  value="' + FechaHoraSalidaLlegada + '">';
    html += '<div class="input-group date today">';
    html += '<input type="text" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].FechaHora_SalidaLlegada" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].FechaHora_SalidaLlegada" class="form-control" readonly data-fechahorasalidallegada="" value="' + FechaHoraSalidaLlegada + '">';
    html += '<div class="input-group-append add-on">';
    html += '<span class="input-group-text">';
    html += '<i class="far fa-calendar-alt"></i>';
    html += '</span>';
    html += '</div>';
    html += '</div>';
    html += '</td>';
    

    html += '<td>';
    html += '<input class="form-control timepicker text-center" name = "InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].HoraSalidaLlegada" data-horasalidallegada="" value = "' + HoraSalidaLlegada + '" >';
    
    html += '</td>';
    html += '<td>';
    if (TypeLocation === 0 || TypeLocation==="0" || TypeLocation === false) {
        html += '<input type="number" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].DistanciaRecorrida" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].DistanciaRecorrida" class="form-control  numeric text-right" disabled data-distanciarecorrida=""  value="">';
    } else {
        html += '<input type="number" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].DistanciaRecorrida" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].DistanciaRecorrida" class="form-control  numeric text-right" data-distanciarecorrida=""  value="' + DistanciaRecorrida + '">';
    }

        html += '</td>';

    html += '<td>';


    html += '<span>' + Street + ', #' +
        OutdoorNumber + '/' +
        InteriorNumber + ', ' +
        Colony + ', ' +
        CityName + ' ' + StateName + ' ' + CountryName + ' CP ' + PostalCode + '</span>';

    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].Domicilio" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].Domicilio" class="form-control numeric" data-Domicilio=""  value="' +
        Street + ', #' +
        OutdoorNumber + '/' +
        InteriorNumber + ', ' +
        Colony + ', ' +
        CityName + ' ' + StateName + ' ' + CountryName + ' CP ' + PostalCode
    +'">';

    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].Street" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].Street" class="form-control " data-street=""  value="' + Street + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].OutdoorNumber" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].OutdoorNumber" class="form-control " data-outdoornumber=""  value="' + OutdoorNumber + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].InteriorNumber" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].InteriorNumber" class="form-control " data-interiornumber=""  value="' + InteriorNumber + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].Colony" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].Colony" class="form-control " data-colony=""  value="' + Colony + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].CountryId" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].CountryId" class="form-control numeric" data-countryid=""  value="' + CountryId + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].Country" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].Country" class="form-control " data-CountryName=""  value="' + CountryName + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].StateId" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].StateId" class="form-control numeric" data-stateid=""  value="' + StateId + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].State" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].State" class="form-control " data-StateName=""  value="' + StateName + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].CityId" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].CityId" class="form-control numeric" data-cityid=""  value="' + CityId + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].City" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].City" class="form-control " data-CityName=""  value="' + CityName + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].PostalCode" name="InvoiceTransferInformationVM.Lst_LocationsVM[' + index + '].PostalCode" class="form-control " data-postalcode=""  value="' + PostalCode + '">';

    html += '</td>';
    html += '<td>';
    html += '<button type = "button"  class="btn btn-outline-info btn-xs btnEditLocation"> <i class="fas fa-edit"></i></button>';
    html +='<button type="button"  class="btn btn-outline-danger btn-xs btnDeleteLocation" ><i class="far fa-trash-alt"></i></button>';
    html += '</td> '
    html += '</tr>';
    return html;

}

function changeTypeLocation() {
    let rows = $('#dtLocations tbody tr');

    

    let typeLocation = $('input[name="TypeLocation"]:checked').val();

    
    let _origin = 1, _destinity = 1;
    $.each(rows, function (index, val) {
        let _typeLocation = $(val).find('input[data-typelocation]').val();
        if (_typeLocation === 0 || _typeLocation === '0' || _typeLocation === 'Origen')
            _origin += 1;
        else
            _destinity += 1;
    });

    if (typeLocation === '0' || typeLocation === 0 || typeLocation === 'Origen') {
        if (_origin >= 10) {
            $('#IDLocation').val('OR0000' + _origin);
        } else {
            $('#IDLocation').val('OR00000' + _origin);
        }
        
        $('.divDistanciaRecorrida').hide('slow');
    } else {
        if (_destinity >= 10) {
            $('#IDLocation').val('DE0000' + _destinity);
        } else {
            $('#IDLocation').val('DE00000' + _destinity);
        }
        
        $('.divDistanciaRecorrida').show('slow');
    }
}

function deteleLocationTb(e) {
    
    e.preventDefault();

    var parent = $(this).parent().parent();
   

    parent.remove();

    var index = 0;
    var tbody = $("#dtLocations tbody tr");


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

function editLocation(e) {

    e.preventDefault();
    $('#add_Locations').html(labels.Update);
    var row = $(this).parent().parent();

    let TypeLocation = $(row).find('input[data-typeLocation]').val();


    let IDLocation = $(row).find('input[data-idlocation]').val();
    let RFC = $(row).find('input[data-rfc]').val();
    let Name = $(row).find('input[data-name]').val();
    let numRegIdTrib = $(row).find('input[data-numregidtrib]').val();
    let ResidenciaFiscal = $(row).find('input[data-residenciafiscalid]').val();
    let Distanciarecorrida = $(row).find('input[data-distanciarecorrida]').val();
    let FechaHoraSalidaLlegada = $(row).find('input[data-fechahorasalidallegada]').val();
    let HoraSalidaLlegada = $(row).find('input[data-horasalidallegada]').val();
    

    let Street =$(row).find('input[data-street]').val();
    let OutdoorNumber = $(row).find('input[data-outdoornumber]').val();
    let InteriorNumber = $(row).find('input[data-interiornumber]').val();
    let Colony = $(row).find('input[data-colony]').val();
    let CountryId = $(row).find('input[data-countryid]').val();

    let StateId = $(row).find('input[data-stateid]').val();
    let CityId = $(row).find('input[data-cityid]').val();
    let PostalCode = $(row).find('input[data-postalcode]').val();

    ids.CityId = CityId;
   ids.stateId = StateId;

   
    $('#RFC').val(RFC);
    $('#Name').val(Name);
    $('#numRegIdTrib').val(numRegIdTrib);
    $('#cmbRecidenciaFiscal').val(ResidenciaFiscal);
    $('#DistanciaRecorrida').val(Distanciarecorrida);
    $('#FechaHoraSalidaLlegada').val(FechaHoraSalidaLlegada);
    $('#HoraSalidaLlegada').val(HoraSalidaLlegada);

    //$('#HoraSalidaLlegada').timepicker('setTime', HoraSalidaLlegada);
     $('#Street').val(Street);
     $('#OutdoorNumber').val(OutdoorNumber);
     $('#InteriorNumber').val(InteriorNumber);
    $('#Colony').val(Colony);
    $('#CountryId').val(CountryId).change();

    $('#StateId').val(StateId).change();
    $('#CityId').val(CityId).change();
    $('#PostalCode').val(PostalCode);
    

    $('#locationAction').val('edit');
    $('#IDLocation').val(IDLocation);

    //$('input[name="TypeLocation"]:checked').val(TypeLocation);

    if (TypeLocation === 0 || TypeLocation === '0' || TypeLocation==='Origen') {
        document.getElementById("TypeLocationYes").checked = true;
        $('.divDistanciaRecorrida').hide('slow');
    }
    else {
        document.getElementById("TypeLocationNo").checked = true;
        $('.divDistanciaRecorrida').show('slow');
    }

    changeCountry();
    

    $("#modalLocation").appendTo("body").modal("show");
}
function cleanModalLocations() {
     $('#IDLocation').val('');
    $('#RFC').val('');
    $('#Name').val('');
    $('#numRegIdTrib').val('');
    $('#cmbRecidenciaFiscal').val('').change();
    $('#FechaHoraSalidaLlegada').val('');
    $('#Street').val('');
    $('#OutdoorNumber').val('');
    $('#InteriorNumber').val('');
    $('#Colony').val('');
    $('#CountryId').val('').change();
    $('#StateId').val('').change();
    $('#CityId').val('').change();
    $('#PostalCode').val('');

    
}

function validateLocationModal() {
    let validData = true;
    let typeLocation = $('input[name="TypeLocation"]:checked').val();
    if (typeLocation === '1' || typeLocation === 1)
    {
        let DistanciaRecorrida = $('#DistanciaRecorrida').val();
        if (DistanciaRecorrida === null || DistanciaRecorrida === "" || DistanciaRecorrida == undefined) {
            $('#DistanciaRecorridaError').removeClass('field-validation-valid');
            $('#DistanciaRecorridaError').addClass('field-validation-error');
            validData = false;
        } else {
            $('#DistanciaRecorridaError').addClass('field-validation-valid');
            $('#DistanciaRecorridaError').removeClass('field-validation-error');
        }
        
    }

    let IDLocation = $('#IDLocation').val();
    if (IDLocation === null || IDLocation === "" || IDLocation == undefined) {
        $('#IDLocationError').removeClass('field-validation-valid');
        $('#IDLocationError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#IDLocationError').addClass('field-validation-valid');
        $('#IDLocationError').removeClass('field-validation-error');
    }

    let RFC = $('#RFC').val();
    if (RFC === null || RFC === "" || RFC == undefined) {
        $('#RFCError').removeClass('field-validation-valid');
        $('#RFCError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#RFCError').addClass('field-validation-valid');
        $('#RFCError').removeClass('field-validation-error');
    }




    let FechaHoraSalidaLlegada = $('#FechaHoraSalidaLlegada').val();
    if (FechaHoraSalidaLlegada === null || FechaHoraSalidaLlegada === "" || FechaHoraSalidaLlegada == undefined) {
        $('#FechaHoraSalidaLlegadaError').removeClass('field-validation-valid');
        $('#FechaHoraSalidaLlegadaError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#FechaHoraSalidaLlegadaError').addClass('field-validation-valid');
        $('#FechaHoraSalidaLlegadaError').removeClass('field-validation-error');
    }

    let HoraSalidaLlegada = $('#HoraSalidaLlegada').val();
    if (HoraSalidaLlegada === null || HoraSalidaLlegada === "" || HoraSalidaLlegada == undefined) {
        $('#HoraSalidaLlegadaError').removeClass('field-validation-valid');
        $('#HoraSalidaLlegadaError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#HoraSalidaLlegadaError').addClass('field-validation-valid');
        $('#HoraSalidaLlegadaError').removeClass('field-validation-error');
    }
    //let Street = $('#Street').val();
    //let OutdoorNumber = $('#OutdoorNumber').val();
    //let InteriorNumber = $('#InteriorNumber').val();
    //let Colony = $('#Colony').val();
    let CountryId = $('#CountryId').val();
    if (CountryId === null || CountryId === "" || CountryId == undefined) {
        $('#CountryIdError').removeClass('field-validation-valid');
        $('#CountryIdError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#CountryIdError').addClass('field-validation-valid');
        $('#CountryIdError').removeClass('field-validation-error');
    }

    let StateId = $('#StateId').val();
    if (StateId === null || StateId === "" || StateId == undefined) {
        $('#StateIdError').removeClass('field-validation-valid');
        $('#StateIdError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#StateIdError').addClass('field-validation-valid');
        $('#StateIdError').removeClass('field-validation-error');
    }

    let CityId = $('#CityId').val();

    if (CityId === null || CityId === "" || CityId == undefined) {
        $('#CityIdError').removeClass('field-validation-valid');
        $('#CityIdError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#CityIdError').addClass('field-validation-valid');
        $('#CityIdError').removeClass('field-validation-error');
    }

    let PostalCode = $('#PostalCode').val();
    if (PostalCode === null || PostalCode === "" || PostalCode == undefined) {
        $('#PostalCodeError').removeClass('field-validation-valid');
        $('#PostalCodeError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#PostalCodeError').addClass('field-validation-valid');
        $('#PostalCodeError').removeClass('field-validation-error');
    }

    return validData;
}

function openModalGoods() {

    cleanModalGoods();

    let tbody = $('#dtLocations > tbody');
    let index = tbody.children().length;

    if (index === 0) {
        alertModal(labels.error, "Agregue almenos un origen y un destino en localizaciones", 'fa fa-times-circle');
        return;
    }

    let anyOrigin = false, anyDestination = false;
    let rows = $('#dtLocations > tbody > tr');
    $.each(rows, function (index, val) {
        let _typeLocation = $(val).find('input[data-typelocation]').val();
        let _IDLocation = $(val).find('input[data-idlocation]').val();

        if (_typeLocation === 0 || _typeLocation === '0' || _typeLocation === 'Origen') {

            anyOrigin = true

        }
        else {
            anyDestination = true;
        }

    });


    if (!anyOrigin) {
        alertModal(labels.error, "Agregue almenos un Origen", 'fa fa-times-circle');
        return;
    }

    if (!anyDestination) {
        alertModal(labels.error, "Agregue almenos un Destino", 'fa fa-times-circle');
        return;
    }




    document.getElementById("MaterialPeligrosoNo").checked = true;
    getIdLocationsFromTbLocations();
    addOrigins();
    $('#goodsAction').val('add');
    $('#btn_add_goods').html(labels.Add);
    $('#modalGoods').appendTo('body').modal('show');
}

function addGoods() {


    if (!validateGoodsModal())
        return;


    $("#modalGoods").appendTo("body").modal("hide");


    let MaterialPeligroso = $('input[name="MaterialPeligroso"]:checked').val();

    let BienesTransp = $('#BienesTransp').val();
    let Descripcion = $('#Descripcion').val();
    let Cantidad = $('#Cantidad').val();
    let UnitOfMeasureId = $('#UnitOfMeasureId').val();
    let UnitOfMeasureName = $('#UnitOfMeasureId option:selected').html();
    if (UnitOfMeasureId === "" || UnitOfMeasureId === undefined || UnitOfMeasureId == null) {
        UnitOfMeasureName = "";
    }

    let Dimensiones = $('#Dimensiones').val();
    let Peso_Kg = $('#Peso_Kg').val();

    let MaterialPeligrosoId = $('#CveMaterialPeligroso').val();
    let CveMaterialPeligroso = $('#CveMaterialPeligroso option:selected').html();
    if (MaterialPeligrosoId === "" || MaterialPeligrosoId === undefined || MaterialPeligrosoId == null) {
        CveMaterialPeligroso = "";
    }

    let TipoEmbalajeId = $('#TipoEmbalajeId').val();
    let TipoEmbalajeName = $('#TipoEmbalajeId option:selected').html();
    if (TipoEmbalajeId === "" || TipoEmbalajeId === undefined || TipoEmbalajeId == null) {
        TipoEmbalajeName = "";
    }
    let DescripEmbalaje = $('#DescripEmbalaje').val();
    let CurrencyId = $('#CurrencyId').val();
    let CurrencyName = $('#CurrencyId option:selected').html();
    if (CurrencyId === "" || CurrencyId === undefined || CurrencyId == null) {
        CurrencyName = "";
    }

    let ValorMercancia = $('#ValorMercancia').val();
    let FraccionArancelaria = $('#FraccionArancelaria').val();
    let UUIDComercioExt = $('#UUIDComercioExt').val();
    let Pedimentos = $('#Pedimentos').val();
    let TipoMateriaId = $('#TipoMateriaId').val();
    let TipoMateriaTxt = $('#TipoMateriaId option:selected').html();

    let rowsLocations = $('#dtOriginsDestination tbody tr');
    let locationsData=[];

    $.each(rowsLocations, function (i, row) {

        let _origin = $(row).find('select[data-origin]').val();
        let _destination = $(row).find('select[data-destination]').val();
        let _quantity = $(row).find('input[data-quantity]').val();

        let location = {
            "origin": _origin,
            "destination": _destination,
            "quantity": _quantity
        };
        locationsData.push(location);
    });


    let actionGoods = $('#goodsAction').val();

    if (actionGoods === "add") {
        let tbody = $('#dtGoods > tbody');
        let index = tbody.children().length;

        let html = goodsHtmlAdd(
            index,
            BienesTransp,
            Descripcion,
            Cantidad,
            UnitOfMeasureId,
            UnitOfMeasureName,
            Dimensiones,
            Peso_Kg,
            MaterialPeligroso,
            MaterialPeligrosoId,
            CveMaterialPeligroso,
            TipoEmbalajeId,
            TipoEmbalajeName,
            DescripEmbalaje,
            CurrencyId,
            CurrencyName,
            ValorMercancia,
            FraccionArancelaria,
            UUIDComercioExt,
            locationsData,
            Pedimentos,
            TipoMateriaId,
            TipoMateriaTxt
        );

        $(html).appendTo(tbody);
        setTimeout(function () {
            $("#modalGoods").appendTo("body").modal("show");
        }, 500);
    } else {//edit
        
            index = $(CurrentEditTr_Goods[0]).data("index");

            let html = goodsHtmlAdd(
                index,
                BienesTransp,
                Descripcion,
                Cantidad,
                UnitOfMeasureId,
                UnitOfMeasureName,
                Dimensiones,
                Peso_Kg,
                MaterialPeligroso,
                MaterialPeligrosoId,
                CveMaterialPeligroso,
                TipoEmbalajeId,
                TipoEmbalajeName,
                DescripEmbalaje,
                CurrencyId,
                CurrencyName,
                ValorMercancia,
                FraccionArancelaria,
                UUIDComercioExt,
                locationsData,
                Pedimentos,
                TipoMateriaId,
                TipoMateriaTxt
            );
            $(CurrentEditTr_Goods[0]).replaceWith(html);
            CurrentEditTr_Goods = "";
        
       
    }


    $('.btnDeleteGoods').click(deteleGoodsTb);
    $('.btnEditGoods').click(editGoods);
    $('.pesokg').change(calcularPesoBrutoTotal);
    calcularPesoBrutoTotal();
    cleanModalGoods();
    $('.TranspInternac').prop('disabled', true);
}

function goodsHtmlAdd(
    index,
    BienesTransp,
    Descripcion,
    Cantidad,
    UnitOfMeasureId,
    UnitOfMeasureName,
    Dimensiones,
    Peso_Kg,
    MaterialPeligroso,
    MaterialPeligrosoId,
    CveMaterialPeligroso,
    TipoEmbalajeId,
    TipoEmbalajeName,
    DescripEmbalaje,
    CurrencyId,
    CurrencyName,
    ValorMercancia,
    FraccionArancelaria,
    UUIDComercioExt,
    locationsData,
    Pedimentos,
    TipoMateriaId,
    TipoMateriaTxt

) {
    var html = '<tr data-index="' + index + '">';
    html += '<td>';
    html += '<span>' + BienesTransp + '</span>';
    
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].BienesTransp" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].BienesTransp" class="form-control " data-bienestransp=""  value="' + BienesTransp + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Sys_TipoMateriaId"  name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Sys_TipoMateriaId" class="form-control " data-systipomateria=""  value="' + TipoMateriaId + '">';
    html += '</td>';

    html += '<td>';
    html += '<span>' + Descripcion + " " + TipoMateriaTxt + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Descripcion" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Descripcion" class="form-control numeric" data-description=""  value="' + Descripcion + '">';
    html += '</td>';

    html += '<td>';
    html += '<span>' + Cantidad + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Cantidad" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Cantidad" class="form-control numeric" data-cantidad=""  value="' + Cantidad + '">';
    html += '<table data-tbgoodsquantity="" class="tbgoodsquantity" hidden>';
    html += '<tbody>';
    $.each(locationsData, function (i, value) {

       
        html += '<tr>';
        html += '<td>';
        html += '<input type="hidden"  name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Lst_QuantityTransportedVM[' + i + '].IDOrigen" class="form-control " data-idorigen=""  value="' + value.origin + '">';
        html += '<input type="hidden"  name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Lst_QuantityTransportedVM[' + i + '].IDDestino" class="form-control " data-iddestino=""  value="' + value.destination + '">';
        html += '<input type="hidden"  name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Lst_QuantityTransportedVM[' + i + '].Quantity" class="form-control numeric" data-quantity=""  value="' + value.quantity + '">';                                                                        
        html += '</td>';
        html += '</tr>';

//        html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Lst_QuantityTransportedVM[' + i + '].IDOrigen" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Lst_QuantityTransportedVM[' + i + '].IDOrigen" class="form-control " data-idorigen=""  value="' + value.origin + '">';
//        html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Lst_QuantityTransportedVM[' + i + '].IDDestino" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Lst_QuantityTransportedVM[' + i + '].IDDestino" class="form-control " data-iddestino=""  value="' + value.destination + '">';
//        html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Lst_QuantityTransportedVM[' + i + '].Quantity" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Lst_QuantityTransportedVM[' + i + '].Quantity" class="form-control numeric" data-quantity=""  value="' + value.quantity + '">';
});
html += ' </tbody>';
html += ' </table >';
html += '</td>';

    html += '<td>';
    html += '<span>' + UnitOfMeasureName + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].UnitOfMeasureId" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].UnitOfMeasureId" class="form-control numeric" data-unitofmeasureid=""  value="' + UnitOfMeasureId + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].UnitOfMeasure" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].UnitOfMeasure" class="form-control numeric" data-unitofmeasureidname=""  value="' + UnitOfMeasureName + '">';
    html += '</td>';

    html += '<td>';
    html += '<span>' + Dimensiones + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Dimensiones" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Dimensiones" class="form-control numeric" data-dimensiones=""  value="' + Dimensiones + '">';
    html += '</td>';

    html += '<td>';
    html += '<span>' + (MaterialPeligroso === true || MaterialPeligroso === 'True' || MaterialPeligroso==='true' ? labels.Yes : labels.No) + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].MaterialPeligroso" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].MaterialPeligroso" class="form-control" data-materialpeligroso=""  value="' + MaterialPeligroso + '">';
    html += '</td>';

    html += '<td>';
    html += '<span>' + CveMaterialPeligroso  + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].CveMaterialPeligroso" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].CveMaterialPeligroso" class="form-control" data-cvemateriapPeligroso=""  value="' + CveMaterialPeligroso + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].MaterialPeligrosoId" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].MaterialPeligrosoId" class="form-control" data-materiappeligrosoid=""  value="' + MaterialPeligrosoId + '">';
    html += '</td>';


    html += '<td>';
    html += '<span>' + TipoEmbalajeName + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].TipoEmbalajeId" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].TipoEmbalajeId" class="form-control numeric" data-tipoembalajeid=""  value="' + TipoEmbalajeId + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].TipoEmbalaje" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].TipoEmbalaje" class="form-control " data-TipoEmbalaje=""  value="' + TipoEmbalajeName + '">';
    html += '</td>';

    html += '<td>';
    html += '<span>' + DescripEmbalaje + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].DescripEmbalaje" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].DescripEmbalaje" class="form-control " data-descripembalaje=""  value="' + DescripEmbalaje + '">';
    html += '</td>';

    html += '<td>';
    //html += '<span>' + Peso_Kg + '</span>';
    html += '<input type="number" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Peso_Kg" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Peso_Kg" class="form-control pesokg numeric text-right" data-gpesokg=""  value="' + Peso_Kg + '">';
    html += '</td>';

    html += '<td>';
    html += '<span>' + ValorMercancia + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].ValorMercancia" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].ValorMercancia" class="form-control numeric" data-valornercancia=""  value="' + ValorMercancia + '">';
    html += '</td>';

    html += '<td>';
    html += '<span>' + CurrencyName + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].CurrencyId" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].CurrencyId" class="form-control numeric" data-currencyid=""  value="' + CurrencyId + '">';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Currency" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Currency" class="form-control " data-currency=""  value="' + CurrencyName + '">';
    html += '</td>';
 
    html += '<td>';
    html += '<span>' + FraccionArancelaria + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].FraccionArancelaria" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].FraccionArancelaria" class="form-control " data-fraccionarancelaria=""  value="' + FraccionArancelaria + '">';
    html += '</td>';
    html += '<td>';
    html += '<span>' + UUIDComercioExt + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].UUIDComercioExt" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].UUIDComercioExt" class="form-control " data-uuidcomercioext=""  value="' + UUIDComercioExt + '">';
    html += '</td>';
    html += '<td>';

    html += '<span>' + Pedimentos + '</span>';
    html += '<input type="hidden" id="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Pedimentos" name="InvoiceTransferInformationVM.Lst_GoodsVM[' + index + '].Pedimentos" class="form-control " data-pedimentos=""  value="' + Pedimentos + '">';

    html += '</td>';

    html += '<td>';
    html += '<button type="button"  class="btn btn-outline-info btn-xs btnEditGoods"  ><i class="fas fa-edit"></i></button>';
    html += '<button type="button"  class="btn btn-outline-danger btn-xs btnDeleteGoods" ><i class="far fa-trash-alt"></i></button>';
    html += '</td>';
    html += '</tr>';
    return html;
    

}

function validateGoodsModal() {
    let validData = true;

    //field-validation-valid
    //field-validation-error
    let BienesTransp = $('#BienesTransp').val();
    if (BienesTransp === null || BienesTransp === "" || BienesTransp == undefined) {
        $('#BienesTranspError').removeClass('field-validation-valid');
        $('#BienesTranspError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#BienesTranspError').addClass('field-validation-valid');
        $('#BienesTranspError').removeClass('field-validation-error');
    }
    let Descripcion = $('#Descripcion').val();
    if (Descripcion === null || Descripcion === "" || Descripcion == undefined) {
        $('#DescripcionError').removeClass('field-validation-valid');
        $('#DescripcionError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#DescripcionError').addClass('field-validation-valid');
        $('#DescripcionError').removeClass('field-validation-error');
    }

    let Cantidad = $('#Cantidad').val();
    if (Cantidad === null || Cantidad === "" || Cantidad == undefined) {
        $('#CantidadError').removeClass('field-validation-valid');
        $('#CantidadError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#CantidadError').addClass('field-validation-valid');
        $('#CantidadError').removeClass('field-validation-error');
    }

    let UnitOfMeasureId = $('#UnitOfMeasureId').val();
    if (UnitOfMeasureId === null || UnitOfMeasureId === "" || UnitOfMeasureId == undefined) {
        $('#UnitOfMeasureIdError').removeClass('field-validation-valid');
        $('#UnitOfMeasureIdError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#UnitOfMeasureIdError').addClass('field-validation-valid');
        $('#UnitOfMeasureIdError').removeClass('field-validation-error');
    }

    let Peso_Kg = $('#Peso_Kg').val();
    if (Peso_Kg === null || Peso_Kg === "" || Peso_Kg == undefined) {
        $('#Peso_KgError').removeClass('field-validation-valid');
        $('#Peso_KgError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#Peso_KgError').addClass('field-validation-valid');
        $('#Peso_KgError').removeClass('field-validation-error');
    }
   
    let MaterialPeligroso = $('input[name="MaterialPeligroso"]:checked').val();
    if (MaterialPeligroso === true || MaterialPeligroso === 'True' || MaterialPeligroso === 'true') {
        let MaterialPeligrosoId = $('#CveMaterialPeligroso').val();
        if (MaterialPeligrosoId === null || MaterialPeligrosoId === "" || MaterialPeligrosoId == undefined) {
            $('#MaterialPeligrosoIdError').removeClass('field-validation-valid');
            $('#MaterialPeligrosoIdError').addClass('field-validation-error');
            validData = false;
        } else {
            $('#MaterialPeligrosoIdError').addClass('field-validation-valid');
            $('#MaterialPeligrosoIdError').removeClass('field-validation-error');
        }
        let TipoEmbalajeId = $('#TipoEmbalajeId').val();
        if (TipoEmbalajeId === null || TipoEmbalajeId === "" || TipoEmbalajeId == undefined) {
            $('#TipoEmbalajeIdError').removeClass('field-validation-valid');
            $('#TipoEmbalajeIdError').addClass('field-validation-error');
            validData = false;
        } else {
            $('#TipoEmbalajeIdError').addClass('field-validation-valid');
            $('#TipoEmbalajeIdError').removeClass('field-validation-error');
        }
    }

    let TipoMateria = $('#TipoMateriaId').val();
    if (TipoMateria === null || TipoMateria === "" || TipoMateria == undefined) {
        $('#TipoMateriaIdError').removeClass('field-validation-valid');
        $('#TipoMateriaIdError').addClass('field-validation-error');
        validData = false;
    } else {
        $('#TipoMateriaIdError').addClass('field-validation-valid');
        $('#TipoMateriaIdError').removeClass('field-validation-error');
    }

    
    return validData;


}

function deteleGoodsTb(e) {

    e.preventDefault();

    var parent = $(this).parent().parent();
    parent.remove();

    var index = 0;
    var tbody = $("#dtGoods>tbody>tr");

    if (tbody.length == 0) {
        $('.TranspInternac').prop('disabled', false);
    } else {
        $('.TranspInternac').prop('disabled', true);
    }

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

        let tbLocationGoods = tr.find('table.tbgoodsquantity');

        if (tbLocationGoods.length > 0) {
            let dt = tbLocationGoods[0];

            $(dt).find('tr').each(function (index, tr) {

               $(tr).find('input').each(function (i, element) {
                    let input = $(element);

                    let id = input.attr('id');
                    let name = input.attr('name');
                    console.info(name);
                    //console.info(id);

                    //if (id !== undefined) {
                        
                    //    let nameSplit = id.split('.');
                    //    let newName = (nameSplit[2]).replace(/[0-9]/g, index);
                    //    id = `${nameSplit[0]}.${nameSplit[1]}.${newName}.${nameSplit[3]}`;
                    //}

                  


                    if (name !== undefined) {
                        let nameSplit = name.split('.');
                        let newName = nameSplit[2].replace(/[0-9]/g, index);
                        name = `${nameSplit[0]}.${nameSplit[1]}.${newName}.${nameSplit[3]}`;
                        
                    }
                    console.info(name);
                    //console.info(id);
                    input.attr('name', name);
                });
                console.warn(index);
                console.info(tr);

            });

            
            
        }

        tr.attr("data-index", index);

        index++;
    });
    
    calcularPesoBrutoTotal();
}

function editGoods(e) {
    
    var row = $(this).parent().parent();
    
    CurrentEditTr_Goods = row;

    let BienesTransp = $(row).find('input[data-bienestransp]').val();
    let Descripcion = $(row).find('input[data-description]').val();
    let Cantidad = $(row).find('input[data-cantidad]').val();
    let UnitOfMeasureId = $(row).find('input[data-unitofmeasureid]').val();
    let MaterialPeligroso = $(row).find('input[data-materialpeligroso]').val();
    let MaterialPeligrosoId = $(row).find('input[data-materiappeligrosoid]').val();
    let TipoEmbalajeId = $(row).find('input[data-tipoembalajeid]').val();
    let DescripEmbalaje = $(row).find('input[data-descripembalaje]').val();
    let Peso_Kg = $(row).find('input[data-gpesokg]').val();
    let Dimensiones = $(row).find('input[data-dimensiones]').val();
    let ValorMercancia = $(row).find('input[data-valornercancia]').val();
    let CurrencyId = $(row).find('input[data-currencyid]').val();

    let FraccionArancelaria = $(row).find('input[data-fraccionarancelaria]').val();
    let UUIDComercioExt = $(row).find('input[data-uuidcomercioext]').val();

    let rowsGoodsQuantity = $(row).find('table[data-tbgoodsquantity]>tbody>tr');


    let sys_tipomateria = $(row).find('input[data-systipomateria]').val();
    
    let rowsdtLocations = $('#dtLocations>tbody>tr');
    let originsArray = [];
    let destinationArray = [];
    $.each(rowsdtLocations, function (index, val) {
        let _typeLocation = $(val).find('input[data-typelocation]').val();
        let _IDLocation = $(val).find('input[data-idlocation]').val();

        if (_typeLocation === 0 || _typeLocation === '0' || _typeLocation==='Origen')
            originsArray.push(_IDLocation)
        else
            destinationArray.push(_IDLocation);
    });

    if (rowsGoodsQuantity != null && rowsGoodsQuantity != undefined) {
        let tbody = $('#dtOriginsDestination>tbody');
        tbody.html('');
        let htmlTobody = '';
        $.each(rowsGoodsQuantity, function (index, row) {

            let Origin = $(row).find('input[data-idorigen]').val();
            let Destination = $(row).find('input[data-iddestino]').val();
            let Quantity = $(row).find('input[data-quantity]').val();

             htmlTobody += '<tr>';

            htmlTobody += '<td>';//Origen
            htmlTobody += '<select class="originSelect comboBox form-control" id="locations[' + index + '].Origin" name="locations[' + index + '].Origin" data-origin="" >';
            htmlTobody += '<option value = "" > ' + labels.select + '...</option>'
            $.each(originsArray, function (i, val) {
                if (Origin === val) {
                    htmlTobody += '<option  value = "' + val + '" selected="selected"> ' + val + '</option>'
                }
                else {
                    htmlTobody += '<option value = "' + val + '"> ' + val + '</option>'
                }

            });

            htmlTobody += '</select >';
            htmlTobody += '</td>';

            htmlTobody += '<td>';//Destino
            htmlTobody += '<select class="destinationSelect  comboBox form-control" id="locations[' + index + '].Destination" name="locations[' + index + '].Destination" data-destination="" >';
            htmlTobody += '<option value = "" > ' + labels.select + '</option>'
            $.each(destinationArray, function (i, val) {
                if (Destination === val) {
                    htmlTobody += '<option  value = "' + val + '" selected="selected">' + val + '</option>'
                }
                else {
                    htmlTobody += '<option value = "' + val + '"> ' + val + '</option>'
                }
            });

            htmlTobody += '</select >';
            htmlTobody += '</td>'

            htmlTobody += '<td>'
            htmlTobody += '<input value="' + Quantity + '" id="locations[' + index + '].Quantity" name="locations[' + index + '].Quantity" type="number" class="form-control numeric locationsQuantity" min="1"  data-quantity="" autocomplete="off" />'
            htmlTobody += '</td>'

            htmlTobody += '<td>'
            htmlTobody += '<button type="button"  class="btn btn-outline-danger btn-xs btnDeleteOrigins" ><i class="far fa-trash-alt"></i></button>'
            htmlTobody += '</td>'

            htmlTobody += '</tr>';
        });


        $(htmlTobody).appendTo(tbody);

        comboBox();
        numeric();
        $('.btnDeleteOrigins').click(btnDeleteOrigins);
        $('.locationsQuantity').change(locationsQuantityChange);
    }



    $('#BienesTransp').val(BienesTransp);
    $('#Descripcion').val(Descripcion);
    $('#Cantidad').val(Cantidad);
    $('#UnitOfMeasureId').val(UnitOfMeasureId).change();

    $('#Dimensiones').val(Dimensiones);
    if (MaterialPeligroso === true || MaterialPeligroso === 'True' || MaterialPeligroso === 'true')
        document.getElementById("MaterialPeligrosoYes").checked = true;
    else
        document.getElementById("MaterialPeligrosoNo").checked = true;

    $('#CveMaterialPeligroso').val(MaterialPeligrosoId).change();
    $('#TipoEmbalajeId').val(TipoEmbalajeId).change();
    $('#DescripEmbalaje').val(DescripEmbalaje);
    $('#Peso_Kg').val(Peso_Kg);
    
    $('#ValorMercancia').val(ValorMercancia);
    $('#CurrencyId').val(CurrencyId).change();
    $('#FraccionArancelaria').val(FraccionArancelaria);
    $('#UUIDComercioExt').val(UUIDComercioExt);

    $('#TipoMateriaId').val(sys_tipomateria).change();


    $('#goodsAction').val('edit');
    $('#btn_add_goods').html(labels.Update);
    $('#modalGoods').appendTo('body').modal('show');
}

function changeMaterialPligroso(){
    let materialPeligroso = $('input[name="MaterialPeligroso"]:checked').val();

    if (materialPeligroso === true || materialPeligroso === 'True' || materialPeligroso === 'true') {
        $('.materialPeligrosoGroup').show('slow');
    } else {
        $('.materialPeligrosoGroup').hide('slow');
    }
}

function cleanModalGoods() {

    $('#BienesTransp').val('');
    $('#Descripcion').val('');
    $('#Cantidad').val('');
    $('#UnitOfMeasureId').val('').change();
    $('#Dimensiones').val('');
    $('#Peso_Kg').val('');
    //$('#MaterialPeligroso').val('');
    $('#TipoEmbalajeId').val('').change();
    $('#DescripEmbalaje').val('');
    $('#CurrencyId').val('').change();
    $('#ValorMercancia').val('');
    $('#FraccionArancelaria').val('');
    $('#UUIDComercioExt').val('');
    $('#dtOriginsDestination tbody').html('');
    $('#TipoMateriaId').val('').change();
}

function getIdLocationsFromTbLocations() {
    $('#IDOrigen').html('');
    $('#IDDestino').html('');

    $('#IDOrigen').append($('<option>', { value: '', text: labels.select  }));
    $('#IDDestino').append($('<option>', { value: '', text: labels.select  }));

    let rows = $('#dtLocations tbody tr');
    $.each(rows, function (index, val) {
        let _typeLocation = $(val).find('input[data-TypeLocation]').val();
        let _IDLocation = $(val).find('input[data-IDLocation]').val();

        if (_typeLocation === true || _typeLocation === 'True' || _typeLocation === 'true') {

            $('#IDOrigen').append($('<option>', { value: _IDLocation, text: _IDLocation }));
           
        }
        else {
            $('#IDDestino').append($('<option>', { value: _IDLocation, text: _IDLocation }));
        }
            
    });
}

function addOrigins() {

    let tbody = $('#dtOriginsDestination>tbody');
    let index = tbody.children().length;

    let rows = $('#dtLocations>tbody>tr');
    let originsArray = [];
    let destinationArray = [];
    $.each(rows, function (index, val) {
        let _typeLocation = $(val).find('input[data-typelocation]').val();
        let _IDLocation = $(val).find('input[data-idlocation]').val();

        if (_typeLocation === 0 || _typeLocation === '0' || _typeLocation === 'Origen')
            originsArray.push(_IDLocation)
        else
            destinationArray.push(_IDLocation);
    });



    if (originsArray.length < destinationArray.length) {
        if (destinationArray.length < index) {
            alertModal(labels.error, "Todos los origenes/destinos, han sido usados", 'fa fa-times-circle');
            return;
        }
        
    } else {

        if (originsArray.length <= index) {
            alertModal(labels.error, "Todos los origenes/destinos, han sido usados", 'fa fa-times-circle');
            return;
        }
    }


    let htmlTobody = '<tr>';

    htmlTobody += '<td>';//Origen
    htmlTobody += '<select class="originSelect comboBox form-control" id="locations[' + index + '].Origin" name="locations[' + index + '].Origin" data-origin="" >';
    htmlTobody += '<option value = "" > ' + labels.select + '...</option>'
    $.each(originsArray, function (i, val) {
        if (originsArray.length == 1) {
            htmlTobody += '<option  value = "' + val + '" selected="selected"> ' + val + '</option>'
        }
        else {
            htmlTobody += '<option value = "' + val + '"> ' + val + '</option>'
        }
        
    });

    htmlTobody += '</select >';
    htmlTobody += '</td>';

    htmlTobody += '<td>';//Destino
    htmlTobody += '<select class="destinationSelect  comboBox form-control" id="locations[' + index + '].Destination" name="locations[' + index + '].Destination" data-destination="" >';
    htmlTobody += '<option value = "" > ' + labels.select + '</option>'
    $.each(destinationArray, function (i, val) {
        if (destinationArray.length == 1) {
            htmlTobody += '<option  value = "' + val + '" selected="selected">' + val + '</option>'
        }
        else {
            htmlTobody += '<option value = "' + val + '"> ' + val + '</option>'
        }
    });

    htmlTobody += '</select >';
    htmlTobody += '</td>'

    htmlTobody += '<td>'
    htmlTobody += '<input id="locations[' + index + '].Quantity" name="locations[' + index + '].Quantity" type="number" class="form-control numeric locationsQuantity text-right" min="1"  data-quantity="" autocomplete="off" />'
    htmlTobody += '</td>'

    htmlTobody += '<td>'
    htmlTobody += '<button type="button"  class="btn btn-outline-danger btn-xs btnDeleteOrigins" ><i class="far fa-trash-alt"></i></button>'
    htmlTobody += '</td>'

    htmlTobody += '</tr>';


    $(htmlTobody).appendTo(tbody);

    comboBox();
    numeric();
    $('.btnDeleteOrigins').click(btnDeleteOrigins);
    $('.locationsQuantity').change(locationsQuantityChange);
    
}


function btnDeleteOrigins(e) {

    e.preventDefault();

    var parent = $(this).parent().parent();
    parent.remove();
    var tbody = $("#dtCustomerRequest>tbody>tr");
    reorderIndexTbBody(tbody);
}

function reorderIndexTbBody(tbody) {
    var index = 0;
    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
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

function locationsQuantityChange() {
    var tbody = $("#dtOriginsDestination>tbody>tr");

    let total = 0;
    $.each(tbody, function (index, row) {
        let quantity = $(row).find('input[data-quantity]').val();
        if (quantity !== undefined && quantity !== "" && quantity !== null)
               total+=parseFloat(quantity);
    });

    $('#Cantidad').val(total);
}
function ChangeIdentificacionVehicular() {
    var Id = $('#InvoiceTransferInformationVM_IdentificacionVehicularId').val();

    if (Id !== "" && Id !== null && Id !== undefined) {

        showLoading(labels.processing);


        var request = $.ajax({
            url: urls.GetAssuranceByVehicleIndentification
            , method: 'POST'
            , data: { VehicleIndentificationId: Id }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                hideLoading();
                return;
            }

            $('#InvoiceTransferInformationVM_SeguroId').val(data.SeguroId).change();
            $('#InvoiceTransferInformationVM_TiposFiguraTransporteId').val(data.OperadorId).change();
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();

        });
    }
}
function calcularPesoBrutoTotal() {


    let _rowsTbGoods = $('#dtGoods');
 
    let rowsTbGoods = $('#dtGoods>tbody>tr');

    let pesoBrutoTotal = 0;
    $.each(rowsTbGoods, function (index, cell) {
        let _cantidad = $(cell).find('input[data-gpesokg]').val();
        if (_cantidad !== "" && _cantidad !== undefined && _cantidad !== null) {
            pesoBrutoTotal += parseFloat(_cantidad);
        }
    });
    $("#InvoiceTransferInformationVM_PesoBrutoTotal").val(pesoBrutoTotal);
}


function SendCancel() {
    var IdInvoiceR = $('#IdInvoiceR').val();
    showLoading(labels.processing); 

        var request = $.ajax({
            url: urls.SendCancel
            , method: 'POST'
            , data: { IdInvoiceR: IdInvoiceR }
            , cache: false
        });

    request.done(function (data) {
        if (data.Error === true) {
                Alert(labels.AnUnexpectedError, "error");
                hideLoading();
                return;
            }
        else {
            location.reload();
            }
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.FailConnectServer, "error");
        });

}

var ivaOriginal = {
    texto: $('#tfootIva1').html(),
    monto: $('#tfootIva').html()
};
$('#ShipTo').on('change', function () {

    var shipToId = $(this).val();

    if (!shipToId) return;


    var request = $.ajax({
        url: urls.Get_ShipTo_TypeOperationId
        , method: 'POST'
        , data: { shipToId: shipToId }
        , cache: false
    });

    request.done(function (data) {

        if (data.TypeOperationId === 1) {
            $('#ZeroRateYes').prop('checked', true);
            $('#tfootIva1').html('IVA (0%)');

        } else {
            $('#ZeroRateNO').prop('checked', true);
            $('#tfootIva1').html(ivaOriginal.texto);
        }
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.FailConnectServer, "error");
    });

    
});
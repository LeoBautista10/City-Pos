'use stric';

$(start);

var CurrentTrWorking = undefined;
var _quantityRequested = 0;
let extraDataBarcode = 1;
function start() {

    if (dataValues.ShowWarningValidation === "True" || dataValues.ShowWarningValidation == 'true') {
         Swal.fire({
            icon: "warning",
             title: labels.ThereOneOrMoreErrorsMarckPleaseCheck,
            timer: 4000,
            allowOutsideClick: false,
        });
    }

    $('#btnSave').click(btnSaveClick);
    $('#SA_SaleId').change(saleIdChange);
    $('#BarCodeRead').keydown(BarCodeRead);

    $('#CustomerId').prop('disabled', true);
    $('#CommitmentDate').prop('disabled', true);
    $('.QuantitySupplied').change(lotQuantityChange);

    $('#btnBasic').click(saveDraft);

    PalletSummary()
}

function saveDraft() {
    $('#SaveAsDraft').val(true);
    save();
}

function btnSaveClick() {
    $('#SaveAsDraft').val(false);
    save();
}
function save() {


    showLoading(labels.processing);

    $('.infoReadOnly :input').prop('disabled', false);
   
    $('#btnSave').hide();
    $('#FormPickingList').submit();
}

function saleIdChange() {
    var saleId = $('#SA_SaleId').val();
    $('#dtItemsPickingList>tbody').html('');

    if (saleId == null || saleId === undefined || saleId === "")
        return;
 
    showLoading(labels.processing);
    let _getDataSale = getDataSale(saleId);
    let _getSaleItems = GetSaleItems(saleId);

    Promise.all([_getDataSale, _getSaleItems]).then((values) => {
        ProcessDataSale(values[0]);
        ProcessSaleItems(values[1]);
    }).catch((err) => {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.anUnexpectedError,
            timer: 4000,
        });

        return;
    }).finally(() => {
        hideLoading();
    });

    
}

function ProcessDataSale(data) {
    if (data === 0) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.anUnexpectedError,
            timer: 4000,
        });

        return;
    }

    $('#CustomerId').val(data.CustomerId);
    $('#Customer').val(data.Customer);
    $('#CommitmentDate').val(data.CommitmentDate);


}
function ProcessSaleItems(data) {
    var tbody = $('#dtItemsPickingList>tbody');
    if (data === 0 || data === 1) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.anUnexpectedError,
            timer: 4000,
        });

        return;
    }

    tbody.append(data);

    $('#LotItemFolio').focus();
}

function getDataSale(saleId) {

    return new Promise((resolve, reject) => {
        let request = $.ajax({
            url: urls.GetSaleDataGral
            , method: 'POST'
            , data: { __RequestVerificationToken: getToken(), SaleId: saleId }
            , cache: false
        });

        request.done(function (data) {
            resolve(data);
        });

        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
        });
    });
   
   
    

   
}

function GetSaleItems(saleId) {

    return new Promise((resolve, reject) => {
        let request = $.ajax({
            url: urls.getSaleItems
            , method: 'POST'
            , data: { __RequestVerificationToken: getToken(), SaleId: saleId }
            , cache: false
        });

        request.done(function (data) {
            resolve(data);

        });

        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
            //hideLoading();
            //Swal.fire({
            //    icon: "error",
            //    title: "Oops...",
            //    html: labels.failConnectServer,
            //    timer: 4000,
            //});
        });
    })
   
}

function BarCodeRead(e) {


    var code = e.which || e.keyCode;

    // Backspace and Tab and Enter
    //code === 8 ||
    if (code === 9 || code === 13) {
        let ToSearhData = $(this).val();
        if (ToSearhData !== "" && ToSearhData !== null && ToSearhData.length>2) 
            findItemInTb(ToSearhData);
        
    }

}

async function findItemInTb(BarcodeToSearch) {
    const resultado = interpretarGS1(BarcodeToSearch);
    let ItemCode = resultado.obtenerPorAI("01")?.valor;
    if (ItemCode == undefined) {

        Toast.fire({
            icon: 'warning',
            title: labels.InvalidBarcode
            });
        beep();
        $('#BarCodeRead').val("");
        $('#BarCodeRead').focus();
        return;
    }

    //let Weight = resultado.obtenerPorAI("320")?.valor;//320=pounds

    let _weight = resultado.obtenerPorGrupo('weight');

    let ProductionDate = resultado.obtenerPorAI("13")?.valor;
    if (!ProductionDate)
        ProductionDate = resultado.obtenerPorAI("11")?.valor;

    if (ProductionDate != undefined)
        ProductionDate = convertirFechaGS1(ProductionDate);


    let OtherData = resultado.obtenerPorAI("21")?.valor;


    let trs = $(`#dtItemsPickingList>tbody>tr.${ItemCode}`);

    if (trs.length == 0) {
        beep();
        Toast.fire({
            icon: 'warning',
            title: labels.NoDataFound
        });

        //Swal.fire({
        //    icon: "warning",
        //    title: labels.NoDataFound,
        //    //timer: 5000,
        //    allowOutsideClick: false,
        //});
        $('#BarCodeRead').val("");
        $('#BarCodeRead').focus();
        return;
    }


    

    let wom_base = trs.find('input.uom_code').val();

    let Weight = _weight?.valor;;
    let womConverted = "";
    switch (_weight.AI) {
        case "310"://KG
            womConverted = "KG";
            break;
        case "320": //Libras
            womConverted = "LBS";

            break;

    }



    $('#spanCode').text(ItemCode);
    $('#spanProductionDay').text(ProductionDate.toISOString().split('T')[0]);
    
    $('#spanOtherData').text(OtherData);


    let tr = trs[0];

    let disabledScaning = $(tr).find('button.showTbCodesScaning').prop('disabled');

    if (disabledScaning) {
        Toast.fire({
            icon: 'warning',
            title: labels.ThisOperationIsDisabledForTheScannedProduct
        });
        beep();
        $('#BarCodeRead').val("");
        $('#BarCodeRead').focus();
        return;
    }
    

    let Index = tr.dataset.index;
   

    let tableCodes = $(tr).find('table.dtdataScaning').first();
    let dtTbodyCodes = $(tableCodes).find('tbody');
    let IndexCodes = dtTbodyCodes.children().length;

    let ItemBarCodes = $(tableCodes).find('tbody>tr :input.ItemBarCode');

    let barCodeSaved = false;
    $.each(ItemBarCodes, function (index, input) {

        let codeSaved = $(input).val();
        if (codeSaved === BarcodeToSearch) {
            barCodeSaved = true;
            return;
        }

    });

    if (barCodeSaved === true) {
        beep();
        Toast.fire({
            icon: 'warning',
            title: labels.ThisTagHasAlreadyBeenRead + "=> " + BarcodeToSearch
        });

        $('#BarCodeRead').val("");
        $('#BarCodeRead').focus();


        return;


    }



    let ItemAvalaible = $(tr).find('input.ItemAvailableInStore').val();
    let CurrentQty = $(tr).find('input.QuantityPickingList').val()
    if (CurrentQty === null || CurrentQty === "" || CurrentQty === undefined)
        CurrentQty = 0;
    else
        CurrentQty = parseFloat(CurrentQty);

    if (ItemAvalaible === null || ItemAvalaible === "" || ItemAvalaible === undefined)
        ItemAvalaible = 0;
    else
        ItemAvalaible = parseFloat(ItemAvalaible);

    if (womConverted !== wom_base) {
        showLoading(dataLanguage.processing);

        await GetConversionUOM(womConverted, wom_base).then((data) => {

            if (data == 0) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: `${labels.ConversionOfWeightUnits}(${labels.Required}: ${womConverted}-${wom_base})`,
                    timer: 2000,
                });
                return;
            }
            Weight = Weight * data.Equivalent;
            Weight = parseFloat( Weight.toFixed(2))

        }).catch((err) => {

            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: `${labels.ConversionOfWeightUnits}`,
                timer: 6000,
            });
            return;

        }).finally(() => { hideLoading(); });


    }


    

    CurrentQty += Weight

 

    if (Math.round(ItemAvalaible) < Math.round(CurrentQty, 2)) {

        beep();

        Toast.fire({
            icon: 'warning',
            title: labels.QuantityExceedsInventory
        });

        $('#BarCodeRead').val("");
        $('#BarCodeRead').focus();
        return;
    }
    $('#spanWeight').text(Weight);
    let selectedPallet = $('#Pallet').val();

    let palletOptions = '';

    $('#Pallet option').each(function () {

        let value = $(this).val();

        let selected = value == selectedPallet
            ? 'selected="selected"'
            : '';

        palletOptions += `
        <option value="${value}" ${selected}>
            ${$(this).text()}
        </option>`;
    });
  
    $(tr).find('input.QuantityPickingList').val(CurrentQty.toFixed(2)).prop('disabled', true);

    let newTrHtml = `
                    <tr>
                        <td>
                            <input type="hidden" name="Lst_PickingListItem[${Index}].Lst_DataLabelVM[${IndexCodes}].ItemBarCode" value="${BarcodeToSearch}" class="ItemBarCode"/>
                             <span>${BarcodeToSearch}</span>
                        </td>
                        <td class="d-none d-md-table-cell">
                            <input type="hidden" name="Lst_PickingListItem[${Index}].Lst_DataLabelVM[${IndexCodes}].ItemCode" value="${ItemCode}"/>
                             <span>${ItemCode}</span>
                        </td>
                        <td>
                            <input type="hidden" class="ProductionDate" name="Lst_PickingListItem[${Index}].Lst_DataLabelVM[${IndexCodes}].ProductionDate" value="${ProductionDate.toISOString()}"/>
                             <span>${ProductionDate.toISOString()}</span>
                        </td>
                        <td>
                            <input type="hidden" name="Lst_PickingListItem[${Index}].Lst_DataLabelVM[${IndexCodes}].Weight" value="${Weight}" class="Weight"/>
                             <span>${Weight}</span>
                        </td>
                        <td class="d-none d-md-table-cell">
                            <input type="hidden" name="Lst_PickingListItem[${Index}].Lst_DataLabelVM[${IndexCodes}].OtherData" value="${OtherData}"/>
                             <span>${OtherData}</span>
                        </td>


                    <td>
                        <select
                            name="Lst_PickingListItem[${Index}].Lst_DataLabelVM[${IndexCodes}].Pallet"
                            class="form-control palletRow">

                            ${palletOptions}

                        </select>
                    </td>


                        <td>
                        <button type="button" class="btn btn-outline-danger btn-xs" onclick="deleteTrTbCodes(this)"><i class="far fa-trash-alt"></i></button>
                        </td>
                    </tr>`;

          $(newTrHtml).appendTo(dtTbodyCodes);
    $(dtTbodyCodes)
        .find('tr:last select.palletRow')
        .val(selectedPallet);
    $(tr).find('span.parachuteBoxQty').text(IndexCodes + 1)

    

   
    if (parseFloat(CurrentQty) > 0) {
        //$('.perLot').hide()
        //$('.perBox').show();
        $(tr).find('div.perLot').hide();
        $(tr).find('div.perBox').show();
    } 

    $('#BarCodeRead').val("");
    $('#BarCodeRead').focus();
    

}

function showTbCodes(e) {
    const desktopBody = $('#dtGenericItemsCode > tbody');
    const mobileContainer = $('#dtGenericItemsCodeMobile');

    desktopBody.html('');
    mobileContainer.html('');

    const td = $(e).closest('td');
   
    $(td).find('table.dtdataScaning > tbody > tr').each(function () {

        let selectPallet = $(this).find('select.palletRow');

        let currentSelected = selectPallet.val();

        $('#Pallet option').each(function () {

            let value = $(this).val();

            if (selectPallet.find(`option[value="${value}"]`).length === 0) {

                let newOption = $(this).clone();

                newOption.removeAttr('selected');

                selectPallet.append(newOption);

            }

        });

        selectPallet.val(currentSelected);

    });

    const trs = $(td).find('table.dtdataScaning > tbody > tr').clone();

    CurrentTrWorking = td.parent();

    desktopBody.append(trs);

    // --- Show modal
    $('#modalShowItemCodes').appendTo('body').modal('show');


    deleteTrTbCodes();
    setTotalReadCodesInModal();
}



function deleteTrTbCodes(e) {

    $(e).parent().parent().remove();
    addNewIndexInputs();
    setTotalReadCodesInModal();
}

function setTotalReadCodesInModal() {
    let _total = getTotalGenericItemCodes();
    $('#TotalWeightTbGenericCodesData').html("");
    $('#TotalWeightTbGenericCodesData').html(`<b>${_total?.toFixed(2)}</b>`)
}

function addNewIndexInputs() {
    var index = 0;
    var tbody = $("#dtGenericItemsCode>tbody>tr");

    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.attr('data-index', index);

        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/(ItemBarcodeData\[)(\d+)(\])/, `$1${index}$3`);
            }

            if (name !== undefined) {
                name = name.replace(/(ItemBarcodeData\[)(\d+)(\])/, `$1${index}$3`);


            }

            input.attr('id', id).attr('name', name);
        });



        index++;
    });
}
function getTotalGenericItemCodes() {

    let inputs = $('#dtGenericItemsCode>tbody>tr :input.Weight');
    let _total = 0;
    if (inputs != undefined && inputs.length > 0) {
        $.each(inputs, function (i, input) {
            _total += parseFloat($(input).val())
        });
    }
    return _total;


}

function getTotalBoxesGenericItemCodes() {
    let quantyTrs = $('#dtGenericItemsCode>tbody').children().length;
    return quantyTrs;
}
function saveItemCodeData() {

    $('#modalShowItemCodes').appendTo('body').modal('hide');

    if (CurrentTrWorking === undefined || CurrentTrWorking.length === 0) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: labels.anUnexpectedError
        });

    }

    let NewTotal = getTotalGenericItemCodes();
    $('#dtGenericItemsCode>tbody>tr select.palletRow').each(function () {

        let currentValue = $(this).val();

        $(this).find('option').each(function () {

            if ($(this).val() == currentValue)
                $(this).attr('selected', 'selected');
            else
                $(this).removeAttr('selected');

        });

    });

    let newTrs = $('#dtGenericItemsCode>tbody>tr').clone();

    $(CurrentTrWorking).find('table.dtdataScaning>tbody').html("");
    $(CurrentTrWorking).find('table.dtdataScaning>tbody').append(newTrs);
    $(CurrentTrWorking).find('input.QuantityPickingList').val(NewTotal.toFixed(2));
    $(CurrentTrWorking).find('span.parachuteBoxQty').text(getTotalBoxesGenericItemCodes);
    $('#dtGenericItemsCode>tbody').html("");
   
    if (parseFloat( NewTotal) <= 0) {
        //$('.perLot').show();
        //$('.perBox').show();
        $(CurrentTrWorking).find('div.perLot').show();
        $(CurrentTrWorking).find('div.perBox :button').prop("disabled", false);
        $(CurrentTrWorking).find('table.dtLots>tbody>tr :input.QuantitySupplied').val(0);
        

    } else {
        //$('.perLot').hide()
        //$('.perBox').show();
        $(CurrentTrWorking).find('div.perLot').hide();
        $(CurrentTrWorking).find('div.perBox :button').prop("disabled", false);
    }
    PalletSummary();
    CurrentTrWorking = undefined;
}

function openShowLotsSelectedManual(e, item, QuantityRequested, UOM) {

    _quantityRequested = parseFloat( QuantityRequested);
    $('#dtGenericItemsLot>tbody').html("");
    let td = $(e).parent().parent().parent();
    let trs = $(td).find('table.dtLots>tbody>tr').clone();

    CurrentTrWorking = td.parent();
    $('#dtGenericItemsLot>tbody').append(trs)
    $('#lotManualItem').text(item);
    $('#QuantityRequestLotManual').text(QuantityRequested + " " + UOM);
    $('#modalShowItemsManualLot').appendTo('body').modal('show');

    $('.QuantitySupplied').change(lotQuantityChange);
    let totalCases = $(CurrentTrWorking).find('input.totalCases').val();
    $('#Modal_TotalCases').val(totalCases);
    let quantityPickingList = $(CurrentTrWorking).find('input.QuantityPickingList').val();
    $('#TotalLotsManualTbGenericCodesData').text(quantityPickingList);
  
}

function lotQuantityChange() {
    let tr = $(this).parent().parent();
    let currentRequest = $(this).val();
    let currentQuantity = tr.find('input.CurrentQuantity').val();

    if (currentQuantity === "" || currentQuantity === null || currentQuantity === undefined)
        currentQuantity = 0;
    else
        currentQuantity = parseFloat(currentQuantity);

    if (currentRequest === "" || currentRequest === null || currentRequest === undefined) {
        currentRequest = 0
    } else
        currentRequest = parseFloat(currentRequest);

    if (currentQuantity < currentRequest) {
        $(this).val(0);

        Swal.fire({
            icon: "warning",
            title: "Oops...",
            text: labels.ExceedTheExistenceInTheLot
        });
    }

    
    let TotalToSupplied = getTotalLotsManual();

    let limiteSuperiorPermitido = parseFloat(_quantityRequested) * parseFloat(dataValues.PercentageExcessAllowed);


    if (TotalToSupplied > (_quantityRequested + limiteSuperiorPermitido)) {
        $(this).val(0);

        Swal.fire({
            icon: "warning",
            title: "Oops...",
            text: labels.ExceedsTheAmountRequested
        });

    }
    let totalCases = getTotalCasesLotsManual();

    $('#TotalLotsManualTbGenericCodesData').text(TotalToSupplied.toFixed(2));
    $('#Modal_TotalCases').val(totalCases);

}
function saveLotManualSelected() {
    $('#modalShowItemsManualLot').appendTo('body').modal('hide');

    if (CurrentTrWorking === undefined || CurrentTrWorking.length === 0) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: labels.anUnexpectedError
        });

    }
    
    
    let newTrs = $('#dtGenericItemsLot>tbody>tr').clone();
    let totalCases = $('#Modal_TotalCases').val();
    $(CurrentTrWorking).find('table.dtLots>tbody').html("");
    $(CurrentTrWorking).find('table.dtLots>tbody').append(newTrs);
    let TotalQty = getTotalLotsManual().toFixed(2);
    $(CurrentTrWorking).find('input.QuantityPickingList').val(TotalQty);
    $(CurrentTrWorking).find('span.parachuteBoxQty').text(Math.round(totalCases));
    $(CurrentTrWorking).find('input.totalCases').val(Math.round(totalCases));
    $('#dtGenericItemsLot>tbody').html("");

    _quantityRequested = 0;

    if (parseFloat(TotalQty) <= 0) {
        //$('.perLot').show();
        //$('.perBox :button').prop("disabled", false);
        //$('.BarCodeRead').show();
        $(CurrentTrWorking).find('div.perLot').show();
        $(CurrentTrWorking).find('div.perBox :button').prop("disabled", false);

    } else {
       
       // $('.perLot').show();
       // $('.perBox :button').prop("disabled", true);

        $(CurrentTrWorking).find('div.perLot').show();
        $(CurrentTrWorking).find('div.perBox :button').prop("disabled", true);
        
        
    }
    PalletSummary()
    CurrentTrWorking = undefined;
}

function getTotalLotsManual() {
    let QuantitySupplied = $('#dtGenericItemsLot>tbody>tr :input.QuantitySupplied');
    let TotalToSupplied = 0;
    $.each(QuantitySupplied, function (index, input) {
        let _quantityRequest = $(input).val();
        if (_quantityRequest !== "" && _quantityRequest !== null && _quantityRequest !== undefined) {
            TotalToSupplied += parseFloat(_quantityRequest);
        }
    });

    return TotalToSupplied;
}

function getTotalCasesLotsManual() {
    let trs = $('#dtGenericItemsLot>tbody>tr');
    let TotalToSupplied = 0, TotalCases=0;

    $.each(trs, function (index, tr) {

        let QuantitySupplied = $(tr).find('input.QuantitySupplied').val();
        let avgCase = 1;
        if (QuantitySupplied !== "" && QuantitySupplied !== null && QuantitySupplied !== undefined) {
            QuantitySupplied = parseFloat(QuantitySupplied);
            avgCase = $(tr).find('input.CaseAvgWeight').val();

            if (avgCase !== "" && avgCase !== null && avgCase !== undefined) {
                {
                    if (avgCase > 0) {
                        avgCase = parseFloat(avgCase);
                        TotalCases += QuantitySupplied / avgCase;
                    }
                }

            }
        }


      
    });
    TotalCases = Math.round(TotalCases);

    return TotalCases;
}

function openBuildBarCode(dtGetItems) {

    $('#modalCodeItem').html('');
    $('#modalTotalCases').val(1);
    let trs = $('#dtItemsPickingList>tbody>tr');
    let itemsOptions = "";


    $('#modalCodeItem').append($('<option>', { value: '', text: labels.select }));
    $.each(trs, function (i, tr) {
        tr = $(tr);

        let itsInventory = $(tr).find('input.ItsInventory').val();

        if (itsInventory === undefined || itsInventory.toLowerCase() === 'false')
            return;

        let disabledScaning = $(tr).find('button.showTbCodesScaning').prop('disabled');

        if (disabledScaning === false) {
            let item = tr.find('input.item').val();
            let itemId = tr.find('input.itemId').val();


            if (item && itemId) {
                $('#modalCodeItem').append($('<option>', {
                    value: itemId
                    , text: item
                    , Selected: (trs.length === 2)
                }));
            }
        }



    });

    $('#modalCodeItem').append(itemsOptions);
    $('#modalGenerateBarcode').appendTo('body').modal('show');



}


function openNewPallet() {

    Swal.fire({
        title: labels.AddPallet,
        text: labels.DoWantAddPallet,
        icon: 'question',
        showCancelButton: true,
        confirmButtonText: labels.Yes,
        cancelButtonText: 'No'
    }).then((result) => {

        if (result.isConfirmed) {

            let combo = $("#Pallet");

            // Obtengo los pallet que existen
            let existing = [];

            combo.find("option").each(function () {

                let value = parseInt($(this).val());

                if (!isNaN(value)) {
                    existing.push(value);
                }

            });

            // Buscar primer disponible
            let newValue = 1;

            while (existing.includes(newValue)) {
                newValue++;
            }

            let text = "Pallet " + newValue;

            combo.append(
                $('<option>', {
                    value: newValue,
                    text: text,
                    selected: true
                })
            );

            combo.trigger('change');

            $('#PalletGeneral')
                .html($('#Pallet').html())
                .val('');

            Swal.fire({
                icon: 'success',
                title: labels.PalletAdded,
                timer: 1500,
                showConfirmButton: false
            });

        }

    });

}
function savebuilderBarcode() {

    let inputsTovalidate = $('#modalGenerateBarcode :input');

    if (!validateInputs(inputsTovalidate))
        return;


    let modalCodeItemId = $('#modalCodeItem').val();
    let inputsItemId = $('#dtItemsPickingList>tbody>tr :input.itemId').toArray();
    let modalCodeItem = inputsItemId.find(el => $(el).val() === modalCodeItemId)
    let modalTotalCases = $('#modalTotalCases').val();

    let tr = $(modalCodeItem).parent().parent();

    if (tr === null || tr === "" || tr === undefined || tr.length == 0) {
        return;
    }

    var listaClases = $(tr).attr('class').split(' ');
    if (listaClases.length === 0)
        return;

    let codesItem = listaClases.filter(a => a.length == 14)

    if (codesItem.length === 0)
        return;

    let codeEan = codesItem[0];


    let modalWeight = $('#modalWeight').val();
    let modalExpirationDate = $('#modalExpirationDate').val();
    let SA_SaleId = $('#SA_SaleId').val();
    $('#modalGenerateBarcode').appendTo('body').modal('hide');
    modalTotalCases = parseInt(modalTotalCases);



    for (let i = 0; i < modalTotalCases; i++) {
        let key = getRandomInt(i, 99)


        let barcode = generateGS1Code(codeEan, modalExpirationDate, modalWeight, SA_SaleId + key + extraDataBarcode);
        //$('#BarCodeRead').val(barcode);
        findItemInTb(barcode);
        extraDataBarcode++;
    }



    PalletSummary();
}

function getRandomInt(min, max) {
    return Math.floor(Math.random() * (max - min + 1)) + min;
}

function PalletSummary() {

    let palletData = {};

    let totalBoxes = 0;
    let totalWeight = 0;

 
    // ESCANEADOS


    $('.dtdataScaning tbody tr').each(function () {

        let pallet = $(this)
            .find('select.palletRow')
            .val();

        let weight = parseFloat(
            $(this)
                .find('input.Weight')
                .val()
        ) || 0;

        // SOLO ESCANEADOS
        if (weight <= 0)
            return;

        totalBoxes += 1;
        totalWeight += weight;

        // PALLET
        if (!pallet || pallet.trim() === '')
            return;

        if (!palletData[pallet]) {

            palletData[pallet] = {
                boxes: 0,
                weight: 0
            };
        }

        palletData[pallet].boxes += 1;
        palletData[pallet].weight += weight;
    });

   
    // MANUALES


    $('input.QuantityPickingList').each(function () {

        let tr = $(this).closest('tr');

     
      
        let scanWeight = parseFloat(
            tr.find('input.Weight').val()
        ) || 0;

        if (scanWeight > 0)
            return;

        let manualWeight = parseFloat(
            $(this).val()
        ) || 0;

        let manualBoxes = parseInt(
            tr.find('input.totalCases').val()
        ) || 0;

        // SOLO MANUALES
        if (manualWeight <= 0)
            return;

        totalBoxes += manualBoxes;
        totalWeight += manualWeight;
    });

  
    // HTML   

    let html = '';

    Object.keys(palletData).forEach(function (pallet) {

        let data = palletData[pallet];

        html += `
<div style="
    font-size:12px;
    line-height:16px;
    font-family:monospace;">

    <b>${labels.Pallet} ${pallet}</b>
    - ${labels.Box.toUpperCase()} : ${data.boxes}
    - ${labels.Weight.toUpperCase()} : ${data.weight.toFixed(2)}

</div>
`;
    });

    html += `
<div style="
    margin-top:4px;
    padding-top:4px;
    border-top:1px solid #ccc;
    font-size:12px;
    line-height:16px;
    font-family:monospace;
    font-weight:bold;">

    TOTAL
    - ${labels.Box.toUpperCase()} : ${totalBoxes}
    - ${labels.Weight.toUpperCase()} : ${totalWeight.toFixed(2)}

</div>
`;

    $('#palletSummaryContainer').html(html);
}
'use strict';
$(start);


let CurrentTrWorking = undefined;
let HasItemCodeChanges = false;
let extraDataBarcode = 0;
function start() {

    $('#BarCodeRead').keydown(BarCodeRead);

}

function BarCodeRead(e) {
   

    var code = e.which || e.keyCode;

    // Backspace and Tab and Enter
    //code === 8 ||
    if ( code === 9 || code === 13) {
        let ToSearhData = $(this).val();
        if (ToSearhData !== "" && ToSearhData !== null)
            findItemInTb(ToSearhData);
    }

}

async function findItemInTb(BarcodeToSearch) {
    BarcodeToSearch = BarcodeToSearch.trim()
    const resultado = interpretarGS1(BarcodeToSearch);
    let ItemCode = resultado.obtenerPorAI("01")?.valor;
    if (ItemCode == undefined) {
        beep();
        //Swal.fire({
        //    icon: "warning",
        //    title: labels.NoDataFound,
        //    timer: 5000,
        //    allowOutsideClick: false,
        //});
        Toast.fire({
            icon: 'warning',
            title: labels.InvalidBarcode
        });
        $('#BarCodeRead').val("");
        $('#BarCodeRead').focus();
        
        return;
        
    }


    resultado.obtenerPorAI();

    let _weight = resultado.obtenerPorGrupo('weight');

    if (_weight === undefined) {
        //beep();
        Toast.fire({
            icon: 'warning',
            title: labels.InvalidBarcode
        });
        $('#BarCodeRead').val("");
        $('#BarCodeRead').focus();

        return;
    }

    let trs = $(`#dtArticles>tbody>tr.${ItemCode}`);

    if (trs.length == 0) {
        beep();
        //Swal.fire({
        //    icon: "warning",
        //    title: labels.NoDataFound,
        //    timer: 5000,
        //    allowOutsideClick: false,
        //});
        Toast.fire({
            icon: 'warning',
            title: labels.NoDataFound
        });

        $('#BarCodeRead').val("");
        $('#BarCodeRead').focus();

        return;


    }

    let ProductionDate = resultado.obtenerPorAI("13")?.valor;
    if (!ProductionDate)
        ProductionDate = resultado.obtenerPorAI("11")?.valor;

    if (ProductionDate != undefined)
        ProductionDate = convertirFechaGS1(ProductionDate);


    let OtherData = resultado.obtenerPorAI("21")?.valor;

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

    $('#spanOtherData').text(OtherData??"");
    
   
    let tr = trs[0];//firts tr
    let tableCodes = $(tr).find('table').first();

    let ItemBarCodes = $(tableCodes).find('tbody>tr :input.itembarcode');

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
            title: labels.ThisTagHasAlreadyBeenRead
        });

        
            $('#BarCodeRead').val("");
            $('#BarCodeRead').focus();

        
            return;
       
        
    }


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
            updateQauntityTb(tr, BarcodeToSearch, ItemCode, ProductionDate, Weight.toFixed(2), OtherData);

        }).catch((err) => {

            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: `${labels.ConversionOfWeightUnits}`,
                timer: 6000,
            });
            return;

        }).finally(() => { hideLoading(); });


    } else {
        updateQauntityTb(tr, BarcodeToSearch, ItemCode, ProductionDate, Weight, OtherData);
    }
    $('#spanWeight').text(Weight.toFixed(2));

 
 

    $('#BarCodeRead').val("");
    $('#BarCodeRead').focus();
    recalcTotals();

}

function updateQauntityTb(tr, BarcodeToSearch, ItemCode, ProductionDate, Weight, OtherData) {


    let Index = tr.dataset.index;


    let tableCodes = $(tr).find('table').first();
    let dtTbodyCodes = $(tableCodes).find('tbody');
    let IndexCodes = dtTbodyCodes.children().length;

    let CurrentQty = $(tr).find('input.ToReceive').val()
    if (CurrentQty === null || CurrentQty === "" || CurrentQty === undefined)
        CurrentQty = 0;
    else
        CurrentQty = parseFloat(CurrentQty);

    CurrentQty += parseFloat(Weight);
    $(tr).find('input.ToReceive').val(CurrentQty.toFixed(2)).prop('disabled', true);
    $('.ToReceive[data-index="' + Index + '"]').each(function () {
        $(this).val(CurrentQty.toFixed(2)).prop('disabled', true);
    });


    let newTrHtml = `<tr>
                        <td>
                            <input class="itembarcode" type="hidden" name="Item[${Index}].ItemBarcodeData[${IndexCodes}].ItemBarCode" value="${BarcodeToSearch}" />
                             <span>${BarcodeToSearch}</span>
                        </td>
                        <td>
                            <input type="hidden" name="Item[${Index}].ItemBarcodeData[${IndexCodes}].ItemCode" value="${ItemCode}"/>
                             <span>${ItemCode}</span>
                        </td>
                        <td>
                            <input type="hidden" class="ProductionDate" name="Item[${Index}].ItemBarcodeData[${IndexCodes}].ProductionDate" value="${ProductionDate.toISOString()}"/>
                             <span>${ProductionDate.toISOString()}</span>
                        </td>
                        <td>
                            <input type="hidden" name="Item[${Index}].ItemBarcodeData[${IndexCodes}].Weight" value="${Weight}" class="Weight"/>
                             <span>${Weight}</span>
                        </td>
                        <td>
                            <input type="hidden" name="Item[${Index}].ItemBarcodeData[${IndexCodes}].OtherData" value="${OtherData}" class="OtherData"/>
                             <span>${OtherData}</span>
                        </td>
                        <td>
                        <button type="button" class="btn btn-outline-danger btn-xs" onclick="deleteTrTbCodes(this)"><i class="far fa-trash-alt"></i></button>
                        </td>
                    </tr>
                    `;

    $(newTrHtml).appendTo(dtTbodyCodes);

    $(tr).find('input.ToReceiveCases').val(IndexCodes + 1).prop('disabled', true)
    $(`.parachuteBoxQty[data-index="${Index}"]`).text(IndexCodes + 1);

    let dates = $(tableCodes).find('tbody>tr :input.ProductionDate');

    let LstDates_Productions = [];
    $.each(dates, function (i, inputDate) {
        LstDates_Productions.push(inputDate.value);
    });


    const fechaMenor = LstDates_Productions.reduce((min, actual) => {
        return new Date(actual) < new Date(min) ? actual : min;
    });

    //let newDate = new Date(`${fechaMenor}T10:30`);
    let newDate = new Date(`${fechaMenor}`);
    let datepicker = $(`.packing-date[data-index="${Index}"]`);

    datepicker.datepicker({ format: "yyyy-mm-dd" });
    datepicker.datepicker('setDate', newDate).trigger('change');
}

function showTbCodes(e) {
    // Reset modal
    $('#dtGenericItemsCode>tbody').empty();
    CurrentTrWorking = $(e).closest('tr, .card');
    HasItemCodeChanges = false;
    toggleModalSaveButton(false);

    const $wrapper = $(e).closest('tr, .card');
    CurrentTrWorking = $wrapper;

    // Resolve barcode code / table id
    let code = $wrapper.find('input.ItemBarCode').val() ||
        $wrapper.find('.ItemBarCode').val() ||
        $wrapper.find('.ItemBarCode').text()?.trim();

    if (!code) {
        code = $wrapper.find('table[id]').first().attr('id');
    }

    if (!code) {
        Toast.fire({
            icon: 'error',
            title: labels.anUnexpectedError
        });
        console.warn('showTbCodes: could not resolve item barcode id.');
/*        Swal.fire({ icon: 'error', title: 'Oops...', text: labels.anUnexpectedError });*/
        return;
    }

    // Get target table
    const $sourceTable = $('#' + CSS.escape(code)).first();
    if ($sourceTable.length === 0) {
        Swal.fire({ icon: 'error', title: 'Oops...', text: 'No table found for this item.' });
        return;
    }

    const seen = new Set();
    $sourceTable.find('tbody>tr').each(function () {
        const barcodeVal = $(this).find('.itembarcode').val();
        if (barcodeVal) {
            if (seen.has(barcodeVal)) {
                console.warn('Duplicate barcode row removed:', barcodeVal);
                $(this).remove();
            } else {
                seen.add(barcodeVal);
            }
        }
    });

    // Clone cleaned rows into modal
    const $rows = $sourceTable.find('tbody > tr').clone(false, false);
    $('#dtGenericItemsCode>tbody').append($rows);

    // Show modal
    $('#modalShowItemCodes').appendTo('body').modal('show');

    // Update modal totals
    setTotalReadCodesInModal();
    
}

function deleteTrTbCodes(e) {
    $(e).closest('tr').remove();
    addNewIndexInputs();
    setTotalReadCodesInModal();
    HasItemCodeChanges = true;
    toggleModalSaveButton(true);
}

function toggleModalSaveButton(enable) {
    const $btn = $('#modalShowItemCodes button[onclick="saveItemCodeData()"]');
    if ($btn.length === 0) return; 

    if (enable) {
        $btn.prop('disabled', false)
            .removeClass('btn-secondary')
            .addClass('btn-outline-success')
            .attr('title', '');
    } else {
        $btn.prop('disabled', true)
            .removeClass('btn-outline-success')
            .addClass('btn-secondary')
            .attr('title', 'No changes to save');
    }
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
                name = name.replace(/(ItemBarcodeData\[)(\d+)(\])/,`$1${index}$3`);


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
            _total += parseFloat( $(input).val())
        });
    }
    return _total;
    

}

function getTotalBoxesGenericItemCodes() {
    let quantyTrs = $('#dtGenericItemsCode>tbody').children().length;
    return quantyTrs;
}
function saveItemCodeData() {
    if (!HasItemCodeChanges) {
        $('#modalShowItemCodes').modal('hide');
        return;
    }

    $('#modalShowItemCodes').modal('hide');

    if (!CurrentTrWorking || CurrentTrWorking.length === 0) {
        Swal.fire({ icon: 'error', title: 'Oops...', text: labels.anUnexpectedError });
        return;
    }

    // Identify item code and data-index
    let code = CurrentTrWorking.find('input.ItemBarCode').val() ||
        CurrentTrWorking.find('.ItemBarCode').val() ||
        CurrentTrWorking.find('.ItemBarCode').text()?.trim();

    if (!code) code = CurrentTrWorking.find('table[id]').first().attr('id');
    if (!code) {
        Swal.fire({ icon: 'error', title: 'Oops...', text: 'No table found to update.' });
        return;
    }

    const dataIndex = CurrentTrWorking.attr('data-index');
    const $webRow = $(`#dtArticles>tbody>tr.${code}`);

    // Get updated rows from modal
    const $newRows = $('#dtGenericItemsCode>tbody>tr').clone(false, false);
    const newTotal = getTotalGenericItemCodes();
    const newCount = getTotalBoxesGenericItemCodes();

    // Update the hidden GS1-128 table for this item only
    const $targetTable = $(`#${CSS.escape(code)}`);
    if ($targetTable.length === 0) {
        console.warn('No matching target table found for code:', code);
        return;
    }
    $targetTable.find('tbody').empty().append($newRows);

    // Update totals in the current element (mobile or web)
    CurrentTrWorking.find('input.ToReceive').val(newTotal.toFixed(2));
    //CurrentTrWorking.find('.parachuteBoxQty').text(newCount);
    CurrentTrWorking.find('input.ToReceiveCases').val(newCount);//.prop('disabled', true)

    if (newTotal <= 0) {
        CurrentTrWorking.find('input.ToReceiveCases').prop('disabled', false);
        CurrentTrWorking.find('input.ToReceive').prop('disabled', false);
        
    }

    // Sync mobile to web
    if (CurrentTrWorking.is('.card') && $webRow.length > 0) {
        const $webTable = $webRow.find(`table#${CSS.escape(code)}`);
        $webTable.find('tbody').empty().append($newRows.clone(false, false));
        $webRow.find('input.ToReceive').val(newTotal.toFixed(2));
        $webRow.find('span.parachuteBoxQty').text(newCount);
    }

    // Sync web to mobile
    if (CurrentTrWorking.is('tr') && dataIndex) {
        const $mobileTable = $(`.card[data-index="${dataIndex}"] table#${CSS.escape(code)}`);
        $mobileTable.find('tbody').empty().append($newRows.clone(false, false));
        $(`.card[data-index="${dataIndex}"] .ToReceive`).val(newTotal.toFixed(2));
        $(`.card[data-index="${dataIndex}"] .parachuteBoxQty`).text(newCount);
    }
    recalcTotals();
    // Clean up and reset
    $('#dtGenericItemsCode>tbody').empty();
    CurrentTrWorking = undefined;
    HasItemCodeChanges = false;
    toggleModalSaveButton(false);
    recalcTotals();
}


$(document).on('shown.bs.modal', '#modalShowItemCodes', function () {
    if (window.innerWidth >= 768) return;
    const $mobileContainer = $('#dtGenericItemsCodeMobile');
    $mobileContainer.empty();

   let $block = '';

    $('#dtGenericItemsCode>tbody>tr').each(function (index) {
        const $tr = $(this);
        const barcode = $tr.find('input.itembarcode').val();
        const code = $tr.find('input.ItemCode').val()
        let prod = $tr.find('input.ProductionDate').val();
        const weight = $tr.find('input.Weight').val();
        const other = $tr.find('input.OtherData').val();

        if (prod.length > 9) {
            let _prod = prod.split(" ")

            if (_prod.length > 0)
                prod = _prod[0];
        }
        let btnDelete = "";

        if (dataValues.Action !== "Detail") {
            btnDelete = `<button type="button" class="btn btn-outline-danger btn-xs btn-delete-mobile">
                  <i class="far fa-trash-alt"></i>
                </button>`;
        }

         $block += `
      <div class="barcode-block" data-row-index="${index}">
        <div class="barcode-header">Bar Code:<br><small>${barcode}</small></div>
        <table class="barcode-table">
          <thead>
            <tr>
              <th>Code</th>
              <th>Production date</th>
              <th>Weight</th>
             
              <th></th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td>${code}</td>
              <td>${prod}</td>
              <td>${weight}</td>
             
              <td>
                ${btnDelete}
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    `;
       
    });

    $mobileContainer.append($block);
});


$(document).on('click', '.btn-delete-mobile', function () {
    const $block = $(this).closest('.barcode-block');
    const rowIndex = $block.data('row-index');

    // Remove the matching row from the real hidden table
    const $realRow = $('#dtGenericItemsCode>tbody>tr').eq(rowIndex);
    if ($realRow.length) {
        $realRow.remove();
        addNewIndexInputs();
        setTotalReadCodesInModal();
        HasItemCodeChanges = true;
        toggleModalSaveButton(true);
    }

    // Remove the visible mobile block
    $block.remove();
});



function openBuildBarCode(dtGetItems) {

    $('#modalCodeItem').html('');
    $('#modalTotalCases').val(1);
    let trs = $('#dtArticles>tbody>tr');
    let itemsOptions = "";


    $('#modalCodeItem').append($('<option>', { value: '', text: labels.select }));
    $.each(trs, function (i, tr) {
        tr = $(tr);

        let qty = tr.find('input.ToReceive').val();
        let cases = tr.find('input.ToReceiveCases').val();
        

        if (qty !== "" && cases !== "") {
            qty = parseFloat(qty);
            cases = parseInt(cases);

            if (qty > 0 && cases > 0) {
                let tableCodes = $(tr).find('table>tbody>tr');
                if (tableCodes.length == 0)
                    return true;
            }
        }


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

function savebuilderBarcode() {

    let inputsTovalidate = $('#modalGenerateBarcode :input');

    if (!validateInputs(inputsTovalidate))
        return;


    let modalCodeItemId = $('#modalCodeItem').val();
    let inputsItemId = $('#dtArticles>tbody>tr :input.itemId').toArray();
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
    let SA_SaleId = $('#PurchaseOrderId').val();
    $('#modalGenerateBarcode').appendTo('body').modal('hide');
    modalTotalCases = parseInt(modalTotalCases);



    for (let i = 0; i < modalTotalCases; i++) {
        let key = getRandomInt(i, 99)


        let barcode = generateGS1Code(codeEan, modalExpirationDate, modalWeight, SA_SaleId + key + extraDataBarcode);
        //$('#BarCodeRead').val(barcode);
        findItemInTb(barcode);
        extraDataBarcode++;
    }




}

function getRandomInt(min, max) {
    return Math.floor(Math.random() * (max - min + 1)) + min;
}

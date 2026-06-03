var currentParent = -1;
let BoxWt = 0; //document.querySelector('#BoxWt');
let PalletWt = 0;// document.querySelector('#PalletWt');
'use stric';
$(start);
function start() {

    // Habilitar los campos del formulario para enviar


    switch (dataValues.Action) {
        case "Create":
        case 'Edit':
            $('#btnSave').click(save);
            $('#btnGeneric').html('<i class="fas fa-paper-plane"></i>' + labels.saveSend);
            $('#btnGeneric').click(saveSend);
            $('.tara').change(taraChange);
            $('#btnModalAddItem').click(clickAddNewItem);
            $('.disabled-link').removeClass('disabled-link');
            break;
        //case "Edit":
        //    $('#btnSave').click(save);
        //    $('#btnGeneric').html('<i class="fas fa-paper-plane"></i>' + labels.saveSend);
        //    $('#btnGeneric').click(saveSend);
        //    break;
        case "Detail":
            $('#ExitByManifiestoFrm :input').prop('disabled', true);
            $('.infoReadOnly :input').prop("disabled", true);
            $('#btnSave').hide();
            $('#btnGeneric').hide();
            $('#CollapseItemsResume').collapse();
            break;
        case 'ReturnReception':
            $('#btnSave').click(save);
            $('#btnGeneric').hide();
            $('#ExitByManifiestoFrm :input').not('.QuantityReturn').prop('disabled', true);

            $('.infoReadOnly :input').prop("disabled", true);
            break;
    }

    $('#modalItemId').change(changeItem);
    $('#Close').click(cleanModalItems);
    $('#btn_DeleteCofirm').click(ImageDelete);

}


function changeItem() {
  
    let modalItemId = $("#modalItemId").val();

    console.log("CAMBIA ITEM " + modalItemId)
    cleanModalItemsChange();

    calculateKgAverage(modalItemId, BoxWt, PalletWt);

}
function OpenModalConfirmDelete(Id) {
    $('#IdDeleteImage').val(Id);
    $('#modalQuestionDeleteIMG').appendTo('body').modal('show');

}

//function calculateKgAverage(itemId, pesoTarima, Tarima) {
//    let totalKg = 0;
//    let totalBultosCajas = 0;

   
//    $("#dtExitManifiestoItems .ItemId").each(function () {
//        if ($(this).val() == itemId) {
         
//            let kgPromedioCaja = parseFloat($(this).closest("tr").find(".KGPromedioCaja").val()) || 0;
//            let bultosCajas = parseFloat($(this).closest("tr").find(".BultosCajas").val()) || 0;

    
//            totalKg += kgPromedioCaja * bultosCajas;
//            totalBultosCajas += bultosCajas;
//        }
//    });

  
//    let kgAverage = totalBultosCajas > 0 ? (totalKg / totalBultosCajas).toFixed(2) : 0;

//    console.log(`Total KG: ${totalKg}`);
//    console.log(`Total BultosCajas: ${totalBultosCajas}`);
//    console.log(`Average KGPromedioCaja: ${kgAverage}`);
//}


function calculateKgAverage(itemId, pesoTarima, Tarima) {
    let totalKg = 0;
    let totalBultosCajas = 0;
    let lastBultosCajas = 0; 

   
    $("#dtExitManifiestoItems .ItemId").each(function () {
        if ($(this).val() == itemId) {
            let kgPromedioCaja = parseFloat($(this).closest("tr").find(".KGPromedioCaja").val()) || 0;
            let bultosCajas = parseFloat($(this).closest("tr").find(".BultosCajas").val()) || 0;

            totalKg += kgPromedioCaja * bultosCajas;
            totalBultosCajas += bultosCajas;
            lastBultosCajas = bultosCajas; // Guarda el último valor encontrado de bultosCajas
        }
    });

    let kgAverage = totalBultosCajas > 0 ? (totalKg / totalBultosCajas) : 0;

    
    let quantityBox = parseFloat($("#QuantityBox").val()) || lastBultosCajas;

  
    if (quantityBox > 0) {
        kgBrutos = (quantityBox * kgAverage) + parseFloat(Tarima) + (quantityBox * parseFloat(pesoTarima));

        kgBrutos = Math.round(kgBrutos);

        console.log(`Calculated KgBrutos: ${kgBrutos}`);

 
        $("#kgGross").val(kgBrutos);
        $("#QuantityBox").val(quantityBox);
    }

    console.log(`Total KG: ${totalKg}`);
    console.log(`Total BultosCajas: ${totalBultosCajas}`);
    console.log(`Average KGPromedioCaja: ${kgAverage}`);
    console.log(`QuantityBox (final): ${quantityBox}`);
   
}




function save() {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#ExitByManifiestoFrm :input').prop('disabled', false);
    $('#ExitByManifiestoFrm').submit();
}

function saveSend() {
    $('#SaveSend').val(true);
    save();
}

function addItemRowsManifiesto(e, Parent, groupParent) {
    cleanModalItems();

    currentParent = Parent;

    let ParentData = $('.Parent_' + Parent + ' :input');
    var _BoxWt = ParentData.filter('.BoxWt').val();
    var _PalletWt = ParentData.filter('.PalletWt').val();

    BoxWt = parseFloat(_BoxWt);
    PalletWt = parseFloat(_PalletWt);

    $('#modalItemId').html('');
    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetChildItems
        , method: 'POST'
        , data: { ItemSubGroupId: groupParent }
        , cache: false
    });
    request.done(function (data) {
        if (data === 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }
        $('#modalItemId').append($('<option>', { value: '', text: labels.select, Selected: true }));
        $.each(data, function (i, val) {
            $('#modalItemId').append($('<option>', {
                value: val.Value
                , text: val.Text
            }));
        });

        $('#modalAddItem').appendTo('body').modal('show');
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function clickAddNewItem() {
    let Tovalidate = $('#modalAddItem :input');;
    if (!validateInputs(Tovalidate))
        return;

    showLoading(labels.processing);
    $('#modalAddItem').appendTo('body').modal('hide');

    let modalItemId = $('#modalItemId').val();
    
    let modalItem = $("#modalItemId option:selected").text();
    let quantityBox = $('#QuantityBox').val();
    let KgBrutos = $('#kgGross').val();
    KgBrutos = parseFloat(KgBrutos);
    quantityBox = parseInt(quantityBox);

    let KgNetos = (KgBrutos - ((quantityBox * BoxWt) + PalletWt)).toFixed(2);
    let PesoPromedioCaja = (parseFloat(KgNetos) / quantityBox).toFixed(2);
    let children = $('#dtExitManifiestoItems>tbody>tr.child_parent_' + currentParent);
    let childrenIndex = children.length;
    let htmlRow = getNewRowManifiestoItem(currentParent, childrenIndex, modalItem, modalItemId, quantityBox, KgBrutos, KgNetos, (PalletWt).toFixed(2), PesoPromedioCaja);
    //cleanModalItems();

    if (childrenIndex > 0) {
        children.last().after(htmlRow);
    } else {
        $('#dtExitManifiestoItems>tbody>tr.Parent_' + currentParent).after(htmlRow);
    }
    getResume();
    setTimeout(function () {
        hideLoading();
        $('#modalAddItem').appendTo('body').modal('show');
        calculateKgAverage(modalItemId, BoxWt, PalletWt);
    }, 500);
}

const getNewRowManifiestoItem = (indexParent, indexChild, itemName, itemId, bultosCajas, KgBrutos, KgNetos, PesoTarima, KGPromedioCaja) => {

    

    return `<tr class="trchild child_parent_${indexParent}" data-parentid="${indexParent}">
            <td class="text-center">
                <input type="hidden" name="Item[${indexParent}].LstItemManifiesto[${indexChild}].Index"
                    value="${indexChild + 1}" class="index">
                <span class="index">
                    ${indexChild + 1}
                </span>
            </td>
            <td class="text-right">
                <input type="hidden" name="Item[${indexParent}].LstItemManifiesto[${indexChild}].BultosCajas"
                    value="${bultosCajas}" class="BultosCajas">
                ${bultosCajas}
            </td>
            <td class="text-right">
                <input type="hidden" name="Item[${indexParent}].LstItemManifiesto[${indexChild}].KgBrutos"
                    value="${KgBrutos}" class="KgBrutos">
                ${KgBrutos}
            </td>
            <td class="text-right">
                <input type="hidden" name="Item[${indexParent}].LstItemManifiesto[${indexChild}].KgNetos"
                    value="${KgNetos}" class="KgNetos">
                ${KgNetos}
            </td>
            <td>
                <input type="hidden" name="Item[${indexParent}].LstItemManifiesto[${indexChild}].ItemId"
                    value="${itemId}" class="ItemId">
                <input type="hidden" name="Item[${indexParent}].LstItemManifiesto[${indexChild}].Item"
                    value="${itemName}" class="Item">
                ${itemName}
            </td>
            <td class="text-right">
                <input type="hidden" name="Item[${indexParent}].LstItemManifiesto[${indexChild}].PesoTarima"
                    value="${PesoTarima}">
                ${PesoTarima}
            </td>
            <td class="text-right">
                <input type="hidden" name="Item[${indexParent}].LstItemManifiesto[${indexChild}].KGPromedioCaja"
                    value="${KGPromedioCaja}" class="KGPromedioCaja">
                ${KGPromedioCaja}
            </td>
            <td class="text-right">
                <button type="button" class="btn btn-outline-danger btn-xs btnDeleteItem" onclick='deleteItem(this,event)'>
                    <i class="far fa-trash-alt"></i>
                </button>
            </td>
</tr>`;
};

function deleteItem(e) {
    let tr = $(e).parent().parent();
    if (tr === null || tr === undefined)
        return;
    let parentId = tr.data('parentid');
    tr.remove();
    reorderIndex(parentId);
    getResume();
}

function reorderIndex(parentId) {
    let children = $('#dtExitManifiestoItems>tbody>tr.child_parent_' + parentId);
    let index = 0;
    $.each(children, function (i, tr) {
        $(tr).find('span.index').text(index + 1);
        $(tr).find('input.index').val(index + 1);
        $(tr).find('input').each(function (i, element) {
            let input = $(element);
            let name = input.attr('name');
            if (name !== undefined) {
                let nameSplit = name.split('.');
                let newName = nameSplit[1].replace(/[0-9]/g, index);
                name = `${nameSplit[0]}.${newName}.${nameSplit[2]}`;
            }
            input.attr('name', name);
        });
        index++;
    });
}

function cleanModalItems() {
    $('#modalItemId').val('').change();
    $('#UnitMeasureId').val('').change();
    $('#QuantityBox').val('');
    $('#kgGross').val('');
}

function cleanModalItemsChange() {
   
    $('#UnitMeasureId').val('').change();
    $('#QuantityBox').val('');
    $('#kgGross').val('');
}

function getResume() {
    $('#dtItemsResume>tbody>tr').html('');
    let tbodyResume = $('#dtItemsResume>tbody');
    let children = $('#dtExitManifiestoItems>tbody>tr.trchild');
    let allItems = [];
    $.each(children, function (index, tr) {
        allItems.push({
            itemId: $(tr).find('input.ItemId').val(),
            itemName: $(tr).find('input.Item').val(),
            sumbultoscajas: $(tr).find('input.BultosCajas').val(),
            KgBrutos: $(tr).find('input.KgBrutos').val(),
            kgNetos: $(tr).find('input.KgNetos').val(),
            kgPromedioCaja: $(tr).find('input.KGPromedioCaja').val()
        });
    });
    const result = Object.groupBy(allItems, ({ itemId }) => itemId);
    let trs = '';
    let totalBultosCajas = 0;
    let totalKgNetos = 0;

    $.each(result, function (index, val) {
        let sumBultosCajas = val.reduce(function (result, obj) { return result + parseFloat(obj.sumbultoscajas); }, 0);
        let sumKgBrutos = val.reduce(function (result, obj) { return result + parseFloat(obj.KgBrutos); }, 0);
        let sumKgNetos = val.reduce(function (result, obj) { return result + parseFloat(obj.kgNetos); }, 0);
        let sumaPromedioKgCajas = (val.reduce(function (result, obj) { return result + (parseFloat(obj.sumbultoscajas) * parseFloat(obj.kgPromedioCaja)); }, 0)) / sumBultosCajas;

        totalBultosCajas += sumBultosCajas;
        totalKgNetos += sumKgNetos;

        trs += getTrResume(val[0].itemName, sumBultosCajas, sumKgBrutos, sumKgNetos, sumaPromedioKgCajas.toFixed(2))
    });
    $(trs).appendTo(tbodyResume);


    $('#dtItemsResume tfoot').remove();

    // Insertar gran total
    $('#dtItemsResume').append(getTrResumeGranTotal(totalBultosCajas, totalKgNetos));
}

const getTrResume = (itemName, sumBultosCajas, sumKgBrutos, SUmKgNetos, sumaPromedioKgCajas) => {
    return `<tr>
                <td >${itemName}</td>
                <td class="text-right">${sumBultosCajas}</td>
                <td class="text-right">${sumKgBrutos}</td>
                <td class="text-right">${SUmKgNetos}</td>
                <td class="text-right">${sumaPromedioKgCajas}</td>
            </tr>`
}

const getTrResumeGranTotal = (sumBultosCajas, sumKgNetos) => {
    return `<tfoot class="tfoot-large-text">
                <tr>
                    <td><strong>Total</strong></td>
                    <td class="text-right"><strong>${sumBultosCajas.toFixed(2)}</strong></td>
                    <td></td>
                    <td class="text-right"><strong>${sumKgNetos.toFixed(2)}</strong></td>
                    <td></td>
                </tr>
            </tfoot>`;
};


function taraChange(e) {
    let tara = $(this).val();
    let error = false;
    if (!tara) {
        $(this)
            .addClass("input-validation-error")
            .parent()
            .find("span[data-valmsg-for]")
            .removeClass("field-validation-valid")
            .addClass("field-validation-error")
            .text(labels.Required);

        $(this).focus();
        error = true
    }

    if (error == false) {
        if (parseFloat(tara) < 0) {
            $(this)
                .addClass("input-validation-error")
                .parent()
                .find("span[data-valmsg-for]")
                .removeClass("field-validation-valid")
                .addClass("field-validation-error")
                .text(labels.GreaterThanOrEqualTo + " 0");

            $(this).focus();
            error = true;
        }

    } 

    if (!error) {
        $(this)
            .removeClass("input-validation-error")
            .parent()
            .find("span[data-valmsg-for]")
            .addClass("field-validation-valid")
            .removeClass("field-validation-error")
            .text("");

    }
   
}

function getTarasByRow() {

}

//$(document).ready(function () {
//    $('#modalAddItem').on('hidden.bs.modal', function () {
//        cleanModalItems();
//    });
//});






function ImageDelete() {

    var Id = $('#IdDeleteImage').val();

    if (Id == null || Id == "")
        return;
    $('#modalQuestionDeleteIMG').appendTo('body').modal('hide');




    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.DeleteImage
        , method: 'POST'
        , cache: false
        , data: { Id: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alert(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        hideLoading();

        alertModal(labels.successfullyProcessed, labels.successfullyProcessed, 'far fa-check-circle');
        location.reload();



    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
}





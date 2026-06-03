var currentParent = -1;
let BoxWt = 0;// document.querySelector('#BoxWt');
let PalletWt = 0;// document.querySelector('#PalletWt');
const WarehouseId = document.querySelector('#WHS_WarehouseId');
'use stric';
$(start);
function start() {

    //$('.WeightParameter').change(WeightParameterChange);
    $('#btnModalAddItem').click(clickAddNewItem);
    switch (dataValues.Action) {
        case "Create":
        case 'Edit':
            $('#btnSave').click(save);
            $('#btnGeneric').html('<i class="fas fa-paper-plane"></i>' + labels.saveSend);
            $('#btnGeneric').click(saveSend);
            $('.tara').change(taraChange);
            break;
        case "Edit":
            $('#btnSave').click(save);
            $('#btnGeneric').html('<i class="fas fa-paper-plane"></i>' + labels.saveSend);
            $('#btnGeneric').click(saveSend);
            break;
        case "Cancel":
            $('#btnSave').click(save);
            break;
        case "Detail":
            $('#ExitByManifiestoFrm :input').prop('disabled', true);
            $('#btnSave').hide();
            $('#btnGeneric').hide();
            $('#CollapseItemsResume').collapse();
            break;
    }

    $('#modalItemId').change(changeItem);
    $('#Close').click(cleanModalItems);
    $('.trChildren').hide();
}


let selectedUM = null;
function changeItem() {
    let modalItemId = $("#modalItemId").val();

    $('#QuantityBox').prop('disabled', false);
    if (modalItemId !== null && modalItemId !== "") {

        $.ajax({
            url: urls.GetUM,
            method: 'POST',
            data: { ItemId: modalItemId },
            cache: false
        }).done(function (response) {
            if (!response.success) {
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.anUnexpectedError,
                    timer: 2000,
                });
                return;
            }
            selectedUM = response.selectedUM;
            // Seleccionar la UM en el combo existente
            $('#UnitMeasureId').val(String(response.selectedUM)).trigger('change');


            if (response.selectedUM === 1 || response.selectedUM === "1") {
                $('#QuantityBox').prop('disabled', true);
            } else {
                $('#QuantityBox').prop('disabled', false);
            }


            hideLoading();
        }).fail(function () {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }


    cleanModalItemsChange();
    precargaBoxItem(modalItemId);
}


$('#kgGross').on('input', function () {
    if (selectedUM == 1 || selectedUM == "1") {
        const kg = parseFloat($(this).val());
        if (!isNaN(kg) && kg > 0) {
            $('#QuantityBox').val(kg);
        } else {
            $('#QuantityBox').val('');
        }
    }
});


function precargaBoxItem(ItemId) {

    let lastBultosCajas = 0;

    $("#dtExitManifiestoItems .ItemId").each(function () {
        if ($(this).val() == ItemId) {
           
            let bultosCajas = parseFloat($(this).closest("tr").find(".BultosCajas").val()) || 0;

           
            lastBultosCajas = bultosCajas; // Guarda el último valor encontrado de bultosCajas
        }
    });

    let quantityBox = parseFloat($("#QuantityBox").val()) || lastBultosCajas;

    $("#QuantityBox").val(quantityBox);
}

function cleanModalItemsChange() {

    $('#UnitMeasureId').val('').change();
    $('#QuantityBox').val('');
    $('#kgGross').val('');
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
    currentParent = Parent;
    let _WarehouseId = WarehouseId.value;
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
        , data: { ItemSubGroupId: groupParent, WarehouseId:_WarehouseId  }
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

    let totalLecturas = getTotalesByParent(currentParent);
    let ParentTr = $('#dtExitManifiestoItems>tbody>tr.Parent_' + currentParent);
    let TotalSolicitado = ParentTr.find('input.ToDeliver').val();
    TotalSolicitado = parseFloat(TotalSolicitado);
    let exedente = (parseFloat(dataValues.SurplusesPercentage) * TotalSolicitado) / 100;
    let UM_solicitado = ParentTr.find('input.UnitOfMeasure').val();

 

    let KgNetos = (KgBrutos - ((quantityBox * parseFloat(BoxWt)) + parseFloat(PalletWt))).toFixed(2);

    if (UM_solicitado === "XBX") {
        if ((TotalSolicitado + exedente) < (totalLecturas.Cases + quantityBox)) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.ExceedTheAmountToBeDelivered,
                timer: 6000,
            }).then(() => {
                $('#modalAddItem').appendTo('body').modal('show');
            });
            return;
        }

    } else {
        if ((TotalSolicitado + exedente) < (totalLecturas.Kg + parseFloat( KgNetos))) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.ExceedTheAmountToBeDelivered,
                timer: 6000,
            }).then(() => {
                $('#modalAddItem').appendTo('body').modal('show');
            });
            return;
        }


    }




    let PesoPromedioCaja = (parseFloat(KgNetos) / quantityBox).toFixed(2);
    let children = $('#dtExitManifiestoItems>tbody>tr.child_parent_' + currentParent);
    let childrenIndex = children.length;
    let htmlRow = getNewRowManifiestoItem(currentParent, childrenIndex, modalItem, modalItemId, quantityBox, KgBrutos, KgNetos, (parseFloat(PalletWt)).toFixed(2), PesoPromedioCaja);
    $('#kgGross').val('');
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
    }, 500);
}

const getNewRowManifiestoItem = (indexParent, indexChild, itemName, itemId, bultosCajas, KgBrutos, KgNetos, PesoTarima, KGPromedioCaja) => {
    return `<tr class="trchild child_parent_${indexParent}" data-parentid="${indexParent}">
            <td class="text-center">
                <input type="hidden" name="Lst_PickingListItem[${indexParent}].LstItemManifiesto[${indexChild}].Index"
                    value="${indexChild + 1}" class="index">
                <span class="index">
                    ${indexChild + 1}
                </span>
            </td>
            <td class="text-right">
                <input type="hidden" name="Lst_PickingListItem[${indexParent}].LstItemManifiesto[${indexChild}].BultosCajas"
                    value="${bultosCajas}" class="BultosCajas">
                ${bultosCajas}
            </td>
            <td class="text-right">
                <input type="hidden" name="Lst_PickingListItem[${indexParent}].LstItemManifiesto[${indexChild}].KgBrutos"
                    value="${KgBrutos}" class="KgBrutos">
                ${KgBrutos}
            </td>
            <td class="text-right">
                <input type="hidden" name="Lst_PickingListItem[${indexParent}].LstItemManifiesto[${indexChild}].KgNetos"
                    value="${KgNetos}" class="KgNetos">
                ${KgNetos}
            </td>
            <td>
                <input type="hidden" name="Lst_PickingListItem[${indexParent}].LstItemManifiesto[${indexChild}].ItemId"
                    value="${itemId}" class="ItemId">
                <input type="hidden" name="Lst_PickingListItem[${indexParent}].LstItemManifiesto[${indexChild}].Item"
                    value="${itemName}" class="Item">
                ${itemName}
            </td>
            <td class="text-right">
                <input type="hidden" name="Lst_PickingListItem[${indexParent}].LstItemManifiesto[${indexChild}].PesoTarima"
                    value="${PesoTarima}">
                ${PesoTarima}
            </td>
            <td class="text-right">
                <input type="hidden" name="Lst_PickingListItem[${indexParent}].LstItemManifiesto[${indexChild}].KGPromedioCaja"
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
        $(tr).find('input, select, textarea').each(function (i, element) {
            let input = $(element);
            let name = input.attr('name');
            if (name !== undefined) {

                let newName = name.replace(/LstItemManifiesto\[\d+\]/, `LstItemManifiesto[${index}]`);
                input.attr('name', newName);
            }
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

function getResume() {

    
    let totalBultosCajas = 0;
    let totalKgaverange = 0;
    let totalKgBrutos = 0;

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

    $.each(result, function (index, val) {
        let sumBultosCajas = val.reduce(function (result, obj) { return result + parseFloat(obj.sumbultoscajas); }, 0);
        let sumKgBrutos = val.reduce(function (result, obj) { return result + parseFloat(obj.KgBrutos); }, 0);
        let sumKgNetos = val.reduce(function (result, obj) { return result + parseFloat(obj.kgNetos); }, 0);
        let sumaPromedioKgCajas = (val.reduce(function (result, obj) { return result + (parseFloat(obj.sumbultoscajas) * parseFloat(obj.kgPromedioCaja)); }, 0)) / sumBultosCajas;

     
        totalBultosCajas += sumBultosCajas;
        
        totalKgBrutos += sumKgBrutos;

        totalKgaverange += sumaPromedioKgCajas;
         
        trs += getTrResume(val[0].itemName, sumBultosCajas, sumKgBrutos, sumKgNetos, sumaPromedioKgCajas.toFixed(2))
    });
    $(trs).appendTo(tbodyResume);

    
    $('#dtItemsResume>tfoot').html(`
        <tr>
            <td><strong>Total</strong></td>
            <td></td>
            <td class="text-right"><strong>${totalBultosCajas.toFixed(2)}</strong></td>
            <td class="text-right"><strong>${totalKgBrutos.toFixed(2)}</strong></td>
            <td class="text-right"></td>
            <td class="text-right"><strong>${totalKgaverange.toFixed(2)}</strong></td>
            <td></td>
        </tr>
    `);

}

const getTrResume = (itemName, sumBultosCajas, sumKgBrutos, SUmKgNetos, sumaPromedioKgCajas) => {
    return `<tr>
                <td >${itemName}</td>
                <td ></td>
                <td class="text-right">${sumBultosCajas}</td>
                <td class="text-right">${sumKgBrutos}</td>
                <td class="text-right">${SUmKgNetos}</td>
                <td class="text-right">${sumaPromedioKgCajas}</td>
            </tr>`
}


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
                .text(labels.GreaterThan + " 0");
            $(this).val(0);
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

function showChildren(i) {
    $('.child_' + i).toggle();
}

function getTotalesByParent(currentParent) {
    let children = $('#dtExitManifiestoItems>tbody>tr.child_parent_' + currentParent);

    let Cases = 0, Kg = 0;

    if (children.length == 0)
        return { Cases, Kg };

    
    $.each(children, function (index, _tr) {
        let tr = $(_tr);
        let kgNetos = tr.find('input.KgNetos').val();
        let bultosCajas = tr.find('input.BultosCajas').val();
        if (kgNetos !== undefined && kgNetos !== null && kgNetos !== "") {
            if ($.isNumeric(kgNetos)) {
                Kg += parseFloat(kgNetos);
            }
        }

        if (bultosCajas !== undefined && bultosCajas !== null && bultosCajas !== "") {
            if ($.isNumeric(bultosCajas)) {
                Cases += parseFloat(bultosCajas);
            }
        }
    });

    return { Cases, Kg };
}
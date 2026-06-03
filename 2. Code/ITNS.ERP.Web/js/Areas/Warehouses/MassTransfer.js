'use strict';
$(start);

let placeholderDropDownSearch = "Teclee 3 letras del producto deseado o seleccione";
var ItemsInBranch = [];

const boxSuggestions = document.querySelector('.container-suggestions');
const searchContainer = document.querySelector('.search-input-box');
const inputSearch = document.querySelector('#inputSearch');

function start() {

    $(".SearchTab").hide();
    $('#btnSave').click(save); 
    $('#Warehouse_Start_Id').change(changeWarehouseStart);
    $('#Warehouse_End_Id').change(changeWarehouseEnd); 
    $('.ToReceive').change(changeToReceive);
    $('.Action').change(changeAction);

    switch (dataValues.Action) {
        case "Create":
        case "Supply":
            changeWarehouseStart();
            $('#inputSearch').keyup(debounce(inputSearchKeyUp, 200));
            break;
        case "Edit":
            $('#inputSearch').keyup(debounce(inputSearchKeyUp, 200));
            $(".SearchTab").show();
            break;
        default:
            $('#LotItemFolio').prop('readonly', false);

            setTimeout(function () {
                $('#LotItemFolio').focus();
            }, 250);
            break;
    }

    

    if (dataValues.Action === 'Retag') {
        $('.calRWQuantity').change(calRWQuantity);
        $('.btnPrintRM').click(printRM);
        $('.btnPrintPT').click(printPT);
        
    }
     
    $('.Quantity').change(quantityChange);

    $(".Quantity").each(function () {
        $(this).val(parseFloat($(this).val()).toFixed(0));
    });
    $('.PosItemDeleteRow').click(removeRowTbPoItems);

    $('#inputSearch').keypress(function (e) {
        if (e.key === "Enter") {
            e.preventDefault();
        }
    });

    if (dataValues.Action === "Reception") {
        $('#CbxAllItems').change(cancelCheckAll);
    }
}
function cancelCheckAll() {
    
    $('#dtArticle>tbody>tr :input.ToReceiveIsSerie').val($('#CbxAllItems').prop('checked') === true?1:"");
}
  
function debounce(cb, interval, immediate) {
    var timeout;

    return function () {
        var context = this, args = arguments;
        var later = function () {
            timeout = null;
            if (!immediate) cb.apply(context, args);
        };

        var callNow = immediate && !timeout;

        clearTimeout(timeout);
        timeout = setTimeout(later, interval);

        if (callNow) cb.apply(context, args);
    };
};

function keydownLotItem(e) {
    var LotItemFolio = $('#LotItemFolio').val();
    if (LotItemFolio === '' || LotItemFolio === null)
        return;

    var code = e.which || e.keyCode;

    // Backspace and Tab and Enter
    if (code === 8 || code === 9 || code === 13) {
        getLotItemFolio();
    }
    else {
        $('#Quantity').val('');
        $('#Quantity').prop('readonly', true);
    }
}
 

function changeWarehouseStart() {
    $('#Warehouse_End_Id').html('');
    var tbody = $('#dtArticle tbody');

    if (dataValues.Action === 'Create' ) {
        tbody.html('');
    }
    $('#Warehouse_End_Id').prop('disabled', false);
    $('#LotItemFolio').prop('readonly', true);
    $('#Quantity').prop('readonly', true);

    var model = {
        Warehouse: $('#Warehouse_Start_Id').val(),
        type: $("#TypeMassTransfer").val()
    };

    if (model.Warehouse === null || model.Warehouse === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetWarehousesByWarehouse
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

        $('#Warehouse_End_Id').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data.Warehouses, function (i, item) {
            $('#Warehouse_End_Id').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        //$("#dtInventory").bootstrapTable('load', data.Result);
        if (dataValues.Warehouse_End_Id !== '0')
            $('#Warehouse_End_Id').val(dataValues.Warehouse_End_Id).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function changeWarehouseEnd() {
    var Warehouse_Start_Id = $('#Warehouse_Start_Id').val();
    var Warehouse_End_Id = $('#Warehouse_End_Id').val();

    if (Warehouse_Start_Id !== '' && Warehouse_Start_Id !== null
        && Warehouse_End_Id !== '' && Warehouse_End_Id !== null
    ) {
        $(".SearchTab").show();
        if (Warehouse_Start_Id === Warehouse_End_Id) {
            $('#spanWarehouse_End').show();
            return;
        }
        else
            $('#spanWarehouse_End').hide();

        $('#LotItemFolio').prop('readonly', false);
        $('#Warehouse_End_Id').prop('disabled', true);

        setTimeout(function () {
            $('#LotItemFolio').focus();
        }, 500);
    }
    else {
        $('#LotItemFolio').prop('readonly', true);
        $('#Quantity').prop('readonly', true);

        $('#Warehouse_End_Id').val('').change();
    }
}
  
function TrafficLight(NewToReceive, tr_Quantity, $TrafficLight) {
    $TrafficLight.removeClass('btn-outline-success');
    $TrafficLight.removeClass('btn-outline-danger');
    $TrafficLight.removeClass('btn-outline-warning');

    var $i = $TrafficLight.children();
    $i.removeClass('fa-check-circle');
    $i.removeClass('fa-times-circle');
    $i.removeClass('fa-exclamation-triangle');

    if (NewToReceive === tr_Quantity) {
        $TrafficLight.addClass('btn-outline-success');
        $i.addClass('fa-check-circle');
    }
    else {
        if (NewToReceive > tr_Quantity) {
            $TrafficLight.addClass('btn-outline-danger');
            $i.addClass('fa-times-circle');
        }
        else {
            $TrafficLight.addClass('btn-outline-warning');
            $i.addClass('fa-exclamation-triangle');
        }
    }
}

function keydownQuantity(e) {
    var LotItemFolio = $('#LotItemFolio').val();
    var Quantity = $('#Quantity').val();

    if (LotItemFolio !== '' && LotItemFolio !== null
        && Quantity !== '' && Quantity !== null
    )
        return;

    var code = e.which || e.keyCode;

    // Backspace and Tab and Enter
    if (code === 8 || code === 9 || code === 13) {
        addArticle();
    }
}

function htmlToAddMT(index, LotItemId, LotItemFolio, Lot, Article, CurrentQuantity, SCurrentQuantity, Quantity, Series) {
    var html = '';
    html += '<tr>';
    html += '<td>';
    html += '<input type="hidden" name="Item[' + index + '].Article" value="' + Article + '" />';
    html += Article + '</td>';
    html += '<td class="text-right">';
    html += '<input type="hidden" name="Item[' + index + '].LotItemId" value="' + LotItemId + '" data-LotItemId = "" />';
    html += '<input type="hidden" name="Item[' + index + '].LotItemFolio" value="' + LotItemFolio + '" />';
    html += LotItemFolio + '</td>';
    html += '<td class="text-right">';
    html += '<input type="hidden" name="Item[' + index + '].Lot" value="' + Lot + '" />';
    html += Lot + '</td>';
    html += '<td >';
    html += '<input type="hidden" name="Item[' + index + '].Series" value="' + Series + '" />';
    html += Series + '</td>';
    html += '<td class="text-right">';
    html += '<input type="hidden" name="Item[' + index + '].CurrentQuantity" value="' + CurrentQuantity + '" data-existence  />';
    html += '<input type="hidden" name="Item[' + index + '].SCurrentQuantity" value="' + SCurrentQuantity + '" />';
    html += SCurrentQuantity + '</td>';
    html += '<td><input type="number" step="0.01" name="Item[' + index + '].Quantity" value="' + Quantity + '" class="form-control text-right integer Quantity" data-Quantity = "" />';
    html += '</td>';
    html += '<td>';
    html += '<button type="button" class="btn btn-outline-danger btn-xs PosItemDeleteRow" data-ref="' + index + '">';
    html += '<i class="far fa-trash-alt"></i></button>';
    html += '</td>';
    html += '</tr>';

    return html;
}
  
function ExistArticle(LotItemId, Quantity, CurrentQuantity) {
    var valid = true;
    var tr = $('#dtArticle tbody tr');

    $.each(tr, function (i, e) {
        var $element = $(e).find('input[data-LotItemId]');
        var $Exist = $(e).find('input[data-existence]');
        var $quantity = $(e).find('input[data-quantity]');
        var $Newquantity = (parseFloat($quantity.val()) + 1) ;


            var $tr = $element.parent().parent();

            var _LotItemId = $element.val();
        if (LotItemId === _LotItemId) { 
            if ($Newquantity > parseFloat($Exist.val())) {
                valid = false;
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: "El articulo ya existe en la lista o excede el stock",
                    timer: 2000,
                }); 
            }
            else {
                valid = false;
                $quantity.val($Newquantity.toFixed(0));
            }
            return valid;
        }
    });

    return valid;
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

function changeQuantity() {
    var $Quantity = $(this);
    var $tr = $Quantity.parent().parent();

    var Quantity = parseFloat($Quantity.val());
    var CurrentQuantity = parseFloat($tr.find('input[data-CurrentQuantity]').val());

    if (Quantity > CurrentQuantity)
        $Quantity.val(CurrentQuantity.toFixed(6));
}

function changeToReceive() {
    var $ToReceive = $(this);
    var $tr = $ToReceive.parent().parent();

    var tr_Quantity = parseFloat($tr.find('input[data-Quantity]').val());
    var $TrafficLight = $tr.find('.btnTrafficLight');

    if ($ToReceive.val() === '' || $ToReceive.val() === null)
        $ToReceive.val(0);

    var AddQuantity = parseFloat($ToReceive.val());

    TrafficLight(AddQuantity, tr_Quantity, $TrafficLight);
}

function save() {
    Reindex();
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#Warehouse_End_Id').prop('disabled', false);
    $('#Warehouse_Start_Id').prop('disabled', false);
    $('.Reason').prop('disabled', false);
    $('#MassTransferForm').submit();
}

function changeAction() {
    var Action = $(this).val();

    var $tr = $(this).parent().parent().parent().parent();
    var $cmbReason = $tr.find('.Reason');

    if (Action === 'True') {
        $cmbReason.val('').change();
        $cmbReason.prop('disabled', true);
    }
    else {
        $cmbReason.prop('disabled', false);
    }
}

function printPT() {
    var $btn = $(this);

    var $tr = $btn.parent().parent();

    var LotItemId = $tr.find('input[data-LotItemId]').val();

    var openUrl = urls.FinishedProductFromLotItem + '?';
    openUrl += 'Id=' + LotItemId;

    window.open(openUrl, '_blank');
}

function printRM() {
    var $btn = $(this);

    var $tr = $btn.parent().parent();

    var LotItemId = $tr.find('input[data-LotItemId]').val();
    var Width = $tr.find('input[data-Width]').val();
    var Long = $tr.find('input[data-Long]').val();
    var M2 = $tr.find('input[data-M2]').val();
    var RWQuantity = $tr.find('input[data-RWQuantity]').val();
    var Weight = $tr.find('input[data-Weight]').val();
    var Thickness = $tr.find('input[data-Thickness]').val();
    var DZA = $tr.find('input[data-DZA]').val();
    var Adhesive1 = $tr.find('input[data-Adhesive1]').val();
    var Adhesive2 = $tr.find('input[data-Adhesive2]').val();
    var Reception = $tr.find('input[data-Reception]').val();

    if (Width !== null && Width !== ''
        && Long !== null && Long !== ''
        && M2 !== null && M2 !== ''
        && RWQuantity !== null && RWQuantity !== ''
    ) {
        var openUrl = urls.LabelRawMaterialFromMassTransfer + '?';
        openUrl += 'LotItemId=' + LotItemId + '&Width=' + Width + '&Long=' + Long;
        openUrl += '&M2=' + M2 + '&Quantity=' + RWQuantity + '&Weight=' + Weight;
        openUrl += '&Thickness=' + Thickness + '&DZA=' + DZA + '&Adhesive1=' + Adhesive1;
        openUrl += '&Adhesive2=' + Adhesive2 + '&Reception=' + Reception;

        window.open(openUrl, '_blank');
    }
    else {
        alertModal(labels.error, labels.MassTransferError9, 'fa fa-times-circle');
    }


}

function calRWQuantity() {
    var $btn = $(this);

    var $tr = $btn.parent().parent();

    var Width = $tr.find('input[data-Width]').val();
    var Long = $tr.find('input[data-Long]').val();

    if (Width !== null && Width !== ''
        && Long !== null && Long !== ''
    ) {
        var RWQuantity = parseFloat(Width) * parseFloat(Long);

        $tr.find('input[data-M2]').val(RWQuantity.toFixed(6));
        $tr.find('input[data-RWQuantity]').val(RWQuantity.toFixed(6));
    }
}


/////Busqueda de items
function inputSearchKeyUp(e) {

    e.preventDefault(); 
    let dataToSearch = e.target.value; 
    if (dataToSearch === "" || dataToSearch === null || dataToSearch === undefined)
        return; 
    if (dataToSearch.length < 3) {
        searchContainer.classList.remove('active');
        boxSuggestions.innerHTML = ""; 
        return;
    } 
    let emptyArray = [];

    if (dataToSearch) {
        showLoading(labels.processing);
        if (dataToSearch === "***") {
            getItemsByTypesaleBranch('');
            emptyArray = ItemsInBranch.filter(data => data.Existence > 0);
        } else {
            getItemsByTypesaleBranch(dataToSearch);
            emptyArray = ItemsInBranch.filter(data => {
                return data.Name.toLocaleLowerCase().indexOf(dataToSearch.replace("PLOWS", "").toLocaleLowerCase()) >= 0;
            })
        }

        if (emptyArray.length == 1) {
            selectItemResultOne(emptyArray[0])
        }
        else {
            emptyArray = emptyArray.sort((a, b) => Number(b.Existence) - Number(a.Existence)).map((data, index) => {
                let clsSpan = "info";
                if (data.Existence <= 0)
                    clsSpan = "danger"
                return (data = `<li class="list-group-item d-flex justify-content-between align-items-center" data-found="true" data-group='${data.Group}' data-lotidorlotitemid='${data.Id}' data-existence='${data.Existence}' data-name='${data.Name}' data-price='${data.Price}'  data-itemid='${data.ItemId}' data-series='${data.Series}'  data-LotFolio='${data.LotFolio}'  data-lotItemId='${data.LotItemId}'   data-lotidorlotitemid='${data.lotidorlotitemid}'   id='${index}' tabindex="0"  onkeydown='switchFocus(this,event,${index})'>${data.Name} <span class="badge badge-${clsSpan} badge-pill"> ${data.Existence} </span></li>`);

            });

            searchContainer.classList.add('active');

            showSuggestions(emptyArray);

            let allList = $('#container-suggestions>li');
            if (allList !== "" && allList !== undefined) {
                $.each(allList, function (index, li) {
                    li.setAttribute('onclick', 'selectItem(this)');
                });
            }
        }
    } else {
        searchContainer.classList.remove('active');
    }
}
 
function getItemsByTypesaleBranch(search) {
    $('#ItemId').html('');
     
    var branchOfficeId = $('#Warehouse_Start_Id').val();
    var MassTransferId = $('#Id').val();
    if (MassTransferId == "") { MassTransferId = 0;}
    if ( branchOfficeId === null || branchOfficeId === '' || branchOfficeId === undefined
    ) {
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetItemsByTypesaleBranch
        , method: 'POST'
        , data: { BranchId: branchOfficeId, Search: search, MassTransferId: MassTransferId }
        , cache: false
        , async: false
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
        ItemsInBranch = data; 
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });

    request.always(function (jqXHR, textStatus) {
        hideLoading(); 
    });
}


function selectItemResultOne(element) {

    let IsSerial = false;
    let existence = parseFloat(element.Existence);
    let itemId = element.ItemId + '';
    let itemName = element.Name;
    let lotIdorLotItemId = element.Id + '';
    let Id = element.Id + '';
    let series = element.Series;
    let LotFolio = element.LotFolio + '';
    let LotItemId = element.LotItemId + '';
    let Quantity = element.Quantity + '';

    switch (element.Group) {
        case "Series":
            IsSerial = true;
            if (existence <= 0) {
                openModalDenied(itemName, true, itemId);
                $("#ArticleId").val(itemId);
                $("#ItemIds").val(itemId).change();
                $('.articleName').hide();
                return;
            }
            break;
        case "Productos":
            if (existence <= 0) {
                openModalDenied(itemName, true, itemId);
                $("#ArticleId").val(itemId);
                $("#ItemIds").val(itemId).change();
                $('.articleName').hide();
                return;
            }
            break;
        case "Servicios":


            break;
    }

    showLoading(labels.processing);

    let Added = increaseSalesQuantity(lotIdorLotItemId, IsSerial)


    if (Added === true) {
        hideLoading();
        cleanAndSetFocusInSearch();
        return;
    }


    var tbody = $('#dtArticle>tbody');
    var index = tbody.children().length;
    var html = htmlToAddMT(
        index,
        LotItemId,
        Id,
        LotFolio,
        itemName,
        existence,
        existence,
        1,
        series
    );
    if (ExistArticle(LotItemId, existence, existence)) {
        tbody.prepend(html);
      
        numeric();
        integer();
        $('.Quantity').change(quantityChange);

        $(".Quantity").each(function () {
            $(this).val(parseFloat($(this).val()).toFixed(0));
        });
    }
    $('.PosItemDeleteRow').click(removeRowTbPoItems);
    hideLoading();
    calcularTotalToReceive();
    cleanAndSetFocusInSearch();

    return;
}
 
function selectItem(element) {


    if (element.dataset.found === "false" || element.dataset.found === "False") {
        openModalDenied(element.dataset.name, false, null);
        $('.articleName').show();

    } else {


        let IsSerial = false;
        let existence = parseFloat(element.dataset.existence);
        let itemId = element.dataset.itemid;
        let itemName = element.dataset.name;
        let lotIdorLotItemId = element.dataset.lotidorlotitemid;
        let Id = element.dataset.lotidorlotitemid;
        let series = element.dataset.series;
        let LotFolio = element.dataset.lotfolio;
        let LotItemId = element.dataset.lotitemid;
        let Quantity = element.dataset.Quantity;

        switch (element.dataset.group) {
            case "Series":
                IsSerial = true;
                if (existence <= 0) {
                    openModalDenied(itemName, true, itemId);
                    $("#ArticleId").val(itemId);
                    $("#ItemIds").val(itemId).change();
                    $('.articleName').hide();
                    return;
                }
                break;
            case "Productos":
                if (existence <= 0) {
                    openModalDenied(itemName, true, itemId);
                    $("#ArticleId").val(itemId);
                    $("#ItemIds").val(itemId).change();
                    $('.articleName').hide();
                    return;
                }
                break;
            case "Servicios":


                break;
        }

        showLoading(labels.processing);

        let Added = increaseSalesQuantity(lotIdorLotItemId, IsSerial)


        if (Added === true) {
            hideLoading();
            cleanAndSetFocusInSearch();
            return;
        }


        var tbody = $('#dtArticle>tbody');
        var index = tbody.children().length; 
        var html = htmlToAddMT(
            index,
            LotItemId,
            Id,
            LotFolio, 
            itemName,  
            existence,
            existence,
            1,
            series
        );
        if (ExistArticle(LotItemId, existence, existence)) {
            tbody.prepend(html);
           
            numeric();
            integer();
            $('.Quantity').change(quantityChange);

            $(".Quantity").each(function () {
                $(this).val(parseFloat($(this).val()).toFixed(0));
            });
        }
        $('.PosItemDeleteRow').click(removeRowTbPoItems);
        hideLoading();
        calcularTotalToReceive();
        cleanAndSetFocusInSearch();
    }


    return;
}

const showSuggestions = list => {
    let listData;
    listData = list.join(' '); 
    boxSuggestions.innerHTML = listData;
    hideLoading();
};
 
function increaseSalesQuantity(LotItemIdOrLotId, IsSerial) {

    let serialAdded = false;
    let trs = $('#dtArticle>tbody>tr');
    if (IsSerial === true) {
        $.each(trs, function (index, tr) {
            let added = $(tr).find('input[data-whswarehouselotitemid]').val();

            if (added !== null && added != undefined && added !== "") {
                if (added === LotItemIdOrLotId) {
                    serialAdded = true;
                }
            }

            //let existence = $(parent).find('input[data-existence]').val();
        });
    } else {

        $.each(trs, function (index, tr) {
            let added = $(tr).find('input[data-whswarehouseitemid]').val();

            if (added !== null && added != undefined && added !== "") {
                if (added === LotItemIdOrLotId) {
                    let quantity = $(tr).find('input[data-quantity]').val();
                    let newQuantity = parseFloat(quantity) + 1;

                    let existence = $(tr).find('input[data-existence]').val();
                    if (existence !== "" && existence !== null && existence !== undefined) {
                        if (parseFloat(existence) < parseFloat(newQuantity)) {
                            newQuantity = existence;
                            Swal.fire({
                                icon: "error",
                                title: "Oops...",
                                text: labels.QuantityExceedsInventory

                            });
                        }
                    }


                    $(tr).find('input[data-quantity]').val(newQuantity)
                    serialAdded = true;
                }
            }

            //let existence = $(parent).find('input[data-existence]').val();
        });

        if (serialAdded === true)
            return serialAdded;
        //return;
    }

    if (serialAdded) {
        hideLoading();
        Swal.fire({
            icon: "warning",
            title: "Oops...",
            html: "Este serial ya se agrego!",
            timer: 1000,
        });
        return serialAdded;
        //return false;
    }
}
 
function switchFocus(element, key, current) {
    key.preventDefault();

    switch (key.code) {
        case "ArrowDown":
            document.getElementById(current + 1).focus();
            break;
        case "ArrowUp":
            let itemIndex = current - 1;
            if (itemIndex < 0) {

                const end = inputSearch.value.length;
                inputSearch.setSelectionRange(end, end);
                inputSearch.focus();
            }
            else
                document.getElementById(itemIndex).focus();
            break;
        case "Escape":
        case "BracketRight":
            break;
        case "Enter":
            selectItem(element);
            break;
    }

    //if (key.code == "ArrowDown") document.getElementById(current + 1).focus();
    //else if (key.code == "ArrowUp") document.getElementById(current - 1).focus();
    //else if (key.code == "Enter") alert(`Seleccionando el elemento ${current}`);
}
 
function removeRowTbPoItems(e) {

    showLoading(labels.processing);
    e.preventDefault();

    var parent = $(this).parent().parent();
    parent.remove();

    var index = 0;
    var tbody = $("#dtArticle tbody tr");


    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.attr('data-index', index);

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
        index++;

    });
    calcularTotalToReceive();
    hideLoading();
}

function Reindex() {

    var index = 0;
    var tbody = $("#dtArticle tbody tr");


    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.attr('data-index', index);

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
        index++;

    });
}

function quantityChange(e) {
    let value = $(this).val();
    if (value === "" || value === null || value === undefined) {
        $(this).val(1);
    } else {

        if (parseFloat(value) <= 0)
            $(this).val(1);
        else {
            var parent = $(this).parent().parent();


            let existence = $(parent).find('input[data-existence]').val();

            if (existence !== "" && existence !== null && existence !== undefined) {
                if (parseFloat(existence) < parseFloat(value)) {
                    $(this).val(existence);
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "Rebasa la existencia"

                    });
                    calcularTotalToReceive();
                }
                
            }


        }
    } 
}
 
function cleanAndSetFocusInSearch() {


    if ($('.search-input-box').attr('class')) {
        searchContainer.classList.remove('active');
    }

    if (boxSuggestions !== undefined && boxSuggestions !== null)
        boxSuggestions.innerHTML = "";
    if (inputSearch !== undefined && inputSearch !== null) {
        inputSearch.value = "";
        inputSearch.focus();
    }

}


$('#ReclassInvoices').change(function (e) {
    var fileExtension = ['xlsx'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
        return false;
    } else {
        var file = this.files[0]
        if (file) {
            $("#FileNameExcel").val(file.name);
        }
    }
});


$('#btnLoadExcel').click(function (e) {
    var file = $('#ReclassInvoices')[0].files[0];

    if (file) {
        $('#btnLoadExcel').hide();
        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file);

        formdata.append("Warehouse_Start_Id", $('#Warehouse_Start_Id').val());

        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.LoadExcel);
        xhr.send(formdata);
        xhr.responseType = "json";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4 && xhr.status == 200) {
             
                if (xhr.response) {
                    var error = ""; 
                    $.each(xhr.response.Error, function (index, value) {
                        error = error + "<li>" + value + "</li>";
                    });
                    if (error != "")
                        alertModalMD(labels.error, error, "fa fa-check-circle");
                    $.each(xhr.response.List, function (i, item) {

                        var tbody = $('#dtArticle>tbody');
                        var index = tbody.children().length;
                        var html = htmlToAddMT(
                            index,
                            item.LotItemId,
                            item.Id,
                            item.LotFolio,
                            item.Name,
                            item.Existence,
                            item.Existence,
                            item.SCurrentQuantity,
                            item.Series
                        );
                        if (ExistArticle(item.LotItemId, item.existence, item.existence)) {
                            $('#btnLoadExcel').hide();
                            tbody.prepend(html);
                            
                            numeric();
                            integer();
                            $('.Quantity').change(quantityChange);

                            $(".Quantity").each(function () {
                                $(this).val(parseFloat($(this).val()).toFixed(0));
                            });

                        }
                    });
                    $('.PosItemDeleteRow').click(removeRowTbPoItems);

                    let cantidades = $('#dtArticle>tbody>tr :input.Quantity');
                    let total = 0;
                    cantidades.map((index, data) => { total += parseInt(data.value) });
                    $('#totalToReceive').val(total);
                    hideLoading();
                }
                else {
                    alertModal(labels.information, labels.anUnexpectedError, "fa fa-check-circle");
                    hideLoading();
                }

            }
        }
    }

});



function alertModalMD(title, message, titleIcon) {
    $("#alertSpanMD").remove();

    if (title != null && title != "")
        $("#AlertTitleMD").text(title);

    if (message != null && message != "") {
        $("#alertMessageMD li").remove();
        $("#alertMessageMD").append(message);
    }

    if (titleIcon != null && titleIcon != "")
        $("#AlertTitleMD").before("<span id='alertSpanMD' style='width: 35px; height: 30px; float: left;'><i style='margin-top: 4px;' class='" + titleIcon + " fa-2x'></i></span>")

    $("#alertModalMD").appendTo("body").modal("show");
}



function calcularTotalToReceive() {
    let total = 0;
    $(".Quantity").each(function () {
        const val = parseFloat($(this).val());
        if (!isNaN(val)) {
            total += val;
        }
    });
    $("#totalToReceive").val(total);
    
}

$(document).ready(function () {

    calcularTotalToReceive();


    $(document).on("input", ".Quantity", function () {
        calcularTotalToReceive();
    });
});
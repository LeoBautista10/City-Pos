'use strict';
  
$(start);

let placeholderDropDownSearch = "Teclee 3 letras del producto deseado o seleccione";
var ItemsInBranch = [];
var type = 0;

const inputSearchNegados = document.querySelector('#inputSearchNegados');
const searchContainer2 = document.querySelector('.input-box2' );
const boxSuggestions2 = document.querySelector('#container-suggestions2');

const inputSearchNew = document.querySelector('#inputSearchNew');
const searchContainer3 = document.querySelector('.input-box3');
const boxSuggestions3 = document.querySelector('#container-suggestions3');
 
const inputSearchReorder = document.querySelector('#inputSearchReorder');
const searchContainer4 = document.querySelector('.input-box4');
const boxSuggestions4 = document.querySelector('#container-suggestions4');


const inputSearchSale = document.querySelector('#inputSearchSale');
const searchContainer5 = document.querySelector('.input-box5');
const boxSuggestions5 = document.querySelector('#container-suggestions5');


const inputSearchDirect = document.querySelector('#inputSearchDirect');
const searchContainer6 = document.querySelector('.input-box6');
const boxSuggestions6 = document.querySelector('#container-suggestions6');

function start() { 
    $('#btnSave').click(save);
    $(".SearchTab").hide();
    $('#Warehouse_Start_Id').change(changeWarehouseStart);
    $('#Warehouse_End_Id').change(changeWarehouseEnd); 
    $('.ToReceive').change(changeToReceive);
    $('.Action').change(changeAction); 

    if (dataValues.Action === 'CreateSol') {
        changeWarehouseStart();
        dataValues.submit = "";
        $('#inputSearchNegados,#inputSearchNew,#inputSearchReorder,#inputSearchSale,#inputSearchDirect').keyup(inputSearchKeyUp);
    }

    $('#inputSearchNegados,#inputSearchNew,#inputSearchReorder,#inputSearchSale,#inputSearchDirect').keypress(function (e) {
        if (e.key === "Enter") {
            e.preventDefault();
        }
    }); 

    $('.PosItemDeleteRow').click(removeRowTbPoItems);
    numeric();
    integer();
    $('.Quantity').change(quantityChange);
     
    $(".Quantity").each(function () {
        $(this).val(parseFloat($(this).val()).toFixed(0));
    }); 
}
    
function changeWarehouseStart() {
    $('#Warehouse_End_Id').html('');
    var tbody = $('#dtArticle tbody');
    if (dataValues.submit == "") {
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

        var tbody = $('#dtArticle>tbody'); 
        $.each(data.Item, function (i, item) {
            var index = tbody.children().length;
            var html = htmlToAddMT(index, item.ArticleFullName, item.Quantity, item.TPName, item.TPId, item.ItemId, item.Reorder, item.MaxArt, item.Sale, item.Existence);

            if (ExistArticle(item.ItemId, item.TPId)) {
                $(html).appendTo(tbody);
                numeric();
                integer();
                $('.Quantity').change(quantityChange);

                $(".Quantity").each(function () {
                    $(this).val(parseFloat($(this).val()).toFixed(0));
                });
            }
        });
        $('.PosItemDeleteRow').click(removeRowTbPoItems);

        if (dataValues.Warehouse_End_Id !== '0')
            $('#Warehouse_End_Id').val(dataValues.Warehouse_End_Id).change();
        calcularTotalToReceive();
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
  
function htmlToAddMT(index, Article, Quantity, TPName, TPId, ItemId, Reorder, MaxArt, Sale,  Existence) {
    var html = '';
    html += '<tr>';
    html += '<td>';
    html += '<input type="hidden" name="Item[' + index + '].TPId" value="' + TPId + '" data-tpid />';
    html += '<input type="hidden" name="Item[' + index + '].TPName" value="' + TPName + '" data-tpname   />';
    html += '<input type="hidden" name="Item[' + index + '].ItemId" value="' + ItemId + '" data-itemid   />';
    html += TPName + '</td>';
    html += '<td>';
    html += '<input type="hidden" name="Item[' + index + '].ArticleFullName" value="' + Article + '" />';
    html += Article + '</td>';

    html += '<td class="text-right">';
    html += '<input type="hidden" name="Item[' + index + '].Existence" value="' + Existence + '" />';
    html += (Existence == 0 && TPId !=5 ? "NA" : Existence) + '</td>';

    html += '<td class="text-right">';
    html += '<input type="hidden" name="Item[' + index + '].Sale" value="' + Sale + '" />';
    html += (Sale == 0  ? "NA" : Sale) + '</td>';


    html += '<td class="text-right">';
    html += '<input type="hidden" name="Item[' + index + '].Reorder" value="' + Reorder + '" />';
    html += (Reorder == 0 ? "NA" : Reorder)+ '</td>';

    html += '<td class="text-right">';
    html += '<input type="hidden" name="Item[' + index + '].MaxArt" value="' + MaxArt + '"  data-maxart />';
    html += (MaxArt == 0 ? "NA" : MaxArt) + '</td>';

    html += '<td><input type="number" step="0.01" name="Item[' + index + '].Quantity" value="' + Quantity + '" class="form-control text-right integer Quantity" data-Quantity = "" />';
    html += '</td>';
    html += '<td>';
    html += '<button type="button" class="btn btn-outline-danger btn-xs PosItemDeleteRow">';
    html += '<i class="far fa-trash-alt"></i></button>';
    html += '</td>';
    html += '</tr>';

    return html;
}
  
function ExistArticle(ItemId, tpid) {
    var valid = true;
    var tr = $('#dtArticle tbody tr');
    
    $.each(tr, function (i, e) {
        var $element = $(e).find('input[data-itemid]');  

        var _ItemId = $element.val(); 
        if (ItemId === _ItemId) {
            valid = false;
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "El articulo ya existe en la lista",
                timer: 2000,
            });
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
        $Quantity.val(CurrentQuantity.toFixed(0));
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

/////Busqueda de items
function inputSearchKeyUp(e) {
     
    e.preventDefault(); 
    let dataToSearch = e.target.value;
    var inputid = e.target.id; 
     
    switch (inputid) {
        case 'inputSearchNegados':
            type = 2;
            break;
        case 'inputSearchNew':
            type = 3
            break;
        case 'inputSearchReorder':
            type = 4
            break;
        case 'inputSearchSale':
            type = 5
            break;
        case 'inputSearchDirect':
            type = 6
            break;
    }
     
    if (dataToSearch === "" || dataToSearch === null || dataToSearch === undefined)
        return;

    if (dataToSearch.length < 3) {

        searchContainer2.classList.remove('active');
        boxSuggestions2.innerHTML = "";
        searchContainer3.classList.remove('active');
        boxSuggestions3.innerHTML = "";
        //searchContainer4.classList.remove('active');
        //boxSuggestions4.innerHTML = "";
        searchContainer5.classList.remove('active');
        boxSuggestions5.innerHTML = "";
        searchContainer6.classList.remove('active');
        boxSuggestions6.innerHTML = "";
        return;
    } 
    let emptyArray = [];
      

    if (dataToSearch) {
        showLoading(labels.processing);
        if (dataToSearch === "***") {
            GetItemsByTypeProduct('', type);
            emptyArray = ItemsInBranch.filter(data => data.Existence >= 0);
        } else {
            GetItemsByTypeProduct(dataToSearch, type);
            emptyArray = ItemsInBranch.filter(data => {
                return data.Name.toLocaleLowerCase().indexOf(dataToSearch.toLocaleLowerCase()) >= 0;
            })
        }
         
        emptyArray = emptyArray.sort((a, b) => Number(b.Existence) - Number(a.Existence)).map((data, index) => {
            let clsSpan = "info";
            if (data.Existence <= 0)
                clsSpan = "danger"
            return (data = `<li class="list-group-item d-flex justify-content-between align-items-center" data-found="true" data-group='${data.Group}' data-Reorder='${data.Reorder}'data-MaxArt='${data.MaxArt}' data-SCurrentQuantity='${data.SCurrentQuantity}' data-lotidorlotitemid='${data.Id}' data-existence='${data.Existence}' data-sale='${data.Sale}'  data-name='${data.Name}' data-price='${data.Price}'  data-itemid='${data.ItemId}' data-TPId='${data.TPId}'  data-TPName='${data.TPName}'    id='${index}' tabindex="0"  onkeydown='switchFocus(this,event,${index})'>${data.Name}  </li>`);
             
        });
        switch (type) {
            case 2:
                searchContainer2.classList.add('active');
                break;
            case 3:
                searchContainer3.classList.add('active');
                break;
            case 4:
                searchContainer4.classList.add('active');
                break;
            case 5:
                searchContainer5.classList.add('active');
                break;
            case 6:
                searchContainer6.classList.add('active');
                break;
        }
         
        showSuggestions(emptyArray);

        let allList = $('#container-suggestions' + type+'>li');
        if (allList !== "" && allList !== undefined) {
            $.each(allList, function (index, li) {
                li.setAttribute('onclick', 'selectItem(this)');
            });
        }
    } else {
        searchContainer2.classList.remove('active');
        searchContainer3.classList.remove('active');
        searchContainer4.classList.remove('active');
        searchContainer5.classList.remove('active');
        searchContainer6.classList.remove('active');
    }
}
 
function GetItemsByTypeProduct(search, type) {
    $('#ItemId').html('');
     
    var branchOfficeId = $('#Warehouse_Start_Id').val(); 
    if ( branchOfficeId === null || branchOfficeId === '' || branchOfficeId === undefined ) {
        return;
    }
    var CEDISOfficeId = $('#Warehouse_End_Id').val();
     
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetItemsByTypeProduct
        , method: 'POST'
        , data: { BranchId: branchOfficeId, type: type, Search: search, CEDIS: CEDISOfficeId}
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
 
function selectItem(element) {


    if (element.dataset.found === "false" || element.dataset.found === "False") {
        openModalDenied(element.dataset.name, false, null);
        $('.articleName').show();

    } else {


        let IsSerial = false;
        let existence = parseFloat(element.dataset.existence);
        let Reorder = parseFloat(element.dataset.reorder);
        let MaxArt = parseFloat(element.dataset.maxart);
        let SCurrentQuantity = parseFloat(element.dataset.scurrentquantity) == 0 ? 1 : parseFloat(element.dataset.scurrentquantity);
        let itemId = element.dataset.itemid;
        let itemName = element.dataset.name;
        let lotIdorLotItemId = element.dataset.lotidorlotitemid;  
        let TPName = element.dataset.tpname;
        let TPId = element.dataset.tpid;
        let Sale = parseFloat(element.dataset.sale);
        let Existence = parseFloat(element.dataset.existence);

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
            itemName,  
            SCurrentQuantity,
            TPName,
            TPId,
            itemId,
            Reorder,
            MaxArt,
            Sale,
            Existence
        );
        if (ExistArticle(itemId, TPId)) {
            $(html).appendTo(tbody);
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
    switch (type) {
        case 2: 
            boxSuggestions2.innerHTML =   listData;
            break;
        case 3: 
            boxSuggestions3.innerHTML = listData;
            break;
        case 4:
            boxSuggestions4.innerHTML = listData;
            break;
        case 5:
            boxSuggestions5.innerHTML = listData;
            break;
        case 6:
            boxSuggestions6.innerHTML = listData;
            break;
    } 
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
                 

                const endN = inputSearchNegados.value.length;
                inputSearchNegados.setSelectionRange(endN, endN);
                inputSearchNegados.focus();

                const endNew = inputSearchNew.value.length;
                inputSearchNew.setSelectionRange(endNew, endNew);
                inputSearchNew.focus();
                 
                const endReord = inputSearchReorder.value.length;
                inputSearchReorder.setSelectionRange(endReord, endReord);
                inputSearchReorder.focus();

                const endsale = inputSearchSale.value.length;
                inputSearchSale.setSelectionRange(endsale, endsale);
                inputSearchSale.focus();

                
                const endDirect = inputSearchDirect.value.length;
                inputSearchDirect.setSelectionRange(endDirect, endDirect);
                inputSearchDirect.focus();
                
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
 
function cleanAndSetFocusInSearch( ) {

    if ($('.search-input-box').attr('class')) {
        switch (type) {
            case 2:
                searchContainer2.classList.remove('active');
                break;
            case 3:
                searchContainer3.classList.remove('active');
                break;
            case 4:
                searchContainer4.classList.remove('active');
                break;
            case 5:
                searchContainer5.classList.remove('active');
                break;
            case 6:
                searchContainer6.classList.remove('active');
                break;
        }
    }

    switch (type) {
        case 2:
            if (boxSuggestions2 !== undefined && boxSuggestions2 !== null) {
                boxSuggestions2.innerHTML = "";
            }
            if (inputSearchNegados !== undefined && inputSearchNegados !== null) {
                inputSearchNegados.value = "";
                inputSearchNegados.focus();
            }
            break;
        case 3:
            if (boxSuggestions3 !== undefined && boxSuggestions3 !== null) {
                boxSuggestions3.innerHTML = "";
            }
            if (inputSearchNew !== undefined && inputSearchNew !== null) {
                inputSearchNew.value = "";
                inputSearchNew.focus();
            }
            break;
        case 4:
            if (boxSuggestions4 !== undefined && boxSuggestions4 !== null) {
                boxSuggestions4.innerHTML = "";
            }
            if (inputSearchReorder !== undefined && inputSearchReorder !== null) {
                inputSearchReorder.value = "";
                inputSearchReorder.focus();
            }
            break;
        case 5:
            if (boxSuggestions5 !== undefined && boxSuggestions5 !== null) {
                boxSuggestions5.innerHTML = "";
            }
            if (inputSearchSale !== undefined && inputSearchSale !== null) {
                inputSearchSale.value = "";
                inputSearchSale.focus();
            }
            break;
        case 6:
            if (boxSuggestions6 !== undefined && boxSuggestions6 !== null) {
                boxSuggestions6.innerHTML = "";
            }
            if (inputSearchDirect !== undefined && inputSearchDirect !== null) {
                inputSearchDirect.value = "";
                inputSearchDirect.focus();
            }
            break;
    }
     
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
            let tpid = $(parent).find('input[data-tpid]').val();
            let existence = $(parent).find('input[data-maxart]').val();

            if (existence !== "" && existence !== null && existence !== undefined && tpid=='5') {
                if (parseFloat(existence) < parseFloat(value)) {
                    $(this).val(existence);
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "Rebasa el stock"

                    });
                }
            } 
        }
    } 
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
'use strict';
$(start);
let placeholderDropDownSearch = "Teclee 3 letras del producto deseado o seleccione";
var ItemsInBranch = [];
let TotalPages = 1, CurrentPage=1;
const boxSuggestions = document.querySelector('.container-suggestions');
const searchContainer = document.querySelector('.search-input-box');
const inputSearch = document.querySelector('#inputSearch');
const IconWarning = "fa-exclamation-triangle text-warning";
const IconSucces = 'fa-check-circle text-success';
const IconError = 'fa-times-circle text-danger';

function start() {


    
    $('#inputSearch').hide();

    switch (dataValues.Action) {
        case 'Create':
            $('#inputSearch').keypress(function (e) {
                if (e.key === "Enter") {
                    e.preventDefault();
                }
            });
        

            $('#TypeMassTransferId').prop('disabled', true);
            $('#inputSearch').keyup(inputSearchKeyUp);
            $('#Warehouse_Start_Id').change(warehouseStartChange);
            $('.btnDeleteRow').click(removeRowTbPoItems);
            $('.quantity ').change(quantityChange);
            $('#btnSave').click(save);
            $('#btnLoadExcel').prop('disabled', true);
            $('#layoutExcel').change(fileSelected);
            $('#btnLoadExcel').click(sendToProcessFile);
            break;
        case 'Reception':
            $('.ToReceive').change(toReceiveChange);
            $('.icon-success').hide();
            $('.icon-danger').hide();
            $('#CbxAllItems').change(CheckAll);
            $('#btnSave').click(save);
            break;
    }
}

function save() {
    showLoading(labels.processing);
    $('#MassTransferForm :input').prop('disabled', false);
    $('#btnSave').hide();
    $('#MassTransferForm').submit();
}
function warehouseStartChange() {

    ItemsInBranch = [];
    TotalPages = 1;
    CurrentPage = 1;
    
    let branchOfficeId = $('#Warehouse_Start_Id').val();
    let typeMassTransferId = $('#TypeMassTransferId').val();
    if (!branchOfficeId || !typeMassTransferId)
        return;
    GetWarehouseDestination();
    getItemsByBranch(branchOfficeId, typeMassTransferId);
}

function GetWarehouseDestination() {
    $('#Warehouse_End_Id').html('');
    var tbody = $('#dtArticle>tbody');

    
    $('#Warehouse_End_Id').prop('disabled', false);
    $('#LotItemFolio').prop('readonly', true);
    $('#Quantity').prop('readonly', true);

    var model = {
        Warehouse: $('#Warehouse_Start_Id').val(),
        type: $("#TypeMassTransferId").val()
    };

    if (model.Warehouse === null || model.Warehouse === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetWarehousesByWarehouse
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

function getItemsByBranch(branchOfficeId, typeMassTransferId, NextPage = false) {

   

    showLoading(labels.processing);

    if (NextPage) 
        CurrentPage++;
    


    var request = $.ajax({
        url: urls.GetItemsByBranch
        , method: 'POST'
        , data: {
            __RequestVerificationToken: getToken(),
            BranchId: branchOfficeId,
            Type_MassTransfer: typeMassTransferId,
            PageNumber: CurrentPage
        }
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

        console.warn("asi estaba=>" + ItemsInBranch.length);
        if (NextPage == false) {
            $('#inputSearch').show('slow');
            ItemsInBranch = data.Data;
            TotalPages = data.ToTalPages;
        } else {
            ItemsInBranch = ItemsInBranch.concat(data.Data)
            seachItem(inputSearch.value);
        }

        console.warn("asi esta=>" + ItemsInBranch.length);
        

        hideLoading();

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

  
    
}
 
/////Busqueda de items
function inputSearchKeyUp(e) {

    e.preventDefault();
    let dataToSearch = e.target.value;

    if (!dataToSearch)
        return;

    if (dataToSearch.length < 3) {
        searchContainer.classList.remove('active');
        boxSuggestions.innerHTML = "";
        return;
    }
    seachItem(dataToSearch);
   
}

function seachItem(dataToSearch) {
    let emptyArray = [];

    if (dataToSearch) {

        showLoading(labels.processing);

        if (dataToSearch === "***") {
            emptyArray = ItemsInBranch; //ItemsInBranch.filter(data => data.Existence > 0);
        } else {
            emptyArray = ItemsInBranch.filter(data => {
                return data.Name.toLocaleLowerCase().indexOf(dataToSearch.toLocaleLowerCase()) >= 0;
            })
        }

        emptyArray = emptyArray.map((data, index) => {
            return (data = `<li class="list-group-item d-flex justify-content-between align-items-center" data-found="true"  data-lotidorlotitemid='${data.WarehouseItemIdOrLotItemId}' data-existence='${data.Existence}' data-name='${data.Name}'   data-itemid='${data.ItemId}' data-series='${data.Series}' data-itsASerial='${data.ItsASerial}' id='${index}' tabindex="0"  onkeydown='switchFocus(this,event,${index})'>${data.Name} <span class="badge badge-info badge-pill"> ${data.Existence} </span></li>`);
        });
        searchContainer.classList.add('active');

        if (emptyArray.length > 0) {

            if (emptyArray.length == 1) {
                let liData = $(emptyArray[0]);
                let itsASerial = liData[0].dataset.itsaserial;
                if (itsASerial === 'true' || itsASerial === 'True') {
                    selectItem(liData[0]);
                    return;
                }
            }
            showSuggestions(emptyArray);
            let allList = $('#container-suggestions>li');
            if (allList !== "" && allList !== undefined) {
                $.each(allList, function (index, li) {
                    li.setAttribute('onclick', 'selectItem(this)');
                });
            }

        } else {

            if (TotalPages > CurrentPage) {
                let branchOfficeId = $('#Warehouse_Start_Id').val();
                let typeMassTransferId = $('#TypeMassTransferId').val();

                getItemsByBranch(branchOfficeId, typeMassTransferId, true);
            } else {
                searchContainer.classList.remove('active');
                boxSuggestions.innerHTML = "";

                Swal.fire({
                    position: 'top-end',
                    toast: true,
                    icon: 'warning',
                    //title: '',
                    text: 'No se han encontrado datos!',
                    showConfirmButton: false,
                    timer: 3000,
                    timerProgressBar: true,
                })
            }

            

        }
    } else {
        searchContainer.classList.remove('active');
    }
    hideLoading();
}
function selectItem(element) {

    let itsASerial = element.dataset.itsaserial;
    let existence = parseFloat(element.dataset.existence);
    let itemId = element.dataset.itemid;
    let itemName = element.dataset.name;
    let lotIdorLotItemId = element.dataset.lotidorlotitemid;
    let series = element.dataset.series;

  

     itsASerial = (itsASerial?.toLowerCase?.() === 'true');

        showLoading(labels.processing);

    let Added = tryIncreaseItemQuantity(lotIdorLotItemId, itsASerial)


        if (Added === true) {
            hideLoading();
            cleanAndSetFocusInSearch();
            return;
        }
        let BranchId = $('#BranchOfficeId').val();
    var tbody = $('#dtArticle>tbody');
        var index = tbody.children().length;

    var html = massTransferItemRowHtml(
        index, itsASerial,
        lotIdorLotItemId,
        lotIdorLotItemId,
        itemId,
        itemName,
        existence,
        1, (itsASerial ? series:"")
        
    );




    $(html).appendTo(tbody);
    $('.btnDeleteRow').click(removeRowTbPoItems);
    numeric();
    integer();
    $('.quantity ').change(quantityChange);

 
    hideLoading();
    cleanAndSetFocusInSearch();
    return;
}

const showSuggestions = list => {
    let listData;

   
    if (!list.length) {
        userValue = inputSearch.value;
        listData = `<li class="list-group-item" id='0' tabindex="0" data-found="false" data-name='${userValue}'  onkeydown='switchFocus(this,event,0)'>${userValue}</li>`;
    } else {
        listData = list.join(' ');
    }

    boxSuggestions.innerHTML = listData;
  

   
};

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

function cleanAndSetFocusInSearch() {
    if ($('.search-input-box').attr('class')) 
        searchContainer.classList.remove('active');
   
    if (boxSuggestions !== undefined && boxSuggestions !== null)
        boxSuggestions.innerHTML = "";

    if (inputSearch !== undefined && inputSearch !== null) {
        inputSearch.value = "";
        inputSearch.focus();
    }
}

function tryIncreaseItemQuantity(ItemIdOrLotItemId, itsASerial) {

    let serialAdded = false;
    ItemIdOrLotItemId = parseInt(ItemIdOrLotItemId);

    if (itsASerial === true) {
        let inputSeriales = $('#dtArticle>tbody>tr :input.lotItemId');

        if (!inputSeriales)
            return serialAdded;

        $.each(inputSeriales, function (index, input) {
            if (parseInt(input.value) === ItemIdOrLotItemId) {
                serialAdded = true;
                return false;
            }
        });

        if (serialAdded) {
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: "Este serial ya se agrego!",
                timer: 500,
            });
        }

    } else {
        let LotItemsId = $('#dtArticle>tbody>tr :input.warehouseItemId');

        if (!LotItemsId)
            return serialAdded;

        $.each(LotItemsId, function (index, input) {
            if (parseInt(input.value) === ItemIdOrLotItemId) {

                let tr = $(input).parent().parent()
                let quantity = $(tr).find(':input.quantity ').val();
                let newQuantity = parseFloat(quantity) + 1;

                let existence = $(tr).find(':input.existence').val();

                if (!existence)
                    existence = 0;

                if (parseFloat(existence) < parseFloat(newQuantity)) {
                    newQuantity = existence;
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: labels.QuantityExceedsInventory

                    });
                } else {
                    $(tr).find(':input.quantity ').val(newQuantity);
                }

                serialAdded = true;
                return false;
            }
        });
    }

    return serialAdded;
}

function massTransferItemRowHtml(Index, ItsASerial, WarehouseItemId, WarehouseLotItemId, ItemId, ItemName, Existence, Quantity, Series) {

    let htmlSeries = '';
    if (ItsASerial == true) {
        WarehouseItemId = "";

        let serieArr = []
        if (Series.includes(";") || Series.includes(",")) {
            if (Series.includes(";")) {
                let tempSerieArr = Series.split(";");

                if (tempSerieArr.length > 0)
                    serieArr = tempSerieArr;
            }

            if (Series.includes(",")) {
                let serireArr2 = Series.split(",");
                if (serireArr2.length > 0)
                    serieArr = serieArr.concat(serireArr2);
            }
        } else {
            serieArr.push(Series);
        }

        $.each(serieArr, function (i, _serie) {
            htmlSeries += '<input type="hidden" class="ItemsSeries"  name="Item[' + Index + '].LstSeries[' + i + ']"  value="' + _serie + '" />';
        });

    }

    let html = `
                    <tr>
                        <td>
                            <input type="hidden" name="Item[${Index}].ItemId" value="${ItemId}">
                            <input type="hidden" name="Item[${Index}]._LotItemId" value="${WarehouseLotItemId}" class="lotItemId">
                            <input type="hidden" name="Item[${Index}].WarehouseItemId" value="${WarehouseItemId}" class="warehouseItemId">
                            <input type="hidden" name="Item[${Index}].Serialized" value="${ItsASerial}">
                            <input type="hidden" name="Item[${Index}].ArticleFullName" value="${ItemName}">
                            <span> ${ItemName}</span>
                        </td>
                        <td class="text-right">
                            <input type="hidden" name="Item[${Index}].Existence" value="${Existence.toFixed(2)}" class="existence">
                            <span> ${Existence}</span>
                        </td>
                        <td>
                          ${htmlSeries}
                            <input type="hidden" name="Item[${Index}].Series" class="serie" value="${Series}">
                            <span> ${Series}</span>
                        </td>
                        <td>
                            <input type="number" name="Item[${Index}].Quantity" value="${Quantity}" class = "form-control quantity integer text-right ">
                        </td>
                        <td>
                            <button type="button" class="btn btn-outline-danger btn-xs btnDeleteRow"><i class="far fa-trash-alt"></i></button>
                        </td>
                    </tr>
    `;

    return html;
}

function removeRowTbPoItems(e) {

    e.preventDefault();

    var parent = $(this).parent().parent();
    var indexx = parent.index();
    
    parent.remove();

    var index = 0;
    var trs = $("#dtArticle>tbody>tr");


    $.each(trs, function (a, b) {
        var tr = $(b);
        //tr.attr('data-index', index);

        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) 
                id = id.replace(/[0-9]+/g, index);
            if (name !== undefined) 
                name = name.replace(/[0-9]+/g, index);
            input.attr('id', id).attr('name', name);
        });



        index++;
    });

    
    //enabledDisabledBtnSave();
}

function quantityChange(e) {
    let tr = $(this).parent().parent();

    let quantity = $(tr).find(':input.quantity ').val();
    let newQuantity = parseFloat(quantity);

    let existence = $(tr).find(':input.existence').val();

    if (!existence)
        existence = 0;

    if (parseFloat(existence) < newQuantity) {
        $(tr).find(':input.quantity ').val(existence);
        
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: labels.QuantityExceedsInventory

        });
    }

}

function fileSelected(e) {

    showLoading(labels.processing);
    $('#btnLoadExcel').prop('disabled', true);

    if (!e.target.files) {
        $("#FileNameExcel").val("");
        hideLoading();
        return;
    }

    if (e.target.files.length === 0) {
        $("#FileNameExcel").val("");
        hideLoading();
        return;
    }

    var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);

    let extensionValid = ['xlsx'];

    if (!validateImage(fileExtension, extensionValid)) {

        $("#FileNameExcel")
        $(this).val(null);
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.OnlyFile + ": " + extensionValid.join(','),
            timer: 5000,
        });

    } else {
        $("#FileNameExcel").val(fileName);
        $('#btnLoadExcel').prop('disabled', false);
        hideLoading();
    }

}
function sendToProcessFile() {
    var file = $('#layoutExcel')[0].files[0];
    var tbody = $('#dtArticle>tbody');
    tbody.html('');

    if (!file)
        return;
    

        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file);
        formdata.append("Warehouse_Start_Id", $('#Warehouse_Start_Id').val());

        var request = $.ajax({
            url: urls.GetItemsByExcel
            , method: 'POST'
            , data: formdata
            , cache: false
            , processData: false,  
            contentType: false,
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

            

           
          
           




            $(data).appendTo(tbody);
            $('.btnDeleteRow').click(removeRowTbPoItems);
            numeric();
            integer();
            $('.quantity ').change(quantityChange);

            hideLoading();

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
}

//Reception
function toReceiveChange(e) {
    let tr = $(this).parent().parent();
    let receive = $(this).val();

    if (!receive) {
        $(tr).find('.icon-success').hide();
        $(tr).find('.icon-danger').hide();
        $(tr).find('.icon-warning').show();
        return;
    }

    let quantityToreceive = $(tr).find(':input.Quantity').val();
    if (!quantityToreceive)
        return;

    quantityToreceive = parseFloat(quantityToreceive);
    receive = parseFloat(receive);

    if (quantityToreceive == receive) {
        
        $(tr).find('.icon-warning').hide();
        $(tr).find('.icon-success').show();
        $(tr).find('.icon-danger').hide();
    }

    if (quantityToreceive < receive || quantityToreceive > receive) {
        $(tr).find('.icon-warning').hide();
        $(tr).find('.icon-success').hide();
        $(tr).find('.icon-danger').show();
    }

}

function CheckAll() {

    let AsignarValor = $('#CbxAllItems').prop('checked') === true;
    let AddTriggerChange = (parseFloat(dataValues.QtyItems) < 500);

    $('#dtArticle>tbody>tr :input.ToReceive').each(function () {
        if (AddTriggerChange)
            $(this).val((AsignarValor ? parseFloat($(this).data('recive-quantity')).toFixed(2) : "")).trigger("change");
        else
            $(this).val((AsignarValor ? parseFloat($(this).data('recive-quantity')).toFixed(2) : ""));
    });
}
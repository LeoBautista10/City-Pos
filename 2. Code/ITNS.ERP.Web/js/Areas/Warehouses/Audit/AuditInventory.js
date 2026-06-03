'use strict';
$(start);

let GroupsLoaded = [];
let GroupsLoadedTxt = [];
var ItemsInBranch = [];

let conteoActivo = false;

let TotalPages = 1, CurrentPage = 1;
const inputSearch = document.querySelector('#ItemToSearch');

function start() {
  
    switch (dataValue.action) {
        case 'ItemCount':
            $('.ItemCountHeader input').prop('disabled', true);
            $('#ItemToSearch ').prop('disabled', true);
            $('#ItemToSearch').keydown(keydownItemToSearch);
            enabledisable_search();
            $('#btnSave').click(save);
            break;
        case 'Detail':
            $('#btnSave').hide();
            $('.DivGroupsToAudit').hide();
            $('#BranchAuditForm input').prop('disabled', true);
            $('#search').prop('disabled', false);
            break;
        case 'ItemCounValidation':
            $('.DivGroupsToAudit').hide();
            $('#search').prop('disabled', false);
            $('.ItemCountHeader input').prop('disabled', true);
            $('#ItemToSearch').keydown(keydownItemToSearch);
            $('#btnSave').click(save);

            $('#btnGeneric').html('<i class="fas fa-paper-plane"></i>' + labels.saveSend);
            $('#btnGeneric').click(saveSend);
            $('#fileToUpload').change(UploadFileSecondCount);
            $('#SaveFileSecondCount').click(btnSaveFileSecondCount_CLick);
            break;

        case 'ScanningDamageLosses':
            $('.ItemCountHeader input').prop('disabled', true);
            $('#ItemToSearch ').prop('disabled', true);
            $('#ItemToSearch').keydown(keydownItemToSearch);
            enabledisable_search();
            $('#btnSave').click(save);
            $('.quantityread').change(quantityReadChange);
            break;

    }

    $('#btnStart').click(btnStart);
    $('#btnReset').click(btnReset);

}

function saveSend() {
    $('#SaveSend').val(true);
    save();
}


function save() {

    //saveTbBodyHtml().then((data) => {
        showLoading(labels.processing);
        $('.ItemCountHeader input').prop('disabled', false);
        $('#BranchAuditForm').submit();
    //});
    

}

function enabledisable_search() {
    if (GroupsLoaded.length > 0)
        $('#ItemToSearch ').prop('disabled', false);
}

function getItemsByBranch(branchOfficeId, groupsId, NextPage = false) {
  
    showLoading(labels.processing);

    if (NextPage)
        CurrentPage++;

    var request = $.ajax({
        url: urls.GetItemsByBranch
        , method: 'POST'
        , data: {
            //__RequestVerificationToken: getToken(),
            BranchOfficeId: branchOfficeId,
            GroupsId: groupsId,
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

        let ItemsNoSerial = data.Data.filter((item) => item.IsSerial == false);
        if (ItemsNoSerial.length > 0) {
            console.log(ItemsNoSerial);
            ItemsInBranch = ItemsInBranch.concat(ItemsNoSerial);
        }

        let ItemsSerial = data.Data.filter((item) => item.IsSerial == true);
        if (ItemsSerial.length > 0) {
            console.log(ItemsSerial);
            let ItemsSerialToAdd = [];
            ItemsSerial.forEach((element) => {
                for (let i = 0; i < element.SeriesData.length; i++) {
                    let ElementToAdd = {
                        CurrentQuantity: 1,
                        Whs_WarehouseItemId: element.Whs_WarehouseItemId,
                        Whs_WarehouseLotItemId: element.SeriesData[i].Whs_WarehouseLotItemId,
                        ItemCode: element.ItemCode,
                        ItemName: element.ItemName,
                        Quantity: 0,
                        IsSerial: true,
                        NoSerie: element.SeriesData[i].Serial
                    }
                    ItemsSerialToAdd.push(ElementToAdd);
                }
            });

            ItemsInBranch = ItemsInBranch.concat(ItemsSerialToAdd);
            
        }

        if (NextPage == false)
            TotalPages = data.ToTalPages;
 
        hideLoading();

        if (TotalPages > CurrentPage) {
            getItemsByBranch(branchOfficeId, groupsId, true);
        }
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

function keydownItemToSearch(e) {
    //let dataToSearch = $('#ItemToSearch').val();

    //console.log(dataToSearch);
    var code = e.which || e.keyCode;
    // Backspace, Tab , Enter 
    if (code === 8 || code === 9 || code === 13 ) {
        searchItem(inputSearch.value.toUpperCase())
        inputSearch.value = "";
        $('#ItemToSearch').focus();
    }
}

function searchItem(dataToSearch) {
    if (dataToSearch === "" || dataToSearch === null)
        return;
    dataToSearch = dataToSearch.trim();
   

    let isSerial = (dataToSearch.length >= 15 && isStringNumeric(dataToSearch));
    let foundItemData;

    if (isSerial === true) {

        let TrSeriales = $(`#dtCountItems>tbody>tr.serial`);

        if (TrSeriales.length > 0) {

            if (anySerialIndt(dataToSearch))
                return;

        }
        if (ItemsInBranch.find(item => item != [])) {
            let SerialesData = ItemsInBranch.filter((item) => item.IsSerial == true);
            if (SerialesData.length>0)
                foundItemData = SerialesData.find(item => item.NoSerie.includes(dataToSearch));
        }
    } else {

        foundItemData = ItemsInBranch.find(item => item.ItemCode == dataToSearch);
        if (foundItemData) {
            if (foundItemData.IsSerial === true) {
                if (anySerialIndt(dataToSearch))
                    return;
            }
        }
        let trData = $(`#dtCountItems>tbody>tr.${dataToSearch}`);

        if (trData.length > 0) {
            $('#dtCountItems>tbody>tr').hide(); 

           
            trData.show();

            setTimeout(function () {
                $('#dtCountItems > tbody > tr').show();
            }, 15000);

            var qtyInput = $(trData).find('input.quantityread');
            if (qtyInput.length > 0) {
                let qty = qtyInput.first().val();
                qtyInput.first().val(parseInt(qty) + 1);
                incrementarContador();
                qtyInput.first().trigger('change');
                return;
            }
        }

        
    }

    if (dataValue.action === "ItemCount" || dataValue.action ==="ScanningDamageLosses") {
        if (foundItemData != undefined) {
            let AddData = true;
            if (isSerial === false && foundItemData.IsSerial) {
                if (anySerialIndt(dataToSearch)) {
                    AddData = false;
                }
            }
            if (AddData === true)
                AddtrToTable(foundItemData.Whs_WarehouseItemId, foundItemData.Whs_WarehouseLotItemId, foundItemData.ItemCode, foundItemData.ItemName, foundItemData.IsSerial, foundItemData.NoSerie, true, foundItemData.Quantity, foundItemData.UnitPrice);
        }
        else {
            if (dataValue.action === "ScanningDamageLosses") {
                Swal.fire({
                    icon: "warning",
                    title: "Oops...",
                    html: "Favor de cargar los grupos correspondientes, en mermas no se permite agregar codigos sin identificar",
                    timer: 6000,
                });
            } else {
                AddtrToTable('', '', dataToSearch, dataToSearch, isSerial, dataToSearch, false);
            }
            
        }
        incrementarContador()

    } else {
        Swal.fire({
            icon: "warning",
            title: "Oops...",   
            html: "No esta permitido agregar nuevos folios",
            timer: 5000,
        });

    }
    

   
}

function anySerialIndt(dataToSearch) {
    let TrSeriales = $(`#dtCountItems>tbody>tr.serial`);
    let SeriralAdded = $(TrSeriales).hasClass(`${dataToSearch}`);
    if (SeriralAdded === true) {
        Swal.fire({
            position: "top-end",
            toast: true,
            icon: "error",
            //title: "Oops...",
            html: `Este numero de serie ${dataToSearch} ya se ha agregado!!`,
            timer: 3000,
        });
        $('#ItemToSearch').focus();
        
    }

    return SeriralAdded;
}

function AddtrToTable(WarehouseItemId, WarehouseLotItemId, ItemCode, ItemName, isSerial, Serial, found, CurrentQauntity = 0, UnitPrice = 1) {

    
    let tbody = $('#dtCountItems>tbody');
    let index = tbody.children().length;
    let class2Tr = found === true ? "" : "table-warning";
    let readonlySerial = "";
    
    let ClassTrForfind = ItemCode;
    if (isSerial === true) {
        readonlySerial = "readonly";
        ClassTrForfind += " serial "
        let newSerial = Serial.replace(',', " ");
        ClassTrForfind += newSerial;
    } else {
        Serial = "";
        WarehouseLotItemId = "";
    }
    let tr = `<tr class="${ClassTrForfind} ${class2Tr}">
                    <td>
                            <input type="hidden" name="Items[${index}].Whs_WarehouseItemId" value="${WarehouseItemId}" />
                            <input type="hidden" name="Items[${index}].Whs_WarehouseLotItemId" value="${WarehouseLotItemId}" />
                            <input type="hidden" name="Items[${index}].ItemCode" value="${ItemCode}" />
                            <input type="hidden" name="Items[${index}].IsSerial" value="${isSerial}" />
                            <input type="hidden" name="Items[${index}].UnitPrice" value="${UnitPrice}" />
                            <input type="hidden" name="Items[${index}].Quantity" value="${CurrentQauntity}" class="CurrentQuantity" />

                            ${ItemCode}
                    </td>
                    <td>
                        <input type="hidden" name="Items[${index}].ItemName" value="${ItemName}" />
                        ${ItemName}
                    </td>
                    <td>
                        <input type="hidden" name="Items[${index}].Serie_Txt" value="${Serial}" />
                        ${Serial}
                    </td>
                    <td>
                        <input type="number"  name="Items[${index}].QuantityRead" value="1" class="form-control integer text-right quantityread" ${readonlySerial} />
                    </td>
                    <td>
                        <button type="button"  onclick="deleteRow(this)" class="btn btn-outline-danger btn-xs ItemDeleteRow"><i class="far fa-trash-alt"></i></button>
                    </td>
                </tr>`
    if (index===0)
        $(tr).appendTo(tbody);
    else
        $('#dtCountItems>tbody>tr:first').before(tr);

    $('.quantityread').change(quantityReadChange);
}

function deleteRow(e) {

    console.warn($(e));
     $(e).parent().parent().remove();
    var index = 0;
    var tbody = $("#dtCountItems>tbody>tr");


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



        index++;
    });
}

function SelectGroupsToAudit() {
    $('#ModalGroupsToAudit').appendTo('body').modal('show');

}

function addGroupsToAudit() {
    const Groups = $('.groupsCheck:checked').map(function () { return $(this) }).get();

    let newGroups = [];
    if (Groups.length > 0) {
        Groups.forEach((element) => {
            if (GroupsLoaded.indexOf(element[0].id)===-1) {
                newGroups.push(element[0].id);
                GroupsLoaded.push(element[0].id);
                GroupsLoadedTxt.push(element[0].dataset.value)
            }
        });
    }
    TotalPages = 1;
    CurrentPage = 1;
    if (newGroups.length>0)
        getItemsByBranch($('#WarehouseId').val(), newGroups);

    $('#SpanGroupsToAudit').text("");
    $('#GroupsToAudit').val(GroupsLoaded).change();

    let _groustxt = GroupsLoadedTxt.join(',');
    $('#SpanGroupsToAudit').text(_groustxt);
    enabledisable_search();
    $('#ModalGroupsToAudit').appendTo('body').modal('hide');
}

function isStringNumeric(str) {

    if (typeof str != "string") return false // solo verifica strings
    return !isNaN(str) && // usa `!isNaN()` para verificar si es un número
        !isNaN(parseFloat(str)) // verifica que no sea NaN después de convertir a flotante
}

$(document).ready(function () {
    $("#search").keyup(function (e) {
       
        let _this = this;
        //Show only matching TR, hide rest of them
        $.each($("#dtCountItems>tbody>tr"), function () {
            if ($(this).text().toLowerCase().indexOf($(_this).val().toLowerCase()) === -1)
                $(this).hide();
            else
                $(this).show();
        });
    });
});

function saveTbBodyHtml() {

    return new Promise((resolve, reject) => {
   

        const contentToDownload = $('#dtCountItems>tbody')[0].outerHTML;
        const blob = new Blob([contentToDownload], { type: 'text/html;charset=utf-8' });

        let Id = $('#Id').val();
        let _groustxt = GroupsLoadedTxt.join('_');


        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');

        a.href = url;
        a.download = `Lecturas_${Id}_${dataValue.userId}_${_groustxt}.html`;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
        resolve(true);
    });

}

function quantityReadChange(e) {

    if (dataValue.action !== "ScanningDamageLosses")
        return;

    let read = $(this).val();
    if (!isStringNumeric(read))
        return;


    let tr = $(this).parent().parent();
    var currentQuantity = $(tr).find('input.CurrentQuantity').val();
    

    if (parseInt(currentQuantity) < parseInt(read)) {
        Swal.fire({
            icon: "warning",
            title: "Oops...",
            html: `No esta permitido mermar mas de lo que se tiene en invetario (${currentQuantity}) `,
            timer: 6000,
        });
        $(this).val(currentQuantity);
    }
    
}

function UploadFileSecondCount(e) {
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
    var fileExtension = fileName.substr((fileName.lastIndexOf('.') + 1));
    var extensionIsValid = false;

    if (fileExtension === 'xlsx')
        extensionIsValid = true;

    if (!extensionIsValid) {
        $("#fileToUpload").val(null);
        $("#FileNameSecondCount").val("");
        hideLoading();

            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: labels.OnlyExtension+" xlsx",
                timer: 6000,
            });

    } else {

        $("#FileNameSecondCount").val(fileName);
      
    }
    hideLoading();
    //saveImage(file);
}
function btnSaveFileSecondCount_CLick() {
    let FileToUpload = $("#fileToUpload").val();

    if (FileToUpload == null || FileToUpload === "" || FileToUpload === undefined)
        return;


    let InventoryId = $('#Id').val();

    if (!InventoryId)
        return;


    let fileUpload = $("#fileToUpload").get(0);
    var files = fileUpload.files[0];

    let formData = new FormData();
    formData.append('Id', InventoryId);
    formData.append('fileToUpload', files);

    console.warn(formData);
    
    

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.LoadFromExcelItemCounValidation
        , method: 'POST'
        , data: formData
        , cache: false
        , processData: false
        , contentType: false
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

        $('#dtCountItems>tbody').html(data);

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


function incrementarContador() {

    if (!conteoActivo) return;

    let contador = $("#contadorItems");
    let valorActual = parseInt(contador.text()) || 0;
    contador.text(valorActual + 1);
}

function btnStart() {
    conteoActivo = true;
}

function btnReset() {
    conteoActivo = false;
    $("#contadorItems").text("0");
}
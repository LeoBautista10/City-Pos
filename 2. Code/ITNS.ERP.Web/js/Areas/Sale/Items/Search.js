'use stric';
$(start);

let placeholderDropDownSearch = "TECLEE EL CÓDIGO DE PRODUCTO...";
var ItemsInBranch = [];
const boxSuggestions = document.querySelector('.container-suggestions');
const searchContainer = document.querySelector('.search-input-box');
const inputSearch = document.querySelector('#inputSearch');
let DefaultItemsId = [];
let TotalEfectivo = 0;//esto se ocupa solo en cancelaciones
const FinancialCompanyId = document.querySelector('#FinancialCompany');

let PercentageDiscountByCoupon = false;
let IsTelcel = true;

function start() {
    getItemsByTypesaleBranch();
    if (dataValues.Loocked === 'true' || dataValues.Loocked === 'True') {
        Swal.fire({
            icon: "error",
            title: "!BLOQUEADO!",
            html: "LA SUCURSAL HA SIDO BLOQUEADA EN VENTA POR NO CUMPLIR CON LOS PREINVENTARIOS!",
            timer: 5000,
            allowOutsideClick: false,
        }).then((result) => {
            showLoading(labels.processing);
            window.location.href = urls.ExitCreate;

        });
    }

   
    $('#BranchOfficeId').change(function () {
        ItemsInBranch = [];
        searchContainer.classList.remove('active');
        boxSuggestions.innerHTML = "";
        inputSearch.value = "";
        getItemsByTypesaleBranch()
        cleanAndSetFocusInSearch();
        
    });



    if (dataValues.CanYouChangeBranch === false || dataValues.CanYouChangeBranch === 'False' || dataValues.CanYouChangeBranch === 'false')
        $('#BranchOfficeId').prop('disabled', true);

  

    $('#inputSearch').keypress(function (e) {
        if (e.key === "Enter") {
            e.preventDefault();
        }
    });



    $('#inputSearch').keyup(inputSearchKeyUp);

    hideLoading();

    
  
    



}
function increaseSalesQuantity(LotItemIdOrLotId, IsSerial) {

    let serialAdded = false;
    let ImagesToShow = [];
    let trs = $('#dtPOSItems>tbody>tr');
    if (IsSerial === true) {
        $.each(trs, function (index, tr) {
            let added = $(tr).find('input[data-whswarehouselotitemid]').val();

            if (added !== null && added != undefined && added !== "") {
                if (added === LotItemIdOrLotId) {
                    serialAdded = true;
                    let images = $(tr).find('input[data-imgs]');
                    if (images != "" && images !== undefined && images !== null) {

                        $.each(images, function (img_index, img) {
                            ImagesToShow.push($(img).val());
                        });
                    }

                }
            }

            //let existence = $(parent).find('input[data-existence]').val();
        });



    } else {

        $.each(trs, function (index, tr) {
            let added = $(tr).find('input[data-whswarehouseitemid]').val();

            if (added !== null && added != undefined && added !== "") {
                if (added === LotItemIdOrLotId) {
                    let images = $(tr).find('input[data-imgs]');
                    if (images != "" && images !== undefined && images !== null) {

                        $.each(images, function (img_index, img) {
                            ImagesToShow.push($(img).val());
                        });
                    }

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

        if (ImagesToShow.length > 0)
            showImages(ImagesToShow);

        if (serialAdded === true)
            return serialAdded;
        //return;
    }

    if (ImagesToShow.length > 0)
        showImages(ImagesToShow);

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


function removeRowTbPoItems(e) {

    e.preventDefault();

    var parent = $(this).parent().parent();
    var indexx = parent.index();
    removeRowByIndex(indexx);
    parent.remove();

    var index = 0;
    var tbody = $("#dtPOSItems>tbody>tr");


    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.attr('data-index', index);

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

    DisabledBranch()
}

function removeRowByIndex(indexToRemove) {

    var telcelRow = $('#dtPOSItemsChips > tbody > tr').eq(indexToRemove);


    if (telcelRow.length > 0) {

        telcelRow.remove();

    }
}



function getItemsByTypesaleBranch() {
    $('#ItemId').html('');

    

    //var retailTypeSaleId = $('#RetailTypeSaleId').val();
    var branchOfficeId = $('#BranchOfficeId').val();



    if (
        branchOfficeId === null || branchOfficeId === '' || branchOfficeId === undefined
    ) {
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetItemsByTypesaleBranch
        , method: 'POST'
        , data: { BranchId: branchOfficeId, RetailTypeSaleId: null }
        , cache: true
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

        if (data === 1) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "Esta sucursal no cuenta con una lista de precios, favor de contactar a administración",
                //timer: 2000,
            });

            $('#inputSearch').hide('slow');
            return;
        }

        $('#inputSearch').show('slow');

        ItemsInBranch = data;


        if (DefaultItemsId !== "" && DefaultItemsId !== [] && (dataValues.AnyItems === "false" || dataValues.AnyItems === "False")) {
            var tbody = $('#dtPOSItems>tbody');
            var html = "";

            $.each(DefaultItemsId, function (ix, itemId) {



                let emptyArray = ItemsInBranch.filter(data => {
                    return data.ItemId == itemId;
                })

                if (emptyArray != "" && emptyArray !== null && emptyArray !== undefined) {


                    let indexTb = tbody.children().length;

                    $.each(emptyArray, function (index, itemData) {

                        let price = 0;
                        if (dataValues.action == "Create") {
                            let PendingP = $('#AmountPendingPayment').val();

                            if (PendingP !== "" && PendingP !== null && PendingP !== undefined) {
                                price = parseFloat(PendingP);
                            }
                        } else {
                            price = parseFloat(itemData.Price);
                        }


                        let IsSerial = (itemData.Group === "Series");
                        let existence = parseFloat(itemData.Existence);
                        let itemId = itemData.ItemId;
                        let itemName = itemData.Name;
                        let lotIdorLotItemId = itemData.Id;

                        //html += itemRowHtml(
                        //    indexTb,
                        //    lotIdorLotItemId,
                        //    itemId,
                        //    itemName,
                        //    IsSerial,
                        //    existence,
                        //    1,
                        //    price,
                        //    price,
                        //);


                    });




                }

            });


            $(html).appendTo(tbody);
            $('.PosItemDeleteRow').click(removeRowTbPoItems);
            numeric();
            integer();
         
      
          
            
            hideLoading();
            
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

    request.always(function (jqXHR, textStatus) {


        hideLoading();

    });
}
function CleanModal() {
    $('#ArticleId').val(null);
    $('#CustomeId').val(null);
    $('#Code').val(null);
    $('#Name').val(null);
    $('#Description').val(null);
    $('#ProductLine').val(null);
    $('#Category').val(null);
    $('#Observation').val(null);
    $('#Quantity').val(null);
    $('#Price').val(null);
    $("#NameCustomer").val(null).prop('readonly', false);
    $("#LastName").val(null).prop('readonly', false);
    $("#Phone").val(null).prop('readonly', false);
    $("#Email").val(null).prop('readonly', false);
    $("#RFC").val(null).prop('readonly', false);
    $("#CustomerId").val(null);
    $("#QuantityError").text("");
    $("#PriceError").text("");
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
            emptyArray = ItemsInBranch.filter(data => data.Existence > 0);
        } else {
            emptyArray = ItemsInBranch.filter(data => {
                return data.Name.toLocaleLowerCase().indexOf(dataToSearch.toLocaleLowerCase()) >= 0;
            })
        }



        emptyArray = emptyArray.sort((a, b) => Number(b.Existence) - Number(a.Existence)).map((data, index) => {
            let clsSpan = "info";
            if (data.Existence <= 0)
                clsSpan = "danger";

            let clsSpan2 = "success";

            let formattedPrice = parseFloat(data.Price).toFixed(2);
            let formattedPriceDiscount = parseFloat(data.DiscountPrice).toFixed(2);

            let discountText = (formattedPriceDiscount !== "0.00")
                ? `<span class="badge badge-${clsSpan2} badge-pill">Precio con Descuento: $${formattedPriceDiscount}</span>`
                : ``;

            return `
                <li class="list-group-item d-flex justify-content-between align-items-center" 
                data-found="true" 
                data-group='${data.Group}' 
                data-lotidorlotitemid='${data.Id}' 
                data-existence='${data.Existence}' 
                data-name='${data.Name}' 
                data-price='${formattedPrice}'  
                data-itemid='${data.ItemId}' 
                data-series='${data.Series}'
                data-priceDiscount='${formattedPriceDiscount}'
                id='${index}' 
                tabindex="0"  
                onkeydown='switchFocus(this,event,${index})'>

                <div class="w-100 d-flex justify-content-between align-items-center">
                    <span class="text-truncate" style="max-width: 70%;">${data.Name}</span>

                    <div class="text-right">
                        ${(data.Existence < 1 && dataValues.typePOS !== 2)
                                ? `<span class="badge badge-${clsSpan} badge-pill">${data.Existence}</span>`
                                : ''
                            }

                    <span class="badge badge-${clsSpan2} badge-pill">$${formattedPrice}</span>
                    ${discountText}
                    </div>
                </div>
            </li>`;

        });

        searchContainer.classList.add('active');

        showSuggestions(emptyArray);

        let allList = $('#container-suggestions>li');// boxSuggestions..querySelectorAll('li');
        if (allList !== "" && allList !== undefined) {
            $.each(allList, function (index, li) {
               
            });
        }
    } else {
        searchContainer.classList.remove('active');
    }
}



function getDataItemSelected(BranchId, IsSerial, LotItemIdOrLotId, TotalMXN) {

    //showLoading(labels.processing);
    let _token = getToken();
    return new Promise((resolve, reject) => {
        var request = $.ajax({
            url: urls.FindDataItems
            , method: 'POST'
            , data: {
                __RequestVerificationToken: _token,
                BranchId,
                IsSerial,
                LotItemIdOrLotId,
                PriceLimit: TotalMXN
            }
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
            //    timer: 2000,
            //});
        });
    });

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
    hideLoading();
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

function openModalDenied(ItemDenied, outOfStock, IdArticle) {
    Swal.fire({
        title: (outOfStock ? 'Sin Stock' : labels.NoDataFound),
        text: labels.AddToDenyList,
        icon: "question",
        showConfirmButton: true,
        showDenyButton: true,
        showCancelButton: false,
        confirmButtonText: labels.Save,
        cancelButtonText: labels.Cancel,
        focusConfirm: true,
        allowOutsideClick: false,
    }).then((result) => {
        if (result.isConfirmed) {
            //Swal.fire("Saved!", "", "success");
            //$('.articleName').show();
            //$('.articleFk').first().hide();
            CleanModal();
            $("#Name").val(ItemDenied).change();
            $("#ArticleId").val(IdArticle).change();

            $('#pvModalAddItemsDenied').appendTo('body').modal('show');
            cleanAndSetFocusInSearch();
        }

    });


}



function saveMonthlyPayment() {

    let IsTag = $('#IsTag').val();
    let inputs;
    if (IsTag === true || IsTag === 'true') {
        inputs = $('#ModalMonthlyPaymentInputs :input').not('[name$=".PhoneNumber"]');
    } else {
        inputs = $('#ModalMonthlyPaymentInputs :input').not('[name$=".Tag"]');
    }
    if (validateInputs(inputs)) {
        openModalPayment();

        $('#ModalMonthlyPayment').appendTo('body').modal('hide');
    }



}

function cancelCbxChnage(e) {




    let cancelValid = validateCancelItems();

    if (!cancelValid)
        $(this).prop('checked', false);
}



function BranchOfficeChange() {

    $('#SalesWithin_Soriana').val("");
    let BranchOfficeId = $('#BranchOfficeId').val();

    if (!BranchOfficeId)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetBranchDataById
        , method: 'POST'
        , cache: false
        , data: { __RequestVerificationToken: getToken(), BranchId: BranchOfficeId }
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

        $('#SalesWithin_Soriana').val(data.SalesWithin_Soriana);
        $('#BranchPayJoyPaymentgV2').val(data.BranchPayJoyPaymentgV2);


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


function cleanAndSetFocusInSearch() {


    if ($('.search-input-box').attr('class')) {
        searchContainer.classList.remove('active');
    }

    if (boxSuggestions !== undefined && boxSuggestions !== null)
        boxSuggestions.innerHTML = "";
    if (inputSearch !== undefined && inputSearch !== null) {
        inputSearch.value = "";
        if (dataValues.action !== "Swap") {
            inputSearch.focus();
        }


    }

}
function DisabledBranch() {

  

   

    if ($('#dtPOSItems>tbody>tr').length > 0) {
       
        $('#BranchOfficeId').prop('disabled', true);
    } else {
        

       // if (dataValues.CanYouChangeBranch === true || dataValues.CanYouChangeBranch === 'True' || dataValues.CanYouChangeBranch === 'true')
            $('#BranchOfficeId').prop('disabled', false);


    }
}
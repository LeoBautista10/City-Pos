'use stric';




$(start);


let placeholderDropDownSearch = "Teclee 3 letras del producto deseado o seleccione";
var ItemsInBranch = [];

const boxSuggestions = document.querySelector('.container-suggestions');
const searchContainer = document.querySelector('.search-input-box');
const inputSearch = document.querySelector('#inputSearch');
let DefaultItemsId = [];

function start() {

    console.log(dataValues.IdArticle)
    console.log(dataValues.changeBranch)
    $('#Group').change(changeGroup);
    $('#SubGroup').change(changeSubGroup);

    console.log("brancha" + $('#Cat_WarehouseId').val())
  
    //$('#RetailTypeSaleId').change(getDataTypeSale);
    getDataTypeSale();
    if (dataValues.Admin !== "True") {
        $('.cmbWarehouse').prop('disabled', true);
    }
    //$('#Cat_WarehouseId').change(function () {
    //    getItemsByTypesaleBranch();
    //});

    $('#inputSearch').keyup(inputSearchKeyUp);

                $('#inputSearch').keypress(function (e) {
                    if (e.key === "Enter") {
                        e.preventDefault();
                    }
                });


    if ((dataValues.Action == 'Edit' || dataValues.Action == 'Detail' )&& dataValues.IdArticle!='') {

        $(".articleName").hide();

        var textBox = $("#Name_Denaied");
        textBox.prop("readonly", true);

        if (dataValues.Action == 'Detail') {
            $('.infoReadOnly :input').prop("disabled", true);
        }

    }
    if (dataValues.Action == 'Detail') {
        $('.infoReadOnly :input').prop("disabled", true);
    }   

    $('#Phone').change(POSCreditPayJoyVM_EmailChnage);



    $('#Cat_WarehouseId').change(getItemsByTypesaleBranch);

}




function changeGroup() {
    $('#SubGroup').html('');
    var group = $('#Group').val();
    if (group === null || group === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetSubgroupByGroup
        , method: 'POST'
        , cache: false
        , data: { GroupId: group }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#SubGroup').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#SubGroup').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.subgroup !== '0')
            $('#SubGroup').val(dataValues.subgroup).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}



function changeSubGroup() {
    $('#ThirdGroup').html('');
    var group = $('#SubGroup').val();
    if (group === null || group === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetThirdGroupBySubGroup
        , method: 'POST'
        , cache: false
        , data: { SubGroupId: group }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#ThirdGroup').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#ThirdGroup').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.subgroup !== '0')
            $('#ThirdGroup').val(dataValues.subgroup).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

//$(document).ready(function () {
//    $("#CatItemId").change(function () {
//        if ($(this).val() === "") {
//            $(".articleName").show();
//            Clean();
//        } else {
//            $(".articleName").hide();
//        }
//    });
//});



function Clean() {
    $('#ArticleId').val(null);
    $('#CustomeId').val(null);
    $('#Code').val(null);
    $('#Name_Denaied').val(null);
    $('#Description').val(null);
    $('#ProductLine').val(null);
    $('#Category').val(null);
    $('#Brand').val(null);
    //$("#NameCustomer").val(null).prop('readonly', false);
    //$("#LastName").val(null).prop('readonly', false);
    //$("#Phone").val(null).prop('readonly', false);
    //$("#Email").val(null).prop('readonly', false);
    //$("#RFC").val(null).prop('readonly', false);
    $("#CustomerId").val(null);
    $("#QuantityError").text("");
    $("#PriceError").text("");
}


function searchCustomerProspect() {


    var RFC = $("#RFC").val();
    var Email = $("#vm_Email").val();




    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.SearchCustomer
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            RFC,
            Email
        }
        , cache: false
    });


    request.done(function (data) {

        console.warn(data);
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
            $("#Name_Customer").val(null).prop('readonly', false);
            $("#LastName").val(null).prop('readonly', false);
            $("#Phone").val(null).prop('readonly', false);
            $("#Email").val(null).prop('readonly', false);
            $("#RFC").val(null).prop('readonly', false);
            $("#Cat_CustomerId").val(null);
            return;
        }
        if (data) {
            console.log(data)

            $("#Name_Customer").val(data.Name).prop('readonly', true);
            $("#LastName").val(null).prop('readonly', true);
            $("#Phone").val(data.PhoneNumber).prop('readonly', true);
            $("#Email").val(data.Email).prop('readonly', true);
            $("#RFC").val(data.RFC).prop('readonly', true);

            $("#Cat_CustomerId").val(data.Id);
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
        console.log(jqXHR)
    });




}




/////Busqueda de items


function getDataTypeSale(e) {
    let dataId = "1";

    console.log("ides "+dataId)

    if (dataId == null || dataId === "" || dataId === undefined)
        return;

    showLoading(labels.processing);

    //paymethodsByTypeSale();
    getItemsByTypesaleBranch();
    //cleanAndSetFocusInSearch();

    let _token = getToken();
    var request = $.ajax({
        url: urls.GetDataTypeSale
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            RetailTypeSaleId: dataId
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
        ////$('#Cat_CustomerId').val(data.Cat_CustomerId).change();
        //if (data.SpecificCustomer === true)
        //    //$('#Cat_CustomerId').prop('disabled', true);
        //else
        //    ////$('#Cat_CustomerId').prop('disabled', false);

        $('#FinancialCompany').val(data.FinancialCompanyData);
        $('#TypeSaleItsAPayment').val(data.ItsAPayment);
        DefaultItemsId = data.DefaultItems;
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



function getItemsByTypesaleBranch() {
    $('#ItemId').html('');

    var retailTypeSaleId = null;
    var branchOfficeId = $('#Cat_WarehouseId').val();


    console.log(retailTypeSaleId)
    console.log(branchOfficeId)

    if (
        branchOfficeId === null || branchOfficeId === '' || branchOfficeId === undefined
    ) {
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetItemsByTypesaleBranch
        , method: 'POST'
        , data: { BranchId: branchOfficeId, RetailTypeSaleId: retailTypeSaleId }
        , cache: false
    });

    request.done(function (data) {
        if (data === 1) {
            hideLoading();
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: "La sucursal no cuenta con una lista de precios asignada",
                timer: 2000,
            });

            return;

        }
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



function inputSearchKeyUp(e) {

    e.preventDefault();

    console.warn("Entro");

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

        //emptyArray = ItemsInBranch.filter(data => {
        //    return data.Name.toLocaleLowerCase().indexOf(dataToSearch.toLocaleLowerCase()) >= 0;
        //})

        if (dataToSearch === "***") {
            emptyArray = ItemsInBranch.filter(data => data.Existence > 0);
        } else {
            emptyArray = ItemsInBranch.filter(data => {
                return data.Name.toLocaleLowerCase().indexOf(dataToSearch.toLocaleLowerCase()) >= 0;
            })
        }

        emptyArray = emptyArray.map((data, index) => {
            let clsSpan = "info";
            if (data.Existence <= 0)
                clsSpan = "danger"
            return (data = `<li class="list-group-item d-flex justify-content-between align-items-center" data-found="true" data-group='${data.Group}' data-lotidorlotitemid='${data.Id}' data-existence='${data.Existence}' data-name='${data.Name}' data-price='${data.Price}'  data-itemid='${data.ItemId}' data-series='${data.Series}'  id='${index}' tabindex="0"  onkeydown='switchFocus(this,event,${index})'>${data.Name} <span class="badge badge-${clsSpan} badge-pill"> ${data.Existence} </span></li>`);

        });

        searchContainer.classList.add('active');

        showSuggestions(emptyArray);

        let allList = $('#container-suggestions>li');// boxSuggestions..querySelectorAll('li');
        if (allList !== "" && allList !== undefined) {
            $.each(allList, function (index, li) {
                li.setAttribute('onclick', 'selectItem(this)');
            });
        }
    } else {
        searchContainer.classList.remove('active');
    }
}

function selectItem(element) {


    if (element.dataset.found === "false" || element.dataset.found === "False") {
        //openModalDenied(element.dataset.name, false);
        $(".articleName").show();
        $(".articleFk").hide();
        //$("#Name").val(element.dataset.name);
        //cleanAndSetFocusInSearch();
        openModalDenied(element.dataset.name, true, null);

    } else {


        let IsSerial = false;
        let existence = parseFloat(element.dataset.existence);
        let itemId = element.dataset.itemid;
        let itemName = element.dataset.name;
        let lotIdorLotItemId = element.dataset.lotidorlotitemid;
        let series = element.dataset.series;

        switch (element.dataset.group) {
            case "Series":
                IsSerial = true;
                if (existence <= 0) {
                    openModalDenied(itemName, true, itemId);
                    $("#Cat_ItemId").val(itemId);
                    $("#ItemIds").val(itemId).change();
                    $("#Name_Denaied").val(itemName);
                    $(".articleName").hide();
                    $(".articleFk").show();
                    cleanAndSetFocusInSearch();
                    return;
                }
                break;
            case "Productos":
                if (existence <= 0) {
                    openModalDenied(itemName, true, itemId);
                    $("#Cat_ItemId").val(itemId);
                    $("#ItemIds").val(itemId).change();
                    $("#Name_Denaied").val(itemName);
                    $(".articleName").hide();
                    $(".articleFk").show();
                    cleanAndSetFocusInSearch();
                    return;
                }
                break;
            case "Servicios":


                break;
        }

        showLoading(labels.processing);

  
        //let Added = increaseSalesQuantity(lotIdorLotItemId, IsSerial)


        //if (Added === true) {
        //    hideLoading();
        //    cleanAndSetFocusInSearch();
        //    return;
        //}

        openModal()
        hideLoading();

        cleanAndSetFocusInSearch();
    }


    return;
}

//const showSuggestions = list => {
//    let listData;

//    if (!list.length) {
//        userValue = inputSearch.value;
//        listData = `<li class="list-group-item" id='0' tabindex="0" data-found="false" data-name='${userValue}'  onkeydown='switchFocus(this,event,0)'>${userValue}</li>`;
//    } else {
//        listData = list.join(' ');
//    }

//    boxSuggestions.innerHTML = listData;
//};




const showSuggestions = list => {
    let listData;

    if (!list.length) {
        userValue = inputSearch.value;
        
        var request = $.ajax({
            url: urls.SearchMaster,
            method: 'POST',
            data: { userValue: userValue },
            cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                listData = `<li class="list-group-item" id='0' tabindex="0" data-found="false" data-name='${userValue}' onclick='switchFocus(this,event,0)' onkeydown='switchFocus(this,event,0)'>${userValue}</li>`;

            } else {
                listData = `<li class="list-group-item" id='0' tabindex="0" data-found="true" data-group='${data.Group}' data-existence='${0}' data-itemid='${data.ItemId}' data-name='${data.Name}' onclick='selectItem(this)' >${data.Name}</li>`;
            }

          boxSuggestions.innerHTML = listData;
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

    } else {
        listData = list.join(' ');
        boxSuggestions.innerHTML = listData;
    }
    boxSuggestions.innerHTML = listData;
};


//function switchFocus(element, key, current) {
//    key.preventDefault();

//    switch (key.code) {
//        case "ArrowDown":
//            document.getElementById(current + 1).focus();
//            break;
//        case "ArrowUp":
//            let itemIndex = current - 1;
//            if (itemIndex < 0) {

//                const end = inputSearch.value.length;
//                inputSearch.setSelectionRange(end, end);
//                inputSearch.focus();
//            }
//            else
//                document.getElementById(itemIndex).focus();
//            break;
//        case "Escape":
//        case "BracketRight":
//            break;
//        case "Enter":
//            selectItem(element);
//            break;
//    }

//    //if (key.code == "ArrowDown") document.getElementById(current + 1).focus();
//    //else if (key.code == "ArrowUp") document.getElementById(current - 1).focus();
//    //else if (key.code == "Enter") alert(`Seleccionando el elemento ${current}`);
//}


function switchFocus(element, event, current) {
    event.preventDefault();

    if (event.type === "click" || event.type === "contextmenu") {
       
        selectItem(element);
    } else if (event.type === "keydown") {
        switch (event.code) {
            case "ArrowDown":
                document.getElementById(current + 1).focus();
                break;
            case "ArrowUp":
                let itemIndex = current - 1;
                if (itemIndex < 0) {
                    const end = inputSearch.value.length;
                    inputSearch.setSelectionRange(end, end);
                    inputSearch.focus();
                } else {
                    document.getElementById(itemIndex).focus();
                }
                break;
            case "Escape":
            case "BracketRight":
                break;
            case "Enter":
                selectItem(element);
                break;
        }
    }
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
            $("#Name_Denaied").val(ItemDenied).change();
            $("#ArticleId").val(IdArticle).change();

            $('#pvModalAddItemsDenied').appendTo('body').modal('show');
            cleanAndSetFocusInSearch();
        }

    });


}



function openModal() {
    Swal.fire({
        title: ( 'El articulo tiene existencia, no se puede agregar a negados' ),
        text: labels.AddToDenyList,
        icon: "question",
        showConfirmButton: true,
        showDenyButton: true,
        showCancelButton: false,
        cancelButtonText: labels.Cancel,
        focusConfirm: true,
        allowOutsideClick: false,
    }).then((result) => {
        if (result.isConfirmed) {
            CleanModal();
            cleanAndSetFocusInSearch();
        }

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
        inputSearch.focus();
    }

}

function CleanModal() {
    $('#ArticleId').val(null);
    $('#CustomeId').val(null);
    $('#Code').val(null);
    $('#Name_Denaied').val(null);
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


    $('#ClassificatonId').val(null);
    $('#Group').val(null);
    $('#SubGroup').val(null);
    $('#ThirdGroup').val(null);
    $('#ModelId').val(null);
}

function saveProductDenied() {

    var articleId = $("#ArticleId").val();


    var quantity = $("#Quantity").val();
    var price = $("#Price").val();

    var Marca = $("#BrandId").val();
    var Atributo = $("#ClassificatonId").val();
    var Grupo = $("#Cat_GrupoId").val();
    var Subgrupo = $("#Cat_SubGrupoId").val();
    var Thirdgrupo = $("#Cat_ThirdgrupoId").val();
    var Model = $("#ModelId").val();
    var NameArticle = $("#Name_Denaied").val();
    var Description = $("#Description").val();

    var quantityNumeric = quantity === "" ? 0 : parseFloat(quantity);
    var priceNumeric = price === "" ? 0 : parseFloat(price);
    $("#QuantityError").text("");
    $("#PriceError").text("");
    $("#BrandError").text("");
    $("#ClassificatonError").text("");
    $("#GroupError").text("");
    $("#SubGroupError").text("");
    $("#ThirdGroupError").text("");
    $("#ModelError").text("");
    $("#NameError").text("");
    $("#DescriptionError").text("");

    //if (quantityNumeric == 0) {
    //    $("#QuantityError").text(labels.GreaterThan + " 0");

    //}
    //if (priceNumeric == 0) {
    //    $("#PriceError").text(labels.GreaterThan + " 0");
       
    //}


    let isValid = true;

    if (articleId === '') {
        if (NameArticle === '' || NameArticle === null) {
            $("#NameError").text(labels.Required);
            isValid = false;
        } else {
            $("#NameError").text('');
        }

        if (Description === '' || Description === null) {
            $("#DescriptionError").text(labels.Required);
            isValid = false;
        } else {
            $("#DescriptionError").text('');
        }

        if (Marca === '' || Marca === null) {
            $("#BrandError").text(labels.Required);
            isValid = false;
        } else {
            $("#BrandError").text('');
        }

        if (Atributo === '' || Atributo === null) {
            $("#ClassificatonError").text(labels.Required);
            isValid = false;
        } else {
            $("#ClassificatonError").text('');
        }

        if (Grupo === '' || Grupo === null) {
            $("#GroupError").text(labels.Required);
            isValid = false;
        } else {
            $("#GroupError").text('');
        }

        if (Subgrupo === '' || Subgrupo === null) {
            $("#SubGroupError").text(labels.Required);
            isValid = false;
        } else {
            $("#SubGroupError").text('');
        }

        
        if (!isValid) {
            return;
        }
    }
 




    var model = {
        LotItemIdOrLotId: $("#ArticleId").val(),
        Cat_CustomerId: $("#CustomeId").val(),
        Quantity: quantityNumeric,
        Observation: $("#Observation").val(),
        Price: priceNumeric,

        Code: $("#Code").val(),
        Name: $("#Name_Denaied").val(),
        Description: $("#Description").val(),
        ProductLine: $("#ProductLine").val(),
        Category: $("#Category").val(),
        Cat_BrandId: $("#BrandId").val(),

        Cat_WarehouseId: $("#Cat_WarehouseId").val(),

        Atributo_CatC1_Id: $("#ClassificatonId").val(),
        Cat_SubGrupoId: $("#Cat_SubGrupoId").val(),
        Cat_ThirdgrupoId: $("#Cat_ThirdgrupoId").val(),
        Model_CatC4_Id: $("#ModelId").val(),


        NameCustomer: $("#NameCustomer").val(),
        LastName: $("#LastName").val(),

        vm: {
            Name: $("#NameCustomer").val(), //+ " " + $("#LastName").val(),
            PhoneNumber: $("#Phone").val(),
            Email: $("#Email").val(),
            //RFC: $("#RFC").val(),
            BranchId: $("#Cat_WarehouseId").val()
        }
    };



    

    addListDenied(model);




}

function addListDenied(model) {



    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.AddDataToDenyList
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            ItemsDeined: model
        }
        , cache: false
    });


    request.done(function (data) {

        console.warn(data);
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

        if (data == 1) {
            Swal.fire("Saved!", "", "success");
            $('#pvModalAddItemsDenied').modal('hide');
            window.location.href = urls.Index;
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

}



function POSCreditPayJoyVM_EmailChnage() {
    let phone =$('#Phone').val();
    let email = ""//$('#Email').val();
    if (phone === '' || phone === undefined) {
        return;
    }

    searchProspect("", email, phone);
}

function searchProspect(RFC, Email, PhoneNumber) {

    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.SearchCustomer
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            RFC,
            Email,
            PhoneNumber
        }
        , cache: false
    });


    request.done(function (data) {

        console.warn(data);
        if (data === 0) {
            hideLoading();
            return;
        }

        if (data) {
            console.log(data)
            $("#Email").val(data.Email);
            $("#NameCustomer").val(data.Name);
            $('#Cat_ProspectId').val(data.Id);
            hideLoading();
        }


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();

    });
}

'use stric';
$(start);



function start() {

    



    $('#modalBtnSaveIMEI').click(SaveIMEISIMCARD);
    $('#addChipGift').click(SimCardGift);
    $('#dismissChipGift').click(ExitChipGift);
    $('#POS_TelcelVM_IMEI').change(IMEEIChange);
    $('#CelConfirm').change(validatePhoneNumbers);

    $('#POS_TelcelVM_PhoneNumber').change(EmailChnages);



    $('#POS_TelcelVM_Cat_StateId').change(changeMStates);
    $('#CloseIMEI').click(removeGift);
    changeMStates();
}


function changeMStates() {
    $('#POS_TelcelVM_Cat_CityId').html('');


    var state = $('#POS_TelcelVM_Cat_StateId').val();
    console.log(state)
    if (state === null || state.trim() === '') {
        return;
    }
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $('#POS_TelcelVM_Cat_CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#POS_TelcelVM_Cat_CityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.CityId !== "")
                $('#POS_TelcelVM_Cat_CityId').val(ids.CityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    
}


function GetItemsByTypesaleBranchDown() {
    $('#ItemId').html('');

    var retailTypeSaleId = $('#RetailTypeSaleId').val();
    var branchOfficeId = $('#BranchOfficeId').val();

    if (
        retailTypeSaleId === null ||
        retailTypeSaleId === '' ||
        retailTypeSaleId === undefined ||
        branchOfficeId === null ||
        branchOfficeId === '' ||
        branchOfficeId === undefined
    ) {
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetItemsByTypesaleBranchDown,
        method: 'POST',
        data: { BranchId: branchOfficeId, RetailTypeSaleId: retailTypeSaleId },
        cache: false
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

        $('#SIMCARD').empty();
        $('#SIMCARD').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#SIMCARD').append($('<option>', {
                value: item.Id,
                text: item.Name,
                'data-name': item.Name,
                'data-existence': item.Existence,
                'data-price': item.Price,
                'data-serie': item.Series,
                'data-itemid': item.ItemId,
                'data-isserie': item.IsSerie,
                'data-warehouselotitemid': item.warehouselotitemid,
                'data-warehouseitemid': item.warehouseitemid
            }));
        });


        $('#SIMCARD').on('change', function () {
            var selectedOption = $(this).find(':selected');
            var name = selectedOption.data('name');
            var existence = selectedOption.data('existence');
            var price = selectedOption.data('price');
            var serie = selectedOption.data('serie');
            var ItemId = selectedOption.data('itemid');
            var IsSerie = selectedOption.data('isserie');
            var Warehouselotitemid = selectedOption.data('warehouselotitemid');
            var Warehouseitemid = selectedOption.data('warehouseitemid');

            $('#Name').val(name);
            $('#Existencia').val(existence);
            $('#Precio').val(price);
            $('#Serie').val(serie);
            $('#ItemId').val(ItemId);

            $('#IsSerie').val(IsSerie);
            $('#Warehouselotitemid').val(Warehouselotitemid);
            $('#Warehouseitemid').val(Warehouseitemid);
        });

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


function SaveIMEISIMCARD() {
    let SIMCARD = $('#SIMCARD').val();
    let inputsDta = $('.DataTelcel :input');
    //$("#SIMCARDError").text("");
    //if (SIMCARD === '' || SIMCARD===unidefined) {
    //    $("#SIMCARDError").text(labels.Required);
    //}

    let DataValid = validateInputs(inputsDta);

    if (DataValid === false) 
         return;
  
    

    let IMEI = $('#IMEI').val();

    console.log()
    let Name = $('#Name').val();
    let Serie = $('#Serie').val();
    let ItemId = $('#ItemId').val();

    let IsSerie = $('#IsSerie').val();
    let Warehouselotitemid = $('#Warehouselotitemid').val();
    let Warehouseitemid = $('#Warehouseitemid').val();


    var tbodyTrs = $('#dtPOSItems>tbody>tr');


  

    var index = tbodyTrs.length;
    let htmlTrs = "";



    let isItSerie = false;
    if (IsSerie === 'true' || IsSerie === 'True') {
        isItSerie = true;
    }

   

  

        
        $('#pvModalIMEI').appendTo('body').modal('hide');
        let valid = true;
        let total = $('#POS_TelcelVM_TotalAmount').val();
        total = parseFloat(total);

        if (validateImeis() === false) {
            $('#POS_TelcelVM_IMEI').addClass('input-validation-error');
            $('#POS_TelcelVM_IMEI').parent()
                .find("span[data-valmsg-for]")
                .removeClass("field-validation-valid")
                .addClass("field-validation-error")
                .text("Serie no coincide con los productos agregados");
            valid = false;
        } else {
            $('#POS_TelcelVM_IMEI').remove('input-validation-error');
            $('#POS_TelcelVM_IMEI').parent()
                .find("span[data-valmsg-for]")
                .removeClass("field-validation-error")
                .addClass("field-validation-valid")
                .text();
        }

        if (valid === true) {
            //$('#modalDataCredits').appendTo('body').modal('hide');

            openModalPayment();
    }
        else {
            removeGift();
        }
    
}


function cleanTelcel() {
    $('#IMEI').val(null);
    $('#SIMCARD').val('').change();
    $('#CHIPS').val(null);
    $('#Name').val(null);
    $('#Serie').val(null);
    $('#ItemId').val(null);
    $('#IsSerie').val(null);
    $('#Warehouselotitemid').val(null);
    $('#Warehouseitemid').val(null);
}


function IMEEIChange() {
    let valid = validateImeis();

    if (valid === false) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: "Serie no coincide con los productos agregados",
            timer: 2000,
        });
    }
}

function validateImeis() {
    let imei = $('#POS_TelcelVM_IMEI').val();
    let series = $('#dtPOSItems>tbody>tr :input[data-series]');


    let SeriesExiste = false;
    if (series !== "" && series !== null && series !== undefined) {
        $.each(series, function (i, serie) {
            if (serie.value === imei) {
                SeriesExiste = true;
                return true;
            }
        });
    } else
        return false;

    return SeriesExiste;
}


function validatePhoneNumbers() {
    var celValue = document.getElementById("Cel").value;
    var celConfirmValue = document.getElementById("CelConfirm").value;

    
    if (celValue !== celConfirmValue) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: "Los números de celular no coinciden. Favor de revisar los digitos.",
            timer: 2000,
        });
    }

    document.getElementById("POS_TelcelVM_PhoneNumber").value = celConfirmValue;
    EmailChnages();
}


function EmailChnages() {
    let phone = $('#POS_TelcelVM_PhoneNumber').val();
    let email = "";//$('#POS_TelcelVM_Email').val();

    if (phone === '' || phone == null) { 
        return;
    }


    searchProspecTelcel("", email, phone);
}

function searchProspecTelcel(RFC, Email, PhoneNumber) {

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
            $("#POS_TelcelVM_Email").val(data.Email);
            $("#POS_TelcelVM_ProspectName").val(data.Name);
            $('#Cat_ProspectId').val(data.Id);
            hideLoading();
        }


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();

    });
}


function SimCardGift() {
    let SIMCARD = $('#SIMCARD').val();
    let inputsDta = $('.DataTelcel :input');
    let DataValid = validateInputs(inputsDta);
    if (DataValid === false)
        return;
    let IMEI = $('#IMEI').val();
    console.log()
    let Name = $('#Name').val();
    let Serie = $('#Serie').val();
    let ItemId = $('#ItemId').val();
    let IsSerie = $('#IsSerie').val();
    let Warehouselotitemid = $('#Warehouselotitemid').val();
    let Warehouseitemid = $('#Warehouseitemid').val();
    var tbodyTrs = $('#dtPOSItems>tbody>tr');
    var index = tbodyTrs.length;
    let htmlTrs = "";
    let isItSerie = false;
    if (IsSerie === 'true' || IsSerie === 'True') {
        isItSerie = true;
    }
    if (SIMCARD != null && SIMCARD != '') {
        htmlTrs += itemRowHtml(
            index,
            (isItSerie ? Warehouseitemid : Warehouselotitemid),
            ItemId,
            Name,
            isItSerie,
            1,
            1,
            0.00,
            0.00,
            Serie,
            true
        );
        index++;


        if (htmlTrs !== "") {
            var tbody = $('#dtPOSItems>tbody');
            $(htmlTrs).appendTo(tbody);
            $('#pvModalChipsGift').appendTo('body').modal('hide');
            let valid = true;
            let total = $('#POS_TelcelVM_TotalAmount').val();
            total = parseFloat(total);

        

            if (valid === true) {

                $('#pvModalChipsGift').appendTo('body').modal('hide');


                let params = $('#pvModalChipsGift').data('params');

                openModales(params.FinancialCompany, params.TypeSaleItsAPayment, params.IsChip, params.IsTag);
            }
           
        }
        return;
    }
}

function ExitChipGift() {
    let params = $('#pvModalChipsGift').data('params');

    let chipGiftOptional = params.ChipGiftOptional

   
    ///si financiera páyjoy es opcional
    if (chipGiftOptional === true || chipGiftOptional === 'True' || chipGiftOptional === 'true') {
        openModales(params.FinancialCompany, params.TypeSaleItsAPayment, params.IsChip, params.IsTag);
    }
}
function removeGift() {
    $('#dtPOSItems tbody tr.tr_gift').remove();
}




$("#pvModalIMEI .close").click(function () {
    removeGift();
});

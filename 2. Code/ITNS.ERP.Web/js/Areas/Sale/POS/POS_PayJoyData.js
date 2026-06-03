'use stric';
$(start);


function start() {
    $('#modalBtnSavePayJoy').click(savePayJoyData);
    $('#POSCreditPayJoyVM_PhoneNumber').change(POSCreditPayJoyVM_EmailChnage);
    $('#POSCreditPayJoyVM_IMEI').change(imeChange);
    $('#POSCreditPayJoyVM_WeeklyAmount').change();

    $('#POSCreditPayJoyVM_Cat_StateId').change(changeMState);
    changeMState();

    $('#TimeFinanciamieto').change(changeTimeFinanciamieto);
    
   
}




function changeTimeFinanciamieto() {
    let TimeFinanciamieto = $('#TimeFinanciamieto').val();
    var price = 0;

    
    var inputElement = document.querySelector('input[name="PosItems["][name$="].Price"]');

   
    var giftElement = document.querySelector('input[name="PosItems["][name$="].Gift"]');

    var isGift = giftElement.value;

    if (isGift === false || isGift==='false') {
        

            price = inputElement.value;
            insurance(price, TimeFinanciamieto);
        
        
    } else {
        Swal.fire({
            icon: "warning",
            title: "Oops...",
            html: "El producto es un regalo.",
            timer: 2000,
        });
    }

   

    
}



function changeMState() {
    $('#POSCreditPayJoyVM_Cat_CityId').html('');


    var state = $('#POSCreditPayJoyVM_Cat_StateId').val();

    var City = $("#CityId").val();

    if (state === null || state === '' || state === undefined) {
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
            $('#POSCreditPayJoyVM_Cat_CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#POSCreditPayJoyVM_Cat_CityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.CityId !== "") {
                $('#POSCreditPayJoyVM_Cat_CityId').val(ids.CityId).change();
                hideLoading();
                return;
            }
            if (City !== null || City!=="") {
                $('#POSCreditPayJoyVM_Cat_CityId').val(City).change();
            }

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    
}


function savePayJoyData() {
    let validData = validateData();

    if (validData === false)
        return;

    let valid = true;
    let montoSemanal = $('#POSCreditPayJoyVM_WeeklyAmount').val();
    let montoEnganche = $('#POSCreditPayJoyVM_DownPaymentAmount').val();
    let total = $('#POSCreditPayJoyVM_TotalAmount').val();
    total = parseFloat(total);

    if (total <= parseFloat(montoSemanal)) {
        $('#POSCreditPayJoyVM_WeeklyAmount').addClass('input-validation-error');
        $('#POSCreditPayJoyVM_WeeklyAmount').parent()
            .find("span[data-valmsg-for]")
            .removeClass("field-validation-valid")
            .addClass("field-validation-error")
            .text(labels.LessThan + " " + labels.TotalAmount + "( $ " + total + " )");
        valid = false;
    } else {
        $('#POSCreditPayJoyVM_WeeklyAmount').remove('input-validation-error');
        $('#POSCreditPayJoyVM_WeeklyAmount').parent()
            .find("span[data-valmsg-for]")
            .removeClass("field-validation-error")
            .addClass("field-validation-valid")
            .text();
    }

    if (total <= parseFloat(montoEnganche)) {
        $('#POSCreditPayJoyVM_DownPaymentAmount').addClass('input-validation-error');
        $('#POSCreditPayJoyVM_DownPaymentAmount').parent()
            .find("span[data-valmsg-for]")
            .removeClass("field-validation-valid")
            .addClass("field-validation-error")
            .text(labels.LessThan + " " + labels.TotalAmount + "( $ " + total + " )");
        valid = false;
    } else {
        $('#POSCreditPayJoyVM_DownPaymentAmount').remove('input-validation-error');
        $('#POSCreditPayJoyVM_DownPaymentAmount').parent()
            .find("span[data-valmsg-for]")
            .removeClass("field-validation-error")
            .addClass("field-validation-valid")
            .text();
    }

    let imei = $('#POSCreditPayJoyVM_IMEI').val();
    if (validateImei(imei)=== false) {
        $('#POSCreditPayJoyVM_IMEI').addClass('input-validation-error');
        $('#POSCreditPayJoyVM_IMEI').parent()
            .find("span[data-valmsg-for]")
            .removeClass("field-validation-valid")
            .addClass("field-validation-error")
            .text("Serie no coincide con los productos agregados");
        valid = false;
    } else {
        $('#POSCreditPayJoyVM_IMEI').remove('input-validation-error');
        $('#POSCreditPayJoyVM_IMEI').parent()
            .find("span[data-valmsg-for]")
            .removeClass("field-validation-error")
            .addClass("field-validation-valid")
            .text();
    }

    if (valid === true) {
        $('#modalDataCredits').appendTo('body').modal('hide');
        openModalPayment();
    }


}

function InsuranceModal() {
    let InsuranceValue = document.querySelector('input[name="RequireInsurance"]:checked').value;
    if (InsuranceValue === true || InsuranceValue === 'true' || InsuranceValue === 'True') {
        $('#pvModalInsurance').appendTo('body').modal('show');
        $('#modalBtnInsurance').click(addInsurance);
        return;
    } else {
        openModalPayment();
    }

}

function validateData() {
    let inputs = $('.DataPayJoyInputs :input');
    let validGral = true;
    $.each(inputs, function (i, input) {


        let validInput = true;
        let textError = "";
        let valInput = $(input).val();


        if ($(input).is(':hidden')) {
            
            return; 
        }


        if (input.required === true) {
            if (!validateRequired(valInput)) {
                validInput = false;
                validGral = false;
                textError = labels.Required;
            }
        }

        if (validInput) {
            switch (input.type) {
                case 'email':
                    if (!validateEmail(valInput)) {

                        validInput = false;
                        validGral = false;
                        textError = labels.EmailInvalid;
                    }
                    break;
                case 'tel':
                    if (!validatePhone(valInput)) {
                        validInput = false;
                        validGral = false;
                        textError = labels.PhoneNumber + " " + labels.Invalid;
                    }
                    break;
                case 'number':
                    let min = input.min;
                    if (min !== undefined && min !== null && min !== "") {
                        min = parseFloat(min);
                        if (min > 0) {

                            if (parseFloat(valInput) <= 0) {
                                validInput = false;
                                validGral = false;
                                textError = labels.GreaterThan + " " + min;
                            } else {
                                if (parseFloat(valInput) < min) {
                                    validInput = false;
                                    validGral = false;
                                    textError = labels.GreaterThan + " " + min;
                                }
                            }
                        }


                    }

                    let max = input.max;
                    if (max !== undefined && max !== null && max !== "") {
                        max = parseFloat(max);
                        

                          
                        if (parseFloat(valInput) > max) {
                            validInput = false;
                            validGral = false;
                            textError = labels.LessThan + " " + max;
                        }   
                        


                    }

                    break;
                case 'text':
                    let minlength = input.minlength;
                    let maxlength = input.maxlength;
                    if (minlength !== undefined && minlength !== null && minlength !== "" && maxlength !== undefined && maxlength !== null && maxlength !== "") {
                        if (validateBetween(valInput.length, minlength, maxlength)) {
                            validInput = false;
                            validGral = false;
                            textError = labels.TheLengthMustBeEqualTo + " " + minlength + "- " + maxlength;
                        }
                    } else {

                    }
                    break;
            }
        }

        if (!validInput) {
            $(input).addClass('input-validation-error');
            $(input).parent()
                .find("span[data-valmsg-for]")
                .removeClass("field-validation-valid")
                .addClass("field-validation-error")
                .text(textError);
        } else {
            $(input).removeClass('input-validation-error');
            $(input).parent()
                .find("span[data-valmsg-for]")
                .removeClass("field-validation-error")
                .addClass("field-validation-valid")
                .text("");
        }

    });

    return validGral;

}

function POSCreditPayJoyVM_EmailChnage() {
    let phone = $('#POSCreditPayJoyVM_PhoneNumber').val();

    if (phone === '' || phone == null) { 
        return;
    }

        

    let email = ""; //$('#POSCreditPayJoyVM_Email').val();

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

   
        if (data === 0) {
            hideLoading();
            return;
        }

        if (data) {
            console.log(data)
            $("#CityId").val(data.cityId);
            $("#POSCreditPayJoyVM_Email").val(data.Email);
            $("#POSCreditPayJoyVM_ProspectName").val(data.Name);
            $("#POSCreditPayJoyVM_Street").val(data.Street);
            $("#POSCreditPayJoyVM_Outdoor").val(data.OutdoorNumber);
            $("#POSCreditPayJoyVM_PostalCode").val(data.PostalCode);
            $("#POSCreditPayJoyVM_Colony").val(data.Colony);
            $("#POSCreditPayJoyVM_Cat_CityId").val(data.cityId).change();
            $("#POSCreditPayJoyVM_Cat_StateId").val(data.stateId).change();
            
            $('#Cat_ProspectId').val(data.Id);
            hideLoading();
        }


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();

    });
}

function imeChange() {
    let imei = $('#POSCreditPayJoyVM_IMEI').val();
    let valid = validateImei(imei);

    if (valid === false) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: "Serie no coincide con los productos agregados",
            timer: 2000,
        });
    }
}

function validateImei(imei, fromSwap=false) {

    let series = "";
    if (fromSwap) {
        series = $('#dtPOSItems>tbody>.tr_swapNew :input[data-series]');
    } else {
         series = $('#dtPOSItems>tbody>tr :input[data-series]');
    }

    
    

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

function GetTabuladorDescuentos(Enganche=0) {


    showLoading(labels.processing);

    let BranchOfficeId = $('#BranchOfficeId').val();
    let Cat_CustomerId = $('#Cat_CustomerId').val();
    let trs = $('#dtPOSItems>tbody>tr');
    let items = [];
    $.each(trs, function (i, tr) {
        let WHS_WarehouseLotItemId = $(tr).find('input[data-whswarehouselotitemid]').val();
        let ItemId = $(tr).find('input[data-ItemId]').val();
        let ItemSerie = $(tr).find('input[data-ItemSerie]').val();
        let quantity = $(tr).find('input[data-quantity]').val();

        let Item = {
            WHS_WarehouseLotItemId, ItemId, quantity, ItemSerie
        };

        items.push(Item);

    });

    return new Promise((resolve, reject) => {
        let _token = getToken();
        var request = $.ajax({
            url: urls.GetDiscountTabulator
            , method: 'POST'
            , data: {
                __RequestVerificationToken: _token,
                BranchOfficeId: BranchOfficeId,
                CustomerId: Cat_CustomerId,
                ItemsTOSale: items,
                DownPaymentAmount: Enganche
            }
            , cache: false
        });
        request.done(function (data) {
            resolve(data);
        });
        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
        });
    });
       
 
    
}



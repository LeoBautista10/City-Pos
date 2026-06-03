

var CreditId = null;
'use stric';
$(start);
function start() {

    $("select").on("select2:select", function (evt) {
        var element = evt.params.data.element;
        var $element = $(element);

        $element.detach();
        $(this).append($element);
        //$(this).trigger("change");
    });


   

    $("#btnSave").click(save);
    $('#TypeItems').change(typeItemsChange);
    typeItemsChange();

    let paymentMethodIds = JSON.parse(dataValues.PaymentMethods);
    let specificItemsSale = JSON.parse(dataValues.SpecificItemsSale);
    let TypeItems = JSON.parse(dataValues.typeItems);
    let TypeFiles = JSON.parse(dataValues.TypeFiles);

    let Group = JSON.parse(dataValues.group);
    let SubGroup = JSON.parse(dataValues.subGroup);
    let SubGroupTwo = JSON.parse(dataValues.subGroupTwo);

    
    let SubGroup2 = dataValues.group2;
    let SubGroupTwo2 = dataValues.subGroupTwo2;

  
    $('#Group').val(Group).change();
    $('#SubgroupId').val(SubGroup).change();
    $('#ThirdGroupId').val(SubGroupTwo).change();


   /* $('#Group2').val(Group2).change();*/
    $('#Subgroup2Id').val(SubGroup2).change();
    $('#ThirdGroup2Id').val(SubGroupTwo2).change();

    $('#PayMethods').val(paymentMethodIds).change();
    $('#SpecificItemsSale').val(specificItemsSale).change();
    $('#TypeFiles').val(TypeFiles).change();

    $('#TypeItems').val(TypeItems).change();

    $('#RequireFinancialCompnyData').change(getIdCredito);
    $('#PayMethods').change(payMethodsChange)

    $('#Group').change(getSubGroupsBygroup);
    $('#SubgroupId').change(getThirdGroupBySubGroup);


    $('#Group2').change(getSubGroupsBygroup2);
    $('#Subgroup2Id').change(getThirdGroupBySubGroup2);



    getSubGroupsBygroup();
    getSubGroupsBygroup2();



    $('.ItsAPayment').change(itsAPaymentChnage);
    itsAPaymentChnage();

    $('.InsuranceCheck').change(InsuranceCheckChnage);
    InsuranceCheckChnage();
    getServices();

    $('.IsItSellingTelephoneRecharges').change(IsItSellingTelephoneRechargesChange);
    IsItSellingTelephoneRechargesChange();

    $('.divTransaccionFee').hide('slow');
    $('.TransaccionFee').change(transaccionFeeChange);
    transaccionFeeChange();


    $('.divMaxPaymentPerDay').hide('slow');
    $('.IsMaxPaymentPerDay').change(MaxPaymentPerDayChange);
    MaxPaymentPerDayChange();
    $('input[name="MaxPaymentPerDay"]').on('input keydown', validarMaxPaymentPerDay);

}

function validarMaxPaymentPerDay(e) {
    // Evita escribir signo negativo o notación científica
    if (e.type === 'keydown') {
        if (e.key === '-' || e.key === 'e' || e.key === 'E') {
            e.preventDefault();
            return;
        }
    }

    // Si cambia el valor, fuerza mínimo 1
    if (e.type === 'input') {
        const value = parseInt($(this).val());
        if (!isNaN(value) && value < 1) {
            $(this).val(1);
        }
    }
}

function IsItSellingTelephoneRechargesChange() {
    var externalService = $('input[name="IsItSellingTelephoneRecharges"]:checked').val();

    if (externalService === "True" || externalService === 'true' || externalService === true) {
        $('.divExternalConnection').show('slow');
    } else {
        $('.divExternalConnection').hide('slow');
    }

}

function InsuranceCheckChnage() {
    var ItsAPayment = $('input[name="Insurance"]:checked').val();

    if (ItsAPayment === "True" || ItsAPayment === 'true' || ItsAPayment === true) {
        $('.divService').show('slow');
    } else {
        $('.divService').hide('slow');
    }


}

function itsAPaymentChnage() {
    var ItsAPayment = $('input[name="ItsAPayment"]:checked').val();

    if (ItsAPayment === "True" || ItsAPayment === 'true' || ItsAPayment === true) {
        $('.divMaximumAmountPerPayment').show('slow');
    } else {
        $('.divMaximumAmountPerPayment').hide('slow');
    }


}

function getSubGroupsBygroup() {
    let Group = $('#Group').val();
    $('#SubgroupId').html('');

    if (Group !== null && Group !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetSubGroups,
            method: 'POST',
            data: { GroupId: Group },
            cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.anUnexpectedError,
                    timer: 2000,
                });
            }

            $('#SubgroupId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#SubgroupId').append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            let subGroup = JSON.parse(dataValues.subGroup);

            if (subGroup != null && subGroup != "" && subGroup !== undefined) {
                $('#SubgroupId').val(subGroup).change();

                //getThirdGroupBySubGroup();
            }

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.failConnectServer,
                timer: 2000,
            });
            hideLoading();
        });
    }
}

function getThirdGroupBySubGroup() {

    let valGroupThird = $('#ThirdGroupId').val();

    console.log(valGroupThird);

    let group = $('#SubgroupId').val();
    $('#ThirdGroupId').html('');


    if (group === null || group === '' || group === undefined || group.length === 0)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetThirdGroupBySubGroup,
        method: 'POST',
        cache: false,
        data: { SubGroupId: group }
    });

    request.done(function (data) {
        if (data === 0) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
        }

        $('#ThirdGroupId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#ThirdGroupId').append($('<option>', {
                value: item.Value,
                text: item.Text
            }));



        });





        let subGroupTwo = JSON.parse(dataValues.subGroupTwo);

        //console.log(subGroupTwo)

        //let tempSelected = subGroupTwo.concat(valGroupThird);


        //console.log(tempSelected)
        

        //let result = tempSelected.filter(onlyUnique);



        if (subGroupTwo != null && subGroupTwo != "" && subGroupTwo !== undefined)
            $('#ThirdGroupId').val(subGroupTwo).change();

        hideLoading();

    });

    request.fail(function (jqXHR, textStatus) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
        hideLoading();
    });
}



function getSubGroupsBygroup2() {
    let Group = $('#Group2').val();
    $('#Subgroup2Id').html('');

    if (Group !== null && Group !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetSubGroups,
            method: 'POST',
            data: { GroupId: Group },
            cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.anUnexpectedError,
                    timer: 2000,
                });
            }

            $('#Subgroup2Id').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#Subgroup2Id').append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            let subGroup = JSON.parse(dataValues.subGroup2);

            if (subGroup != null && subGroup != "" && subGroup !== undefined) {
                $('#Subgroup2Id').val(subGroup).change();

                //getThirdGroupBySubGroup();
            }

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.failConnectServer,
                timer: 2000,
            });
            hideLoading();
        });
    }
}

function getThirdGroupBySubGroup2() {

    let group = $('#Subgroup2Id').val();
    $('#ThirdGroup2Id').html('');


    if (group === null || group === '' || group === undefined || group.length === 0)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetThirdGroupBySubGroup,
        method: 'POST',
        cache: false,
        data: { SubGroupId: group }
    });

    request.done(function (data) {
        if (data === 0) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
        }

        $('#ThirdGroup2Id').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#ThirdGroup2Id').append($('<option>', {
                value: item.Value,
                text: item.Text
            }));



        });





        let subGroupTwo = JSON.parse(dataValues.subGroupTwo2);

        //let tempSelected = subGroupTwo.concat(valGroupThird);

        //let result = tempSelected.filter(onlyUnique);



        if (subGroupTwo != null && subGroupTwo != "" && subGroupTwo !== undefined)
            $('#ThirdGroup2Id').val(subGroupTwo).change();

        hideLoading();

    });

    request.fail(function (jqXHR, textStatus) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
        hideLoading();
    });
}

function getAllSelectedOptions() {
    let selectedOptions = [];
    $('#ThirdGroupId option:selected').each(function () {
        selectedOptions.push({
            value: $(this).val(),
            text: $(this).text()
        });
    });
    return selectedOptions;
}

function onlyUnique(value, index, array) {
    return array.indexOf(value) == index;
}

function save() {
    showLoading(labels.processing);
    $('#PayMethods>option').prop('disabled', false);
    $("#btnSave").hide();
    $("#catalogForm").submit();
};

function typeItemsChange() {
    let typeItemId = $('#TypeItems').val();
    if (typeItemId === null || typeItemId === undefined || typeItemId.length === 0)
        return;

    showLoading(labels.processing);
    let _token = getToken();
    $('#SpecificItemsSale').html('');
    var request = $.ajax({
        url: urls.GetItemsByType
                , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            types: typeItemId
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
        $('#SpecificItemsSale').append($('<option>', { value: '', text: labels.select }));
        $.each(data, function (i, item) {
            $('#SpecificItemsSale').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });
        let specificItemsSale = JSON.parse(dataValues.SpecificItemsSale);

        if (specificItemsSale != null && specificItemsSale != "" && specificItemsSale !== undefined)
            $('#SpecificItemsSale').val(specificItemsSale).change(specificItemsSale);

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

function getIdCredito() {

    let financialCompany = $('#RequireFinancialCompnyData').val();
    let currentValues = $('#PayMethods').val();

    if (financialCompany === null || financialCompany === "" || financialCompany === undefined) {
        if (CreditId != null) {

            const index = currentValues.indexOf(CreditId);
            if (index > -1)
                currentValues.splice(index, 1);

            $('#PayMethods').val(currentValues).change();
            CreditId = null;
        }
        return;
    }


    showLoading(labels.processing);
    let _token = getToken();

    var request = $.ajax({
        url: urls.GetIdCredito
                , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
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


        CreditId = data;
        currentValues.push(data);
        $('#PayMethods').val(currentValues).change();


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

function payMethodsChange(e) {
    console.log($(this));
    let currentValue = $(this).val;
}

function getServices() {

    //valor de servicios
    let typeItemId = 4;
    if (typeItemId === null || typeItemId === undefined || typeItemId.length === 0)
        return;

    showLoading(labels.processing);
    let _token = getToken();
    $('#RetailTypeSaleInsurance').html('');
    var request = $.ajax({
        url: urls.GetItemsByType
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            types: typeItemId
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
        $('#RetailTypeSaleInsurance').append($('<option>', { value: '', text: labels.select }));
        $.each(data, function (i, item) {
            $('#RetailTypeSaleInsurance').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });
        let Insurance = JSON.parse(dataValues.insuranceIds);

        if (Insurance != null && Insurance != "" && Insurance !== undefined)
            $('#RetailTypeSaleInsurance').val(Insurance).change();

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

function transaccionFeeChange() {
    var TransaccionFee = $('input[name="TransaccionFee"]:checked').val();

    if (TransaccionFee === "True" || TransaccionFee === 'true' || TransaccionFee === true) {
        $('.divTransaccionFee').show('slow');
    } else {
        $('.divTransaccionFee').hide('slow');
    }
}

function MaxPaymentPerDayChange() {
    var TransaccionFee = $('input[name="IsMaxPaymentPerDay"]:checked').val();

    if (TransaccionFee === "True" || TransaccionFee === 'true' || TransaccionFee === true) {
        $('.divMaxPaymentPerDay').show('slow');
    } else {
        $('.divMaxPaymentPerDay').hide('slow');
    }
}


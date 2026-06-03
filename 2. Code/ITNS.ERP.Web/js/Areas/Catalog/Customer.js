'use strict';
$(start);

function start() {
    $('#CustomerBillTo_Cat_CountryId').change(changeCustomerBillToCountry);
    $('#CustomerBillTo_Cat_StateId').change(changeCustomerBillToState);

    $('#Cat_CountryId').change(changeMCountry);
    $('#Cat_StateId').change(changeMState);

    $('#mCountry').change(changeModCountry);
    $('#mState').change(changeModState);
    $('#MayoreoTrue,#MayoreoFalse').change(changeMayoreo);
    changeMayoreo();
    $('#btnSave').click(save);
    $('#btnCopyAddress').click(copyAddress);
    $('#btnAddAddress').click(openModalAdd);
    $('#btnUpdateShipTo').click(updateShipTo);
    $('#btnAddShipTo').click(AddShipTo);
    $('#Cat_ImmexId').change(ImmexChange);

    changeCustomerBillToCountry();
    changeMCountry();
    changeModCountry();
    getShipto2();
    $('.DivmCodeIMMEX').hide();
    $('.CreditLimit').change(changeLimitCredit);
    changeLimitCredit();

    $('#CreditAvailable').prop('disabled', true);

    $('#CreditUsed').prop('disabled', true);
    $('#CreditLimitValue').prop('disabled', true);
    
}

function changeCustomerBillToCountry() {
    $('#CustomerBillTo_Cat_StateId').html('');
    $('#CustomerBillTo_Cat_CityId').html('');

    var country = $('#CustomerBillTo_Cat_CountryId').val();
    if (country === null || country === '')        
        return;

        showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetStatesForCountry
            , method: 'POST'
            , data: { country: country }
            , cache: false
        });

        request.done(function (data) {
            $('#CustomerBillTo_Cat_StateId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#CustomerBillTo_Cat_StateId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.customerBillToStateId !== "")
                $("#CustomerBillTo_Cat_StateId").val(ids.customerBillToStateId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    
}

function changeCustomerBillToState() {
    $('#CustomerBillTo_Cat_CityId').html('');

    var country = $('#CustomerBillTo_Cat_CountryId').val();
    var state = $('#CustomerBillTo_Cat_StateId').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $('#CustomerBillTo_Cat_CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#CustomerBillTo_Cat_CityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.customerBillToCityId !== 0)
                $('#CustomerBillTo_Cat_CityId').val(ids.customerBillToCityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function changeMCountry() {
    $('#Cat_StateId').html('');
    $('#Cat_CityId').html('');

    var country = $('#Cat_CountryId').val();
    if (country === null || country === '')
        return;

        showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetStatesForCountry
            , method: 'POST'
            , data: { country: country }
            , cache: false
        });

        request.done(function (data) {
            $('#Cat_StateId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#Cat_StateId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.stateId !== "")
                $("#Cat_StateId").val(ids.stateId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    
}
     
function changeMState() {
    $('#Cat_CityId').html('');

    var country = $('#Cat_CountryId').val();
    var state = $('#Cat_StateId').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $('#Cat_CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#Cat_CityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.cityId !== "")
                $('#Cat_CityId').val(ids.cityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function changeModCountry() {
    $('#mState').html('');
    $('#mCity').html('');
    

    var country = $('#mCountry').val();
    if (country === null || country === '' || country === undefined)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetStatesForCountry
        , method: 'POST'
        , data: { country: country }
        , cache: false
    });

    request.done(function (data) {
        $('#mState').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#mState').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (ids.mStateId !== "")
            $("#mState").val(ids.mStateId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function changeMayoreo()
{
    if ($("#MayoreoTrue").is(':checked'))
        $(".Mayoreo").show();  // checked
    else
        $(".Mayoreo").hide();  // unchecked
}

function changeModState() {
    $('#mCity').html('');

    var country = $('#mCountry').val();
    var state = $('#mState').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $('#mCity').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#mCity').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.mCity !== "")
                $('#mCity').val(ids.mCity).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function copyAddress() {
    showLoading(labels.processing);
    ids.customerBillToStateId = $('#Cat_StateId').val();
    ids.customerBillToCityId = $('#Cat_CityId').val();
    $('#CustomerBillTo_Cat_CountryId').val($('#Cat_CountryId').val()).change();

    $('#CustomerBillTo_Street').val($('#Street').val());
    $('#CustomerBillTo_OutdoorNumber').val($('#OutdoorNumber').val());
    $('#CustomerBillTo_InteriorNumber').val($('#InteriorNumber').val());
    $('#CustomerBillTo_ReferenceStreet').val($('#ReferenceStreet').val());
    $('#CustomerBillTo_').val($('#CountryId').val());
    $('#CustomerBillTo_Colony').val($('#Colony').val());
    $('#CustomerBillTo_PostalCode').val($('#PostalCode').val());
    hideLoading();
}

function openModalAdd() {
    cleanModal();

    $('#modalShipTo').appendTo('body').modal('show');
    $('#btnAddShipTo').show();
}

function cleanModal() {
    $('#btnUpdateShipTo').hide();
    $('#btnAddShipTo').hide();

    $('#mId').val(null);
    $('#mName').val(null);
    $('#mCountry').val(null).change();
    $('#mState').val(null).change();
    ids.mStateId = 0;
    $('#mCity').val(null).change();
    ids.Cat_CityId = 0;
    $('#mStreet').val(null);
    $('#mOutdoorNumber').val(null);
    $('#mInteriorNumber').val(null);
    $('#mReferenceStreet').val(null);
    $('#mColony').val(null);
    $('#mPostalCode').val(null);
    $('#mPhones').val(null);
    
}

function getShipTo(id) {

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.getShipTo
        , method: 'POST'
        , data: { shipTo: id }
        , cache: false
    });

    request.done(function (data) {
        if (data !== 0) {
            cleanModal();

            $('#mId').val(data._ShipTo.Id);
            ids.mStateId = data._ShipTo.Cat_StateId;
            ids.mCity = data._ShipTo.Cat_CityId;
            $('#mCountry').val(data._ShipTo.Cat_CountryId).change();
            $('#mName').val(data._ShipTo.Name);
            $('#mStreet').val(data._ShipTo.Street);
            $('#mOutdoorNumber').val(data._ShipTo.OutdoorNumber);
            $('#mInteriorNumber').val(data._ShipTo.InteriorNumber);
            $('#mReferenceStreet').val(data._ShipTo.ReferenceStreet);
            $('#mColony').val(data._ShipTo.Colony);
            $('#mPostalCode').val(data._ShipTo.PostalCode);
            $('#mPhones').val(data._ShipTo.Phones);
            $("#mActive").prop('checked', data._ShipTo.Active);
            
            $('#Cat_ImmexId').val(data._ShipTo.TypeOperationId).change();
            $('#mCodeImmex').val(data._ShipTo.IMMEX);
            $('#mTaxId').val(data._ShipTo.RFC);
            $('#mLegend').val(data._ShipTo.LegendInvoiceId).change();
            $('#PlaceShipto').val(data.PlaceShipto).change();
            $('#modalShipTo').appendTo('body').modal('show');

            $('#btnUpdateShipTo').show();
        }
        else
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function updateShipTo() {


    if (!validateShipTo())
        return;

    showLoading(labels.processing);
    $('#btnUpdateShipTo').hide();

    var model = getCurrentShipTo();

    var request = $.ajax({
        url: urls.updateShipTo
        , method: 'POST'
        , data: { vm: model }
        , cache: false
    });

    request.done(function (data) {
        if (data != 0) {
            if (data == "-1") {
                alertModal(labels.error, ids.ErrorShipTo);
                $("#mActive").prop('checked', true);
                $('#btnUpdateShipTo').show();
            } else {
                getShipto2();
                $('#modalShipTo').appendTo('body').modal('hide');
                Alert(labels.successfullyProcessed, "success");

               
                //setTimeout(function () {
                //    location.reload();
                //}, 3500);
            }


        }

        else {

            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $('#btnUpdateShipTo').show();
        }

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function AddShipTo() {
    if (!validateShipTo())
        return;

    showLoading(labels.processing);
    $('#btnAddShipTo').hide();
    var model = getCurrentShipTo();
    model.Id = -99;

    var request = $.ajax({
        url: urls.addShipTo
        , method: 'POST'
        , data: { vm: model }
        , cache: false
    });

    request.done(function (data) {
        if (data == 0) {
            Alert(labels.error, "error");
            $('#btnAddShipTo').show();
        }
        $('#modalShipTo').appendTo('body').modal('hide');
            Alert(labels.successfullyProcessed, "success");
        getShipto2();
        


            //setTimeout(function () {
            //    location.reload();
            //}, 3500);
        

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
        
    });
}

function deleteShipTo(id) {
    var tbody = $('#dtShipTo tbody');
    var index = tbody.children().length;

    if (index == 2) {
        alertModal(labels.error, ids.direccionrequeridaalmenos1, 'fa fa-times-circle');
        return;
    }

    var request = $.ajax({
        url: urls.deleteShipTo
        , method: 'POST'
        , data: { shipTo: id }
        , cache: false
    });

    request.done(function (data) {
        if (data != 0) {
            alertModal(labels.information, labels.successfullyProcessed, "fa fa-check-circle");

            //setTimeout(function () {
            //    location.reload();
            //}, 3500);
            getShipto2();
        }

        else
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function getCurrentShipTo() {

    return {
        Id: $('#mId').val()
        , Cat_CustomerId: $('#Id').val()
        , Name: $('#mName').val()
        , Cat_CountryId: $('#mCountry').val()
        , Cat_StateId: $('#mState').val()
        , Cat_CityId: $('#mCity').val()
        , Street: $('#mStreet').val()
        , OutdoorNumber: $('#mOutdoorNumber').val()
        , InteriorNumber: $('#mInteriorNumber').val()
        , ReferenceStreet: $('#mReferenceStreet').val()
        , Colony: $('#mColony').val()
        , PostalCode: $('#mPostalCode').val()
        , Phones: $('#mPhones').val()
        , Active: $("#mActive").is(':checked')
        , TypeOperationId: $('#Cat_ImmexId').val()
        , IMMEX: $('#mCodeImmex').val()
        , RFC: $('#mTaxId').val()
        , LegendInvoiceId: $('#mLegend').val()
        , PlaceShipto: $('#PlaceShipto').val()
        
    }
}

function validateShipTo() {
    var name = $('#mName').val();
    if (name == '' || name == null) {
        alertModal(labels.error, ids.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var country = $('#mCountry').val();
    if (country == '' || country == null) {
        alertModal(labels.error, ids.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var state = $('#mState').val();
    if (state == '' || state == null) {
        alertModal(labels.error, ids.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var city = $('#mCity').val();
    if (city == '' || city == null) {
        alertModal(labels.error, ids.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var street = $('#mStreet').val();
    if (street == '' || street == null) {
        alertModal(labels.error, ids.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var outdoorNumber = $('#mOutdoorNumber').val();
    if (outdoorNumber == '' || outdoorNumber == null) {
        alertModal(labels.error, ids.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var colony = $('#mColony').val();
    if (colony == '' || colony == null) {
        alertModal(labels.error, ids.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var postalCode = $('#mPostalCode').val();
    if (postalCode == '' || postalCode == null) {
        alertModal(labels.error, ids.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }



    return true;
}

function save() {
    showLoading(labels.processing);
    $("#btnSave").hide();
    $('.Information :input').prop('disabled', false);
    $("#catalogForm").submit();
}

function getShipto2() {

    var id = $('#Id').val();
    if (id != "" && id != null) {
        var request = $.ajax({
            url: urls.GetAllShipTo
            , method: 'POST'
            , data: { Cat_CustomerId: id }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.error, "error");
                $('#btnAddShipTo').show();
                hideLoading();
                return;
            }
            console.log(data);
            $('#dtShipTo').bootstrapTable('load', data);
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }
}


function ChangeToCheck(value) {
    console.log(value);
    if (value)
        return '<input type="checkbox"  checked/>';
    else
        return '<input type="checkbox" />';
}

function ChangeToEdit(value) {

    return '<div class="btn-group" role="group">' +
        '<a id="btnEdit" class="btn btn-outline-warning btn-xs" onclick = "getShipTo(' + value + ')" role = "button" title = "' + labels.Edit + '">' +
            '<i class="fa fa-edit"></i></a ></div >';
}

function ImmexChange() {
    var Id = $('#Cat_ImmexId').val();

    if (Id != null && Id != '') {
        if (Id == 1 || Id == '1')
            $('.DivmCodeIMMEX').show();
        else
            $('.DivmCodeIMMEX').hide();
    } else
        $('.DivmCodeIMMEX').hide();
}

function changeLimitCredit() {

    var limitCredit = $('input[name="CreditLimit"]:checked').val();

    if (limitCredit === "True") 
        $('.col_LimitCredit').show('slow');
    else
        $('.col_LimitCredit').hide('slow');
    
}


$(document).ready(function () {
    
    function isAlphanumeric(input) {
        var regex = /^[a-z0-9]+$/i;
        return regex.test(input);
    }

   
    $('#Foreign').change(function () {
        if ($(this).is(':checked')) {

            $('#RFC').off('input');

           
        } else {
            $('#RFC').on('input', function () {
                var value = $(this).val();
                if (!isAlphanumeric(value)) {
                    $(this).val(value.replace(/[^a-z0-9]/gi, ''));
                }
            });
        }
    }).change(); 
});

function sanitizeInput(id) {
    const input = $(id);
    let val = parseFloat(input.val());

    if (isNaN(val) || val < 0) {
        input.val(0);
        val = 0;
    }

    return val;
}

function calculateCreditLimit() {
    const insurance = sanitizeInput('#InsuranceCompanyCredit');
    const extra = sanitizeInput('#ExtraCredit');
    const total = insurance + extra;

    $('#CreditLimitValue').val(total.toFixed(2));
}
$(document).ready(function () {
    $('#InsuranceCompanyCredit, #ExtraCredit').on('focus', function () {
        if (this.value === "0" || this.value === "0.00") {
            this.value = "";
        }
    });

    $('#InsuranceCompanyCredit, #ExtraCredit').on('input', function () {
        this.value = this.value.replace(/[^0-9.]/g, '');
        calculateCreditLimit();
    });

    //calculateCreditLimit();
});
'use stric';
$(start);

function start() {
    $('#btnSave').click(save);
    $('.rbtn_CB').click(CustomersBrokerChange);
    CustomersBrokerChange();

    $('#Shipto_CountryId').change(shiptoChangeCountry);
    $('#Shipto_StateId').change(shiptoChangeState);

    shiptoChangeCountry();

    $(".infoReadOnly :input").prop('disabled', true);
    if (labels.Action == "Detail")
        $('#catalogForm :input').prop('disabled', true);
    $('#GroupIds').change(getItemsBygroup);
    getItemsBygroup();

    $('#btncheckAll').click(checkAll);
    $('#btnUncheckAll').click(uncheckAll);
    $('.RelationToSpecificItems').change(changeRelationToSpecificItems);
    changeRelationToSpecificItems();


    $('.Foreigns').change(ForeingChnage);
    ForeingChnage();
    LoadExpenseAccount();

    $('.ReciveFrom').change(changeRecivedForm);
    changeRecivedForm()


    $('#btnReciveFrom').click(openModalAdd);
    $('#mCountry').change(changeModCountry);
    $('#mState').change(changeModState);
    changeModCountry();

    $('#btnAddReciveFrom').click(AddReciveFrom);

    $('#btnUpdateReciveFrom').click(updateShipTo);

}



function save() {
    showLoading(labels.processing);
    $("#btnSave").hide();
    $("#catalogForm").submit();

}

function CustomersBrokerChange() {

    var data = $('input[name="CustomsBroker"]:checked').val();


    if (data == "" || data == null || data == undefined)
        return;

    if (data === "True") {
        $('.Pedimentc').show('slow');
        $('#shiptoAddres').show('slow');

    }

    else {
        $('.Pedimentc').hide('slow');
        $('#shiptoAddres').hide('slow');
    }

}

function shiptoChangeCountry() {
    $('#Shipto_StateId').html('');
    $('#Shipto_Cat_CityId').html('');

    var country = $('#Shipto_CountryId').val();
    if (country !== null && country !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetStatesForCountry
            , method: 'POST'
            , data: { country: country }
            , cache: false
        });

        request.done(function (data) {
            $('#Shipto_StateId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#Shipto_StateId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.Shipto_StateId != 0)
                $("#Shipto_StateId").val(ids.Shipto_StateId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }


}

function shiptoChangeState() {
    $('#Shipto_Cat_CityId').html('');

    var country = $('#CountryId').val();
    var state = $('#Shipto_StateId').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $('#Shipto_Cat_CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#Shipto_Cat_CityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.Shipto_Cat_CityId != 0)
                $('#Shipto_Cat_CityId').val(ids.Shipto_Cat_CityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function getItemsBygroup() {//change group

    var rSpecificItems = $('input[name="RelationToSpecificItems"]:checked').val();
    if (rSpecificItems === false || rSpecificItems === 'False' || rSpecificItems === 'false')
        return;

    $('#body_checks').empty();
    var groupId = $('#GroupIds').val();
    if (groupId == null || groupId == undefined || groupId == "") {
        return;
    }

    var ProviderId = $('#Id').val();
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetItemsBygroup
        , method: 'POST'
        , data: { ProviderId: ProviderId, Groups: groupId }
        , cache: false
    });

    request.done(function (data) {
        console.log(data);
        $('#body_checks').append(data);

        

        //body_checks
        
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function checkAll() {
    $(".itemCbx").attr('checked', true);
}

function uncheckAll() {
    $(".itemCbx").attr('checked', false);
}

function changeRelationToSpecificItems() {

    var rSpecificItems = $('input[name="RelationToSpecificItems"]:checked').val();
    if (rSpecificItems === true || rSpecificItems === 'True' || rSpecificItems === 'true') {
        getItemsBygroup();
        $('.InputsRelationToSpecificItems').show();//.show("slow");
    } else {
        $('.InputsRelationToSpecificItems').hide("slow");
    }
    
}


function changeRecivedForm() {

    var rSpecificItems = $('input[name="ReciveFrom"]:checked').val();
    if (rSpecificItems === true || rSpecificItems === 'True' || rSpecificItems === 'true') {
    
        $('.InputsRecivedFrom').show();//.show("slow");
    } else {
        $('.InputsRecivedFrom').hide("slow");
    }

}






function isAlphanumeric(input) {
    var regex = /^[a-z0-9]+$/i;
    return regex.test(input);
}

function ForeingChnage() {
    var ItsAPayment = $('input[name="Foreign"]:checked').val();

    if (ItsAPayment === "True" || ItsAPayment === 'true' || ItsAPayment === true) {
        $('#RFC').off('input');
    } else {
        $('#RFC').on('input', function () {
            var value = $(this).val();
            if (!isAlphanumeric(value)) {
                $(this).val(value.replace(/[^a-z0-9]/gi, ''));
            }
        });
    }
}

function ButtonSelectD(value, row) {
    return '<button type="button" onclick="DeleteD(' + row.Cat_AccountId_FK + ')" class="btn btn-outline-danger btn-xs" >  Eliminar  </button >';
}

function DeleteD(Id) {
    $("#dtExpenseAccount").bootstrapTable('removeByUniqueId', Id);
    SetJsonD();
}


$('#btnSaveExpenseAccount').click(function (e) {
    var length = $("#dtExpenseAccount").bootstrapTable('getData').length;
    var index = length + 1;

    var row = {
        Id: 0,
        Account: $("#Cat_Account_ExpenseId option:selected").text(),
        Cat_AccountId_FK: $('#Cat_Account_ExpenseId').val()
    };

    if ($('#Cat_Account_ExpenseId').val() != '') { 
        if (ExistAccount($('#Cat_Account_ExpenseId').val())) {
            $("#dtExpenseAccount").bootstrapTable('insertRow', {
                index: index,
                row: row
            }); 
            SetJsonD();
        }
    }
});


function ExistAccount(ItemId) {
    var valid = true; 
    var data = $('#dtExpenseAccount').bootstrapTable('getData');
    $.each(data, function (i, e) { 

        var _ItemId = e.Cat_AccountId_FK;
        if (ItemId === _ItemId) {
            valid = false;
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "La cuenta ya existe en la lista",
                timer: 2000,
            });
            return valid;
        }
    });

    return valid;
}

function SetJsonD() {
    var data = $('#dtExpenseAccount').bootstrapTable('getData');
    $('#JsonExpenseAccount').val("");
    if (data != null && data != "") {
        $('#JsonExpenseAccount').val(JSON.stringify(data));
    }
}

function LoadExpenseAccount() {

    var model = {
        Id: $('#Id').val()
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDataExpenseAccount
        , method: 'POST'
        , data: model
        , cache: false
    });

    request.done(function (data) {

        $("#dtExpenseAccount").bootstrapTable('load', data);
        SetJsonD();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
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
function openModalAdd() {
    cleanModal();
    $('#modalReciveFrom').appendTo('body').modal('show');
    $('#btnAddReciveFrom').show();
}

function AddReciveFrom() {
    if (!validateReciveFrom())
        return;

    showLoading(labels.processing);
    $('#btnAddReciveFrom').hide();
    var model = getCurrentReciveFrom();
    model.Id = -99;

    var request = $.ajax({
        url: urls.AddReciveFrom
        , method: 'POST'
        , data: { vm: model }
        , cache: false
    });

    request.done(function (data) {
        if (data == 0) {
            Alert(labels.error, "error");
            $('#btnAddReciveFrom').show();
        }
        $('#modalReciveFrom').appendTo('body').modal('hide');
        Alert(labels.successfullyProcessed, "success");
        getReciveFrom();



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
function getCurrentReciveFrom() {

    return {
        Id: $('#mId').val()
        , Cat_ProviderId: $('#Id').val()
        , Cat_CountryId: $('#mCountry').val()
        , Cat_StateId: $('#mState').val()
        , Cat_CityId: $('#mCity').val()
        , Street: $('#mStreet').val()
        , OutdoorNumber: $('#mOutdoorNumber').val()
        , InteriorNumber: $('#mInteriorNumber').val()
        , ReferenceStreet: $('#mReferenceStreet').val()
        , Colony: $('#mColony').val()
        , PostalCode: $('#mPostalCode').val()

        , Active: $("#mActive").is(':checked')




    }
}

function getReciveFrom() {

    var id = $('#Id').val();
    if (id != "" && id != null) {
        var request = $.ajax({
            url: urls.GetReciveFrom
            , method: 'POST'
            , data: { Cat_ProviderId: id }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.error, "error");
                $('#btnAddReciveFrom').show();
                hideLoading();
                return;
            }
            console.log(data);
            $('#dtReciveFrom').bootstrapTable('load', data);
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
        '<a id="btnEdit" class="btn btn-outline-warning btn-xs" onclick = "getReciveFromEdit(' + value + ')" role = "button" title = "' + labels.Edit + '">' +
        '<i class="fa fa-edit"></i></a ></div >';
}


function getReciveFromEdit(id) {

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.getReciveFromEdit
        , method: 'POST'
        , data: { Id: id }
        , cache: false
    });

    request.done(function (data) {
        if (data !== 0) {
            cleanModal();

            $('#mId').val(data.Id);
            ids.mStateId = data.Cat_StateId;
            ids.mCity = data.Cat_CityId;
            $('#mCountry').val(data.Cat_CountryId).change();
            $('#mStreet').val(data.Street);
            $('#mOutdoorNumber').val(data.OutdoorNumber);
            $('#mInteriorNumber').val(data.InteriorNumber);
            $('#mReferenceStreet').val(data.ReferenceStreet);
            $('#mColony').val(data.Colony);
            $('#mPostalCode').val(data.PostalCode);
            $("#mActive").prop('checked', data.Active);


            $('#modalReciveFrom').appendTo('body').modal('show');

            $('#btnUpdateReciveFrom').show();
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

function cleanModal() {
    $('#btnUpdateReciveFrom').hide();
    $('#btnAddShipTo').hide();

    $('#mId').val(null);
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

function validateReciveFrom() {


    var country = $('#mCountry').val();
    if (country == '' || country == null) {
        alertModal(labels.error, labels.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var state = $('#mState').val();
    if (state == '' || state == null) {
        alertModal(labels.error, labels.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var city = $('#mCity').val();
    if (city == '' || city == null) {
        alertModal(labels.error, labels.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var street = $('#mStreet').val();
    if (street == '' || street == null) {
        alertModal(labels.error, labels.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var outdoorNumber = $('#mOutdoorNumber').val();
    if (outdoorNumber == '' || outdoorNumber == null) {
        alertModal(labels.error, labels.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var colony = $('#mColony').val();
    if (colony == '' || colony == null) {
        alertModal(labels.error, labels.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }

    var postalCode = $('#mPostalCode').val();
    if (postalCode == '' || postalCode == null) {
        alertModal(labels.error, labels.AteriscosRequeridos, 'fa fa-times-circle');
        return false;
    }



    return true;
}


function updateShipTo() {


    if (!validateReciveFrom())
        return;

    showLoading(labels.processing);
    $('#btnUpdateReciveFrom').hide();

    var model = getCurrentReciveFrom();

    var request = $.ajax({
        url: urls.UpdateReciveFrom
        , method: 'POST'
        , data: { vm: model }
        , cache: false
    });

    request.done(function (data) {
        if (data != 0) {
            if (data == "-1") {
                alertModal(labels.error, ids.ErrorShipTo);
                $("#mActive").prop('checked', true);
                $('#btnUpdateReciveFrom').show();
            } else {
                getReciveFrom();
                $('#modalReciveFrom').appendTo('body').modal('hide');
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


///////////////////////////////////////
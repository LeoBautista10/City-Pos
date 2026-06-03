'use strict';
$(start);

function start() {
    $('#btnSave, #btn-upload').click(save);
    $('#btnSave').click(save);
    $('#btncheckAll').click(checkAll);
    $('#btnUncheckAll').click(uncheckAll);
    $('#CountryId').change(changeCountry);
    $('#StateId').change(changeState);


    $('#PlazaCountryId').change(BranchchangeCountry);
    $('#PlazaStateId').change(BranchchangeState);
    $('#PlazaCityId').change(BranchchangeCity);

    $('#TypeProductIds').val(dataValues.TypeProduct).change();
    $('#TypeProductIds').change(changeTypeProduct);
    $('#WarehouseRolesInCharge').val(dataValues.RolesInCharge).change();

    if (dataValues.Action === "Create")
        $('#CollapseAddress').collapse('show');

    changeCountry();
    BranchchangeCountry();
}

function save() {
    showLoading(labels.processing);
    //$('#WarehouseId').prop('disabled', false);
    $("#btnSave").hide();
    $("#warehouseForm").submit();
}

function checkAll() {
    $(".articles").attr('checked', true);
}

function uncheckAll() {
    $(".articles").attr('checked', false);
}

function changeTypeProduct() {
    $('#divArticles').html('');

    var model = {
        WarehouseId: dataValues.WarehouseId
        ,TypeProductIds: $('#TypeProductIds').val()
    };

    if (model.TypeProductIds.length > 0) {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetArticles
            ,method: 'POST'
            ,data: model
            ,cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#divArticles').html(data);

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}


//************  Address ************
function changeCountry() {
    $('#StateId').html('');
    $('#CityId').html('');

    var model = {
        CountryId: $('#CountryId').val()
    };

    if (model.CountryId !== null && model.CountryId !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetStateForCountry
            ,method: 'POST'
            ,data: model
            ,cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#StateId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#StateId').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));
            });

            if (dataValues.StateId !== '0')
                $("#StateId").val(dataValues.StateId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function changeState() {
    $('#CityId').html('');

    var model = {
        StateId: $('#StateId').val()
    };

    if (model.StateId !== null && model.StateId !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetCityForState
            ,method: 'POST'
            ,data: model
            ,cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#CityId').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));
            });

            if (dataValues.CityId !== '0')
                $("#CityId").val(dataValues.CityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}


$('#UploadTemplate').change(function (e) {
    var fileExtension = ['xlsx'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
        return false;
    } else {
        var file = this.files[0]
        if (file) {
            $("#FileNameExcel").val(file.name);
        }
    }
});


//************  Branch ************
function BranchchangeCountry() {
    $('#PlazaStateId').html('');
    $('#PlazaCityId').html('');

    var model = {
        CountryId: $('#PlazaCountryId').val()
    };

    if (model.CountryId !== null && model.CountryId !== '' && model.CountryId !== undefined) {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetStateForCountry
            , method: 'POST'
            , data: model
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#PlazaStateId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#PlazaStateId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (dataValues.PStateId !== '0')
                $("#PlazaStateId").val(dataValues.PStateId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function BranchchangeState() {
    $('#PlazaCityId').html('');

    var model = {
        StateId: $('#PlazaStateId').val()
    };

    if (model.StateId !== null && model.StateId !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetCityForState
            , method: 'POST'
            , data: model
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#PlazaCityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#PlazaCityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (dataValues.PCityId !== '0')
                $("#PlazaCityId").val(dataValues.PCityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}
 
function BranchchangeCity() {
    $('#PlazaId').html('');

    var model = {
         CityId: $('#PlazaCityId').val()
    };

    if (model.CityId !== null && model.CityId !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetPlazaForCity
            , method: 'POST'
            , data: model
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#PlazaId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#PlazaId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (dataValues.PlazaId !== '0')
                $("#PlazaId").val(dataValues.PlazaId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}
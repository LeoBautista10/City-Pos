'use strict';
$(start);

function start() {
    $('#btnSave').click(save);
    $('#btnOpenModal').click(openModal);
    $('#btnModalAddCompanyStructure').click(addStructure);
    $('.AutogenerateFolio_Customer').click(changeFolioCutormer);
    $('.AutogenerateFolio_Provider').click(changeFolioProvider);
    $('.SystemAlteration_AutogenerateFolio_Banks').click(changeFolioBank);

    $('#CountryId').change(changeCountry);
    $('#StateId').change(changeState);
    $('#Default_PT_WHS_CountryId').change(changeCountry_PT);
    $('#Default_PT_WHS_StateId').change(changeState_PT);
    $('#Default_MP_WHS_CountryId').change(changeCountry_MP);
    $('#Default_MP_WHS_StateId').change(changeState_MP);
    $('#AuthorizationRange_End1').change(changeEnd1);
    $('#AuthorizationRange_End2').change(changeEnd2);
    $('#AuthorizationRange_End3').change(changeEnd3);
    $('#Default_Account_Size_Position_1').change(changeAccountSize1);
    $('#Default_Account_Size_Position_2').change(changeAccountSize2);
    $('#Default_Account_Size_Position_3').change(changeAccountSize3);
    $('#Default_Account_Size_Position_4').change(changeAccountSize4);
    $('#Default_Segments').change(changeSegments);
    
    $('input[name="SystemAlteration.AutogenerateSeries"]').change(changeAutogenerateSeries);
    $('#AutogenerateFolio_ProviderV').hide();
    $('#AutogenerateFolio_CustomerV').hide();
    $('#AutogenerateFolio_BankV').hide();
    $('#AutogenerateFolio_ArticleV').hide();

    $('input[name="SystemAlteration.AutogenerateFolio_Article"]').change(changeFolioArticle);
    

    $('.PurchaseOrderExternal').change(changePurchaseOrderExternal);
    changePurchaseOrderExternal();
    $('.CostFinancing').change(changeCostFinancing);
    changeCostFinancing();
    $('.MarineInsurance').change(changeMarineInsurance);
    changeMarineInsurance();
    $('.CreditInsurance').change(changeCreditInsure);
    changeCreditInsure();
    $('.ProfitSplitAdjustment').change(changeProfitSplitAdjustment);
    changeProfitSplitAdjustment();


    $('.ChangePasswordsEveryCertainTime').change(changeChangePasswordsEveryCertainTime);
    changeChangePasswordsEveryCertainTime();


    changeFolioCutormer();
    changeFolioProvider();
    changeFolioBank();
    changeAutogenerateSeries();
    changeFolioArticle();

    changeAccountSize1();
    changeAccountSize2();
    changeAccountSize3();
    changeAccountSize4();
    changeSegments();

    if (dataValues.Action !== "Create")
        $('.onlyOnCreate :input').prop('disabled', true);

    changeCountry();
    changeCountry_PT();
    changeCountry_MP();
     
    let MTGroupId = JSON.parse(dataValues.MTGroupIds);
    $('#POS_MTGroupId').val(MTGroupId).change();
    $(".InventoryExitByManualInvoice").change(changeInventoryExitByManualInvoice);
    changeInventoryExitByManualInvoice();


    let IndexPOStatuaId = JSON.parse(dataValues.IndexPOStatuaId);
    $('#SystemAlteration_ListIndexPO_StatusId').val(IndexPOStatuaId).change();
    let IndexSAStatuaId = JSON.parse(dataValues.IndexSAStatuaId);
    $('#SystemAlteration_ListIndexSA_StatusId').val(IndexSAStatuaId).change();
}

function save() {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('.onlyOnCreate :input').prop('disabled', false);
    $('#companyForm').submit();
}

function openModal() {
    clean();
    $('#CompanyStructureModal').appendTo('body').modal('show');
}

function clean() {
    $('#modalLocation').val(null).change();
    $('#modalDepartment').val(null).change();
    $('#modalUser').val(null).change();

    cleanSpan();
}

function cleanSpan() {
    $('#spanExist').hide();
    $('#spanModalLocation').hide();
    $('#spanModalDepartment').hide();
    $('#spanModalUser').hide();
}

function addStructure() {
    cleanSpan();

    var LocationId = $('#modalLocation').val();
    var Location = $('#modalLocation option:selected').text();
    var DepartmentId = $('#modalDepartment').val();
    var Department = $('#modalDepartment option:selected').text();
    var UserId = $('#modalUser').val();

    if (!validationAddStructure(LocationId, DepartmentId, UserId))
        return;

    showLoading(labels.processing);

    var tbody = $('#dtCompanyStructure tbody');
    var index = tbody.children().length;
    var html = htmlToAdd(index, LocationId, Location, DepartmentId, Department, UserId);

    $(html).appendTo(tbody);

    $('.btnDeleteCompanyStructure').click(deleteCompanyStructure);
    fillComboBox(index, UserId);

    $('#CompanyStructureModal').modal('hide');
    clean();
    setTimeout(function () {
        $('#CompanyStructureModal').appendTo('body').modal('show');
    }, 500);

    hideLoading();
}

function validationAddStructure(LocationId, DepartmentId, UserId) {
    var valid = true;

    if (LocationId === null || LocationId === '') {
        valid = false;
        $('#spanModalLocation').show();
    }

    if (DepartmentId === null || DepartmentId === '') {
        valid = false;
        $('#spanModalDepartment').show();
    }

    if (!ExistStructure(LocationId, DepartmentId)) {
        valid = false;
        $('#spanExist').show();
    }

    if (UserId === null || UserId === '') {
        valid = false;
        $('#spanModalUser').show();
    }

    return valid;
}

function ExistStructure(LocationId, DepartmentId) {
    var valid = true;
    var tr = $('#dtCompanyStructure tbody tr');

    $.each(tr, function (i, e) {
        var _LocationId = $(e).find('input[data-LocationId]').val();
        var _DepartmentId = $(e).find('input[data-DepartmentId]').val();

        if (LocationId === _LocationId && DepartmentId === _DepartmentId) {
            valid = false;
            return false;
        }
            
    });

    return valid;
}

function htmlToAdd(index, LocationId, Location, DepartmentId, Department) {
    var html = '<tr><input type="hidden" name="Item[' + index + '].CompanyStructureId" value="0" />';
    html += '<td><input type="hidden" name="Item[' + index + '].LocationId" value="' + LocationId + '" data-LocationId="" />';
    html += '<input type="hidden" name="Item[' + index + '].Location" value="' + Location + '" />';
    html += Location + '</td>';
    html += '<td><input type="hidden" name="Item[' + index + '].DepartmentId" value="' + DepartmentId + '" data-DepartmentId="" />';
    html += '<input type="hidden" name="Item[' + index + '].Department" value="' + Department + '" />';
    html += Department + '</td>';
    html += '<td><select name="Item[' + index + '].UserId" class = "form-control comboBox"></select>';
    html += '</td>';
    html += '<td  class="text-center"><input type="checkbox" checked name="Item[' + index + '].Active" value="true" />';
    html += '<td>';
    html += '<a href="#" class="btn btn-outline-danger btn-xs btnDeleteCompanyStructure">';
    html += '<i class="far fa-trash-alt"></i></a>';
    html += '</td>';
    html += '</tr>';

    return html;
}

function fillComboBox(index, UserId) {
    var name = 'Item[' + index + '].UserId';
    var comboBox = $(document.getElementsByName(name));

    $.each(dataValues.Users, function (i, item) {
        comboBox.append($('<option>', {
            value: item.Value
            ,text: item.Text
        }));
    });

    comboBox.val(UserId).change();
    comboBox.select2();
}

function updateIndexTableCompanyStructure() {
    var index = 0;
    var tbody = $("#dtCompanyStructure tbody tr");

    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
        index++;
    });
}

function deleteCompanyStructure(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();

    updateIndexTableCompanyStructure();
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

//--- PT
function changeCountry_PT() {
    $('#Default_PT_WHS_StateId').html('');
    $('#Default_PT_WHS_CityId').html('');

    var model = {
        CountryId: $('#Default_PT_WHS_CountryId').val()
    };

    if (model.CountryId !== null && model.CountryId !== '' && model.CountryId !== undefined) {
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

            $('#Default_PT_WHS_StateId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#Default_PT_WHS_StateId').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));
            });

            if (dataValues.PT_StateId !== '0')
                $("#Default_PT_WHS_StateId").val(dataValues.PT_StateId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function changeState_PT() {
    $('#Default_PT_WHS_CityId').html('');

    var model = {
        StateId: $('#Default_PT_WHS_StateId').val()
    };

    if (model.StateId !== null && model.StateId !== '' && model.StateId !== undefined) {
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

            $('#Default_PT_WHS_CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#Default_PT_WHS_CityId').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));
            });

            if (dataValues.MP_CityId !== '0')
                $("#Default_PT_WHS_CityId").val(dataValues.PT_CityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

//--- MP
function changeCountry_MP() {
    $('#Default_MP_WHS_StateId').html('');
    $('#Default_MP_WHS_CityId').html('');

    var model = {
        CountryId: $('#Default_MP_WHS_CountryId').val()
    };

    if (model.CountryId !== null && model.CountryId !== '' && model.CountryId !== undefined) {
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

            $('#Default_MP_WHS_StateId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#Default_MP_WHS_StateId').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));
            });

            if (dataValues.MP_StateId !== '0')
                $("#Default_MP_WHS_StateId").val(dataValues.MP_StateId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function changeState_MP() {
    $('#Default_MP_WHS_CityId').html('');

    var model = {
        StateId: $('#Default_MP_WHS_StateId').val()
    };

    if (model.StateId !== null && model.StateId !== '' && model.StateId !== undefined) {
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

            $('#Default_MP_WHS_CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#Default_MP_WHS_CityId').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));
            });

            if (dataValues.MP_CityId !== '0')
                $("#Default_MP_WHS_CityId").val(dataValues.MP_CityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}


//************  AuthorizationRange ************
function changeEnd1() {
    var End1 = parseInt($('#AuthorizationRange_End1').val());
    if (isNaN(End1)) {
        End1 = 1;
        $('#AuthorizationRange_End1').val(1);
    }
        

    if (End1 <= 0) {
        $('#AuthorizationRange_End1').val(1);

        $('#AuthorizationRange_Start2').val(2);
        $('#AuthorizationRange_End2').val(3);

        $('#AuthorizationRange_Start3').val(4);
        $('#AuthorizationRange_End3').val(5);

    }
    else {
        var Start2 = End1 + 1;
        $('#AuthorizationRange_Start2').val(Start2);
        
        $('#AuthorizationRange_End2').val(Start2 + 1);

        $('#AuthorizationRange_Start3').val(Start2 + 2);
        $('#AuthorizationRange_End3').val(Start2 + 3);
    }
}

function changeEnd2() {
    var End2 = parseInt($('#AuthorizationRange_End2').val());
    var Start2 = parseInt($('#AuthorizationRange_Start2').val());
    if (isNaN(End2)) {
        End2 = Start2;
        $('#AuthorizationRange_End2').val(Start2);
    }
        

    if (End2 <= Start2) {
        var NewEnd2 = Start2 + 1;
        $('#AuthorizationRange_End2').val(NewEnd2);
    }
    else {
        var Start3 = End2 + 1;
        $('#AuthorizationRange_Start3').val(Start3);
        $('#AuthorizationRange_End3').val(Start3 + 1);
    }
}

function changeEnd3() {
    var End3 = parseInt($('#AuthorizationRange_End3').val());
    var Start3 = parseInt($('#AuthorizationRange_Start3').val());

    if (End3 < Start3) {
        var NewEnd3 = Start3 + 1;
        $('#AuthorizationRange_End3').val(NewEnd3);
    }
}


//************  Defaults  ************
function changeFolioCutormer() {
    var status = $('input[name="SystemAlteration.AutogenerateFolio_Customer"]:checked').val();
    if (status === true || status === 'True' || status === 'true')
        $('#AutogenerateFolio_CustomerV').show('slow');
    else
        $('#AutogenerateFolio_CustomerV').hide('slow');
}

function changeFolioProvider() {
    var status = $('input[name="SystemAlteration.AutogenerateFolio_Provider"]:checked').val();

    if (status === true || status === 'True' || status === 'true')
        $('#AutogenerateFolio_ProviderV').show('slow');
    else
        $('#AutogenerateFolio_ProviderV').hide('slow');
}

function changeAutogenerateSeries() {
    var status = $('input[name="SystemAlteration.AutogenerateSeries"]:checked').val();
    if (status === true || status === 'True' || status === 'true')
        $('#div_StartAutogenerateSeries').show();
    else
        $('#div_StartAutogenerateSeries').hide();
}

function changeFolioBank() {
    var status = $('input[name="SystemAlteration.AutogenerateFolio_Banks"]:checked').val();

    if (status === true || status === 'True' || status === 'true')
        $('#AutogenerateFolio_BankV').show('slow');
    else
        $('#AutogenerateFolio_BankV').hide('slow');
}


function changeFolioArticle() {
    var status = $('input[name="SystemAlteration.AutogenerateFolio_Article"]:checked').val();

    if (status === true || status === 'True' || status === 'true')
        $('#AutogenerateFolio_ArticleV').show('slow');
    else
        $('#AutogenerateFolio_ArticleV').hide('slow');
}

function changeAccountSize1() {
    var $size = $('#Default_Account_Size_Position_1');
    if ($size.val() !== null && $size.val() !== ''
        && $size.val() !== '0' && $size.val() !== 0
        && !isNaN($size.val())
    ) {
        var intSize = parseInt($size.val());
        if (intSize > 5) {
            $size.val(0);
            $('#Default_Account_Position_1').val('');
            $('#Default_Account_Position_1').prop('readonly', true);
        }
        else {
            $('#Default_Account_Position_1').prop('readonly', false);
            $('#Default_Account_Position_1').prop('maxlength', intSize);
        }
    }
    else {
        $size.val(0);
        $('#Default_Account_Position_1').val('');
        $('#Default_Account_Position_1').prop('readonly', true);
    }
}

function changeAccountSize2() {
    var $size = $('#Default_Account_Size_Position_2');
    if ($size.val() !== null && $size.val() !== ''
        && $size.val() !== '0' && $size.val() !== 0
        && !isNaN($size.val())
    ) {
        var intSize = parseInt($size.val());
        if (intSize > 5) {
            $size.val(0);
            $('#Default_Account_Position_2').val('');
            $('#Default_Account_Position_2').prop('readonly', true);
        }
        else {
            $('#Default_Account_Position_2').prop('readonly', false);
            $('#Default_Account_Position_2').prop('maxlength', intSize);
        }
    }
    else {
        $size.val(0);
        $('#Default_Account_Position_2').val('');
        $('#Default_Account_Position_2').prop('readonly', true);
    }
}

function changeAccountSize3() {
    var $size = $('#Default_Account_Size_Position_3');
    if ($size.val() !== null && $size.val() !== ''
        && $size.val() !== '0' && $size.val() !== 0
        && !isNaN($size.val())
    ) {
        var intSize = parseInt($size.val());
        if (intSize > 5) {
            $size.val(0);
            $('#Default_Account_Position_3').val('');
            $('#Default_Account_Position_3').prop('readonly', true);
        }
        else {
            $('#Default_Account_Position_3').prop('readonly', false);
            $('#Default_Account_Position_3').prop('maxlength', intSize);
        }
    }
    else {
        $size.val(0);
        $('#Default_Account_Position_3').val('');
        $('#Default_Account_Position_3').prop('readonly', true);
    }
}

function changeAccountSize4() {
    var $size = $('#Default_Account_Size_Position_4');
    if ($size.val() !== null && $size.val() !== ''
        && $size.val() !== '0' && $size.val() !== 0
        && !isNaN($size.val())
    ) {
        var intSize = parseInt($size.val());
        if (intSize > 5) {
            $size.val(0);
            $('#Default_Account_Position_4').val('');
            $('#Default_Account_Position_4').prop('readonly', true);
        }
        else {
            $('#Default_Account_Position_4').prop('readonly', false);
            $('#Default_Account_Position_4').prop('maxlength', intSize);
        }
    }
    else {
        $size.val(0);
        $('#Default_Account_Position_4').val('');
        $('#Default_Account_Position_4').prop('readonly', true);
    }
}

function changeSegments() {
    var Segments = $('#Default_Segments').val();

    switch (Segments) {
        case '1':
            $('.position2').hide();
            $('.position3').hide();
            $('.position4').hide();

            $('#Default_Account_Size_Position_2').val(0);
            $('#Default_Account_Position_2').val('');
            $('#Default_Account_Position_2').prop('readonly', true);

            $('#Default_Account_Size_Position_3').val(0);
            $('#Default_Account_Position_3').val('');
            $('#Default_Account_Position_3').prop('readonly', true);

            $('#Default_Account_Size_Position_4').val(0);
            $('#Default_Account_Position_4').val('');
            $('#Default_Account_Position_4').prop('readonly', true);
            break;
        case '2':
            $('.position2').show();

            $('.position3').hide();
            $('.position4').hide();

            $('#Default_Account_Size_Position_3').val(0);
            $('#Default_Account_Position_3').val('');
            $('#Default_Account_Position_3').prop('readonly', true);

            $('#Default_Account_Size_Position_4').val(0);
            $('#Default_Account_Position_4').val('');
            $('#Default_Account_Position_4').prop('readonly', true);
            break;
        case '3':
            $('.position2').show();
            $('.position3').show();
            
            $('.position4').hide();

            $('#Default_Account_Size_Position_4').val(0);
            $('#Default_Account_Position_4').val('');
            $('#Default_Account_Position_4').prop('readonly', true);
            break;
        case '4':
            $('.position2').show();
            $('.position3').show();
            $('.position4').show();
            break;
    }
}

//****************System alteration
function changePurchaseOrderExternal() {

    var status = $('input[name="SystemAlteration.PurchaseOrderExternal"]:checked').val();

    if (status === "True") {
        $('#PurchaseOrderExternal_Path').show('slow');
        $('#Col_PrefixINCPO').show('slow');
    }
    else {
        $('#PurchaseOrderExternal_Path').hide('slow');
        $('#Col_PrefixINCPO').hide('slow');
    }

    
}

function changeCostFinancing() {

    var status = $('input[name="SystemAlteration.CostFinancing"]:checked').val();

    if (status === "True")
        $('#CostFinancing_Path').show('slow');
    else
        $('#CostFinancing_Path').hide('slow');


}

function changeMarineInsurance() {

    var status = $('input[name="SystemAlteration.MarineInsurance"]:checked').val();

    if (status == "True")
        $('#MarineInsurance_Path').show('slow');
    else
        $('#MarineInsurance_Path').hide('slow');


}

function changeCreditInsure() {
    var status = $('input[name="SystemAlteration.CreditInsurance"]:checked').val();

    if (status == "True")
        $('#CreditInsurance_col').show('slow');
    else
        $('#CreditInsurance_col').hide('slow');
} 


function changeProfitSplitAdjustment() {
    var status = $('input[name="SystemAlteration.ProfitSplitAdjustment"]:checked').val();

    if (status == "True")
        $('#ProfitSplitAdjustment_col').show('slow');
    else
        $('#ProfitSplitAdjustment_col').hide('slow');
}

function changeChangePasswordsEveryCertainTime() {
    var status = $('input[name="SystemAlteration.ChangePasswordsFromTimeToTime"]:checked').val();

    if (status == "True")
        $('#NumberOfDaysToChangePassword_col').show('slow');
    else
        $('#NumberOfDaysToChangePassword_col').hide('slow');
}

$("#btnAddExtraField").click(function () {
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.AddExtraField
        , method: 'POST'
        , cache: false
        , data: { Id: $("#Id").val() }
    });

    request.done(function (data) {
        $("#TabNumber").val(2);
        var url = new URL(window.location.href);
        url.searchParams.set('TabNumber', '2');
        window.location.href = url.href; 
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
});

function changeInventoryExitByManualInvoice() {


    var status = $('input[name="SystemAlteration.InventoryExitByManualInvoice"]:checked').val();

    if (status == "True")
        $('.div_BankInventoryExitInvoiceM').show('slow');
    else
        $('.div_BankInventoryExitInvoiceM').hide('slow');

    
}
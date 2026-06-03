'use strict';
$(start);

function start() {

    //$('.cSorianaId').hide();

    if (dataValues.Action == 'EditB') {
        LoadDevice();
        //LoadFinances();
    }

    $('#Cre_ConvenioId').change(changeSocio);
    changeSocio();
    $('#FinancialId').change(getFInancilaKeys);


    $('#SecondFiscalAddress').change(toggleFiscalAddress);
    toggleFiscalAddress();
    $('#SalesWithin_Soriana').change(toggleInsideSoriana);
    toggleInsideSoriana();
}

function changeSocio() {

    $('#Cre_SocioId').html('');

    var model = {
        ConvenioId: $('#Cre_ConvenioId').val()
    };

    if (model.ConvenioId !== null && model.ConvenioId !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetSociosForConvenio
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

            $('#Cre_SocioId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#Cre_SocioId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (dataValues.SocioId !== '0')
                $("#Cre_SocioId").val(dataValues.SocioId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

$('#btnDevices').click(function (e) {

    $('#MAddDevice').appendTo("body").modal("show");
    LoadCmdDevice();
});


$('#btnFinancial').click(function (e) {

    $('#MAddFinancial').appendTo("body").modal("show");
    $('#FinancialCrencial').val('');
    //LoadCmdFinances();
});


function LoadCmdDevice() {
    $('#DeviceId').html('');
     
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDevice
        , method: 'POST'
        , cache: false
    });

    request.done(function (data) {


        $('#DeviceId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#DeviceId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
 
function LoadCmdFinances() {
    $('#FinancialId').html('');

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetFinances
        , method: 'POST'
        , cache: false
    });

    request.done(function (data) {


        $('#FinancialId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#FinancialId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
 
function LoadDevice() { 


    var model = {
        Id: $('#Id').val()
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDataDevice
        , method: 'POST'
        , data: model
        , cache: false
    });

    request.done(function (data) {
        $("#dtWarehouseDevice").bootstrapTable('load', data);

        SetJsonD();
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
 
function LoadFinances() { 

    var model = {
        Id: $('#Id').val()
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDataFinances
        , method: 'POST'
        , data: model
        , cache: false
    });

    request.done(function (data) {

        $("#dtWarehouseFinancial").bootstrapTable('load', data);
        SetJsonF();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
 
function ButtonSelectD(value, row) { 
    return '<button type="button" onclick="DeleteD(' + row.Cat_DeviceId_FK + ')" class="btn btn-outline-danger btn-xs" >  Eliminar  </button >';
}

function ButtonSelectF(value, row) { 
    return '<button type="button" onclick="DeleteF(' + row.Cat_FinancialId_FK + ')" class="btn btn-outline-danger btn-xs" >  Eliminar  </button >';
}
 
function DeleteD(Id) {
    $("#dtWarehouseDevice").bootstrapTable('removeByUniqueId', Id);
    SetJsonD();
}

function DeleteF(Id) {
    $("#dtWarehouseFinancial").bootstrapTable('removeByUniqueId', Id);
    SetJsonF(); 
}

function exitsJSON(obj, key, value) {
    for (var i = 0; i < obj.length; i++) {
        var row = obj[i];
        if (row[key] === value)
            return true;
    }
    return false;
}

$('#btnSaveMDevice').click(function (e) {
    var length = $("#dtWarehouseDevice").bootstrapTable('getData').length;
    var index = length + 1;  

    var row =  {
        Id: 0,
        Device: $("#DeviceId option:selected").text(),
        Cat_DeviceId_FK: $('#DeviceId').val()
    };

    if ($('#DeviceId').val() != '') {

        var data = $('#dtWarehouseDevice').bootstrapTable('getData');

        $("#dtWarehouseDevice").bootstrapTable('insertRow', {
            index: index,
            row: row
        });
        $('#MAddDevice').modal("hide");

        SetJsonD();
    }
});
 
$('#btnSaveMFinancial').click(function (e) {
    var length = $("#dtWarehouseFinancial").bootstrapTable('getData').length;
    var index = length + 1;

    var row = {
        Id: 0,
        Financial: $("#FinancialId option:selected").text(),
        Cat_FinancialId_FK: $('#FinancialId').val(),
        Credential: $('#FinancialCrencial').val()
    };

    if ($('#FinancialId').val() != '') {

        var data = $('#dtWarehouseFinancial').bootstrapTable('getData');

        $("#dtWarehouseFinancial").bootstrapTable('insertRow', {
            index: index,
            row: row
        });
        $('#MAddFinancial').modal("hide");

        SetJsonF();
    }
});

function SetJsonF() {
    var data = $('#dtWarehouseFinancial').bootstrapTable('getData');
    $('#JsonFinancial').val("");
    if (data != null && data != "") {
        $('#JsonFinancial').val(JSON.stringify(data));
    }
}


function SetJsonD() {
    var data = $('#dtWarehouseDevice').bootstrapTable('getData');
    $('#JsonDevice').val("");
    if (data != null && data != "") {
        $('#JsonDevice').val(JSON.stringify(data));
    } 
}

function getFInancilaKeys() {
    let FInancialId = $('#FinancialId').val();
    $('#FinancialKeyId').html('');
    if (FInancialId === "" || FInancialId === null)
        return;

    var request = $.ajax({
        url: urls.GetFinancialKeys
        , method: 'POST'
        , data: { Financial: FInancialId }
        , cache: false
    });

    request.done(function (data) {


        $('#FinancialKeyId').append($('<option>', { value: '', text: labels.select + '...' }));

        let selected = false;
        if (data.length === 1)
            selected = true;

        $.each(data, function (i, item) {
            $('#FinancialKeyId').append($('<option>', {
                value: item.Value
                , text: item.Text
                , selected:selected
            }));
        });

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
function addFinancialTB() {



    let savedvalues = $('#dtWarehouseFinancial>tbody>tr :input.Retail_FinancialKeyId');

    console.warn(savedvalues);


   let FinancialKeyIdFound = false;

    var FinancialData = $('#FinancialId').select2('data');
    let FinancialId = FinancialData[0].id;
    let Financial = FinancialData[0].text;

    var FinancialKeyData = $('#FinancialKeyId').select2('data');
    let FinancialKeyId = FinancialKeyData[0].id;
    let FinancialKey = FinancialKeyData[0].text;




    if (FinancialId === "" || FinancialId === null ||
        FinancialKeyId === "" || FinancialKeyId === null)
        return;

    $.each(savedvalues, function (i, input) {
        if ($(input).val().toLocaleLowerCase() === FinancialKeyId.toLocaleLowerCase()) {
            FinancialKeyIdFound = true;
            return true;
        }
    });


    if (FinancialKeyIdFound) {
        Swal.fire({
            icon: "warning",
            title: "Oops...",
            html: `La credencial ${FinancialKey} ya se ha agregado`,
            timer: 2000,
        });

        return;
    }

    var index = $('#dtWarehouseFinancial>tbody>tr').length;

    let html = `<tr>
                    <td><button type="button" onclick="removeFinancialTr(this)" class="btn btn-outline-danger btn-xs">${labels.delete}</button></td>
                    <td>
                        <input type="hidden" class="form-control" name="Financial_keys[${index}].Cat_FinancialId" value="${FinancialId}" />
                        <input type="hidden" class="form-control" name="Financial_keys[${index}].Financial" value="${Financial}"/>
                        ${Financial}
                      </td>
                    <td>
                        <input type="hidden" class="form-control Retail_FinancialKeyId" name="Financial_keys[${index}].Retail_FinancialKeyId" value="${FinancialKeyId}" />
                        <input type="hidden" class="form-control" name="Financial_keys[${index}].Credential" value="${FinancialKey}"/>
                        ${FinancialKey}
                    </td>
               </tr>`


   

    var tbody = $('#dtWarehouseFinancial>tbody');
    $(html).appendTo(tbody);

    $('#FinancialId').val("").change();
    $('#FinancialKeyId').val("").change();
    $('#MAddFinancial').appendTo("body").modal("hide");
    

}

function removeFinancialTr(e) {
    var tr = $(e).parent().parent();
    tr.remove();
    var index = 0;
    var tbody = $("#dtWarehouseFinancial>tbody>tr");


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

}



function toggleFiscalAddress() {
    if ($('#SecondFiscalAddress').is(':checked')) {
        $('#fiscalAddressContainer').show();
    } else {
        $('#fiscalAddressContainer').hide();
        $('#Cat_FiscalAddressId').val(null); 
    }
}

function toggleInsideSoriana() {
    if ($('#SalesWithin_Soriana').is(':checked')) {
        $('.divSorianaId').show();
    } else {
        $('.divSorianaId').hide();
        $('#SorianaId').val(null);
    }
}
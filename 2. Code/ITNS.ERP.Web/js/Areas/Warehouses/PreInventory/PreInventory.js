'use strict';
$(start);


function start() {
    $('#btnNew').click(openmodal);
    $('#btnSearch').click(search);
    $('#btnModalAddInvenory').click(openInventoryValidation);
    $('#modalBtnSavArqueo').click(SaveArqueo);
    $('#btnGeneric').html('<i class="fas fa-dollar-sign"></i> ' + labels.Generate);
    $('#btnGeneric').click(Generate);

    PrecargaInputTypeInventory();
    //loadInventories();


    configDate();

}

function configDate() {
    $('.input-group.week').addClass('date');

    $('.input-group.week').datepicker({
        autoclose: true
        , language: Language
        , format: 'yyyy-mm-dd'
        , calendarWeeks: true
        , minViewMode: 0
    });
}

function Generate() {
    console.log("se va a generar ")


    showLoading(labels.processing);
      var request = $.ajax({
          url: urls.Generate
        , method: 'post'
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        if (data !== '' && data !== 1)
            $(data).appendTo(tbody);

        hideLoading();
        Swal.fire("Generado!", "", "success");
        window.location = urls.Index;
    });

    request.fail(function (jqxhr, textstatus) {
        hideloading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}


function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#FoliosForm").submit();
}

function openmodal() {
    $('#modalWarehouseAudit').val('').change();
    PrecargaInputTypeInventory();
    $('#pvOpenInventoryAudit').appendTo("body").modal("show");
}
function PrecargaInputTypeInventory() {



    var val = parseInt(dataValues.TypeAudit, 10);

    switch (val) {
        case 1:
            $("#modalTypeInventoryAudit").val('4').change();
            break;
        case 2:
            $("#modalTypeInventoryAudit").val('5').change();
            break;
        case 3:
            $("#modalTypeInventoryAudit").val('4').change().prop('disabled', true);

            $("#modalTypeInventoryAudit").addClass('readonly-dropdown');
            break;

    }
}
function loadInventories() {
    //showloading(labels.processing);
    var tbody = $('#dtToInventoryAudit tbody');
    tbody.html('');

    var model = {
        datestart: $('#DateStart').val()
        , dateend: $('#DateEnd').val()
        , warehouse: $('#Warehouse').val()
        , status: $('#Status').val()
        , Division: $('#Division').val()
        , Zone: $('#Zone').val()
        , State: $('#State').val()
        , City: $('#City').val()
        , Plaza: $('#Plaza').val()
    };

    var request = $.ajax({
        url: urls.GetInventoriesAudit
        , method: 'post'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        if (data !== '' && data !== 1)
            $(data).appendTo(tbody);

        hideLoading();
    });

    request.fail(function (jqxhr, textstatus) {
        hideloading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}


function openInventoryValidation() {
    var sellersId = []; // Array para almacenar los IDs de los vendedores seleccionados

    // Obtener los IDs de los vendedores seleccionados
    $('#Sellers option:selected').each(function () {
        sellersId.push($(this).val());
    });

    console.log(sellersId)
    var model = {
        warehouse: $('#modalWarehouseAudit').val()
        , typeinventory: $('#modalTypeInventoryAudit').val()
        , SellersId: sellersId
    };

    if (model.warehouse === null || model.warehouse === '') {
        alertModal(labels.error, 'seleccione un almacén', 'fa fa-times-circle');
        return;
    }

    if (model.typeinventory === null || model.typeinventory === '') {
        alertModal(labels.error, 'seleccione un tipo de inventario', 'fa fa-times-circle');
        return;
    }


    if (model.typeinventory !== '5') {
        if (sellersId.length === 0) {
            alertModal(labels.error, 'Seleccione al menos un vendedor', 'fa fa-times-circle');
            return;
        }

    }



    //showLoading(labels.processing);
    $('#btnModalAddInvenory').hide();

    if (model.typeinventory === '5') {
        openInventory(null)
    }
    else {


        var request = $.ajax({
            url: urls.VerifyInventory
            , method: 'post'
            , cache: false
            , data: model
        });

        request.done(function (data) {
            if (data === 0) {

                callArqueo()
                return;
            }

            if (data === 1) {
                alertModal(labels.error, 'existe un inventario abierto, no se podrá iniciar otro inventario hasta terminar o cancelar el inventario pendiente en el almacén.', 'fa fa-times-circle');
                $('#btnModalAddInvenory').show();
                hideLoading();
                return;
            }
        });

        request.fail(function (jqxhr, textstatus) {
            $('#btnModalAddInvenory').show();
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });



    }
}




//function openInventory(ArqueoId) {


//    var sellersId = []; // Array para almacenar los IDs de los vendedores seleccionados


//    var Type = $('#modalTypeInventoryAudit').val()

//    // Obtener los IDs de los vendedores seleccionados
//    $('#Sellers option:selected').each(function () {
//        sellersId.push($(this).val());
//    });

//    console.log(sellersId)
//    var model = {
//        warehouse: $('#modalWarehouseAudit').val()
//        , typeinventory: $('#modalTypeInventoryAudit').val()
//        , ArqueoId: ArqueoId
//        , SellersId: sellersId
//    };

//    if (model.warehouse === null || model.warehouse === '') {
//        alertModal(labels.error, 'seleccione un almacén', 'fa fa-times-circle');
//        return;
//    }

//    if (model.typeinventory === null || model.typeinventory === '') {
//        alertModal(labels.error, 'seleccione un tipo de inventario', 'fa fa-times-circle');
//        return;
//    }


//    showLoading(labels.processing);

//    $('#btnModalAddInvenory').hide();

//    var request = $.ajax({
//        url: urls.OpenInventoryAudit
//        , method: 'post'
//        , cache: false
//        , data: model
//    });


//    request.done(function (data) {
//        if (data === 0) {
//            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
//            $('#btnModalAddInvenory').show();
//            hideLoading();
//            return;
//        }

//        if (data === 2) {
//            alertModal(labels.error, 'existe un inventario abierto, no se podrá iniciar otro inventario hasta terminar o cancelar el inventario pendiente en el almacén.', 'fa fa-times-circle');
//            $('#btnModalAddInvenory').show();
//            hideLoading();
//            return;
//        }

//        if (data === 3) {
//            alertModal(labels.error, 'no hay artículos en el almacén que inventariar', 'fa fa-times-circle');
//            $('#btnModalAddInvenory').show();
//            hideLoading();
//            return;
//        }

//        //loadInventories();

//        if (Type === '4') {
//            window.location.href = "/Warehouses/DoInventoryAudit/Index";
//        }
//        if (Type === '5') {
//            window.location.href = "/Warehouses/DoInventoryAudit/IndexB";
//        }


//        $('#pvOpenInventoryAudit').appendTo("body").modal("hide");

//        alertModal(labels.information, labels.successfullyProcessed, 'fa fa-check-circle');

//        $('#modalWarehouseAudit').val('').change();
//        $('#modalTypeInventoryAudit').val('').change();

//        $('#btnModalAddInvenory').show();

//        hideLoading();
//    });

//    request.fail(function (jqxhr, textstatus) {
//        $('#btnModalAddInvenory').show();
//        hideLoading();
//        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
//    });


//}

function CancelInventory(Inventory) {

    console.log("entro")
    var model = {
        Inventory: Inventory
    };

    if (model.Inventory === null || model.Inventory === '') {
        alertModal(labels.error, 'Error', 'fa fa-times-circle');
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.CancelInventory
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        //loadInventories();
        //window.location.href = "/Warehouses/DoInventoryAudit/Index";

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}


$('#State').change(
    function () {
        $('#City').html('');

        var model = {
            StateId: $('#State').val()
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

                $('#City').append($('<option>', { value: '', text: labels.select + '...' }));
                $.each(data, function (i, item) {
                    $('#City').append($('<option>', {
                        value: item.Value
                        , text: item.Text
                    }));
                });
                $("#City").val('@ViewBag.CityId').change();

                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
            });
        }
    });


$('#City').change(
    function () {
        $('#Plaza').html('');

        var model = {
            CityId: $('#City').val()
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

                $('#Plaza').append($('<option>', { value: '', text: labels.select + '...' }));
                $.each(data, function (i, item) {
                    $('#Plaza').append($('<option>', {
                        value: item.Value
                        , text: item.Text
                    }));
                });
                $("#Plaza").val('@ViewBag.PlazaId').change();

                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
            });
        }
    });

$('#modalWarehouseAudit').change(
    function () {
        $('#Sellers').html('');

        var model = {
            companyId: null,
            BranchId: $('#modalWarehouseAudit').val()
        };

        if (model.BranchId !== null && model.BranchId !== '') {
            showLoading(labels.processing);

            var request = $.ajax({
                url: urls.GetSellers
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

                $('#Sellers').append($('<option>', { value: '', text: labels.select + '...' }));
                $.each(data, function (i, item) {
                    $('#Sellers').append($('<option>', {
                        value: item.Value
                        , text: item.Text
                    }));
                });
                $("#Sellers").val('@ViewBag.CityId').change();

                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
            });
        }
    });

$('#modalTypeInventoryAudit').change(function () {
    var selectedValue = $(this).val();


    if (selectedValue == "5") {

        $('.sellers-dropdown').hide();
    } else {

        $('.sellers-dropdown').show();
    }
});






function callArqueo() {

    var request = $.ajax({
        url: urls.ValLimitEfect2,
        method: 'POST',
        data: {
            Id: $('#modalWarehouseAudit').val()
        },
        cache: false
    });

    request.done(function (data) {

        Swal.fire({
            title: "Captura de Arqueo",
            confirmButtonText: "Capturar",
            html: "Se debe generar un Arqueo",
            allowOutsideClick: false
        }).then((result) => {
            if (result.isConfirmed) {
                $('#ModalArqueo').appendTo('body').modal('show');
                $("#btnPosponer").hide();
                $('#Withdrawal').val(data.P);
                $("#divArqItem").html('');
                var input = '';
                var TotalSystem = 0;
                $.each(data.AI, function (index, value) {

                    if (value.ExchangeRate == 1) {
                        input = '<tr><td  class="text-right">' + value.RetailPaymentMethod + '</td>' +
                            '<td><input class="form-control numeric  text-right " id="' + value.RetailPaymentMethodId + '" name="' + value.RetailPaymentMethodId + '"  data-id ="' + value.RetailPaymentMethodId + '" data-rate ="' + value.ExchangeRate + '" onChange = "updateValueArq(this)"></td>' +
                            '<td class="text-right "><label  >$' + value.TotalSystem + '</label></td>' +
                            '</tr >';
                        TotalSystem += parseFloat(value.TotalSystem);
                    }
                    else {
                        input = '<tr><td  class="text-right">' + value.RetailPaymentMethod + '</td>' +
                            '<td> <div class="row" >' +
                            '<div class="col-6"><input class="form-control numeric  text-right " id="' + value.RetailPaymentMethodId + '" name="' + value.RetailPaymentMethodId + '"  data-id ="' + value.RetailPaymentMethodId + '" data-rate ="' + value.ExchangeRate + '" onChange = "updateValueArq(this)"></div>' +
                            '<div class="col-6 text-right"><label id="Total' + value.RetailPaymentMethodId + '"></label></div>' +
                            ' </div ></td > ' +
                            '<td class="text-right "><label  >$' + value.TotalSystem + '</label></td>' +
                            '</tr >';
                        TotalSystem += parseFloat(value.TotalSystem);
                    }

                    $("#divArqItem").append(input);

                    integer();
                });

                $('#ArqTotalSystem').text("$" + TotalSystem.toFixed(2));
            }
        });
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


function updateValueArq(e) {

    if (parseFloat($(e).data("rate")) != 1) {
        var resultItem = parseFloat($(e).val()) * parseFloat($(e).data("rate"));
        $("#Total" + $(e).data("id")).text("$" + resultItem.toFixed(2));
    }

    var result = 0
    var divArqItem = $("#divArqItem");
    var inputs = divArqItem.find("input");
    inputs.each(function () {
        if ($(this).val() != "") {
            var add = parseFloat($(this).val()) * parseFloat($(this).data("rate"));
            result = result + add;
        }
    });
    $("#ArqTotal").val(result.toFixed(2));
}

function SaveArqueo() {
    var AI = [];
    var divArqItem = $("#divArqItem");
    var inputs = divArqItem.find("input");
    inputs.each(function () {
        if ($(this).data("id") != "" && $(this).data("id") != undefined) {
            AI.push({
                RetailPaymentMethodId: $(this).data("id"),
                Total: this.value,
                TotalSystem: $(this).data("totals"),
                ExchangeRate: $(this).data("rate"),
            })
        }
    });

    var request = $.ajax({
        url: urls.SaveArqueo
        , method: 'POST'
        , data: {
            WHS_WarehouseId_FK: $('#modalWarehouseAudit').val(),
            Withdrawal: $('#Withdrawal').val(),
            ArqueoItemVM: AI,
            IsAudit: true
        }
        , cache: false
    });

    request.done(function (data) {
        if (data > 0) {
            Swal.fire("Guardado!", "", "success");
            $('#ModalArqueo').appendTo('body').modal('hide');
            openInventory(data)
            window.open(urls.TicketPDF + "/" + data, '_blank');
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "Ocurrio un error inesperado"
            });
            $('#ModalArqueo').appendTo('body').modal('hide');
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



function OpenInventory(Id) {
    console.log(Id);

    var model = {
        Id: Id
    };
    showLoading(labels.processing);



    var request = $.ajax({
        url: urls.OpenInventories
        , method: 'POST'
        , cache: false
        , data: model
    });

   
   


    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $('#btnModalAddInvenory').show();
            hideLoading();
            return;
        }

        if (data === 3) {
            alertModal(labels.error, 'No existe almacén', 'fa fa-times-circle');
            $('#btnModalAddInvenory').show();
            hideLoading();
            return;
        }

        if (data === 2) {
            alertModal(labels.warning, 'No hay artículos en el almacén que inventariar', 'fa fa-times-circle');
            $('#btnModalAddInvenory').show();
            hideLoading();
            window.location.href = "/Warehouses/PreInventory/Index";
            return;
        }

        //loadInventories();

        
        
        window.location.href = "/Warehouses/PreInventory/Index";
        


        $('#pvOpenInventoryAudit').appendTo("body").modal("hide");

        alertModal(labels.information, labels.successfullyProcessed, 'fa fa-check-circle');

        $('#modalWarehouseAudit').val('').change();
        $('#modalTypeInventoryAudit').val('').change();

        $('#btnModalAddInvenory').show();

        hideLoading();
    });

    request.fail(function (jqxhr, textstatus) {
        console.log("FALOOOOO");
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}
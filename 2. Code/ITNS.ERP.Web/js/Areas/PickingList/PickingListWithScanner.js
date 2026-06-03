'use strict';
 

$(start);

function start() {
    $('#btnMassTransfer').click(getLotItemFolio);
    $('#btnLotItemFolio').click(cleanLotItemFolio);
    $('#btnCleanQuantity').click(cleanQuantity);
    $('#btnSave').click(save);

    if (dataValues.WarehoueDoingInventory === "True") {
       
        $('#btnSave').prop('disabled', true);
        $('#btnSave').hide();
        $('#FormPickingListScanner :input').prop('disabled', true);

        alertModal(labels.error, labels.WarehouseInventory, 'fa fa-times-circle');
    }


    
    $('#LotItemFolio').change(getLotItemFolio);
    $('#Quantity').change(addArticle);
    $('.Quantity').change(changeQuantity);

    $('#LotItemFolio').keydown(keydownLotItem);
    $('#Quantity').keydown(keydownQuantity);

    $('#CollapseTerms').collapse('hide');

    setTimeout(function () {
        $('#LotItemFolio').focus();
    }, 250);
    $('#InvoiceTransferInformationVM_IdentificacionVehicularId').change(ChangeIdentificacionVehicular);


}

function getLotItemFolio() {
    var tr = $('#dtArticle tbody tr');
    var LotItemFolio = $('#LotItemFolio').val();

    if (LotItemFolio === '' || LotItemFolio === null) {
        cleanSearch();
        return;
    }

    var Exists = false;

    $.each(tr, function (i, e) {
        var _LotItemFolio = $(e).find('input[data-LotItemFolio]').val();

        if (LotItemFolio === _LotItemFolio) {
            Exists = true;

            return false;
        }
    });

    if (Exists) {
        if (dataValues.PICK_automatico === "True") {
            addArticleAut();
        }
        else
        {
            $('#Quantity').prop('readonly', false);

            setTimeout(function () {
                $('#Quantity').focus();
            }, 300);
        }
    }
    else {
        alertModal(labels.error, 'ID ingresado no esta en la lista de solicitud', 'fa fa-times-circle');
    }
}

function keydownLotItem(e) {
    var LotItemFolio = $('#LotItemFolio').val();
    if (LotItemFolio === '' || LotItemFolio === null)
        return;

    var code = e.which || e.keyCode;

    // Backspace and Tab and Enter
    if (code === 8 || code === 9 || code === 13) {
        getLotItemFolio();
    }
    else {
        $('#Quantity').val('');
        $('#Quantity').prop('readonly', true);
    }
}

function cleanSearch() {
    $('#LotItemFolio').val('');
    $('#Quantity').val('');

    $('#Article').val('');
    $('#Lot').val('');
    $('#CurrentQuantity').val('');
    $('#SCurrentQuantity').val('');

    $('#Quantity').prop('readonly', true);
}

function cleanLotItemFolio() {
    cleanSearch();

    setTimeout(function () {
        $('#LotItemFolio').focus();
    }, 250);
}

function cleanQuantity() {
    $('#Quantity').val('').change();

    setTimeout(function () {
        $('#Quantity').focus();
    }, 250);
}

function addArticle() {
    var AddLotItemFolio = $('#LotItemFolio').val();
    var AddQuantity = parseFloat($('#Quantity').val());

    if (AddLotItemFolio !== '' && AddLotItemFolio !== null
        && AddQuantity !== '' && AddQuantity !== null
    ) {
        showLoading(labels.processing);

        var tr = $('#dtArticle tbody tr');

        $.each(tr, function (i, e) {
            var tr_LotItemFolio = $(e).find('input[data-LotItemFolio]').val();

            if (AddLotItemFolio === tr_LotItemFolio) {
                var $tr_Quantity = $(e).find('input[data-Quantity]');
                var Requested = parseFloat($(e).find('input[data-Requested]').val());
                var $TrafficLight = $(e).find('.btnTrafficLight');

                if ($tr_Quantity.val() !== '' && $tr_Quantity.val() !== null) {
                    var Quantity = parseFloat($tr_Quantity.val());
                    var NewQuantity = Quantity + AddQuantity;
                    if (NewQuantity <= Requested) {
                        $tr_Quantity.val(NewQuantity.toFixed(6)); 
                        TrafficLight(Requested, NewQuantity, $TrafficLight);
                    }
                }
                else {
                    $tr_Quantity.val(AddQuantity.toFixed(6));
                    TrafficLight(Requested, AddQuantity, $TrafficLight);
                }

                return false;
            }
        });

        cleanSearch();

        hideLoading();

        setTimeout(function () {
            $('#LotItemFolio').focus();
        }, 300);
    }
}


function addArticleAut() {
    var AddLotItemFolio = $('#LotItemFolio').val();
    var AddQuantity = 1;

    if (AddLotItemFolio !== '' && AddLotItemFolio !== null
        && AddQuantity !== '' && AddQuantity !== null
    ) {
        showLoading(labels.processing);

        var tr = $('#dtArticle tbody tr');

        $.each(tr, function (i, e) {
            var tr_LotItemFolio = $(e).find('input[data-LotItemFolio]').val();

            if (AddLotItemFolio === tr_LotItemFolio) {
                var $tr_Quantity = $(e).find('input[data-Quantity]');
                var Requested = parseFloat($(e).find('input[data-Requested]').val());
                var $TrafficLight = $(e).find('.btnTrafficLight');

                if ($tr_Quantity.val() !== '' && $tr_Quantity.val() !== null) {
                    var Quantity = parseFloat($tr_Quantity.val());
                    var NewQuantity = Quantity + AddQuantity;
                    if (NewQuantity <= Requested) {
                        $tr_Quantity.val(NewQuantity.toFixed(6));

                        TrafficLight(Requested, NewQuantity, $TrafficLight);
                    }
                    else
                    { 
                        alertModal(labels.error, 'Ya registro todos los articulos de ese ID', 'fa fa-times-circle');
                    }
                }
                else {
                    $tr_Quantity.val(AddQuantity.toFixed(6));
                    TrafficLight(Requested, AddQuantity, $TrafficLight);
                }

                return false;
            }
        });

        cleanSearch();

        hideLoading();

        setTimeout(function () {
            $('#LotItemFolio').focus();
        }, 300);
    }
}

function TrafficLight(Requested, Quantity, $TrafficLight) {
    $TrafficLight.removeClass('btn-outline-success');
    $TrafficLight.removeClass('btn-outline-danger');
    $TrafficLight.removeClass('btn-outline-warning');

    var $i = $TrafficLight.children();
    $i.removeClass('fa-check-circle');
    $i.removeClass('fa-times-circle');
    $i.removeClass('fa-exclamation-triangle');

    if (Requested === Quantity) {
        $TrafficLight.addClass('btn-outline-success');
        $i.addClass('fa-check-circle');
    }
    else {
        if (Quantity > Requested) {
            $TrafficLight.addClass('btn-outline-danger');
            $i.addClass('fa-times-circle');
        }
        else {
            $TrafficLight.addClass('btn-outline-warning');
            $i.addClass('fa-exclamation-triangle');
        }
    }
}

function keydownQuantity(e) {
    var LotItemFolio = $('#LotItemFolio').val();
    var Quantity = $('#Quantity').val();

    if (LotItemFolio !== '' && LotItemFolio !== null
        && Quantity !== '' && Quantity !== null
    )
        return;

    var code = e.which || e.keyCode;

    // Backspace and Tab and Enter
    if (code === 8 || code === 9 || code === 13) {
        addArticle();
    }
}

function changeQuantity() {
    var $Quantity = $(this);
    var $tr = $Quantity.parent().parent();
    
    var Requested = parseFloat($tr.find('input[data-Requested]').val());
    var $TrafficLight = $tr.find('.btnTrafficLight');

    if ($Quantity.val() === '' || $Quantity.val() === null)
        $Quantity.val(0);

    var AddQuantity = parseFloat($Quantity.val());

    TrafficLight(Requested, AddQuantity, $TrafficLight);
}

function save() {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#FormPickingListScanner').submit();
}

function ChangeIdentificacionVehicular() {
    var Id = $('#InvoiceTransferInformationVM_IdentificacionVehicularId').val();

    if (Id !== "" && Id !== null && Id !== undefined) {

        showLoading(labels.processing);
        

        var request = $.ajax({
            url: urls.GetAssuranceByVehicleIndentification
            , method: 'POST'
            , data: { VehicleIndentificationId: Id }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                hideLoading();
                return;
            }

            $('#InvoiceTransferInformationVM_SeguroId').val(data.SeguroId).change();
            $('#InvoiceTransferInformationVM_TiposFiguraTransporteId').val(data.OperadorId).change();
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();

        });
    }
}

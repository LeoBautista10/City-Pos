'use strict';
$(start);

function start() {
    $('#btnSearch').click(search);
    $('#btnCancelInvoice').click(saveCancel);
}


function search() {
    showLoading(labels.processing);
    //$('#btnSearch').hide();
    //$('#ReceptionForm').submit();


    params.limit = 100;
    params.offset = 0;
    SearchPage(1, GetJsonModel(), 'dtReceipt');


}


function cancelReception(Id, Folio) {

    if (Id === null || Id === "")
        return;

    $('input[name="CancelReception"]').prop('checked', false); 
     $('#Comments').val("");

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetPossibleToCancel_Reception
        , method: 'POST'
        , cache: false
        , data: { Id: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        if (data === true) {

            $('#Id_Rec_Cancel').val(Id);
            $('#FolioReception').text(Folio);
            $('#modalCancelReception').appendTo('body').modal('show');
        } else {
            alertModal(labels.warning, labels.ErrorReceptionCancel, 'fas fa-exclamation-triangle');
            hideLoading();
            return;
        }

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}


function saveCancel() {

    var status = $('input[name="CancelReception"]:checked').val();


    if (status === undefined || status === "") {

        $('#CancelReceptionVal').addClass('field-validation-error')
        $('#CancelReceptionVal').removeClass('field-validation-valid')

        return;
    }


    if (status === "false" || status === "False" || status === false) {
        $('#modalCancelReception').appendTo('body').modal('hide');
        return;
    }

    $('#CancelReceptionVal').removeClass('field-validation-error')
    $('#CancelReceptionVal').addClass('field-validation-valid')

    var comments = $('#Comments').val();

    if (comments === "" || comments===" ") {
        $('#CommentsVal').addClass('field-validation-error')
        $('#CommentsVal').removeClass('field-validation-valid')
        return;
    }

    $('#CommentsVal').removeClass('field-validation-error')
    $('#CommentsVal').addClass('field-validation-valid')


    var Id = $('#Id_Rec_Cancel').val();
    if (Id === undefined || Id === null || Id === " ") {
        alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
        return;
    }



    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.SaveCancelReception
        , method: 'POST'
        , cache: false
        , data: { Id: Id, Observations: comments }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        hideLoading();

        $('#modalCancelReception').appendTo('body').modal('hide');

        if (data === true) 
            alertModal("", labels.successfullyProcessed, 'fa fa-times-circle');    
         else 
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');

      
        
        search();

    
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}



function returnReception(Id) {

    if (Id === null || Id === "")
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetPossibleToReturn_Reception
        , method: 'POST'
        , cache: false
        , data: { Id: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        if (data === true) {

            var redirectUrl = "/Purchases/ReceptionByManifiesto/ReturnReception/" + Id;
            window.location.href = redirectUrl;
            return;
            
        } else {
            alertModal(labels.warning, labels.ErrorReceptionCancel, 'fas fa-exclamation-triangle');
            hideLoading();
            return;
        }

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}



function statusFormatter(value, row, index) {
    if (row.Cancelled) 
        return '<span class="badge badge-danger">' + labels.Cancelled + '</span>';

    if (row.Draft === true)
        return '<span class="badge badge-info">' + labels.Draft + '</span>';



    let badges = '';

   
    switch (row.Received) {
        case null:
            badges += '<span class="badge badge-info">' + labels.WithoutReception + '</span>';
            break;
        case false:
            badges += '<span class="badge badge-primary">' + labels.PartialReception + '</span>';
            break;
        case true:
            badges += '<span class="badge badge-success">' + labels.Received + '</span>';
            if (row.AnyDevolution) {
                if (row.TotalDevolution) {
                    badges += ' <span class="badge badge-success">' + labels.Return1 + ' ' + labels.Total + '</span>';
                } else {
                    badges += ' <span class="badge badge-success">' + labels.Return1 + ' ' + labels.Partial + '</span>';
                }
            }
            break;
    }

    return badges;
}


function efficiencyFormatter(value, row, index) {
    if (value == null) return ''; 

    let percent = (value * 100).toFixed(2); 
    return percent + ' %';
}

function OCFormatter(value, row, index) {
   
        return `<a href="/Purchases/PurchaseOrders/Detail?Id=${row.PurchaseOrderId}&Area=Purchases"
                   class="btn btn-outline-info btn-xs" target="_blank" title="${labels.Detail}">
                   ${value}
                </a>`;
    
    return value || '';
}


function requisitionFormatter(value, row, index) {
    if (!value || value.length === 0) return '';

    // Remover duplicados con Set
    let distinctFolios = [...new Set(value)];
    let links = distinctFolios.map(requisition => {
        let url = `/Purchases/Requisitions/Detail/${row.PurchaseOrderId}`;
        return `<a href="${url}" class="btn btn-outline-info btn-xs" title="${labels.Detail}" target="_blank">
                    ${requisition}
                </a>`;
    });

    return links.join(' ');
}


function actionFormatter(value, row, index) {
    var buttons = '<div class="btn-group" role="group">';

    if (row.Draft === true && row.Cancelled === false) {
        buttons += `<a href="/Purchases/Receptions/EditDraft/${row.ReceptionId}" class="btn btn-outline-warning btn-xs" title="${labels.Edit}">
                        <i class="fas fa-edit"></i>
                    </a>`;
    }
    // Ver detalle
    if (row.IsManifiesto) {
        buttons += `<a href="/Purchases/ReceptionByManifiesto/Detail/${row.ReceptionId}" target="_blank" class="btn btn-outline-primary btn-xs" title="${labels.Detail}">
                        <i class="fas fa-search-plus"></i>
                    </a>`;
    } else {
        buttons += `<a href="/Purchases/Receptions/Detail/${row.ReceptionId}" target="_blank"  class="btn btn-outline-info btn-xs" title="${labels.Detail}">
                        <i class="fas fa-search-plus"></i>
                    </a>`;
    }

    //Generar PDF  solo par cia English lfi
    if (dataValues.InEnglish === true || dataValues.InEnglish === 'true' || dataValues.InEnglish === 'True') {
        buttons += `<a href="/Purchases/Receptions/Pdf/${row.ReceptionId}" class="btn btn-outline-info btn-xs" title="${labels.Descargar}" target="_blank">
                    <i class="fas fa-file-pdf"></i>
                </a>`;
    }

    // Cancelar
    if ((dataValues.CanEdit === 'True' || dataValues.CanWrite === 'True') && !row.Cancelled && !row.IsInvoicePaymed) {
        buttons += `<button type="button" onclick="cancelReception('${row.ReceptionId}', '${row.ReceptionFolio}')" class="btn btn-outline-danger btn-xs" title="${labels.Cancelled}">
                        <i class="fas fa-trash"></i>
                    </button>`;
    }

    if (row.Draft == true) {
        buttons += '</div>';
        return buttons;
    }
    // Etiqueta
    if ((dataValues.IsAdmin || dataValues.IsPOSAlmacen) && row.ItemsAnyNOSerialized) {
        buttons += `<a href="/Warehouses/Labels/GetLabelReceptionByItemV2List?ReceptionId=${row.ReceptionId}" target="_blank" class="btn btn-outline-info btn-xs">
                        <i class="fas fa-tag"></i>
                    </a>`;
    }

    // Devolver recepción
    if ((dataValues.CanEdit === 'True' || dataValues.CanWrite === 'True') && !row.Cancelled && !row.IsInvoicePaymed && row.Received) {
        if (row.IsManifiesto && !row.TotalDevolution) {
            buttons += `<button type="button" onclick="returnReception('${row.ReceptionId}')" class="btn btn-outline-warning btn-xs" title="${labels.Return1}">
                            <i class="fas fa-undo"></i>
                        </button>`;
        }
    }

    

 
    // Recibir
    if (!row.Received) {
        if (row.IsManifiesto && !row.Cancelled) {
            buttons += `<a href="/Purchases/ReceptionByManifiesto/Edit/${row.ReceptionId}" class="btn btn-outline-primary btn-xs" title="${labels.Receive}">
                            <i class="fas fa-parachute-box fa-lg"></i>
                        </a>`;
        } else if (!row.Cancelled) {
            buttons += `<a href="/Purchases/Receptions/Create?PurchaseOrderId=${row.PurchaseOrderId}" class="btn btn-outline-primary btn-xs" title="${labels.Receive}">
                            <i class="fas fa-parachute-box fa-lg"></i>
                        </a>`;
        }
    }

    // Editar pallet
    if (row.LotQuantity) {
        buttons += `<a href="/Purchases/Receptions/EditPallet/${row.ReceptionId}" class="btn btn-outline-warning btn-xs" title="${labels.Edit}">
                        <i class="fas fa-edit"></i>
                    </a>`;
    }




 
       
    

    buttons += '</div>';
    return buttons;
}




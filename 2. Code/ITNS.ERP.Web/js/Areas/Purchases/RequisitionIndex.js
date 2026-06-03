'use strict';
$(start);

function start() {
    $("#btnSearch").click(search);
    $('#btnModalSaveCancel').click(saveCancel);
    //$('.addRemoveReferenceOV').click(showModalreferencesOV);
    $('.rbtOrderReference').change(orderchange);
    $('.spanError').hide();

    $('#CustomerId').change(getSales);
    $('#btnModalSaveReference').click(saveAddRemoveReference);
}

function cancel(Requisition, Folio) {
    dataValues.Requisition = Requisition;
    var text = labels.Cancel + ' ' + labels.Requisition + ' ' + labels.Folio + ': ' + Folio;

    $('#spanFolio').text(text);
    $('#CancelModal').appendTo('body').modal('show');
}

function saveCancel() {
    var model = {
        Requisition: dataValues.Requisition
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.CancelRequisition
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $("#RequisitionForm").submit();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#RequisitionForm").submit();
}

function showModalreferencesOV(Folio, RequisitionId) {

    //var button = $(this);

    //var Folio = button.attr('Data-Folio');
    //var RequisitionId = button.attr('Data-RequisitionId');

    if (RequisitionId == "" | RequisitionId == null)
        return;

    $('#ModalRequisitionId').val(RequisitionId);
    var text = labels.Requisition+" "+  Folio;

    $('#FolioAddRemove').text(text);
    $('#AddRemoveReferenceModal').appendTo('body').modal('show');
}

function orderchange() {
    var data = $('input[name="OrderReference"]:checked').val();
    if (data === "True")
        $('.divReference').show('slow');
    else
        $('.divReference').hide('slow');
}



function getSales() {
    var CustomerId = $('#CustomerId').val();
    $('#ReferenceId').html('');
    if (CustomerId === null || CustomerId === undefined || CustomerId === "")
        return;


    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetSalesForCustomer
        , method: 'POST'
        , cache: false
        , data: { CustomerId: CustomerId }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#ReferenceId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#ReferenceId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });


      
         $('#ReferenceId').val('').change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function saveAddRemoveReference() {
    //AddRemodereferenceOV
    
    
    var RequisitionId = $('#ModalRequisitionId').val();
    var ReferenceId = $('#ReferenceId').val();
    var OrderReference = $('input[name="OrderReference"]:checked').val();

    var error = false;


    if (OrderReference === null || OrderReference === "") {
        $('#OrderReference_Val').show();
        return;
    } else
        $('#OrderReference_Val').hide();

    if (OrderReference=="True" &&( ReferenceId === null || ReferenceId === "")) {
        $('#ReferenceId_Val').show();
        return;
    } else
        $('#ReferenceId_Val').hide();

    

    $('#btnModalSaveReference').hide();

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.AddRemodereferenceOV
        , method: 'POST'
        , cache: false
        , data: {
            RequisitionId: RequisitionId,
            Reference: OrderReference,
            SaleId: ReferenceId
        }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        hideLoading();

        alertModal(labels.successfullyProcessed, labels.successfullyProcessed, 'fa fa-times-circle');
        search();

        
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}
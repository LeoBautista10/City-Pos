'use stric';
$(start);

function start() {
    $('#btnSearch').click(search);
    $('#btnModal_SaveClose').click(closeSave);
    //$('.cancelSale').click(modacancelsale);
    $('#btnCancelSale').click(saveCancelSale);
    $('#CommentsVal').hide();
    $('#btnGeneric').html('<i class="fas fa-sync"></i> ' + labels.CreditLimit);
    $('#btnGeneric').click(updateCreditLimitAllCustomers);
    $('#btnSync').click(SyncDataNetSuit);

    $('#SaleFolioId').select2({
        minimumInputLength: 4,
        ajax: {
            url: urls.SearchSaleFolios,
            type: 'POST',
            dataType: 'json',
            data: function (params) {
                var query = {
                    FolioToSearch: params.term,
                    IncludeCancel:true
                }
                return query;
            },
            processResults: function (data) {
                return {
                    results: $.map(data, function (item) {
                        return {
                            text: item.Text,
                            id: item.Value
                        }
                    })
                };
            }

        }
    });
}

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#customerRequestForm').submit();
}

function openModalClose(SaleId, Sale) {
    var title = labels.Close + " " + labels.Sale + ": " + Sale;
    $('#CloseTitle').text(title);

    $('#closeModalSaleId').val(SaleId);
    dataValues.SaleId = SaleId;
    $('#modal_Close').appendTo('body').modal('show');
}

function closeSave() {
    showLoading(labels.processing);

    var model = {
        SaleId: dataValues.SaleId
    };

    $('#btnModal_SaveClose').hide();

    var request = $.ajax({
        url: urls.CloseSaleProject
        ,method: 'POST'
        ,data: model
        ,cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $('#btnModal_SaveClose').show();
            hideLoading();
            return;
        }

        $("#customerRequestForm").submit();

        //$('#modal_Close').appendTo('body').modal('hide');

        //$('#btnModal_SaveClose').show();

        //alertModal(labels.information, labels.successfullyProcessed, 'fas fa-check-circle');
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        $('#btnModal_SaveClose').show();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}


    
function modacancelsale(folio, id) {


    $('#FolioSale').text(folio);
    $('#IDSaleCancel').val(id);

    $('#modalCancelSale').appendTo('body').modal('show');

       
    
}

function saveCancelSale() {

    var status = $('input[name="StatusSale"]:checked').val();
    var Comments = $('#Comments').val();
    if (status === "False")
        return;

    if (status === "True" && (Comments == " " || Comments=="")) {
        $('#CommentsVal').show('slow');
        return;
    }
    $('#btnCancelSale').hide();

    $('#CommentsVal').hide('slow');
    var id=$('#IDSaleCancel').val();

    showLoading(labels.processing);


    $('#modalCancelSale').appendTo('body').modal('hide');
    

    var request = $.ajax({
        url: urls.SaleCancel
        , method: 'POST'
        , data:
        {
            Id: id,
            Comments: Comments
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $('#btnCancelSale').show();
            hideLoading();
            return;
        }

        $("#customerRequestForm").submit();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        $('#btnModal_SaveClose').show();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function updateCreditLimitAllCustomers() {

    showLoading(labels.processing);
    $('#btnGeneric').hide();

    var request = $.ajax({
        url: urls.UpdateCreditLimitAllCustomers
        , method: 'POST'
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $('#btnModal_SaveClose').show();
            hideLoading();
            $('#btnGeneric').show();
            return;
        }

        
        $('#btnSearch').hide();
        $('#customerRequestForm').submit();

        
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        $('#btnGeneric').show();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}


function SyncDataNetSuit() {

    showLoading(labels.processing);
    $('#btnSync').hide();

    var request = $.ajax({
        url: urls.SyncDataNetSuit
        , method: 'POST'
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle'); 
            hideLoading();
            $('#btnSync').show();
            return;
        }  
        $('#btnSearch').hide();
        $('#customerRequestForm').submit(); 
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        $('#btnSync').show();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function noMorePickingList(saleId) {


    Swal.fire({
        title: labels.NoMorePickingLists,
        text: labels.YouWontBeAbleToRevertThis,
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, save!"
    }).then((result) => {
        if (result.isConfirmed) {
            saveNoMorePickingLists(saleId);
        }
    });


    
}

function saveNoMorePickingLists(saleId) {
    showLoading(labels.processing);
    $('#btnSync').hide();

    var request = $.ajax({
        url: urls.FinishSalesOrder
        , method: 'POST'
        , data: { SaleOrderId: saleId }
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data === 0) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 4000,
            });
            return;
        }
        Toast.fire({
            icon: 'success',
            title: labels.successfullyProcessed
        });
        search();
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
        return;
    });
}
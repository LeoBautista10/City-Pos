'use stric';
$(start);

function start() {
    $('#btnSearch').click(search);
    $('#checkAll').change(checkAllAuthorization);
}

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#PettyCashRequestFrm').submit();
}



function getToken() {
    
    let token = $('input[name="__RequestVerificationToken"]').val();

    return token;
}

function openModalPendingTransactions(PettyCashId) {
    
    $('#dtPendingTransaction>tbody').html("");
    $('#checkAll').prop('checked', false);
    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.GetPendingTransactionsByPettiCash
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            PettyCashId: PettyCashId,
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fas fa-exclamation-circle');
            hideLoading();
            return;
        }
        hideLoading();
        
      
        $('#dtPendingTransaction>tbody').append(data);
        $('#modalPendingTransactions').appendTo('body').modal('show');
     
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });
}

function checkAllAuthorization(e) {
   let trs= $('#dtPendingTransaction>tbody>tr')
    let isChecked = $(this).prop('checked');

        $.each(trs, function (index, row) {
            let _check = $(row).find('input[data-autorize]');
            $(_check).prop('checked', isChecked);
        });
    
}

function savePendingTransaction() {
    let trs = $('#dtPendingTransaction>tbody>tr');
    const DataTosave = [];

    $.each(trs, function (index, row) {
        let isChecked = $(row).find('input[data-autorize]').prop('checked');;
        let id = $(row).find('input[data-transactionid]').val();
        DataTosave.push({ TransferId: id, Authorized:isChecked })
    });
    
    

    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.SavePedingTransactions
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            auts: DataTosave,
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fas fa-exclamation-circle');
            hideLoading();
            return;
        }
        hideLoading();
        $('#modalPendingTransactions').appendTo('body').modal('hide');

        search();

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });
}
'use stric';
$(start);

function start() {
    $('#btnSave').click(save);
    $('#btnSearch').click(searchRequestAwaiting);
    //$('#btnAddToAttend').click(searhFolio);
    $('.voucherFile').change(fileSelected);

  


}

function save () {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#PettyCashRequestsForm').submit();
};

function searchRequestAwaiting() {
    $('#dtRequestAwaiting>tbody').html("");

    showLoading(labels.processing);
    let dateStart = $('#DateStart').val();
    let dateEnd = $('#DateEnd').val();
    let pettyCashId = $('#PettyCashId').val();
    let userRequestId = $('#UserRequestId').val();
    let token = $('input[name="__RequestVerificationToken"]').val();

    var request = $.ajax({
        url: urls.AwaitingSearch
        , method: 'POST'
        , data: {
            __RequestVerificationToken: token,
            DateStart: dateStart,
            DateEnd: dateEnd,
            PettyCashId: pettyCashId,
            UserRequestId: userRequestId
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fas fa-exclamation-circle');
            hideLoading();
            return;
        }
        $('#dtRequestAwaiting>tbody').append(data);
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });

};

function fileSelected(e) {
    
    let groupInput = $(this).parent().parent().parent().parent();
    
    showLoading(labels.processing); 
    if (!e.target.files) {
        $(groupInput).find('input[data-voucherfilename]').val("");
        hideLoading();
        return;
    }

    if (e.target.files.length === 0) {
        $(groupInput).find('input[data-voucherfilename]').val("");
        hideLoading();
        return;
    }

    var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);

    let extensionValid = ['pdf', 'jpg', 'png', 'jpeg'];

    if (!validateImage(fileExtension, extensionValid)) {
        
         $(groupInput).find('input[data-voucherfilename]').val("");
         $(this).val(null);
        }else {
           $(groupInput).find('input[data-voucherfilename]').val(fileName);
        }
    hideLoading();
}

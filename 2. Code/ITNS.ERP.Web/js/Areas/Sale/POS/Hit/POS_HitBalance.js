'use stric';
$(start);

function start() {


    $('#FileUpload').change(fileSelected);
    $('#btnSave').click(save);
    $('#btnSearch').click(searchClick);
    $('#FileUploadName').val("");
}

function save() {
    $('#btnSave').hide();
    showLoading(labels.processing);
    $('#POSHitBalanceForm :input').prop('disabled', false);
    $('#POSHitBalanceForm').submit();


}

function fileSelected(e) {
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

    let file = e.target.files;
    let fileName = file[0].name;
    let fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);

    let extensionValid = ['txt'];

    if (!validateImage(fileExtension, extensionValid)) {

        $(groupInput).find('input[data-auditfilename]').val("");
        $(this).val(null);
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.OnlyFile + ": " + extensionValid.join(','),
            timer: 5000,
        });

        return;
    }


    $('#FileUploadName').val(fileName);
    hideLoading();

}


function searchClick() {
    $('#dtMesaControl>Tbody>tr').remove();
    showLoading(labels.processing);

    search().then((response) => {
        if (response == 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }
        if (response == 3)//3 no hya items
            hideLoading();
        else
            DataAppentToBody(response).then((response) => {
                hideLoading();
            });
    }).catch((error) => {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });

    })
}

function search() {

    return new Promise((resolve, reject) => {
      
        let PayjoyBalanceId = $('#Id').val();
        let _token = getToken();
        let request = $.ajax({
            url: urls.Search
            , method: 'POST'
            , data: {
                __RequestVerificationToken: _token,
                PayjoyBalanceId
            }
            , cache: false
        });

        request.done(function (data) {

           
            resolve(data);

        });

        request.fail(function (jqXHR, textStatus) {
       
            reject(textStatus);
        });
    });






}
function DataAppentToBody(dataToAppend) {

    return new Promise((resolve, reject) => {
        $('#dtMesaControl>Tbody').append(dataToAppend);
        resolve(true);
    });
}
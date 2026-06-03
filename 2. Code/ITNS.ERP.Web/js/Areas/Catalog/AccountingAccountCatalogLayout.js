'use stric';
$(start);
var dt = '';
var checkStatus = false;

function start() {
    $('#btnSave').click(uploadFile);
}

function uploadFile() {
    showLoading(labelsUP.processing);
    var form = $('#catalogForm')[0];
    var data = new FormData(form);
    $("#btnSave").hide();
    checkStatus = true;
    var d = new Date();
    dt = d.getFullYear() + "-" + (d.getMonth() + 1) + "-" + d.getDate() + " " + d.getHours() + ":" + d.getMinutes() + ":00";
    setTimeout(checkUpdateStatus, 2000);
    $.ajax({
        type: "POST",
        enctype: 'multipart/form-data',
        url: "/Catalog/AccountingAccount/UploadCatalog",
        data: data,
        processData: false,
        contentType: false,
        cache: false,
        timeout: 600000,
        success: function (data) {
            hideLoading();
            $("#excelFile").hide();
            checkStatus = false;
            var status = data.indexOf("Error") > -1 ? 'danger' : 'success';
            showMessage(data, status);
        },
        error: function (e) {
            hideLoading();
            var status = 'danger';
            checkStatus = false;
            $("#excelFile").hide();
            showMessage(e.responseText, status);
        }
    });
}
function showMessage(text, status) {
    $("#uploadResult h3").text(text);
    $("#uploadResult").removeClass("alert-info").removeClass("alert-danger").addClass("alert-" + status).show();
}

function checkUpdateStatus() {
    $.ajax({
        type: "POST",
        url: "/Catalog/AccountingAccount/CheckUpdateStatus",
        data: { dt: dt },
        success: function (data) {
            $('#message').html(labelsUP.processingRecords + data);
            if (checkStatus) {
                setTimeout(checkUpdateStatus, 2000);
            }
        },
        error: function (e) {
        }
    });


}

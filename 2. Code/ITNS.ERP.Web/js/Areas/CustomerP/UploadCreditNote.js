$(start)

function start() {
    $('#btnSave').hide(); 
}

function alertModalMD(title, message, titleIcon) {
    $("#alertSpanMD").remove();

    if (title != null && title != "")
        $("#AlertTitleMD").text(title);

    if (message != null && message != "") {
        $("#alertMessageMD li").remove();
        $("#alertMessageMD").append(message);
    }

    if (titleIcon != null && titleIcon != "")
        $("#AlertTitleMD").before("<span id='alertSpanMD' style='width: 35px; height: 30px; float: left;'><i style='margin-top: 4px;' class='" + titleIcon + " fa-2x'></i></span>")

    $("#alertModalMD").appendTo("body").modal("show");
}

//-------------Archivo
$('#xml').change(function () {
    var fileExtension = ['xml'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        return false;
    } else {
        var file = $('#xml')[0].files[0]
        if (file) {
            $("#FileNameXML").val(file.name);
        }
    }
}); 

//ValidarFactura

$('#xml').change(function () {
    var file = $('#xml')[0].files[0];

    if (file) {
        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file); 

        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.ValidCFDI);
        xhr.send(formdata);
        xhr.responseType = "json";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4 && xhr.status == 200) {
                var error = "";
                if (xhr.response) {
                    $("#Customer").val(xhr.response.ClientName);
                    $("#Total").val(xhr.response.Total);
                    $.each(xhr.response.Error, function (index, value) {
                        error = error + "<li>" + value + "</li>";
                    });  
                    var js = JSON.stringify(xhr.response.lst);
                    $("#dtCreditNoteCP").bootstrapTable('load', xhr.response.lst);
                    if (error != "") {
                        alertModalMD(labels.error, error, "fa fa-check-circle");
                        $("#FileNameXML").val("");
                        $("#Customer").val("");
                        $("#Total").val("");
                    }
                    else {
                        alertModal(labels.information, labels.InvoiceValid, "fa fa-check-circle");
                        $('#btnSave').show();
                    }
                    hideLoading();
                }
                else {
                    alertModal(labels.information, labels.InvoiceValid, "fa fa-check-circle");
                    hideLoading();
                }

            }
        }
    }
});


$("#btnSave").click(function () {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#NewComplementInvForm').submit();
});

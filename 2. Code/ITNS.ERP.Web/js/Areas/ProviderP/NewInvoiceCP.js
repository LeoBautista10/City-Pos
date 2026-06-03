$(start)

function start() { 
    $("#PanelFiles").hide();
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

$('#pdf').change(function () {
    var fileExtension = ['pdf'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        return false;
    } else {
        var file = $('#pdf')[0].files[0]
        if (file) {
            $("#FileNamePDF").val(file.name);
        }
    }
});

$('#Other').change(function () {
    var file = $('#Other')[0].files[0]
    if (file) {
        $("#FileNameOTHER").val(file.name);
    }
});

//ValidarFactura

$('#xml').change(function () {
    var file = $('#xml')[0].files[0];

    if (file) {
        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file); 
        formdata.append("Provider", $('#ProviderId').val());  

        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.ValidCFDICP);
        xhr.send(formdata);
        xhr.responseType = "json";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4 && xhr.status == 200) {
                var error = "";
                if (xhr.response) {
                    $.each(xhr.response.Error, function (index, value) {
                        error = error + "<li>" + value + "</li>";
                    });
                    if (error != "")
                        alertModalMD(labels.error, error, "fa fa-check-circle");
                    else {
                        $("#PanelFiles").show();

                        $('#CPInvoiceId').html('');
                         
                        $.each(xhr.response.Inv, function (i, item) {
                            $('#CPInvoiceId').append($('<option>', {
                                value: item.Value
                                , text: item.Text
                            }));
                        });  
                        alertModal(labels.information, labels.InvoiceValid, "fa fa-check-circle");
                    }
                    hideLoading();
                }
                else {
                    $("#PanelFiles").hide();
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
    $('#CFDIForm').submit();
});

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
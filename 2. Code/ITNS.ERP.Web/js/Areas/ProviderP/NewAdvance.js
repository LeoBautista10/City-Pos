$(start)

function start() {
    $('#National_true').change();
    $('#Tax').change(); 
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

$('#National_true,#National_false').change(function () {
    if ($('#National_true').is(':checked')) {
        $('#PanelNational').show();
        $('.CFDI').hide();
        $('#PanelFiles').hide();
    }
    else {
        $('#PanelFiles').show();
        $('#PanelNational').hide();
        $('.CFDI').show();
    }
});
 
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
        formdata.append("Amount", $('#Amount').val());
        formdata.append("Provider", $('#ProviderId').val());
        formdata.append("Currency", $('#CurrencyId').val());
        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.ValidCFDI);
        xhr.send(formdata);
        xhr.responseType = "json";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4 && xhr.status == 200) {
                var error = "";
                if (xhr.response) {
                    $.each(xhr.response.Error, function (index, value) {
                        error = error + "<li>" + value + "</li>";
                    });
                    if (error != "") {
                        alertModalMD(labels.error, error, "fa fa-check-circle");
                        $("#FileNameXML").val("");
                    }
                    else {
                        $("#PanelFiles").show();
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
    $('#NewComplementInvForm').submit();
});

$('#ProviderId').change(function () { 
    getPO();
});

$('#CurrencyId').change(function () {
    getPO();
});

function getPO() {

    if ($('#ProviderId').val() != ""  ) {

        showLoading(labels.processing);
        $('#poId').html('');
        var model = {
            Cat_ProviderId_FK: $('#ProviderId').val(),
            Cat_CurrencyId_FK: $('#CurrencyId').val(),
            Third_Parties: true
        };

        var request = $.ajax({
            url: urls.LoadPOinvoice
            , method: "POST"
            , data: model
            , cache: false
        });

        request.done(function (data) {
            hideLoading();
            if (data) {
                $('#poId').append($('<option>', {
                    value: ""
                    , text: labels.select
                }));

                $.each(data, function (i, item) {
                    $('#poId').append($('<option>', {
                        value: item.Value
                        , text: item.Text
                    }));
                });

            } else {
            }
        });
        request.fail(function (jqXHR, textStatus) {
        });
    } 
}
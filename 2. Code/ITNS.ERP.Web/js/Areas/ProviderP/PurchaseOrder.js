

function AddInvoice(ID, Amount)
{
    $("#Amount").val(Amount);
    $('#POID').val(ID)

    if (option.National == "False") {
        $("#MAddFileTitle").text(labels.Invoice);
        $("#pnlValid").hide();
        $("#btnSaveMAddFile").hide();
        $("#fileXML").val("");
        $("#FileNameXML").val("");
        $("#filePDF").val("");
        $("#FileNamePDF").val("");
        $('#MAddFile').appendTo("body").modal("show");
    }
    else {
        $("#pnlValidEXT").hide();
        $("#btnSaveMAddInvoice").hide();

        $("#filePDFEx").val("");
        $("#FileNamePDFEx").val("");

        $("#fileOther").val("");
        $("#FileNameOther").val("");

        $("#AmountExt").val("")
        $('#MAddInvoice').appendTo("body").modal("show");
    }
}

function SeeArticle(ItemList)
{
    showLoading(labels.processing);
    $('#MPOArticle').appendTo("body").modal("show");
    $("#dtArticlesPP").bootstrapTable('load',ItemList);
    hideLoading();
}

function SeeHistorical(PPinvoiceHistoricalList) {
    showLoading(labels.processing);
    $('#MPOLog').appendTo("body").modal("show");
    $("#dtProcessPO").bootstrapTable('load', PPinvoiceHistoricalList);
    hideLoading();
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

function CurrencyFormatter(value)
{
    return "$" + value;
}

function DowloadFileId(Id)
{
    var url = urls.DownloadFile;
    url = url.replace("ID", String(Id));
    window.open(url, '_blank');
}

//-------------Archivo
$('#fileXML').change(function () {
    var fileExtension = ['xml'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        return false;
    } else {
        var file = $('#fileXML')[0].files[0]
        if (file) {
            $("#FileNameXML").val(file.name);
        }
    }
});

$('#filePDF').change(function () {
    var fileExtension = ['pdf'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        return false;
    } else {
        var file = $('#filePDF')[0].files[0]
        if (file) {
            $("#FileNamePDF").val(file.name);
        }
    }
});

$('#fileNother').change(function () {
    var file = $('#fileNother')[0].files[0]
    if (file) {
        $("#FileNameNother").val(file.name);
    }
});

$('#filePDFEx').change(function () {
    var fileExtension = ['pdf'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        return false;
    } else {
        var file = $('#filePDFEx')[0].files[0]
        if (file) {
            $("#FileNamePDFEx").val(file.name);
        }
    }
});

$('#fileOther').change(function () {
    var file = $('#fileOther')[0].files[0]
    if (file) {
        $("#FileNameOther").val(file.name);
    }
});

//ValidarFactura

$('#btnValidMAddFile').click(function () {
    var file = $('#fileXML')[0].files[0];

    if (file) {
        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file);
        formdata.append("POID", $('#POID').val());
        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.Upload);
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
                        $("#pnlValid").show();
                        $("#btnSaveMAddFile").show();
                        alertModal(labels.error, labels.InvoiceValid, "fa fa-check-circle");
                       
                    }
                    hideLoading();
                }
                else {
                    $("#pnlValid").hide();
                    $("#btnSaveMAddFile").hide();
                    alertModal(labels.error, labels.InvoiceValid, "fa fa-check-circle");
                    hideLoading();
                }

            }
        }
    }
});

$('#btnSaveMAddFile').click(function () {
    showLoading(labels.processing);
    var file = $('#fileXML')[0].files[0];
    var filepdf = $('#filePDF')[0].files[0];
    var fileNother = $('#fileNother')[0].files[0];

    if (file && $('#POID').val() != "") {
        var formdata = new FormData();

        formdata.append(file.name, file);
        if (filepdf) {
            formdata.append(filepdf.name, filepdf);
        }
        if (fileNother) {
            formdata.append(fileNother.name, fileNother);
        }
        formdata.append("POID", $('#POID').val());

        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.SaveInvoice);
        xhr.send(formdata);
        xhr.responseType = "text";
        xhr.onreadystatechange = function () {
            hideLoading();
            if (xhr.readyState == 4 && xhr.status == 200) {
                if (xhr.response) {
                    $('#MAddFile').appendTo("body").modal("hide");
                    alertModal(labels.Information, labels.SuccessfullyProcessed, "fa fa-check-circle");
                    $("#btnSearch").click();
                }
                else {
                    alertModal(labels.error, labels.failConnectServer, "fa fa-check-circle");
                }
            }
            $("#btnSearch").click();
        }
    }
    else {
        hideLoading();
        alertModal(labels.error, labels.Required, "fa fa-check-circle");
    }
});
 
$("#btnSearch").click(function () {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#PurchaseOrderForm').submit();
});

//ValidarFacturaExtranjero 

$('#btnUploadExt').click(function () {
    $("#pnlValidEXT").hide();
    $("#btnSaveMAddInvoice").hide();

    $("#filePDFEx").val("");
    $("#FileNamePDFEx").val("");

    $("#fileOther").val("");
    $("#FileNameOther").val("");

    $("#AmountExt").val("")
    $('#MAddInvoice').appendTo("body").modal("show");
});

$('#btnValidExt').click(function () {
    showLoading(labels.processing);
    if (parseFloat($("#AmountExt").val()) === parseFloat($("#Amount").val()))
    { 
        alertModal(labels.error, labels.InvoiceValid, "fa fa-check-circle");
        $("#pnlValidEXT").show();
        $("#btnSaveMAddInvoice").show();
        hideLoading();
    }
    else {
        hideLoading();
        alertModal(labels.error, labels.InvoiceValidAmount, "fa fa-check-circle");
    }
});

$('#btnSaveMAddInvoice').click(function () {
    showLoading(labels.processing);
    var file = $('#filePDFEx')[0].files[0];
    var filepdf = $('#fileOther')[0].files[0];

    if (file && $('#POID').val() != "" && $('#InvoiceDateExt').val() != "") {
        var formdata = new FormData();

        formdata.append(file.name, file);
        if (filepdf) {
            formdata.append(filepdf.name, filepdf);
        }

        formdata.append("POID", $('#POID').val());
        formdata.append("InvoiceDate", $('#InvoiceDateExt').val());

        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.SaveInvoiceEXT);
        xhr.send(formdata);
        xhr.responseType = "text";
        xhr.onreadystatechange = function () {
            hideLoading();
            if (xhr.readyState == 4 && xhr.status == 200) {
                if (xhr.response) {
                    $('#MAddInvoice').appendTo("body").modal("hide");
                    alertModal(labels.Information, labels.SuccessfullyProcessed, "fa fa-check-circle");
                }
                else {
                    alertModal(labels.error, labels.failConnectServer, "fa fa-check-circle");
                }
            }
            $("#btnSearch").click();
        }
    }
    else {
        alertModal(labels.error, labels.Required, "fa fa-check-circle");
    }
});
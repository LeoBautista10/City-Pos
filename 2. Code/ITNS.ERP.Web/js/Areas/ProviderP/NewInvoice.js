$(start)

function start() {
    $('#National_true').change();
    $('#Third_Parties').change();
    $('#Complement_1').change();
    $('#Tax').change();
    $('.NCT27').hide();
    getRetention();
    $('#TypeInvoiceId').change(TypeInvoiceChange);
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

$('#Complement_1,#Complement_2,#Complement_0').change(function () {
    $('.NCT').hide();
    if ($('#Complement_1').is(':checked')) {
        $('.ComplementT').show();
        TypeInvoiceChange();
    }
    else { 
        $('.ComplementT').hide(); 
    }

    if ($('#Complement_2').is(':checked')) {
        $('.NCT').show();
    }
    else {
        $('.NCT').hide();
    }
});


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

$('#Third_Parties').change(function () {
    if ($('#Third_Parties').is(':checked')) { 
        $('.Third').show();
        $('.NThird').hide();
    }
    else {
        $('.NThird').show();
        $('.Third').hide();
    }
});

$('#TypeInvoiceNCId').change(function () {
    if ($('#TypeInvoiceNCId').val() === '27') {
        $('.NCT27').show();
    }
    else { 
        $('.NCT27').hide();
    }
});

$('#Tax').change(function () {
    if ($('#Tax').is(':checked')) {
        $('.Tax').show();
    }
    else {
        $('.Tax').hide();
    }
});

$('#ProviderId').change(function () {
   // getRetention();
    getPO();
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
        formdata.append("Third_Parties", $('#Third_Parties').is(':checked'));
        formdata.append("Vsr", $('#Vsr_true').is(':checked'));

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


function getRetention() {

    showLoading(labels.processing);
    if ($("#ProviderId").val() != "") {
        var request = $.ajax({
            url: urls.getRetention
            , method: 'POST'
            , data: { providerId: $("#ProviderId").val() }
            , cache: false
        });

        request.done(function (data) {
            if (data) {
                $("#Retention").val("");
                $('.Ret').show();
            }
            else {
                $("#Retention").val("");
                $('.Ret').hide();
            }
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }
    else {
        $("#Retention").val("");
        $('.Ret').hide();
        hideLoading();
    }
}

function getPO() {

    if ($('#ProviderId').val() != "") {

        showLoading(labels.processing);
        $('#poId').html('');
        var model = {
            Cat_ProviderId_FK: $('#ProviderId').val(),
            Cat_CurrencyId_FK: $('#CurrencyId').val(),
            Third_Parties: $('#Third_Parties').is(':checked')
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

                $('#poId').html('');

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
    else if ($('#Third_Parties').is(':checked') && $('#ProviderId').val() != "") {
        showLoading(labels.processing);
        $('#poId').html('');
        var model = {
            Cat_ProviderId_FK: $('#ProviderId').val(),
            Cat_CurrencyId_FK: $('#CurrencyId').val(),
            Third_Parties: $('#Third_Parties').is(':checked')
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
                $('#poId').html('');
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
    else {
        $('#poId').html('');

        $('#poId').append($('<option>', {
            value: ""
            , text: labels.select
        }));
    }
}

function TypeInvoiceChange() {
    let GroupExpenseEnabled = $('#GroupExpenseEnabled').val();

    if (GroupExpenseEnabled === "" || GroupExpenseEnabled === null || GroupExpenseEnabled === 'False')
        return;

    let Complement = $('#Complement_1').is(':checked');
    if (Complement == false)
        return;
    let TypeInvoiceId = $('#TypeInvoiceId').val();
    if (!TypeInvoiceId)
        return;
    GetDefaultExpenseGroup(TypeInvoiceId);
}

function GetDefaultExpenseGroup(TypeInvoiceId) {
   

    showLoading(labels.processing);
    
 

    var request = $.ajax({
        url: urls.GetDefaultExpenseGroup
        , method: "POST"
        , data: { TypeInvoiceId}
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        $('#Cat_ExpenseGroupId').val(data).change();
    
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.anUnexpectedError,
            timer: 6000,
        });
    });
}
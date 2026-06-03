
$(start)

function start() {
    $('#Third_Parties').change();
    $('#National_true').change();
    $('#Tax').change();
    getRetention();
    GetSLCXP();
    $('#Complement_1').change(); 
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
        $('.PanelNational').show();
        $('#PanelFiles').hide();
        $('.PanelExt').hide();
    }
    else {
        $('.PanelExt').show();
        $('#PanelFiles').show();
        $('.PanelNational').hide();
    }
});

$('#Complement_1,#Complement_0,#Complement_2').change(function () {
    getRetention();
    if ($('#Complement_1').is(':checked') || $('#Complement_2').is(':checked')  ) {
        $('.ComplementT').show();
        $('.ComplementTIndirect').show();
        getExpenseAccount();
    }
    else {
        $('.ComplementT').hide();
        $('.ComplementTIndirect').hide();
        //GetIndirect();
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
    getExpenseAccount();
    getRetention();
    if (option.PolicyClass != "1") {
        GetIndirect();
    }
    GetSLCXP(); 
});

//-------------Archivo
$('#xml').change(function () {
    var fileExtension = ['xml'];
    var extension = $(this).val().split('.').pop().toLowerCase();

    let extensionValid = ['xml'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        if (!validateImage(extension, extensionValid)) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.OnlyFile + ": " + extensionValid.join(','),
                timer: 5000,
            });

        } 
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
    var extension = $(this).val().split('.').pop().toLowerCase();
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        if (!validateImage(extension, fileExtension)) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.OnlyFile + ": " + fileExtension.join(','),
                timer: 5000,
            });

        }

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

$('#btnValidMAddFile').click(function () {
    var file = $('#xml')[0].files[0];

    if (file) {
        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file);
        //formdata.append("Amount", $('#Amount').val());
        formdata.append("Provider", $('#ProviderId').val());
        formdata.append("Third_Parties", $('#Third_Parties').is(':checked'));
        //formdata.append("Vsr", $('#Vsr_true').is(':checked'));

        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.ValidCFDI);
        xhr.send(formdata);
        xhr.responseType = "json";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4 && xhr.status == 200) {
                var error = "";
                if (xhr.response) {
                    $("#Amount").val(xhr.response.total);
                    $("#AmountXML").val(xhr.response.total);
                    $.each(xhr.response.Error, function (index, value) {
                        error = error + "<li>" + value + "</li>";
                    });
                    if (error != "")
                        alertModalMD(labels.error, error, "fa fa-check-circle");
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

    if (option.Branch == "True") {
        var length = $("#dtBranchExpense").bootstrapTable('getData').length;

        if (length == 0 && $('#Complement_1').is(':checked')) {
            alertModal(labels.information, 'La sucursal es obligatoria', 'fa fa-times-circle');
            return;
        }
    }


    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#NewComplementInvForm').submit();
});


function getRetention() {

    showLoading(labels.processing);
    if ($('#Complement_1').is(':checked')) {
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
    else {
        $("#Retention").val("");
        $('.Ret').hide();
        hideLoading();
    }
}
 
function GetIndirect() {
    showLoading(labels.processing);
    if ($("#ProviderId").val() != "") {
        var request = $.ajax({
            url: urls.GetIndirect
            , method: 'POST'
            , data: { providerId: $("#ProviderId").val() }
            , cache: false
        });

        request.done(function (data) {
            if (data) {
                $('#Complement_1').attr('checked', 'checked').trigger('change');
                $('label[for="Complement_0"]').hide();
                $('.ComplementTIndirect').show();
            }
            else {
                $('label[for="Complement_0"]').show();
                //$('.ComplementTIndirect').hide();
                if (option.Branch == "True") {
                    if (option.Factura_Productos_Alta != "True") {
                        $('#Complement_1').attr('checked', 'checked').trigger('change');
                        $('label[for="Complement_0"]').hide();
                        $('.ComplementTIndirect').show();
                    }
                    else {
                        $('label[for="Complement_0"]').show();
                        //$('.ComplementTIndirect').hide();
                    }
                }
            }
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }
    else {
        //$('.ComplementTIndirect').hide();
        hideLoading();
    } 
}

function getExpenseAccount() { 
        if ($("#ProviderId").val() != "") {

            showLoading(labels.processing);
            var request = $.ajax({
                url: urls.GetDataExpenseAccount
                , method: 'POST'
                , data: { Id: $("#ProviderId").val() }
                , cache: false
            });

            request.done(function (data) {
                $('#ExpenseAccountId').html('');

                if ($('#Complement_2').is(':checked')) {
                    if ($('#TypeInvoiceId option[value="0"]').length == 0) {
                        $('#TypeInvoiceId').append($('<option>', {
                            value: 0
                            , text: labels.select
                        }));
                    }
                    $('#TypeInvoiceId').val('0').trigger('change');
                    $('#ExpenseAccountId').append($('<option>', {
                        value: 0
                        , text: labels.select
                    }));

                }
                else
                {
                    if ($('#TypeInvoiceId option[value="0"]').length > 0) {
                        $('#TypeInvoiceId option[value="0"]').remove();
                        $('#TypeInvoiceId').trigger('change');
                    }
                }
                  
                $.each(data, function (i, item) {
                    $('#ExpenseAccountId').append($('<option>', {
                        value: item.Cat_AccountId_FK
                        , text: item.Account
                    }));
                });
                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                Alert(labels.failConnectServer, "error");
            });
        }
    
}
  
function GetSLCXP() {
    showLoading(labels.processing);
    $('.PanelProvExt').hide();
    if ($("#ProviderId").val() != "") {
        var request = $.ajax({
            url: urls.GetSLCXP
            , method: 'POST'
            , data: { providerId: $("#ProviderId").val() }
            , cache: false
        });

        request.done(function (data) {
            if (data) { 
                $('.PanelProvExt').show();
            }
            else {   
                $('.PanelProvExt').hide();
            }
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }
    else {
        $('.ComplementTIndirect').hide();
        hideLoading();
    }
}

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


$('#btnBranchAdd').click(function (e) {
    var length = $("#dtBranchExpense").bootstrapTable('getData').length;
    var index = length + 1;
    var row = []

    var CapExpense = 0;

    var data = $('#dtBranchExpense').bootstrapTable('getData');
    $.each(data, function (i, item) {
        CapExpense += item.Expenses;
    });
    $.each($("#BranchOffice option:selected"), function (i, item) {

        CapExpense += parseFloat($('#ExpenseAmount').val());

        row.push({
            BranchOffice: item.text,
            BranchOfficeId: parseInt(item.value),
            Expenses: parseFloat($('#ExpenseAmount').val())
        });
    });


    if (CapExpense > parseFloat($('#Amount').val())) {
        alertModal(labels.information, 'El gasto prorrateado es mayor al total de la factura', 'fa fa-times-circle');
    }
    else {
        if ($('#BranchOfficeId').val() != '') {
            $.each(row, function (i, item) {
                if (!exitsJSON(data, 'BranchOfficeId', item.BranchOfficeId)) {
                    $("#dtBranchExpense").bootstrapTable('insertRow', {
                        index: index,
                        row: item
                    });
                }
                else {
                    alertModal(labels.information, 'Ya existe en la lista', 'fa fa-times-circle')
                }
                index = index + 1;
            });
            SetJson();
        }
    }
});

function ButtonSelectBranchOffice(value, row) {
    return '<button type="button" onclick="DeleteBranchOffice(' + row.BranchOfficeId + ')" class="btn btn-outline-danger btn-xs" >  Eliminar  </button >';
}
function DeleteBranchOffice(Id) {
    $("#dtBranchExpense").bootstrapTable('removeByUniqueId', Id);
    SetJson();
}

function SetJson() {
    var data = $('#dtBranchExpense').bootstrapTable('getData');
    $('#JsonBranchExpense').val("");
    if (data != null && data != "") {
        $('#JsonBranchExpense').val(JSON.stringify(data));
    }
}

function exitsJSON(obj, key, value) {
    for (var i = 0; i < obj.length; i++) {
        var row = obj[i];
        if (row[key] === value)
            return true;
    }
    return false;
}

$('#btnLoadExcel').click(function (e) {
    var file = $('#ReclassInvoices')[0].files[0];

    if (file) {
        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file);

        formdata.append("Expense", $('#TypeInvoiceId').val());
        formdata.append("Amount", $('#Amount').val());

        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.LoadExcelBranch);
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
                        var length = $("#dtBranchExpense").bootstrapTable('getData').length;
                        var index = length + 1;
                        var data = $('#dtBranchExpense').bootstrapTable('getData');
                        $.each(xhr.response.List, function (i, item) {
                            if (!exitsJSON(data, 'BranchOfficeId', item.BranchOfficeId)) {
                                $("#dtBranchExpense").bootstrapTable('insertRow', {
                                    index: index,
                                    row: item
                                });
                            }
                            else {
                                alertModal(labels.information, 'Algunas de la sucursales ya existe en la lista', 'fa fa-times-circle')
                            }
                            index = index + 1;
                        });
                        SetJson();
                    }
                    hideLoading();
                }
                else {
                    alertModal(labels.information, labels.anUnexpectedError, "fa fa-check-circle");
                    hideLoading();
                }

            }
        }
    }

});

$('#ReclassInvoices').change(function (e) {
    var fileExtension = ['xlsx'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
        return false;
    } else {
        var file = this.files[0]
        if (file) {
            $("#FileNameExcel").val(file.name);
        }
    }
});


$('#Amount').change(function (e) {
    $("#dtBranchExpense").bootstrapTable('removeAll');

});
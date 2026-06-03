$(start);
function start() {  
    $('#btnAddItem').click(addItem);
    $("#deleteItem").val('');
    $('.CapTopPay').change(CapTopPay);
}
function addItem() {
    $("#CXPForm").attr("action", urls.CreatePolicy);
    showLoading(labels.processing);
    $("#CXPForm").submit();
}

function totalTextFormatter(data) {
    return '<h6><b>Total</b><h6>';
} 
function sumFormatter(data) {
    field = this.field;
    var total_sum = data.reduce(function (sum, row) {
        var val = row[field].replace("$", "")
        return (sum) + (parseFloat(val.replace(/,/g, "")) || 0);
    }, 0);
    return "<b>$" + total_sum.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString() + "</b>";
}
function sumFormatterTotal(data) {
    field = this.field;
    var index = 0;
    var total_sum = data.reduce(function (sum, row) {

        var valTP = $("#CXPVM_" + index + "__ToPay").val();
        //var valTP = $("#Amount_" + row['InvoiceId']).val();
        index++; 
        return (sum) + (parseFloat(valTP) || 0);
    }, 0);
    $("#Deposit").val(total_sum.toFixed(2));
    return '<b id="TotalToPay">$' + total_sum.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString() + '</b>';
}

function CapTopPay() {
    var sum = 0;
    var Amount = parseFloat(this.dataset.amount)+1;
    var Capt = parseFloat(this.value);
    if ($("#NoLimitCXP").val() == 'False') {
        if (Capt > Amount || Capt < 0) {
            $("#btnSave").hide();
            alertModal(labels.error, "El monto capturado debe ser mayor a $1 pero menor o igual a $" + Amount.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString(), "fa fa-check-circle");
            return;
        }
    }
    else
    {
        if (Capt < 0) {
            $("#btnSave").hide();
            alertModal(labels.error, "El monto capturado debe ser mayor a $1 pero menor", "fa fa-check-circle");
            return;
        }
    }
        $("#btnSave").show();
        $('.CapTopPay').each(function (i, obj) {
            var valTP = obj.value;
            sum += (parseFloat(valTP) || 0);
        });
        $("#BKT_Deposit").val(sum.toFixed(4));
        $("#TotalToPay").empty();
        $("#TotalToPay").append("$" + sum.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString());
  
}
  
$("#btnSave").click(function () {
    //var row = $('#dtInvoiceP').bootstrapTable('getData');
    //$.each(row, function (index, value) {
    //    row[index].ToPay = $("#Amount_" + row[index].InvoiceId).val();
    //});

    $("#btnSave").hide();
    save();
});  

function save() {
    $("#CXPForm").attr("action", urls.ConcilationInvoice);
    showLoading(labels.processing);
    $("#CXPForm").submit();
}

$('#BKT_DateBank').change(function () {
    if ($("#cmbCurrencyId").val() != '1') {
        showLoading(labels.processing);
        var model = {
            Date: $("#BKT_DateBank").val()
            , CurrencyId: $("#cmbCurrencyId").val()
        };
        var request = $.ajax({
            url: urls.GetTC
            , method: "POST"
            , data: model
            , cache: false
        });
        request.done(function (data) {
            $("#BKT_ExchangeRate").val(data);
            hideLoading();
        });
        request.fail(function (jqXHR, textStatus) {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        });
    }
});


$('#BKT_FilePDF').change(function () {
    var fileExtension = ['pdf'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        return false;
    } else {
        var file = $('#BKT_FilePDF')[0].files[0]
        if (file) {
            $("#FileNamePDF").val(file.name);
        }
    }
});
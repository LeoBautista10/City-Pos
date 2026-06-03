$(start);

function start() {
    $("#dtInvoiceCXC").bootstrapTable('uncheckAll');
    $("#btSelectAll").hide();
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
 
$('#dtInvoiceCXC').on('uncheck.bs.table', function (e, row) {
    var sum = parseFloat($("#CliFac").text().replace("$", "").replace(/,/g, ""));
    var val = parseFloat(row.Amount);
    var total = sum - val;
    $("#CliFac").text("$" + total.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString());
}); 

$('#dtInvoiceCXC').on('check.bs.table', function (e, row) {
    var sum = parseFloat($("#CliFac").text().replace("$", "").replace(/,/g, ""));
    var val = parseFloat(row.Amount);
    var total = sum + val;
    $("#CliFac").text("$" + total.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString());
}); 

$('#cmbProviderId').change(function () {
    showLoading(labels.processing);

    var model = { 
        ProviderId: $("#cmbProviderId").val()
    };

    var request = $.ajax({
        url: urls.GetInvoices
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        $('#cmbProviderFacId').find('option').remove();
        $.each(data, function (i, value) {
            if (i == 0) {
                $('#cmbProviderFacId').append($('<option>').text(value.Text).attr({ 'value': value.Value, selected: 'selected' }));
            }
            else
            { $('#cmbProviderFacId').append($('<option>').text(value.Text).attr('value', value.Value)); }
        });
        $('#cmbProviderFacId').trigger("change");
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
    });
});
 
$('#cmbProviderFacId').change(function () {

    if ($('#cmbProviderFacId').val() != '') {
        var textinv = $('#cmbProviderFacId option:selected').text();
        var textar = textinv.split('|');

        if (textar.length == 2)
        {
            var total = parseFloat(textar[1].replace("$", "").replace(/,/g, ""));
            $("#ProvFac").text("$" + total.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString());

        }

    }
});
 
$('#cmbCustomerId').change(function () {
    showLoading(labels.processing);

    var model = {
        CustomerId: $("#cmbCustomerId").val()
    };

    var request = $.ajax({
        url: urls.GetClientInvoices
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        $('#dtInvoiceCXC').bootstrapTable('load', data);
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
    });
});
 
$('#btnSave').click(function () {
    showLoading(labels.processing); 
    var ProvFac = parseFloat($("#ProvFac").text().replace("$", "").replace(/,/g, ""));
    var CliFac = parseFloat($("#CliFac").text().replace("$", "").replace(/,/g, ""));

    if (ProvFac != 0 && CliFac != 0) {
        if ((ProvFac - 1) <= CliFac && (ProvFac + 1) >= CliFac) {
            var Invoice = [];
            $.each($('#dtInvoiceCXC').bootstrapTable('getSelections'), function (key, value) {
                Invoice.push(parseInt(value.InvoiceId));
            });
            $('#InvoiceList').val(Invoice);
            $('#btnSave').hide();
            $('#CXCForm').submit();
        }
        else {
            alertModal(labels.error, labels.FactoringError1, "fa fa-check-circle");
        }
    }
    else
    {
        alertModal(labels.error, labels.SelectFacture, "fa fa-check-circle");
    }
    hideLoading();
}); 
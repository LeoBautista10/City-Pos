'use strict';

var viewModel = "POSCreditPayJoyVM";

var fields = [
    "PhoneNumber",
    "Email",
    "ProspectName"
];

$(start);

function start() {
    var SA_POSId = $(`input[name="Id"]`).val();
    if (SA_POSId.trim().length == 0) return;
    var RetailTypeSaleId = $("#RetailTypeSale").val();
    if (RetailTypeSaleId.indexOf("CREDITO TOTAL") > -1) {
        GetCustomerCreditData(SA_POSId);
    }
}

function GetCustomerCreditData(SA_POSId) {
    const formData = new FormData();
    formData.append("SA_POSId", SA_POSId);
    CRE_POS_RequestData(formData, urls.DatosClienteVenta, function (result) {
        if (result == null) return;
        for (var i = 0; i < fields.length; i++) {
            $(`input[name="` + viewModel + `.` + fields[i] + `"]`).val(result[fields[i]]);
        }
        var TipoAdquisicion = CT_Operation();
        console.log(TipoAdquisicion);
        switch (TipoAdquisicion) {
            case 0:
                $(`label[for="POSCreditPayJoyVM_DownPaymentAmount"]`).text("Pago");
                break;
            case 1:
                $(`label[for="POSCreditPayJoyVM_DownPaymentAmount"]`).text("Pago inicial");
                break;
            default:
                break;
        }
    });
}


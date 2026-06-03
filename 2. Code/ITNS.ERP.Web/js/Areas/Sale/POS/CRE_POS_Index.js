'use strict';

if (dataValues.GenerateTicketId !== "" && dataValues.GenerateTicketId !== null) {
    const formData = new FormData();
    formData.append("Id", dataValues.GenerateTicketId);
    CRE_POS_RequestData(formData, urls.CreditoAsociado, function (result) {
        if (result == null) return;
        if (result.HasAssociatedCredit == false) return;
        if (parseInt(result.RetailTypeSaleId_FK) == 5) { // VTACTOTAL

            window.open(urls.ReciboCompraCreditoTotal, "_CreditoTotal");
            window.open(urls.InstalacionAppsCreditoTotal + "?CreditoId_FK=" + result.CreditoId_FK, "_InstalacionAppsCreditoTotal");

            const formData = new FormData();
            formData.append("Id", result.CreditoId_FK);
            CRE_POS_RequestData(formData, "/Credit/CreditPOS/ContratoEquipo", function (result) { });

        }
    });
}



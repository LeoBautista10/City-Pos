
//$(document).bind('keydown', 'alt+p', selectSave);
$(document).bind('keydown', 'alt+g', selectSave);

function selectSave() {
    switch (dataValues.action) {
        case "Create":
            savePOS();
            break;
        case "AddInvoiceData":
        case "AddAuditData":
        case "Cancel":
        case "Swap":
        case "Return":
            save();
            break;

    }
}
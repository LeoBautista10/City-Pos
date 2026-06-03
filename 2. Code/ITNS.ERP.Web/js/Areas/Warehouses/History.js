


$('#btnSearch').click(function () {

    params.limit = 100;
    params.offset = 0;
    SearchPage(1, GetJsonModel(), 'dtHistory');
   
});



function typeMovementFormatter(value, row, index) {
    const typeId = row.TypeMovementId;
    const operationId = row.OperationId;
    const detailTitle = labels.Detail;
    const IsCounting = row.IsCounting;
    let url = '#';

    switch (typeId) {
        case 1:
        case 22:
            url = `/PickingList/PickingListV2/Detail?Id=${operationId}&Area=PickingList`;
            break;
        case 2:
            url = `/Sales/Invoices/Detail?Id=${operationId}&Area=Sales`;
            break;
        case 3:
            url = `/Purchases/Receptions/Detail?Id=${operationId}&Area=Purchases`;
            break;
        case 4:
            if (IsCounting === true || IsCounting === "true" || IsCounting === "True") {
                url = `/Warehouses/DoInventoryAudit/Articles?Id=${operationId}&Area=Warehouses`;
            }
            
            break;
        case 5:
        case 8:
            return value;
        case 6:
            url = `/Warehouses/DocumentWarehouses/Detail?Id=${operationId}&Area=Warehouses`;
            break;
        case 7:
            url = `/Warehouses/DocumentWarehouses/DetailFromReturnMaterials?Id=${operationId}&Area=Warehouses`;
            break;
        case 9:
            url = `/Warehouses/TransformationMaterials/Detail?Id=${row.Id}&Area=Warehouses`;
            break;
        case 11:
            url = `/Finance/CreditNoteReturn/Detail?Id=${operationId}&Area=Finance`;
            break;
        case 12:
            return value;
        case 13:
            url = `/Sales/Invoices/Detail/${operationId}`;
            break;

            break;

        case 17:
            url = `/Warehouses/MassTransfer/Detail?Id=${operationId}&Area=Warehouses`;
            break;
        case 19:
            return value;
        case 20:
            url = `/Sales/POS/Detail?Id=${operationId}&Area=Sales`;
            break;
        case 21:
            url = `/Warehouses/ConvertProductClearance/Detail?Id=${operationId}&Area=Warehouses`;
            break;

        

        case 14:
            url = `/Purchases/ReceptionByManifiesto/Detail/${operationId}`;
            break;


        default:
            return '';
    }

    return `<a href="${url}" class="btn btn-outline-info btn-xs" title="${detailTitle}" target="_blank">${value}</a>`;
}
//function dateFormatter(value, row, index) {
//    if (!value) return '';

    
//    const timestampMatch = /\/Date\((\d+)\)\//.exec(value);
//    if (!timestampMatch) return '';

//    const date = new Date(parseInt(timestampMatch[1]));

//    const yyyy = date.getFullYear();
//    const mm = String(date.getMonth() + 1).padStart(2, '0');
//    const dd = String(date.getDate()).padStart(2, '0');

//    let hours = date.getHours();
//    const minutes = String(date.getMinutes()).padStart(2, '0');
//    const ampm = hours >= 12 ? 'PM' : 'AM';
//    hours = hours % 12 || 12;

//    return `${yyyy}-${mm}-${dd} ${String(hours).padStart(2, '0')}:${minutes} ${ampm}`;
//}


//function DivisaFormatt(value, row) {
//    if (value == null || isNaN(value)) return "$0.000000";

//    return '$' + Number(value).toLocaleString(undefined, {
//        minimumFractionDigits: 6,
//        maximumFractionDigits: 6
//    });
//}






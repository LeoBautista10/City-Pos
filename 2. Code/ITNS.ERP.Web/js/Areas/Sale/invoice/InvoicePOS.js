'use stric';
$(start1);

function start1() {
    $('#WarehouseId').change(getPosToInvoice);
    $('#DateStart').change(getPosToInvoice);
    $('#DateEnd').change(getPosToInvoice);
/*    $('#dtInvoiceItemPOS').treegrid();*/
}


function getPosToInvoice() {

    const dtInvoiceItemPos = $('#dtInvoiceItemPOS>tbody');
    $('#dtInvoiceItemPOS>tbody>tr').remove();
   
   

    let warehouseId = $('#WarehouseId').val();
    let DateStart = $('#DateStart').val();
    let DateEnd = $('#DateEnd').val();
    let CustomerId = $('#CustomerId').val();

    if (warehouseId === null || warehouseId === "" || warehouseId === undefined)
        return;

    if (CustomerId === null || CustomerId === "" || CustomerId === undefined)
        return;



    if (DateStart === null || DateStart === "" || DateStart === undefined)
        return;

    if (DateEnd === null || DateEnd === "" || DateEnd === undefined)
        return;




    if (dataValues.Action === "Detail" || dataValues.Action === 'Edit')
        return;
    var TypeSale = $('#TypeSale').val();

    if (TypeSale == undefined || TypeSale == null || TypeSale === '')
        return;

    let TaxId = $('#ImpuestoTrasladadoId').val();

    if (TaxId == undefined || TaxId == null || TaxId === '') {
        $('#ImpuestoTrasladadoId').addClass('input-validation-error');
        $('#ImpuestoTrasladadoId').parent()
            .find("span[data-valmsg-for]")
            .removeClass("field-validation-valid")
            .addClass("field-validation-error")
            .text(labels.Required);
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetTicketsToInvoice
        , method: 'POST'
        , data: {
            CustomerId: CustomerId,
            BranchOfficeId: warehouseId,
            DateStart: DateStart,
            DateEnd: DateEnd,
            TaxId
        }
        , cache: false
    });

    request.done(function (data) {
        
        if (data === 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });


            return;
        }

        if (data === 1) {
            hideLoading();
            Swal.fire({
                icon: "info",
                title: "Oops...",
                html: "No hay tickets pendientes por facturar",
                timer: 2000,
            });
            return;
        }

        if (data === 2) {
            hideLoading();
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: "La sucursal no cuenta con impuesto, favor de revisar los datos de la sucursal.",
                timer: 2000,
            });
            return;
        }
        
        dtInvoiceItemPos.append(data);
        //$('#dtInvoiceItemPOS').treegrid();  
        hideLoading();

        //setTimeout(
        //    function () {
                
        //    }, 1000);
        

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });

    });


    
    




}


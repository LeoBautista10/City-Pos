'use stric';
$(start);
var arrLots = [];
function start() {
    $('#btnSearch').click(search);
    $('#btnSaveExitInventory').click(saveExitInventoryManual);

    $('#btnGeneric').html('<i class="fas fa-mobile-alt"></i> Nuevo');

    if (dataValues.SendEmail === "true" || dataValues.SendEmail === "True" && dataValues.InvoiceId !== "0") {
        sendMailInvoice(dataValues.InvoiceId)
    }

    $('#saveModalDate').click(SaveDate);


}

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#FormPickingList').submit();
}

function openModalExitInventory(pickingId) {

  
    Swal.fire({
        title: labels.AreYouSure,
        text: `${labels.Give} ${labels.InventoryExitByManualInvoice}`,
        icon: "warning",
        showCancelButton: true,
        //confirmButtonColor: "#3085d6",
        //cancelButtonColor: "#d33",
        cancelButtonText: labels.cancel,
        confirmButtonText: `${labels.yes}, ${labels.save}`,
        allowOutsideClick: false,
    }).then((result) => {
        console.warn(result)
        if (result.isConfirmed) {
            saveExitInventoryManual(pickingId);
        }
    });


}

function saveExitInventoryManual(PickingId) {

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.ExitInventoryByManualInvoice
        , method: 'POST'
        , data: { PickingId }
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data === 0) {
           
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 3000,
            });
            return;
        }


        Swal.fire({
            icon: "success",
            title: labels.successfullyProcessed,
            timer: 3000,
        }).then((result) => {
            search();
        });

        
        
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 3000,
        });
    });
}



function sendMailInvoice(InvoiceId) {

 

    if (InvoiceId == null || InvoiceId === undefined || InvoiceId === "")
        return;



    



    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.sendInvoiceToEmail
        , method: 'POST'
        , data: { InvoiceId }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.errorSendMail, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        $("#exitInventoryModal").appendTo("body").modal("hide");
        hideLoading();

   
    

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.errorSendMail, 'fa fa-times-circle');
    });
}

function changeStatusInvoiced(PickingId) {

    if (PickingId == null || PickingId === undefined || PickingId === "")
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.changeInvoiced
        , method: 'POST'
        , data: { PickingId }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.errorSendMail, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        
        hideLoading();

        search();


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.errorSendMail, 'fa fa-times-circle');
    });
}

function OpenModalDate(id, dateOrder, folio) {

    
    $("#PickingIdModal").val(id);

   
    $("#lblChangeDateText").text(
        labels.ChangeDateFolio +  " " + folio + " ?"
    );

    if (dateOrder) {
        let d = new Date(dateOrder);

        let year = d.getFullYear();
        let month = String(d.getMonth() + 1).padStart(2, '0');
        let day = String(d.getDate()).padStart(2, '0');

        let formattedDate = `${year}-${month}-${day}`;

        $("#DateModal").val(formattedDate);
    }

    $("#modalOpenDate").appendTo("body").modal("show");
}

function SaveDate() {

    var id = $("#PickingIdModal").val();   
    var date = $("#DateModal").val();      


   
    if (!id || !date) {
        alert("Información incompleta");
        return;
    }

   

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.ChangeDate
        , method: 'POST'
        , data: { PickingId: id, date: date }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.errorSendMail, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        hideLoading();

        search();


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.errorSendMail, 'fa fa-times-circle');
    });

}

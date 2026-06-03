'use strict';
$(start);

function start() {




}

function ClosedReception(Id) {
    var IdPO = Id;
    console.log(IdPO);

  


    Swal.fire({
        icon: "warning",
        title: "Advertencia",
        html: "¿Desea Cerrar el Manifiesto de Entrada?",
        showConfirmButton: true,
        showDenyButton: true,
        showCancelButton: false,
        confirmButtonText: 'Confirmar',
        denyButtonText: 'Denegar',
        cancelButtonText: labels.Cancel,
        focusConfirm: true,
        allowOutsideClick: false,
    }).then((result) => {
        if (result.isConfirmed) {
            var request = $.ajax({
                url: urls.closedReception,
                method: 'POST',
                cache: false,
                data: { IdPO: IdPO }
            });

            request.done(function (data) {
                if (data === 0) {
                    alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                    hideLoading();
                    return;
                }
                window.location.href = urls.Index;
                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
            });
        }
    });
}

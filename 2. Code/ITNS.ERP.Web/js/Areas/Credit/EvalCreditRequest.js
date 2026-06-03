'use strict';

$(start);


function start() {


    $("input").prop("disabled", true);
    $("textarea").prop("disabled", true);

    $("#sqid").prop("disabled", false);
    $("#aprobar-solicitud").prop("disabled", false);
    $("#no-aprobar-solicitud").prop("disabled", false);
    $("#comentarios_aprobacion").prop("disabled", false);


    $("#btnSave").prop("disabled", true);

    $("input[type=radio]").on("click", function(){
        var id = $(this).attr("id");
        $("#btnSave").prop("disabled", false);
        switch(parseInt($(this).val())) {
            case 0:
                $("label").removeClass("btn-success text-white").removeClass("btn-danger text-white");
                $(`label[for="` + id + `"]`).addClass("btn-danger text-white");    

                Swal.fire({
                    title: "Crédito Total",
                    text: "¿Rechazar solicitud de crédito?",
                    icon: "warning",
                    showCancelButton: true,
                    confirmButtonColor: "green",
                    cancelButtonColor: "#d33",
                    confirmButtonText: "Rechazar solicitud",
                    cancelButtonText: "Cerrar",
                    reverseButtons: true
                }).then((result) => {
                    if (result.isConfirmed) {
                        if(checkData()) {
                            $("#frmSolicitud").submit();
                        }
                        
                    }
                });    


                break;
            case 1:
                $("label").removeClass("btn-success text-white").removeClass("btn-danger text-white");
                $(`label[for="` + id + `"]`).addClass("btn-success text-white");    


                Swal.fire({
                    title: "Crédito Total",
                    text: "Esto generará un crédito para este cliente.",
                    icon: "success",
                    showCancelButton: true,
                    confirmButtonColor: "green",
                    cancelButtonColor: "#d33",
                    confirmButtonText: "Generar crédito",
                    cancelButtonText: "Cerrar",
                    reverseButtons: true
                }).then((result) => {
                    if (result.isConfirmed) {
                        $("#frmSolicitud").submit();
                    }
                });    
                break;
        }
    });
}

function mensaje_error(mensaje) {
    Swal.fire({
        icon: "error",
        title: "Crédito Total",
        html: mensaje,
        allowOutsideClick: false,
    });

}

function checkData() {
    var Aprobacion = $("input[name='aprobacion']:checked").val();
    if (Aprobacion == undefined) {
        mensaje_error ("Se requiere aprobación / no aprobación.");
        return false;
    }

    

    var Comentarios = $("#comentarios_aprobacion").val();
    if (Comentarios.trim().length == 0) {
        mensaje_error ("Comentarios son requeridos.");
        return false;
    }

    return true;
}



async function RequestApproval(formData) {
    const response = await fetch(URL.ApprovalRequest, {
        method: "POST",
        body: formData,
    });
    const result = await response.json();
    return result;
}



'use strict';

$(start);


function start() {


    $("input[type=radio]").on("click", function(){
        var id = $(this).attr("id");
        console.log($(this).val());
        switch(parseInt($(this).val())) {
            case 0:
                $("label").removeClass("btn-success text-white").removeClass("btn-danger text-white");
                $(`label[for="` + id + `"]`).addClass("btn-danger text-white");    
                break;
            case 1:
                $("label").removeClass("btn-success text-white").removeClass("btn-danger text-white");
                $(`label[for="` + id + `"]`).addClass("btn-success text-white");    
            break;
        }
    });


    $("#btnSave").on("click", function () {
        if (checkData()) {
            SendData();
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
    var Comentarios = $("#comentarios_aprobacion").val();
    if (Comentarios.trim().length == 0) {
        mensaje_error ("Comentarios son requeridos.");
        return false;
    }
    var Aprobacion = $("input[name='aprobacion']:checked").val();
    if (Aprobacion == undefined) {
        mensaje_error ("Se requiere aprobación / no aprobación.");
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


function SendData() {


    showLoading(Resource.Processing);

    const formData = new FormData();

    var SolicitudId = $("#SolicitudId").val();
    var Comentarios = $("#comentarios_aprobacion").val();
    var Aprobacion = $("input[name='aprobacion']:checked").val();

    formData.append("SolicitudId", SolicitudId);
    formData.append("Comentarios", Comentarios);
    formData.append("Aprobacion", Aprobacion);

    RequestApproval(formData).then(result => {
        hideLoading();
        if (result.status == "success") {
            document.location = URL.Index;
        } else {
            mensaje_error(Resource.AnUnexpectedError);
        }
    });

}


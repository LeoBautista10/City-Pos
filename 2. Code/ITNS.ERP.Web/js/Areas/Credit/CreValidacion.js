var _MensajeRequeridos = `Se requieren los campos marcados con <span style='color:red;'>*</span>.`;

function CT_CheckRequired() {
    var result = true;
    var arr = document.querySelectorAll('.required');
    for (var i = 0; i < arr.length; i++) {
        var e = arr[i];
        if (e != undefined) {
            CT_ClearValidationMessage(e.id);
            var _val = e.value;
            if (_val.trim().length === 0) {
                result = false;
                CT_ShowValidationMessage(e.id, "Se requiere un valor.");
            }
            var max = e.getAttribute("max");
            var min = e.getAttribute("min");
            if (min != undefined || max != undefined) {
                var value = parseFloat(_val);
                if (isNaN(value)) {
                    result = false;
                    CT_ShowValidationMessage(e.id, "Se requiere un valor.");
                }
                if (value < parseFloat(min)) {
                    result = false;
                    CT_ShowValidationMessage(e.id, "El valor mínimo requerido es " + min);
                }
                if (max != undefined) {
                    if (value > parseFloat(max)) {
                        result = false;
                        CT_ShowValidationMessage(e.id, "El valor máximo permitido es " + max);
                    }
                }
            }
        }
    }
    return result;
}

function CT_ShowValidationMessage(id, msg) {
    $(`label[for="` + id + `"]`).addClass("text-danger");
    $(`span[data-valmsg-for="` + id + `"]`).html(msg).addClass("text-danger").show();
}

function CT_ClearValidationMessage(id) {
    $(`label[for="` + id + `"]`).removeClass("text-danger");
    $(`span[data-valmsg-for="` + id + `"]`).html("").removeClass("text-danger").show();
}

function CT_SetFocus(e) {
    $(`label[for="` + e.id + `"]`).addClass("text-danger");
    $(e).focus();
}

function CT_Mensaje_Error(mensaje) {
    if (mensaje == null) {
        mensaje = _MensajeRequeridos;
    }
    Swal.fire({
        icon: "warning",
        title: "Validación",
        html: mensaje,
        allowOutsideClick: false,
    });
}


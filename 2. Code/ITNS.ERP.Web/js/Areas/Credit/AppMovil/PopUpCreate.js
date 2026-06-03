'use strict';
$(function () {

    $("#btnGeneric")
        .html('<i class="fas fa-paper-plane"></i> ' + labels.send);
    tinymce.init({
        selector: "#MensajeDetalle"
        , plugins: [
            "lists link  preview searchreplace fullscreen table paste textcolor autoresize",
            "pagebreak searchreplace visualblocks code fullscreen"
        ]
        , toolbar: "undo redo | styleselect | bold italic | forecolor backcolor | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | pagebreak link  preview"
        , autoresize_max_height: 450
        , autoresize_min_height: 260
        , readonly: false
    });

    $("input[name='Filtro']").on("change", function () {
        $("#Telefono").val("");
        $("#CreditoId_FK").val("");
    });

    $("#Telefono").on("input", function () {
        if ($(this).val().length > 0) {
            $("input[name='Filtro']").prop("checked", false);
            $("#CreditoId_FK").val("");
        }
    });

    $("#CreditoId_FK").on("input", function () {
        if ($(this).val().length > 0) {
            $("input[name='Filtro']").prop("checked", false);
            $("#Telefono").val("");
        }
    });
    $("#btnGeneric").click(function () {
        showLoading(labels.processing+"...");
        $("#btnGeneric").hide();
        SendPopUp();
    });

});

function convertToBase64AndPreview(event) {
    var input = event.target;
    if (input.files && input.files[0]) {
        var file = input.files[0];
        var validTypes = ["image/jpeg", "image/jpg"];
        var maxSizeInBytes = 5 * 1024 * 1024;

        if (!validTypes.includes(file.type)) {
            Swal.fire({
                icon: 'error',
                title: 'Archivo inválido',
                text: 'Solo se permiten imágenes JPEG o JPG.',
            });
            input.value = "";
            return;
        }

        if (file.size > maxSizeInBytes) {
            Swal.fire({
                icon: 'warning',
                title: 'Archivo muy grande',
                text: 'Archivo: ' + file.name + ' rebasa el peso permitido (5MB).',
            });
            input.value = "";
            var preview = document.getElementById('imagePreview');
            preview.src = "";
            preview.style.display = "none";

            document.getElementById('ImagenBase64').value = "";
            document.getElementById('MimeType').value = "";

            return;
        }


        var reader = new FileReader();
        reader.onload = function (e) {
            var result = e.target.result;
            var preview = document.getElementById('imagePreview');
            preview.src = result;
            preview.style.display = 'block';

            var mimeType = result.substring(result.indexOf(":") + 1, result.indexOf(";"));
            var base64String = result.split(',')[1];

            document.getElementById('ImagenBase64').value = base64String;
            document.getElementById('MimeType').value = mimeType;
        };

        reader.readAsDataURL(file);
    }
}

function SendPopUp() {
    var form = document.getElementById("AppMovilPopUpCreateForm");
    var formData = new FormData(form);
    var request = $.ajax({
        url: labels.urlSend,
        method: 'POST',
        cache: false,
        data: formData,
        processData: false, 
        contentType: false   
    });

    request.done(function (response) {
        hideLoading();
        $("#btnGeneric").show();

        if (response == 0) {
            SwalError("Por favor, registra primero la plantilla antes de enviar el Pop-Up.");
        }
        if (response == 1) {
            SwalError("Debes llenar al menos uno de los siguientes campos: Teléfono, Número de crédito o seleccionar una opción de estatus de crédito.");
        }
        if (response == 2) {
            SwalError("El número de crédito no existe o no está activo en tiempo o en retraso.");
        }
        if (response == 3) {
            SwalError("No se encontró un crédito con ese número de teléfono o no está activo en tiempo o en retraso.");
        }
        if (response == 4) {
            SwalError("No se encontraron créditos con el estatus seleccionado.");
        }
        if (response == 10 ) {
            ShowAppSuccess("Mensaje enviado al App. El cliente visualizara el mensaje una ocasión al momento de abrir el app.");

        }
    }); 
    request.fail(function (jqXHR, textStatus, errorThrown) {
        hideLoading();
        $("#btnGeneric").show();
        SwalError(labels.anUnexpectedError);
    });


}


function SwalError(message) {
    Swal.fire({
        icon: 'error',
        title: 'Error',
        html: message,
        allowOutsideClick: false,
        animation: false,
    });
}
function ShowAppSuccess(message) {
    Swal.fire({
        icon: 'success',
        title: 'Mensaje Enviado',
        html: message,
        allowOutsideClick: false,
        animation: false,
    });
}




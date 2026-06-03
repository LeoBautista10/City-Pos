'use strict';
$(document).ready(function () {
    $(document).on("change", "input[type=radio][name^='Activo_']", function () {
        var id = $(this).data("id");
        var activo = $(this).val() === "True";

        $.ajax({
            url: '/Credit/ServicesStatus/Status',
            type: "POST",
            data: {
                id: id,
                activo: activo,
            },
            success: function (response) {
                if (response.success) {
                    console.log("Parámetro actualizado:", response);
                } else {
                    alert("No se pudo actualizar el estado: " + response.message);
                }
            },
            error: function () {
                alert("Error al comunicarse con el servidor.");
            }
        });
    });
});





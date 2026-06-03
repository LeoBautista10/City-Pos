

window.onload = function () {

    async function buscar_cliente() {
        var frm = document.getElementById("frmCliente");
        formData = new FormData(frm);
        var result = await CRE_Request_Data_POS(formData, frm.getAttribute("action"));
        if (result.error != null || result.Cliente.Id == "" || result.Credito.Id == null) {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "No hay información para mostrar.",
                allowOutsideClick: false,
                animation: false,
            });
        }
        display(result);
    }

    function display(data) {
        let object_props = [];
        Object.keys(data).forEach(key => {
            if (Array.isArray(data[key])) {
            } else if (data[key] instanceof Set) {
            } else if (data[key] instanceof Map) {
            } else {
                object_props[key] = data[key];
                display_data(key, data[key]);
            }
        });
    }

    function display_data(objectName, data) {
        for (const prop in data) {
            td = document.querySelector(`td[display="${objectName}.${prop}"]`);
            if (td != null) {
                var value = data[prop];
                td.textContent = value;
            }
        }
    }

    function confrmar_generar_credito() {
        Swal.fire({
            icon: "warning",
            title: "Crédito Total",
            html: "Esto generará un nuevo crédito Pre-Autorizado con los datos proporcionados. ¿Continuar?",
            allowOutsideClick: false,
            animation: false,
            showCancelButton: true,
            confirmButtonText: "Guardar",
            confirmButtonColor: "green",
            cancelButtonColor: "#d33",
        }).then((result) => {
            if (result.isConfirmed) {
                generar_credito();
            }
        });
    }

    function generar_credito() {
        Swal.fire({
            icon: "success",
            title: "Crédito Total",
            html: "Se generó el crédito Pre-Autorizado 7320 con los datos proporcionados.",
            allowOutsideClick: false,
            animation: false,
        });
    }

    $("#btnSave").on("click", confrmar_generar_credito);
    $("#btnSearch").on("click", buscar_cliente);

}

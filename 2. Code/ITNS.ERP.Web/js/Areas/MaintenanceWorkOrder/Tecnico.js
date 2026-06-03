const technicianContainer = document.getElementById("technicianList");

function toggleTechnician(btn) {

    const row = btn.closest("tr");
    const activeInput = row.querySelector(".tech-active");
    const isExisting = row.querySelector(".is-existing").value === "true";

    if (!isExisting) {
        row.remove();
        reindexRows();
        asignarPrincipalAutomatico();
        return;
    }

    let isActive = activeInput.value === "True";

  
    const statusBtn = Array.from(row.querySelectorAll("button"))
        .find(b => b !== btn);

    if (!statusBtn) return; 

    if (isActive) {

        const isPrincipal = row.querySelector(".tech-principal").value === "True";

        if (isPrincipal) {
            Swal.fire({
                icon: 'warning',
                title: 'Acción no permitida',
                text: 'Primero quite el principal antes de desactivar este técnico'
            });
            return;
        }

        activeInput.value = "False";

        btn.innerHTML = `<i class="fa fa-check"></i>`;
        btn.classList.remove("btn-outline-danger");
        btn.classList.add("btn-outline-success");

        
        statusBtn.classList.remove("btn-success");
        statusBtn.classList.add("btn-secondary");
        statusBtn.textContent = "Inactivo";

        row.classList.add("table-secondary");

    } else {

        activeInput.value = "True";

        btn.innerHTML = `<i class="fa fa-trash"></i>`;
        btn.classList.remove("btn-outline-success");
        btn.classList.add("btn-outline-danger");

      
        statusBtn.classList.remove("btn-secondary");
        statusBtn.classList.add("btn-success");
        statusBtn.textContent = "Activo";

        row.classList.remove("table-secondary");
    }

    asignarPrincipalAutomatico();
}
function addTechnician() {

    const select = document.getElementById("TechnicianId");
    if (!select || !select.value) return;

    const id = select.value;
    const text = select.options[select.selectedIndex]?.text || "";

    const container = document.getElementById("technicianList");
    let table = container.querySelector("table");

    if (!table) {
        container.innerHTML = "";

        table = document.createElement("table");
        table.className = "table table-sm table-hover align-middle";

        table.innerHTML = `
            <thead class="table-dark">
                <tr>
                    <th>#</th>
                    <th>Técnico</th>
                    <th class="text-center">Principal</th>
                    <th class="text-center">Estado</th>
                    <th class="text-center">Acción</th>
                    <th class="text-center">Tiempo</th>
                    <th class="text-center">Finalización</th>
                </tr>
            </thead>
            <tbody></tbody>
        `;

        container.appendChild(table);
    }

    const tbody = table.querySelector("tbody");

   
    if (tbody.querySelector(`tr[data-id='${id}']`)) {
        showTechError("Este técnico ya está agregado");
        return;
    }

    const rows = tbody.querySelectorAll("tr");
    const index = rows.length;


    const existePrincipalActivo = Array.from(rows).some(r =>
        r.querySelector(".tech-principal")?.value === "True" &&
        r.querySelector(".tech-active")?.value === "True"
    );

    const isFirst = !existePrincipalActivo;

    const row = document.createElement("tr");
    row.dataset.id = id;

    row.innerHTML = `
    <td class="text-center align-middle">${index + 1}</td>

    <td class="align-middle">${text}</td>

   <td class="text-center align-middle">
    <div class="form-check form-switch d-flex justify-content-center m-0">
        <input class="form-check-input principal-check"
               type="checkbox"
               ${isFirst ? "checked" : ""}>
    </div>
  </td>

   <td class="text-center align-middle">
    <span class="btn btn-success"
          style="font-size:12px; padding:2px 8px;">
        Activo
    </span>
   </td>

    <td class="text-center align-middle">
        <button type="button"
                class="btn btn-sm btn-outline-danger"
                onclick="toggleTechnician(this)">
            <i class="fa fa-trash"></i>
        </button>
    </td>

    <td style="display:none;">
        <input type="hidden" name="ListTechnicians[${index}].TechnicianId" value="${id}" />
        <input type="hidden" name="ListTechnicians[${index}].Active" value="True" class="tech-active" />
        <input type="hidden" name="ListTechnicians[${index}].IsPrincipal" value="${isFirst ? "True" : "False"}" class="tech-principal" />

      
        <input type="hidden" class="is-existing" value="false" />
    </td>

    <td class="text-center align-middle">
   
    </td>
    <td class="text-center align-middle">

    </td>

`;
    tbody.appendChild(row);

   
    if (isFirst) {
        limpiarPrincipal();
        asignarPrincipal(row);
    }
}

$(document).on("change", ".principal-check", function () {

    const row = $(this).closest("tr");
    const activo = row.find(".tech-active").val() === "True";
    const checked = $(this).is(":checked");

    if (checked && !activo) {
        Swal.fire({
            icon: 'warning',
            title: 'Acción no permitida',
            text: 'Solo técnicos activos pueden ser principal'
        });

        $(this).prop("checked", false);
        return;
    }

    if (checked) {
        limpiarPrincipal();
        asignarPrincipal(row[0]);
    } else {
        row.find(".tech-principal").val("False");
        row.removeClass("principal-row");

        asignarPrincipalAutomatico();
    }
});

function limpiarPrincipal() {
    $("#technicianList .principal-check").prop("checked", false);
    $("#technicianList .tech-principal").val("False");
    $("#technicianList tbody tr").removeClass("principal-row");
}

function asignarPrincipal(row) {
    row.querySelector(".principal-check").checked = true;
    row.querySelector(".tech-principal").value = "True";
    row.classList.add("principal-row");
}


function asignarPrincipalAutomatico() {

    const rows = document.querySelectorAll("#technicianList tbody tr");

    let existePrincipal = false;

    rows.forEach(r => {
        if (r.querySelector(".tech-principal").value === "True" &&
            r.querySelector(".tech-active").value === "True") {
            existePrincipal = true;
        }
    });

    if (!existePrincipal && rows.length > 0) {

        for (let r of rows) {
            if (r.querySelector(".tech-active").value === "True") {
                limpiarPrincipal();
                asignarPrincipal(r);
                break;
            }
        }
    }
}

function reindexRows() {
    const rows = document.querySelectorAll("#technicianList tbody tr");

    rows.forEach((row, index) => {

        row.children[0].textContent = index + 1;

        row.querySelectorAll("input[name]").forEach(input => {

            if (input.name.includes("TechnicianId"))
                input.name = `ListTechnicians[${index}].TechnicianId`;

            if (input.name.includes("Active"))
                input.name = `ListTechnicians[${index}].Active`;

            if (input.name.includes("IsPrincipal"))
                input.name = `ListTechnicians[${index}].IsPrincipal`;
        });
    });
}

function showTechError(message) {
    const errorDiv = document.getElementById("techError");
    errorDiv.textContent = message;
    errorDiv.style.display = "block";

    setTimeout(() => {
        errorDiv.style.display = "none";
    }, 3000);
}

function validarPrincipal() {

    const rows = document.querySelectorAll("#technicianList tbody tr");

    let hayPrincipal = false;
    let principalActivo = false;

    rows.forEach(r => {
        const isPrincipal = r.querySelector(".tech-principal")?.value === "True";
        const isActive = r.querySelector(".tech-active")?.value === "True";

        if (isPrincipal) {
            hayPrincipal = true;
            if (isActive) principalActivo = true;
        }
    });

    if (!hayPrincipal) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: 'Debe seleccionar un técnico principal antes de guardar'
        });
        return false;
    }

    if (!principalActivo) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: 'El técnico principal debe estar activo'
        });
        return false;
    }

    return true;
}
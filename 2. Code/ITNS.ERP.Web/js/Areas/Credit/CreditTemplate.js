'use strict';


var _plazo_actual = -1;
var _interes_actual = -1;
var _enganche_actual = -1;


$(start);

function start() {
    $('#btnSave').click(save);
    $('#btnNewDeadline').click(showModalDeadline);
    $('#btnAddDeadline').click(addDeadline);
}

function showModalDeadline() {
    _plazo_actual = -1;
    $('#PlazoInteresOrdinarioAnual').val('');
    $('#PlazoSemanas').val('');
    $('#modalTemplatePlazo').appendTo('body').modal('show');
}

function save() {

    var rango = 0;
    var result = true;
    var _mensaje_error = "";

    rango = validar_requeridos();
    if (rango != 0) {
        _mensaje_error += "Los datos marcados con * son requeridos.<br/>";
        result = false;
    }


    if (!validar_plazos()) {
        _mensaje_error += "Se requiere configurar por lo menos un plazo.<br/>";
        result = false;
    }

    if (!result) {
        mensaje_error(_mensaje_error);
        return;
    }

    if (result) {
        DatosPlazos();
        showLoading("Procesando...");
        $("#btnSubmitForm").click();
    }
}




function EditarPlazo(id) {
    _plazo_actual = id;
    var obj = document.getElementById('Plazos[' + id + ']_Semanas');
    $('#PlazoSemanas').val(obj.value);
    obj = document.getElementById('Plazos[' + id + ']_Interes');
    $('#PlazoInteresOrdinarioAnual').val(obj.value);
    $('#modalTemplatePlazo').appendTo('body').modal('show');
}

function EliminarPlazo(id) {
    var obj = document.querySelector(`tr[data-ref="${id}"]`);
    if (obj != null) {
        obj.remove();
    }
}



function addDeadline() {

    if (_plazo_actual == -1) {

        var plazo = $('#PlazoSemanas').val().trim();

        if (isNaN(plazo)) {
            mensaje_error("El valor debe ser numérico.");
            return;
        }

        if (parseInt(plazo) < 1) {
            mensaje_error("El valor debe ser igual o mayor a 1.");
            return;
        }


        if (ExisteItem($('#PlazoSemanas').val(), 'plazo')) {
            ItemDuplicado();
            return;
        }


        var c = 0;
        var items = $(".tr-rango-plazo");
        if (items != undefined) {
            c = items.length;
        }


        var html = '';
        html += `<tr class="tr-rango-plazo" data-ref="` + c + `">`;
        html += `
        <td>
            <input class="semanas_value form-control form-control-plazo text-right text-end" type="number" name="Plazos[` + c + `].Semanas" id="Plazos[` + c + `]_Semanas" value="` + $('#PlazoSemanas').val() + `" min="0" onblur="CheckValue(this)" required/>
            <span data-valmsg-for="Plazos[` + c + `]_Semanas"></span>
            <input class="id_value" type="hidden" name="Plazos[` + c + `].Id" value="-1" />
            <input class="template_value" type="hidden" name="Plazos[` + c + `].TemplateCreditoId_FK" value="0" />
        </td>
        <td>
            <input class="interes_value form-control form-control-plazo text-right text-end" type="number" name="Plazos[` + c + `].Interes" id="Plazos[` + c + `]_Interes" value="` + $('#PlazoInteresOrdinarioAnual').val() + `" min="0" onblur="CheckValue(this)" required/>
        </td>
        <td class="text-right text-end">
            <a href="javascript:;" class="btn btn-sm btn-primary" onclick="EditarPlazo(` + c + `)">Modificar</a>
            <a href="javascript:;" class="btn btn-sm btn-danger" onclick="EliminarPlazo(` + c + `)">Eliminar</a>
        </td>
        `;
        html += `</tr>`;

        $("#tabla-plazos tbody").append(html);

        validar_plazos();

    } else {
        var obj = document.getElementById('Plazos[' + _plazo_actual + ']_Semanas');
        obj.value = $('#PlazoSemanas').val().trim();
        var obj = document.getElementById('Plazos[' + _plazo_actual + ']_Interes');
        obj.value = $('#PlazoInteresOrdinarioAnual').val().trim();
    }

}





function CheckValue(e) {

    let result = true;

    $(e).removeClass("border border-danger");
    $(`span[data-valmsg-for="` + e.id + `"]`).html("").removeClass("text-danger");


    var _val = e.value;
    if (_val == '') {
        $(e).addClass("border border-danger");
        showValidationMessage(e.id, "Se requiere un valor");
        result = false;
    }

    var max = parseFloat(e.getAttribute("max"));
    var min = parseFloat(e.getAttribute("min"));

    var o = {
        id: e.id,
        min: min,
        max: max
    };


    var value = parseFloat(_val);

    if (isNaN(value)) {
        $(e).addClass("border border-danger");
        showValidationMessage(e.id, "Se requiere un valor");
        result = false;
    }

    if (value < min) {
        $(e).addClass("border border-danger");
        showValidationMessage(e.id, "El valor mínimo es " + min);
        result = false;
    }

    if (max == null)
        result = true;

    if (value > max) {
        $(e).addClass("border border-danger");
        showValidationMessage(e.id, "El valor maximo es " + max);
        result = false;
    }

    return result;
}

function CheckLength(e) {
    $(e).removeClass("border border-danger");
    $(`span[data-valmsg-for="` + e.id + `"]`).html("").removeClass("text-danger");

    if ($(e).val() == '') {
        $(e).addClass("border border-danger");
        showValidationMessage(e.id, "Se requiere un valor");
        return false;
    }
    return true;
}


function VerificarPlazo(e) {

    $("#btnAddDeadline").prop("disabled", true).addClass("disabled");

    var valid = CheckValue(e);

    if (valid)
        $("#btnAddDeadline").prop("disabled", false).removeClass("disabled");

}




function showValidationMessage(id, msg) {
    $(`span[data-valmsg-for="` + id + `"]`).html(msg).addClass("text-danger").show();
}

function clearValidationMessage(id) {
    $(`span[data-valmsg-for="` + id + `"]`).html("").removeClass("text-danger").show();
}

function ExisteItem(text, tipo) {
    var result = false;
    text = text.trim().toUpperCase();
    $("." + tipo).each(function (index) {
        var item = $(this).val().trim().toUpperCase();
        if (item == text) {
            result = true;
        }
    });
    return result;
}

function ItemDuplicado() {
    Swal.fire({
        icon: "warning",
        title: "Validación",
        html: "Ya hay un plazo con esos valores.",
        allowOutsideClick: false,
    });

}

function mensaje_error(mensaje) {
    Swal.fire({
        icon: "warning",
        title: "Validación",
        html: mensaje,
        allowOutsideClick: false,
    });
}

function validar_requeridos() {
    var result = 0;

    $(".required").each(function () {
        $(this).removeClass("border border-danger");
        $(`span[data-valmsg-for="` + this.id + `"]`).html("").removeClass("text-danger");
    });




    $(".required").each(function () {

        if (!$.trim($(this).val())) {
            CheckValue(this);
            result++;
        }
    });
    return result;
}

function validar_plazos() {
    $('.card-plazos').removeClass("border border-danger");
    var plazos = document.querySelector("#tabla-plazos > tbody > tr.tr-rango-plazo");
    if (plazos == null) {
        $('.card-plazos').addClass("border border-danger");
    }


    var b_plazos = true;
    $(".form-control-plazo").each(function () {

        if ($.trim($(this).val()) == '') {
            b_plazos = false;
        }
    });

    if (!b_plazos) {
        $('.card-plazos').addClass("border border-danger");
    }

    return plazos != null && b_plazos;

}

function validar_plazosB() {

    var b_plazos = true;

    $('.card-plazos').removeClass("border border-danger");

    var plazos =  document.getElementById("plazos-container");
    if (plazos.innerHTML == '') {
        $('.card-plazos').addClass("border border-danger");
            b_plazos = false;
    }

    if (!b_plazos) {
        $('.card-plazos').addClass("border border-danger");
    }

    return plazos != null && b_plazos;

}

    function DatosPlazos() {

        let data = [];

        let id = document.querySelectorAll(`.id_value`);
        let templates = document.querySelectorAll(`.template_value`);
        let semanas = document.querySelectorAll(`.semanas_value`);
        //let enganche = document.querySelectorAll(`.enganche_value`);
        let interes = document.querySelectorAll(`.interes_value`);

        for (var i = 0; i < semanas.length; i++) {
            data.push({
                Id: parseFloat(id[i].value),
                Template: parseFloat(templates[i].value),
                Semanas: parseFloat(semanas[i].value),
                //Enganche: parseFloat(enganche[i].value),
                Interes: parseFloat(interes[i].value)
            })
        }



        let idx = -1;
        let data_container = document.getElementById("detalle-plazos");

        data_container.innerHTML = "";
        data.forEach(element => {
            idx++;
            data_container.innerHTML += `<input type="hidden" name="Plazos[${idx}].Id" value="${element.Id}" />`;
            data_container.innerHTML += `<input type="hidden" name="Plazos[${idx}].TemplateCreditoId_FK" value="${element.Template}" />`;
            data_container.innerHTML += `<input type="hidden" name="Plazos[${idx}].Semanas" value="${element.Semanas}" />`;
            //data_container.innerHTML += `<input type="hidden" name="Plazos[${i}].Enganche" value="${element.Enganche}" />`;
            data_container.innerHTML += `<input type="hidden" name="Plazos[${idx}].Interes" value="${element.Interes}" />`;

        });

    }


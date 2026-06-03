'use strict';


var _plazo_actual = -1;
var _comision_actual = -1;
var _interes_actual = -1;


$(start);

function start() {
    $('#btnGeneric').text("Guardar").addClass("btn btn-outline-success btn-xs").removeClass("btn-outline-info").click(save);
    $('#btnNewRange').click(showModalBureauRange);
    $('#btnAddRange').click(addBeauruRange);
    $('#btnNewDeadline').click(showModalDeadline);
    $('#btnAddDeadline').click(addDeadline);
    $('#btnNewCommission').click(showModalComission);
    $('#btnAddCommission').click(addComission);
    $('#TipoCredito').on("change", function () {
        TipoCredito($(this).val())
    });
    $('#TipoCredito').val(_tipoProducto).change();
    CheckRange();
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
        _mensaje_error += "Se requiere la definición de plazos y por lo menos un plazo activo.<br/>";
        result = false;
    }

    rango = CheckRange();
    if (rango != 0) {
        _mensaje_error += "Los rangos del buró de crédito son incorrectos.<br/>";
        result = false;
    }

    if (!result) {
        mensaje_error(_mensaje_error);
        return;
    }

    if (result) {
        $("#btnSubmitProduct").click();
    }
}

function showModalBureauRange() {
    $('#RangoBuroNombre').val('');
    $('#RangoBuroCalifMin').val('');
    $('#RangoBuroCalifMax').val('');
    $('#RangoBuroMaxCredito').val('');
    $('#modalRangoBuroCredito').appendTo('body').modal('show');
}

function addBeauruRange() {


    if (ExisteItem($('#RangoBuroNombre').val(), 'rango-buro')) {
        ItemDuplicado();
        return;
    }

    var c = 0;
    var items = $(".tr-rango-buro");
    if (items != undefined) {
        c = items.length;
    }


    var html = '';
    html += `<tr class="tr-rango-buro" data-ref="` + c + `">`;
    html += `
    <td>
        <input class="form-control rango-buro" type="text" name="RangosBuro[` + c + `].Nombre" value="` + $('#RangoBuroNombre').val() + `"/>
        <input type="hidden" name="RangosBuro[` + c + `].Id" value="-1" />
        <input type="hidden" name="RangosBuro[` + c + `].ProductoId_FK" value="0" />
    </td>
    `;

    html += `;
    <td>
        <input class="form-control text-right" type="number" name="RangosBuro[` + c + `].CalifMin" value="` + $('#RangoBuroCalifMin').val() + `"/>
    </td>
    <td>
        <input class="form-control text-right" type="number" name="RangosBuro[` + c + `].CalifMax" value="` + $('#RangoBuroCalifMax').val() + `" />
    </td>
    <td>
        <input class="form-control text-right" type="number" name="RangosBuro[` + c + `].MaxCredito" value="` + $('#RangoBuroMaxCredito').val() + `" />
    </td>
    `;
    html += `</tr>`;

    $("#tabla-rango-buro tbody").append(html);
}


function EditarComision(id) {
    _comision_actual = id;
    var obj_nombre = document.getElementById('Comisiones[' + id + ']_Nombre');
    var obj_costo = document.getElementById('Comisiones[' + id + ']_Costo');

    $('#ComisionNombre').val(obj_nombre.value);
    $('#ComisionCosto').val(obj_costo.value);
    $('#modalProductoComision').appendTo('body').modal('show');

}


function EditarPlazo(id) {
    _plazo_actual = id;
    var obj = document.getElementById('Plazos[' + id + ']_SemanasPlazo');
    $('#PlazoSemanas').val(obj.value);
    obj = document.getElementById('Plazos[' + id + ']_InteresOrdinarioAnual');
    $('#PlazoInteresOrdinarioAnual').val(obj.value);
    $('#modalProductoPlazo').appendTo('body').modal('show');
}


function showModalDeadline() {
    _plazo_actual = -1;
    $('#PlazoNombre').val('');
    $('#PlazoSemanas').val('');
    $('#modalProductoPlazo').appendTo('body').modal('show');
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
            <input class="form-control plazo text-right" type="number" name="Plazos[` + c + `].SemanasPlazo" id="Plazos[` + c + `]_SemanasPlazo" value="` + $('#PlazoSemanas').val() + `" min="0" onblur="CheckValue(this)"/>
            <span data-valmsg-for="Plazos[` + c + `]_SemanasPlazo"></span>
            <input type="hidden" name="Plazos[` + c + `].Id" value="-1" />
            <input type="hidden" name="Plazos[` + c + `].ProductoId_FK" value="0" />
        </td>
        <td>
            <input class="form-control plazo text-right" type="number" name="Plazos[` + c + `].InteresOrdinarioAnual" id="Plazos[` + c + `]_InteresOrdinarioAnual" value="` + $('#PlazoInteresOrdinarioAnual').val() + `" min="0" onblur="CheckValue(this)"/>
        </td>
        <td>
            <input class="form-control chk-plazo" type="checkbox" name="Plazos[` + c + `].Activo" value="true" checked/>
        </td>
        <td>
            &nbsp;
        </td>
        `;
        html += `</tr>`;

        $("#tabla-plazos tbody").append(html);

    } else {
        var obj = document.getElementById('Plazos[' + _plazo_actual + ']_SemanasPlazo');
        obj.value = $('#PlazoSemanas').val().trim();
        var obj = document.getElementById('Plazos[' + _plazo_actual + ']_InteresOrdinarioAnual');
        obj.value = $('#PlazoInteresOrdinarioAnual').val().trim();
    }

}

function showModalComission() {
    _comision_actual = -1;
    $('#ComisionNombre').val('');
    $('#ComisionCosto').val('');
    $("#ComisionNombre").removeClass("border border-danger");
    $("#ComisionCosto").removeClass("border border-danger");
    clearValidationMessage("ComisionNombre");
    clearValidationMessage("ComisionCosto");
    $('#modalProductoComision').appendTo('body').modal('show');
}

function addComission() {

    if (_comision_actual == -1) {
        if (ExisteItem($('#ComisionNombre').val(), 'comision')) {
            ItemDuplicado();
            return;
        }

        var c = 0;
        var items = $(".tr-comision");
        if (items != undefined) {
            c = items.length;
        }


        var html = '';
        html += `<tr class="tr-comision" data-ref="` + c + `">`;
        html += `
    <td>
        <input class="form-control comision" type="text" name="Comisiones[` + c + `].Nombre" id="Comisiones[` + c + `]_Nombre" value="` + $('#ComisionNombre').val() + `" onblur=" CheckLength(this)"/>
        <span data-valmsg-for="Comisiones[` + c + `]_Nombre"></span>
        <input type="hidden" name="Comisiones[` + c + `].Id" value="-1" />
        <input type="hidden" name="Comisiones[` + c + `].ProductoId_FK" value="0" />
    </td>
    <td>
        <input class="form-control text-right" type="number" name="Comisiones[` + c + `].Costo" id="Comisiones[` + c + `]_Costo" value="` + $('#ComisionCosto').val() + `" onblur="CheckValue(this)"/>
        <span data-valmsg-for="Comisiones[` + c + `]_Costo"></span>
    </td>
    <td>
        <input class="form-control" type="checkbox" name="Comisiones[` + c + `].Activo" value="true" checked/>
    </td>
    <td>
    `;
        html += `</tr>`;

        $("#tabla-comisiones tbody").append(html);

    }
    else {
        var obj_nombre = document.getElementById('Comisiones[' + _comision_actual + ']_Nombre');
        var obj_costo = document.getElementById('Comisiones[' + _comision_actual + ']_Costo');

        obj_nombre.value = $('#ComisionNombre').val();
        obj_costo.value = $('#ComisionCosto').val();

    }

}

function TipoCredito(val) {
    $("#ReactivacionLineaContainer").hide();
    if (parseInt(val) == 2) {
        $("#ReactivacionLineaContainer").show();
    }
}

function CheckAmmount(e) {
    var v = parseInt(e.value);
    $(e).removeClass("border border-danger");
    if (v > 100) {
        $(e).addClass("border border-danger");
    }
    CheckRange();
}

function CheckRange() {

    var result = 0;
    var mensaje = "";

    $(`input[name="RangosBuro[0].CalifMin"]`).removeClass("border border-danger");
    $(`input[name="RangosBuro[0].CalifMax"]`).removeClass("border border-danger");

    $(`input[name="RangosBuro[1].CalifMin"]`).removeClass("border border-danger");
    $(`input[name="RangosBuro[1].CalifMax"]`).removeClass("border border-danger");

    $(`input[name="RangosBuro[2].CalifMin"]`).removeClass("border border-danger");
    $(`input[name="RangosBuro[2].CalifMax"]`).removeClass("border border-danger");

    var min0 = parseFloat($(`input[name="RangosBuro[0].CalifMin"]`).val());
    var max0 = parseFloat($(`input[name="RangosBuro[0].CalifMax"]`).val());

    var min1 = parseFloat($(`input[name="RangosBuro[1].CalifMin"]`).val());
    var max1 = parseFloat($(`input[name="RangosBuro[1].CalifMax"]`).val());

    var min2 = parseFloat($(`input[name="RangosBuro[2].CalifMin"]`).val());
    var max2 = parseFloat($(`input[name="RangosBuro[2].CalifMax"]`).val());

    if (min0 < 0 || isNaN(min0)) {
        result = 1;
        mensaje = "El valor inicial del rango bajo debe ser >= 0";
        $(`input[name="RangosBuro[0].CalifMin"]`).addClass("border border-danger");
    }

    if (min1 != (max0 + 1)) {
        result = 2;
        mensaje = "La calificación mínima del rango debe ser la calificación máxima del rango anterior + 1";
        $(`input[name="RangosBuro[1].CalifMin"]`).addClass("border border-danger");
        $(`input[name="RangosBuro[1].CalifMax"]`).addClass("border border-danger");
    }

    if (min2 != (max1 + 1)) {
        result = 3;
        mensaje = "La calificación mínima del rango debe ser la calificación máxima del rango anterior + 1";
        $(`input[name="RangosBuro[2].CalifMin"]`).addClass("border border-danger");
        $(`input[name="RangosBuro[2].CalifMax"]`).addClass("border border-danger");
    }

    $("#mensaje_rangos_buro").text(mensaje);

    return result;

}


function CheckValue(e) {



    $(e).removeClass("border border-danger");
    $(`span[data-valmsg-for="` + e.id + `"]`).html("").removeClass("text-danger");

    var _val = e.value;
    if (_val == '') {
        $(e).addClass("border border-danger");
        showValidationMessage(e.id, "Se requiere un valor");
        return false;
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
        return false;
    }

    if (value < min) {
        $(e).addClass("border border-danger");
        showValidationMessage(e.id, "El valor mínimo es " + min);
        return false;
    }

    if (max == null)
        return true;

    if (value > max) {
        $(e).addClass("border border-danger");
        showValidationMessage(e.id, "El valor maximo es " + max);
        return false;
    }

    return true;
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


function VerificarComisionNombre() {
    clearValidationMessage("ComisionNombre");
    $("#ComisionNombre").removeClass("border border-danger");
    if ($("#ComisionNombre").val().trim() == '') {
        $("#ComisionNombre").addClass("border border-danger");
        showValidationMessage("ComisionNombre", "Se requiere un valor");
        return false;
    }
    return true;
}

function VerificarComisionValor() {
    return CheckValue(document.getElementById("ComisionCosto"));
}

function VerificarComision() {

    $("#btnAddCommission").prop("disabled", true).addClass("disabled");

    var valid = VerificarComisionNombre(); valid &= VerificarComisionValor();

    if (valid)
        $("#btnAddCommission").prop("disabled", false).removeClass("disabled");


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
        html: "Un item con este nombre ya existe.",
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

    var b_plazos = false;
    $(".chk-plazo").each(function (i) {
        if (this.checked) {
            b_plazos = true;
        }
    });

    if (!b_plazos) {
        $('.card-plazos').addClass("border border-danger");
    }



    return plazos != null && b_plazos;

}
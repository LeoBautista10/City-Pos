'use strict';


let ReferenceState0 = 0;
let ReferenceState1 = 1;


$(start);

function start() {

    $('#Cat_CountryId').change(changeMCountry);
    $('#Cat_StateId').change(changeMState);


    $('#Referencias_0__Cat_StateId').on("change", function () {
        changeReferenceState(ReferenceState0)
    });
    $('#Referencias_1__Cat_StateId').on("change", function () {
        changeReferenceState(ReferenceState1)
    });
    $('#FechaNacimientoString').on("change", function () {
        $('#FechaNacimiento').val($(this).val());
    });

    $('#TipoArchivoComprobante').on("change", function () {
        $('#TipoComprobante').val($(this).val());
    });



    $('#btnSave').click(VerificarDatos);

    changeMCountry();

    changeReferenceCountry(0);
    changeReferenceCountry(1);

    $('#btnNewFile').on('click', function () {
        agregarComprobante();
    });

    $("#Telefono").on("blur", validar_telefono);
    $("#Email").on("blur", validar_correo);

    //fecha_comprobante();

}


function validar_telefono() {
    clearValidationMessage("Telefono");
    let tel = $("#Telefono").val().trim();
    console.log(tel);
    if (tel.length < 10) {
        showValidationMessage("Telefono", "Longitud mínima de: 10");
    }
}

function validar_correo() {
    clearValidationMessage("Email");
    let email = $("#Email").val().trim();
    console.log(email);

    const regex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    if (regex.test(email) == false) {
        showValidationMessage("Email", "Correo inválido.");
    }

}


async function CRE_POS_RequestData(formData, url, callback) {
    const response = await fetch(url, {
        method: "POST",
        body: formData,
    });
    const result = await response.json();
    callback(result);
}


function agregarComprobante() {
    let temp = document.getElementsByTagName("template")[0];
    let clon = temp.content.cloneNode(true);
    $('#archivos').prepend(clon);
}

function changeMCountry() {
    $('#Cat_StateId').html('');
    $('#Cat_CityId').html('');


    var country = $('#Cat_CountryId').val();
    if (country === null || country === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetStatesForCountry
        , method: 'POST'
        , data: { country: country }
        , cache: false
    });

    request.done(function (data) {
        $('#Cat_StateId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Cat_StateId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (ids.stateId !== "")
            $("#Cat_StateId").val(ids.stateId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        // alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function changeMState() {
    $('#Cat_CityId').html('');

    var country = $('#Cat_CountryId').val();
    var state = $('#Cat_StateId').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $('#Cat_CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#Cat_CityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.cityId !== "")
                $('#Cat_CityId').val(ids.cityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            // alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function changeModCountry() {
    $('#mState').html('');
    $('#mCity').html('');


    var country = $('#mCountry').val();
    if (country === null || country === '' || country === undefined)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetStatesForCountry
        , method: 'POST'
        , data: { country: country }
        , cache: false
    });

    request.done(function (data) {
        $('#mState').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#mState').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (ids.mStateId !== "")
            $("#mState").val(ids.mStateId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        // alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function changeModState() {
    $('#mCity').html('');

    var country = $('#mCountry').val();
    var state = $('#mState').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $('#mCity').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#mCity').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.mCity !== "")
                $('#mCity').val(ids.mCity).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            // alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function copyAddress() {
    showLoading(labels.processing);
    ids.customerBillToStateId = $('#Cat_StateId').val();
    ids.customerBillToCityId = $('#Cat_CityId').val();
    $('#CustomerBillTo_Cat_CountryId').val($('#Cat_CountryId').val()).change();

    $('#CustomerBillTo_Street').val($('#Street').val());
    $('#CustomerBillTo_OutdoorNumber').val($('#OutdoorNumber').val());
    $('#CustomerBillTo_InteriorNumber').val($('#InteriorNumber').val());
    $('#CustomerBillTo_ReferenceStreet').val($('#ReferenceStreet').val());
    $('#CustomerBillTo_').val($('#CountryId').val());
    $('#CustomerBillTo_Colony').val($('#Colony').val());
    $('#CustomerBillTo_PostalCode').val($('#PostalCode').val());
    hideLoading();
}

function CheckRequired() {


    var result = true;


    var arr = document.querySelectorAll('.required');
    for (var i = 0; i < arr.length; i++) {
        var e = arr[i];
        if (e != undefined) {
            clearValidationMessage(e);
            var _val = e.value;
            if (_val.trim().length === 0) {
                if (result) {
                    result = false;
                    //$(e).focus();
                }
                showValidationMessage(e.id, "Se requiere un valor");
                //return document.querySelector(`label[for="` + e.id + `"]`).innerHTML;
            }
            var max = e.getAttribute("max");
            var min = e.getAttribute("min");
            if (min != undefined || max != undefined) {
                var value = parseFloat(_val);
                if (isNaN(value)) {
                    if (result) {
                        result = false;
                        //$(e).focus();
                    }
                    showValidationMessage(e.id, "Se requiere un valor");
                    //return document.querySelector(`label[for="` + e.id + `"]`).innerHTML;
                }
                if (value < parseFloat(min)) {
                    if (result) {
                        result = false;
                        //$(e).focus();
                    }
                    showValidationMessage(e.id, "El valor mínimo es " + min);
                    //return document.querySelector(`label[for="` + e.id + `"]`).innerHTML;
                }
                if (max != undefined) {
                    if (value > parseFloat(max)) {
                        if (result) {
                            result = false;
                            //$(e).focus();
                        }
                        showValidationMessage(e.id, "El valor maximo es " + max);
                        //return document.querySelector(`label[for="` + e.id + `"]`).innerHTML;
                    }
                }
            }
        }
    }
    return result;
}



function save() {

    if (!CT_CheckRequired()) {
        mensaje_error(_MensajeRequeridos);
        return;
    }

    showLoading(labels.processing);

    $("#btnSave").hide();
    $('.Information :input').prop('disabled', false);
    $("#catalogForm").submit();

}

function ChangeToCheck(value) {
    if (value)
        return '<input type="checkbox"  checked/>';
    else
        return '<input type="checkbox" />';
}

function ChangeToEdit(value) {

    return '<div class="btn-group" role="group">' +
        '<a id="btnEdit" class="btn btn-outline-warning btn-xs" onclick = "getShipTo(' + value + ')" role = "button" title = "' + labels.Edit + '">' +
        '<i class="fa fa-edit"></i></a ></div >';
}

function changeReferenceCountry(id) {

    var CatStateId = '#Referencias_' + id + '__Cat_StateId';
    var CatCityId = '#Referencias_' + id + '__Cat_CityId';
    var CatCountryId = '#Referencias[' + id + '].Cat_CountryId';
    var DataStateId = $('#Data_' + id + '_Cat_StateId').val(); // Data_0_Cat_StateId



    $(CatStateId).html('');
    $(CatCityId).html('');

    var country = 1; //$(CatCountryId).val();
    //if (country === null || country === '' || countyr === undefined)
    //    country = 1;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetStatesForCountry
        , method: 'POST'
        , data: { country: country }
        , cache: false
    });

    request.done(function (data) {
        $(CatStateId).append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $(CatStateId).append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (DataStateId !== "") {
            $(CatStateId).val(DataStateId).change();
            changeReferenceState(id);
        }

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        // alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function changeReferenceState(id) {


    var CatStateId = '#Referencias_' + id + '__Cat_StateId';
    var CatCityId = '#Referencias_' + id + '__Cat_CityId';
    var DataCityId = $('#Data_' + id + '_Cat_CityId').val(); // Data_0_Cat_CityId


    $(CatCityId).html('');

    var country = 1;

    var state = $(CatStateId).val();
    //var state = $(CatStateId + ' option:selected').val();



    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $(CatCityId).append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $(CatCityId).append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (DataCityId !== "")
                $(CatCityId).val(DataCityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            // alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function GetFiles() {
    var _inputFiles = "INEFront.INEBack";
    return _inputFiles.split(".");
}

function FileExists(e) {
    var arr = GetFiles();
    for (var i = 0; i < arr.length; i++) {
        var obj = document.getElementById(arr[i]);
        if (obj.id != e.id) {
            if (obj.value != undefined && obj.value === e.value) {
                return true;
            }
        }
    }
    return false;
}

function CheckFiles() {
    var count = 0;
    var arr = GetFiles();
    for (var i = 0; i < arr.length; i++) {
        var obj = document.getElementById(arr[i]);
        if (obj.value != undefined || obj.value != null) {
            if (obj.value.trim().length > 0) {
                count++;
            }
        }
    }
    return count == arr.length;
}

function validarCURP(curp) {

    var re = /^([A-Z][AEIOUX][A-Z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS)[B-DF-HJ-NP-TV-Z]{3}[A-Z\d])(\d)$/,
        validado = curp.match(re);

    if (!validado)
        return false;

    function digitoVerificador(curp17) {
        // https://consultas.curp.gob.mx/CurpSP/
        var diccionario = "0123456789ABCDEFGHIJKLMNÑOPQRSTUVWXYZ",
            lngSuma = 0.0,
            lngDigito = 0.0;
        for (var i = 0; i < 17; i++)
            lngSuma = lngSuma + diccionario.indexOf(curp17.charAt(i)) * (18 - i);
        lngDigito = 10 - lngSuma % 10;
        if (lngDigito == 10) return 0;
        return lngDigito;
    }

    if (validado[2] != digitoVerificador(validado[1]))
        return false;

    return true;
}

function verificarCURP(input) {
    // var curp = input.value.toUpperCase();
    $(input).removeClass("border border-danger");
    var validado = input.length == 18;
    if (validado)
        $(input).addClass("border border-danger");
}

function verificarINE(input) {
    // var re = /\b(?:[A-Z][B-DF-HJ-NP-TV-Z]){3}[0-9]{2}(?:0[1-9]|1[0-2])(?:[1-2][0-9]|0[1-9]|3[0-1])(?:0[1-9]|[1-2][0-9]|3[0-2]|88|87)[HM][0-9]{3}\b/,
    //     validado = input.value.toUpperCase().match(re);

    var validado = input.length == 19;

    $(input).removeClass("border border-danger");
    if (!validado)
        $(input).addClass("border border-danger");

}

function CheckIfExists(e) {

    if (e.value == '') return;

    $(e).removeClass("border border-danger");

    var Param = e.id;

    var request = $.ajax({
        url: urls.CheckIfExists
        , method: 'POST'
        , data: { Param: e.id, Value: e.value, __RequestVerificationToken: getToken() }
        , cache: false
    });

    request.done(function (data) {
        if (data.result == true) {
            $(e).addClass("border border-danger");
            if (Param == "Telefono") {
                alertModal("Aviso", "Este número celular  ya está registrado.", 'fa fa-times-circle');
            } else {
                alertModal("Aviso", Param + " ya está registrado en la base de datos.", 'fa fa-times-circle');
            }
        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        // alertModal(Resource.Error, Resource.FailConnectServer, 'fa fa-times-circle');
    });

}

window.addEventListener('load', function () {
    var arr = GetFiles();
    for (var i = 0; i < arr.length; i++) {
        var obj = document.getElementById(arr[i]);
        if (obj != undefined) {
            obj.addEventListener("change", function () {
                if (FileExists(this)) {
                    ITNS_Modal_Message("Error", "El archivo " + this.value + " ya está seleccionado.", "warning", null);
                    this.value = null;
                } else {
                    if (CheckFiles()) {
                        $("#btnSolicitarAprobacion").prop("disabled", false);
                        $("#texto-instruccion").removeClass("text-muted");
                    }
                }
            });
        }
    }

    // verificarCURP(document.getElementById("CURP"));
    // verificarINE(document.getElementById("INE"));

})





function MonthsApart(date) {
    const today = new Date();
    const givenDate = new Date(date);
    const diffTime = Math.abs(today - givenDate);
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
    const diffMonths = Math.ceil(diffDays / 30);
    return diffMonths <= MesesAntiguedadComprobante;
}


function ValidarFechaEmision(date) {


    CRE_POS_RequestData("/Credit/Customer/MesesAntiguedadComprobante", "", function (result) {
        if (result == null) return;
        if (result == undefined) return;
        MesesAntiguedadComprobante = parseInt(result.meses);
        if (MonthsApart(date) == false) {
            Swal.fire({
                icon: "warning",
                title: "Validación",
                html: "La fecha de emisión capturada es de hace más de " + MesesAntiguedadComprobante + " meses.",
                allowOutsideClick: false,
            });
        }
    });

}


function fecha_valida(dateInput) {

    let result = true;
    if (!isNaN(dateInput)) { return false; }
    let dateObj = new Date(dateInput);
    if (dateObj == 'Invalid Date') { return false; }

    let dateArray = dateInput.split("/");
    let newDate = `${dateArray[2]}/${dateArray[1]}/${dateArray[0]}`;
    const currentDate = new Date();
    result = (newDate < currentDate);

    return result;
}


var _verification_interval = 2000;

async function CRE_POS_RequestData(formData, url, callback) {
    const response = await fetch(url, {
        method: "POST",
        body: formData,
    });
    const result = await response.json();
    callback(result);
}

function CicloVerificarDatos(i) {
    if (i == undefined) { i = 1; }
    showLoading("Verificando " + (i / 10) * 100 + "%...");
    const formData = new FormData();
    formData.append("Id", _verificationId);
    CRE_POS_RequestData(formData, "/Credit/Eval/GetMetaMapResult", function (result) {
        if (parseInt(result.EstatusVerificacion) == 3) {
            hideLoading();
            save();
            // Swal.fire({
            //     icon: "success",
            //     title: "Crédito Total",
            //     html: "Validación de datos personales aprobada. <hr /> Continuará el proceso de otorgamiento de crédito,",
            //     allowOutsideClick: false,
            //     confirmButtonColor: "green",
            //     confirmButtonText: "Continuar",
            // }).then((result) => {
            //     save();
            // });
        } else {
            if (parseInt(result.EstatusVerificacion) == 6) {
                if (i == 10) {
                    hideLoading();
                    Swal.fire({
                        icon: "error",
                        title: "Crédito Total",
                        html: "Por el momento no se pudo realizar la verificación de datos.",
                        allowOutsideClick: false,
                        confirmButtonColor: "green",
                        confirmButtonText: "Continuar",
                    }).then((result) => {
                        showLoading("Procesando");
                        document.location = "/Credit/Eval";
                    });
                } else {
                    setTimeout(() => {
                        CicloVerificarDatos(i + 1);
                    }, _verification_interval);
                }
            } else {
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Crédito Total",
                    html: "La validación de datos personales no fue aprobada.",
                    allowOutsideClick: false,
                    confirmButtonColor: "green",
                    confirmButtonText: "Continuar",
                }).then((result) => {
                    showLoading("Procesando");
                    document.location = "/Credit/Eval";
                });
            }

        }

    });

}

function VerificarDatos() {
    save();
}

function VerificarDatosA() {

    if (_verificationId == '') {
        save();
    } else {
        const formData = new FormData();
        formData.append("Id", _verificationId);
        CRE_POS_RequestData(formData, "/Credit/Eval/GetMetaMapResult", function (result) {
            if (parseInt(result.EstatusVerificacion) == 3) {
                hideLoading();
                save();
                // Swal.fire({
                //     icon: "success",
                //     title: "Crédito Total",
                //     html: "Validación de datos personales aprobada. <hr /> Continuará el proceso de otorgamiento de crédito,",
                //     allowOutsideClick: false,
                //     confirmButtonColor: "green",
                //     confirmButtonText: "Continuar",
                // }).then((result) => {
                //     save();
                // });
            } else {
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Crédito Total",
                    html: "La validación de datos personales no fue aprobada.",
                    allowOutsideClick: false,
                    confirmButtonColor: "green",
                    confirmButtonText: "Continuar",
                }).then((result) => {
                    showLoading("Procesando");
                    document.location = "/Credit/Eval";
                });
            }
        });

    }

}


/*

Validación de fecha de comporbante de domicilio

*/




function _validarFecha(e) {

    let result = true;
    $(".ErrorFechaEmisionComprobante").text(``);

    let Fecha = _obtenerFecha(e);
    var dateParts = Fecha.split('-');
    if (dateParts.length == 3) {
        const year = parseInt(dateParts[0]);
        const month = parseInt(dateParts[1]) - 1;
        const day = parseInt(dateParts[2]);

        const daysInMonth = new Date(year, month + 1, 0).getDate();
        if (day > daysInMonth) {
            result = false;
        }

        const inputDate = new Date(year, month, day);
        const currentDate = new Date();
        if (inputDate < currentDate) {

        } else {
            result = false;
        }
    }
    if (!result) {
        $(".ErrorFechaEmisionComprobante").text(`La fecha es inválida.`);
        return;
    }

    const formData = new FormData();

    CRE_POS_RequestData(formData, "/Credit/Customer/MesesAntiguedadComprobanteDomicilio/", function (result) {
        if (result == null) return;
        if (result == undefined) return;
        MesesAntiguedadComprobante = parseInt(result.meses);
        if (MonthsApart(Fecha) == false) {
            $(".ErrorFechaEmisionComprobante").text("La fecha de emisión capturada es de hace más de " + MesesAntiguedadComprobante + " meses.");
        }
    });

}

function _obtenerFecha(e) {
    let dateInput = e.value;
    let dateArray = dateInput.split("/");
    let newDate = `${dateArray[2]}-${dateArray[1]}-${dateArray[0]}`;
    return newDate;
}



function fecha_comprobante() {

    var input = document.querySelectorAll('.js-date')[0];
    input.addEventListener('blur', function (e) {
        console.log(_validarFecha(e.target));
    });
    var dateInputMask = function dateInputMask(elm) {
        elm.addEventListener('keypress', function (e) {
            if (e.keyCode < 47 || e.keyCode > 57) {
                e.preventDefault();
            }
            var len = elm.value.length;
            if (len !== 1 || len !== 3) {
                if (e.keyCode == 47) {
                    e.preventDefault();
                }
            }
            if (len === 2) {
                elm.value += '/';
            }
            if (len === 5) {
                elm.value += '/';
            }
        });
    };


    dateInputMask(input);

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


function showValidationMessage(id, msg) {
    $(`label[for="` + id + `"]`).addClass("text-danger");
    $(`span[data-valmsg-for="` + id + `"]`).html(msg).addClass("text-danger").show();
}

function clearValidationMessage(id) {
    $(`label[for="` + id + `"]`).removeClass("text-danger");
    $(`span[data-valmsg-for="` + id + `"]`).html("").removeClass("text-danger").hide();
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


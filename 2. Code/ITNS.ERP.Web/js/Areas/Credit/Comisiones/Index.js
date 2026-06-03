'use stric';
$(function () {
    $("#btnGeneric").removeClass("btn btn-outline-info")
        .addClass("btn btn-outline-primary")
        .html('<i class="fas fa-plus"></i> ' + AddCommition);

    $('#ConvenioId').change(changeSocio);

    if ($('#ConvenioId').val()) {
        changeSocio();
    }
    $('.decimal').on('input', function () {
        this.value = this.value.replace(/[^0-9.]/g, '');

        if (this.value.startsWith('.')) {
            this.value = this.value.substring(1);
        }

        var parts = this.value.split('.');
        if (parts.length > 2) {
            this.value = parts[0] + '.' + parts[1];
        }
    });

    $("#btnAddComision").click(function (event) {
        if (!validarFormulario()) {
            return;
        }
        var formData = new FormData();
        formData.append("Id", $('#Id').val());
        formData.append("TipoOperacion", $('#TipoOperacion').val());
        formData.append("TipoEvento", $('#TipoEvento').val());
        formData.append("Descripcion", $('#Descripcion').val());
        formData.append("TipoMonto", $('#TipoMonto').val());
        formData.append("Monto", $('#Monto').val().replace(/[^0-9.-]+/g, ''));
        formData.append("Activo", $('#Activo').prop('checked') ? "true" : "false");


        $("#btnAddComision").prop("disabled", true);
        var btnAction = $("#btnAddComision").data("accion");

        if (btnAction === TextSave) {
            formData.append("ConvenioId", ViewBagConvenioId);
            formData.append("SocioId", ViewBagSocioId);

            FCreateComision(formData);
        }
        else {
            formData.append("ConvenioId", $('#ConvenioId').val());
            formData.append("SocioId", $('#SocioId').val());
            FEditComision(formData);
        }
    });

    //$("#Monto").on("input", function (event) {
    //    let numericValue = event.target.value.replace(/\D/g, '');
    //    if (numericValue === '') {
    //        event.target.value = '';
    //        return;
    //    }
    //    event.target.value = (parseInt(numericValue) / 100).toLocaleString("es-MX", { style: "currency", currency: "MXN" });
    //});

    $(".btnEditar").click(function () {
        let id = $(this).data("id");
        $("#btnAddComision").data("accion", TextEdit);
        $("#etiqueta-Title").text(EditCommition);
        FChargeDataEdit(id);
    });

    $("#btnGeneric").click(function () {
        var convenio = $("#ConvenioId").val();
        var socio = $("#SocioId").val();
        if (!convenio || !socio) {
            SwalErrorSelectConvenio();
            e.preventDefault();

            return;
        } else {
        }
        if (!ViewBagNombreConvenio) {
            SwalErrorSearchAgreementPartner();
            e.preventDefault();
        }
        console.log(ViewBagNombreConvenio);

        $("#ModalNameAgreement").val();
        $("#ModalNameSocio").val();

        $("#etiqueta-Title").text(AddCommition);
        $("#ModalNameAgreement").text(ViewBagNombreConvenio);
        $("#ModalNameSocio").text(ViewBagNombreSocio);
        $("#btnAddComision").data("accion", TextSave);
        Clear();
        $("#pvCreateComision").appendTo('body').modal('show');
    });

    $('#TipoOperacion').change(function () {
        var typeSelected = parseInt($(this).val());

        if (ListTypeOperationAmount.includes(typeSelected)) {
            $('#TipoMonto').html(optionsTypeAmountOriginals.filter(function () {
                return $(this).val() === '1';
            }));

            $('#TipoMonto').val('1');
        } else {
            $('#TipoMonto').html(optionsTypeAmountOriginals);
            $('#TipoMonto').val('');
        }

        $('#TipoMonto').trigger('change');
    });

});

function FCreateComision(formData) {

    let request = $.ajax({
        url: urls.Create
        , method: 'POST'
        , data: formData
        , cache: false
        , processData: false
        , contentType: false
    });

    request.done(function (data) {
        let errorMessage = $("#errorMessageModal");
        hideLoading();
        if (data.Estatus === false) {
            errorMessage.text(data.Error).show();
            $("#btnAddComision").prop("disabled", false);
        } else {
            document.location = '/Credit/Comisiones/Index2?ConvenioId='
                + ViewBagConvenioId
                + '&SocioId=' + ViewBagSocioId;
        }
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        errorMessage.text(`${AnUnexpectedError}`).show();
        $("#btnAddComision").prop("disabled", false);

    });

}

function FEditComision(formData) {

    let request = $.ajax({
        url: urls.Edit
        , method: 'POST'
        , data: formData
        , cache: false
        , processData: false
        , contentType: false
    });

    request.done(function (data) {
        let errorMessage = $("#errorMessageModal");
        hideLoading();
        if (data.Estatus === false) {
            errorMessage.text(data.Error).show();
            $("#btnAddComision").prop("disabled", false);

        } else {
            document.location = '/Credit/Comisiones/Index2?ConvenioId='
                + ViewBagConvenioId
                + '&SocioId=' + ViewBagSocioId;
        }
    }); 
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        errorMessage.text(`${AnUnexpectedError}`).show();
        $("#btnAddComision").prop("disabled", false);

    });

}

function FChargeDataEdit(Id) {

    let request = $.ajax({
        url: urls.ChargeDataEdit
        , method: 'GET'
        , cache: false
        , data: { ComisionId: Id }
    });

    request.done(function (data) {
        hideLoading();
        if (data.Estatus === false) {
            SwalError();
        } else {
            var comisionData = JSON.parse(data.Data);
            ClearModalError();
            $("#Id").val(comisionData.Id); ModalNameAgreement
            $("#ConvenioId").val(comisionData.ConvenioId);
            $("#ModalNameAgreement").text(comisionData.NombreConvenio);
            $("#ModalNameSocio").text(comisionData.NombreSocio);
            $("#TipoOperacion").val(comisionData.TipoOperacion).trigger('change');
            $("#TipoEvento").val(comisionData.TipoEvento).trigger('change');
            $("#Descripcion").val(comisionData.Descripcion);
            $("#TipoMonto").val(comisionData.TipoMonto).trigger('change');
            $("#Monto").val(parseFloat(comisionData.Monto));
            //$("#Monto").val(parseFloat(comisionData.Monto).toLocaleString("es-MX", { style: "currency", currency: "MXN" }));
            $("#Activo").prop('checked', comisionData.Activo);

            $("#pvCreateComision").appendTo('body').modal('show');

        }
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        SwalError();
    });

}

function validarFormulario() {
    var tipoOperacion = $('#TipoOperacion').val();
    var tipoEvento = $('#TipoEvento').val();
    var descripcion = $('#Descripcion').val();
    var tipoMonto = $('#TipoMonto').val();
    var monto = $('#Monto').val();
    var activo = $('#Activo').prop('checked');
    monto = monto.replace(/[^0-9.-]+/g, '');

    var mensajesError = [];

    if (!tipoOperacion) {
        mensajesError.push(TypeOperation + ": " + SelectAnOption);
    }

    if (!tipoEvento) {
        mensajesError.push(TypeEvent + ": " + SelectAnOption);
    }

    if (!descripcion || descripcion.trim() === "") {
        mensajesError.push(Description + ": " + CannotBeEmpty);
    }
    if (descripcion.length > 100) {
        mensajesError.push(Description + ": " + MaxStringLength + " 100");
    }
    if (!tipoMonto) {
        mensajesError.push(TypeAmount + ": " + SelectAnOption);
    }
    if (!monto || isNaN(monto) || parseFloat(monto) <= 0) {
        mensajesError.push(Amount + ": " + TheAmountMustBeGreaterThan + " 0");
    }

    if (mensajesError.length > 0) {
        var errorMessage = mensajesError.join("<br>");
        $("#errorMessageModal").html(errorMessage).show();
        return false;
    }

    return true;
}

function Clear() {
    $('#TipoOperacion').val(null).trigger('change');
    $('#TipoEvento').val(null).trigger('change');
    $('#Descripcion').val("");
    $('#TipoMonto').val(null).trigger('change');
    $('#Monto').val("");
    $('#Activo').prop('checked', false);
    $('#errorMessageModal').text("");
    $('#Id').val(0);
    ClearModalError();
}

function ClearModalError() {
    $('#errorMessageModal').text("");
}

function changeSocio() {
    $('#SocioId').html(''); 

    var convenioId = $('#ConvenioId').val();
    var socioSeleccionado = ViewBagSocioId; 

    if (convenioId !== null && convenioId !== '') {
        showLoading(Processing);

        $.ajax({
            url: urls.GetSociosForConvenio,
            method: 'POST',
            data: { ConvenioId: convenioId },
            cache: false
        })
            .done(function (data) {
                if (!data || data.length === 0) {
                    $('#SocioId').append($('<option>', { value: '', text: SelectAnOption + '...' }));
                    $('#SocioId').val(''); 
                } else {
                    $.each(data, function (i, item) {
                        $('#SocioId').append($('<option>', {
                            value: item.Value,
                            text: item.Text
                        }));
                    });

                    if (socioSeleccionado && data.some(x => x.Value == socioSeleccionado)) {
                        $('#SocioId').val(socioSeleccionado);
                    } else {
                        $('#SocioId').val(data[0].Value);
                    }
                }

                hideLoading();
                $('#SocioId').change(); 
            })
            .fail(function () {
                hideLoading();
                SwalError();
            });
    } else {
        $('#SocioId').html(''); 
    }
}

var ListTypeOperationAmount = [1, 5];
var optionsTypeAmountOriginals = $('#TipoMonto option').clone();





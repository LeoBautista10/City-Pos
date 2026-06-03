'use strict';

function ValidarCodigoPostal() {

    $("#DirCalle").val('');
    $("#NumeroExterior").val('');
    $("#NumeroInterior").val('');
    $("#CalleReferencia").val('');
    $('#Cat_StateId_Val').val('');
    $('#Cat_CityId_Val').val('');

    $('#Cat_StateId').val('');
    $('#Cat_StateId').change();

    $('#Cat_CityId').html('');

    const formData = new FormData();
    formData.append("CodigoPostal", $("#CodigoPostal").val());
    CRE_POS_RequestData(formData, "/Credit/Customer/UbicacionesPorCodigoPostal", function (result) {
        console.log(result);
        if (result == null) {
            Swal.fire({
                icon: "error",
                title: "Crédito Total",
                html: "Código postal inválido.",
                allowOutsideClick: false,
            });
            return;
        }
        if (!result.CodigoPostalExiste) {
            Swal.fire({
                icon: "error",
                title: "Crédito Total",
                html: "Código postal inválido.",
                allowOutsideClick: false,
            });
            return;
        }
        Swal.fire({
            icon: "success",
            title: "Crédito Total",
            html: "Código postal válido.",
            allowOutsideClick: false,
        });
        ids.cityId = result.Cat_CityId_FK;
        ids.stateId = result.Cat_StateId_FK;
        $('#Cat_StateId').val(ids.stateId);
        $('#Cat_StateId').change();
        changeMState();

        var data = result.Colonias;
        $('#DirCol').html('');
        $('#DirCol').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#DirCol').append($('<option>', {
                value: item.ColoniaNombre
                , text: item.ColoniaNombre
            }));
        });
        $('#Cat_StateId_Val').val(ids.stateId);
        $('#Cat_CityId_Val').val(ids.cityId);
 
    });

}
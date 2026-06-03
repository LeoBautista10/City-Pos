'use strict';
$(start);

function start() {
    $("#btnSearch").click(function () {
        var b = true;
        $(".filtro").each(function () {
            if ($(this).prop("disabled") == false && $(this).val() == '') {
                b = false;
            }
        });
        if (!b){
            Swal.fire({
                icon: "error",
                title: "Validación",
                html: "Se requiere por lo menos un criterio de búsqueda.",
                allowOutsideClick: false,
            });            
        } else {
            $("#btnSearch").hide();    
            showLoading(Resource.Processing);
            $("#btnSubmitFrmCreditQuery").click();
        }
    });

    $(".filtro_id").click(function () {
        $(".filtro").prop("disabled", true);
        var target = "#" + $(this).val();
        $(target).prop("disabled", false).focus();
    });

    if (filtro_id != '') {
        $("input[value='" + filtro_id + "']").click();
        // $(".filtro").prop("disabled", true);
        // var target = "#" + filtro_id;
        // $(target).prop("disabled", false);
    }

    $('#StatusId').val(StatusId).change();


}






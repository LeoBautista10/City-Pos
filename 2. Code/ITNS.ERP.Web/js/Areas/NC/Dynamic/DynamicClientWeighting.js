'use strict';
$(function () {

    $('.decimal-signed-2').each(function () {
        $(this).trigger('input');
    });

    $("#btnSave")
        .removeClass("btn-outline-success btn-xs")
        .addClass("btn btn-primary");

    $("#btnSave").click(function () {
        showLoading(datavalues.Processing);
        $("#FormDynamicClientWeighting").attr("action", urls.btnSave);
        $("#btnSave").hide();
        $("#FormDynamicClientWeighting").submit();
    });
    updateTotal();

    $(document).on("input", ".decimal", function () {
        updateTotal();
    });

});
function updateTotal() {
    let total = 0;
    $(".decimal").each(function () {
        let val = parseFloat($(this).val());
        if (!isNaN(val)) total += val;
    });
    $("#TotalWeight").val(total.toFixed(2));
}



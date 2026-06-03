'use stric';
$(function () {

    $("#btnGeneric").removeClass("btn btn-outline-info")
        .addClass("btn btn-outline-warning")
        .html('<i class="fas fa-tasks"></i> ' + Pending)
        .attr("title", Pending);
    ;

    $("#btnBasic")
        .html('<i class="fas fa-sync"></i> ' + Refresh)
        .on('click', function () {
            location.reload();
        });

    $("#btnSearch").click(function () {
        showLoading(Processing);
        $("#btnSearch").hide();

        $("#FormComisionesInvoice")
            .attr("action", "/Credit/Comisiones/Invoice")
            .removeAttr("target")
            .submit();
    });

    $(".btnInvoiceTransactions").click(function () {
        let originalDate = $("#Date").val();
        let originalSocioId = $("#PartnerId").val();
        let originalConvenioId = $("#AgreementId").val();

        $("#Date").val($(this).data("date"));
        $("#PartnerId").val($(this).data("socioid"));
        $("#AgreementId").val($(this).data("convenioid"));

        $("#FormComisionesInvoice")
            .attr("action", $(this).data("url"))
            .attr("target", "_blank")
            .submit();

        $("#Date").val(originalDate);
        $("#PartnerId").val(originalSocioId);
        $("#AgreementId").val(originalConvenioId);


    });
    $(".btnReviewTransactions").click(function () {
        let originalDate = $("#Date").val();
        let originalSocioId = $("#PartnerId").val();
        let originalConvenioId = $("#AgreementId").val();

        $("#Date").val($(this).data("date"));
        $("#PartnerId").val($(this).data("socioid"));
        $("#AgreementId").val($(this).data("convenioid"));

        $("#FormComisionesInvoice")
            .attr("action", $(this).data("url"))
            .attr("target", "_blank")
            .submit();

        $("#Date").val(originalDate);
        $("#PartnerId").val(originalSocioId);
        $("#AgreementId").val(originalConvenioId);


    });


});


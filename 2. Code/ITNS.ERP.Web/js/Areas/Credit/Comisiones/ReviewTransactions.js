'use stric';
$(function () {
    $("#btnGeneric").removeClass("btn btn-outline-info")
        .addClass("btn btn-outline-success")
        .html('<i class="fa fa-check-circle"></i> ' + ApproveReview);

    $(document).on('keydown', '.bootstrap-table .search input', function (e) {
        if (e.key === 'Enter') {
            e.preventDefault();
            return false;
        }
    });


});

function FReviewTransactions() {

    showLoading(Processing);

    var ids = [];
    let Total = $("#TotalTransaccion").text().trim();
    let Date = $("#FechaTransaccion").text().replace(":", "").trim();

    $("#dtReviewTransactions tbody tr").each(function () {

        var id = $(this).data("id");

        if (id !== undefined && id !== null) {
            ids.push(id);
        }
    });

    $.ajax({
        url: urls.ReviseTransactions,
        method: "POST",
        cache: false,
        data: {
            Ids: ids,
            Total: Total,
            Date: Date
        },
        traditional: true
    })
        .done(function (data) {
            hideLoading();

            if (data.Estatus) {
                Swal.fire({
                    icon: "success",
                    title: "Revisión aprobada",
                    allowOutsideClick: false,
                    allowEscapeKey: false,
                    animation: false,
                    text: "Las transacciones han sido marcadas como revisadas."
                }).then(() => {
                    location.reload();
                });
            } else {
                SwalError();
            }
        })

        .fail(function () {
            hideLoading();
            SwalError();
        });
}













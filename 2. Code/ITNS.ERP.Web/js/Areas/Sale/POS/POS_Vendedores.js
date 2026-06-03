
function GetCKT_Vendedor() {
    let BranchOfficeId = $('#BranchOfficeId').val();
    $('#SellerId').html('');


    if (BranchOfficeId !== null && BranchOfficeId !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.CKT_Vendedor,
            method: 'POST',
            data: { BranchId: BranchOfficeId },
            cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.anUnexpectedError,
                    timer: 2000,
                });
            }

            $('#SellerId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#SellerId').append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });


            if (dataValues.ckt_seller !== '') {
                let seller = JSON.parse(dataValues.ckt_seller);

                if (seller != null && seller != "" && seller !== undefined)
                    $('#SellerId').val(seller).change();

            }


            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.failConnectServer,
                timer: 2000,
            });
            hideLoading();
        });
    }


}

function GetCKT_Prospectador() {
    let BranchOfficeId = $('#BranchOfficeId').val();
    $('#ProspectadorId').html('');

    if (ItsWithdrawal === true || ItsWithdrawal === "True" || ItsWithdrawal === "true" || BranchOfficeId === null && BranchOfficeId === '')
        return;

   
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.CKT_Prospectador,
            method: 'POST',
            data: { BranchId: BranchOfficeId },
            cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.anUnexpectedError,
                    timer: 2000,
                });
            }

            $('#ProspectadorId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#ProspectadorId').append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            if (dataValues.ckt_prospoectador !== '') {

                $('#ProspectadorId').val(dataValues.ckt_prospoectador).change();
            }



            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.failConnectServer,
                timer: 2000,
            });
            hideLoading();
        });
    

}

function GetUsersByBranch() {
    let BranchOfficeId = $('#BranchOfficeId').val();
    $('#ProspectadorId').html('');


    if (BranchOfficeId === null || BranchOfficeId === '' || ItsWithdrawal === false)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetUsersBranch,
        method: 'POST',
        data: { BranchId: BranchOfficeId },
        cache: false
    });

    request.done(function (data) {

        $('#ProspectadorId').html('');

        $('#ProspectadorId').append($('<option>', { value: '', text: labels.select }));
        $.each(data, function (i, item) {
            $('#ProspectadorId').append($('<option>', {
                value: item.Value,
                text: item.Text
            }));
        });


        if (dataValues.ckt_prospoectador !== '') {
            $('#ProspectadorId').val(dataValues.ckt_prospoectador).change();
        }


        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
        hideLoading();
    });
}
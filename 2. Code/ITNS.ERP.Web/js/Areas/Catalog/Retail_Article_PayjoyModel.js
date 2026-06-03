'use stric';
$(start);

function start() {
    $('#btnNew').click(NewRelation);
    $('#btnSearch').click(search);
    $('#btnSaveArticle_Payjoy').click(saveRelation);

    $('#MAddArticlePayjoy').on('hidden.bs.modal', function () {
        $('#ArticleId').val('').trigger('change');
        $('#PayjoyId').val('').trigger('change');
        $('#dynamicSpacer').css('height', '0px');
    });
}

function NewRelation() {
    $('#MAddArticlePayjoy').appendTo('body').modal('show');
}



function saveRelation() {

    var articleIds = $('#ArticleId').val();
    var payjoyIds = $('#PayjoyId').val();

    if (!articleIds || articleIds.length === 0) {
        Swal.fire({
            icon: "error",
            title: labels.error,
            html: 'Debe seleccionar al menos un artículo', 
            timer: 5000,
            allowOutsideClick: false,
        });
        return;
    }

    if (!payjoyIds || payjoyIds.length === 0) {
        Swal.fire({
            icon: "error",
            title: labels.error,
            html: 'Debe seleccionar al menos un modelo Payjoy',
            timer: 5000,
            allowOutsideClick: false,
        });
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.Save,
        method: 'POST',
        data: {
            ArticleId: articleIds,
            PayjoyId: payjoyIds
        },
        cache: false
    });

    request.done(function (data) {
        hideLoading();

        if (data.success) {

            Swal.fire({
                icon: "success",
                title: labels.information,
                html: labels.successfullyProcessed,
                timer: 5000,
                allowOutsideClick: false,
            });
            $('#MAddArticlePayjoy').appendTo('body').modal('hide');
            search();
        } else {
            Swal.fire({
                icon: "error",
                title: labels.error,
                html: data.message,
                timer: 5000,
                allowOutsideClick: false,
            });
            
        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: labels.error,
            html: labels.failConnectServer,
            timer: 5000,
            allowOutsideClick: false,
        });
    });
}

function DeleteItem(Id, ArticleName, PayJoyModel) {
    Swal.fire({
        icon: "question",
        title: "¿Desea eliminar esta relacion?",
        html: PayJoyModel + "  ---  " + ArticleName,
        showCancelButton: true,
        confirmButtonText: "Guardar",
        cancelButtonText: `Cancelar`
    }).then((result) => {
        /* Read more about isConfirmed, isDenied below */
        if (result.isConfirmed) {

           

            saveDeleteItem(Id);


        }
    });
}

function saveDeleteItem(Id) {
    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.Delete,
        method: 'POST',
        data: {
            Id
        },
        cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data.success) {
            Swal.fire({
                icon: "success",
                title: labels.information,
                html: "Eliminada correctamente",
                timer: 5000,
                allowOutsideClick: false,
            }).then(() => {
                search();
            });

        } else {
            Swal.fire({
                icon: "error",
                title: labels.error,
                html: labels.message,
                timer: 5000,
                allowOutsideClick: false,
            });

        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: labels.error,
            html: labels.failConnectServer,
            timer: 5000,
            allowOutsideClick: false,
        });

    });
}

function search() {
    showLoading(labels.processing);
    $('#retail_Article_PAyjoyModelForm').submit();

}

'use strict';
$(function () {

    $("#btnGeneric").removeClass("btn btn-outline-info")
        .addClass("btn btn-outline-danger")
        .html('<i class="fas fa-trash"></i> ' + labels.delete);

    $(document).on('change', '#selectAll', function () {
        if (this.checked) {
            $('#dtAppMovil').bootstrapTable('checkAll');
        } else {
            $('#dtAppMovil').bootstrapTable('uncheckAll');
        }
    });

    $('#dtAppMovil').on('check.bs.table uncheck.bs.table check-all.bs.table uncheck-all.bs.table', function () {
        var total = $('#dtAppMovil').bootstrapTable('getData').length;
        var selected = $('#dtAppMovil').bootstrapTable('getSelections').length;

        var selectAllCheckbox = $('#selectAll')[0];

        if (selected === 0) {
            selectAllCheckbox.checked = false;
            selectAllCheckbox.indeterminate = false;
        } else if (selected === total) {
            selectAllCheckbox.checked = true;
            selectAllCheckbox.indeterminate = false;
        } else {
            selectAllCheckbox.checked = false;
            selectAllCheckbox.indeterminate = true;
        }
    });

    $("#btnGeneric").on("click", function (e) {
        e.preventDefault();

        var mensaje = "Esta acción eliminará los elementos seleccionados.";
        Swal.fire({
            title: '¿Estás seguro?',
            text: mensaje,
            icon: "warning",
            showCancelButton: true,
            allowOutsideClick: false,
            allowEscapeKey: false,
            confirmButtonColor: 'green',
            cancelButtonColor: '#d33',
            confirmButtonText: labels.yes,
            cancelButtonText: labels.no,
            reverseButtons: true,
            animation: false,
        }).then((result) => {
            if (result.isConfirmed) {
                Delete();
            }
        });
    });

    $("#btnSearch").click(function () {
        showLoading("@Html.Raw(Resource.Processing)");
        $("#btnSearch").hide();
        $("#FormAppMovilShippingStatus").submit();
    });

});

function Delete() {
    var form = document.getElementById("FormAppMovilShippingStatus");

    $(form).find('input[name="selectedItems"]').remove();
    $(form).find('input[name="selectAllChecked"]').remove();

    var selectedRows = $('#dtAppMovil tbody input[type=checkbox]:checked')
        .closest('tr')
        .map(function () {
            return $(this).data('id'); // toma el data-id del tr
        }).get();

    if (!selectedRows.length) {
        SwalError("Debe seleccionar al menos un registro.");
        return;
    }

    // Crear inputs ocultos por cada selección
    selectedRows.forEach(function (id) {
        var input = document.createElement('input');
        input.type = 'hidden';
        input.name = 'selectedItems';
        input.value = id;
        form.appendChild(input);
    });

    var totalRows = $('#dtAppMovil tbody tr').length;
    var selectAllChecked = selectedRows.length === totalRows;

    var inputSelectAll = document.createElement('input');
    inputSelectAll.type = 'hidden';
    inputSelectAll.name = 'selectAllChecked';
    inputSelectAll.value = selectAllChecked;
    form.appendChild(inputSelectAll);

    var formData = new FormData(form);
    $.ajax({
        url: labels.urlDelete,
        method: 'POST',
        cache: false,
        data: formData,
        processData: false,
        contentType: false
    }).done(function (response) {
        hideLoading();
        $("#btnGeneric").show();

        if (response == 1) {
            SwalError("Debe seleccionar al menos un registro.");
        }
        if (response == 10) {
            window.location.href = labels.urlIni;
        }
    }).fail(function () {
        hideLoading();
        $("#btnGeneric").show();
        SwalError(labels.anUnexpectedError);
    });
}

function SwalError(message) {
    Swal.fire({
        icon: 'error',
        title: 'Error',
        html: message,
        allowOutsideClick: false,
        animation: false,
    });
}

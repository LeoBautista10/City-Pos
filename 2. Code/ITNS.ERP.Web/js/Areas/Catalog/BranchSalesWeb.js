'use strict';

$(start);

function start() {
    
    $('#btnNew').click(newWarehouseSalesWeb);
}

function newWarehouseSalesWeb() {
    $('#MAddBranchOffice').appendTo('body').modal('show');
}



$('#btnSaveMBranchOffice').click(function () {
    var branchOfficeIds = $('#BranchOfficeId').val();
    if (branchOfficeIds == "" || branchOfficeIds.length === 0)
        return;

    showLoading(labels.processing);

    $.ajax({
        url: urls.SaveBranchOffice,
        method: 'POST',
        data: {
            BranchOfficeId: branchOfficeIds,
           
        },
        success: function (data) {
            hideLoading();
            if (data.success) {

                Swal.fire({
                    icon: "success",
                    title: "Ok",
                    html: labels.successfullyProcessed,
                    timer: 2000,
                }).then(() => {
                    $('#MAddBranchOffice').modal('hide');
                    location.reload();
                })

                   
                
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    html: labels.anUnexpectedError,
                    timer: 2000,
                });
            }
        },
        error: function () {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Error",
                html: labels.failConnectServer,
                timer: 2000,
            });
        }
    });
});



function deleteBranchEcommerce(warehouseId) {
    Swal.fire({
        title: '¿Estás seguro?',
        text: "No podrás revertir esta acción",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: labels.delete,
        cancelButtonText: labels.cancel
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: urls.DeleteBranchOffice, 
                method: 'POST',
                data: { Id: warehouseId },
                success: function (data) {
                    if (data.success) {
                        $('#dtBranchSalesWeb').bootstrapTable('remove', {
                            field: 'Cat_WarehouseId_FK',
                            values: [warehouseId]
                        });
                        Swal.fire({
                            icon: 'success',
                            title: '¡Eliminado!',
                            text: 'La sucursal se ha eliminado correctamente',
                            timer: 2000,
                            showConfirmButton: false
                        }).then(() => {
                            location.reload();
                        });
                    } else {
                        Swal.fire({
                            icon: "error",
                            title: "Error",
                            html: labels.anUnexpectedError,
                            timer: 2000
                        });
                    }
                },
                error: function () {
                    Swal.fire({
                        icon: "error",
                        title: "Error",
                        html: labels.failConnectServer,
                        timer: 2000
                    });
                }
            });
        }
    });
}
'use strict';
$(start);
let InventoryIdProcessing = "";
const extensionValid = ['jpg', 'png', 'jpeg', 'gif'];

function start() {
    
    $('#btnNew').click(showModalNewAuditInventory);
    $('#Audit_WarehouseId').change(GetSellerByWarehouse);
    $('#btnSearch').click(search);
    $("#files-open-inventory").change(filesOpenInventoryChange);
    $("#files-close-inventory").change(filesCloseInventoryChange);
    
}

function showModalNewAuditInventory() {
    $('#openNewAuditInventoryModal').appendTo('body').modal('show');
}

function addAudit() {
    let inputsToValidte = $('#openNewAuditInventoryModal :input');

    let valid = validateInputs(inputsToValidte);
    if (valid)
        saveAudit();
}

function saveAudit() {
    showLoading(labels.processing);

    let Audit_WarehouseId = $('#Audit_WarehouseId').val();
    let Audit_Auditors = $('#Audit_Auditors').val();
    let Audit_Sellers = $('#Audit_Sellers').val();
    let fileUpload = $("#files-open-inventory").get(0);
    let GroupsToAudit = $('#GroupsToAudit').val();

    let formData = new FormData();
    formData.append('WarehouseId', Audit_WarehouseId);

    for (let a = 0; a < Audit_Auditors.length; a++) 
        formData.append('Auditors', Audit_Auditors[a]);
    
    for (let s = 0; s < Audit_Auditors.length; s++) 
        formData.append('Sellers', Audit_Sellers[s]);
    
    var files = fileUpload.files;
    for (let i = 0; i < files.length; i++) 
        formData.append('FilesOpen', files[i]);

    for (let i = 0; i < GroupsToAudit.length; i++)
        formData.append('GroupsToAudit', GroupsToAudit[i]);


  
 

    var request = $.ajax({
        url: urls.OpenInventory
        , method: 'POST'
        , data: formData
        , cache: false
        , processData: false
        , contentType: false
    });

    request.done(function (data) {

        if (data === 2) {
            hideLoading();
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: "Hay una auditoria sin finalizar en esta sucursal, no es posible llevar acabo otra auditoria.",
                timer: 6000,
            });

            return;
        }

        if (data === 9) {
            hideLoading();
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: "El Almacén se encuentra con TMA´S abiertas.",
                timer: 6000,
            });

            return;
        }


        if (data === 0 || data === 3 || data === 4) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });

            return;
        }


        hideLoading();
        $('#openNewAuditInventoryModal').appendTo('body').modal('hide');

        Swal.fire({
            icon: "success",
            //title: "Oops...",
            html: labels.successfullyProcessed,
            timer: 2000,
        }).then(() => {

            search();
        });
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });
}

function GetSellerByWarehouse() {

    let WarehouseId = $('#Audit_WarehouseId').val();
    $('#Audit_Sellers').html('');
    if (!WarehouseId)
        return;

    var request = $.ajax({
        url: urls.GetSellers
        , method: 'POST'
        , data: { BranchId: WarehouseId }
        , cache: false
    });

    request.done(function (data) {

        console.warn(data);
        $('#Audit_Sellers').append($('<option>', { value: '', text: labels.select }));
        $.each(data, function (i, item) {
            $('#Audit_Sellers').append($('<option>', {
                value: item.Value
                , text: item.Text
                , Selected: item.Selected
            }));
        });

        hideLoading();

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });
}

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#AuditInventoryFrm').submit();
}

function showModalFinishAudit(InventoryId, Folio) {
    if (!InventoryId)
        return;

    ItsPossibleToCloseTheAudit(InventoryId, Folio).then((data) => {
        if (data === true) {
            Swal.fire({
                icon: "question",
                title: `¿Esta de acuerdo en finalizar la auditoria ${Folio}?`,
                html: "Nota: Una vez finalizada la auditoria, no es posible editar los datos!!",

                allowOutsideClick: false,
                showCancelButton: true,
                cancelButtonText: labels.Cancel,
                confirmButtonText: labels.Save,


            }).then((result) => {
                if (result.isConfirmed) {
                    InventoryIdProcessing = InventoryId;
                    filesFinishAudit(Folio);
                    return;
                    ///saveFinishAudit(InventoryId, Folio);
                }

            });
        }
    });
}

function ItsPossibleToCloseTheAudit(InventoryId, Folio) {
    showLoading(labels.processing);

    return new Promise((resolve) => {
        var request = $.ajax({
            url: urls.ItsPossibleToCloseTheAudit
            , method: 'POST'
            , data: { InventoryAuditId: InventoryId }
            , cache: false
        });

        request.done(function (data) {

            hideLoading();
            if (data === true) 
                resolve(true);

            Swal.fire({
                icon: "warning",
                title: "OK",
                html: "Favor de reasignar Series a Productos",
                timer: 2000,
            }).then(() => {

                let container = $('#seriesContainer');
                container.html("");
                let html = '<ul class="list-group">';
                data.SeriesToReassign.forEach(serie => {
                    //let html = `
                    //                <div class="row mb-2" data-warehouseid="${serie.WarehouseId}">
                    //                    <input type="hidden" name="SerieIds" value="${serie.Id}" />
                    //                <div class="col-md-6">
                    //                    <label><strong>${serie.Serie}</strong></label> <!-- Serie visible -->
                    //                </div>
                    //                <div class="col-md-6">
                    //                    <select name="SelectedItem_${serie.Id}" class="form-control comboBox">
                    //                        ${$("#comboTemplate").html()}
                    //                    </select>
                    //                </div>
                    //                </div>`;

                     html += `<li data-warehouseid="${serie.WarehouseId}" class="list-group-item">
                                 <div class="row">
    <div class="col-md-4">
        <input type="hidden" name="SerieIds" value="${serie.Id}" />
        <label><strong>${serie.Serie}</strong></label> <!-- Serie visible -->
    </div>
    <div class="col-md-6">
        <select name="SelectedItem_${serie.Id}" class="form-control comboBox devicesImeis">
            ${$("#comboTemplate").html()}
        </select>
    </div>
</div>
                                </li>`;
                    
                });
                html += '</ul>';
                container.append(html);
                //comboBox();
                /*$(".comboBox").select2();*/

                $("#folioSpan").text("Folio: " + Folio);
                $('#pvItemSerialize').appendTo('body').modal('show');

                $('.devicesImeis').select2({
                    dropdownParent: $('#pvItemSerialize')
                });

            });

            resolve(false);
        });

        request.fail(function (jqXHR, textStatus) {
            resolve(false);
        });
    });
    
}

function filesFinishAudit(Folio) {
    $('#TittleClose_FOlio').html(Folio);
    $('#FilesCloseAuditInventoryModal').appendTo('body').modal('show');
    
}


function saveFinishAudit() {

    let InventoryId = InventoryIdProcessing;
    let fileUpload = $("#files-close-inventory").get(0);
    var files = fileUpload.files;

    let formData = new FormData();
    formData.append('InventoryId', InventoryId);
    for (let i = 0; i < files.length; i++) 
        formData.append('FilesClose', files[i]);

    if (!InventoryId)
        return;
    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.FinishInventoryAudit
        , method: 'POST'
        , data: formData
        , cache: false
        , processData: false
        , contentType: false
    });

    request.done(function (data) {

        hideLoading();
        Swal.fire({
            icon: "success",
            title: "OK",
            html: labels.successfullyProcessed,
            timer: 2000,
        }).then(() => {
            search();
        });

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });

    request.always(function () {
        InventoryIdProcessing = "";
    });
    
}

function showModalCancel(InventoryId, Folio) {
    if (!InventoryId)
        return;

    Swal.fire({
        icon: "question",
        title: `¿Esta de acuerdo en cancelar la auditoria ${Folio}?`,
        //html: "",
        allowOutsideClick: false,
        showCancelButton: true,
        cancelButtonText: labels.Cancel,
        confirmButtonText: labels.Save,
    }).then((result) => {
        if (result.isConfirmed) {
            saveCancelAudit(InventoryId);
        }

    });
}

function saveCancelAudit(InventoryId) {


    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.CancelAudit
        , method: 'POST'
        , data: { Inventory: InventoryId }
        , cache: false
    });

    request.done(function (data) {

        hideLoading();

        if (data == 1) {

            Swal.fire({
                icon: "success",
                title: "OK",
                html: labels.successfullyProcessed,
                timer: 2000,
            }).then(() => {
                search();
            });

        } else {

            Swal.fire({
                icon: "warning",
                title: "Atención",
                html: "No se pudo cancelar el inventario. Puede que ya esté en un estatus no permitido.",
                timer: 3000,
            });

        }

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });
}

function ReassignmentSerie() {
    let reasignaciones = [];
    let valid = true;
    $('input[name="SerieIds"]').each(function () {
        let serieId = $(this).val();


        let row = $(this).closest('li');
        let warehouseId = row.data('warehouseid');


        let articleId = $(`select[name="SelectedItem_${serieId}"]`).val();
        if (!articleId || articleId === "") {
            valid = false;
            return false; // corta el each
        }

        if (articleId && articleId !== "") {
            reasignaciones.push({
                SerieId: parseInt(serieId),
                WarehouseId: parseInt(warehouseId),
                ArticleId: parseInt(articleId)
            });
        }
    });
    if (!valid) {
        Swal.fire({
            icon: "warning",
            title: "Atención",
            text: "Debe seleccionar un producto para todas las series antes de guardar.",
        });
        return;
    }

    if (reasignaciones.length === 0) {
        Swal.fire("Error", "Debe asignar al menos una serie a un producto.", "warning");
        return;
    }

    console.log(reasignaciones);
    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.ReassignmentSerie
        , method: 'POST'
        , data: { Listseries: reasignaciones }
        , cache: false
    });
    request.done(function (data) {

        hideLoading();
        Swal.fire({
            icon: "success",
            title: "OK",
            html: labels.successfullyProcessed,
            timer: 2000,
        }).then(() => {
            search();
        });

    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });


}

function filesOpenInventoryChange() {
    var files = $(this)[0].files;
    
    $("#preview-container-open").empty();
    let ToCleanIFiles = false;
    if (files.length > 0) {
        for (var i = 0; i < files.length; i++) {


            let Filename = files[i].name;
            var fileExtension = Filename.substring(Filename.lastIndexOf('.') + 1);

            

            if (!validateImage(fileExtension, extensionValid)) {
                ToCleanIFiles = true;
                break;
            }

            var reader = new FileReader();
            reader.onload = function (e) {
                
                let htmlPreviewIMG = `<div class='preview'><img src='${e.target.result}'> 
                                        <button class='deleteOpenImg icon-overlay btn btn-outline-danger'
                                        onclick="removeImgOpenInventory(this,'${Filename}')"><i class="fas fa-trash"></i></button></div>`;
                $(htmlPreviewIMG).appendTo("#preview-container-open");
            };
            reader.readAsDataURL(files[i]);
        }
        
    }

    if (ToCleanIFiles === true) {
        let ExtensionTxt = extensionValid.join(',');
        Swal.fire({
            icon: "warning",
            title: "Archivos con extensión invalida",
            html: `Solo se permiten archivos con extensión ${ExtensionTxt}`,
            allowOutsideClick: false,
            //confirmButtonText: labels.Save,
        }).then((result) => {
            $("#files-open-inventory").val("");
            $("#preview-container-open").empty();
        });
    }
    
}


function removeImgOpenInventory(e, fileName) {
    const dt = new DataTransfer()
    const input = document.getElementById('files-open-inventory');
    const { files } = input;
    
    for (let i = 0; i < files.length; i++) {
        const file = files[i];

        if (file.name !== fileName) {
            dt.items.add(file); 
        }
    }
    $(e).parent('.preview').remove();
    document.getElementById('files-open-inventory').files = dt.files;
}

function filesCloseInventoryChange() {
    var files = $(this)[0].files;
    $("#preview-container-close").empty();
    let ToCleanIFiles = false;
    if (files.length > 0) {
        for (var i = 0; i < files.length; i++) {

            let Filename = files[i].name;

            var fileExtension = Filename.substring(Filename.lastIndexOf('.') + 1);

            if (!validateImage(fileExtension, extensionValid)) {
                ToCleanIFiles = true;
                break;
            }
            var reader = new FileReader();
            reader.onload = function (e) {
              
                let htmlPreviewIMG = `<div class='preview'><img src='${e.target.result}'> <button class='deleteCloseImg icon-overlay btn btn-outline-danger' onclick="removeImgCloseInventory(this,'${Filename}')"><i class="fas fa-trash"></i></button></div>`;
                $(htmlPreviewIMG).appendTo("#preview-container-close");
            };
            reader.readAsDataURL(files[i]);
        }

    }

    if (ToCleanIFiles === true) {
        let ExtensionTxt = extensionValid.join(',');
        Swal.fire({
            icon: "warning",
            title: "Archivos con extensión invalida",
            html: `Solo se permiten archivos con extensión ${ExtensionTxt}`,
            allowOutsideClick: false,
            //confirmButtonText: labels.Save,
        }).then((result) => {
            $("#files-close-inventory").val("");
            $("#preview-container-close").empty();
        });
    }


}

function removeImgCloseInventory(e, fileName) {
    const dt = new DataTransfer()
    const input = document.getElementById('files-close-inventory');
    const { files } = input;

    for (let i = 0; i < files.length; i++) {
        const file = files[i];

        if (file.name !== fileName) {
            dt.items.add(file);
        }
    }
    $(e).parent('.preview').remove();
    document.getElementById('files-close-inventory').files = dt.files;


}


function showModalDownload(InventoryId, Folio) {
    if (!InventoryId)
        return;

    let inputOptions = {
        "Complete": "Completo",
        "Diferences": "Sólo Diferencias"
    }
    Swal.fire({
        icon: "question",
        title: `¿Descargar Excel, folio ${Folio}?`,
        input: "radio",
        inputOptions,
        inputValidator: (value) => {
            if (!value) {
                return "Favor de seleccionar una Opción!";
            }
        },
        allowOutsideClick: false,
        showCancelButton: true,
        confirmButtonText: "Descargar",
        cancelButtonText: labels.Cancel,
    }).then((result) => {
        if (result.isConfirmed === true)
            downloadExcel(InventoryId, result.value === 'Complete');
    });
}

function downloadExcel(InventoryId, complete) {
    const url = `${urls.GetFileExcel}?InventoryId=${InventoryId}&Complete=${complete}`;
    window.location.href = url;
}

function CancelAudit(AuditId, Folio) {

    Swal.fire({
        icon: "question",
        title: `¿Cancelar la auditoria con folio ${Folio}?`,
        html:"<small>una vez cancelada, no sera posible recuperar la información!!</small>",
        allowOutsideClick: false,
        showDenyButton: true,
        confirmButtonText: "Aceptar",
        denyButtonText: "Rechazar",
    }).then((result) => {
        if (result.isConfirmed === true) {
            saveCancelAudit(AuditId);
        }
    });
}



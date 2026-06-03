'use strict';
$(start);

function start() {
    getMachinebyPorcees();
    $('#Folio').select2({
        minimumInputLength: 1,
        ajax: {
            url: urls.GetFile,
            type: 'POST',
            dataType: 'json',
            data: function (params) {
                var query = {
                    search: params.term,
                    allStatus: true,
                    type: 'public'
                }
                return query;
            },
            processResults: function (data) {
                return {
                    results: $.map(data, function (item) {
                        return {
                            text: item.Text,
                            id: item.Value
                        }
                    })
                };
            }
        }
    });


    $('#Process').change(getMachinebyPorcees);
    
}



function LogSee(Id) {


    showLoading(labels.processing);

    var model = {
        Id: Id
    };

    var request = $.ajax({
        url: urls.LogSee
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            $('#pvTracking').appendTo("body").modal("show");
            $("#dtLoadLog").bootstrapTable('load', data);

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
}


function StartOrder(Id, Folio) {

    $('#orderIdHidden').val(Id);
    $('#orderFolio').text(Folio);

   
    $('#files-close-ecommerce').val('');
    $('#preview-container-close').empty();

    $('#pvStartOrder').appendTo("body").modal("show");
}

function ConfirmStartOrder() {

    var Id = $("#orderIdHidden").val();
    var comment = $("#startComment").val().trim();


    if (!Id) return;

  
    if (!comment) {

        $('#startComment').addClass('is-invalid');

        Swal.fire({
            icon: "warning",
            title: "Comentario requerido",
            text: "Debes agregar un comentario para continuar"
        });

        $('#startComment').focus();
        return;
    } else {
        $('#startComment').removeClass('is-invalid');
    }

    showLoading(labels.processing);

    var fileUpload = $("#files-close-ecommerce").get(0);
    var files = fileUpload.files;

    var formData = new FormData();
    formData.append('__RequestVerificationToken', getToken());
    formData.append('Id', Id);
    formData.append('Comment', comment);

   
    for (let i = 0; i < files.length; i++) {
        formData.append('Images', files[i]);
    }

    $.ajax({
        url: urls.StartOrder,
        method: "POST",
        data: formData,
        cache: false,
        processData: false,
        contentType: false
    })
        .done(function (data) {

            hideLoading();

            if (data) {

                $('#pvStartOrder').modal("hide");

                Swal.fire({
                    icon: "success",
                    title: "Orden iniciada"
                }).then(() => {
                    window.location.href = urls.Index;
                });

            } else {
                Swal.fire("Error", labels.anUnexpectedError, "error");
            }
        })
        .fail(function () {
            hideLoading();
            Swal.fire("Error", labels.failConnectServer, "error");
        });
}
$('#files-close-ecommerce').on('change', function () {

    const files = this.files;
    const previewContainer = $("#preview-container-close");
    previewContainer.empty();

    const extensionValid = ['jpg', 'jpeg', 'png', 'gif', 'webp']; 
    let ToCleanIFiles = false;

    if (files.length > 0) {

        for (let i = 0; i < files.length; i++) {

            let file = files[i];
            let Filename = file.name;

         
            let fileExtension = Filename.split('.').pop().toLowerCase();

      
            if (!extensionValid.includes(fileExtension)) {
                ToCleanIFiles = true;
                break;
            }

    
            if (!file.type.startsWith('image/')) continue;

            let reader = new FileReader();

            reader.onload = function (e) {

                let htmlPreviewIMG = `
                    <div class='preview'>
                        <img src='${e.target.result}'>
                        <button class="deleteCloseImg icon-overlay btn btn-outline-danger"
                            data-name="${Filename}"
                            onclick="removeImgCloseInventory(this)">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>`;

                $(htmlPreviewIMG).appendTo(previewContainer);
            };

            reader.readAsDataURL(file);
        }
    }


    if (ToCleanIFiles) {

        let ExtensionTxt = extensionValid.join(',');

        Swal.fire({
            icon: "warning",
            title: "Archivos con extensión invalida",
            html: `Solo se permiten archivos con extensión ${ExtensionTxt}`,
            allowOutsideClick: false,
        }).then(() => {
            $('#files-close-ecommerce').val("");
            previewContainer.empty();
        });
    }
});
function removeImgCloseInventory(btn, fileName) {

    const input = document.getElementById('files-close-ecommerce');
    const dt = new DataTransfer();

    for (let i = 0; i < input.files.length; i++) {

        let file = input.files[i];

        if (file.name !== fileName) {
            dt.items.add(file);
        }
    }

    input.files = dt.files;

    $(btn).closest('.preview').remove();
}
function OpenEvent(Id, folio, eventType, isPaused) {

    $("#orderId").val(Id);
    $("#pauseComment").val("");

    // PAUSAR
    if (eventType == 2) {

        $("#eventType").val(2);

        $("#modalTitle").html('<i class="fas fa-pause"></i> Pausar');
        $("#modalText").html(`¿Desea pausar la orden <strong>${folio}</strong>?`);
        $("#btnConfirm").html('<i class="fas fa-pause"></i> Pausar');

        $("#commentContainer").show();
    }

    // REANUDAR
    else if (eventType == 3) {

        $("#eventType").val(3);

        $("#modalTitle").html('<i class="fas fa-play"></i> Reanudar');
        $("#modalText").html(`¿Desea reanudar la orden <strong>${folio}</strong>?`);
        $("#btnConfirm").html('<i class="fas fa-play"></i> Reanudar');

        $("#commentContainer").hide();
    }

    // CERRAR
    else if (eventType == 4) {

        $("#eventType").val(4);

        $("#modalTitle").html('<i class="fas fa-check"></i> Cerrar');
        $("#modalText").html(`¿Desea cerrar la orden <strong>${folio}</strong>?`);

        $("#btnConfirm").html('<i class="fas fa-check"></i> Cerrar');

        
        $("#commentContainer").show();
    }

    $('#pvPause').appendTo("body").modal("show");
}
function ConfirmEvent() {

    var Id = $("#orderId").val();
    var comment = $("#pauseComment").val().trim();
    var eventType = $("#eventType").val();

    if (!Id) return;

   
    if ((eventType == 2 || eventType == 4) && !comment) {
        Swal.fire({
            icon: 'warning',
            title: 'Campo requerido',
            text: 'Debes escribir un comentario'
        });
        return;
    }

    showLoading(labels.processing);

    $.ajax({
        url: urls.AddEvent,
        method: "POST",
        data: {
            Id: Id,
            Comment: comment,
            EventTypeEnum: eventType
        }
    })
        .done(function (data) {
            hideLoading();

            if (data) {
                $('#pvPause').modal("hide");
                window.location.href = urls.Index;
            } else {
                alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
            }
        })
        .fail(function () {
            hideLoading();
        });
}

function OpenEvClose(Id, folio, flowType) {

    $('#evOrderId').val(Id);
    $('#evFolio').text(folio);

    $('#evComment').val('');
    $('input[name="evResultado"]').prop('checked', false);

    $('#evFlowType').val(flowType);


    if (flowType == 1) {
        $('#evModalTitle').html('<i class="fas fa-check-circle"></i> Evaluar cierre técnico');
        $('#evQuestion').text('¿El trabajo quedó correctamente realizado?');
        $('#evLabelYes').text('Sí, enviar a evaluación');
        $('#evLabelNo').text('No, regresar a asignación');
        $('#evBtnConfirm').removeClass('btn-success').addClass('btn-primary');
    }
    else if (flowType == 2) {
        $('#evModalTitle').html('<i class="fas fa-check"></i> Aprobar trabajo');
        $('#evQuestion').text('¿Deseas aprobar el trabajo realizado?');

       
        $('#evLabelYes').text('Sí, enviar a finalizar');
        $('#evLabelNo').text('No, regresar a retrabajo');

        $('#evBtnConfirm').removeClass('btn-primary').addClass('btn-success');
    }
    else if (flowType == 3) {
        $('#evModalTitle').html('<i class="fas fa-flag-checkered"></i> Finalizar orden');
        $('#evQuestion').text('¿Deseas finalizar la orden de trabajo?');

        $('#evLabelYes').text('Sí, finalizar');

       
        $('#evLabelNo').closest('label').hide();  
      

      
        $('input[name="evResultado"][value="true"]').prop('checked', true);

        $('#evBtnConfirm')
            .removeClass('btn-primary btn-success')
            .addClass('btn-danger');
    }
    else {
        
        $('#evLabelNo').closest('label').show();
    }

    $('#pvEvClose').appendTo("body").modal("show");
}
function ConfirmEvClose() {

    showLoading(labels.processing);

    let Id = $('#evOrderId').val();
    let flowType = parseInt($('#evFlowType').val());
    let aprobado = $('input[name="evResultado"]:checked').val();
    let comment = $('#evComment').val();

   
    if (flowType !== 3 && aprobado === undefined) {
        hideLoading();
        Swal.fire({
            icon: 'warning',
            title: 'Campo requerido',
            text: 'Selecciona una opción'
        });
        return;
    }

 
    if (!comment) {
        hideLoading();
        Swal.fire({
            icon: 'warning',
            title: 'Campo requerido',
            text: 'Escribe un comentario'
        });
        return;
    }

    $.ajax({
        url: urls.ProcessEvaluation,
        method: "POST",
        data: {
            Id: Id,
          
            Aprobado: flowType === 3 ? true : (aprobado === "true"),
            Comment: comment,
            flujoType: flowType
        }
    })
        .done(function (data) {

            hideLoading();

            if (data.redirectTo) {
                window.location.href = data.redirectTo;
                return;
            }

            if (data) {
                $('#pvEvClose').modal("hide");
                window.location.href = urls.Index;
            } else {
                alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
            }
        })
        .fail(function () {
            hideLoading();
        });
}

function getMachinebyPorcees() {
    $('#Machine').html('');
    var group = $('#Process').val();
    if (group === null || group === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetMachineByProcessId
        , method: 'POST'
        , cache: false
        , data: { ProcessId: group }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#Machine').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Machine').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.Machine !== '0')
            $('#Machine').val(dataValues.Machine).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
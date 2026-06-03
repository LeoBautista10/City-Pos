'use strict';



$(start);
function start() {



    $("#btnSave").click(saveFinish);
    $("#btnUnfinished").click(saveUnfinished);
    $('.inputsAlcolimetros').hide('slow');
    $('.inputsIngQA').hide('slow');
    $('#btnAddAlcolimetros').click(openModalAlcolimetros);
    $('.btnDeleteBreathalysers').click(DeleteBreathalysers);
    $('#NoSerie').change(noserieChange);
    $('#btnAddAlcolimetros').prop('disabled', true);
    $('#CustomerId').change(customerChange);
    customerChange();
    $('.ResponsibleDepartment').change(responsibleDepartmentChange);
    responsibleDepartmentChange();
    $('#btnSearch').click(search);



    $('#Folios').change(changeFolio);
    $('#btnOpenModalComment').click(OpenModalComment)//aqui
    $('#btnSaveComment').click(SaveComment)
    $('#search').click(searhContract)
    $('#btnOpenModalCommentDiagnodtics').click(OpenModalCommentDiagnostics)//aqui
    $('#btnSaveCommentDiagnostics').click(SaveCommentDiagnostics)//aqui
    $("#btnOpenModalSpareParts").click(OpenModalSpareParts);




    $('#DischargeDate').val(labels.DateNow);

 
    if (dataValues.Action === "AnswerQuestionnaire") {
        $('#navQuestionnaire').tab('show');
    }
    if (dataValues.Action === "Support") {
        $('#navSupoport').tab('show');
    }

    $('#Serie').keydown(serieKeydown);
    searhContract();
    $('#SerieList').keydown(serieListKeydown)

    $('#btnExit').click(clearExist);

    switch (dataValues.Action) {
        case "Create":
            inputsAlcolimetrsoReadOnly();
            break;
        case "Edit":
            if (dataValues.statusId === "1") {
                $('.infoReadOnly :input').prop("disabled", false);
            }
            let department = $('.ResponsibleDepartment').val();
            if (department === "2" || department === 2) {
                $('.infoReadOnly :input').prop("disabled", true);
                $('.BreathalysersStatus').prop("disabled", false);
                $('.CommentBreathalysers').prop("disabled", false);

                
            }
            $('.divSerieList').hide('slow');
            break;
        case "Detail":
            $('.infoReadOnly :input').prop("disabled", true);
            break;
        case "AnswerQuestionnaire":
            $('.infoReadOnly :input').prop("disabled", true);
            $('.divSerieList').hide('slow');
            break;
        case "Support":
            $('.infoReadOnly :input').prop("disabled", true);

            break;

    }

}
/////////////////////////refacciones///////////////////

function OpenModalSpareParts() {
    $('#SO_Id').empty();

    loadOV();
    

    $('#pvModalSpareParts').appendTo('body').modal('show');
}


function loadOV() {
    var Id = $('#customerIdHidden').val();
    console.log(Id)

    if (Id == null || Id == '' || Id == undefined)
        return;

    var request = $.ajax({
        url: urls.GetSaleOrder
        , method: 'POST'
        , data: { Id: Id }
        , cache: false
    });


    request.done(function (data) {
        $('#SO_Id').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#SO_Id').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });
  /* Loading();*/
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}


$('#btnAddSO').click(addSo);
//SO = SALE ORDER
function addSo() {
    var Id = $('#SO_Id').val();
    //console.log("here "+Id);

    if (Id == null || Id == '' || Id == undefined)
        return;

    var request = $.ajax({
        url: urls.GetSaleOrderInformation
        , method: 'POST'
        , cache: false
        , data: { Id: Id }
    });


    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        console.log(data)


        var Id = data.Id;
        var Prefix = data.Prefix;
        var Warehouse = data.Warehouse;


        //if (!validationAddSO(Id)) {
        //    // Mostrar el mensaje y ocultarlo después de 5 segundos
        //    $('#spanExist2').show();

        //    setTimeout(function () {
        //        $('#spanExist2').hide();
        //    }, 1000); // 5000 milisegundos = 5 segundos

        //    return; // Salir de la función si la validación falla
        //}



                    // Agrega el equipo aquí
        $('#pvModalSpareParts').appendTo('body').modal('hide');
        showLoading(labels.processing);
        var tbody = $('#dtRefacciones tbody');
                    var index = tbody.children().length;

                    var html = htmlToAddSO(
                        index,
                        Id,
                        Prefix,
                        Warehouse
                    );
                    $(html).appendTo(tbody);
                    clean();
                    hideLoading();
      



    });

}

function htmlToAddSO(index, Id, Prefix, Warehouse) {
    var html = '';

    html += '<tr>' +
        '<input type = "hidden" name = "LstSpareParts[' + index + '].SO_Id" value = "' + Id + '" data_SOId="" />';
    html += '<td><input type="hidden" name="LstSpareParts[' + index + '].Prefix" value="' + Prefix + '" />';
    html += Prefix + '</td>';
    html += '<td><input type="hidden" class="Code" name="LstSpareParts[' + index + '].Warehouse" value="' + Warehouse + '" />';
    html += Warehouse + '</td>';
    // Agregar el botón de eliminar
    html += '<td><button type="button" class="btn btn-outline-danger btn-xs deleteRow"><i class="far fa-trash-alt"></i></button></td>';

    html += '</tr>';

    return html;
}
$(document).on('click', '.deleteRow', function () {
    $(this).closest('tr').remove();
});
function validationAddSO(Id) {
    var valid = true;

    //var checked = document.getElementById('checkManual').checked;


    if (!ExistSO(Id)) {
        valid = false;
    }


    return valid;
}
function ExistSO(Id) {
    var valid = true;
    var tr = $('#dtRefacciones tbody tr');

    $.each(tr, function (i, e) {
        var _ArticleId = $(e).find('input[data_SOId]').val();
        if (ArticleId === _ArticleId) {
            valid = false;
            return false;
        }
    });

    return valid;
}



    var contactDelete = []; // Variable para almacenar los IDs eliminados


    $('.deleteSO').click(function () {
        var fileId = $(this).data('id'); // Obtiene el ID del archivo a eliminar
        var row = $(this).closest('tr'); // Obtiene la fila que contiene el botón de eliminar


        // Oculta la fila en el HTML
        row.hide();

        contactDelete.push(fileId);

        console.log(contactDelete)
    });



////////////////////////////////////////////////////////





function saveFinish() {
    save();
};

function saveUnfinished() {
    $('#Unfinished').val(true);
    $("#btnUnfinished").hide();
    save();
}


function save() {
    showLoading(labels.processing);
    $("#btnSave").hide();
    $('.inputsAlcolimetros :input').prop('disabled', false);
    $('.infoReadOnly :input').prop("disabled", false);
    $("#FoliosForm").submit();
}

function acceptAsignacion() {
    var Id = $('#IdHiddenFolio').val();


    var table = document.getElementById("dtComment");
    var technicians = []; // arreglo para almacenar los valores de los técnicos

    /// Recubero todas las filas de la tabla
    var rows = table.getElementsByTagName("tr");

    // iteracion sobre las filas 
    for (var i = 1; i < rows.length; i++) {
        var row = rows[i];

        ///contenido de la celda en la columna de técnicos 
        var cellTechnician = row.cells[1].textContent;

        // Agregar el valor al arreglo de técnicos
        technicians.push(cellTechnician);
    }

    // Convierte el array de técnicos en una cadena separada por comas
    var comment = technicians.join(', ');
    var statusId = 2;
    var request = $.ajax({
        url: urls.TechnicalConfirm,
        method: 'POST',
        data: { Id: Id, statusId: statusId, comment: comment },
        cache: false
    });

    request.done(function (data) {
        if (data) {
            hideLoading();
            window.location.href = "/Service/Folios/Index";
        }
        else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });

}


function serieKeydown(e) {
    
    if (e.which === 9 || e.which === 13) {  // 9 es el código de tecla para "Tab"
        searhContract();  // Llamar a la función onto() cuando se presiona "Tab"
    }
}



function cleanModal() {
    $('#tech').text(null);
    $('#customer').text(null);
    $('#Direction').text(null);
    $('#model').text(null);
    $('#Serie').text(null);
    $('#description').text(null);
    $('#vendor').text(null);

  
}
function changeFolio() {
    

    var Id = $('#Folios').val()

    var request = $.ajax({
        url: urls.GetInfoFolio,
        method: 'POST',
        data: { Id: Id },
        dataType: "json",
        cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.notfound, labels.notfound, 'fa fa-times-circle');
            $('#IdHidden').val(null);
            $('#tech').text(null);
            $('#customer').text(null);
            $('#Direction').text(null);
            $('#model').text(null);
            $('#Serie').text(null);
            $('#description').text(null);
            $('#vendor').text(null);
            $('#status').text(null);
            hideLoading();

            return;
        } else {
            $('#IdHidden').val(data.IdFolio);
            $('#tech').text(data.NameTecnichal);
            $('#customer').text(data.nameCustomer);
            $('#Direction').text(data.Direction);
            $('#model').text(data.Code);
            $('#Serie').text(data.Serie);
            $('#description').text(data.Description);
            $('#vendor').text(data.NameLegal);
            $('#status').text(data.StatusFolio);
            hideLoading();
        }
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    });


}
function searhContract() {

    var NoSerie = $('#Serie').val();

    if (NoSerie === null || NoSerie === "" || NoSerie === undefined)
        return;
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetInfo,
        method: 'POST',
        data: { NoSerie: NoSerie },
        dataType: "json",
        cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.notfound, labels.notfound, 'fa fa-times-circle');
            $('#model').text(null);
            $('#description').text(null);
            $('#vendor').text(null);
            $('#type').text(null);
            $('#status').text(null);
            $('#expiration').text(null);
            $('#register').text(null);
            $('#ubication').text(null);
            $('#ContractId').val(null)
            $('#warehouse').text(null);
            hideLoading();

            return;
        } else {
            $('#model').text(data.Model);
            $('#description').text(data.Description);
            $('#vendor').text(data.SoldBy);
            $('#type').text(data.TypeContract);
            $('#status').text(data.ContractStatus);
            $('#expiration').text(data.EndDate);
            $('#register').text(data.CustomerName);
            $('#ubication').text(data.CustomerAddress);
            $('#ContractId').val(data.Id);
            $('#warehouse').text(data.whareHouseName);
            $('#customerIdHidden').val(data.CustomerId);

            hideLoading();
        }
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        //alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });



}

function OpenModalComment() {

    $('#pvComment').appendTo('body').modal('show');
}
function SaveComment() {
    showLoading(labels.processing);

    var today = new Date();
    var year = today.getFullYear();
    var month = today.getMonth() + 1;
    var day = today.getDate();

    var formattedDate = ('0' + day).slice(-2) + '/' + ('0' + month).slice(-2) + '/' + year;
    var hours = today.getHours();
    var minutes = today.getMinutes();
    var seconds = today.getSeconds();
    var ampm = hours >= 12 ? 'p.m.' : 'a.m.';
    hours = hours % 12;
    hours = hours ? hours : 12; // the hour '0' should be '12'
    minutes = ('0' + minutes).slice(-2);
    seconds = ('0' + seconds).slice(-2);
    var formattedTime = hours + ':' + minutes + ':' + seconds + ' ' + ampm;
    //var formattedDateTime = formattedDate + ' ' + formattedTime;
    var formattedDate = ('0' + day).slice(-2) + '/' + ('0' + month).slice(-2) + '/' + year;
    //var formattedDate = new Date(year, month - 1, day);
    var hours = today.getHours();
    var minutes = today.getMinutes();
    var seconds = today.getSeconds();
    var formattedTime = ('0' + hours).slice(-2) + ':' + ('0' + minutes).slice(-2) + ':' + ('0' + seconds).slice(-2);

    var id = userId;
    var nameUs = nameUser;

    var comment = $('#modalObservations').val();

    var tr = $('#dtComment tbody tr');
    var isItTheFirtsItem = false;
    if (tr.length <= 0)
        isItTheFirtsItem = true;

    $('#pvComment').appendTo('body').modal('hide');
    //showLoading(labels.processing);
    var tbody = $('#dtComment tbody');
    var index = tbody.children().length;


    var html = htmlToAdd(
        index,
        formattedDate,
        formattedTime,
        id,
        nameUs,
        comment);
    $(html).appendTo(tbody);
    clean();
    hideLoading();

}
function clean() {
    $('#modalObservations').val(null);
    $("#modalObservationsDiagnostics").val("");

}
function htmlToAdd(index, formattedDate, formattedTime, id, nameUs, Comment) {
    var html = '';

    html += '<tr>';
    html += '<td><input type="hidden" name="Item[' + index + '].Date" value="' + formattedDate + '" />';
    html += formattedDate + '</td>';
    html += '<td><input type="hidden" name="Item[' + index + '].Hours" value="' + formattedTime + '" />';
    html += formattedTime + '</td>';
    html += '<td>';
    html += '<input type="hidden" name="Item[' + index + '].UserId" value="' + id + '" />';
    html += nameUs + '<br>';
    html += '<input type="hidden" name="Item[' + index + '].UserName" value="' + nameUs + '" />';
    html += '</td>';
    html += '<td><textarea name="Item[' + index + '].Comment" rows="1" cols="1"  style="height: 25px;" class="form-control">' + Comment + '</textarea>';
    html += '</td>';

    return html;
}


function clearExist() {
  
    $('#commentAcceptFolio').val(null); // Limpia el contenido del textarea
    $('#IdHiddens').val(null);
}
function OpenModalCommentDiagnostics() {
    $('#pvCommentDiagnostics').appendTo('body').modal('show');

}
function SaveCommentDiagnostics() {

    showLoading(labels.processing);

    var type = $('#typeServiceNameValue').text();

    var today = new Date();
    var year = today.getFullYear();
    var month = today.getMonth() + 1;
    var day = today.getDate();

    var formattedDate = ('0' + day).slice(-2) + '/' + ('0' + month).slice(-2) + '/' + year;
    var hours = today.getHours();
    var minutes = today.getMinutes();
    var seconds = today.getSeconds();
    var ampm = hours >= 12 ? 'p.m.' : 'a.m.';
    hours = hours % 12;
    hours = hours ? hours : 12; // the hour '0' should be '12'
    minutes = ('0' + minutes).slice(-2);
    seconds = ('0' + seconds).slice(-2);
    var formattedTime = hours + ':' + minutes + ':' + seconds + ' ' + ampm;
    //var formattedDateTime = formattedDate + ' ' + formattedTime;
    var formattedDate = ('0' + day).slice(-2) + '/' + ('0' + month).slice(-2) + '/' + year;
    //var formattedDate = new Date(year, month - 1, day);
    var hours = today.getHours();
    var minutes = today.getMinutes();
    var seconds = today.getSeconds();
    var formattedTime = ('0' + hours).slice(-2) + ':' + ('0' + minutes).slice(-2) + ':' + ('0' + seconds).slice(-2);

    var id = userId;
    var nameUs = nameUser;

    var comment = $('#modalObservationsDiagnostics').val();




    var tr = $('#dtCommentDiagnostics tbody tr');
    var isItTheFirtsItem = false;
    if (tr.length <= 0)
        isItTheFirtsItem = true;

    $('#pvCommentDiagnostics').appendTo('body').modal('hide');
    //showLoading(labels.processing);
    var tbody = $('#dtCommentDiagnostics tbody');
    var index = tbody.children().length;


    var html = htmlToAddDiagnostics(
        index,
        formattedDate,
        formattedTime,
        id,
        nameUs,
        type,
        comment);

    console.log(html)
    $(html).appendTo(tbody);
    clean();
    hideLoading();

}
function htmlToAddDiagnostics(index, formattedDate, formattedTime, id, nameUs, typeService, Comment) {
    var html = '';

    html += '<tr>';
    html += '<td><input type="hidden" name="ItemDiagnostic[' + index + '].Date" value="' + formattedDate + '" />';
    html += formattedDate + '</td>';
    html += '<td><input type="hidden" name="ItemDiagnostic[' + index + '].hours" value="' + formattedTime + '" />';
    html += formattedTime + '</td>';
    html += '<td>';
    html += '<input type="hidden" name="ItemDiagnostic[' + index + '].UserId_FK" value="' + id + '" />';
    html += nameUs + '<br>';
    html += '<input type="hidden" name="ItemDiagnostic[' + index + '].nameUser" value="' + nameUs + '" />';
    html += '</td>';
    html += '<td><input type="hidden" name="ItemDiagnostic[' + index + '].Date" value="' + typeService + '" />';
    html += typeService + '</td>';
    html += '<td><textarea name="ItemDiagnostic[' + index + '].Comment" rows="1" cols="1"  style="height: 25px;" class="form-control">' + Comment + '</textarea>';
    html += '</td>';

    return html;
}

$(document).ready(function () {
    var lastSelection = true; // Inicialmente establecido en "Sí"
    $('input[type=radio]').on('change', function () {
        var radioButton = $(this);
        var radioButtonValue = radioButton.val();
        var currentIndex = radioButton.attr('name').split('_')[1];
     
        // Verifica si el valor del radio button ha cambiado
        if (radioButtonValue === lastSelection) {
            // Actualiza el campo oculto con el nuevo valor
            $('input[name="Answer[' + currentIndex + '].Answer"]').val(radioButtonValue);
            lastSelection = radioButtonValue; // Actualiza el valor de referencia
        }
        else {
            $('input[name="Answer[' + currentIndex + '].Answer"]').val(radioButtonValue);
            lastSelection = radioButtonValue; // Actualiza el valor de referencia
        }
    });
});

///saveForm.
$(document).ready(function () {
    var fileDelete = []; // Variable para almacenar los IDs eliminados

    $("#btnSave").click(function (e) {
        
        //var show = showQuestion; ///estaba marcando error
        let show = false, IsVisibleQuestionario =false;

        console.log(show)

        if (IsVisibleQuestionario === "True" && show === "True" && !validarCampos()) {
            e.preventDefault(); // Evita el envío del formulario si la validación falla
            $('#errorDiv').text('Por favor, complete todos los campos requeridos.');
            $('#errorDiv').show(); // Muestra el mensaje de error
        } else {
            // Si la validación es exitosa, oculta el mensaje de error
            $('#errorDiv').hide();
            // Muestra el mensaje de procesamiento y oculta el botón
            showLoading(labels.processing);
            $("#btnSave").hide();
            $("#FoliosFormC").submit();

            if (fileDelete.length > 0) {
                var request = $.ajax({
                    url: urls.GetDeleteFile,
                    method: 'POST',
                    data: { fileDelete: fileDelete },
                    cache: false
                });

                request.done(function (data) {
                    if (data) {
                        hideLoading();
                        window.location.href = "/Service/Folios/Index";
                    } else {
                        alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
                    }
                });

                request.fail(function (jqXHR, textStatus) {
                    hideLoading();
                    alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
                });
            }
        }
    });

    $('.debtn').click(function () {
        var fileId = $(this).data('id'); // Obtiene el ID del archivo a eliminar
        var row = $(this).closest('tr'); // Obtiene la fila que contiene el botón de eliminar

        // Oculta la fila en el HTML
        row.hide();

        fileDelete.push(fileId);

        console.log(fileDelete);
    });


    function validarCampos() {
        
        var camposLlenos = true;
        for (var i = 0; i < 6; i++) {
    var level = $("select[name='Answer[" + i + "].Level']").val();
    var radioButtonName = "Respuestas_" + i;
    var radioButtonChecked = $("input[name='" + radioButtonName + "']:checked").val();
    console.log(i)

    // Si el índice es 6verifica el campo Level
    if (i === 5) {
        console.log(i)
        if (level === null) {
            console.log(level)
            camposLlenos = false;
            break; // Si el campo Level no se ha llenado, marca camposLlenos=false y sale del bucle.
        }
    } else {
        // Para otros índices (0 al 5)
        if (!radioButtonChecked) {
            console.log(radioButtonChecked)
            camposLlenos = false;
            break; // Si el radioButtonChecked está vacío, marca camposLlenos=false y sale del bucle.
        }
    }
}

console.log(camposLlenos); // Muestra el resultado en la consola
return camposLlenos; // Devuelve true si los campos están llenos, false si la validación falla
}
});

//==============================================================
//Alcoholimetros
//==============================================================
function customerChange() {

    let customer = $('#CustomerId').val();

    if (customer === "" || customer === null || customer === undefined) {
        $('#btnAddAlcolimetros').prop('disabled', true);
        return;
    }

    $('#btnAddAlcolimetros').prop('disabled', false);
}

function responsibleDepartmentChange() {

    let department = $('.ResponsibleDepartment').val();

    if (department == null || department === "" || department === undefined)
        return;

    switch (department) {
        case "1"://ingenieria
        case "3"://Calidad
            $('.inputsIngQA').show('slow');
            $('.inputsAlcolimetros').hide('slow');
            
         
            break;
        case "2"://alcolimetros
            $('.inputsIngQA').hide('slow');
            $('.inputsAlcolimetros').show('slow');
            $('.cardFolioComments').hide('slow');
            if ( dataValues.Action === "Edit" && (dataValues.Status === "4" || dataValues.Status === "1")) {//alcolimetros
                $('.BreathalysersStatus').prop('disabled', false);

            }

            break;
      
    }



}

function openModalAlcolimetros() {

    $('#NoSerie').focus();
    $('#modalAlcoholimetros').appendTo('body').modal('show');
    
}

function addAlcoholimetro() {
    let NoSerie = $('#NoSerie').val();
    let Model = $('#Model').val();
    let DischargeDate = $('#DischargeDate').val();
  /*  let ReleaseDate = $('#ReleaseDate').val();*/
    let Warehouse=$('#Warehouse').val();
    let WarehouseLotId= $('#WarehouseLotId').val();

    let error = false;

    if (NoSerie === "" || NoSerie === null || NoSerie == undefined) {
        $('#NoSerieError').removeClass('field-validation-valid');
        $('#NoSerieError').addClass('field-validation-error');
        error = true;
    } else {
        $('#NoSerieError').removeClass('field-validation-error');
        $('#NoSerieError').addClass('field-validation-valid');
    }

    if (Model === "" || Model === null || Model == undefined) {
        $('#ModelError').addClass('field-validation-error');
        $('#ModelError').removeClass('field-validation-valid');
        error = true;
    } else {
        $('#ModelError').removeClass('field-validation-error');
        $('#ModelError').addClass('field-validation-valid');
    }

    if (DischargeDate === "" || DischargeDate === null || DischargeDate == undefined) {
        $('#DischargeDateError').addClass('field-validation-error');
        $('#DischargeDateError').removeClass('field-validation-valid');
        error = true;
    } else {
        $('#DischargeDateError').removeClass('field-validation-error');
        $('#DischargeDateError').addClass('field-validation-valid');
    }

    //if (ReleaseDate === "" || ReleaseDate === null || ReleaseDate == undefined) {
    //    $('#ReleaseDateError').addClass('field-validation-error');
    //    $('#ReleaseDateError').removeClass('field-validation-valid');
    //    error = true;
    //} else {
    //    $('#ReleaseDateError').addClass('field-validation-valid');
    //    $('#ReleaseDateError').removeClass('field-validation-error');
    //}

    if (error === true)
        return;

    if (searchSerie(NoSerie) === true) {
        alertModal(labels.error, labels.TheSeriesAlreadyExists, 'fa fa-times-circle');
        return;
    }

    $("#modalAlcoholimetros").appendTo("body").modal("hide");

    let tbody = $('#tbAlcolimetros tbody');

    let ReleaseDate = "";

    let index = tbody.children().length;
    let html = htmlAlcoholimetrosTb(index, NoSerie, Model, DischargeDate, ReleaseDate, Warehouse, WarehouseLotId);
    $(html).appendTo(tbody);
    datepickerToday();
    $('.btnDeleteBreathalysers').click(DeleteBreathalysers);
    $('.noserie').change(noserieChange);

    $('#NoSerie').val('');
    $('#Model').val('');
    //$('#DischargeDate').val('');
    $('#DischargeDate').val(labels.DateNow);
    $('#ReleaseDate').val(null);
    $('#Warehouse').val('');
    $('#WarehouseLotId').val('');
    inputsAlcolimetrsoReadOnly();
    setTimeout(function () {
        $('#NoSerie').focus();
        $("#modalAlcoholimetros").appendTo("body").modal("show");
    }, 500);
}

function searchSerie(serie) {
    let trs = $('#tbAlcolimetros>tbody>tr');
    let exist = false;
        $.each(trs, function (index, row) {
            let noserie = $(row).find('input[data-noserie]').val();

            if (serie === noserie)
                exist= true;
        });
    
    return exist;
}

function htmlAlcoholimetrosTb(index, NoSerie, Model, DischargeDate, ReleaseDate, Warehouse, WarehouseLotId, duplicated = false, noFOund = false) {
    
    let html = "";
    
    if (duplicated == true || noFOund == true) {
        html += '<tr class="table-warning">';
    } else {
        html += '<tr>';
    }
    html += '<td>';
    html += '<input    type="hidden" id="Lst_Breathalysers[' + index + '].WarehouseLotItemId" name="Lst_Breathalysers[' + index + '].WarehouseLotItemId" class="form-control"  data-WarehouseLotId=""  value="' + WarehouseLotId + '">';

    if (duplicated == true || noFOund == true) {
        html += '<input    type="text" id="Lst_Breathalysers[' + index + '].NoSerie" name="Lst_Breathalysers[' + index + '].NoSerie" class="form-control noserie input-validation-error " disabled data-noserie=""  value="' + NoSerie + '">';
    } else {
        html += '<input    type="text" id="Lst_Breathalysers[' + index + '].NoSerie" name="Lst_Breathalysers[' + index + '].NoSerie" class="form-control noserie" disabled data-noserie=""  value="' + NoSerie + '">';
    }

    if (duplicated === true) {
        html += '<span class="field-validation-error" data-valmsg-for="Lst_Breathalysers[' + index + '].NoSerie" data-valmsg-replace="true">' + labels.NoSerie + " " + labels.Duplicated + '</span>'
    }

    if (noFOund == true) {
        html += '<span class="field-validation-error" data-valmsg-for="Lst_Breathalysers[' + index + '].NoSerie" data-valmsg-replace="true">' + labels.NoSerie + " " + labels.notfound + '</span>'
    }

    html += '</td>';
    html += '<td>';
    html += '<input    type="text" id="Lst_Breathalysers[' + index + '].Model" name="Lst_Breathalysers[' + index + '].Model" disabled class="form-control  " data-model=""   value="' + Model + '">';
    html += '</td>';

    html += '<td>';
    html += '<input    type="text" id="Lst_Breathalysers[' + index + '].Warehouse" name="Lst_Breathalysers[' + index + '].Warehouse" disabled class="form-control  " data-warehouse=""   value="' + Warehouse + '">';
    html += '</td>';

    html += '<td>';

    html += '<div class="input-group date today">';
    html += '<input type="text" id="Lst_Breathalysers[' + index + '].DischargeDate" name="Lst_Breathalysers[' + index + '].DischargeDate" class="form-control" readonly data-dischargedate="" value="' + DischargeDate + '">';
    html += '<div class="input-group-append add-on">';
    html += '<span class="input-group-text">';
    html += '<i class="far fa-calendar-alt"></i>';
    html += '</span>';
    html += '</div>';
    html += '</div>';

    html += '</td>';


    html += '<td>';
    html += '<input    type="text" id="Lst_Breathalysers[' + index + '].Comments" name="Lst_Breathalysers[' + index + '].Comments"  class="form-control  " data-warehouse=""   value="">';
    html += '</td>';

    //html += '<td>';

    //html += '<div class="input-group date today">';
    //html += '<input type="text" id="Lst_Breathalysers[' + index + '].ReleaseDate" name="Lst_Breathalysers[' + index + '].ReleaseDate" class="form-control" readonly data-releasedate="" value="' + ReleaseDate + '">';
    //html += '<div class="input-group-append add-on">';
    //html += '<span class="input-group-text">';
    //html += '<i class="far fa-calendar-alt"></i>';
    //html += '</span>';
    //html += '</div>';
    //html += '</div>';

    //html += '</td>';

    html += '<td><button type="button"  class="btn btn-outline-danger btn-xs btnDeleteBreathalysers"><i class="far fa-trash-alt"></i></button> </td>'
    html += '</tr>';

    return html;
}

function DeleteBreathalysers(e) {
    e.preventDefault();

    var parent = $(this).parent().parent();
    parent.remove();

    var index = 0;
    var tbody = $("#tbAlcolimetros tbody tr");


    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
        
        index++;
    });

    inputsAlcolimetrsoReadOnly();
}

function noserieChange(e) {
    $('#add_Alcoholimetro').show();

 

    let NoSerie = $('#NoSerie').val();

    if (NoSerie === "" || NoSerie === null || NoSerie === undefined)
        return;

    let customer = $('#CustomerId').val();

    if (customer === "" || customer === null || customer === undefined) 
        return;
    

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetInfoNoSerie,
        method: 'POST',
        data: { Serie: NoSerie, CustomerId: customer },
        cache: false
    });

    request.done(function (data) {
        if (data==0) {
            hideLoading();
            return;
        }
        switch (data) {
            case 1:
                alertModal(labels.error, "El cliente no cuenta con un almacen", 'fa fa-times-circle');
                break;
            case 2:
                alertModal(labels.error, labels.notfound, 'fa fa-times-circle');
                $('#add_Alcoholimetro').hide();
                break;
            default:
                $('#Model').val(data.Model);
                $('#Warehouse').val(data.Code);
                $('#WarehouseLotId').val(data.Id);
                break;
        }
        hideLoading();
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function inputsAlcolimetrsoReadOnly() {
    let tr = $('#tbAlcolimetros>tbody>tr');

    if (tr.length > 0) {
        $('#ResponsibleDepartment').prop('disabled', true);
        $('#ResponsibleDepartmentValue').prop('disabled', true);
        $('#CustomerId').prop('disabled', true);
    } else {
        $('.ResponsibleDepartment  :input').prop("disabled", false);
        $('#CustomerId').prop('disabled', false);
    }


}

function serieListKeydown(e) {

    if (e.which === 9 || e.which === 13) {  // 9 es el código de tecla para "Tab"
        searhSeriesList();  // Llamar a la función onto() cuando se presiona "Tab"
    }
}

function searhSeriesList() {
    let NoSeries = $('#SerieList').val();

    if (NoSeries === "" || NoSeries === null || NoSeries === undefined)
        return;

    let customer = $('#CustomerId').val();

    if (customer === "" || customer === null || customer === undefined)
        return;
     $('#tbAlcolimetros tbody').html("");

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetInfoListSeries,
        method: 'POST',
        data: { Series: NoSeries, CustomerId: customer },
        cache: false
    });

    request.done(function (data) {
        if (data == 0) {
            hideLoading();
            return;
        }
        switch (data) {
            case 1:
                alertModal(labels.error, "El cliente no cuenta con un almacen", 'fa fa-times-circle');
                break;
            case 2:
                alertModal(labels.error, labels.notfound, 'fa fa-times-circle');
                break;
            default:
                $.each(data, function (i, values) {
                    let tbody = $('#tbAlcolimetros tbody');

                    let ReleaseDate = "";

                    let index = tbody.children().length;
                    let html = htmlAlcoholimetrosTb(index, values.NoSerie, values.Model, labels.DateNow, ReleaseDate, values.Warehouse, values.WarehouseLotId, values.Duplicate, values.NoFound);
                    $(html).appendTo(tbody);
                    datepickerToday();
                    $('.btnDeleteBreathalysers').click(DeleteBreathalysers);
                    $('.noserie').change(noserieChange);

                });

                
                break;
        }
        inputsAlcolimetrsoReadOnly();
        hideLoading();
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}





function valtion() {
    var selectedValue = $(this).val();
    $('input[name="ResponsibleDepartmentDropdown"]').val(selectedValue);
}






document.addEventListener('DOMContentLoaded', function () {
    // Encuentra el elemento del DropDownList por su ID
    var dropdown = document.getElementById('ResponsibleDepartmentDropdown');
    if (dropdown == null)
        return;
    // Establece el valor predeterminado a "1" (ingeniería)
    dropdown.value = '1';
});

$(document).ready(function () {
    $('#ResponsibleDepartmentDropdown').change(function () {
        var selectedValue = $(this).val();
        $('#HiddenResponsibleDepartment').val(selectedValue);
    });
});
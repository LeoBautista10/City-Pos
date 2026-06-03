'use strict';
$(start);
function start() {
    $('#btnSearch').click(search);
    $('#Offices').change(uploadTechnical); //se queda
    //$('.btnDelete').click(openModal)  // SE QUEDA 
    //$('.btnOpenDetailTecnchical').click(OpenModalTechnical)  //se queda
    
    //$('.btnOpenDate').click(openAgendDate) // SE QUEDA
    //$('.btnCloseFolio').click(openCloseFolio)  // SE QUEDA
    //$('.btnReOpen').click(reOpen) // SE QUEDA
    $('#Folios').change(changeFolio);
    
    /* $('#btnCancelFolio').click(cancelFolio)*/
    $('#divOpenModalAssigned').click(TechnicalAssigend)//aqui
    $('#btnModalAddTechnical').click(saveTechnical)
    $('#btnAddsFolio').click(addsFolio)  ///aqui DI
    $('#btnAcceptFolio').click(changeStatusAccept)
    $('#btnRejectFolio').click(changeStatusRejected)
    $('#btnOpenAltaAppoiment').click(openAltaAppoiment)
    $('#btnFolios').click(openSelectFolios)
    $('#btnSaveAppoiment').click(saveAppoiment)
    $('#btnEditAppoiment').click(EditsaveAppoiment)
    //$('#btnSVCloseFolio').click(SVCloseFolio)
    $('#btnSVReOpen').click(SVReOpen)
    $('#btnAceptAssignacion').click(acceptAsignacion)
    $('#btnExitModalClose').click(exitModalClose)
    $('#btnDinamic').click(CancelDinamic)
    ///url de envio de email
    
    openModalAcceptFromUrl();
    $('#btnEditAppoimentAccept').click(EditAppoimentAccept)
    $('#btnEditAppoimentRejected').click(EditAppoimentRejected)
    $('#btnEditAppoimentCustomer').click(EditAppoimentCustomer)



    $('.timepicker').timepicker({
        timeFormat: 'HH:mm',
        interval: 30,
        minTime: '09:00 ',
        maxTime: '22:00 ',
        defaultTime: '11',
        startTime: '7:00',
        dynamic: false,
        dropdown: true,
        scrollbar: true
    });
}

function EditAppoimentCustomer() {
    var hiddenElement = document.getElementById("EhiddenIdFolio");
    var Id = hiddenElement.value;
    var StatusId_Fk = 3;
    var folioId = document.querySelector('input[name="IdHidFol"]').value;
    var statusFolioId = 4;
    var substatusFolioId = 10;
    showLoading(labels.processing);
    var updaterequest = $.ajax({
        url: urls.ChangeStatusAppoiment,
        method: 'POST',
        data: { Id: Id, StatusId_Fk: StatusId_Fk, folioId: folioId, statusFolioId: statusFolioId, substatusFolioId: substatusFolioId },
        dataType: "json",
        cache: false
    });

    updaterequest.done(function (data) {
        if (data === 0) {
            
        } else {
            hideLoading();
            window.location.href = "/Service/Folios/Index";
        }
    });
}

function EditAppoimentAccept() {
    var hiddenElement = document.getElementById("EhiddenIdFolio");
    var Id = hiddenElement.value;
    var StatusId_Fk = 2;
    var folioId = document.querySelector('input[name="IdHidFol"]').value;
    var statusFolioId = 3;
    var substatusFolioId = 5;
    showLoading(labels.processing);
    var updaterequest = $.ajax({
        url: urls.ChangeStatusAppoiment,
        method: 'POST',
        data: { Id: Id, StatusId_Fk: StatusId_Fk, folioId: folioId, statusFolioId: statusFolioId, substatusFolioId: substatusFolioId },
        dataType: "json",
        cache: false
    });

    updaterequest.done(function (data) {
        if (data === 0) {
            
        } else {
            hideLoading();
            window.location.href = "/Service/Folios/Index";
        }
    });
}


function EditAppoimentRejected() {
    var hiddenElement = document.getElementById("EhiddenIdFolio");
    var Id = hiddenElement.value;
    var StatusId_Fk = 7;
    var folioId = document.querySelector('input[name="IdHidFol"]').value;
    var statusFolioId = 1;
    var substatusFolioId = 1;
    showLoading(labels.processing);
    var updaterequest = $.ajax({
        url: urls.ChangeStatusAppoiment,
        method: 'POST',
        data: { Id: Id, StatusId_Fk: StatusId_Fk, folioId: folioId, statusFolioId: statusFolioId, substatusFolioId: substatusFolioId },
        dataType: "json",
        cache: false
    });

    updaterequest.done(function (data) {
        if (data === 0) {
            
        } else {
            hideLoading();
            window.location.href = "/Service/Folios/Index";
        }
    });
}

function CancelDinamic() {
    console.log("entra por aquis")
    var buttonElement = document.getElementById("btnDinamic");
    var idValor = buttonElement.name;
    console.log(idValor)
    if (idValor === 'btnCloseFolio') {
        closeFolio();
    }
    else {
        cancelFolio();
    }
}

function exitModalClose() {
    //$("#comment").text(null);
    var textarea = document.getElementById("comment");
    textarea.value = "";
    $('#pvCloseFolio').appendTo('body').modal('hide');
}

///Cambia el status del folio despues de haber asignado los tecnicos
function acceptAsignacion() {
    var Id = $('#IdHiddenFolio').val();


    var table = document.getElementById("dtComment");
    var technicians = []; // arreglo para almacenar los valores de los técnicos

    var rows = table.getElementsByTagName("tr");


    showLoading(labels.processing);
    for (var i = 1; i < rows.length; i++) {
        var row = rows[i];

        // Verifica si el valor en la columna 2 es igual a "Asignado"
        if (row.cells[2].textContent.trim() === "Asignado") {
            // Contenido de la celda en la columna de técnicos
            var cellTechnician = row.cells[1].textContent;

            // Agrega el valor al arreglo de técnicos
            technicians.push(cellTechnician);
        }
    }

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



function SVReOpen() {

    console.log("se va a cancelar");
    var Id = $('#IdHiddenR').val();
    var statusId = 1;
    var subStatusId = 1;
    var comment = $('#commentReopeningFolio').val();
    showLoading(labels.processing);
    console.log(Id);
    var request = $.ajax({
        url: urls.ChangeStatusFolio,
        method: 'POST',
        data: { Id: Id, statusId: statusId, subStatusId: subStatusId, comment: comment },
        cache: false
    });

    request.done(function (data) {
        if (data) {
            hideLoading();
            $('#commentReopeningFolio').text(null);
            window.location.href = "/Service/Folios/Index";
        }
        else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}  // SE QUEDA
function openModalReabrir(id) {

    if (id === null || id === "" || id === undefined)
        return;

    //console.log("entra al modal de reabiri")
    //var id = $(this).data('id');
    //console.log(id);
    //var idString = id;
    //var idWithZeros = idString.padStart(5, '0');

    ////se pasa valor al hidden
    $('#IdHiddenR').val(id)

    //console.log(idWithZeros);
    //$('#folio-titlerp').text("Folio : " + idWithZeros);

    var request = $.ajax({
        url: urls.GetInfoOnlyFolio,
        method: 'POST',
        data: { Id: id },
        dataType: "json",
        cache: false
    });



    request.done(function (data) {
        if (data === 0) {

            return;
        } else {

            $('#folio-titlerp').text("Folio : " + data.Prefix);

        }
    });

    $('#pvReOpen').appendTo('body').modal('show');
} ///SE QUEDA
function cancelFolio() {
    console.log("se va a cancelar");
    var Id = $('#IdHiddenc').val();
    var statusId = 8;
    var subStatusId = 20;
    var comment = $('#comment').val();
    showLoading(labels.processing);
    console.log(Id);
    var request = $.ajax({
        url: urls.ChangeStatusFolio,
        method: 'POST',
        data: { Id: Id, statusId: statusId, subStatusId: subStatusId, comment: comment },
        cache: false
    });

    request.done(function (data) {
        if (data) {
            hideLoading();
            //$('#pvDelete').appendTo('body').modal('hide');
            $('#comment').text(null);
            window.location.href = "/Service/Folios/Index";
        }
        else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

} //SE QUEDA 
function openCloseFolio(Id) {

    if (Id === null || Id === "" || Id === undefined)
        return;

    var request = $.ajax({
        url: urls.GetInfoOnlyFolio,
        method: 'POST',
        data: { Id: Id },
        dataType: "json",
        cache: false
    });



    request.done(function (data) {
        if (data === 0) {

            return;
        } else {
            $('#folio-titlec').text("Folio : " + data.Prefix);

        }
    });
    $('#IdHiddenc').val(Id)
    $('#TitleModal').html(labels.closedFolio);
    var buttonElement = document.getElementById("btnDinamic");
    buttonElement.setAttribute("name", "btnCloseFolio");
    $('#pvCloseFolio').appendTo('body').modal('show');
}//SE QUEDA
function saveAppoiment() {
    var date = $('#EDateInicial').val();
    var time = $('#ETimeStart').val();
    var customer = $('#ECustomerInput').val();
    var email = $('#EEmailInput').val();
    var phone = $('#EPhoneNumberInput').val();
    var direction = $('#EDirectionInput').val();
    var FolioId = $('#hiddenIdFolio').val();

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.SaveAppoiment,
        method: 'POST',
        data: { date: date, time: time, customer: customer, phone: phone, direction: direction, FolioId: FolioId, email: email },
        dataType: "json",
        cache: false
    });
    request.done(function (data) {
        if (data === 0) {


            hideLoading();

            return;
        } else {
            hideLoading();
            window.location.href = "/Service/Folios/Index";

        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    });

    /// console.log(date + ' ' + time + ' ' + customer + ' ' + phone + ' ' + direction + ' ' + FolioId);
} // SE QUEDA
function cleanModal() {
    $('#tech').text(null);
    $('#customer').text(null);
    $('#Direction').text(null);
    $('#model').text(null);
    $('#serie').text(null);
    $('#description').text(null);
    $('#vendor').text(null);
}
function changeFolio() {
    console.log("se cambia de folio")

    var Id = $('#Folios').val()

    console.log(Id)
    showLoading(labels.processing);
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
            $('#serie').text(null);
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
            $('#serie').text(data.Serie);
            $('#description').text(data.Description);
            $('#vendor').text(data.NameLegal);
            $('#status').text(data.StatusFolio);
            hideLoading();
        }
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    });


} // SE QUEDA
function addsFolio() {
   

    var id = $('#IdHidden').val()

    console.log(id)
    var Customer = $('#customer').text();
    var Status = $('#status').text();

    console.log(Customer)
    console.log(Status)
}  // SE QUEDA
function openSelectFolios() {
    $('#pvFolios').appendTo('body').modal('show');
    cleanModal();

} // SE QUEDA


function cleanButtosnCits() {
    console.log("ALTA DE FOLIOS");
    var show = document.getElementById("statusAppoiment");
    show.style.display = "inline";
    var show2 = document.getElementById("btnSaveAppoiment");
    show2.style.display = "none";
    var show2 = document.getElementById("btnSaveAppoiment");
    show2.style.display = "none";
    var customerButton = document.getElementById("btnEditAppoimentCustomer");
    customerButton.style.display = "none";

    var acceptButton = document.getElementById("btnEditAppoimentAccept");
    acceptButton.style.display = "none";

    var acceptButton = document.getElementById("btnEditAppoimentAccept");
    acceptButton.style.display = "none";
    var rejectedButton = document.getElementById("btnEditAppoimentRejected");
    rejectedButton.style.display = "none";

  
}


function openAltaAppoiment() {
    cleanButtosnCits();
    //$('#pvAltaAppoiment').appendTo('body').modal('show');

    $('#pvEditAppoiment').appendTo('body').modal('show');

    var Id = $('#IdHidFol').val();

    var request = $.ajax({
        url: urls.GetIF,
        method: 'POST',
        data: { Id: Id },
        dataType: "json",
        cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.notfound, labels.notfound, 'fa fa-times-circle');
            $('#EIdHidden').val(null);
            $('#Estatus').text(null);
            $('#Ecustomer').text(null);

            hideLoading();

            return;
        } else {
            console.log(data);

            var nameCustomer = data.Contract_SeriesVM.CustomerName;
            var direction = data.Contract_SeriesVM.CustomerAddress;

            // Asignar el valor al input
            $('#ECustomerInput').val(nameCustomer);
            $('#EDirectionInput').val(direction);
            // Verificar si nameCustomer es una cadena vacía y activar el input en consecuencia
            if (nameCustomer === null||nameCustomer === "") {
                $('#ECustomerInput').prop('readonly', false);
                $('#EDirectionInput').prop('readonly', false);
            } else {
                $('#ECustomerInput').prop('readonly', true);
                $('#EDirectionInput').prop('readonly', true);
            }

            //$('#CustomerInput').val(data.nameCustomer);
            $('#EPhoneNumberInput').val(data.Phone);
            //$('#DirectionInput').val(data.Direction);
            $('#EEmailInput').val(data.Email);
            $('#hiddenIdFolio').val(data.Id);

            if (data.AppoimentStatudId === undefined || data.AppoimentStatudId === null) {

                var show = document.getElementById("statusAppoiment");
                show.style.display = "none";
                var show2 = document.getElementById("btnSaveAppoiment");
                show2.style.display = "inline";


            }

            var technicianNames = data.Technical.map(function (technician) {
                return technician.NameTecnichal;
            }).join(', ');

            // Assuming 'dtFolios' is the ID of the table
            var table = $('#EdtFolios').find('tbody');

            table.empty();

            // Create a new row
            var newRow = $('<tr>');

            // Create and append cells to the row
            newRow.append('<td>' + data.Prefix + '</td>');
            newRow.append('<td>' + data.Estatus + '</td>');

            //var technicianNames = data.Technical.map(function (tech) {
            //    return tech.NameTecnichal;
            //}).join(', ');

            var technicianNames = data.Technical
                .filter(function (tech) {
                    return tech.StatusId_Fk === 2;
                })
                .map(function (tech) {
                    return tech.NameTecnichal;
                })
                .join(', ');


            newRow.append('<td>' + technicianNames + '</td>');

            // Append the new row to the table
            table.append(newRow);

            hideLoading();
        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    });
} //SE QUEDA 
function openAgendDate(Id) {

    if (Id === null || Id === "" || Id === undefined)
        return;


    //console.log("se abre el modal para asignar");
    $('#pvAgendDate').appendTo('body').modal('show');

    var btnOpenAltaAppoiment = document.getElementById("btnOpenAltaAppoiment");

    // Mostrar el botón cambiando la propiedad display a "block"
    btnOpenAltaAppoiment.style.display = "block";

    //var Id = $(this).data('id');


    $('#IdHidFol').val(Id);

    console.log(Id)
    var table = document.getElementById("dtCitas");


    while (table.rows.length > 1) {
        table.deleteRow(1);
    }

    var request = $.ajax({
        url: urls.GetAppoiment,
        method: 'POST',
        data: { Id: Id },
        dataType: "json",
        cache: false
    });



    request.done(function (data) {
        if (data === 0) {

            return;
        } else {
            console.log(data)
            // Obtener la referencia a la tabla
            var table = document.getElementById("dtCitas");

            for (var i = 0; i < data.length; i++) {
                var row = table.insertRow(i + 1); // Insert a new row in the table
                console.log("here " + data[i].statusAppoimentId_Fk)
                // Insert the cells into the row
                var cell = row.insertCell(0); // Only one cell instead of multiple

                // Check if StatusFolio is equal to 6
                if (data[i].statusAppoimentId_Fk !== 6 && data[i].statusAppoimentId_Fk !== 7 && data[i].statusAppoimentId_Fk !== 5) {
                    // Create the combined HTML content
                    if (labels.Admin == 'True') {
                        var combinedHTML = '<a id="btnDeleteAppoiment" class="btn btn-outline-danger btn-xs btnDeleteAppoiment" role="button" title="' + labels.cancelW + '" data-id="' + data[i].AppoimentId_Fk + '"><i class="fas fa-trash"></i></a>';
                    } else { var combinedHTML = ''; }
                    var combined2HTML = '<a id="btnEditAppoiment" class="btn btn-outline-warning btn-xs btnEditAppoiment" role="button" title="' + labels.editW + '" data-id="' + data[i].AppoimentId_Fk + '"><i class="fa fa-edit"></i></a>';
                    combinedHTML += ' ' + ' ' + combined2HTML; // Add a space before the date

                    // Add the content to the cell
                    cell.innerHTML = combinedHTML;
                }
                if (data[i].statusAppoimentId_Fk == 1 || data[i].statusAppoimentId_Fk == 2 || data[i].statusAppoimentId_Fk == 3) {
                    var btnOpenAltaAppoiment = document.getElementById("btnOpenAltaAppoiment");

                    btnOpenAltaAppoiment.style.display = "none";
                }

                var technicianNames = data[i].LstTechnicians.map(function (tech) {
                    return tech.NameTecnichal;
                }).join(', ');

                //var technicianNames = data[i].LstTechnicians
                //    .filter(function (tech) {
                //        return tech.StatusId_Fk === 2;
                //    })
                //    .map(function (tech) {
                //        return tech.NameTecnichal;
                //    })
                //    .join(', ');


                // Insert other cells in the same row
                var cell2 = row.insertCell(1);
                var cell3 = row.insertCell(2);
                var cell4 = row.insertCell(3);
                var cell5 = row.insertCell(4);

                cell2.innerHTML = data[i].Date;
                cell3.innerHTML = data[i].Prefix;
                cell4.innerHTML = data[i].StatusFolio;
                cell5.innerHTML = technicianNames;
            }

            hideLoading();
        }
    });

} //SE QUEDA
function changeStatusAccept() {
    console.log("Llamar el ajax para hacer el cambio y aceptacion del folio");


    var Id = $('#IdHiddens').val();

    console.log("valor hidden :" + Id);

    var comment = document.getElementById("commentAcceptFolio").value;
    console.log("Valor del comentario:", comment);

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.changeAcceptFolio,
        method: 'POST',
        data: { Id: Id, comment: comment },
        cache: false
    });

    request.done(function (data) {
        if (data) {

            //$('#pvTechnicalAssigend').appendTo('body').modal('hide');
            //$('#pvDetailTechnical').appendTo('body').modal('hide');
            console.log("se edito el estatus");
            $('#comment').text(null);
            $('#IdHiddens').val(null);
            hideLoading();
            window.location.href = "/Service/Folios/Index";
        }
        else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });




} //SE QUEDA
function changeStatusRejected() {
    console.log("Llamar el ajax para hacer el cambio y acrechazar o");


    var Id = $('#IdHiddens').val();

    var comment = document.getElementById("commentAcceptFolio").value;


    var request = $.ajax({
        url: urls.changeRejectedFolio,
        method: 'POST',
        data: { Id: Id, comment: comment },
        cache: false
    });

    request.done(function (data) {
        if (data) {
            hideLoading();

            $('#comment').text(null);
            $('#IdHiddens').val(null);
            window.location.href = "/Service/Folios/Index";
        }
        else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });




} // SE QUEDA

function openModalAccept(id) {

    if (id === null || id === "" || id === undefined)
        return;
    
    var request = $.ajax({
        url: urls.getInfoMessage,
        method: 'POST',
        data: { id: id },
        dataType: "json",
        cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            //alertModal(labels.notfound, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#IdHiddens').val(id);
        $('#msj').text(data.Comment)
        $('#folio-titles').text("Folio : " + data.Prefix);
        hideLoading();
        $('#pvAccept').appendTo('body').modal('show');

    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        //alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });



    
} //SE QUEDA

function openModalAcceptFromUrl() {
    
    //// Verifica si el parámetro openModal está presente en la URL
    var urlParams = new URLSearchParams(window.location.search);
    var openModalParam = urlParams.get("openModalAccept");
    var idParam = urlParams.get("id");

    if (openModalParam === "true") 
        openModalAccept(idParam);
    
}

function saveTechnical() {
    var FolioId = $('#IdHiddenFolio2').val();
    var TechincalId = $('#Technicals').val();
    var Comment = $('#commentAssignment').val();
    var id = FolioId;
    showLoading(labels.processing);
    console.log(FolioId);
    console.log(TechincalId);
    console.log(Comment);


    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.saveTechnical,
        method: 'POST',
        data: { FolioId: FolioId, TechincalId: TechincalId, Comment: Comment },
        cache: false
    });

    request.done(function (data) {
        if (data) {
            hideLoading();
            $('#pvTechnicalAssigend').appendTo('body').modal('hide');
            //$('#pvDetailTechnical').appendTo('body').modal('hide');

            //$('#commentAssignment').text(null);

            $('#commentAssignment').val('');

            $('#Technicals').val(null).change();
            $('#IdHiddenFolio2').val(null);
            //window.location.href = "/Service/Folios/Index";
            var table = document.getElementById("dtComment");


            while (table.rows.length > 1) {
                table.deleteRow(1);
            }

            var request = $.ajax({
                url: urls.getTechincalbyFolio,
                method: 'POST',
                data: { id: id },
                dataType: "json",
                cache: false
            });

            request.done(function (data) {
                if (data === 0) {

                    return;
                } else {
                    console.log(data)
                    // Obtener la referencia a la tabla
                    var table = document.getElementById("dtComment");

                    // Recorrer los elementos del data
                    for (var i = 0; i < data.length; i++) {
                        var row = table.insertRow(i + 1); // Insertar una nueva fila en la tabla

                        // Insertar las celdas en la fila
                        var cell1 = row.insertCell(0);
                        var cell2 = row.insertCell(1);
                        var cell3 = row.insertCell(2);
                        var cell4 = row.insertCell(3);

                        // Agregar los datos a las celdas
                        cell1.innerHTML = '<a id="btnDeleteTechnical" class="btn btn-outline-danger btn-xs btnDeleteTechnical" role="button" title="' + labels.deleteW + '" data-id="' + data[i].Id + '"><i class="fas fa-trash"></i></a>';
                        // cell1.innerHTML = "";
                        cell2.innerHTML = data[i].NameTecnichal;
                        cell3.innerHTML = data[i].StatusName;
                        cell4.innerHTML = data[i].Comment;
                    }
                    hideLoading();
                }
            });

        }
        else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });




}//SE QUEDA 
function uploadTechnical() {
    console.log("Se cargan los tecnicos de esta oficina")

    var OfficeId = $('#Offices').val();
    $('#Technicals').html('');

    if (OfficeId === null || OfficeId === '' || OfficeId === undefined)
        return;

    console.log(OfficeId)

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.getTechincalbyOffice
        , method: 'POST'
        , data: { OfficeId: OfficeId }
        , cache: false
    });

    request.done(function (data) {
        $('#Technicals').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Technicals').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

} // SE QUEDA
function TechnicalAssigend() { //kamekame
    console.log("EMPEZAR A ASIGNAR TECNICOS...")
    var Id = $('#IdHiddenFolio').val();
    $('#commentAssignment').val(null);
    $('#Technicals').val(null);
    $('#Technicals').empty(null);
    $('#Offices').val(null);
    $('#Offices').empty();

    var inputElement = document.getElementById("IdHiddenFolio2");


    var request = $.ajax({
        url: urls.GetIF,
        method: 'POST',
        data: { Id: Id },
        dataType: "json",
        cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            hideLoading();

            return;
        } else {

            console.log(data.ResponsibleDepartment)
            var Breathalyser = false;
            if (data.ResponsibleDepartment === 2) 
                Breathalyser = true;


                var request = $.ajax({
                    url: urls.getOffices
                    , method: 'POST'
                    , data: { Breathalyser: Breathalyser }
                    , cache: false
                });

                request.done(function (data) {
                    $('#Offices').append($('<option>', { value: '', text: labels.select + '...' }));
                    $.each(data, function (i, item) {
                        $('#Offices').append($('<option>', {
                            value: item.Value
                            , text: item.Text
                        }));
                    });
                    hideLoading();
                });

            hideLoading();
        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    });
    inputElement.value = Id;

    $('#pvTechnicalAssigend').appendTo('body').modal('show');
} // SE QUEDA
function closeFolio() {
    console.log("se va a cancelar");
    var Id = $('#IdHiddenc').val();
    var comment = $('#comment').val();
    showLoading(labels.processing);
    console.log(Id);
    var request = $.ajax({
        url: urls.closedFolio,
        method: 'POST',
        data: { Id: Id, comment: comment },
        cache: false
    });

    request.done(function (data) {
        if (data) {
            hideLoading();
            $('#pvDelete').appendTo('body').modal('hide');
            $('#comment').text(null);
            window.location.href = "/Service/Folios/Index";
        }
        else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}  // SE QUEDA
function openModalCancel(Id) {

    if (Id === null || Id === "" || Id === undefined)
        return;

    var request = $.ajax({
        url: urls.GetInfoOnlyFolio,
        method: 'POST',
        data: { Id: Id },
        dataType: "json",
        cache: false
    });
    request.done(function (data) {
        if (data === 0) {

            return;
        } else {
            $('#folio-titlec').text("Folio : " + data.Prefix);

        }
    });
    $("#IdHiddenc").val(Id);
    var a = $("#IdHiddenc").val(Id);
    console.log(a);
    var idHiddenField = document.querySelector('input[name="IdHidden"]');
    $('#TitleModal').html(labels.cancelFolio);
    var buttonElement = document.getElementById("btnDinamic");
    buttonElement.setAttribute("name", "btnCancelFolio");
    $('#pvCloseFolio').appendTo('body').modal('show');

} //SE QUEDA
function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#FoliosForm").submit();
}
function OpenModalTechnical(Id) {
    console.log("ENTRO TECNICO")
    if (Id === null || Id === "" || Id === undefined)
        return;


    //var Id = $(this).data('id');
    var request = $.ajax({
        url: urls.GetInfoOnlyFolio,
        method: 'POST',
        data: { Id: Id },
        dataType: "json",
        cache: false
    });



    request.done(function (data) {
        if (data === 0) {

            return;
        } else {

            $('#folio-number').text("Folio : " + data.Prefix);

        }
    });
    var table = document.getElementById("dtComment");



    while (table.rows.length > 1) {
        table.deleteRow(1);
    }
    //var id = $(this).data('id');

    // Obtén una referencia al elemento input
    var inputElement = document.getElementById("IdHiddenFolio");
    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.getTechincalbyFolio,
        method: 'POST',
        data: { id: Id },
        dataType: "json",
        cache: false
    });

    request.done(function (data) {
        if (data === 0) {

            return;
        } else {
            console.log(data)
            // Obtener la referencia a la tabla
            var table = document.getElementById("dtComment");

            // Recorrer los elementos del data
            for (var i = 0; i < data.length; i++) {
                var row = table.insertRow(i + 1); // Insertar una nueva fila en la tabla

                // Insertar las celdas en la fila
                var cell1 = row.insertCell(0);
                var cell2 = row.insertCell(1);
                var cell3 = row.insertCell(2);
                var cell4 = row.insertCell(3);

                // Agregar los datos a las celdas

                //cell1.innerHTML = '<a id="btnDeleteTechnical" class="btn btn-outline-danger btn-xs btnDeleteTechnical" role="button" title="'+ids.deleteW+'" data-id="' + data[i].Id + '"><i class="fas fa-trash"></i></a>';
                cell2.innerHTML = data[i].NameTecnichal;
                cell3.innerHTML = data[i].StatusName;
                cell4.innerHTML = data[i].Comment;
            }
            hideLoading();
        }
    });

    inputElement.value = Id;

    //var idString = $(this).data('id').toString();
    //var idWithZeros = idString.padStart(5, '0');
    //$('#folio-number').text("Folio : " + idWithZeros);

    $('#pvDetailTechnical').appendTo('body').modal('show');
}  ///se queda
$(document).ready(function () {
    $(document).on('click', '.btnDeleteTechnical', function () {
        // Código para abrir el modal aquí
        console.log("SE ABRE LA VENTANA DE CONFIRMACION")
        var technicalId = $(this).data('id');
        console.log('ID del técnico seleccionado:', technicalId);

        var hiddenInput = document.getElementById('hiddenId');
        hiddenInput.value = technicalId;
        console.log(hiddenInput.value)

        $('#pvDeleteTechnical').appendTo('body').modal('show');
    });
});  //se queda 
$(document).ready(function () {
    $(document).on('click', '#btn_DeleteCofirm', function () {
        /*console.log("te voy a eliminar insecto")*/
        var hiddenInput = document.getElementById('hiddenId');

        // Get the value of the hidden input
        var Id = hiddenInput.value;

        if (Id == null || Id == "")
            return;
        $('#pvDeleteTechnical').appendTo('body').modal('hide');




        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.deleteTechncal
            , method: 'POST'
            , cache: false
            , data: { Id: Id }
        });

        request.done(function (data) {
            if (data === 0) {
                alert(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }
            hideLoading();

            alertModal(labels.successfullyProcessed, labels.successfullyProcessed, 'far fa-check-circle');
            location.reload();



        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });



    });
}); // se queda
function clean() {
    $('#modalObservations').val(null);


}
///Al menos tener 50 caractres para que se active el boton de cancelación
$(document).ready(function () {
    function toggleButtonState() {
        var comment = $('#commentcancelFolio').val();
        var button = $('#btnCancelFolio');

        if (comment.length >= 15) {
            button.prop('disabled', false);
        } else {
            button.prop('disabled', true);
        }
    }
    $('#commentcancelFolio').on('input', toggleButtonState);
}); //SE QUEDA
$(document).ready(function () {
    function toggleButtonState() {
        var comment = $('#commentcloseFolio').val();
        var button = $('#btnCloseFolio');

        if (comment.length >= 15) {
            button.prop('disabled', false);
        } else {
            button.prop('disabled', true);
        }
    }
    $('#commentcloseFolio').on('input', toggleButtonState);
}); // SE QUEDA
$(document).ready(function () {
    function toggleButtonState() {
        var comment = $('#commentReopeningFolio').val();
        var button = $('#btnSVReOpen');

        if (comment.length >= 15) {
            button.prop('disabled', false);
        } else {
            button.prop('disabled', true);
        }
    }
    $('#commentReopeningFolio').on('input', toggleButtonState);
}); // SE QUEDA
///saveForm.
$(document).ready(function () {

    var fileDelete = []; // Variable para almacenar los IDs eliminados


    $('.debtn').click(function () {
        var fileId = $(this).data('id'); // Obtiene el ID del archivo a eliminar
        var row = $(this).closest('tr'); // Obtiene la fila que contiene el botón de eliminar


        // Oculta la fila en el HTML
        row.hide();

        fileDelete.push(fileId);

        console.log(fileDelete)
    });

    $("#btnSave").click(function () {
        showLoading(labels.processing);
        $("#btnSave").hide();
        $("#FoliosForm").submit();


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
                }
                else {
                    alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
                }
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
            });
        }


    });

}); //eliminar files
$(document).ready(function () {
    $('#btnExit').click(clearExist);
});
function clearExist() {
    console.log('borraa');
    $('#commentAcceptFolio').val(null); // Limpia el contenido del textarea
    $('#IdHiddens').val(null);
}
////appoiment
$(document).ready(function () {
    $(document).on('click', '.btnEditAppoiment', function () {
        // Código para abrir el modal aquí
        console.log("SE ABRE LA VENTANA DE edicion para la cita")

        cleanButtosnCits();

        $('#pvEditAppoiment').appendTo('body').modal('show');

        if (labels.Admin != 'True') {
            $('.infoReadOnly :input').prop("disabled", true);
        }

        //var Id = $('#IdHiddens').val();


        var Id = $(this).data('id');

        console.log('este id ' + Id)

        var request = $.ajax({
            url: urls.GetOnlyAppoiment,
            method: 'POST',
            data: { Id: Id },
            dataType: "json",
            cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.notfound, labels.notfound, 'fa fa-times-circle');
                $('#EIdHidden').val(null);
                $('#Estatus').text(null);
                $('#Ecustomer').text(null);

                hideLoading();

                return;
            } else {
                console.log(data);



                var statusId = data.statusAppoimentId_Fk;


                var request = $.ajax({
                    url: urls.GetAppoimentStatus
                    , method: 'POST'
                    , data: { statusId: statusId }
                    , cache: false
                });

                request.done(function (data) {
                    $('.infoReadOnly :input').prop("disabled", true);

                    $('#AppoimentStatus').empty();

                    $('#AppoimentStatus').append($('<option>', { value: '', text: labels.select + '...' }));
                    $.each(data, function (i, item) {
                        $('#AppoimentStatus').append($('<option>', {
                            value: item.Value
                            , text: item.Text
                        }));
                    });



                    if (statusId !== "") {
                        $('#AppoimentStatus').val(statusId).change();

                    }
                    hideLoading();

                });

                request.fail(function (jqXHR, textStatus) {
                    hideLoading();
                    alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
                });
                $(document).ready(function () {
                    $('#AppoimentStatus').val(data.statusAppoimentId_Fk);
                });

                console.log(data.statusAppoimentId_Fk)

           


                $('#EDateInicial').val(data.DateNo);
                $('#ETimeStart').val(data.Hours);


                $('#ECustomerInput').val(data.NameCustomerExterior);
                $('#ECustomerInput').prop('readonly', true);
                $('#EPhoneNumberInput').val(data.Phone);
                $('#EDirectionInput').val(data.UbicationExterior);
                $('#EDirectionInput').prop('readonly', true);
                $('#EEmailInput').val(data.Email);
                $('#EStatusInput').val(data.statusName);



                $('#EhiddenIdFolio').val(data.AppoimentId_Fk);
                if (data.AppoimentStatudId===1) {
                    var acceptButton = document.getElementById("btnEditAppoimentAccept");
                    acceptButton.style.display = "inline";
                    var rejectedButton = document.getElementById("btnEditAppoimentRejected");
                    rejectedButton.style.display = "inline";
                }
                if (data.AppoimentStatudId === 2) {
                    var customerButton = document.getElementById("btnEditAppoimentCustomer");
                    customerButton.style.display = "inline";
                }



                // Assuming 'dtFolios' is the ID of the table
                var table = $('#EdtFolios').find('tbody');

                table.empty();

                // Create a new row
                var newRow = $('<tr>');

                // Create and append cells to the row
                newRow.append('<td>' + data.Prefix + '</td>');
                newRow.append('<td>' + data.StatusFolio + '</td>');
                newRow.append('<td>' + data.NameTechincal + '</td>');

                // Append the new row to the table
                table.append(newRow);

                hideLoading();
            }
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
        });
    });
});  //se queda
function EditsaveAppoiment() {

    //var Id = $("EhiddenIdFolio").val();

    //var Id = $(this).data('id');
    //console.log(Id)
    var hiddenElement = document.getElementById("EhiddenIdFolio");
    ////////////////////// PARAMETROS A ENVIAR ///////////////////
    var Id = hiddenElement.value;
    var date = $('#EDateInicial').val();
    var time = $('#ETimeStart').val();
    var StatusFk = $('#AppoimentStatus').val();

    showLoading(labels.processing);
    var folioId = document.querySelector('input[name="IdHidFol"]').value;

    //////////////////////////////////////////////////////////////
    console.log(Id);

    var request = $.ajax({
        url: urls.EditAppoiment,
        method: 'POST',
        data: { Id: Id, date: date, time: time, StatusFk: StatusFk, folioId: folioId },
        dataType: "json",
        cache: false
    });
    request.done(function (data) {
        if (data === 0) {


            hideLoading();

            return;
        } else {
            window.location.href = "/Service/Folios/Index";
            //openAgendDate()
            console.log("SE GUARDO")
            console.log(data)
            hideLoading();
            $('#pvEditAppoiment').appendTo('body').modal('hide');

            var Id = data.Item[0].FoliosId_Fk;

            var updaterequest = $.ajax({
                url: urls.GetAppoiment,
                method: 'POST',
                data: { Id: Id },
                dataType: "json",
                cache: false
            });


            updaterequest.done(function (data) {
                if (data === 0) {

                    return;
                } else {
                    console.log(data)
                    // Obtener la referencia a la tabla
                    var table = document.getElementById("dtCitas");

                    while (table.rows.length > 1) {
                        table.deleteRow(1);
                    }




                    for (var i = 0; i < data.length; i++) {
                        var row = table.insertRow(i + 1); // Insert a new row in the table
                        console.log("here " + data[i].statusAppoimentId_Fk)
                        // Insert the cells into the row
                        var cell = row.insertCell(0); // Only one cell instead of multiple

                        // Check if StatusFolio is equal to 6
                        if (data[i].statusAppoimentId_Fk !== 6) {
                            // Create the combined HTML content
                            var combinedHTML = '<a id="btnDeleteAppoiment" class="btn btn-outline-danger btn-xs btnDeleteAppoiment" role="button" title="' + labels.cancelW + '" data-id="' + data[i].AppoimentId_Fk + '"><i class="fas fa-trash"></i></a>';
                            var combined2HTML = '<a id="btnEditAppoiment" class="btn btn-outline-warning btn-xs btnEditAppoiment" role="button" title="' + labels.editW + '" data-id="' + data[i].AppoimentId_Fk + '"><i class="fa fa-edit"></i></a>';
                            combinedHTML += ' ' + ' ' + combined2HTML + '   ' + data[i].Date; // Add a space before the date

                            // Add the content to the cell
                            cell.innerHTML = combinedHTML;
                        }

                        // Insert other cells in the same row
                        var cell2 = row.insertCell(1);
                        var cell3 = row.insertCell(2);
                        var cell4 = row.insertCell(3);

                        cell2.innerHTML = data[i].AppoimentId_Fk;
                        cell3.innerHTML = data[i].StatusFolio;
                        cell4.innerHTML = "";

                        if (data[i].statusAppoimentId_Fk === 3) {
                            window.location.href = "/Service/Folios/Index";
                        }
                    }

                    hideLoading();
                }
            });

            updaterequest.fail(function (jqXHR, textStatus) {
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
                hideLoading();
            });
        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    });

} ///se queda
$(document).ready(function () {
    $(document).on('click', '.btnDeleteAppoiment', function () {

        var Id = $(this).data('id');
        var StatusId_Fk = 6;

        console.log(Id);

        var request = $.ajax({
            url: urls.ChangeStatusAppoiment,
            method: 'POST',
            data: { Id: Id, StatusId_Fk: StatusId_Fk },
            dataType: "json",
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

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
        });


    });
}); //eliminar cita








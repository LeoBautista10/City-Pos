'use strict';
$(start);
$(cd);
//console.log("HOLAAAAA")
function cd() {
    $('#btnOpenModalEquipment').click(OpenModalEquipment);
    $('#btnOpenModalArticles').click(OpenModalArticles);
    $('#ContractFormC :input').prop('disabled', true);
}
function start() {
    $("#btnSearch").click(search);
    $('#btnSave').click(save);
    $("#dtReceipt").bootstrapTable('uncheckAll');
    $('#Warehouseid').change(changeArticle);
    changeArticle();



    //ExistArticleInContract(5446);

    if (dataValue.Action === "Detail") {
        $('.infoReadOnly :input').prop("disabled", true);

        ///$('#btnSave').remove();
    }


}


function changeArticle() {
    console.log('Cargar articulos')
    $('#WarehouseLotItemId_FK').html('');

    

    var warehouse = $('#Warehouseid').val();
    
    console.log(warehouse)
    if (warehouse === null || warehouse === '' || warehouse === undefined)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetArticlesForWarehouse
        , method: 'POST'
        , data: { warehouse: warehouse }
        , cache: false
    });

    request.done(function (data) {
        $('#WarehouseLotItemId_FK').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#WarehouseLotItemId_FK').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });
        var cmd = $('#WarehouseLotItemId_FK')

        //var val = ids.warehouseLotItem;
        console.log("este viene del model " + ids.warehouseLotItem)
        if (ids.warehouseLotItem !== "") {
            $('#WarehouseLotItemId_FK').val(ids.warehouseLotItem).change();
            console.log(cmd.val())
        }
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function validateInput(event) {
    var key = event.key;
    var allowedKeys = ['Backspace', 'ArrowLeft', 'ArrowRight', 'Delete']; // Teclas permitidas: retroceso, flecha izquierda, flecha derecha, suprimir

    // Comprobar si la tecla está en el arreglo de teclas permitidas o si es un número
    if (allowedKeys.indexOf(key) === -1 && (isNaN(Number(key)) || key === ' ')) {
        event.preventDefault(); // Prevenir la entrada del carácter no permitido
    }
}

$(document).ready(function () {
    // Deshabilitar apertura del calendario en los campos con clase "datepicker"
    $(".datepicker").on("focus", function (e) {
        e.preventDefault();
    });
});

$(document).ready(function () {
    // Add change event handler to EndDate textbox
    //$("#EndDate").on("change", function () {
    //    var startDate = new Date($("#StartDate").val());
    //    var endDate = new Date($("#EndDate").val());

    //    // Compare the dates
    //    if (endDate <= startDate) {
    //        // Display error message
    //        $("#EndDate").siblings(".text-danger").remove();
    //        //$("#EndDate").after('<span class="text-danger">End date must be greater than Start date</span>');
    //        $('#spanModalError').show();
    //        $("#EndDate").val(""); // Clear the EndDate textbox
    //    } else {
    //        // Remove error message
    //        $("#EndDate").siblings(".text-danger").remove();
    //        $('#spanModalError').hide();
    //    }
    //});

    $("#StartDate, #EndDate").on("change", function () {
        var startDate = new Date($("#StartDate").val());
        var endDate = new Date($("#EndDate").val());

        // Compare the dates
        if (endDate <= startDate) {
            // Display error message
            $("#EndDate").siblings(".text-danger").remove();
            //$("#EndDate").after('<span class="text-danger">End date must be greater than Start date</span>');
            $('#spanModalError').show();
            $("#EndDate").val(""); // Clear the EndDate textbox
        } else {
            // Remove error message
            $("#EndDate").siblings(".text-danger").remove();
            $('#spanModalError').hide();
        }
    });
});







$('#btnModalAddArticle').click(addArticle);
$('#btnModalAddEquipment').click(addEquipment);
//$('#btnSend').click(sendMessage);
function OpenModalArticles() {
    $('#pvContact').appendTo('body').modal('show');
}
function OpenModalEquipment() {
    $('#pvAddEquipment').appendTo('body').modal('show');
    $('#spanExist2').addClass('spanRed no-display');
}
//function sendMessage() {
//    console.log("ENTRO");
//    var list = [];
//    $.each($("#dtReceipt").bootstrapTable('getSelections'), function (i, item) {
//        console.log(item.Id);
//        list.push(item.Id);
//    });

//        console.log(list);

//        var model = {
//            Ids: list
//        };

//        var request = $.ajax({
//            url: urls.SendEmail
//            , method: "POST"
//            , data: model
//            , cache: false
//        });
        
//        request.done(function (data) {
//            hideLoading();
//            if (data) {
//                //$("#btnSearch").click();
//                showLoading(labels.Sending);
                
//                setTimeout(function () {
//                    hideLoading();
//                }, 10000); // 10 seconds
//                $("#dtReceipt").bootstrapTable('uncheckAll');
//            } else {
//                alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
//            }
//        });

//        request.fail(function (jqXHR, textStatus) {
//        });
//}


function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#ContractForm").submit();
}
function save() {

    showLoading(labels.processing);
    $('#ContractForm').submit();
}
function addArticle() {
    cleanSpan();
    console.log("ENTRO")
    
    var Name = $('#name').val();
    var Phone = $('#phone').val();
    var Emails = $('#email').val();

    var tr = $('#dtArticle tbody tr');
    var isItTheFirtsItem = false;
    if (tr.length <= 0)
        isItTheFirtsItem = true;

    if (!validationContact(Name, Phone, Emails))
        return;
    if (!validateEmails(Emails))

        return;

    $('#pvContact').appendTo('body').modal('hide');
    showLoading(labels.processing);
    var tbody = $('#dtArticle tbody');
    var index = tbody.children().length;

    var html = htmlToAdd(
        index,
        Name,
        Phone,
        Emails);
    $(html).appendTo(tbody);
    clean();
    hideLoading();
}

function htmlToAdd(index, Name, Phone, Emails) {
    var html = '';

    html += '<tr>';
    html += '<td><input type="hidden" name="Item[' + index + '].Name" value="' + Name + '" />';
    html += Name + '</td>';
    html += '<td><input type="hidden" name="Item[' + index + '].Phone" value="' + Phone + '" />';
    html += Phone + '</td>';
    html += '<td><input type="hidden" name="Item[' + index + '].Emails" value="' + Emails + '" />';
    html += Emails + '</td>';
    html += '</tr>';

    return html;
}
function clean() {
    $('#name').val(null);
    $('#phone').val(null);
    $('#email').val(null);

    $('#Warehouseid').val(null).change();
    //$('#spanExist').empty();
    //$('#spanExist2').empty();
    //cleanSpan();
}
function addEquipment() {
  
    //$('#spanExist').empty();
    //$('#spanExist2').empty();
    var WarehouseLotItemId = $('#WarehouseLotItemId_FK').val();
    console.log(WarehouseLotItemId)
    console.log("SE AGREGA AL HTML LOS EQUIPOS")

    var request = $.ajax({
        url: urls.GetInfoArticle
        , method: 'POST'
        , cache: false
        , data: { WarehouseLotItemId: WarehouseLotItemId  }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        console.log(data)


        var Id = data.Id;
        var Name = data.Name;
        var Code = data.Code;
        var Serie = data.Serie;


        if (!validationAddArticle(Serie)) {
            // Mostrar el mensaje y ocultarlo después de 5 segundos
            $('#spanExist2').show();

            setTimeout(function () {
                $('#spanExist2').hide();
            }, 1000); // 5000 milisegundos = 5 segundos

            return; // Salir de la función si la validación falla
        }
        //if (!validationAddArticle(Serie))
        //    return;
        //if (!ValidateArticleInContract(Id)) {
        //    return;



        ExistArticleInContract(Id)
            .then(function (canAdd) {
                if (canAdd === false) {
                    // Agrega el equipo aquí
                    $('#pvAddEquipment').appendTo('body').modal('hide');
                    showLoading(labels.processing);
                    var tbody = $('#dtArticleEquipment tbody');
                    var index = tbody.children().length;

                    var html = htmlToAddArticle(
                        index,
                        Id,
                        Name,
                        Code,
                        Serie);
                    $(html).appendTo(tbody);
                    clean();
                    hideLoading();
                } else {
                   
                }
            })
            .catch(function (error) {
                alertModal(labels.error, error.message, 'fa fa-times-circle');
            });


       
    });


    

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });





}





//function htmlToAddArticle(index,Id, Name, Code, Serie) {
//    var html = '';

//    html += '<tr>';
//    html += '<input type="hidden" id="IdHidden" name="Series[' + index + '].Id" value="' + Id + '" />';
//    html += '<td><input type="hidden" id="Code" name="Series[' + index + '].Name" value="' + Code + '" />';
//    html += Code + '</td>';
//    html += '<td><input type="hidden" name="Series[' + index + '].Code" value="' + Name + '" />';
//    html += Name + '</td>';
//    html += '<td><input type="hidden" name="Series[' + index + '].Serie" value="' + Serie + '" />';
//    html += Serie + '</td>';
//    html += '<td>';
//    html += '<a id="btnOpenFile" class="btn btn-outline-info btn-xs btnOpenFile" role="button">';
//    html += '<i class="fas fa-plus"></i></a>';
//    html += '</td>';
//    html += '</tr>';

//    return html;
//}
function htmlToAddArticle(index, Id, Name, Code, Serie) {
    var html = '';

    html += '<tr>' +
        '<input type = "hidden" name = "Series[' + index + '].Serie" value = "' + Serie + '" data-ArticleId="" />';
    html += '<input type="hidden" class="IdHidden" name="Series[' + index + '].Id" value="' + Id + '" />';
    html += '<td><input type="hidden" name="Series[' + index + '].Serie" value="' + Serie + '" />';
    html += Serie + '</td>';
    html += '<td><input type="hidden" class="Code" name="Series[' + index + '].Code" value="' + Code + '" />';
    html += Code + '</td>';
    
    html += '<td><input type="hidden" name="Series[' + index + '].Name" value="' + Name + '" />';
    html += Name + '</td>';
   
    //html += '<td>';
    //html += '<a class="btn btn-outline-info btn-xs btnOpenFile" role="button">';
    //html += '<i class="fas fa-plus"></i></a>';
    //html += '</td>';
    html += '</tr>';

    return html;
}

function validationAddArticle(ArticleId) {
    var valid = true;

    //var checked = document.getElementById('checkManual').checked;


    if (!ExistArticle(ArticleId)) {
        valid = false;
       // $('#spanExist2').show();
    }


    return valid;
}




function ExistArticle(ArticleId) {
    var valid = true;
    var tr = $('#dtArticleEquipment tbody tr');

    $.each(tr, function (i, e) {
        var _ArticleId = $(e).find('input[data-ArticleId]').val();
        if (ArticleId === _ArticleId) {
            valid = false;
            return false;
        }
    });

    return valid;
}

//function ValidateArticleInContract(ArticleId) {
//    var valid = true;

//    if (!ExistArticleInContract(ArticleId)) {
//        valid = false;
//        $('#spanExist').show();
//    }
//}



function ExistArticleInContract(ArticleId) {
    return new Promise(function (resolve, reject) {
        var wli = ArticleId;
        var request = $.ajax({
            url: urls.validateArticleInContract,
            method: 'POST',
            cache: false,
            data: { wli: wli }
        });

        request.done(function (data) {
            if (data === 0) {
                resolve(false);
                console.log(data)
                
            } else {
                $('#spanExist2').show();

                setTimeout(function () {
                    $('#spanExist2').hide();
                }, 1000); // 5000 milisegundos = 5 segundos

            }
        });

        request.fail(function (jqXHR, textStatus) {
            alert("no esta trayendo nada")
            hideLoading();
            reject(new Error(textStatus));
        });
    });
}





  //  $(document).ready(function() {
  //      // Add click event listener to all buttons with the class "btn-upload"
  //      $(".btn-upload").click(function () {
  //          // Get the data-index attribute from the button to identify the row
  //          var rowIndex = $(this).data("index");
  //          // Trigger the corresponding file input to select a file
  //          $("#fileToUpload[" + rowIndex + "]").click();
  //      });

  //  // Add change event listener to all file inputs with the class "btnAddUploadDirect"
  //  $(".btnAddUploadDirect").change(function() {
  //    var rowIndex = $(this).data("index");
  //  var fileInput = $(this)[0].files[0];

  //  // Assuming you have a textarea with the ID "ObservationsFiles" in the same row
  //  var observations = $("#ObservationsFiles[" + rowIndex + "]").val();

  //  // Update the HTML content with the newly uploaded file information
  //  var tbody = $('#selectedFiles tbody');
  //  var index = tbody.children().length + 1;
  //  var html = '';
  //  html += '<tr> <td>' + fileInput.name + '</td>';
  //      html += '<td><textarea id="ObservationsFiles[' + rowIndex + ']" name="ObservationsFiles[' + rowIndex + ']" rows="3" cols="1" class="form-control">' + observations + '</textarea></td>'
  //      html += "<td><div class='widget-toolbar' role='menu'><a href='#' class='btn btn-outline-danger btn-xs' id='btnUploadDelete[" + index + "]'>";

  //          html += '<i class="far fa-trash-alt"></i></a></div></td></tr>';

  //  tbody.append(html);
  //  });
  //});


function validateEmails(email) {
    //var valid = true;
    //const regexEmail = /^[^\s@]+@[^\s@]+\.\w+$/;

    //return regexEmail.test(email);

    //si el email cumple regresar true
    const regexEmail = /^[^\s@]+@[^\s@]+\.\w+$/;

    // Utiliza la función test() de la expresión regular para verificar si el email cumple con el formato
    const isValid = regexEmail.test(email);

    // Retorna true si el email cumple con el formato, y false en caso contrario
    if (!isValid)
        $('#spanModalEmail').show()
    return isValid;

}




$(document).ready(function () {
    let selectedRow = null; // Variable para almacenar el renglón seleccionado anteriormente

        $(document).on('click', '.btnOpenFile', function () {
            ///ESTE ES EL ID DE LA SERIE
            var Id = $(this).closest('tr').find('input[name^="Series"][name$=".Id"]').val();
            ///ESTE ES EL CONTRATO AL QUE PERTENECE
            var ContractId = $(this).closest('tr').find('input[name^="Series"][name$=".ContractIf_Fk"]').val();


            console.log(ContractId);
            console.log(Id);
            var code = $(this).closest('tr').find('input[name^="Series"][name$=".Code"]').val();

            $('#folio-number').text(code);

            var table = document.getElementById("selectedFiles");


            while (table.rows.length > 1) {
                table.deleteRow(1);
            }
            var id = $(this).data('id');
            var request = $.ajax({
                url: urls.GetDouemnts,
                method: 'POST',
                data: { Id: Id },
                dataType: "json",
                cache: false
            });

            request.done(function (data) {
                if (data === 0) {

                    return;
                } else {
                    console.log(data);


                    var table = document.getElementById("selectedFiles");
                    for (var i = 0; i < data.length; i++) {
                        var row = table.insertRow(i + 1); // Insertar una nueva fila en la tabla

                   
                        var cell1 = row.insertCell(0);
                        var cell2 = row.insertCell(1);
                        var cell3 = row.insertCell(2);

                        cell1.innerHTML = data[i].Name;
                        cell2.innerHTML = data[i].Comment;
                        cell3.innerHTML = '<a href="/Service/Contract/DownloadFiles/' + data[i].Id + '" class="btn btn-outline-success btn-xs" target="_blank" title="Download"><i class="fa fa-file-download"></i></a>';

                    }
                    hideLoading();
                }
            });
            var code = $(this).closest('tr').find('input[name^="Series"][name$=".Code"]').val();
            $('#IdHidden').val(Id);
            $('#folio-number').text(code);
            $('#pvFile').appendTo('body').modal('show');
        });

        $(document).on('click', '#btnAddDoument', function () {
            console.log("se cargan los documentos");

            var Id = $("#IdHidden").val();

            var form = $("#fileForm")[0];

            var formData = new FormData(form);

            formData.append('Id', Id);

            $.ajax({
                url: urls.SaveDouemnts,
                type: form.method,
                data: formData,
                processData: false,
                contentType: false,
                success: function (data) {
                    $("#pvFile").modal("hide");
                },
                error: function (error) {
                }
            });
        
        });


});
function cleanSpan() {
    $('#spanModalName').hide();
    $('#spanModalPhone').hide();
    $('#spanModalEmail').hide();

}

function validationContact(name, phone, email) {
    var valid = true;
    if (name === null || name === '') {
        valid = false;
        $('#spanModalName').show();
    }
    if (phone === null || phone === '') {
        valid = false;
        $('#spanModalPhone').show();
    }
    if (email === null || email === '') {
        valid = false;
        $('#spanModalEmail').show()
    };
    return valid;
    }



$(document).ready(function () {

    var contactDelete = []; // Variable para almacenar los IDs eliminados


    $('.delContactbtn').click(function () {
        var fileId = $(this).data('id'); // Obtiene el ID del archivo a eliminar
        var row = $(this).closest('tr'); // Obtiene la fila que contiene el botón de eliminar


        // Oculta la fila en el HTML
        row.hide();

        contactDelete.push(fileId);

        console.log(contactDelete)
    });

    $("#btnSave").click(function () {
        showLoading(labels.processing);
        $("#btnSave").hide();
        $("#ContractForm").submit();


        if (contactDelete.length > 0) {
            var request = $.ajax({
                url: urls.GetDeleteContact,
                method: 'POST',
                data: { contactDelete: contactDelete },
                cache: false
            });

            request.done(function (data) {
                if (data) {
                    hideLoading();
                    window.location.href = "/Service/Contract/Index";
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

});



'use strict';



$(start);


function start() {
    $('#btnLotItemFolio').click(cleanLotItemFolio);
    //$('#btnSerie').click(cleanLotItemFolio);
    $('#btnQuantity').click(cleanQuantity);
    $('#btnCloseInventory').click(openCloseModal);
    //$('#btnSave').disabled = true;
    $('#btnAuthorize').click(OpenModalAuthorize);
    $('#btnAuthorized').click(Authorize);

    $('#btnGeneric').html('<i class="fas fa-plus"></i> ' + labels.missingMessage);
    $('#btnSync').html('<i class="fas fa-sync"></i> ' + labels.Update);

    $('#btnGeneric').click(openModalMising);
    $('#btnSync').click(updateStock);
    //$('#Search').keydown(keydownItem);


    


    switch (parseInt(dataValues.TabNumber)) {
     
        case 5:
            $('#general-tab').removeClass('active'); 
            $('#general').removeClass('active'); 
            $('#navFiles').addClass('active'); 
            $('#file').addClass('active show'); 
            break;


        case 6:
            $('#general-tab').removeClass('active'); 
            $('#general').removeClass('active'); 
            $('#navImages').addClass('active'); 
            $('#images').addClass('active show'); 
            break;

        case 4:
            $('#general-tab').removeClass('active');
            $('#general').removeClass('active');
            $('#navToPay').addClass('active');
            $('#toPay').addClass('active show');
            $('#errorMessage').text("La suma de los porcentajes debe ser igual a 100.");
            break;

        default:
            $('#navFiles').removeClass('active'); 
            $('#general-tab').addClass('active'); 
            break;

    }

 
    $('#btn_DeleteCofirm').click(ImageDelete);

}





function updateStock() {
    var Id = dataValues.Inventory;
    console.log("aqui debe entrar a verificar el stock " + Id)

    if (Id === '' && Id === undefined)
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.UpdateStock
        , method: 'post'
        , cache: false
        , data: { Id: Id }
    });


    request.done(function (data) {
        if (data===1) {
            Swal.fire({
                icon: "success",
                title: "¡Éxito!",
                html: "Se ctualizo correctamente", 
                timer: 2000,
            });
            window.location = urls.Index;
        }
       
        hideLoading();
    });

    request.fail(function (jqxhr, textstatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}

//function keydownItem(e) {
//    let CodeProduct = $(this).val();

//    var code = e.which || e.keyCode;
//    if (code === 9 || code === 13) {
//        e.preventDefault();
//        $('#Quantity').focus();
        

//        console.log(CodeProduct);

//        CodeProduct = CodeProduct.replace("PLOWS", "");
//        CodeProduct = CodeProduct.trim();
//        if (CodeProduct.length <= 7) {
//            console.log("Es un código " + CodeProduct);
//        } else {
//            console.log("Es una serie " + CodeProduct);
//        }


//        getLotItemFolio(CodeProduct);

//        return;
//    }
//}
function getLotItemFolio(CodePropduct) {

    console.log(dataValues.Inventory)

    var model = {
        Inventory: dataValues.Inventory
        , CodeProduct: CodePropduct.length < 8 ? CodePropduct : ''
        , Serie: CodePropduct.length > 8 ? CodePropduct : ''
    };


    console.log(model)

    if (model.Inventory !== '' && model.Inventory !== null
        //&& model.LotItemFolio !== '' && model.LotItemFolio !== null
    ) {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetArticle
            , method: 'POST'
            , cache: false
            , data: model
        });

        request.done(function (data) {
            switch (data) {
                case 0:
                    alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                    break;
                case 2:
                    alertModal(labels.error, labels.CountError2, 'fa fa-times-circle');
                    break;
                case 3:
                    alertModal(labels.error, labels.CountError3, 'fa fa-times-circle');
                    break;
                case 4:
                    alertModal(labels.error, labels.CountError4, 'fa fa-times-circle');
                    break;
                case 5:
                    alertModal(labels.error, labels.CountError5, 'fa fa-times-circle');
                    break;
                case 6:
                    alertModal(labels.error, labels.CountError6, 'fa fa-times-circle');
                    break;
                case 7:
                    alertModal(labels.error, labels.CountError7, 'fa fa-times-circle');
                    break;
                case 8:
                    alertModal(labels.error, "El articulo no se encuentra en este inventario", 'fa fa-times-circle');
                    break;
            }


            //return;


            $('#Lot').val(data.Lot);
            $("#Article").val(data.Article);
            //$("#LotItemFolio").val(data.LotItemId);
            if (data.Consolidated === true) {
                $('#Quantity').val(data.CurrentQuantity);
                $('#btnQuantity').off('click');
            }
            else {
                $('#Quantity').prop("readonly", false);
                $('#btnQuantity').click(cleanQuantity);
            }

            hideLoading();
            if (model.Serie !== null && model.Serie !== '' && model.Serie !== undefined) {
                $('#Quantity').val(1);
                /* save();*/
            }
            else {
                //setTimeout(function () {
                //    $('#Quantity').focus();
                //}, 300);
            }

        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}




$('#Files').change(function () {
    var file = $('#Files')[0].files[0];

    if (file) {
        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file);
        formdata.append("Id", dataValues.Inventory);
        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.Upload);
        xhr.send(formdata);
        xhr.responseType = "json";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4 && xhr.status == 200) {
                if (xhr.response == "1") {
                    var url = new URL(window.location.href);
                    url.searchParams.set('TabNumber', file.type === 'image/jpeg' || file.type === 'image/png' ? '6' : '5');
                    window.location.href = url.href;
                    $('#TabNumber').val(file.type === 'image/jpeg' || file.type === 'image/png' ? '6' : '5');
                }
                else {
                    alertModal("@Resource.Error", "@Resource.FailConnectServer", "fa fa-check-circle");
                    hideLoading();
                }
            }
        }
    }
});

$('#FilesImages').change(function () {
    var file = $('#FilesImages')[0].files[0];

    if (file) {
        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file);
        formdata.append("Id", dataValues.Inventory);
        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.Upload);
        xhr.send(formdata);
        xhr.responseType = "json";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4 && xhr.status == 200) {
                if (xhr.response == "1") {
                    var url = new URL(window.location.href);
                    url.searchParams.set('TabNumber', file.type === 'image/jpeg' || file.type === 'image/png' ? '6' : '5');
                    window.location.href = url.href;
                    $('#TabNumber').val(file.type === 'image/jpeg' || file.type === 'image/png' ? '6' : '5');
                }
                else {
                    alertModal("@Resource.Error", "@Resource.FailConnectServer", "fa fa-check-circle");
                    hideLoading();
                }
            }
        }
    }
});





function OpenModalAuthorize() {
    console.log("se abre modal para autorizar");

    $('#pvModalAuthorize').appendTo('body').modal('show');
}


function openModalMising() {

    if (dataValues.IsMissing=='False') {
        loadCatalogData();
    }

    
    $('#pvMissingLabels').appendTo('body').modal('show');
}

function Authorize() {

    var Type = dataValues.TypeInventory;
    var request = $.ajax({
        url: urls.Authorize
        , method: 'post'
        , cache: false
        , data: { Inventory: dataValues.Inventory}
    });


    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        if (data === 2) {
            alertModal(labels.warning, "Debe contener al menos una Fotografía de puerba de la sucursal", 'fa fa-times-circle');
            $('#pvModalAuthorize').appendTo('body').modal('hide');
            hideLoading();

            return;
        }

       
        $('#pvModalAuthorize').appendTo("body").modal("hide");

        alertModal(labels.information, labels.successfullyProcessed, 'fa fa-check-circle');


        if (Type === '4') {
           
                window.location = urls.Index;
           
        }
        if (Type === '5') {
           
                window.location = urls.IndexB;
           
        }


        //window.location = urls.Index;
        hideLoading();
    });

    request.fail(function (jqxhr, textstatus) {
        hideLoading();
        alertmodal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}


//function keydownQuantity(e) {
//    var code = e.which || e.keyCode;

//    // Backspace and Tab and Enter
//    if (code === 9 || code === 13) {

//        save();

//        return;
//    }
//}



function loadCatalogData() {

    $.ajax({
        url: urls.GetMissing,
        type: 'POST',
        success: function (data) {

            $('#modalMissing').empty();


            var table = $('<table class="table table-bordered"></table>');


            var thead = $('<thead><tr><th>' + labels.Name + '</th><th>' + labels.Quantity + '</th></tr></thead>');
            table.append(thead);


            var tbody = $('<tbody></tbody>');
            data.forEach(function (item) {
                var row = $('<tr></tr>');
                row.append('<td>' + item.Name + '</td>');


                var inputField = $('<input type="number" class="form-control text-right" data-id="' + item.Id + '">');
                inputField.attr('id', 'captureField_' + item.Id);
                row.append($('<td></td>').append(inputField));

                tbody.append(row);
            });
            table.append(tbody);


            $('#modalMissing').append(table);
        },
        error: function () {

            alert('Error al cargar los datos del catálogo');
        }
    });
}

$('#btnModalMissingLabel').click(SaveMissing);



function SaveMissing() {

    //var Type = dataValues.TypeAudit;

    var inventory = dataValues.Inventory;
    var missingItems = [];

    $("#modalMissing tbody tr").each(function () {



        var id = $(this).find("input").data("id");
        var quantity = parseFloat($(this).find("input").val());

        quantity = quantity === null || quantity === "" ? 0 : quantity;




        missingItems.push({ id: id, quantity: quantity });
    });

    console.log(missingItems);

    var request = $.ajax({
        url: urls.SaveMissing,
        method: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ InventoryId: inventory, model: missingItems }),
        cache: false
    });

    request.done(function (data) {
        if (data > 0) {
            Swal.fire("Guardado!", "", "success");

            setTimeout(function () {
                showLoading(labels.processing);
            }, 3000);
       
                setTimeout(function () {
                    window.location = urls.Index;
                }, 3000);
            
          
            
           
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "Ocurrió un error inesperado"
            });
            $('#modalBtnSaveMissing').appendTo('body').modal('hide');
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




$(document).ready(function () {


    $("#modalMissing tbody tr input[type='number']").on('input', function () {
        // Obtener el valor del campo de entrada
        var newValue = $(this).val();

        // Actualizar el valor del atributo value del campo de entrada
        $(this).attr('value', newValue);
    });


    $('#Serie').keydown(keydownLotItem);

    //$('#btnAply').click(getLotItemFolioS);
   
    $('#LotItemFolio').keydown(function (event) {
        //$('#Quantity').val('');
        
        
        if (event.which === 9 || event.keyCode===13) { // Verifica si la tecla presionada es Tab
            getLotItemFolio()
            event.preventDefault(); // Previene el comportamiento por defecto del Tab
            $('#Serie').prop("readonly", true);
            $('#Quantity').prop("readonly", false);
            $('#Quantity').focus(); // Establece el foco en el campo #Quantity
        }
    });

    //$('#Quantity').keydown(keydownQuantity);
    function keydownLotItem(e) {
        var code = e.which || e.keyCode;

        // Verifica si se presionó Tab o Enter
        if (code === 9 || code === 13) {
            e.preventDefault(); // Previene el comportamiento por defecto del Tab o Enter
            $('#Quantity').focus();
            console.log("Tecla Tab o Enter presionada");
            getLotItemFolio();
           
            return;
        }
    }


    function keydownQuantity(e) {
        var code = e.which || e.keyCode;

        // Verifica si se presionó Tab o Enter
        if (code === 9 || code === 13) {
            e.preventDefault();
            $('#LotItemFolio').focus();
            getLotItemFolioS(); // Llama a la función para resaltar la fila
            return;
        }
    }

    
    //var countedRows = [];

    var countedRows = [];

    function getLotItemFolioS() {
        // Deshabilitar el boton de cierre del inventario y habilitar el boton de guardar
        document.getElementById('btnCloseInventory').disabled = true;
        document.getElementById('btnSave').disabled = false;

        // Variables para calcular totales
        var missingMoneyTotal = 0;
        var spareMoneyTotal = 0;
        var quantity = $('#Quantity').val(); // Obtener la cantidad ingresada

       

        // Obtener el valor de LotItemFolio y Serie
        var lotItemFolioValue = $('#LotItemFolio').val();
        var serie = $('#Serie').val();

        if (quantity === '0') {
            // Restablecer el conteo de la línea al estado inicial
            resetRow(lotItemFolioValue, serie);
            
            return;
        }

        // Validaciones de Serie y Cantidad
        if (serie.trim() !== '' && serie.trim() !== null && serie.trim() !== "") {
            if (quantity !== '0' && quantity !== '1') {
                $('#spanQuantityMore').removeClass('no-display');
                return;
            }
        }
        if ((lotItemFolioValue.trim() !== '' && lotItemFolioValue.trim() !== null && lotItemFolioValue.trim() !== "") && (serie.trim() === '' || serie.trim() === null || serie.trim() === "")) {
            if (quantity === '' || quantity === null || quantity === undefined) {
                $('#spanQuantity').removeClass('no-display');
                return;
            }
        }

        
        $('#dtControlS tbody tr').each(function () {
            var row = $(this);
            var idColumnValue;
            var idColumnValueSerie;

            if (parseInt(dataValues.TypeInventory) === 5) {
                idColumnValue = row.find('td:eq(5)').text().trim().replace(/[^\w\s]/gi, '');
                idColumnValueSerie = row.find('td:eq(7)').text().trim();
            } else {
                idColumnValue = row.find('td:eq(6)').text().trim().replace(/[^\w\s]/gi, '');
                idColumnValueSerie = row.find('td:eq(8)').text().trim();
            }
          



            var stock = parseFloat(row.find('td:eq(9)').text().replace(/[^\d.]/g, '')); 
            var groupId = row.find('td[data-group-id]').attr('data-group-id');
            var cant = parseFloat(row.find('td:eq(10)').text().replace(/[^\d.]/g, ''));

            
            if (serie.trim() !== '' && serie.trim() !== null && serie.trim() !== "") {

                var seriesArray = idColumnValueSerie.split(',');
                console.log(seriesArray);
                var match = false;
                for (var i = 0; i < seriesArray.length; i++) {
                    // Comparar el elemento actual con "serie" después de eliminar los espacios en blanco
                    if (seriesArray[i].trim() === serie.trim()) {
                        // Si hay una coincidencia, establecer "match" en true y salir del bucle
                        match = true;
                        break;
                    }
                }

                if (match) {
                    

                    var isSerialized = (isSerializedValue === 'true');

                    // Verificar si IsSerialized es true y realizar la validación adicional
                    if (isSerialized) {
                        if (cant == 1) {
                            alertModal(labels.warning, 'La serie ya fue contabilizada, no se puede registrar más de una vez.', 'fa fa-times-circle');
                            return;
                        }
                    }

                 
                    //Si en pre ionventario entra aqui
                    if (parseInt(dataValues.TypeInventory) === 5) {
                        console.log("preinventario")

                      

                        var RgsiterCell = row.find('td:eq(8)');
                        var RgsiterCellValue = parseInt(RgsiterCell.text());
                        if (RgsiterCellValue == 1) {
                            alertModal(labels.warning, 'La serie ya fue contabilizada, no se puede registrar más de una vez.', 'fa fa-times-circle');
                            return;
                        }

                        RgsiterCell.text(quantity)

                        updateCounts(groupId, '_count', quantity );

                        if (!countedRows.includes(row)) {
                            countedRows.push(row);
                        }
                        return
                    }

                    var quantityCell = row.find('td:eq(10)'); 
                    var quantityValue = parseInt(quantityCell.text());
                    var newQuantityValue = quantityValue + parseInt(quantity);
                    quantityCell.text(newQuantityValue);

                    var UltimatPrice = parseFloat(row.find('td:eq(5)').text().replace(/[^\d.]/g, ''));
                    var difference = stock - newQuantityValue;

                    if (difference >= 0) {
                        var missingCell = row.find('td:eq(11)');
                        var newMissingValue = parseInt(missingCell.text()) - newQuantityValue;
                        missingCell.text(newMissingValue < 0 ? 0 : newMissingValue);

                        var missingMoney = row.find('td:eq(13)');
                        var opreationfaltante = (newMissingValue * UltimatPrice);
                        missingMoney.text("$" + opreationfaltante.toFixed(2));

                        //totales por grupo
                        updateGroupTotals(groupId, '_missing', UltimatPrice, newQuantityValue);
                    } else {
                        var spareCell = row.find('td:eq(12)');
                        var newSpareValue = parseInt(spareCell.text()) + difference;
                        var spare = Math.max(0, newQuantityValue - stock);
                        spareCell.text(spare);

                        var spareMoney = row.find('td:eq(14)');
                        var operationSobrante = spare * UltimatPrice;
                        spareMoney.text("$" + operationSobrante.toFixed(2));

                        // totales por grupo
                        updateGroupTotals(groupId, '_spare', UltimatPrice, spare);
                    }

                    // coincidencia de stock
                    updateStockBadge(row, newQuantityValue, stock);

                    // se area al arreglo
                    if (!countedRows.includes(row)) {
                        countedRows.push(row);
                    }
                }
            } else { //Lote 
                if (idColumnValue === lotItemFolioValue.trim()) {



                    if (parseInt(dataValues.TypeInventory) === 5) {
                        console.log("preinventario")



                        var RgsiterCell = row.find('td:eq(8)');
                        var RgsiterCellValue = parseInt(RgsiterCell.text());
                      
                        var attributeName = 'IsSerialized_' + lotItemFolioValue.trim();
                        var isSerializedValue = $('[name="' + attributeName + '"]').val();


                        var isSerialized = (isSerializedValue === 'true');

                        // Verificar si IsSerialized es true y realizar la validación adicional
                        if (isSerialized) {
                            if (cant == 1 && idColumnValueSerie != null && idColumnValueSerie != "") {
                                alertModal(labels.warning, 'La serie ya fue contabilizada, no se puede registrar más de una vez.', 'fa fa-times-circle');
                                return;
                            }
                            if (parseInt(quantity) > 1 && idColumnValueSerie != null && idColumnValueSerie != "") {
                                alertModal(labels.warning, 'Las series son únicas. Solo se debe registrar un conteo. Por favor, verifica.', 'fa fa-times-circle');
                                return;
                            }
                        }

                        RgsiterCell.text(RgsiterCellValue + parseInt(quantity))

                        updateCounts(groupId, '_count', quantity);

                        if (!countedRows.includes(row)) {
                            countedRows.push(row);
                        }


                        return;
                    }

                    

                    //if (cant == 1 && idColumnValueSerie != null && idColumnValueSerie != "") {
                    //    alertModal(labels.warning, 'La serie ya fue contabilizada, no se puede registrar más de una vez.', 'fa fa-times-circle');
                    //    return;
                    //}
                    //if (quantity > 1 && idColumnValueSerie != null && idColumnValueSerie != "") {
                    //    alertModal(labels.warning, 'La series, son unicas solamente se debe registrar 1 conteo, favor de verificar.', 'fa fa-times-circle');
                    //    return;
                    //}

                    
                    var attributeName = 'IsSerialized_' + lotItemFolioValue.trim();
                    var isSerializedValue = $('[name="' + attributeName + '"]').val();


                    var isSerialized = (isSerializedValue === 'true');

                    // Verificar si IsSerialized es true y realizar la validación adicional
                    if (isSerialized) {
                        if (cant == 1 && idColumnValueSerie != null && idColumnValueSerie != "") {
                            alertModal(labels.warning, 'La serie ya fue contabilizada, no se puede registrar más de una vez.', 'fa fa-times-circle');
                            return;
                        }
                        if (parseInt(quantity) > 1 && idColumnValueSerie != null && idColumnValueSerie != "") {
                            alertModal(labels.warning, 'Las series son únicas. Solo se debe registrar un conteo. Por favor, verifica.', 'fa fa-times-circle');
                            return;
                        }
                    }



                    var quantityCell = row.find('td:eq(10)');
                    var quantityValue = parseInt(quantityCell.text());

                    var missingCell = row.find('td:eq(11)');
                    var missingCellVal = parseInt(missingCell.text());

                    var newQuantityValue = parseInt(quantity);
                    var quantitySum = parseInt(newQuantityValue + quantityValue);
                    quantityCell.text(newQuantityValue + quantityValue);

                    var UltimatPrice = parseFloat(row.find('td:eq(5)').text().replace(/[^\d.]/g, ''));
                    var difference = stock - quantitySum;

                    if (difference >= 0 && missingCellVal != 0) {
                        var newMissingValue = parseInt(missingCell.text()) - quantity;
                        missingCell.text(newMissingValue < 0 ? 0 : newMissingValue);

                        var missingMoney = row.find('td:eq(13)');
                        var opreationfaltante = (stock - quantitySum) * UltimatPrice;
                        missingMoney.text("$" + opreationfaltante.toFixed(2));

                        //  totales por grupo
                        updateGroupTotals(groupId, '_missing', UltimatPrice, quantity);
                    } else {
                        missingCell.text(0);
                        var missingMoney = row.find('td:eq(13)');
                        var opreationfaltante = 0;
                        missingMoney.text("$" + opreationfaltante.toFixed(2));

                        //  totales por grupo
                        updateGroupTotals(groupId, '_missing', UltimatPrice, missingCellVal);

                        var spareCell = row.find('td:eq(12)');
                        var newSpareValue = parseInt(spareCell.text()) + difference;
                        var spare = Math.max(0, quantitySum - stock);
                        spareCell.text(spare);

                        var spareMoney = row.find('td:eq(14)');
                        var operationSobrante = spare * UltimatPrice;
                        spareMoney.text("$" + operationSobrante.toFixed(2));

                        //  totales por grupo
                        updateGroupTotals(groupId, '_spare', UltimatPrice, spare);
                    }

                    // coincidencia de stock
                    updateStockBadge(row, quantitySum, stock);

                    //  fila al arreglo de contadas
                    if (!countedRows.includes(row)) {
                        countedRows.push(row);
                    }
                }
            }
        });

      
        cleanLotItemFolio();
        clear();
    }


    function clear() {
        $('#LotItemFolio').val('');
        $('#Quantity').val('');
        $('#Serie').val('');
        $('#Serie').prop("readonly", false);
        $('#Quantity').prop("readonly", true);
        $('#LotItemFolio').focus();
        $('#spanQuantityMore').addClass('no-display');
        $("#Article").val('');
        $('#spanQuantity').addClass('no-display');
    }




    
    $('#btnCloseInventoryModalAudit').click(saveCloseCoutValidation)
    $('#modalBtnSavArqueo').click(SaveArqueo);

    function saveCloseCoutValidation() {


        if (parseInt(dataValues.TypeInventory) === 5) {
            saveCloseCout(null)
        } else {
            callArqueo()
        }

        


        
    }



      
    function saveCloseCout(ArqueoId) {
        var dataToSend = [];

        var Type = dataValues.TypeInventory;

        if (Type === '5') {
            $('.total-row-count').each(function () {

                var GroupId = $(this).find('input[name="Grupo1"]').val();
                var SubGroupId = $(this).find('input[name="Grupo2"]').val();
                
                var countText = $(this).find('.tdTotalCount').text().trim()

                var groupId = $(this).find('input[name="GroupId"]').val();
                var subGroupId = $(this).find('input[name="SubGroupId"]').val();

                var CountText = parseFloat(countText.replace(/[^\d.-]/g, ''));



                
                if (!isNaN(CountText) ) {
                    var rowData = {
                        InventoryId: parseInt(dataValues.Inventory),
                        GroupId: GroupId,
                        SubGroupId: SubGroupId,
                        Count: CountText,
                        //ArqueoId: ArqueoId,
                        MissingMoney:0,
                        SpareMoney:0,
                        TotalDifference:0
                    };
                    dataToSend.push(rowData);
                }
            });
        }
        else {
            $('.total-row-sobrantefaltante').each(function () {

                //var GroupId = $(this).find('input[name="Grupo1"]').val();
                //var SubGroupId = $(this).find('input[name="Grupo2"]').val();

                var GroupId = $(this).find('input[name="Grupo1"]').val() || '';
                var SubGroupId = $(this).find('input[name="Grupo2"]').val() || '';
                GroupId = GroupId == '' ? null : GroupId;
                SubGroupId = SubGroupId == '' ? null : SubGroupId;

                // Obtener los valores de missingMoney, spareMoney y totalDifference
                var missingMoneyText = $(this).find('.tdFaltantes').text().trim();
                var spareMoneyText = $(this).find('.td_sobrantes').text().trim();
                var totalDifferenceText = $(this).next('.total-row-total-pago').find('.tdTotal').text().trim();

                // Convertir los valores a números, eliminando caracteres no numéricos
                var missingMoney = parseFloat(missingMoneyText.replace(/[^\d.-]/g, ''));
                var spareMoney = parseFloat(spareMoneyText.replace(/[^\d.-]/g, ''));
                var totalDifference = parseFloat(totalDifferenceText.replace(/[^\d.-]/g, ''));

                // Verificar si alguno de los valores es NaN y agregarlos al array dataToSend
                if (!isNaN(missingMoney) && !isNaN(spareMoney) && !isNaN(totalDifference)) {
                    var rowData = {
                        InventoryId: parseInt(dataValues.Inventory),
                        MissingMoney: missingMoney,
                        SpareMoney: spareMoney,
                        TotalDifference: totalDifference,
                        GroupId: GroupId,
                        SubGroupId: SubGroupId,
                        ArqueoId: ArqueoId,
                        Count: null,
                    };
                    dataToSend.push(rowData);
                }
            });
        }
       


        console.log(dataToSend);

        showLoading(labels.processing);
        $.ajax({
            url: urls.SaveResults,
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(dataToSend),
            success: function (response) {
                // Manejar la respuesta del servidor
                if (response.success) {

                    if (Type === '4') {
                      
                            window.location = urls.Index;
                      
                    }
                    if (Type === '5') {
                       
                            window.location = urls.IndexB;
                       
                    }


                    //window.location = urls.Index;
                } else {
                    alert(response.message); // Mostrar un mensaje de error
                }
            },
            error: function (xhr, textStatus, errorThrown) {
                console.log('Error al enviar datos: ' + errorThrown);
            }
        });
    }



    
    





   
    function callArqueo() {
        var whs = dataValues.WarehouseId;
        var warehouseIdValue = parseInt(whs);
        var request = $.ajax({
            url: urls.ValLimitEfect2,
            method: 'POST',
            data: {
                Id: warehouseIdValue
            },
            cache: false
        });

        request.done(function (data) {

            Swal.fire({
                title: "Captura de Arqueo",
                confirmButtonText: "Capturar",
                html: "Se debe generar un Arqueo",
                allowOutsideClick: false
            }).then((result) => {
                if (result.isConfirmed) {
                    $('#ModalArqueo').appendTo('body').modal('show');
                    $("#btnPosponer").hide();
                    $('#Withdrawal').val(data.P);
                    $("#divArqItem").html('');
                    var input = '';
                    var TotalSystem = 0;
                    $.each(data.AI, function (index, value) {

                        if (value.ExchangeRate == 1) {
                            input = '<tr><td >' + value.RetailPaymentMethod + '</td>' +
                                '<td><input class="form-control  text-right " id="' + value.RetailPaymentMethodId + '" name="' + value.RetailPaymentMethodId + '" data-totals ="' + value.TotalSystem + '"  data-id ="' + value.RetailPaymentMethodId + '" data-rate ="' + value.ExchangeRate + '" onChange = "updateValueArq(this)"></td>' +
                                '<td class="text-right "><label  >$' + value.TotalSystem + '</label></td>' +
                                '</tr >';
                            TotalSystem += parseFloat(value.TotalSystem);
                        } else {
                            input = '<tr><td >' + value.RetailPaymentMethod + ' <label  class="text-right">TC: $' + value.ExchangeRate + ' </label> </td>' +
                                '<td> <div class="row" >' +
                                '<div class="col-6"><input class="form-control integer  text-right " id="' + value.RetailPaymentMethodId + '" name="' + value.RetailPaymentMethodId + '"   data-totals ="' + value.TotalSystem + '"  data-id ="' + value.RetailPaymentMethodId + '" data-rate ="' + value.ExchangeRate + '" onChange = "updateValueArq(this)"></div>' +
                                '<div class="col-6 text-right"><label id="Total' + value.RetailPaymentMethodId + '"></label></div>' +
                                ' </div ></td > ' +
                                '<td class="text-right "><label  > $' + value.TotalSystem + '</label></td>' +
                                '</tr >';
                            TotalSystem += parseFloat(value.TotalSystem);
                        }

                        $("#divArqItem").append(input);

                        integer();
                    });

                    $('#ArqTotalSystem').text("$" + TotalSystem.toFixed(2));
                }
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


   
    function SaveArqueo() {
        var AI = [];
        var divArqItem = $("#divArqItem");
        var inputs = divArqItem.find("input");

        var whs = dataValues.WarehouseId;
        var warehouseIdValue = parseInt(whs);
        inputs.each(function () {
            if ($(this).data("id") != "" && $(this).data("id") != undefined) {
                AI.push({
                    RetailPaymentMethodId: $(this).data("id"),
                    Total: this.value,
                    TotalSystem: $(this).data("totals"),
                    ExchangeRate: $(this).data("rate"),
                })
            }
        });

        var request = $.ajax({
            url: urls.SaveArqueo
            , method: 'POST'
            , data: {
                WHS_WarehouseId_FK: warehouseIdValue,
                Withdrawal: $('#Withdrawal').val(),
                ArqueoItemVM: AI,
                IsAudit: true
            }
            , cache: false
        });

        request.done(function (data) {
            if (data > 0) {
                Swal.fire("Guardado!", "", "success");
                $('#ModalArqueo').appendTo('body').modal('hide');
               

                saveCloseCout(data)
                window.open(urls.TicketPDF + "/" + data, '_blank');
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: "Ocurrio un error inesperado"
                });
                $('#ModalArqueo').appendTo('body').modal('hide');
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



});

function updateValueArq(e) {

    if (parseFloat($(e).data("rate")) != 1) {
        var resultItem = parseFloat($(e).val()) * parseFloat($(e).data("rate"));
        $("#Total" + $(e).data("id")).text("$" + resultItem.toFixed(2));
    }

    var result = 0
    var divArqItem = $("#divArqItem");
    var inputs = divArqItem.find("input");
    inputs.each(function () {
        if ($(this).val() != "") {
            var add = parseFloat($(this).val()) * parseFloat($(this).data("rate"));
            result = result + add;
        }
    });
    $("#ArqTotal").val(result.toFixed(2));
}


function cleanQuantity() {
    $('#Quantity').val('');
}

function cleanLotItemFolio() {
    $('#LotItemFolio').val('');
    $("#Serie").val('');

    $('#Lot').val('');
    $('#Serie').prop("readonly", false);

    $('#Quantity').val('');
    $('#Quantity').prop("readonly", true);
    $("#Article").val('');
}


//Save
function saveEnter(e) {
    if (e.which === 13)
        save();
}

function save() {
    var model = {
        Inventory: dataValues.Inventory
        , Count: 1
        , Shelf: $('#Shelf').val()
        , LotItemFolio: $('#LotItemFolio').val()
        , Quantity: $('#Quantity').val()
        , Serie: $('#Serie').val()

    };

    if (!AddCountValidation(model))
        return;

    $('#btnSave').hide();

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.AddCount
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        switch (data) {
            case 0:
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                break;
            case 2:
                alertModal(labels.error, labels.CountError2, 'fa fa-times-circle');
                break;
            case 3:
                alertModal(labels.error, labels.CountError3, 'fa fa-times-circle');
                break;
            case 4:
                alertModal(labels.error, labels.CountError4, 'fa fa-times-circle');
                break;
            case 5:
                alertModal(labels.error, labels.CountError5, 'fa fa-times-circle');
                break;
            case 6:
                alertModal(labels.error, labels.CountError6, 'fa fa-times-circle');
                break;
            case 7:
                alertModal(labels.error, labels.CountError7, 'fa fa-times-circle');
                break;
        }

        switch (data) {
            case 0:
            case 2:
            case 3:
            case 4:
            case 5:
            case 6:
            case 7:
                hideLoading();
                $('#btnSave').show();
                return;
        }

        cleanLotItemFolio();

        $('#btnSave').show();

        hideLoading();

        setTimeout(function () {
            $('#LotItemFolio').focus();
        }, 300);
        loadingControlDesk()
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        $('#btnSave').show();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function AddCountValidation(model) {
    var isValid = true;

    //Shelf
    if (dataValues.InventoryWithShelf === 'True') {
        if (model.Shelf === null || model.Shelf === '') {
            $('#spanShelf').show();
            isValid = false;
        }
        else
            $('#spanShelf').hide();
    }
    else
        $('#spanShelf').hide();

    //LotItemFolio
    if (model.LotItemFolio === null || model.LotItemFolio === '') {
        $('#spanLotItemFolio').show();
        isValid = false;
    }
    else
        $('#spanLotItemFolio').hide();

    //Quantity
    if (model.Quantity === null || model.Quantity === '') {
        $('#spanLotItemFolio').show();
        isValid = false;
    }
    //else if (model.Quantity === '0') {
    //    $('#spanQuantityGreaterThan').show();
    //    isValid = false;
    //}
    else {
        $('#spanLotItemFolio').hide();
        $('#spanQuantityGreaterThan').hide();
    }

    return isValid;
}


//Close Modal
function openCloseModal() {

    console.log("aaaaaaaaaaa")
    $('#closeCountModalAudit').appendTo("body").modal("show");

}

function close() {
    $('#btnCloseInventoryModalAudit').hide();
    $('#btnSave').hide();


    var Type = dataValues.TypeInventory;

    showLoading(labels.processing);

    var model = {
        Inventory: dataValues.Inventory
        , Count: dataValues.Count
    };

    var request = $.ajax({
        url: urls.CloseCount
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $('#btnCloseInventoryModal').show();
            $('#btnSave').show();
            hideLoading();
            return;
        }

        if (data === 2) {
            alertModal(labels.error, 'El conteo:  ya fue cerrado', 'fa fa-times-circle');
            hideLoading();
        }

        if (Type === '4') {
           
                window.location = urls.Index;
          
        }
        if (Type === '5') {
           
                window.location = urls.IndexB;
           
        }

        //setTimeout(function () {
        //    window.location = urls.Index;
        //}, 2000);
    });

    request.fail(function (jqXHR, textStatus) {
        $('#btnCloseInventoryModalAudit').show();
        $('#btnSave').show();
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}





function loadingControlDesk() {
    $('#divTableAudit').html('');

    var ShowDetail = $('input[name="ShowDetail"]:checked').val();

    var model = {
        Inventory: dataValues.Inventory
        , ShowDetail: ShowDetail// === 'True' ? 1 : 0
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetControlDesk
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#divTableAudit').html(data);
        $(".bootstrapTable").bootstrapTable();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}



function all() {
    var differences = [];

    $(".total-row").each(function () {
        var row = $(this);
        var missingMoney = parseFloat(row.find(".text-right.missing-money").text().trim().replace(/[^0-9.-]+/g, "")); 
        var spareMoney = parseFloat(row.find(".text-right.spare-money").text().trim().replace(/[^0-9.-]+/g, ""));
        var differenceToPay = parseFloat(row.next().find(".text-right").text().trim().replace(/[^0-9.-]+/g, ""));

        if (!isNaN(missingMoney) || !isNaN(spareMoney) || !isNaN(differenceToPay)) { 
            differences.push({
                MissingMoney: missingMoney,
                SpareMoney: spareMoney,
                DifferenceToPay: differenceToPay
            });
        }
    });

    console.log(differences);
}


function OpenModalConfirmDelete(Id) {
    $('#IdDeleteImage').val(Id);
    $('#modalQuestionDeleteIMG').appendTo('body').modal('show');

}



function ImageDelete() {

    var Id = $('#IdDeleteImage').val();

    if (Id == null || Id == "")
        return;
    $('#modalQuestionDeleteIMG').appendTo('body').modal('hide');




    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.DeleteImage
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
}


//$(document).ready(function () {
//    $('#btnExportToCsv').click(function () {
//        var csvData = [];
//        var rows = $('#dtControlS tr:visible');

//        function escapeCellValue(value, isHeader) {
//            if (value.includes(',') || value.includes('"')) {
//                return '"' + value.replace(/"/g, '""') + '"';
//            }

//            if (isHeader || (!isNaN(value) && value.indexOf('.') !== -1)) {
//                return '"' + value + '"';
//            }
//            return value;
//        }

//        var headers = [];
//        $(rows[0]).find('th').each(function () {
//            headers.push(escapeCellValue($(this).text().trim(), true));
//        });
//        csvData.push(headers.join(','));

//        rows.each(function () {
//            var row = [];
//            $(this).find('td').each(function () {
//                row.push(escapeCellValue($(this).text().trim()));
//            });
//            csvData.push(row.join(','));
//        });

//        var csvContent = csvData.join('\n');
//        var fileName = $('#fileName').val().trim() || 'default_file_name';

//        $('#csvData').val(csvContent);
//        $('#exportForm').submit();
//    });
//});


$(document).ready(function () {
    $('#btnExportToCsv').click(function () {
        var data = [];
        var rows = $('#dtControlS tr:visible');

        rows.each(function () {
            var row = [];
            $(this).find('th, td').each(function (index) {
                var cellText = $(this).text().trim().replace(/"/g, '""');

                // Forzar como texto en Excel
                if (index === 7) {
                    cellText = `="${cellText}"`;
                }

                row.push(cellText);
            });
            data.push(row);
        });

        var fileName = $('#fileName').val().trim() || 'default_file_name';

        // Aplicar ancho personalizado a las celdas
        var htmlContent = `
            <html>
            <head><meta charset="UTF-8"></head>
            <body>
            <table border="1" cellpadding="5" cellspacing="0">
                <colgroup>
                    <col style="width:300px; mso-width-source:userset; mso-width-alt:5000;">
                    <col style="width:300px; mso-width-source:userset; mso-width-alt:5000;">
                    <col style="width:400px; mso-width-source:userset; mso-width-alt:7000;">
                    <col style="width:500px; mso-width-source:userset; mso-width-alt:9000;">
                </colgroup>
                ${data.map(row => `<tr>${row.map(cell => `<td style="mso-width-source:userset; mso-width-alt:5000;">${cell}</td>`).join('')}</tr>`).join('')}
            </table>
            </body>
            </html>`;

        var blob = new Blob([htmlContent], { type: 'application/vnd.ms-excel;charset=utf-8;' });
        var link = document.createElement('a');
        link.href = window.URL.createObjectURL(blob);
        link.download = fileName + ".xls";
        link.click();
    });
});













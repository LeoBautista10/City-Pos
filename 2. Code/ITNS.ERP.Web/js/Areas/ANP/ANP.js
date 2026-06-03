'use strict';




$(start);
function start() {
    $('#btnSave').click(save);
    $('#SampleId').change(DataSample);
    DataSample();
    console.log(containsMachine);
    if (containsMachine)
        Machines();

 


    if (dataValues.Action === "Create") {
        $('#navGral').tab('show');
    }

    if (dataValues.Action === "Planning") {
        $('#navPlanning').tab('show');
        $('.infoReadOnly :input').prop("disabled", true);
        $('#Planning').removeClass('infoReadOnly');
        $('#Planning :input').prop("disabled", false);
    }



    if (dataValues.Action === "Quality") {
        $('#navQuality').tab('show');
        $('.infoReadOnly :input').prop("disabled", true);
        $('#Quality').removeClass('infoReadOnly');
        $('#Quality :input').prop("disabled", false);

    }
    if (dataValues.Action === "Engineering") {
        $('#navEngineering').tab('show');
        $('.infoReadOnly :input').prop("disabled", true);
        $('#Engineering').removeClass('infoReadOnly');
        $('#Engineering :input').prop("disabled", false);

    }
    if (dataValues.Action === "Production") {
        $('#navProduction').tab('show');
        $('.infoReadOnly :input').prop("disabled", true);
        $('#Production').removeClass('infoReadOnly');
        $('#Production :input').prop("disabled", false);

    }
    if (dataValues.Action === "Process") {
        $('#navProcess').tab('show');
        $('.infoReadOnly :input').prop("disabled", true);
        $('#Process').removeClass('infoReadOnly');
        $('#Process :input').prop("disabled", false);
        MachinesProcess()

    }
    if (dataValues.Action === "Detail") {
        $('.infoReadOnly :input').prop("disabled", true);

    }




}



function save() {
    showLoading(labels.processing);
    $(".infoReadOnly :input").prop("disabled", false);
    $('#btnSave').hide();
    $('#ANPForm').submit();
}
function DataSample() {
    let SampleId = $(this).val();
    SampleId = $('#SampleId').val();
    

    console.log(SampleId);

    if (SampleId === "" || SampleId === null || SampleId === undefined)
        return;
    cleanCreate();
    var request = $.ajax({
        url: urls.GetInfoSC,
        method: 'POST',
        data: { SampleId: SampleId },
        cache: false
    });

  

    request.done(function (data) {
        if (data == 0) {
            hideLoading();
            return;
        } else {
            $('#PartNumber').val(data.Header.PartCustomer);
            $('#CustomerId').val(data.Header.CustumerId).change();
            $('#CustomerIdval').val(data.Header.CustumerId).change();





         




            ////////////////////////////////////////////////////////////////////////////////////
            //hideLoading();

            // SE AGREGAN LOS MATERIALES DE LA MUESTRA

            var table = document.getElementById("dtMaterial_ANP");
            

            var rowCount = table.rows.length;
            

            // Eliminar las filas una por una (comenzando desde el final hacia atrás)
            for (var i = rowCount - 1; i > 0; i--) {
                table.deleteRow(i);
            }
          

            var requestMaterials = $.ajax({
                url: urls.GetInfoSample,
                method: 'POST',
                data: { SampleId: SampleId },
                cache: false
            });

            requestMaterials.done(function (data) {
                if (data === 0) {

                    return;
                }
                else {
                    $('#foliorelase').val(data.Header.FolioRelease).change();
                    var folioTooling = data.Tooling.FolioTooling == null ? 'NA' : data.Tooling.FolioTooling;
                    $('#folioTooling').val(folioTooling).change();
                    for (var i = 0; i < data.Material.length; i++) {
                        var row = table.insertRow(i + 1); // Insertar una nueva fila en la tabla

                        var cell1 = row.insertCell(0);
                        var cell2 = row.insertCell(1);
                        var cell3 = row.insertCell(2);
                        var cell4 = row.insertCell(3);

                        // Hidden input for MaterialId
                        var hiddenInputId = document.createElement('input');
                        hiddenInputId.type = 'hidden';
                        hiddenInputId.name = 'LstMaterials[' + i + '].MaterialId'; // Nombre para el campo MaterialId
                        hiddenInputId.value = data.Material[i].MaterialId;
                        cell1.appendChild(hiddenInputId);

                        // Muestra el texto en las celdas
                        cell2.textContent = data.Material[i].Code;
                        cell3.textContent = data.Material[i].MaterialName;

                        // Hidden input para Code
                        var hiddenInputCode = document.createElement('input');
                        hiddenInputCode.type = 'hidden';
                        hiddenInputCode.name = 'LstMaterials[' + i + '].Code'; // Nombre para el campo Code
                        hiddenInputCode.value = data.Material[i].Code;
                        cell2.appendChild(hiddenInputCode);

                        // Hidden input para Name
                        var hiddenInputName = document.createElement('input');
                        hiddenInputName.type = 'hidden';
                        hiddenInputName.name = 'LstMaterials[' + i + '].Name'; // Nombre para el campo Name
                        hiddenInputName.value = data.Material[i].MaterialName;
                        cell3.appendChild(hiddenInputName);

                        
                        var consumedAmountCell = document.createElement('div');
                        consumedAmountCell.style.textAlign = 'right';
                        consumedAmountCell.textContent = data.Material[i].ConsumedAmount;
                        cell4.appendChild(consumedAmountCell);

                        var hiddenInputAmount = document.createElement('input');
                        hiddenInputAmount.type = 'hidden';
                        hiddenInputAmount.name = 'LstMaterials[' + i + '].Amoount'; 
                        hiddenInputAmount.value = data.Material[i].ConsumedAmount;
                        cell4.appendChild(hiddenInputAmount);
                    }


                
                }
            });
        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal("error", "error", 'fa fa-times-circle');
    });
}

function cleanCreate() {
    $('#PartNumber').val(null);
    $('#CustomerId').val(null);
    $('#CustomerIdval').val(null);
}


function Machines() {
    let SampleId = $(this).val();
    SampleId = $('#SampleId').val();


    console.log(SampleId);

    if (SampleId === "" || SampleId === null || SampleId === undefined)
        return;
    cleanCreate();
    var request = $.ajax({
        url: urls.GetInfoSC,
        method: 'POST',
        data: { SampleId: SampleId },
        cache: false
    });


    request.done(function (data) {
        if (data == 0) {
            hideLoading();
            return;
        } else {
            var table = document.getElementById("dtMachine_ANP");
            var rowCount = table.rows.length;

            // Eliminar las filas una por una (comenzando desde el final hacia atrás)
            for (var i = rowCount - 1; i > 0; i--) {
                table.deleteRow(i);
            }

            for (var i = 0; i < data.RQ_Process.ProcessItem.length; i++) {
                var row = table.insertRow(i + 1); // Insertar una nueva fila en la tabla

                // Crear el select con las opciones MachineId y OptionalMachineId
                var selectElement = document.createElement('select');
                selectElement.name = 'LstMaterials[' + i + '].SelectedMachine'; // Nombre para el campo de la máquina seleccionada
                selectElement.style.width = '400px'; // Establecer el ancho del select


                 //Agregar opciones al select (MachineId y OptionalMachineId)
                var option1 = data.RQ_Process.ProcessItem[i].MachineId;
                var option2 = data.RQ_Process.ProcessItem[i].OptionalMachineId;

                var defaultOption = document.createElement('option');
                defaultOption.value = '0';
                defaultOption.textContent = 'SELECT'; // Establecer el texto a 'SELECT'
                selectElement.appendChild(defaultOption);

                var option1Element = document.createElement('option');
                option1Element.value = option1;
                option1Element.textContent = data.RQ_Process.ProcessItem[i].Machine; // Establecer el texto a 'PROCESS'
                selectElement.appendChild(option1Element);

                var option2Element = document.createElement('option');
                option2Element.value = option2;
                option2Element.textContent = data.RQ_Process.ProcessItem[i].OptionalMachine; // Establecer el texto a 'PROCESS'
                selectElement.appendChild(option2Element);
               

                // Insertar el select en la celda
                var cell1 = row.insertCell(0);
                cell1.style.width = '400px'; // Establecer el ancho de la celda
                cell1.appendChild(selectElement);

                // Agregar el input oculto con el ProcessId
                //var hiddenInputId = document.createElement('input');
                //hiddenInputId.type = 'hidden';
                //hiddenInputId.name = 'LstMachines[' + i + '].ANP_PlanningId'; // Nombre para el campo ProcessId
                //hiddenInputId.value = data.RQ_Process.ProcessItem[i].Process;
                //cell1.appendChild(hiddenInputId);
             


                var cell2 = row.insertCell(1);
                cell2.textContent = ''; // Agregar contenido inicial si es necesario

                var cell3 = row.insertCell(1);
                cell3.textContent = ''; // Agregar contenido inicial si es necesario

                var global = 0;

                // Definir el evento onchange
                selectElement.onchange = function (item) {
                    return function () {
                        var currentRow = this.parentElement.parentElement;
                        var cell2 = currentRow.cells[1];
                        var cell3 = currentRow.cells[2];

                        var selectedOption = parseInt(this.options[this.selectedIndex].value, 10);
                        var optiona = data.RQ_Process.ProcessItem[item].MachineId;
                        var optionb = data.RQ_Process.ProcessItem[item].OptionalMachineId;
                        var order = "";
                        var loc = "";
                        if (selectedOption === optiona) {
                            global = data.RQ_Process.ProcessItem[item].MachineId;
                            loc = data.RQ_Process.ProcessItem[item].Location;
                            order = data.RQ_Process.ProcessItem[item].Order;
                        } else if (selectedOption === optionb) {
                            global = data.RQ_Process.ProcessItem[item].OptionalMachineId;
                            loc = data.RQ_Process.ProcessItem[item].LocationOptional;
                            order = data.RQ_Process.ProcessItem[item].Order;
                        }

                        cell2.textContent = loc;
                        cell3.textContent = order;

                        // Eliminar cualquier input existente
                        var existingInput = cell2.querySelector('input[type=hidden]');
                        if (existingInput) {
                            cell2.removeChild(existingInput);
                        }

                        // Crear y agregar el nuevo input con el valor actualizado de global
                        var hiddenInputId = document.createElement('input');
                        hiddenInputId.type = 'hidden';
                        hiddenInputId.name = 'Planning.LstMachines[' + item + '].MachineId';
                        hiddenInputId.value = global;
                        cell1.appendChild(hiddenInputId);


                        // Crear y agregar el nuevo input con el valor actualizado de global
                        var hiddenInputId = document.createElement('input');
                        hiddenInputId.type = 'hidden';
                        hiddenInputId.name = 'Planning.LstMachines[' + item + '].Location';
                        hiddenInputId.value = loc;
                        cell2.appendChild(hiddenInputId);

                        var hiddenInputId = document.createElement('input');
                        hiddenInputId.type = 'hidden';
                        hiddenInputId.name = 'Planning.LstMachines[' + item + '].Order';
                        hiddenInputId.value = data.RQ_Process.ProcessItem[item].Order;
                        cell3.appendChild(hiddenInputId);
                    };
                }(i);

            }

            var tableProcess = document.getElementById("dtMachine_Process");
            var rowCountProcess = tableProcess.rows.length;

            for (var i = rowCountProcess - 1; i > 0; i--) {
                tableProcess.deleteRow(i);
            }
            for (var i = 0; i < data.Process.length; i++) {
                var row = tableProcess.insertRow(i + 1); // Insertar una nueva fila en la tabla

                var cell1 = row.insertCell(0);
                var cell2 = row.insertCell(1);
                var cell3 = row.insertCell(2);
                var cell4 = row.insertCell(3);
                var cell5 = row.insertCell(4);

                // Hidden input for MaterialId
                var hiddenInputId = document.createElement('input');
                hiddenInputId.type = 'hidden';
                hiddenInputId.name = 'Process.LstMaterials[' + i + '].MaterialId'; // Nombre para el campo MaterialId
                hiddenInputId.value = data.Process[i].MaterialId;
                cell1.appendChild(hiddenInputId);

                // Muestra el texto en las celdas
                cell2.textContent = data.Process[i].Machine;
                cell3.textContent = data.Process[i].MaterialName;

                // Hidden input para Code
                var hiddenInputCode = document.createElement('input');
                hiddenInputCode.type = 'hidden';
                hiddenInputCode.name = 'Process.LstMaterials[' + i + '].Name'; // Nombre para el campo Code
                hiddenInputCode.value = data.Process[i].Machine;
                cell2.appendChild(hiddenInputCode);

                // Hidden input para Name
                var hiddenInputName = document.createElement('input');
                hiddenInputName.type = 'hidden';
                hiddenInputName.name = 'Process.LstMaterials[' + i + '].Location'; // Nombre para el campo Name
                hiddenInputName.value = data.Process[i].MaterialName;
                cell3.appendChild(hiddenInputName);


                var consumedAmountCell = document.createElement('div');
                consumedAmountCell.style.textAlign = 'right';
                consumedAmountCell.textContent = data.Process[i].ConsumedAmount;
                cell4.appendChild(consumedAmountCell);

                var hiddenInputAmount = document.createElement('input');
                hiddenInputAmount.type = 'hidden';
                hiddenInputAmount.name = 'Process.LstMaterials[' + i + '].Order';
                hiddenInputAmount.value = data.Process[i].Order;
                cell4.appendChild(hiddenInputAmount);

                // Hidden input para Name
                var hiddenInputName = document.createElement('input');
                hiddenInputName.type = 'hidden';
                hiddenInputName.name = 'Process.LstMaterials[' + i + '].Location'; // Nombre para el campo Name
                hiddenInputName.value = data.Process[i].TimeConsumed;
                cell5.appendChild(hiddenInputName);
            }


        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal("error", "error", 'fa fa-times-circle');
    });

}




////////////////////

function MachinesProcess() {
    let SampleId = $(this).val();
    SampleId = $('#SampleId').val();


    console.log(SampleId);

    if (SampleId === "" || SampleId === null || SampleId === undefined)
        return;
    cleanCreate();
    var request = $.ajax({
        url: urls.GetInfoSample,
        method: 'POST',
        data: { SampleId: SampleId },
        cache: false
    });


    request.done(function (data) {
        if (data == 0) {
            hideLoading();
            return;
        } else {
            var table = document.getElementById("dtMachine_ANP");
            var rowCount = table.rows.length;

           
            var tableProcess = document.getElementById("dtMachine_Process");
            var rowCountProcess = tableProcess.rows.length;

            for (var i = rowCountProcess - 1; i > 0; i--) {
                tableProcess.deleteRow(i);
            }
            for (var i = 0; i < data.Process.length; i++) {
                var row = tableProcess.insertRow(i + 1); // Insertar una nueva fila en la tabla

                var cell1 = row.insertCell(0);
                var cell2 = row.insertCell(1);
                var cell3 = row.insertCell(2);
                var cell4 = row.insertCell(3);
                var cell5 = row.insertCell(4);

                // Hidden input for MaterialId
                var hiddenInputId = document.createElement('input');
                hiddenInputId.type = 'hidden';
                hiddenInputId.name = 'Process.LstMachines[' + i + '].MachineId'; // Nombre para el campo MaterialId
                hiddenInputId.value = data.Process[i].MachineId;
                cell1.appendChild(hiddenInputId);

                // Muestra el texto en las celdas
                cell2.textContent = data.Process[i].Machine;
                cell3.textContent = data.Process[i].Location;
                cell4.textContent = data.Process[i].Order;
                cell5.textContent = data.Process[i].TimeConsumed;

                // Hidden input para Code
                var hiddenInputCode = document.createElement('input');
                hiddenInputCode.type = 'hidden';
                hiddenInputCode.name = 'Process.LstMachines[' + i + '].Name'; // Nombre para el campo Code
                hiddenInputCode.value = data.Process[i].Machine;
                cell2.appendChild(hiddenInputCode);

                // Hidden input para Name
                var hiddenInputName = document.createElement('input');
                hiddenInputName.type = 'hidden';
                hiddenInputName.name = 'Process.LstMachines[' + i + '].Location'; // Nombre para el campo Name
                hiddenInputName.value = data.Process[i].Location;
                cell3.appendChild(hiddenInputName);


                var consumedAmountCell = document.createElement('div');
                consumedAmountCell.style.textAlign = 'right';
                consumedAmountCell.textContent = data.Process[i].ConsumedAmount;
                cell4.appendChild(consumedAmountCell);

                var hiddenInputAmount = document.createElement('input');
                hiddenInputAmount.type = 'hidden';
                hiddenInputAmount.name = 'Process.LstMachines[' + i + '].Order';
                hiddenInputAmount.value = data.Process[i].Order;
                cell4.appendChild(hiddenInputAmount);

                // Hidden input para Name
                var hiddenInputName = document.createElement('input');
                hiddenInputName.type = 'hidden';
                hiddenInputName.name = 'Process.LstMachines[' + i + '].Hours'; // Nombre para el campo Name
                hiddenInputName.value = data.Process[i].TimeConsumed;
                cell5.appendChild(hiddenInputName);
            }


        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal("error", "error", 'fa fa-times-circle');
    });

}



'use strict';

$(start);

function start() {
    $('#btnSave').click(btnSaveClick);
    $('.numeric').change(changeNumeric);

    if (dataValues.ShowWarningValidation === "True" || dataValues.ShowWarningValidation == 'true') {
        Swal.fire({
            icon: "warning",
            title: labels.ThereOneOrMoreErrorsMarckPleaseCheck,
            timer: 4000,
            allowOutsideClick: false,
        });
    }

    switch (dataValues.Action) {
        case 'Create':
            //$('.parachuteBoxQty').onkeyup(caseChange);
            $('.ToReceiveCases').change(toReceiveCasesChange);
            $('#btnBasic').click(saveDraft);

            //var dtItems = $('#dtArticles>tbody');
            //if (dtItems.length > 0) {
            //    $.each(dtItems, function (i, val) {

            //        dtItems.find()
            //        CurrentTrWorking.find('input.ToReceiveCases').prop('disabled', false);
            //        CurrentTrWorking.find('input.ToReceive').prop('disabled', false);
            //    });
            //}

            break;
        case 'Detail':
            $('.infoReadOnly :input').prop("disabled", true);
            $('.Inspection').prop('disabled', false);
            $('#File').prop('disabled', false);
            $('.showTbCodesScaning').prop('disabled', false);
            break;
        case 'EditPallet':
            $('.infoReadOnly :input').prop("disabled", true);
            $('.LotQuantity').prop('disabled', false);
            break;
    }
}

function changeUnitCost() {
    var $tr = $(this).parent().parent().parent();
    var Quantity = $tr.find('input[data-Quantity]').val();
    var Subtotal = parseFloat($(this).val()) * parseFloat(Quantity);


    var $subtotal = $tr.find('input[data-subtotal]').val(Subtotal.toFixed(6));

    calTotal();
}

function calTotal() {
    var subtotals = $('#dtArticles input[data-subtotal]');
    var total = 0;
    $.each(subtotals, function (key, value) {
        var item = $(value).val();
        if (item !== null && item !== '')
            total += parseFloat(item);

        $('#Total').val(total.toFixed(4));
    });
}

function saveDraft() {
    $('#SaveAsDraft').val(true);
    save();
}
function btnSaveClick() {
    $('#SaveAsDraft').val(false);
    save();
}
function save() {
    let valid = ValidateCases();
    if (valid === false)
        return;
   
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#btnBasic').hide();
    $('.infoReadOnly :input').prop("disabled", false);
    $('#ReceptionForm').submit();
}

function changeNumeric() {
    var val = parseFloat($(this).val()).toFixed(2);
    $(this).val(val);
}

//--------------archivo inspecion

function SelecctFile(index, id) {
    var file = $('#' + id)[0].files[0]
    if (file) {
        $("#FileName" + index).val(file.name);
    }
};
//-------------Archivo
$('#File').change(function () {
    var file = $('#File')[0].files[0]
    if (file) {
        $("#FileName").val(file.name);
    }
});

//--------------archivo calidad

function SelecctFileQA(index, id) {
    var file = $('#' + id)[0].files[0]
    if (file) {
        $("#FileNames" + index).val(file.name);
    }
};
//-------------Archivo
$('#FileQuality').change(function () {
    var file = $('#FileQuality')[0].files[0]
    if (file) {
        $("#FileNames").val(file.name);
    }
});


//--------------archivo ORIGEN

function SelecctFileOR(index, id) {
    var file = $('#' + id)[0].files[0]
    if (file) {
        $("#FileNameOri" + index).val(file.name);
    }
};
//-------------Archivo
$('#FileOrigin').change(function () {
    var file = $('#FileOrigin')[0].files[0]
    if (file) {
        $("#FileNameOri").val(file.name);
    }
});

function UploadFile(ReceptionId, Type) {
    $("#FileName").val(null);
    $('#MReceptionItemId').val(ReceptionId)
    $('#Type').val(Type)
    var titleElement = document.getElementById("Title");

    // Usar un switch para establecer el texto en función de Type
    switch (Type) {
        case 0:
            titleElement.textContent = labels.Inspection;
            break;
        case 1:
            titleElement.textContent = labels.Quality;
            break;
        case 2:
            titleElement.textContent = labels.Origin;
            break;
        default:
            titleElement.textContent = "Valor";
            break;
    }




    $('#modalUploadFile').appendTo('body').modal('show');
}

$('#btnSaveFile').click(function () {
    var file = $('#File')[0].files[0];
    if (file) {
        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file);
        formdata.append("ReceptionId", $('#MReceptionItemId').val());
        formdata.append("Type", $('#Type').val());

        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.UploadFile);
        xhr.send(formdata);
        xhr.responseType = "json";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4 && xhr.status == 200) {
                if (xhr.response) {
                    alertModal(labels.information, labels.successfullyProcessed, "fa fa-check-circle");
                    $('#modalUploadFile').appendTo('body').modal('hide');
                    location.reload();
                    hideLoading();
                }
                else {
                    alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
                    $('#modalUploadFile').appendTo('body').modal('hide');
                    hideLoading();
                }

            }
        }
    }
});

function DeleteFile(ReceptionId, Type) {
    //$("#FileName").val(null);
    $('#MReceptionItemIdD').val(ReceptionId)
    $('#TypeD').val(Type)
    var titleElement = document.getElementById("Titles");

    // Usar un switch para establecer el texto en función de Type
    switch (Type) {
        case 0:
            titleElement.textContent = labels.Inspection;
            break;
        case 1:
            titleElement.textContent = labels.ConfirmFileDeletion;
            break;
        case 2:
            titleElement.textContent = labels.ConfirmFileDeletion + " " + labels.Origin;
            break;
        default:
            titleElement.textContent = "Valor";
            break;
    }




    $('#modalDeleteFile').appendTo('body').modal('show');
}

$('#btnDeleteFile').click(function () {
  

    var ReceptionId= $('#MReceptionItemIdD').val();
    var Type= $('#TypeD').val();
    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.DeleteFile,
        method: 'POST',
        data: { ReceptionId: ReceptionId, Type: Type },
        cache: false
    });

    request.done(function (data) {
        if (data) {
            alertModal(labels.information, labels.successfullyProcessed, "fa fa-check-circle");
            $('#modalUploadFile').appendTo('body').modal('hide');
            location.reload();
            hideLoading();
        }
        else {
                alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
                $('#modalUploadFile').appendTo('body').modal('hide');
                hideLoading();
            
       
        }
    });


    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });




});


////CARGA DE EXCEL DE IMEI

function handleFile(event, index) {
    const file = event.target.files[0];
    const reader = new FileReader();

    reader.onload = function (e) {
        const data = new Uint8Array(e.target.result);
        const workbook = XLSX.read(data, { type: 'array' });

        const firstSheetName = workbook.SheetNames[0];
        const worksheet = workbook.Sheets[firstSheetName];

        const jsonSheet = XLSX.utils.sheet_to_json(worksheet, { header: 1 });

        let imei1List = [];
        let imei2List = [];

        for (let i = 1; i < jsonSheet.length; i++) {
            const row = jsonSheet[i];
            const imei1 = row[1]; 
            const imei2 = row[2]; 

            if (imei1) {
                imei1List.push(imei1);
            }
            if (imei2) {
                imei2List.push(imei2);
            }
        }

        //document.getElementById('noSerieTextArea_' + index).value = imei1List.join(', ');
        //document.getElementById('imei2Textaera_' + index).value = imei2List.join(', ');

       
        //document.getElementById('Item[' + index + '].NoSerie').value = imei1List.join(', ');
        //document.getElementById('Item[' + index + '].IMEI2').value = imei2List.join(', ');



        var textAreaId = 'Item_' + index + '__NoSerie';

        var textAreaElement = document.getElementById(textAreaId);
        if (textAreaElement) {
            textAreaElement.value = imei1List.join(',');
        }

        var textArea2Id = 'Item_' + index + '__IMEI2';

        var textAreaElement = document.getElementById(textArea2Id);
        if (textAreaElement) {
            textAreaElement.value = imei2List.join(',');
        }

      
    };

    reader.readAsArrayBuffer(file);
}

$(document).ready(function () {
    var inEnglish = dataValues.InEnglish;

    if (inEnglish) {
        $(document).on("change", ".packing-date", function () {
            var $this = $(this);
            var index = $this.attr("data-index");
            var days = parseInt($this.attr("data-days")) || 0;
            var packingDate = $this.val();

            if (packingDate && days > 0) {
                var date = new Date(packingDate);
                date.setDate(date.getDate() + days);

                var yyyy = date.getFullYear();
                var mm = String(date.getMonth() + 1).padStart(2, '0');
                var dd = String(date.getDate()).padStart(2, '0');

                var expireDate = yyyy + "-" + mm + "-" + dd;

                $(".expire-date[data-index='" + index + "']").val(expireDate).trigger("change");
            }
        });
    }
});


// Inspection
function addFileInputINSP(index) {
    var container = document.getElementById("file-container-insp-" + index);
    var inputCount = container.querySelectorAll("input[type=file]").length;

    var input = document.createElement("input");
    input.type = "file";
    input.name = "Item[" + index + "].File";
    input.id = "Item_" + index + "__File_" + inputCount;
    input.style.display = "none";

    input.onchange = function () { handleFileSelectINSP(index, input); };
    container.appendChild(input);
    input.click();
}

function handleFileSelectINSP(index, input) {
    var previewDiv = document.getElementById("PreviewFilesINSP-" + index);
    Array.from(input.files).forEach(file => {
        var span = document.createElement("span");
        span.className = "badge bg-dark text-white mr-1 d-inline-block";
        span.innerHTML = '<i class="fa fa-paperclip"></i> ' + file.name;
        previewDiv.appendChild(span);
    });
}

// Quality Certificate
function addFileInput(index) {
    var container = document.getElementById("file-container-" + index);
    var inputCount = container.querySelectorAll("input[type=file]").length;

    var input = document.createElement("input");
    input.type = "file";
    input.name = "Item[" + index + "].FileQuality";
    input.id = "Item_" + index + "__FileQuality_" + inputCount;
    input.style.display = "none";

    input.onchange = function () { handleFileSelect(index, input); };
    container.appendChild(input);
    input.click();
}

function handleFileSelect(index, input) {
    var previewDiv = document.getElementById("PreviewFiles-" + index);
    Array.from(input.files).forEach(file => {
        var span = document.createElement("span");
        span.className = "badge bg-dark text-white mr-1 d-inline-block";
        span.innerHTML = '<i class="fa fa-paperclip"></i> ' + file.name;
        previewDiv.appendChild(span);
    });
}


// Certificate of Origin
function addFileInputOR(index) {
    var container = document.getElementById("file-container-or-" + index);
    var inputCount = container.querySelectorAll("input[type=file]").length;

    var input = document.createElement("input");
    input.type = "file";
    input.name = "Item[" + index + "].FileOrigin";
    input.id = "Item_" + index + "__FileOrigin_" + inputCount;
    input.style.display = "none";

    input.onchange = function () { handleFileSelectOR(index, input); };
    container.appendChild(input);
    input.click();
}

function handleFileSelectOR(index, input) {
    var previewDiv = document.getElementById("PreviewFilesOR-" + index);
    Array.from(input.files).forEach(file => {
        var span = document.createElement("span");
        span.className = "badge bg-dark text-white mr-1 d-inline-block";
        span.innerHTML = '<i class="fa fa-paperclip"></i> ' + file.name;
        previewDiv.appendChild(span);
    });
}

function ValidateCases() {
    let HandlesScanning = (dataValues.HandlesScanning === "true" || dataValues.HandlesScanning === 'True');
    let ValidateCases = (dataValues.RequiredBoxes === "true" || dataValues.RequiredBoxes === 'True');
    if (ValidateCases == false)
        return true;

   
        let trs = $('#dtArticles>tbody>tr');
    let valid = true;
        
        $.each(trs, function (index, tr) {
            let tableCodes = $(tr).find('table').first();
            let dtTbodyCodes = $(tableCodes).find('tbody>tr');
            let ToReceive = $(tr).find('input.ToReceive').val();
            let ToReceiveCases = $(tr).find('input.ToReceiveCases').val();

            

            if (dtTbodyCodes.length == 0 && ToReceive !== "") {


                if ($.isNumeric(ToReceiveCases)) {


                    ToReceiveCases = parseInt(ToReceiveCases);
                    if (ToReceiveCases <= 0) {
                        $(tr).find('span.to-receive-cases-validation')
                            .removeClass('field-validation-valid')
                            .addClass('field-validation-error').text(labels.GreaterThan + " 0");
                        $(tr).find('input.ToReceiveCases').addClass('input-validation-error');
                        valid = false;
                    } else {
                        $(tr).find('span.to-receive-cases-validation')
                            .removeClass('field-validation-error')
                            .addClass('field-validation-valid').text();

                        $(tr).find('input.ToReceiveCases').removeClass('input-validation-error');
                    }
                } else {
                    $(tr).find('span.to-receive-cases-validation')
                        .removeClass('field-validation-valid')
                        .addClass('field-validation-error').text(labels.Required);
                    $(tr).find('input.ToReceiveCases').addClass('input-validation-error');
                    valid = false;
                }


            } else {
                $(tr).find('input.ToReceiveCases').removeClass('input-validation-error');
            }
        });

    return valid;
    
}

function toReceiveCasesChange(e) {
    let cases = $(this).val();
    if (cases < 0)
        $(this).val(0);
}

function recalcTotals() {

    let totalReceive = 0;
    let totalCases = 0;

    document
        .querySelectorAll('#dtArticles>tbody>input.ToReceive')
        .forEach(i => {
            const v = parseFloat(i.value);
            if (!isNaN(v)) totalReceive += v;
        });

    document
        .querySelectorAll('#dtArticles>tbody>input.ToReceiveCases')
        .forEach(i => {
            const v = parseInt(i.value);
            if (!isNaN(v)) totalCases += v;
        });

    document.getElementById('totalToReceive').innerText = totalReceive.toFixed(2);
    document.getElementById('totalCases').innerText = totalCases;
}


$(document).on('input change', '.ToReceive, .ToReceiveCases', function () {
    recalcTotals();
});


$(document).ready(function () {
    recalcTotals();
});



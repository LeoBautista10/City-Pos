'use stric';
$(start);


function start() {


    $('.timepicker').timepicker({
        timeFormat: 'HH:mm',
        interval: 30,
        //minTime: '1',
       // maxTime: '11:00pm',
     
        //defaultTime: '11',
        //startTime: '7:00',
        dynamic: false,
        dropdown: true,
        scrollbar: true
    });


    $("#btnSearch").click(search);
    $("#Box").change(calculateCost);
    $("#SaveAcuse").click(SaveAcuse);



    $('#SalesOrderId').select2({
        minimumInputLength: 3,
        ajax: {
            url: urls.GetOVs,
            type: 'POST',
            dataType: 'json',
            data: function (params) {
                var query = {
                    search: params.term,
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
}

function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#SaleLogisticForm").submit();
}

function Acuse(Id, OC, UP) {
    $("#SaleIds").val(Id);
    $('#acuse').appendTo('body').modal('show');
    $('#PurcharseOrder').val(OC);
    $('#UnitCost').val("$" + parseFloat(UP).toFixed(2)); 
}


function AcuseEdit(Id, OC, UP, Folio, Box, Kg, CostAcuse) {
    $("#SaleIds").val(Id);
    $('#acuse').appendTo('body').modal('show');
    $('#PurcharseOrder').val(OC);
    $('#UnitCost').val("$" + parseFloat(UP).toFixed(2));
    $('#Box').val(Box);
    $('#Kg').val(Kg);
    $('#Folio').val(Folio);
    $('#Cost').val(parseFloat(CostAcuse).toFixed(2));
}



function calculateCost() {
   
    var quantity = parseFloat(document.getElementsByName("Box")[0].value) || 0;

    
    var unitCostText = document.getElementById("UnitCost").value.replace(/[$,]/g, '');
    var unitCost = parseFloat(unitCostText) || 0;


    var cost = quantity * unitCost;

 
    document.getElementById("Cost").value = "$" + cost.toFixed(2);
}



function SaveAcuse() {
    console.log("se va a guardar");

  
    var folio = $('#Folio').val();
    var quantity = $('#Box').val();

    if ((folio === null || folio === '') && (quantity === null || quantity === '')) {
        $('#modalErrorMessage').html("Debe ingresar un Folio y una Cantidad válida.");
        $('#modalErrorMessage').show();
        return;
    } else {
        $('#modalErrorMessage').hide();
    }
    showLoading(labels.processing);
    var formData = new FormData();

    formData.append("Id", $("#SaleIds").val());
    formData.append("DateOfReceipt", $('#DateOfReceipt').val());
    formData.append("Folio", $('#Folio').val());
    formData.append("PurcharseOrder", $("#PurcharseOrder").val());
    formData.append("Box", parseFloat($("#Box").val().replace(/[^0-9.-]+/g, '')));
    formData.append("Kg", parseFloat($("#Kg").val().replace(/[^0-9.-]+/g, '')));
    formData.append("UnitCost", parseFloat($("#UnitCost").val().replace(/[^0-9.-]+/g, '')));
    formData.append("Cost", parseFloat($("#Cost").val().replace(/[^0-9.-]+/g, '')));

  
    var fileInput = document.getElementById("Files"); 
    if (fileInput.files.length > 0) {
        formData.append("Files", fileInput.files[0]);
    }

  
    var request = $.ajax({
        url: urls.SaveAcuse,
        method: 'POST',
        data: formData,
        cache: false,
        contentType: false, 
        processData: false  
    });

    request.done(function (data) {
        hideLoading();
        if (data === 0) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.AnUnexpectedError,
                timer: 2000,
            });
            return;
        }
        location.reload();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.FailConnectServer,
            timer: 2000,
        });
    });
}


function GetExcel(Id) {
    if (Id === null)
        return;
    showLoading(labels.processing);
    var downloadUrl = urls.GetExcel + "?Id=" + Id;

    var request = $.ajax({
        url: urls.GetExcel
        , method: 'POST'
        , data: { Id: Id }
        , cache: false
    });


    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        window.location = downloadUrl;
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}


function savePrograming() {

    if (!validateInputs($('#ModalLogistic :input')))
        return;
    

    var model = {
        Id: $("#SaleId").val(),
        ProgramLoadDate: $('#ProgrammedDate').val(),
        TimeStart: $("#TimeStart").val(),
        Carrier: $("#Carrier").val(),
        Driver: $("#Driver").val(),
        Comment: $("#Comments").val(),
        NoCita: $("#NoCita").val(),
        Status_Id: $("#StatusId").val(),
    };
    var request = $.ajax({
        url: urls.SaveLogistic
        , method: 'POST'
        , data: model
        , cache: false
    });
    request.done(function (data) {
        if (data === 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }
        else {
            search();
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


function Programing(Id) {
    $("#SaleId").val(Id);
    $('#ModalLogistic').appendTo('body').modal('show');
    $(".ui-timepicker-container").appendTo('body');
    $("#Driver").val('');
    $("#Carrier").val('');
    $("#Comments").val('');
}

function RePrograming(Id, StatusId, Driver, Carrier, Comment, date, time) {
    $("#SaleId").val(Id);
    $("#StatusId").val(StatusId);
    $('#ModalLogistic').appendTo('body').modal('show');
    $(".ui-timepicker-container").appendTo('body');
    $("#Driver").val(Driver);
    $("#Carrier").val(Carrier);
    $("#Comments").val(Comment);
    $(".timepicker").timepicker('setTime', time);
    $("#ProgrammedDate").datepicker({
        autoclose: true
        , language: Language
        , format: 'yyyy-mm-dd'
    }).datepicker("setDate", date);
}

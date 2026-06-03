"use strict";

$(start);

function start() {
    $('#Date').change(search);
    $('input[name="Suaje"]').change(saveProgramming);
    $('input[name="Dibujo"]').change(saveProgramming);

    configDate();
    search();
}

function configDate() {
    $('.input-group.week').addClass('date');

    $('.input-group.week').datepicker({
        autoclose: true
        , language: Language
        ,format: 'yyyy-mm-dd'
        ,calendarWeeks: true
        ,minViewMode: 0
    });
}

function search() {
    cleanTable();
    var date = $('#Date').val();
    if (date !== '' && date !== null) {
        showLoading(labels.processing);

        var model = {
            Date: date
        };

        getInfoGrid(model);
    }
}

function getInfoGrid(model) {
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.getInfoGrids
        ,method: "POST"
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#dtPlanned').bootstrapTable('load', data.Planned);
        $('#dtScheduled').bootstrapTable('load', data.Scheduled);

        $('#spanPlanned').text(data.title);
        $('#schedulePlanned').text(data.title);

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function cleanTable() {
    $('#dtPlanned').bootstrapTable('removeAll');
    $('#dtScheduled').bootstrapTable('removeAll');

    $('#spanPlanned').text("");
    $('#schedulePlanned').text("");
}
var tempHeadId=0;
function buttonProgramming(value, row, index) {
    if (dataValues.Leyend === 'False') {
        var button = "<button type='button' class='btn btn-outline-success btn-xs' onclick='addProgramming(" + row.HeadId + ")'>";
        button += "<i class='fa fa-plus'></i> ";
        button += labels.Schedule + "</button>";
        return button;
    }
    else {
        tempHeadId = row.HeadId;
        var button = "<button type='button' class='btn btn-outline-success btn-xs' onclick='saveProgramming()'>";
        button += "<i class='fa fa-plus'></i> ";
        button += labels.Schedule + "</button>";
        return button;
    }
  
}

function addProgramming(HeadId) {
    dataValues.HeadId = HeadId;

    $("#modalAddProgramming").appendTo("body").modal("show");
}

function saveProgramming() {
    if (dataValues.Leyend === 'True') {
        dataValues.HeadId = tempHeadId;
    }

    if (dataValues.HeadId === 0)
        return;

    var suaje = $('input[name="Suaje"]:checked').val();
    var dibujo = $('input[name="Dibujo"]:checked').val() ;

    if (dataValues.Leyend === 'True') {
        suaje = true;
        dibujo = true;
    }

    if (suaje !== null && suaje !== undefined && suaje !== '' && dibujo !== null && dibujo !== undefined && dibujo !== '') {
        showLoading(labels.processing);

        var model = {
            Head: dataValues.HeadId,
            Suaje: suaje,
            Drawing: dibujo
        };

        var request = $.ajax({
            url: urls.addProgramming,
            method: "POST",
            cache: false,
            data: model
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $("#modalAddProgramming").modal("hide");
            ///jasbross(dataValues.HeadId,1) ///Nuevo
            search();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function buttonRemoveProgramming(value, row, index) {
    if (row.DailyEntry === null || row.DailyEntry === "") {
        var button = "<button type='button' class='btn btn-outline-danger btn-xs' onclick='removeProgramming(" + row.HeadId + ")'>";
        button += "<i class='fa fa-trash'></i> ";
        button += labels.RemoveProgramming + "</button>";
        return button;
    }
    else
        return '';
}

function removeProgramming(HeadId) {
    showLoading(labels.processing);

    var model = {
        Head: HeadId
    };

    var request = $.ajax({
        url: urls.removeProgramming
        ,method: "POST"
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        alertModal(labels.information, labels.successfullyProcessed, "fa fa-check-circle");
        //jasbross(HeadId, 3) ///Cancelar
        search();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function buttonCloseProgramming(value, row, index) {
    if (row.DailyEntry !== null && row.DailyEntry !== "") {
        if (row.Close === null || row.Close === "") {
            var button = "<a type='button' href='" + urls.Close + "/" + row.HeadId + "' class='btn btn-outline-danger btn-xs' >";
            button += "<i class='fas fa-door-closed'></i> ";
            button += labels.Close + "</a>";
            return button;
        }
        else
            return '';
    }
    else
        return '';
}

function buttons(value, row, index) {
    var html = '<div class="btn-group" role="group">';

    html += "<a href='" + urls.PDF_TIR + "/" + row.HeadId + "' class='btn btn-outline-primary btn-xs' title='" + labels.Planning + "' target='_blank'>";
    html += "<i class='fas fa-clipboard-list'></i>";
    html += "</a>";

    if (row.Close !== true) {
        html += "<button type='button' class='btn btn-outline-warning btn-xs' onclick='FreeQty(\"" + row.HeadId + "\", \"" + row.QtyPize + "\", \"" + row.Produced + "\") ' title='" + labels.Free + "'>";
        html += '<i class="fas fa-retweet"></i>';
        html += "</button>";
    }

    if (row.DailyEntry === null || row.DailyEntry === "") {
        html += "<button type='button' class='btn btn-outline-danger btn-xs' onclick='removeProgramming(" + row.HeadId + ")' title='" + labels.RemoveProgramming + "'>";
        html += "<i class='fa fa-trash'></i>";
        html += "</button>";
    }

    if (row.DWSupply === true) {
        if (row.Close === null || row.Close === "") {
            html += "<a href='" + urls.CreateFromPlanning + "/" + row.HeadId + "' class='btn btn-outline-primary btn-xs' title='" + labels.DocumentWarehouse + "'>";
            html += "<i class='fas fa-cart-plus'></i>";
            html += "</a>";
        }
    }

    if (row.DailyEntry !== null && row.DailyEntry !== "") {
        if (row.Close === null || row.Close === "") {
            html += "<a href='" + urls.Close + "/" + row.HeadId + "' class='btn btn-outline-success btn-xs' title='" + labels.Close + "'>";
            html += "<i class='fas fa-door-closed'></i>";
            html += "</a>";
        }
    }

    html += '</div>';

    return html;
}

$('#modalAddProgramming').on('hidden.bs.modal', function (e) {
    document.getElementById("SuajeSi").checked = false;
    document.getElementById("SuajeNo").checked = false;
    document.getElementById("DibujoSi").checked = false;
    document.getElementById("DibujoNo").checked = false;
    dataValues.HeadId = 0;
});

function numericFormatter(value) {
    return value.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
}


function FreeQty(HeadId, Planning, Produced) {
    dataValues.HeadId = HeadId;
    dataValues.Planning = Planning;
    dataValues.Produced = Produced;

    $('#modalPlanning').val(Planning);
    $('#modalProduced').val(Produced);
    $('#modalNewPlanning').val('');

    cleanSpan();
    $("#btnmodalsave").show();
    $('#modalfreeProgramming').appendTo('body').modal('show');
} 

$("#btnmodalsave").click(function () {
    $("#btnmodalsave").hide();
    var model = {
        Id: dataValues.HeadId
        ,Qty: $("#modalNewPlanning").val()
    };

    cleanSpan();
    if (Validator() === false) {
        $("#btnmodalsave").show();
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.FreeProgramming
        ,method: "POST"
        ,cache: false
        ,data: JSON.stringify(model)
        ,contentType: "application/json; charset=utf-8"
        ,dataType: "json"
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            $("#btnmodalsave").show();
            return;
        }

        if (data === 2) {
            alertModal(labels.error, labels.ScheduleError1, 'fa fa-times-circle');
            hideLoading();
            $("#btnmodalsave").show();
            return;
        }

        if (data === 3) {
            alertModal(labels.error, labels.ScheduleError2, 'fa fa-times-circle');
            hideLoading();
            $("#btnmodalsave").show();
            return;
        }

        $("#modalfreeProgramming").modal("hide");
        //$("#QtyPrograming").val('');
        ///jasbross(dataValues.HeadId, 2) ///Ajuste
        search();

        //hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    }); 
        
});

function cleanSpan() {
    $('#Required').hide();
    $('#ScheduleError1').hide();
    $('#ScheduleError2').hide();
}

function Validator() {
    var valid = true;

    if ($('#modalNewPlanning').val() === null || $('#modalNewPlanning').val() === '') {
        valid = false;
        $('#Required').show();
    }
    else {
        var newValue = parseFloat($('#modalNewPlanning').val());

        if (newValue >= dataValues.Planning) {
            valid = false;
            $('#ScheduleError1').show();
        }

        if (newValue < dataValues.Produced) {
            valid = false;
            $('#ScheduleError2').show();
        }
    }

    return valid;
}


function jasbross(Id, Status) {


    if (Id == null) {
        return;
    }
    var request = $.ajax({
        url: urls.ExecuteJarBoss,
        method: "POST",
        cache: false,
        data: { Id : Id, Status: Status }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
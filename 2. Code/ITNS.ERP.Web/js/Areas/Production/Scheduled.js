"use strict";

$(start);

function start() {
    $('#Date').change(search);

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

    //if (row.DailyEntry === null || row.DailyEntry === "") {
    //    html += "<button type='button' class='btn btn-outline-danger btn-xs' onclick='removeProgramming(" + row.HeadId + ")' title='" + labels.RemoveProgramming + "'>";
    //    html += "<i class='fa fa-trash'></i>";
    //    html += "</button>";
    //}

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
    };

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
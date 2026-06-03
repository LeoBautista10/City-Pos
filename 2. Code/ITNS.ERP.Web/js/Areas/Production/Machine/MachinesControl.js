$(start);

var $table = $("#dtMachineControl").bootstrapTable();

//$("#FormAddH").validate();

function resetForm() {
    $(".form-control").removeClass("error");
    //if ($("#FormAddH").length) {
    //    var validator = $("#FormAddH").validate();
    //    validator.resetForm();
    //}
}

function start() {
    configDatepickers();
    $("#DateFinish").change(getData);
    $("#cmbLocation").change(getData);

    getData();
}

function configDatepickers() {
    var d = new Date();
    d.setDate(d.getDay() + 28);
    var dateSend = d.getFullYear() + "-" + (d.getMonth() + 1) + "-" + d.getDate();
    $("#DateFinish").val(dateSend);
}


function getData() {
    showLoading(labels.processing);
    var model = {
        DateFinish: $("#DateFinish").val()
        , Location: $("#cmbLocation").val()
    }

    var request = $.ajax({
        url: urls.GetWeek
        , method: "POST"
        , cache: false
        , data: JSON.stringify(model)
        , contentType: "application/json; charset=utf-8"
        , dataType: "json"
    });
    request.done(function (data) {
        if (data) {
            $table.bootstrapTable('load', data.machines);
            $.each(data.week, function (index, value) {
                var position = (index + 1);

                $("#w" + position).val(value.year + ' - ' + value.weeknumber);
                $("#w" + position).attr("href", urls.Detail + '?Year=' + value.year + '&Week=' + value.weeknumber);
                $("#w" + position).text(value.year + ' - ' + value.weeknumber);
                $("#w" + position).attr("intime", value.active);

                $("#ww" + position).text(labels.hours);

            });
        }
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

$("#btnmodalsave").click(function () {
     
        showLoading(labels.processing);
        var model = {
            Week: $("#idweek").val()
            , Year: $("#idyear").val()
            , MachineID: $("#idmachine").val()
            , hour: $("#Horasmas").val()
            , Observation: $("#Observation").val()
            , Action: $("#cmbAction").val()
        }

        var request = $.ajax({
            url: urls.AddhourinWeek
            , method: "POST"
            , cache: false
            , data: JSON.stringify(model)
            , contentType: "application/json; charset=utf-8"
            , dataType: "json"
        });

        request.done(function (data) {
            if (data.result) {
                $("#DateFinish").change();
                alertModal(labels.information, data.msj, "fa fa-exclamation-circle");
            }
            else {
                alertModal(labels.information, data.msj, "fa fa-exclamation-circle");
            }
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
        });

        $("#RQModalWH").modal("hide"); 
});

function AddHour(year, week, MachineID) {
    $("#RQModalWH").appendTo("body").modal("show");
    resetForm();
    $("#idyear").val(year);
    $("#idweek").val(week);
    $("#idmachine").val(MachineID);
    loadConcept();
    $("#Horasmas").val('');
    $("#Observation").val('');
}

function HourPlanning(year, week, MachineID) {
    showLoading(labels.processing);
    var model = {
        Week: week
        , Year: year
        , MachineID: MachineID
    }

    var request = $.ajax({
        url: urls.HourPlanning
        , method: "POST"
        , cache: false
        , data: JSON.stringify(model)
        , contentType: "application/json; charset=utf-8"
        , dataType: "json"
    });

    request.done(function (data) {
        if (data) {
            $("#RQModal").appendTo("body").modal("show");
            $("#dtRQuotation").bootstrapTable('load', data);
        }
        else {
            alertModal(labels.information, data.msj, "fa fa-exclamation-circle");
        }
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        hideLoading();
    });
}

function HourScheduled(year, week, MachineID) {
    showLoading(labels.processing);
    var model = {
        Week: week
        , Year: year
        , MachineID: MachineID
    }

    var request = $.ajax({
        url: urls.HourScheduled
        , method: "POST"
        , cache: false
        , data: JSON.stringify(model)
        , contentType: "application/json; charset=utf-8"
        , dataType: "json"
    });

    request.done(function (data) {
        if (data) {
            $("#RQModal").appendTo("body").modal("show");
            $("#dtRQuotation").bootstrapTable('load', data);
        }
        else {
            alertModal(labels.information, data.msj, "fa fa-exclamation-circle");
        }
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        hideLoading();
    });
}

function Hpw1(value, row, index) {
    if (row.Hpornce_w1 <= 33) {
        return '<div class="badge badge-danger" onclick="AddHour(' + row.y1 + ',' + row.week1 + ',' + row.MachineID + ')" >' + row.Hd_w1 + '</div>';
    } if (row.Hpornce_w1 >= 33 && row.Hpornce_w1 <= 66) {
        return '<div class="badge badge-warning" onclick="AddHour(' + row.y1 + ',' + row.week1 + ',' + row.MachineID + ')" >' + row.Hd_w1 + '</div>';
    } if (row.Hpornce_w1 >= 66) {
        return '<div class="badge badge-success" onclick="AddHour(' + row.y1 + ',' + row.week1 + ',' + row.MachineID + ')" >' + row.Hd_w1 + '</div>';
    }
    return "";
}
function Hpw2(value, row, index) {
    if (row.Hpornce_w2 <= 33) {
        return '<div class="badge badge-danger" onclick="AddHour(' + row.y2 + ',' + row.week2 + ',' + row.MachineID + ')" >' + row.Hd_w2 + '</div>';
    } if (row.Hpornce_w2 >= 33 && row.Hpornce_w2 <= 66) {
        return '<div class="badge badge-warning" onclick="AddHour(' + row.y2 + ',' + row.week2 + ',' + row.MachineID + ')" >' + row.Hd_w2 + '</div>';
    } if (row.Hpornce_w2 >= 66) {
        return '<div class="badge badge-success" onclick="AddHour(' + row.y2 + ',' + row.week2 + ',' + row.MachineID + ')">' + row.Hd_w2 + '</div>';
    }
    return "";
}
function Hpw3(value, row, index) {
    if (row.Hpornce_w3 <= 33) {
        return '<div class="badge badge-danger" onclick="AddHour(' + row.y3 + ',' + row.week3 + ',' + row.MachineID + ')" >' + row.Hd_w3 + '</div>';
    } if (row.Hpornce_w3 >= 33 && row.Hpornce_w3 <= 66) {
        return '<div class="badge badge-warning" onclick="AddHour(' + row.y3 + ',' + row.week3 + ',' + row.MachineID + ')" >' + row.Hd_w3 + '</div>';
    } if (row.Hpornce_w3 >= 66) {
        return '<div class="badge badge-success" onclick="AddHour(' + row.y3 + ',' + row.week3 + ',' + row.MachineID + ')" >' + row.Hd_w3 + '</div>';
    }
    return "";
}
function Hpw4(value, row, index) {
    if (row.Hpornce_w4 <= 33) {
        return '<div class="badge badge-danger" onclick="AddHour(' + row.y4 + ',' + row.week4 + ',' + row.MachineID + ')" >' + row.Hd_w4 + '</div>';
    } if (row.Hpornce_w4 >= 33 && row.Hpornce_w4 <= 66) {
        return '<div class="badge badge-warning" onclick="AddHour(' + row.y4 + ',' + row.week4 + ',' + row.MachineID + ')" >' + row.Hd_w4 + '</div>';
    } if (row.Hpornce_w4 >= 66) {
        return '<div class="badge badge-success" onclick="AddHour(' + row.y4 + ',' + row.week4 + ',' + row.MachineID + ')" >' + row.Hd_w4 + '</div>';
    }
    return "";
}


function Hsw1(value, row, index) {
    return '<div class="badge badge-dark" onclick="HourPlanning(' + row.y1 + ',' + row.week1 + ',' + row.MachineID + ')"  >' + row.Hs_w1 + '</div>';
}
function Hsw2(value, row, index) {
    return '<div class="badge badge-dark" onclick="HourPlanning(' + row.y2 + ',' + row.week2 + ',' + row.MachineID + ')" >' + row.Hs_w2 + '</div>';
}
function Hsw3(value, row, index) {
    return '<div class="badge badge-dark" onclick="HourPlanning(' + row.y3 + ',' + row.week3 + ',' + row.MachineID + ')" >' + row.Hs_w3 + '</div>';
}
function Hsw4(value, row, index) {
    return '<div class="badge badge-dark" onclick="HourPlanning(' + row.y4 + ',' + row.week4 + ',' + row.MachineID + ')"  >' + row.Hs_w4 + '</div>';
}

function HsSchedule1(value, row, index) {
    return '<div class="badge badge-info" onclick="HourScheduled(' + row.y1 + ',' + row.week1 + ',' + row.MachineID + ')" >' + row.Hs_Schedule1 + '</div>';
}
function HsSchedule2(value, row, index) {
    return '<div class="badge badge-info" onclick="HourScheduled(' + row.y2 + ',' + row.week2 + ',' + row.MachineID + ')" >' + row.Hs_Schedule2 + '</div>';
}
function HsSchedule3(value, row, index) {
    return '<div class="badge badge-info" onclick="HourScheduled(' + row.y3 + ',' + row.week3 + ',' + row.MachineID + ')" >' + row.Hs_Schedule3 + '</div>';
}
function HsSchedule4(value, row, index) {
    return '<div class="badge badge-info" onclick="HourScheduled(' + row.y4 + ',' + row.week4 + ',' + row.MachineID + ')" >' + row.Hs_Schedule4 + '</div>';
}

function loadConcept() {
    var request = $.ajax({
        url: urls.GetConcept
        , method: "POST"
        , cache: false
        , contentType: "application/json; charset=utf-8"
        , dataType: "json"
    });
    request.done(function (data) {
        if (data) {
            $('#cmbAction').find('option').remove().end();
            $('#cmbAction').append($('<option>').text(labels.Select).attr('value', ''));
            $.each(data, function (index, value) {
                $('#cmbAction').append($('<option>').text(value.Text).attr('value', value.Value));
            });
        }
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    });
}


function SaleLink(value, row, index) {
    return '<a href="/Sales/Sale/Detail/' + row.SaleId + '" class="btn btn-outline-info btn-xs" title="' + row.SaleFolio + '" target="_blank"> ' + row.SaleFolio +' </a>'; 
}

function PlanningLink(value, row, index) {
    return '<a href="/Production/Planning/Detail/' + row.PlanningId + '" class="btn btn-outline-info btn-xs" title="' + row.FolioRQ + '" target="_blank"> ' + row.FolioRQ + ' </a>'; 
}


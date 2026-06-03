$(start);
var ErrorHours = false;
var $table = $("#dtProcess").bootstrapTable();
var $tableMat = $("#dtArticle").bootstrapTable();
  
function start() {
    $table.bootstrapTable('load', JsonProcess);
    $tableMat.bootstrapTable('load', JsonProcessMaterial);
    showLoading(labels.processing);
    $("#DateFinish").change();
}

$table.on('editable-save.bs.table', function (e, field, row, old, $el, index) {

    var totalplannin = parseFloat(row.Qty_w1) + parseFloat(row.Qty_w2) + parseFloat(row.Qty_w3) + parseFloat(row.Qty_w4);

    if (parseFloat(totalplannin) > parseFloat($("#QtyToPlaning").val())) {
        switch (field) {
            case "Qty_w1":
                row.Qty_w1 = 0;
                row.Hp_w1 = 0;
                break;
            case "Qty_w2":
                row.Qty_w2 = 0;
                row.Hp_w2 = 0;
                break;
            case "Qty_w3":
                row.Qty_w3 = 0;
                row.Hp_w3 = 0;
                break;
            case "Qty_w4":
                row.Qty_w4 = 0;
                row.Hp_w4 = 0;
                break;
        }

        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
        alertModal(labels.information, labels.ErrorPlanning, "fa fa-exclamation-circle");
    }
    else {
        switch (field) {
            case "Qty_w1":
                if ($("#w1").attr("intime") == "true") {
                    if (parseFloat(row.Qty_w1) > parseFloat($("#QtyToPlaning").val())) {
                        row.Qty_w1 = 0;
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                        alertModal(labels.information, labels.ErrorPlanning_qty, "fa fa-exclamation-circle");
                    }
                    else {
                        row.Hp_w1 = parseFloat((parseFloat(row.Hours) / parseFloat($("#QtyRQ").val())) * parseFloat(row.Qty_w1)).toFixed(2);
                        if (row.Hp_w1 > row.Hd_w1) {
                            row.Qty_w1 = 0;
                            row.Hp_w1 = 0;
                            $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                            alertModal(labels.information, labels.ErrorPlanning_hour, "fa fa-exclamation-circle");
                        }
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                    }
                }
                else {
                    row.Qty_w1 = 0;
                    $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                    alertModal(labels.information, labels.ErrorPlanning_Week, "fa fa-exclamation-circle");
                }
                break;

            case "Qty_w2":
                if ($("#w2").attr("intime") == "true") {
                    if (parseFloat(row.Qty_w2) > parseFloat($("#QtyToPlaning").val())) {
                        row.Qty_w2 = 0;
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                        alertModal(labels.information, labels.ErrorPlanning_qty, "fa fa-exclamation-circle");
                    }
                    else {
                        row.Hp_w2 = parseFloat((parseFloat(row.Hours) / parseFloat($("#QtyRQ").val())) * parseFloat(row.Qty_w2)).toFixed(2);
                        if (row.Hp_w2 > row.Hd_w2) {
                            row.Qty_w2 = 0;
                            row.Hp_w2 = 0;
                            $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                            alertModal(labels.information, labels.ErrorPlanning_hour, "fa fa-exclamation-circle");
                        }
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                    }
                }
                else {
                    row.Qty_w2 = 0;
                    $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                    alertModal(labels.information, labels.ErrorPlanning_Week, "fa fa-exclamation-circle");
                }
                break;

            case "Qty_w3":
                if ($("#w3").attr("intime") == "true") {
                    if (parseFloat(row.Qty_w3) > parseFloat($("#QtyToPlaning").val())) {
                        row.Qty_w3 = 0;
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                        alertModal(labels.information, labels.ErrorPlanning_qty, "fa fa-exclamation-circle");
                    }
                    else {
                        row.Hp_w3 = parseFloat((parseFloat(row.Hours) / parseFloat($("#QtyRQ").val())) * parseFloat(row.Qty_w3)).toFixed(2);
                        if (row.Hp_w3 > row.Hd_w3) {
                            row.Qty_w3 = 0;
                            row.Hp_w3 = 0;
                            $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                            alertModal(labels.information, labels.ErrorPlanning_hour, "fa fa-exclamation-circle");
                        }
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                    }
                }
                else {
                    row.Qty_w3 = 0;
                    $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                    alertModal(labels.information, labels.ErrorPlanning_Week, "fa fa-exclamation-circle");
                }
                break;

            case "Qty_w4":
                if ($("#w4").attr("intime") == "true") {
                    if (parseFloat(row.Qty_w4) > parseFloat($("#QtyToPlaning").val())) {
                        row.Qty_w4 = 0;
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                        alertModal(labels.information, labels.ErrorPlanning_qty, "fa fa-exclamation-circle");
                    }
                    else {
                        row.Hp_w4 = parseFloat((parseFloat(row.Hours) / parseFloat($("#QtyRQ").val())) * parseFloat(row.Qty_w4)).toFixed(2);
                        if (row.Hp_w4 > row.Hd_w4) {
                            row.Qty_w4 = 0;
                            row.Hp_w4 = 0;
                            $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                            alertModal(labels.information, labels.ErrorPlanning_hour, "fa fa-exclamation-circle");
                        }
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });

                    }
                }
                else {
                    row.Qty_w4 = 0;
                    $("#dtProcess").bootstrapTable('updateRow', { index: index, row: row });
                    alertModal(labels.information, labels.ErrorPlanning_Week, "fa fa-exclamation-circle");
                }
                break;
        }

    }
});

$("#WeekSelection").change(function () {
    ErrorHours = false;
    CleanTable();

    $.each($table.bootstrapTable('getData'), function (index, value) {
        switch ($("#WeekSelection").val()) {
            case "1":
                if ($("#w1").attr("intime") == "true") {
                    if (parseFloat(value.Qty_w1) > parseFloat($("#QtyToPlaningx").val())) {
                        value.Qty_w1 = 0;
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });
                        alertModal(labels.information, labels.ErrorPlanning_qty, "fa fa-exclamation-circle");
                    }
                    else {
                        value.Qty_w1 = $("#QtyToPlaning").val();
                        value.Hp_w1 = parseFloat((parseFloat(value.Hours) / parseFloat($("#QtyRQ").val())) * parseFloat(value.Qty_w1)).toFixed(2);
                        if (value.Hp_w1 > value.Hd_w1) {
                            ErrorHours = true; 
                        }
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });
                    }
                }
                else {
                    value.Qty_w1 = 0;
                    $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });
                    alertModal(labels.information, labels.ErrorPlanning_Week, "fa fa-exclamation-circle");
                }
                break;

            case "2":
                if ($("#w2").attr("intime") == "true") {
                    if (parseFloat(value.Qty_w2) > parseFloat($("#QtyToPlaning").val())) {
                        value.Qty_w2 = 0;
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });
                        alertModal(labels.information, labels.ErrorPlanning_qty, "fa fa-exclamation-circle");
                    }
                    else {
                        value.Qty_w2 = $("#QtyToPlaning").val();
                        value.Hp_w2 = parseFloat((parseFloat(value.Hours) / parseFloat($("#QtyRQ").val())) * parseFloat(value.Qty_w2)).toFixed(2);
                        if (value.Hp_w2 > value.Hd_w2) {
                            ErrorHours = true; 
                        }
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });
                    }
                }
                else {
                    value.Qty_w2 = 0;
                    $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });
                    alertModal(labels.information, labels.ErrorPlanning_Week, "fa fa-exclamation-circle");
                }
                break;

            case "3":
                if ($("#w3").attr("intime") == "true") {
                    if (parseFloat(value.Qty_w3) > parseFloat($("#QtyToPlaning").val())) {
                        value.Qty_w3 = 0;
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });
                        alertModal(labels.information, labels.ErrorPlanning_qty, "fa fa-exclamation-circle");
                    }
                    else {
                        value.Qty_w3 = $("#QtyToPlaning").val();
                        value.Hp_w3 = parseFloat((parseFloat(value.Hours) / parseFloat($("#QtyRQ").val())) * parseFloat(value.Qty_w3)).toFixed(2);
                        if (value.Hp_w3 > value.Hd_w3) {
                            ErrorHours = true; 
                        }
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });
                    }
                }
                else {
                    value.Qty_w3 = 0;
                    $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });
                    alertModal(labels.information, labels.ErrorPlanning_Week, "fa fa-exclamation-circle");
                }
                break;

            case "4":
                if ($("#w4").attr("intime") == "true") {
                    if (parseFloat(value.Qty_w4) > parseFloat($("#QtyToPlaning").val())) {
                        value.Qty_w4 = 0;
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });
                        alertModal(labels.information, labels.ErrorPlanning_qty, "fa fa-exclamation-circle");
                    }
                    else {
                        value.Qty_w4 = $("#QtyToPlaning").val();
                        value.Hp_w4 = parseFloat((parseFloat(value.Hours) / parseFloat($("#QtyRQ").val())) * parseFloat(value.Qty_w4)).toFixed(2);
                        if (value.Hp_w4 > value.Hd_w4) {
                            ErrorHours = true; 
                        }
                        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });

                    }
                }
                else {
                    value.Qty_w4 = 0;
                    $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });
                    alertModal(labels.information, labels.ErrorPlanning_Week, "fa fa-exclamation-circle");
                }
                break;
        }
    });
    $.each($tableMat.bootstrapTable('getData'), function (index, value)
    {
        var QtyToPlaning = $("#QtyToPlaning").val(); 
        var result = parseFloat((parseFloat(value.MonthlyAmount) / parseFloat($("#QtyRQ").val())) * parseFloat(QtyToPlaning)).toFixed(2);
        value.QtyPize = result;
        $tableMat.bootstrapTable('updateRow', { index: index, row: value });
    });
});
 
$("#QtyToPlaning").change(function () {
    if (parseFloat($("#QtyToPlaning").val()) > parseFloat($("#QtyPendiente").val())) {
        alertModal(labels.information, labels.ErrorPlanning_qtyPlan, "fa fa-exclamation-circle");
        $("#QtyToPlaning").val($("#QtyPendiente").val());
    }

    var weekSelection = $("#WeekSelection").val();
    if (weekSelection !== null && weekSelection !== '')
        $("#WeekSelection").change();

});
 
$("#DateFinish").change(function () {

    showLoading(labels.processing);

    var model = {
        DateFinish: $("#DateFinish").val()
        , PlanningMachineVM: $table.bootstrapTable('getData')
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
            var reload = true;

            $table.bootstrapTable('load', data.machines);
            $.each(data.week, function (index, value) {
                var position = value.year + ' - ' + value.weeknumber; 
                var textWeek = $('#WeekSelection option:selected').text();
                if (position == textWeek) {
                    reload = false;
                }

            }); 
            if (reload) {
                $('#WeekSelection').find('option').remove().end();
                $('#WeekSelection').append($('<option>').text(labels.Select).attr('value', ''));
                $.each(data.week, function (index, value) {
                    var position = (index + 1);
                    $("#w" + position).val(value.year + ' - ' + value.weeknumber);
                    $("#w" + position).text(value.year + ' - ' + value.weeknumber);
                    $("#w" + position).attr("intime", value.active);

                    $('#WeekSelection').append($('<option>').text(value.year + ' - ' + value.weeknumber).attr('value', position));

                });
            }
        }
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    });
});

$("#btnSave").click(function () { 
    $("#WeekSelection").change();
    if (ErrorHours === true) {
        alertModal(labels.information, labels.ErrorPlanning_hour, "fa fa-exclamation-circle");
        return;
    }
    if (ValidateQty()) {
        showLoading(labels.processing);
        $("#btnSave").hide();
        var model = {
            DateFinish: $("#DateFinish").val()
            , PlanningMachineVM: $table.bootstrapTable('getData')
            , PlanningMaterialVM: $tableMat.bootstrapTable('getData')
            , RQID: $("#Id").val()
        }

        var request = $.ajax({
            url: urls.SavePlanningMachine
            , method: "POST"
            , cache: false
            , data: JSON.stringify(model)
            , contentType: "application/json; charset=utf-8"
            , dataType: "json"
        });
        request.done(function (data) {
            if (data) {
                var url = $("#RedirectTo").val();
                location.href = url;
            }
            else
            {
                hideLoading();
                $("#btnSave").show();
            }
        });
        request.fail(function (jqXHR, textStatus) {
            hideLoading();
        });
    }
});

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
                $("#RQModalWH").modal("hide"); 
            }
            else {
                alertModal(labels.information, data.msj, "fa fa-exclamation-circle");
            }
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
        });

});
 
function AddHour(year, week, macgineID) {
    $("#RQModalWH").appendTo("body").modal("show");
    //resetForm();
    $("#idyear").val(year);
    $("#idweek").val(week);
    $("#idmachine").val(macgineID);

    loadConcept();
    $("#Horasmas").val('');
    $("#Observation").val('');

}

function ValidateQty() {
    var data = $table.bootstrapTable('getData');
    var validate = true;
    $.each(data, function (index, value) {
        var sum_qty = parseFloat(value.Qty_w1) + parseFloat(value.Qty_w2) + parseFloat(value.Qty_w3) + parseFloat(value.Qty_w4);
        if (sum_qty != parseFloat($("#QtyToPlaning").val()))
            validate = false;
    });
    return validate;
}

function CleanTable() {
    $.each($table.bootstrapTable('getData'), function (index, value) {
        value.Qty_w1 = 0;
        value.Hp_w1 = 0;
        value.Qty_w2 = 0;
        value.Hp_w2 = 0;
        value.Qty_w3 = 0;
        value.Hp_w3 = 0;
        value.Qty_w4 = 0;
        value.Hp_w4 = 0;
        $("#dtProcess").bootstrapTable('updateRow', { index: index, row: value });
    });
}

function ErrorTime() {
    alertModal(labels.information, labels.ErrorPlanning_hour, "fa fa-exclamation-circle");
    //$("#WeekSelection").val('').trigger('change');
    return false;
}

window.operateEvents = {
    'click .EditMachine': function (e, value, row, index) {

        $("#ModalChangeM").appendTo("body").modal("show").one('click', '#btnChangeMachine', function (e) {

            row.MachineID = $("#cmbMachineOption").val();
            row.Machine = $("#cmbMachineOption option:selected").text();
            $table.bootstrapTable('updateRow', { index: index, row: row });
            $("#DateFinish").change();
            $('#ModalChangeM').modal("hide");
        });

        $('#cmbMachineOption').find('option').remove().end();
        $.each(row.MachineOption, function (index, value) {
            $('#cmbMachineOption').append($('<option>').text(value.Text).attr('value', value.Value));
        });

    }
};

function btnChange(value, row, index) {
    if (row.MachineOption.length == 2)
        return '<a id="btnEdit" class="btn btn-outline-warning btn-xs EditMachine" title="' + labels.Change + '" role="button">' + labels.Change + ' </a>';
    return "";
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
    return '<div class="badge badge-default" >' + row.Hs_w1 + '</div>';
}
function Hsw2(value, row, index) {
    return '<div class="badge badge-default" >' + row.Hs_w2 + '</div>';
}
function Hsw3(value, row, index) {
    return '<div class="badge badge-default" >' + row.Hs_w3 + '</div>';
}
function Hsw4(value, row, index) {
    return '<div class="badge badge-default" >' + row.Hs_w4 + '</div>';
}

function Hp_w1(value, row, index) {
    if (row.Hp_w1 == 0)
        return '<div>' + row.Hp_w1 + '</div>';
    if (row.Hp_w1 > row.Hd_w1)
        return '<div class="badge badge-danger" >' + row.Hp_w1 + '</div>';
    else
        return '<div class="badge badge-primary" >' + row.Hp_w1 + '</div>';
}
function Hp_w2(value, row, index) {
    if (row.Hp_w2 == 0)
        return '<div>' + row.Hp_w2 + '</div>';
    if (row.Hp_w2 > row.Hd_w2)
        return '<div class="badge badge-danger" >' + row.Hp_w2 + '</div>';
    else
        return '<div class="badge badge-primary" >' + row.Hp_w2 + '</div>';
}
function Hp_w3(value, row, index) {
    if (row.Hp_w3 == 0)
        return '<div>' + row.Hp_w3 + '</div>';
    if (row.Hp_w3 > row.Hd_w3)
        return '<div class="badge badge-danger" >' + row.Hp_w3 + '</div>';
    else
        return '<div class="badge badge-primary" >' + row.Hp_w3 + '</div>';
}
function Hp_w4(value, row, index) {
    if (row.Hp_w4 == 0)
        return '<div>' + row.Hp_w4 + '</div>';
    if (row.Hp_w4 > row.Hd_w4)
        return '<div class="badge badge-danger" >' + row.Hp_w4 + '</div>';
    else
        return '<div class="badge badge-primary" >' + row.Hp_w4 + '</div>';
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

"use strict";
$(start);
var Process = 0;
var checkStatus = false;
var list = [100, 104, 105, 110, 120, 180, 190, 200, 201, 220, 230, 240, 310, 320, 410];
var currentItemList = -1;
var mode = 0;

function start() {
    //$("#btnGeneric").html("<i class='fa fa-redo'></i> Cargar información").attr("title", "actualizar información").click(function () { $('#message').html(''); showLoading("Procesando"); document.location = '/Sync/PolicyProcess/Index' ; });
    $(".missing").click(missingId);
}

function policyProcess() {
    var _this = $(this);
    setProcess(_this);
}

function Go() {
    currentItemList++;
    if (currentItemList > list.length - 1) {
        currentItemList = -1
        Process = 0;
        document.location.reload();
        return;
    }

    var a = $("a.policy-process[data-ref='" + list[currentItemList] + "']");
    setProcess(a);
}

function initProcess() {
    $('#message').html('');
    showLoading("Iniciando...");
}

function processThis(val) {
    mode = 0;
    var a = $("a.policy-process[data-ref='" + val + "']");
    var td = a.parent().parent().find('td:nth-child(2)').html('-');
    var tr = td.parent();
    tr.removeClass('bg-info').removeClass('bg-success').removeClass('bg-danger').removeClass('text-white');
    setProcess(a);
}

function ProcessAllPolicies() {
    $("#dtPolicyProcess tr").removeClass('bg-info').removeClass('bg-success').removeClass('bg-danger').removeClass('text-white');
    $("#dtPolicyProcess tr td:nth-child(2)").html('-');
    $.ajax({
        type: "POST",
        url: "/Sync/PolicyProcess/ProcessAllPolicies",
        data: {},
        success: function (data) {
        },
        error: function (e) {
        }
    });
    showModal('confirmProcess');
}

function processAll() {
    mode = -1;
    initProcess();
    $("#dtPolicyProcess tr").removeClass('bg-info').removeClass('bg-success').removeClass('bg-danger').removeClass('text-white');
    $("#dtPolicyProcess tr td:nth-child(2)").html('-');
    $.ajax({
        type: "POST",
        url: "/Sync/PolicyProcess/InitProcess",
        data: {},
        success: function (data) {
            hideLoading();
            Go();
        },
        error: function (e) {
        }
    });
}

function setProcess(_this) {
    _this.show();
    var process = _this.attr("data-ref");
    Process = process;
    _this.find('i').addClass('fa-spin');
    $('#message').html('');
    var processText = '';
    var td = _this.parent().parent().find('td:first-child');
    if (td != null) {
        var s = td.text();
        var a = s.split('|');
        processText = a[1].trim();
        td.parent().addClass('bg-info').addClass('text-white');
    }
    showLoading("Procesando " + processText);
    createPolicies(_this);

}

function createPolicies(_this) {
    checkStatus = true;
    setTimeout(checkUpdateStatus, 2000);
    $.ajax({
        url: '/Sync/PolicyProcess/CreatePolicies'
        , method: "POST"
        , data: { process: Process, stop: $("#stop").is(":checked") }
        , cache: false
        , async: true
        , success: function (result) {
            checkStatus = false;
            _this.hide();
            _this.find('i').removeClass('fa-spin');
            hideLoading();
            $('#message').html('');
            var cssName = 'bg-success';
            var append = false;
            if (result.indexOf("Error") > -1) {
                cssName = 'bg-danger';
                append = true;
            }
            updateRow(result, append);

            var td = _this.parent().parent().find('td:first-child');
            if (td != null) {
                td.parent().removeClass('bg-info').addClass(cssName);
            }

            if (mode == 0)
                return;

            if (mode == -1) {
                Go();
            }

        }
        , error: function (xhr) {
            checkStatus = false;
            _this.find('i').removeClass('fa-spin');
            hideLoading();
            $('#message').html('');
            alertModal("Error", xhr.status + " " + xhr.statusText);
        }
    });

}
function checkUpdateStatus() {
    $.ajax({
        type: "POST",
        url: "/Sync/PolicyProcess/CheckUpdateStatus",
        data: { process: Process },
        success: function (data) {
            updateRow(data);
            $('#message').html("Pólizas generadas: " + data);
            if (checkStatus) {
                setTimeout(checkUpdateStatus, 2000);
            }
        },
        error: function (e) {
        }
    });
}
function missingId() {
    var process = parseFloat($(this).attr("data-ref"));
    var n = parseFloat($(this).text());
    $('#message').html('');
    showLoading("Buscando...");
    $.ajax({
        type: "POST",
        url: "/Sync/PolicyProcess/MissingId",
        data: { process: process },
        success: function (data) {
            hideLoading();
            $('#message').html('');
            var c = data.length;
            alertModal("Id's faltantes: " + c, data);
        },
        error: function (e) {
            hideLoading();
            $('#message').html('');
            alertModal('Error: ' + e.status + ' ' + e.statusText);
        }
    });
}
function updateRow(result, append) {
    var txt = $("#policy-count-" + Process).text();
    if (append ==true)
        $("#policy-count-" + Process).html(txt + '<br/>' + result);
    else
        $("#policy-count-" + Process).text(result);

    var processCount = parseFloat($("#process-count-" + Process).text());
    var policyCount = parseFloat(result);
    $("#policy-process-result-" + Process).text(policyCount - processCount);
}

function checkProgress() {
    $.ajax({
        type: "POST",
        url: "/Sync/PolicyProcess/CheckProgress",
        data: { process: Process },
        success: function (data) {
            $('#message').html(data);
            if (checkStatus) {
                setTimeout(checkProgress, 2000);
            }
        },
        error: function (e) {
        }
    });
}


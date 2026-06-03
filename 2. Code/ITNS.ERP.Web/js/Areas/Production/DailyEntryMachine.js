"use strict";

$(start);

function start() {
    $('#Date').change(changeDate);
    $('#Machine').change(changeMachine);
    $('#btnAddExtras').click(addExtra);
    $('#btnModalSave').click(saveAddExtra);
    $('#btnSave').click(save);

    //configDate();
    changeDate();
}

function save() {
    showLoading(labels.processing);
    $("#btnSave").hide();
    $("#DailyEntryForm").submit();
}

function configDate() {
    $('.input-group.week').addClass('date');
    var d = new Date();
    var startDate = new Date(d.getFullYear(), d.getMonth(), d.getDate() - 1);
    var endDate = new Date(d.getFullYear(), d.getMonth(), d.getDate());


    $('.input-group.week').datepicker({
        autoclose: true
        , language: Language
        ,format: 'yyyy-mm-dd'
        //,calendarWeeks: true
        ,minViewMode: 0
    });

    $(".input-group.date.week").datepicker('setStartDate', startDate);
    $(".input-group.date.week").datepicker('setEndDate', endDate);
}

function changeDate() {
    cleanData();
    var date = $('#Date').val();
    $('#Machine').html('');

    if (date !== null && date !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.machinesForWeek
            ,method: "POST"
            ,cache: false
            ,data: { Date: date }
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#Machine').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data.Machines, function (i, item) {
                $('#Machine').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));
            });

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function changeMachine() {
    cleanData();
    var date = $('#Date').val();
    var machine = $('#Machine').val();

    if (date !== null && date !== '' && machine !== null && machine !== '') {
        showLoading(labels.processing);

        var model = {
            Date: date
            ,Machine: machine
        };

        var request = $.ajax({
            url: urls.getInfoDailyEntryMachine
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

            $('#dtDailyEntryExtras').bootstrapTable('load', data.DailyEntryExtrasVM);
            $('#textSumHoursExtra').val(data.HoursExtras);

            $('#dtDailyEntryTIRs').bootstrapTable('load', data.DailyEntryVM);
            $('#textSumHoursTIR').val(data.HoursTIRs);

            $('#textSumHoursTotal').val(data.HoursTotal);

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function cleanData() {
    $('#dtDailyEntryExtras').bootstrapTable('removeAll');
    $('#textSumHoursExtra').val(null);

    $('#dtDailyEntryTIRs').bootstrapTable('removeAll');
    $('#textSumHoursTIR').val(null);

    $('#textSumHoursTotal').val(null);
}

function addExtra() {
    var date = $('#Date').val();
    var machine = $('#Machine').val();

    if (date !== null && date !== '' && machine !== null && machine !== '') {
        cleanModal();
        $('#modalAddExtra').appendTo('body').modal('show');
    }
}

function cleanModal() {
    $('#modalReason').val(null).change();
    $('#modalHours').val(null);
    $('#modalObservation').val(null);

    $('#spanHours').hide();
    $('#spanReason').hide();
}

function saveAddExtra() {
    var date = $('#Date').val();
    var machine = $('#Machine').val();
    var reason = $('#modalReason').val();
    var hours = $('#modalHours').val();
    var observation = $('#modalObservation').val();

    if (reason === null || reason === '')
        $('#spanReason').show();
    else
        $('#spanReason').hide();

    if (hours === null || hours === '' || hours === '0')
        $('#spanHours').show();
    else
        $('#spanHours').hide();

    if (reason !== null && reason !== '' && hours !== null && hours !== '' && hours !== '0') {
        showLoading(labels.processing);

        var model = {
            Date: date
            ,Machine: machine
            ,Reason: reason
            ,Hours: hours
            ,Observation: observation
        };

        var request = $.ajax({
            url: urls.addExtra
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

            hideLoading();
            alertModal(labels.information, labels.successfullyProcessed, "fa fa-check-circle");

            $('#modalAddExtra').appendTo('body').modal('hide');
            changeMachine();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function buttonRemoveExtra(value, row, index) {
    var button = "<button type='button' class='btn btn-outline-danger btn-xs' onclick='removeExtra(" + row.Id + ")'>";
    button += "<i class='fa fa-trash'></i> ";
    button += labels.removeExtra + "</button>";
    return button;
}

function removeExtra(extra) {
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.deleteExtra
        ,method: "POST"
        ,cache: false
        ,data: { Extra: extra }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        hideLoading();
        alertModal(labels.information, labels.successfullyProcessed, "fa fa-check-circle");
        changeMachine();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function numericFormatter(value) {
    return value.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
}
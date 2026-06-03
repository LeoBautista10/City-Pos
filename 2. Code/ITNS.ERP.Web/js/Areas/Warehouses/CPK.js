'use strict';
$(start);

var chartColors = {
    white: 'rgb(255,255,255)'
    ,red: 'rgb(255, 99, 132)'
    ,orange: 'rgb(255, 159, 64)'
    ,yellow: 'rgb(255, 205, 86)'
    ,green: 'rgb(75, 192, 192)'
    ,blue: 'rgb(54, 162, 235)'
    ,purple: 'rgb(153, 102, 255)'
    ,grey: 'rgb(201, 203, 207)'
};

function start() {
    $('#Article').change(changeArticle);
    $('#Thicknesses').change(changeThicknesses);
    $('#Plates').change(getThicknesses);
}

function changeArticle() {
    $('#Thicknesses').html('').change();
    $('#bodyInfoChart').html('');

    var model = {
        Article: $('#Article').val()
    };

    if (model.Article === null || model.Article === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetThicknessesReadings
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#Thicknesses').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Thicknesses').append($('<option>', {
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

function changeThicknesses() {
    $('#Plates').html('').change();
    $('#bodyInfoChart').html('');

    var model = {
        Thicknesses: $('#Thicknesses').val()
    };

    if (model.Thicknesses === null || model.Thicknesses === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetReadForThicknesses
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        //$('#Plates').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Plates').append($('<option>', {
                value: item.Value
                ,text: item.Text
            }));
        });

        $("#Plates").select2({
            maximumSelectionLength: 5
        });

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function getThicknesses() {
    $('#bodyInfoChart').html('');

    var model = {
        Thicknesses: $('#Thicknesses').val()
        ,Plates: $('#Plates').val()
    };

    if (model.Thicknesses === null || model.Thicknesses === ''
        || model.Plates === null || model.Plates === '' || model.Plates.length === 0
    )
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetThicknesses
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        var body = $('#bodyInfoChart');
        $(data).appendTo(body);

        loadChart();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function loadChart() {
    var Textlabels = [labels.Reading + ' 1', labels.Reading + ' 2', labels.Reading + ' 3'];

    

    var config = {
        type: 'line',
        data: {
            labels: Textlabels
            , datasets: [
                {
                    label: ''
                    ,fill: false
                    ,backgroundColor: chartColors.white
                    ,borderColor: chartColors.white
                    ,data: ForChart.LIMin
                }
                ,{
                    label: ''
                    ,fill: false
                    ,backgroundColor: chartColors.white
                    ,borderColor: chartColors.white
                    ,data: ForChart.LSMax
                }
                ,{
                    label: labels.LowerLimit
                    ,fill: false
                    ,backgroundColor: chartColors.red
                    ,borderColor: chartColors.red
                    ,data: ForChart.LI
                }
                ,{
                    label: labels.UpperLimit
                    ,fill: false
                    ,backgroundColor: chartColors.yellow
                    ,borderColor: chartColors.yellow
                    ,data: ForChart.LS
                }
                , {
                    label: labels.Average
                    ,fill: false
                    ,backgroundColor: chartColors.blue
                    ,borderColor: chartColors.blue
                    ,data: ForChart.Average
                }
                , {
                    label: labels.Median
                    ,fill: false
                    ,backgroundColor: chartColors.purple
                    ,borderColor: chartColors.purple
                    ,data: ForChart.Median
                }
            ]
        }
        ,options: {
            responsive: true,
            title: {
                display: true,
                text: labels.Readings + ' ' + labels.Thicknesses
            },
            tooltips: {
                mode: 'index'
                ,intersect: false
            },
            hover: {
                mode: 'nearest'
                ,intersect: true
            },
            scales: {
                xAxes: [{
                    display: true,
                    scaleLabel: {
                        display: true,
                        labelString: labels.Readings
                    }
                }],
                yAxes: [{
                    display: true,
                    scaleLabel: {
                        display: true,
                        labelString: labels.Values
                    }
                }]
            }
        }
    };

    var ctx = document.getElementById('canvas').getContext('2d');
    window.myLine = new Chart(ctx, config);
}

function randomScalingFactor() {
    return Math.round(30);
}
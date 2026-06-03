
'use stric';
$(start);

var backgroundColor = [
    'rgba(115, 115, 115,.7)',
    'rgba(230, 204, 179, .7)',
    'rgba(255, 102,64, .7)',
    'rgba(179, 179, 179, .7)',
    'rgba(0, 51, 102, .7)',
    'rgba(115, 115, 115,.7)',
    'rgba(115, 115, 115,.7)',
    'rgba(230, 204, 179, .7)',
    'rgba(255, 102,64, .7)',
    'rgba(179, 179, 179, .7)',
    'rgba(0, 51, 102, .7)',
    'rgba(115, 115, 115,.7)'];

var borderColor = [
    'rgba(115, 115, 115, 1)',
    'rgba(230, 204, 179, 1)',
    'rgba(255, 102,64, 1)',
    'rgba(179, 179, 179, 1)',
    'rgba(0, 51, 102,1)',
    'rgba(115, 115, 115, 1)',
    'rgba(115, 115, 115, 1)',
    'rgba(230, 204, 179, 1)',
    'rgba(255, 102,64, 1)',
    'rgba(179, 179, 179, 1)',
    'rgba(0, 51, 102,1)',
    'rgba(115, 115, 115, 1)'
]

function start() {

    
  
    $('#btnSearch').click(search);

    if (dataValues.MonthYear == 'True')
        document.getElementById("Last12MonthsY").checked = true;
    else
        document.getElementById("Last12MonthsN").checked = true;

    $('.rLast12Months').change(changeYearOrMonth);
    changeYearOrMonth();

    var datasets = [];
    
    $.each(dataValues.Datas, function (index, value) {
        console.log(value);
        var values = [];
        $.each(value.Items, function (i, val) {
            //values.push(val.Value);
            values.push(val.PercentageCompleted);
            
        });
        CreateChart(value.Indicator, value.IndicatorId, values, value.Area);
    });

    $('.rShowGHideChart').change(showHideChart);

}


function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#KPIForm').submit();
}

function changeYearOrMonth() {
    var data  = $('input[name="MontOrYear"]:checked').val();

    if (data == 'True' || data == true) {
        $('#dYear').show();
        $('#dEndMonth').hide();
    } else {
        $('#dYear').show();
        $('#dEndMonth').show();
    }
}


function CreateChart(Indicator, IndicatorId, data,Area) {
    var ctx = document.getElementById('chart_' + IndicatorId).getContext('2d');
    var config = {
        type: 'line',
        data: {
            labels:dataValues.Month
            , datasets: [{
                label: Indicator,
                data: data,
                backgroundColor: backgroundColor,
                borderColor: borderColor,
                borderWidth: 1
            }]
        }
        , options: {
            responsive: true,
            title: {
                display: true,
                text: Area
            },
            tooltips: {
                mode: 'index'
                , intersect: false
            },
            hover: {
                mode: 'nearest'
                , intersect: true
            },
            scales: {
                xAxes: [{
                    display: true,
                    scaleLabel: {
                        display: true,
                        labelString: labels.monthsWorked
                    }
                }],
                yAxes: [{
                    display: true,
                    scaleLabel: {
                        display: true,
                        labelString: labels.percentageFulFilled
                    }
                }]
            }
        }
    };


    window.myLine = new Chart(ctx, config);

}

function showHideChart(e) {

    var data = this;

    var name = data.name;

    if (name != "") {
        name = name.replace("rarea_", "");
        var val = data.value;
        if (val === "False" || val === "false" || val === false)
            $('.chartArea_' + name).hide("slow");
        else
            $('.chartArea_' + name).show("slow");
    }

    

}
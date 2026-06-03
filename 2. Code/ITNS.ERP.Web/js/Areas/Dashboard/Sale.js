
///----------------Colores---------------------------------
var backgroundColor = [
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
    'rgba(115, 115, 115, 1)']

///-----------------------Facturas por vendedor--------------------------
var SellerInvPie = $("#SellerInvoiceChart");

var mySellerInvPieChart = new Chart(SellerInvPie, {
    type: 'pie',
    data: {
        labels: dataSellerIn.label,
        datasets: [{
            data: dataSellerIn.data,
            label: 'Total',
            backgroundColor: backgroundColor,
            borderColor: borderColor,
            borderWidth: 1
        }]
    },
    options: {
        title: {
            display: true,
            text: 'Facturas por vendedor',
        },
        legend: {
            display: true,
            position: 'left'
        }
    }
});

////Eventos click graficas.  
//SellerInvPie.click(
//    function (evt) {
//        var activePoints = mySellerInvPieChart.getElementsAtEvent(evt);
//        if (activePoints[0]) {
//            var chartData = activePoints[0]['_chart'].config.data;
//            var idx = activePoints[0]['_index'];

//            var label = chartData.labels[idx];
//            var value = chartData.datasets[0].data[idx];
//            alert(label + ' ' + value);
//        }
//    });

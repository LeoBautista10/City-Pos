'use strict';
$(start);

function start() {
   
}


$(document).ready(function () {
    $('#typeChange').on('input', function () {
        var typeChangeValue = parseFloat($(this).val());
        var unitSellingPriceMXN = parseFloat($('#RQ_Quoter_UnitSellingPrice').val()); 

        if (!isNaN(typeChangeValue) && !isNaN(unitSellingPriceMXN)) {
            var unitSellingPriceUSD = unitSellingPriceMXN / typeChangeValue;
            $('#RQ_Quoter_UnitSellingPriceUSD').val(unitSellingPriceUSD.toFixed(4)); 
        }
    });
});
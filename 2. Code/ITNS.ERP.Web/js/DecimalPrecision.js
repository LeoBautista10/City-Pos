


function applyDecimalPrecision(context) {
    var scope = context || document;

    setTimeout(function () {
        $(scope).find('input[data-decimal-precision]').each(function () {
            var decimals = parseInt($(this).data('decimal-precision'));

            if (!isNaN(decimals)) {
                var val = parseFloat($(this).val() || 0);
                $(this).val(val.toFixed(decimals));
            }
        });
    }, 0);
}


$(function () {
    applyDecimalPrecision();
});

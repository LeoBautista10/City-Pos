'use strict';
$(start);


function start() {
    $('.missingmoney').change(missingmoneyChange);
}

function missingmoneyChange(e) {
    let input = $(this);

    if (!input)
        return;

    let tr = input.parent().parent();

    if (tr.length == 0)
        return;

    let SpareMoney = $(tr).find(":input.SpareMoney");
    let spareMoneyVal = $(SpareMoney[0]).val();

    let faltante = $(input).val();

    let diferenciaInput = $(tr).find(":input.ToPay");
    let adjustedInput = $(tr).find(":input.Adjusted");
    

    $(diferenciaInput[0]).val(parseFloat(faltante) + parseFloat(spareMoneyVal));
    $(adjustedInput[0]).val(true);
    
    

}


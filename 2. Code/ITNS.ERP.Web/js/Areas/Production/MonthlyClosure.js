"use strict";

$(start);

function start() {
    $('#btnSave').click(save);

    $('#RealTotalMan').change(changeRealMan);
    $('#RealTotalMan').change(calTotals);
    
    $('#RealTotalMachine').change(changeRealMachine);
    $('#RealTotalMachine').change(calTotals);

    changeRealMan();
    changeRealMachine();
    calTotals();
}

function save() {
    showLoading(labels.processing);
    $("#btnSave").hide();
    $("#MonthlyClosureForm").submit();
}

function calTotals() {
    var RealTotalMaterial = $('#RealTotalMaterial').val();
    var RealTotalMan = $('#RealTotalMan').val();
    var RealTotalMachine = $('#RealTotalMachine').val();

    if (RealTotalMaterial !== '' && RealTotalMaterial !== null && RealTotalMaterial !== '0'
        && RealTotalMan !== '' && RealTotalMan !== null && RealTotalMan !== '0'
        && RealTotalMachine !== '' && RealTotalMachine !== null && RealTotalMachine !== '0'
    ) {
        var RealTotal = parseFloat(RealTotalMaterial) + parseFloat(RealTotalMan) + parseFloat(RealTotalMachine);
        $('#RealTotal').val(RealTotal.toFixed(2));
    }

    var ExtraTotalMaterial = $('#ExtraTotalMaterial').val();
    var ExtraTotalMan = $('#ExtraTotalMan').val();
    var ExtraTotalMachine = $('#ExtraTotalMachine').val();

    if (ExtraTotalMaterial !== '' && ExtraTotalMaterial !== null
        && ExtraTotalMan !== '' && ExtraTotalMan !== null
        && ExtraTotalMachine !== '' && ExtraTotalMachine !== null
    ) {
        var ExtraTotal = parseFloat(ExtraTotalMaterial) + parseFloat(ExtraTotalMan) + parseFloat(ExtraTotalMachine);
        $('#ExtraTotal').val(ExtraTotal.toFixed(2));
    }
}

function changeRealMan() {
    var RealTotalMan = $('#RealTotalMan').val();
    if (RealTotalMan !== '' && RealTotalMan !== null) {
        var StandardTotalMan = $('#StandardTotalMan').val();
        var Extra = parseFloat(RealTotalMan) - parseFloat(StandardTotalMan);
        $('#ExtraTotalMan').val(Extra.toFixed(2));
    }
}

function changeRealMachine() {
    var RealTotalMachine = $('#RealTotalMachine').val();
    if (RealTotalMachine !== '' && RealTotalMachine !== null) {
        var StandardTotalMachine = $('#StandardTotalMachine').val();
        var Extra = parseFloat(RealTotalMachine) - parseFloat(StandardTotalMachine);
        $('#ExtraTotalMachine').val(Extra.toFixed(2));
    }
}
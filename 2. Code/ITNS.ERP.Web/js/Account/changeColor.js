'use strict';
$(start);

var currentHeaderBg= '';
var currentOptionsBg = '';
var currentBodyBg = '';

function start() {
    configColorpicker();
    $('#btnSave').click(save);
    $('#chkDefaultColors').click(defaultColors);
}

function configColorpicker() {
    var headerBg = readCookie("ITNS.ERP.headerBg");
    var optionsBg = readCookie("ITNS.ERP.optionsBg");
    var bodyBg = readCookie("ITNS.ERP.bodyBg");

    if (headerBg === null || headerBg === "") {
        headerBg = defaultHeaderBg;
    }

    if (optionsBg === null || optionsBg === "") {
        optionsBg = defaultOptionsBg;
    }


    if (bodyBg === null || bodyBg === "") {
        bodyBg = defaultBodyBg;
    }

    currentHeaderBg = headerBg;
    currentOptionsBg = optionsBg;
    currentBodyBg = bodyBg;

    $("#headerBgTxt").val(headerBg);
    $("#optionsBgTxt").val(optionsBg);
    $("#bodyBgTxt").val(bodyBg);

    $("#headerBg i").css('background-color', headerBg);
    $("#optionsBg i").css('background-color', optionsBg);
    $("#bodyBg i").css('background-color', bodyBg);

    $('.divColorpicker').colorpicker({
        format: 'auto'
    });
}

function save() {
    eraseCookie('ITNS.ERP.headerBg');
    eraseCookie('ITNS.ERP.optionsBg');
    eraseCookie('ITNS.ERP.bodyBg');
    createCookie('ITNS.ERP.headerBg', $('#headerBg i').css('background-color'), 365);
    createCookie('ITNS.ERP.optionsBg', $('#optionsBg i').css('background-color'), 365);
    createCookie('ITNS.ERP.bodyBg', $('#bodyBg i').css('background-color'), 365);
    document.location.reload();
}

function defaultColors() {
    var isChecked = $(this).is(':checked') ? true : false;
    if (isChecked) {
        $('#headerBgTxt').val(defaultHeaderBg);
        $('#optionsBgTxt').val(defaultOptionsBg);
        $('#bodyBgTxt').val(defaultBodyBg);
    }
    else {
        $("#headerBgTxt").val(currentHeaderBg);
        $("#optionsBgTxt").val(currentOptionsBg);
        $("#bodyBgTxt").val(currentBodyBg);
    }

    $("#headerBg i").css("background-color", $("#headerBgTxt").val());
    $("#optionsBg i").css("background-color", $("#optionsBgTxt").val());
    $("#bodyBg i").css("background-color", $("#bodyBgTxt").val());
}
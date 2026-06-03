//*********** CONFIGURATION ***********
'use strict';

$(globalStart);
$(document).on('select2:opening.disabled', ':disabled', function () { return false; });


function globalStart() {

    
    GetMenuByUser();
    ///configMenu();
    comboBox();
    integer();
    integerNegative();
    numeric();

    datepickerWeek();
    datepickerToday();
    datepicker_Month();
    datepicker_MonthTodayBefore();
    datepicker();
    bootstrapTable();
    //subMenu();
    $(".bootstrapTable").bootstrapTable().on('column-switch.bs.table', function (e, row) {
        hidencolum();
    });
    hidencolum();
    //customColors();
    card_collapse();
}
$.ajaxSetup({
    statusCode: {
        401: function () {
            window.location.reload();
        }
    }
});

function hidencolum() {
    if ($('.bootstrapTable').bootstrapTable("getHiddenColumns").length !== 0) {
        $(".ValColumnSwitch").removeClass('btn-default');
        $(".ValColumnSwitch").addClass('btn-warning');
    }
    else {
        $(".ValColumnSwitch").removeClass('btn-warning');
        $(".ValColumnSwitch").addClass('btn-default');
    }
}

function comboBox() {
    $(".comboBox").select2();
}

function integer() {
    $(".integer").forceInteger();
}

function integerNegative() {
    $('.integerNegative').forceIntegerNegative();
}

function numeric() {
    $(".numeric").forceNumeric();

}

function numericNegative() {
    $(".numericNegative").forceNumericNegative();
}

function configMenu() {
    $('#menu').mmenu({
        extensions: [
            'widescreen'
            ,'effect-menu-slide'
            ,'pagedim-black'
            ,'shadow-page'
            ,'shadow-panels'
            , "theme-dark"
        ]
        ,iconPanels: true
        ,navbar: {
            title: 'ERP'
        }
        , navbars: [
            {
                position: 'top'
                ,content: ["searchfield", "breadcrumbs"]
                ,height: 2
            }
        ]
        ,searchfield: {
            resultsPanel: true
        }
    });
    $('.mm-search input').attr('readonly', true).on('focus', function () {
        $(this).removeAttr('readonly');
    });
}

function subMenu() {
    $(".mm-next").addClass("mm-fullsubopen");
    $("#ulMenu").show();
}

function datepicker() {
    $('.input-group.date').datepicker({
        autoclose: true
        , language: Language
        ,format: 'yyyy-mm-dd'
    });
}

function datepickerToday() {
    var date = new Date();

    $('.input-group.date.today').datepicker({
        autoclose: true
        , language: Language
        ,format: 'yyyy-mm-dd'
    });

    $(".input-group.date.today").datepicker('setStartDate', date);
}

function datepicker_Month() {
    $('.input-group.date.month').datepicker({
        autoclose: true
        , language: Language
        ,format: 'yyyy-MM'
        ,minViewMode: 1
    });
}

function datepicker_MonthTodayBefore() {
    var date = new Date();

    $('.input-group.date.MonthTodayBefore').datepicker({
        autoclose: true
        , language: Language
        ,format: 'yyyy-mm-dd'
        ,minViewMode: 1
    });

    $(".input-group.date.MonthTodayBefore").datepicker('setEndDate', date);
} 
function datepickerWeek() {
    $('.input-group.date.week').datepicker({
        autoclose: true
        , language: Language
        ,format: 'yyyy-mm-dd'
        ,calendarWeeks: true
        ,minViewMode: 0
    }) ;
}

function bootstrapTable() {
    $(".bootstrapTable").bootstrapTable();
}

function priceSorter(a, b) {
    var aa = a.replace('$', '').replace('%', '').replace(/\,/g, '');
    var bb = b.replace('$', '').replace('%', '').replace(/\,/g, '');
    return aa - bb;
}

function changeLanguage(language) {
    var pathname = window.location.pathname;
    var href = "/Home/ChangeLanguage?Language=" + language + "&ReturnUrl=" + encodeURI(pathname);

    window.location.href = href;
}

function SaveLogDowload() {
    var pathname = window.location.pathname;
    var href = "/Base/SaveLogDowload";
     
    var request = $.ajax({
        url: href
        , method: "POST"
        , cache: false
        , data: {
            title: document.title 
        }
    });

    request.done(function (data) {
        
    });
    request.fail(function (jqXHR, textStatus) {
    });
}

//*********** UTILITIES ***********
jQuery.fn.forceInteger = function () {
    $(this).attr("onpaste", "return false");
    $(this).keydown(keydownHandler);
}

jQuery.fn.forceIntegerNegative = function () {
    $(this).attr("onpaste", "return false");
    $(this).keydown(keydownHandler);

    function keydownHandler(e) {

        var key = e.which || e.keyCode;

        if (!e.shiftKey && !e.altKey && !e.ctrlKey &&
            // numbers   
            key >= 48 && key <= 57 ||
            // Numeric keypad
            key >= 96 && key <= 105 ||
            // Backspace and Tab and Enter
            key == 8 || key == 9 || key == 13 ||
            // Home and End
            key == 35 || key == 36 ||
            // left and right arrows
            key == 37 || key == 39 ||
            // Del and Ins
            key == 46 || key == 45 ||
            //Negative
            key === 173 || key === 109 || key === 189)
            return true;

        return false;
    }
}

jQuery.fn.forceNumeric = function () {
    $(this).attr("onpaste", "return false");
    $(this).keydown(keyDownHandler);

    function keyDownHandler(e) {

        var key = e.which || e.keyCode;

        if (!e.shiftKey && !e.altKey && !e.ctrlKey &&
            // numbers   
            key >= 48 && key <= 57 ||
            // Numeric keypad
            key >= 96 && key <= 105 ||
            // comma, period and minus, . on keypad
            ((key === 190 || key === 188 || key === 109 || key === 110) && this.validity.valid/*!/\./g.test(value)*/) ||
            // Backspace and Tab and Enter
            key === 8 || key === 9 || key === 13 ||
            // Home and End
            key === 35 || key === 36 ||
            // left and right arrows
            key === 37 || key === 39 ||
            // Del and Ins
            key === 46 || key === 45)
            return true;

        return false;
    }
}

jQuery.fn.forceNumericNegative = function () {
    $(this).attr("onpaste", "return false");
    $(this).keydown(keyDownHandler);

    function keyDownHandler(e) {

        var key = e.which || e.keyCode;

        if (!e.shiftKey && !e.altKey && !e.ctrlKey &&
            // numbers   
            key >= 48 && key <= 57 ||
            // Numeric keypad
            key >= 96 && key <= 105 ||
            // comma, period and minus, . on keypad
            ((key === 190 || key === 188 || key === 109 || key === 110) && this.validity.valid/*!/\./g.test(value)*/) ||
            // Backspace and Tab and Enter
            key === 8 || key === 9 || key === 13 ||
            // Home and End
            key === 35 || key === 36 ||
            // left and right arrows
            key === 37 || key === 39 ||
            // Del and Ins
            key === 46 || key === 45 ||
            //Negative
            key === 173 || key === 109 || 189)
            return true;

        return false;
    }
}

function keydownHandler(e) {

    var key = e.which || e.keyCode;

    if (!e.shiftKey && !e.altKey && !e.ctrlKey &&
        // numbers   
        key >= 48 && key <= 57 ||
        // Numeric keypad
        key >= 96 && key <= 105 ||
        // Backspace and Tab and Enter
        key === 8 || key === 9 || key === 13 ||
        // Home and End
        key === 35 || key === 36 ||
        // left and right arrows
        key === 37 || key === 39 ||
        // Del and Ins
        key === 46 || key === 45)
        return true;

    return false;
}


//*********** Alert Modal ***********
function alertModal(title, message, titleIcon) {
    $("#alertSpan").remove();

    if (title !== null && title !== "")
        $("#AlertTitle").text(title);

    if (message !== null && message !== "")
        $("#alertMessage").text(message);

    if (titleIcon !== null && titleIcon !== "")
        $("#AlertTitle").append("<span id='alertSpan' style='width: 35px; height: 30px; float: left;'><i style='margin-top: 4px;' class='" + titleIcon + "'></i></span>")

    $("#alertModal").appendTo("body").modal("show");
}

function showModal(modalId) {
    $("#" + modalId).appendTo("body").modal("show");
}

function hideModal(modalId) {
    $("#" + modalId).modal("hide");
}

//**************Alert with Notify********************/
function Alert(text, type) {
    new Noty({
        type: type,
        layout: 'bottomRight',
        theme: 'sunset',
        text: text,
        timeout: 5000,
        closeWith: ['click', 'button'],
        animation: {
            open: 'noty_effects_open',
            close: 'noty_effects_close'
        },
        queue: 'global',
        modal: false
    }).show()
}


//*********** Loading ***********
function showLoading(text) {
    $("#textLoading").text(text);
    $("#isLoading").appendTo("body").show();
}

function hideLoading() {
    $("#isLoading").hide();
}
 

//*********** Move title to scroll  ***********
var fixmeTop = $('.fixme').offset().top;
var fixmeTop2 = 0;
if ($('.fixme2').length) {
   fixmeTop2 = $('.fixme2').offset().top;
}  
$(window).scroll(function () {                  

    var currentScroll = $(window).scrollTop();  

    if (currentScroll >= fixmeTop) {           
        $('.fixme').css({                       
            position: 'fixed',
            top: '0',
            left: '0',
            'z-index': '1000',
            'box-shadow': '0 2px 5px 0 rgba(0, 0, 0, 0.16), 0 2px 10px 0 rgba(0, 0, 0, 0.12)',
            width: '101%',
            padding: '1px'
        }); 
    } else {                                  
        $('.fixme').css({                     
            position: 'static',
            'box-shadow': 'none',
            width: '',
            padding: '1px'
        }); 
    }
    if (currentScroll >= fixmeTop2) {
  
        $('.fixme2').css({
            position: 'fixed',
            top: '42px',
            left: '0',
            'z-index': '1000',
            'box-shadow': '0 2px 5px 0 rgba(0, 0, 0, 0.16), 0 2px 10px 0 rgba(0, 0, 0, 0.12)',
            width: '101%',
            padding: '10px',
            background: 'white' 
        });
    } else { 
        $('.fixme2').css({
            position: 'static',
            'box-shadow': 'none',
            width: '',
            padding: '1px'
        });
    }

});


//*********** Json Exist ***********
function _isExist(json, value, keyVal) {
    let contains = false;
    $.each(json, function (index, valueRow) {
        contains = valueRow[keyVal] === value;
        if (contains == true)
            return false;
    });
    return contains;
}

function _isExistTwo(json, value, keyVal, value2, keyVal2) {
    let contains = false;
    let contains2 = false;
    $.each(json, function (index, valueRow) {
        contains = valueRow[keyVal] === value;
        contains2 = valueRow[keyVal2] === value2;
        if (contains == true && contains2 == true)
            return false;
    });
    if (contains == true && contains2 == true)
        return true;
    else
        return false
}


//*********** Generic Function ***********
$('label.requiredform').each(function () {

    if ($(this).css('display') !== 'none') {
        $('<span class="spanRed">*</span>').insertBefore(this);
    }
});

function logoutForm() {
    document.getElementById('logoutForm').submit();
}

function ChangeCForm() {
    document.getElementById('ChangeCForm').submit();
} 

$(".modal").on('show.bs.modal', function (e) {
    $(this).removeAttr('tabindex');
});

function customColors() {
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

    $(".headerBar").css('background-color', headerBg);
    $(".headerinfo").css('background-color', optionsBg);
    $("body").css('background-color', bodyBg);
    $("#perfilInfo").css({ 'background-color' : headerBg, 'border': 'solid 1px ' + headerBg});
    $("li.user-header").css('background-color', headerBg);
}

function priceFormatter(value) {
    return '$' + value.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
}

function toTrunc(value, length) {

    if (value.toString().includes('.')) {
        var param = value.split('');

        if (param[1].length >= length)
            return parseFloat(param[0] + "." + param[1].substring(0, length));
        else
            return parseFloat(param[0] + "." + param[1].substring(0, param[1].length));
    
    } else {
        return value.toFixed(4);
    }
  
}

//validacionde extensiones
//extension=la extension a validar
//array de extensiones permitidas
/* asi se obtiene el nombre del archivo
   var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);
 */

function validateImage(extension, extensions) {
    var valid = false;

    $.each(extensions, function (index, value) {
        if (extension.toLowerCase() === value) {
            valid = true;
            return false;
        }
    });
    return valid;
}

function downloadExcelIndex() {
    //e.preventDefault();
    try {
      
        if (urls.DownLoadReportIndex === null || urls.DownLoadReportIndex === undefined || urls.DownLoadReportIndex === "") {
            alertModal("Advertencia!", "Esta opción no se encuentra disponible en este apartado", 'fas fa-exclamation-triangle text-warning');
            return;
        }
    }
    catch (error) {
        alertModal("Advertencia!", "Esta opción no se encuentra disponible en este apartado", 'fas fa-exclamation-triangle text-warning');
        return;
    }


   


    var newUrl = urls.DownLoadReportIndex;
    var firts = true;

    var inputs = {};
    var inputsConfig = [];

    $('form').each(function () {
        if (this.id != "logoutForm") {
            $("#" + this.id).find(' select').each(function () {


                if (this.name != "" && this.name != "__RequestVerificationToken") {
                    var add = false;

                    if (inputsConfig.length === undefined || inputsConfig.length <= 0)
                        add = true;
                    else {
                        var exist = existKey(inputsConfig, this.name);
                        if (exist)
                            add = false;
                        else
                            add = true;
                    }



                    if (add) {
                        switch (this.type) {
                            case 'select-multiple':
                              
                                var valores = $("#" + this.name).val();

                               
                                inputs[this.name] = valores;

                               
                                if (valores && valores.length > 0) {
                                    valores.forEach(valor => {
                                        newUrl += (firts === true ? '?' : '&') + this.name + '=' + valor;
                                        firts = false;
                                    });
                                } else {
                                    newUrl += (firts === true ? '?' : '&') + this.name + '=';
                                    firts = false;
                                }

                                inputsConfig.push(this.name);
                                break;
                            case 'select-one':
                            case 'text':
                                inputs[this.name] = this.value;
                                newUrl += (firts == true ? '?' : '&') + this.name + '=' + (this.value == "" ? "" : this.value);
                                firts = false;
                                inputsConfig.push(this.name);
                                break;
                            case 'checkbox':
                                add = false;
                                var call1 = $('input[' + this.name + ']').is('');
                                console.log(call1);
                                inputsConfig.push(this.name);
                                break;
                            case 'radio':
                                var valueR = $('input[name=' + this.name + ']:checked').val()
                                newUrl += (firts === true ? '?' : '&') + this.name + '=' + (valueR === undefined ? "" : valueR);
                                inputs[this.name] = valueR;
                                firts = false;
                                inputsConfig.push(this.name);
                                break;
                            case 'hidden': //hidden no se lo llevava en bancos
                                inputs[this.name] = this.value;
                                newUrl += (firts === true ? '?' : '&') + this.name + '=' + (this.value === "" ? "" : this.value);
                                firts = false;
                                inputsConfig.push(this.name);
                                break;
                        }
                    } 
                }
            });
            $("#" + this.id + " :input").each(function () {
                

                if (this.name != "" && this.name != "__RequestVerificationToken") {
                    var add = false;

                    if (inputsConfig.length === undefined || inputsConfig.length <= 0)
                        add = true;
                    else {
                        var exist = existKey(inputsConfig, this.name);
                        if (exist)
                            add = false;
                        else
                            add = true;
                    }

                    

                    if (add) {
                        switch (this.type) {
                            case 'select-one':
                            case 'text':
                                inputs[this.name] = this.value;
                                newUrl += (firts == true ? '?' : '&') + this.name + '=' + (this.value == "" ? "" : this.value);
                                firts = false;
                                inputsConfig.push(this.name);
                                break;
                            case 'checkbox':
                                add = false;
                                var call1 = $('input[' + this.name + ']').is('');
                                console.log(call1);
                                inputsConfig.push(this.name);
                                break;
                            case 'radio':
                                var valueR = $('input[name=' + this.name + ']:checked').val()
                                newUrl += (firts === true ? '?' : '&') + this.name + '=' +( valueR === undefined ? "" : valueR);
                                inputs[this.name] = valueR;
                                firts = false;
                                inputsConfig.push(this.name);
                                break;
                            case 'hidden': //hidden no se lo llevava en bancos
                                inputs[this.name] = this.value;
                                newUrl += (firts === true ? '?' : '&') + this.name + '=' + (this.value === "" ? "" : this.value);
                                firts = false;
                                inputsConfig.push(this.name);
                                break;
                        }
                    } else {
                    
                    }
                    
                }
            });
             
        }

    });


   window.open(newUrl, '_blank');
}       

function existKey(arr, value) {
    

    for (var i = 0; i < arr.length; i++) {
        var name = arr[i];
        if (name == value)
            return true;
    }
    return false;
}


function getToken() {
    let token = $('input[name="__RequestVerificationToken"]').val();
    return token;
}

///validaciones 

const validateRequired = value => (value === '' || value === undefined || value === null || value.length===0) ? false : true;

const validateEmail = (email) => {
    return email.match(/^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/);
};
const validatePhone = (phone) => {
    return phone.match(/^\d{10}$/);
};

const validateBetween = (length, min, max) => length < min || length > max ? false : true;
const validateminLength = (length, min) => (length < min);
const validatemaxLength = (length, max) => (length > max);

function validateInputs(inputs) {
    //let inputs = $('.clase_div_frm :input');
    //let inputs = $('.id_div_fmr :input');
    let validGral = true;
    $.each(inputs, function (i, input) {


        let validInput = true;
        let textError = "";
        let valInput = $(input).val();
        let isRequired = input.required === true;

        if ($(input).is(':hidden')) {
            return;
        }

        if (isRequired) {
            if (!validateRequired(valInput)) {
                validInput = false;
                validGral = false;
                textError = labels.Required;
            }
        }

      

        if (validInput && isRequired) {
            switch (input.type) {
                case 'email':
                    if (!validateEmail(valInput)) {

                        validInput = false;
                        validGral = false;
                        textError = labels.EmailInvalid;
                    }
                    break;
                case 'tel':
                    if (!validatePhone(valInput)) {
                        validInput = false;
                        validGral = false;
                        textError = labels.PhoneNumber + " " + labels.Invalid;
                    }
                    break;
                case 'number':
                    let min = input.min;
                    if (min !== undefined && min !== null && min !== "") {
                        min = parseFloat(min);
                        if (min > 0) {

                            if (parseFloat(valInput) <= 0) {
                                validInput = false;
                                validGral = false;
                                textError = labels.GreaterThan + " " + min;
                            } else {
                                if (parseFloat(valInput) < min) {
                                    validInput = false;
                                    validGral = false;
                                    textError = labels.GreaterThan + " " + min;
                                }
                            }
                        }


                    }

                    break;
                case 'text':
                    let minlength = input.minLength;
                    let maxlength = input.maxLength;

                  

                    if (minlength !== undefined && minlength !== null && minlength !== "" && minlength != -1 && maxlength !== undefined && maxlength !== null && maxlength !== "") {

                        //var abc = validateBetween(valInput.length, minlength, maxlength);
                        if (validateBetween(valInput.length, minlength, maxlength)===false) {
                            validInput = false;
                            validGral = false;
                            textError = labels.TheLengthMustBeEqualTo + " " + minlength + "- " + maxlength;
                        }
                    } else {

                       
                    }
                    break;
                //case 'file':

                //    break;
            }
        }

        if (!validInput) {
            $(input).addClass('input-validation-error');
            $(input).parent()
                .find("span[data-valmsg-for]")
                .removeClass("field-validation-valid")
                .addClass("field-validation-error")
                .text(textError);
        } else {
            $(input).removeClass('input-validation-error');
            $(input).parent()
                .find("span[data-valmsg-for]")
                .removeClass("field-validation-error")
                .addClass("field-validation-valid")
                .text("");
        }

    });

    return validGral;

}

function validar_dos_campos(campo_1, campo_2) {
    var result = true;
    $("#" + campo_1).removeClass("border border-danger");
    $("#" + campo_2).removeClass("border border-danger");
    var valor_1 = $("#" + campo_1).val().trim();
    var valor_2 = $("#" + campo_2).val().trim();
    if (valor_1 != valor_2) {
        result = false;
        $("#" + campo_1).addClass("border border-danger");
        $("#" + campo_2).addClass("border border-danger");
    }
    return result;
}

function validar_campo(campo_1) {
    var result = true;
    $("#" + campo_1).removeClass("border border-danger");
    var valor_1 = $("#" + campo_1).val().trim();
    if (valor_1.length==0) {
        result = false;
        $("#" + campo_1).addClass("border border-danger");
    }
    return result;
}

function GetMenuByUser() {
    let UserId = dataMenu.UserId;

    if (UserId === "" || UserId === null)
        return;

    $('#menu').html('');
    $.ajax({
        method: "GET",
        url: urlMenu.GetMenu,
        data: { UserId},
        cache: true
    }).done(function (data) {
        $('#menu').html(data);
        configMenu();
        subMenu();
    }).fail(function () {
        console.info("Algo salió mal");
    });

    
   
}

$("input[type=file]").change(function () {
    $.each(this.files, function (index, value) {
        name += value.name + "; "; 
        let fileSize = value.size;//Bytes
        let maxMbImg = 5000000;///5 mb
        if (fileSize > maxMbImg) { 
            $(this).val(null); 
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "Archivo: "+ value.name+" Rebasa el peso permitido(5MB)",
                timer: 5000,
            });
            hideLoading();
            return;
        }
    });
})

function formatCurrency(number, currency) {
    return currency + number.toFixed(2).replace(/(\d)(?=(\d{3})+\.)/g, '$1,');
}

function card_collapse() {
    var cards = document.querySelectorAll('.card-collapse');
    for (let index = 0; index < cards.length; index++) {
        const element = cards[index];
        if (element == undefined) return;

        var card_header = element.querySelector('.card-header');
        var card_body = element.querySelector('.card-body');

        if (card_header == undefined) return;
        if (card_body == undefined) return;

        var collapse = document.createElement("div");

        card_header.style.cursor = "pointer";
        card_header.setAttribute("data-toggle", "collapse");
        card_header.setAttribute("data-target", "#CollapseFilters_" + index);
        card_header.setAttribute("aria-expanded", "false");
        card_header.classList.add("collapsed");

        collapse.setAttribute("class", "collapse");
        collapse.setAttribute("id", "CollapseFilters_" + index);
        collapse.innerHTML = card_body.outerHTML;

        element.removeChild(card_body);
        element.appendChild(collapse);
    }
}

function redondearDosDecimales(num) {
    return Math.round(num * 100) / 100;
}

function beep(frequency = "3020", type = "square", volume = 0.8, duration = "900") {
    let audioCtx = new (window.AudioContext || window.webkitAudioContext)();
    //let frequency = "3020";
    //let  type = 'square';
    //let volume = 0.8;
    //let duration = "900"

    var oscillator = audioCtx.createOscillator();
    var gainNode = audioCtx.createGain();

    oscillator.connect(gainNode);
    gainNode.connect(audioCtx.destination);

    gainNode.gain.value = volume;
    oscillator.frequency.value = frequency;
    oscillator.type = type;

    oscillator.start();

    setTimeout(
        function () {
            oscillator.stop();
        },
        duration
    );
};

function convertirFechaGS1(fechaStr) {
    const año = 2000 + parseInt(fechaStr.substring(0, 2), 10);
    const mes = parseInt(fechaStr.substring(2, 4), 10) - 1; // JavaScript usa 0-index para meses
    const dia = parseInt(fechaStr.substring(4, 6), 10);
    return new Date(año, mes, dia);
}

const Toast = Swal.mixin({
    toast: true,
    position: 'top-end',
    showConfirmButton: false,
    timer: 3000,
    timerProgressBar: true,
    didOpen: (toast) => {
        toast.onmouseenter = Swal.stopTimer;
        toast.onmouseleave = Swal.resumeTimer;
    }
});
// Use it like this:
//Toast.fire({
//    icon: 'success',
//    title: 'Message sent successfully'
//});

 function GetConversionUOM(base_UOMCode, convertTo_UOMCode) {
    let token = getToken();
    return new Promise((resolve, reject) => {
        var request = $.ajax({
            url: urlMenu._GetConversionUOm
            , method: 'POST'
            , data: {
                __RequestVerificationToken: token,
                base_UOM_Code: base_UOMCode,
                convertTo_UOM_Code: convertTo_UOMCode
            }
            , cache: false
        });
        request.done(function (data) {
            resolve(data);
        });
        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
        });
    });
   


}
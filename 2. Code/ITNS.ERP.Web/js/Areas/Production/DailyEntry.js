"use strict";

var $tbody = $('#dtTIRs tbody');

$(start);

function start() {
    $('#Date').change(changeDate);
    $('#Machine').change(changeMachine); 
    $('#btnSave').click(save);
    

    configDate();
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
    var startDate = getMonday(d);
    var endDate = new Date(d.getFullYear(), d.getMonth(), d.getDate());

    if (dataValues.Action !== 'DailyEntryTIRAdmin') {
        $('.input-group.week').datepicker({
            autoclose: true
            , language: Language
            ,format: 'yyyy-mm-dd'
            ,calendarWeeks: true
            ,minViewMode: 0
            ,daysOfWeekDisabled: [0]
        });

        $(".input-group.date.week").datepicker('setStartDate', startDate);
        $(".input-group.date.week").datepicker('setEndDate', endDate);
    }
    else {
        $('.input-group.week').datepicker({
            autoclose: true
            , language: Language
            ,format: 'yyyy-mm-dd'
            ,calendarWeeks: true
            ,minViewMode: 0
            ,daysOfWeekDisabled: [0]
        });

        $(".input-group.date.week").datepicker('setEndDate', endDate);
    }
}

function getMonday(d) {
    d = new Date(d);
    var day = d.getDay(),
        diff = d.getDate() - day + (day === 0 ? -6 : 1);
    return new Date(d.setDate(diff));
}

function changeDate() {
    var model = {
        Date: $('#Date').val()
        ,Action: dataValues.Action
    };

    $('#Machine').html('');
    $tbody.html('');

    if (model.Date !== null && model.Date !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.machinesForWeek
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

            $('#Machine').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data.Machines, function (i, item) {
                $('#Machine').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));
            });

            var title = 'TIRs: ' + data.title;
            $('#cartTitle').text(title);

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function changeMachine() {
    var date = $('#Date').val();
    var machine = $('#Machine').val();
    $tbody.html('');

    if (date !== null && date !== '' && machine !== null && machine !== '') {
        showLoading(labels.processing);

        var model = {
            Date: date
            ,Machine: machine
            ,Action: dataValues.Action
        };

        var request = $.ajax({
            url: urls.tIRForWeekMachine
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

            $tbody.append(data);
            $(".integer").forceInteger();
            $(".numeric").forceNumeric();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function previewFiles(lst_File, lst_Img, Id) {        
    $('#carousel_body').html('');
    
          
        var imagen = "";
        if (lst_Img != "") {

            var carouselBody = "";
            var imgFirts = true;
            

            $.each(JSON.parse(lst_Img), function (index, img) {
                
                if (imgFirts)
                    carouselBody += '<div class="carousel-item active">';
                else
                    carouselBody += '<div class="carousel-item">';
                imgFirts = false;
                // img.replace('~', '')
                
                carouselBody += '<img src="' + dataValues.PatFiles.replace('~','') + '/' + Id + '/' + img + '" class="d-block w-100" alt = "...">';
                carouselBody += '</div> ';

            });

            $('#carousel_body').append(carouselBody);
            $('.carousel-item');

        }

    $('#ShowImages').appendTo('body').modal("show");

    if (lst_File != "[]") {

        window.location = urls.dowloadFiles + '?Id=' + Id;

        //var request = $.ajax({
        //    url: urls.dowloadFiles
        //    , method: "GET"
        //    , cache: false
        //    , data: {
        //        Id: Id
        //    }
        //});

        //request.done(function (data) {
        //    if (data === 0) {
        //        alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
        //        hideLoading();
        //        return;
        //    }

          

        //    hideLoading();
        //});

        //request.fail(function (jqXHR, textStatus) {
        //    hideLoading();
        //    alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        //});
        
        
    }
    
}
    




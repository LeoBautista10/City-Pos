 

$(start);

function start() {

    switch (labels.Action) {
        case "Create":
            break;
        case "Detail":
            $('#btnSave').hide();
            $('#LogisticsForm :input').prop('disabled', true);
            $('#Date_Delivery :input').prop('disabled', true);
            $('.pdfSee').prop('disabled', false);
            $('.Completed').prop('disabled', false);
            break; 
    } 
    $("#PurchaseOrderId").change();
    $("#TypeLogisticId").change();
    $('.deleteLogisticDes').click(deleteLogisticDes);

    if (labels.FromCalendar == "True")
    {
        $('#PurchaseOrderId').prop('disabled', true); 
    }

    $('#National_Terr_true').change();
    $('#ProblemIMP_true').change();
    $('#Week_0').change();
    $('#ETAWeek_0').change();
    $('#OR_CountryId_FK').change(OR_changeCountry);
    $('#OR_StateId_FK').change(OR_changeState);
    $('#DES_CountryId_FK').change(DES_changeCountry);
    $('#DES_StateId_FK').change(DES_changeState);
    $('#OR_WarehouseId_FK').change(OR_changeWarHouse);

    OR_changeCountry();
    DES_changeCountry();
}
 
$('#ETAWeek_0,#ETAWeek_1').change(function () {
    if ($('#ETAWeek_1').is(':checked')) {
        $('.div_ETAWeek').show();
    }
    else {
        $('.div_ETAWeek').hide();
    }
});

$('#Week_0,#Week_1').change(function () {
    if ($('#Week_1').is(':checked')) {
        $('.div_Week').show(); 
    }
    else {
        $('.div_Week').hide(); 
    }
});

$("#TypeLogisticId").change(function () {
    if ($("#TypeLogisticId").val() == "2") {
        $(".div_LogisticMAR").show();
    }
    else {
        $(".div_LogisticMAR").hide();
    }

    if (data.Action == "Create") {
        if ($("#TypeLogisticId").val() != "" && $("#TypeLogisticId").val() != null) {
            GetTLDays($("#TypeLogisticId").val());
        }
    }
})
 
$("#PurchaseOrderId").change(function () {
    if ($('#PurchaseOrderId').val() != "") {
        var model = {
            Id: $('#PurchaseOrderId').val() 
        };
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetDatePO
            , method: 'POST'
            , cache: false
            , data: model
        });

        request.done(function (data) {
            if (data === 0 || data === "") {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }
            else {
                var res = data.date.split("-");
                if (labels.Action === "Create") {
                    var Dates = new Date(parseInt(res[0]), parseInt(res[1]) - 1, parseInt(res[2]));
                    //var ETADate = $('#ETADate').val(); 
                    //if (data.date != ETADate) {
                    //    $('#ETADate').val(ETADate);
                    //    $('#ETADate').datepicker({
                    //        autoclose: true
                    //        , language: 'es'
                    //        , format: 'yyyy-mm-dd'
                    //        , startDate: $('#ETDDate').val()

                    //    }).datepicker("setDate", ETADate);
                    //}
                    //else {
                    //    $('#ETADate').val(data.date);
                    //    $('#ETADate').datepicker({
                    //        autoclose: true
                    //        , language: 'es'
                    //        , format: 'yyyy-mm-dd'
                    //        , startDate: $('#ETDDate').val()

                    //    }).datepicker("setDate", data.date);
                    //}

                    if (data.ETD_W) {
                        $("#Week_1").prop("checked", true).change();
                        $('#ETD_WS').val(data.ETD_S);
                        $('#ETDDate').val(data.ETD_E);

                    }
                    //if (data.ETA_W) {
                    //    $("#ETAWeek_1").prop("checked", true).change();
                    //    $('#ETA_WS').val(data.ETA_S);
                    //    $('#ETADate').val(data.ETA_E);
                    //}

                    if (data.ArticleService == false) {
                        $('#Provider').val(data.Provider);
                        $('#Cost').val(data.Total);
                        $("#National_Terr_true").prop("checked", true).change();
                    }
                    else {
                        $('#Provider').val('');
                        $('#Cost').val('0');
                        $("#National_Terr_false").prop("checked", true).change();
                    }
                }
                if (data.CB_Val == 1) {
                    $('.CustomBroker').show();
                    $('#CustomBrokerId').html('');
                    $.each(data.CB, function (i, item) {
                        $('#CustomBrokerId').append($('<option>', {
                            value: item.Value
                            , text: item.Text
                        }));
                    });
                    $('#CustomBrokerId').val(data.CBId).trigger("change"); 
                }
                else {

                    $('#TypeLogisticId').html('');
                    $.each(data.getL, function (i, item) {
                        $('#TypeLogisticId').append($('<option>', {
                            value: item.Value
                            , text: item.Text
                        }));
                    });
                    $('#TypeLogisticId').change();
                    $('.CustomBroker').hide();
                }  
            } 
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
});
 
$("#CustomBrokerId").change(function () {
    if ($('#CustomBrokerId').val() != "") {
        var model = {
            Id: $('#CustomBrokerId').val() 
        };
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetDateCB
            , method: 'POST'
            , cache: false
            , data: model
        });

        request.done(function (data) {
            if (data === 0 || data === "") {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }
            else {
                $('#TypeLogisticId').html('');
                $.each(data.getL, function (i, item) {
                    $('#TypeLogisticId').append($('<option>', {
                        value: item.Value
                        , text: item.Text
                    }));
                });
                $('#TypeLogisticId').change();
            }
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
});

//$("#ETDDate").change(function () {

//    var ETDDate = new Date($('#ETDDate').val());
//    var ETADate = new Date($('#ETADate').val());
//    var NETDDate = new Date(ETDDate.setDate(ETDDate.getDate() + 1));
//    if (ETDDate > ETADate) {
//        $('#ETADate').datepicker({
//            autoclose: true
//            , language: 'es'
//            , format: 'yyyy-mm-dd'
//        }).datepicker('setStartDate', NETDDate).datepicker("setDate", $('#ETDDate').val());
//        $('#ETADate').val($('#ETDDate').val());
//    }
//    else {
//        $('#ETADate').datepicker({
//            autoclose: true
//            , language: 'es'
//            , format: 'yyyy-mm-dd'
//        }).datepicker('setStartDate', NETDDate).datepicker("setDate", $('#ETADate').val());

//    }

//}); 

function DeleteFile(Id) {
    $("#FileID").val(Id);
    $('#MAuthorize').appendTo("body").modal("show");
}

$("#btnAuthorize").click(function () { 
    showLoading(labels.processing); 
    var model = {
        Id: $("#FileID").val() 
    }; 
    var request = $.ajax({
        url: urls.DelteFile
         , method: "POST"
        , data: model
        , cache: false
    });
    request.done(function (data) {
        if (data) {
            location.reload(true);
        }
        else {
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        }
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
});  

function CompleteLoad(Id) {
    showLoading(labels.processing);
    var model = {
        Id: Id
    };
    var request = $.ajax({
        url: urls.CompleteLoad
        , method: "POST"
        , data: model
        , cache: false
    });
    request.done(function (data) {
        if (data) {
            location.reload(true);
        }
        else {
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        }
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
} 

function OR_changeCountry() {
    $('#OR_StateId_FK').html('');
    $('#OR_CityId_FK').html('');

    var country = $('#OR_CountryId_FK').val();
    if (country !== null && country !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetStatesForCountry
            , method: 'POST'
            , data: { country: country }
            , cache: false
        });

        request.done(function (data) {
            $('#OR_StateId_FK').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#OR_StateId_FK').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.OR_StateId_FK != 0)
                $("#OR_StateId_FK").val(ids.OR_StateId_FK).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }


}

function OR_changeState() {
    $('#OR_CityId_FK').html('');

    var country = $('#OR_CountryId_FK').val();
    var state = $('#OR_StateId_FK').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $('#OR_CityId_FK').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#OR_CityId_FK').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            }); 
            if (ids.OR_CityId_FK != 0)
                $('#OR_CityId_FK').val(ids.OR_CityId_FK).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
} 

function DES_changeCountry() {
    $('#DES_StateId_FK').html('');
    $('#DES_CityId_FK').html('');

    var country = $('#DES_CountryId_FK').val();
    if (country !== null && country !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetStatesForCountry
            , method: 'POST'
            , data: { country: country }
            , cache: false
        });

        request.done(function (data) {
            $('#DES_StateId_FK').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#DES_StateId_FK').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.DES_StateId_FK != 0)
                $("#DES_StateId_FK").val(ids.DES_StateId_FK).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }


}

function DES_changeState() {
    $('#DES_CityId_FK').html('');

    var country = $('#DES_CountryId_FK').val();
    var state = $('#DES_StateId_FK').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $('#DES_CityId_FK').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#DES_CityId_FK').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });
            if (ids.DES_CityId_FK != 0)
                $('#DES_CityId_FK').val(ids.DES_CityId_FK).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}
 
function OR_changeWarHouse() {

    if (labels.Action === "Create") {
        $('#OR_StateId_FK').html('');
        $('#OR_CityId_FK').html('');
        var Warehouse = $('#OR_WarehouseId_FK').val();
        if (Warehouse !== null && Warehouse !== '') {
            showLoading(labels.processing);

            var request = $.ajax({
                url: urls.GetDirectionForWarehouse
                , method: 'POST'
                , data: { Warehouse: Warehouse }
                , cache: false
            });

            request.done(function (data) {

                if (data.StateId != 0)
                    ids.OR_StateId_FK = data.StateId 
                if (data.CityId != 0)
                    ids.OR_CityId_FK = data.CityId
                if (data.CountrtyId != 0)
                    $("#OR_CountryId_FK").val(data.CountrtyId).change();
                 
                $("#OR_Street").val(data.Street);
                $("#OR_OutdoorNumber").val(data.OutdoorNumber);
                $("#OR_InteriorNumber").val(data.InteriorNumber);
                $("#OR_ReferenceStreet").val(data.ReferenceStreet);
                $("#OR_Colony").val(data.Colony);
                $("#OR_PostalCode").val(data.PostalCode);

                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
            });
        } 
    }
}

$("#btnAddDestiny").click(function () {
    $('#DES_CountryId_FK').val("").change();
    $('#DES_StateId_FK').val("").change();
    $('#DES_CityId_FK').val("").change(); 

    $('#DES_Street').val("");
    $('#DES_OutdoorNumber').val("");
    $('#DES_InteriorNumber').val("");
    $('#DES_ReferenceStreet').val("");
    $('#DES_Colony').val("");
    $('#DES_PostalCode').val("");
    $('#PikingList').val("").change();
    $('#Transfer').val("").change();
    $('#SaleList').val("").change(); 
    $('#MaddDestiny').appendTo("body").modal("show");
    SPT();
    $('#IsWarehouse_1').change();
});
 
$("#btn_addDestiny").click(function () {
    $('#MaddDestiny').modal("hide");

    
    var CountryId = $('#DES_CountryId_FK').val();
    var StateId = $('#DES_StateId_FK').val();
    var CityId = $('#DES_CityId_FK').val();
    var Country = $('#DES_CountryId_FK option:selected').text();
    var State = $('#DES_StateId_FK option:selected').text();
    var City = $('#DES_CityId_FK option:selected').text();

    var Street = $('#DES_Street').val();
    var OutdoorNumber = $('#DES_OutdoorNumber').val();
    var InteriorNumber = $('#DES_InteriorNumber').val();
    var ReferenceStreet = $('#DES_ReferenceStreet').val();
    var Colony = $('#DES_Colony').val();
    var PostalCode = $('#DES_PostalCode').val();
    var IsWarehouse =0;
    var PikingList = [];
    var Transfer = [];
    var PikingListS = "";
    var TransferS = "";
    var SaleList = [];
    var SaleListS = "";

    $.each($('#PikingList option:selected'), function (a, b) { 
        PikingList.push(parseInt($(this).val()));
        PikingListS += $(this).text() + " ";
    });
    $.each($('#Transfer option:selected'), function (a, b) {
        Transfer.push(parseInt($(this).val()));
        TransferS += $(this).text() + " ";
    });
    $.each($('#SaleList option:selected'), function (a, b) {
        SaleList.push(parseInt($(this).val()));
        SaleListS += $(this).text() + " ";
    });

    var tbody = $('#dtLogisticDes tbody');
    var index = tbody.children().length;
    var html = htmlToAddLogisticDes(index, 0, CountryId, StateId, CityId, Country, State, City,
        Street, OutdoorNumber, InteriorNumber, ReferenceStreet,
        Colony, PostalCode, IsWarehouse, JSON.stringify(PikingList), JSON.stringify(Transfer), PikingListS, TransferS, SaleListS, JSON.stringify(SaleList)
    );

    $(html).appendTo(tbody); 

});

function htmlToAddLogisticDes(index, Id, CountryId, StateId, CityId, Country, State, City,
    Street, OutdoorNumber, InteriorNumber, ReferenceStreet,
    Colony, PostalCode, IsWarehouse, PikingList, Transfer, PikingListS, TransferS, SaleListS, SaleList
) {
    var html = '';
    html += '<tr>';
    html += '<td>';
    html += '<button type="button" class="btn btn-outline-danger btn-xs " onclick="deleteLogisticDes(this)" title="' + labels.Delete + '" >';
    html += '<i class="far fa-trash-alt"></i></button>';
    html += '</td>';
    html += '<td>';
    html += '<input type="hidden" name="LogDestiny[' + index + '].Id" value="' + Id + '" />';
    html += '<input type="hidden" name="LogDestiny[' + index + '].DES_Country" value="' + Country + '" />';
    html += '<input type="hidden" name="LogDestiny[' + index + '].DES_CountryId_FK" value="' + CountryId + '"/>';
    html += Country + '</td>';
    html += '<td><input type="hidden" name="LogDestiny[' + index + '].DES_StateId_FK" value="' + StateId + '" />';
    html += '<input type="hidden" name="LogDestiny[' + index + '].DES_State" value="' + State + '" />';
    html += State + '</td>';
    html += '<td><input type="hidden" name="LogDestiny[' + index + '].DES_CityId_FK" value="' + CityId + '" />';
    html += '<input type="hidden" name="LogDestiny[' + index + '].DES_City" value="' + City + '" />';
    html += City + '</td>';
    html += '<td><input type="hidden" name="LogDestiny[' + index + '].DES_Street" value="' + Street + '" />';
    html += Street + '</td>';
    html += '<td><input type="hidden" name="LogDestiny[' + index + '].DES_OutdoorNumber" value="' + OutdoorNumber + '" />';
    html += OutdoorNumber + '</td>';
    html += '<td><input type="hidden" name="LogDestiny[' + index + '].DES_InteriorNumber" value="' + InteriorNumber + '" />';
    html += InteriorNumber + '</td>';
    html += '<td><input type="hidden" name="LogDestiny[' + index + '].DES_ReferenceStreet" value="' + ReferenceStreet + '" />';
    html += ReferenceStreet + '</td>';
    html += '<td><input type="hidden" name="LogDestiny[' + index + '].DES_Colony" value="' + Colony + '" />';
    html += Colony + '</td>';
    html += '<td><input type="hidden" name="LogDestiny[' + index + '].DES_PostalCode" value="' + PostalCode + '" />';
    html += PostalCode + '</td>';
    html += '<td><input type="hidden" name="LogDestiny[' + index + '].JsonPikingList" value="' + PikingList + '" />';
    html += '<input type="hidden" name="LogDestiny[' + index + '].DES_PikingListS" value="' + PikingListS + '" />';
    html += PikingListS  + '</td>';
    html += '<td><input type="hidden" name="LogDestiny[' + index + '].JsonTransfer" value="' + Transfer + '" />';
    html += '<input type="hidden" name="LogDestiny[' + index + '].DES_TransferS" value="' + TransferS + '" />';
    html += TransferS + '</td>';
    html += '<td><input type="hidden" name="LogDestiny[' + index + '].JsonSaleList" value="' + SaleList + '" />';
    html += '<input type="hidden" name="LogDestiny[' + index + '].DES_SaleListS" value="' + SaleListS + '" />';
    html += SaleListS + '</td>'; 
    html += '</tr>';

    return html;

}

function deleteLogisticDes(e) {
     
    e.closest("tr").remove();

    updateIndexTableLogisticDes();
}
 
function updateIndexTableLogisticDes() {
    var index = 0;
    var tbody = $("#dtLogisticDes tbody tr");

    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
        index++;
    });
}
 
$('#IsWarehouse_1,#IsWarehouse_2,#IsWarehouse_3').change(function () {
    if ($('#IsWarehouse_1').is(':checked')) {
        $('.Transfer').show();
        $('.PikingList').hide();
        $('.Sale').hide();
    }
    else if ($('#IsWarehouse_2').is(':checked')) {
        $('.Transfer').hide();
        $('.PikingList').show();
        $('.Sale').hide();
    }
    else if ($('#IsWarehouse_3').is(':checked')) {
        $('.Transfer').hide();
        $('.PikingList').hide();
        $('.Sale').show();
    }
});


function GetTLDays(Id) {
    showLoading(labels.processing);
    var model = {
        Id: Id
    };
    var request = $.ajax({
        url: urls.GetTLDays
        , method: "POST"
        , data: model
        , cache: false
    });
    request.done(function (data) {
        if (data != 0) {



            $("#ETAWeek_1").prop("checked", true);
            $("#ETAWeek_1").change();

            var ETD_WS = $('#ETD_WS').val();
            var fechaETD_WS = new Date(ETD_WS) ; 
            fechaETD_WS.setDate(fechaETD_WS.getDate() + data+1)

            var ETDDate = $('#ETDDate').val();
            var fechaETDDate = new Date(ETDDate);
            fechaETDDate.setDate(fechaETDDate.getDate() + data+1) 
             
            $('#ETA_WS').datepicker({
                autoclose: true
                , language: Language
                , format: 'yyyy-mm-dd'
                , startDate: ETD_WS

            }).datepicker("setDate", fechaETD_WS);
            $('#ETA_WS').val(formatearFechaYYYYMMDD(fechaETD_WS));

            $('#ETADate').datepicker({
                autoclose: true
                , language: Language 
                , format: 'yyyy-mm-dd'
                , startDate: ETDDate 

            }).datepicker("setDate", fechaETDDate);
            $('#ETADate').val(formatearFechaYYYYMMDD(fechaETDDate));

        } 
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

    function formatearFechaYYYYMMDD(fechaStr) {
        var fecha = new Date(fechaStr);

        var yyyy = fecha.getFullYear();
        var mm = String(fecha.getMonth() + 1).padStart(2, '0'); // meses empiezan en 0
        var dd = String(fecha.getDate()).padStart(2, '0');

        return yyyy + '-' + mm + '-' + dd;
    }
}


'use stric';
$(start);
var readOnlyEditor = false;
function start() {


    $('.DisabledRow :input').prop('disabled', true);
    $('.retention_value').hide("slow");

    switch (ids.action) {
        case "NewPickingWithoutItems":
            $('.infoReadOnly :input').prop('disabled', true);
            //$('.QuantityPinkingListTbl').prop('disabled', false);
            $('#CustomerShipToId').prop('disabled', true);
            $('#PiL_Observations').prop('disabled', false);
            $('#ProjectSale_InternalObservations').prop('disabled', false);
            $('#ProjectSale_Terms').prop('disabled', false);
            $('.ObservationPickingListItem').prop('disabled', false);
            $('.btnOpen').prop('disabled', false);
            $('.btndatePick').prop('disabled', false);
            $('.Dpickingdate').prop('disabled', false);
            $('.Import').prop('disabled', false);
            $('.Percentage').prop('disabled', false);
            $('.DisabledRow :input').prop('disabled', true);
            $('.Retention').prop('disabled', false);
            $('#TaxeId').prop('disabled', false);
            $('.btnAddUploadDirect').prop('disabled', false);
            readOnlyEditor = false;
            break;
        case "Cancel":
        case "Detail":
            $('.infoReadOnly :input').prop('disabled', true);
            readOnlyEditor = true;
            $('#btnSave').prop('disabled', true);
            $('#btnSave').hide();
            break;
        case "AuthorizationProject":
            $('.infoReadOnly :input').prop('disabled', true);
            readOnlyEditor = true;
            break;
        case "EditPickingProject":
            $('#CustomerId').prop('disabled', true);
            $('#CustomerShipToId').prop('disabled', true);
            $('#WHS_WarehouseId').prop('disabled', true);
            $('#IncotermId').prop('disabled', true);
            $('#RequestOffer').prop('disabled', true);
            $('#ProjectName').prop('disabled', true);
            $('.Import').prop('disabled', false);
           // $('.Percentage').prop('disabled', false);
            $('.DisabledRowEdit :input').prop('disabled', true); 
            $('#Retention').prop('disabled', false);
            $('.btnAddUploadDirect').prop('disabled', false);
            readOnlyEditor = false;
            break;
        case "ClonePickingProject":
            $('.infoReadOnly :input').prop('disabled', true);
            //$('.QuantityPinkingListTbl').prop('disabled', false);
            $('#CustomerShipToId').prop('disabled', true);
            $('#PiL_Observations').prop('disabled', false);
            $('#ProjectSale_InternalObservations').prop('disabled', false);
            $('#ProjectSale_Terms').prop('disabled', false);
            $('.ObservationPickingListItem').prop('disabled', false);
            $('.btnOpen').prop('disabled', false);
            $('.btndatePick').prop('disabled', false);
            $('.Dpickingdate').prop('disabled', false);
            $('.Import').prop('disabled', false);
            $('.Percentage').prop('disabled', false);
            $('.DisabledRow :input').prop('disabled', true);
            $('.Retention').prop('disabled', false);
            $('#TaxeId').prop('disabled', false);
            $('.btnAddUploadDirect').prop('disabled', false);
            readOnlyEditor = false;
            break;
        case "CancelEstimateReject":
        case "CancelEstimate":
            $('.infoReadOnly :input').prop('disabled', true);
            $('.QuantityToBeSupplied').prop('disabled', false);
            $('#tfootTotalText').attr('colspan', '1');
            $('.QuantitySupplied').prop('disabled', true);
            $('#ObservationsModal').prop('disabled', true)
            $('#DVCancelPickingList :input').prop('disabled', false);
            readOnlyEditor = true;
            break;
    }

    getIncotermSHipto();
    getDefaulValuesForCustomer();
    $('#btnSave').click(save);
    $('.Import').change(importChange);
    $('.Percentage').change(percentageChange);
    TotalTable();
    configEditor();
    $('.Retention').change(changeRetention);
    changeRetention();
    
    
}

function configEditor() {

    tinymce.init({
        selector: '#PiL_Observations',
        toolbar: 'undo redo |  formatselect | bold italic backcolor  | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent ',//'bold italic underline | addcomment',
        menubar: 'file edit view insert format tools tc',
        menu: {
            tc: {
                title: 'TinyComments',
                items: 'addcomment showcomments deleteallconversations'
            }
        },
        plugins: 'paste',
        tinycomments_mode: 'embedded',
        readonly:readOnlyEditor

        
    });

}

function getIncotermSHipto() {

    var Incoterm = $('#IncotermId').val();
    if (Incoterm != null && Incoterm != '') {
        showLoading(labels.processing);
        var request = $.ajax({
            url: urls.GetIncotermSHipto
            , method: 'POST'
            , data: { IdIncoterm: Incoterm }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                // alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }
            if (!data) {
                $("#DivCustomerShipToId").css("display", "none");
                $("#CustomerShipToId").prop('disabled', true);
                $("#DivCustomerShip").css("display", "block");
            } else {
                $("#DivCustomerShipToId").css("display", "block");
                if (ids.action === "Create")
                    $("#CustomerShipToId").prop('disabled', false);
                $("#DivCustomerShip").css("display", "none");
            }
            hideLoading();

        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            //alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function getDefaulValuesForCustomer() {

    var CustomerId = $('#CustomerId').val();
    var WarehouseId = $('#WHS_WarehouseId').val();


    if (CustomerId !== '' && CustomerId !== null && WarehouseId !== "" && WarehouseId !== null) {
        showLoading(labels.processing);
        $('#CustomerShipToId').html('');

        var request = $.ajax({
            url: urls.GetDefaulValuesForCustomer
            , method: 'POST'
            , data:
            {
                CustomerId: CustomerId,
                WarehouseId: WarehouseId
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }


            $('#PaymentTermId').val(data.CreditDays).change();
            $('#CurrencyId').val(data.Currency).change();
            $('#IncotermId').val(data.Incoterm).change();

            $('#CustomerShipToId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data.ShipTo, function (i, item) {
                $('#CustomerShipToId').append($('<option>', {
                    value: item.Id
                    , text: item.Name
                }));
            });
            if (ids.customerShipTo != "" && ids.customerShipTo != null)
                $('#CustomerShipToId').val(ids.customerShipTo).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });

    }
}

function save() {
    if (ids.action === "CancelPickingList" || ids.action == "CancelPickingReject") {

        var status = $('input[name="CancelPickingList"]:checked').val();
        var CommentsAuthorization = $('#ObservationsCancel').val();
        if (status === "") {
            alertModal(labels.error, labels.Required, 'fa fa-times-circle');
            return;
        }

        if (status === "False") {
            if (CommentsAuthorization === "") {
                alertModal(labels.error, labels.ErrorCancel, 'fa fa-times-circle');
                return;
            }
        }
    }

    showLoading(labels.processing);
    $('.infoReadOnly :input').prop('disabled', false);
    $('.DisabledRow :input').prop('disabled', false);
    $('#dtPickingForproject :input').prop('disabled', false);
    $("#btnSave").hide();
    $('#FormPickingList').submit();
}

function importChange(e) {

    var Import = e.currentTarget.value;
    if (Import === "" || Import == undefined || Import == null)
        Import = 0;

    var row = $(this).parent().parent();
    
    var balance = row.find('input[data-balance]').val();
    var UnitPrice = row.find('input[data-unitPrice]').val();
    var Quantity = row.find('input[data-quantity]').val();
    var EstimateAccumulated = row.find('input[data-estimateaccumulatedValue]').val();
    var importaccumulated_last = row.find('input[data-importaccumulated]').val();

    Import = parseFloat(Import);
    balance = parseFloat(balance);
    UnitPrice = parseFloat(UnitPrice);
    Quantity = parseFloat(Quantity)
    EstimateAccumulated = parseFloat(EstimateAccumulated);

    if (ids.action == "EditPickingProject") {
        var LastAmount = row.find('input[data-LastAmount]').val();//data_LastAmount
        var LastPercentage = (LastAmount / Quantity) * 100;
        var LastAmnountAcomulated = (LastPercentage * Quantity) / 100

        EstimateAccumulated -= parseFloat(LastAmnountAcomulated.toFixed(8));
        balance += LastAmount == null || LastAmount == undefined ? 0 : parseFloat(LastAmount);
    }


        UnitPrice = parseFloat(UnitPrice.toFixed(4));
        Import = parseFloat(Import.toFixed(8));
        Quantity = parseFloat(Quantity.toFixed(4));

        EstimateAccumulated += Import;

        var subtotal = (Import * UnitPrice).toFixed(2);
        var percentageaccumulated = ((EstimateAccumulated / Quantity) * 100).toFixed(8);
        var EstimateAccumulated = EstimateAccumulated.toFixed(8);
        var percentage = ((Import / Quantity) * 100).toFixed(8);
        var importaccumulated = (EstimateAccumulated * UnitPrice).toFixed(4);  
    
    //}
    var trImportContract = $('#dtPickingForproject  input[data-ImportContract]');

    var trImportAccumulated = $('#dtPickingForproject  input[data-importaccumulated]');
    var total = 0, total2 = 0;

    $.each(trImportAccumulated, function (i, val) {
        var item = $(val).val();
        total2 += item != null && item != '' ? parseFloat(item) : 0;
    });

    $.each(trImportContract, function (i, val) {
        var item = $(val).val();
        total += item != null && item != '' ? parseFloat(item) : 0;
    });

    importaccumulated = parseFloat(importaccumulated);
    var QuantityAdd = importaccumulated - parseFloat(importaccumulated_last);

    if (total < (total2 + QuantityAdd)) {
        //data_percentage
        var per = parseFloat( row.find('input[data-percentage]').val());
        var percent = (per * Quantity) / 100

        e.currentTarget.value = percent;
        Alert("rebasa el saldo disponible", "error");
        //importChange(e);
    } else
    {
        row.find('input[data-subtotal]').val(subtotal)
        row.find('input[data-percentage]').val(percentage);
        row.find('input[data-estimateaccumulated]').val(EstimateAccumulated);
        row.find('input[data-percentageaccumulated]').val(percentageaccumulated);
        row.find('input[data-importaccumulated]').val((EstimateAccumulated * UnitPrice).toFixed(4));
    }

    TotalTable();
}

function percentageChange(e) {

    var Percentage = e.currentTarget.value;

    if (Percentage === "" || Percentage == undefined || Percentage == null)
        Percentage = 0;

    var row = $(this).parent().parent();
    var balance = row.find('input[data-balance]').val();
    var UnitPrice = row.find('input[data-unitPrice]').val();
    var Quantity = row.find('input[data-quantity]').val();
    var EstimateAccumulated = row.find('input[data-estimateaccumulatedValue]').val();
    var importaccumulated_last = row.find('input[data-importaccumulated]').val();

    Percentage = parseFloat(Percentage).toFixed(8);
    balance = parseFloat(balance);
    UnitPrice = parseFloat(UnitPrice);
    Quantity = parseFloat(Quantity);
    EstimateAccumulated = parseFloat(EstimateAccumulated);

    if (ids.action == "EditPickingProject") {
        var LastAmount = row.find('input[data-LastAmount]').val();//data_LastAmount
        var LastPercentage = (LastAmount / Quantity) * 100;
        var LastAmnountAcomulated = (LastPercentage * Quantity) / 100

        EstimateAccumulated -= parseFloat(LastAmnountAcomulated.toFixed(8));
        balance += LastAmount == null || LastAmount == undefined ? 0 : parseFloat(LastAmount);
    }

    var Import = 0;

    if (Percentage > 0)
        Import = (Percentage * Quantity) / 100;


    //if (balance < Import) {
    //    e.currentTarget.value = 0;
    //    Alert("rebasa el saldo disponible", "error");
    //    percentageChange(e);
    //} else {
        UnitPrice = parseFloat( UnitPrice.toFixed(4));
        Import = parseFloat( Import.toFixed(8));
        Quantity = parseFloat( Quantity.toFixed(4));

        EstimateAccumulated += Import;
        var subtotal = (Import * UnitPrice).toFixed(2);
        var percentageaccumulated = ((EstimateAccumulated / Quantity) * 100).toFixed(8);
        var EstimateAccumulated = EstimateAccumulated.toFixed(8);
        var importaccumulated = (EstimateAccumulated * UnitPrice).toFixed(4);  
    //}

    


    var trImportContract = $('#dtPickingForproject  input[data-ImportContract]');

    var trImportAccumulated = $('#dtPickingForproject  input[data-importaccumulated]');
    var total = 0, total2 = 0;

    $.each(trImportAccumulated, function (i, val) {
        var item = $(val).val();
        total2 += item != null && item != '' ? parseFloat(item) : 0;
    });

    $.each(trImportContract, function (i, val) {
        var item = $(val).val();
        total += item != null && item != '' ? parseFloat(item) : 0;
    });

    importaccumulated = parseFloat(importaccumulated);
    var QuantityAdd = importaccumulated - parseFloat(importaccumulated_last);

    if (total < (total2 + QuantityAdd)) {
       
        Alert("rebasa el saldo disponible", "error");
        var Import1 = row.find('input[data-import]').val();;
        

        var percentage1 = ((Import1 / Quantity) * 100).toFixed(8);

        e.currentTarget.value = percentage1;//((Import / Quantity) * 100).toFixed(2);
        
    } else {
        row.find('input[data-import]').val((Import));
        row.find('input[data-subtotal]').val(subtotal);
        row.find('input[data-estimateaccumulated]').val(EstimateAccumulated);
        row.find('input[data-percentageaccumulated]').val(percentageaccumulated);
        row.find('input[data-importaccumulated]').val(importaccumulated); 
    }
    //$('#tfImportaccumulated').text("$" + total2.toFixed(4));


    TotalTable();
}
    
function TotalTable() {
    var trSubtotal = $('#dtPickingForproject  input[data-subtotal]');
    var total = 0;
   
    $.each(trSubtotal, function (i, val) {
        var item = $(val).val();
        total += item != null && item != ''  ? parseFloat(item) : 0;   
    });



    $("#tfootSTotal").text("$"+total.toFixed(2));

    var trImportAccumulated = $('#dtPickingForproject  input[data-importaccumulated]');
    var total2 = 0;

    $.each(trImportAccumulated, function (i, val) {
        var item = $(val).val();
        total2 += item != null && item != '' ? parseFloat(item) : 0;
    });

    $('#tfImportaccumulated').text("$"+total2.toFixed(2));
}


function ReturTotalTable() {
   
   

    var trImportAccumulated = $('#dtPickingForproject  input[data-importaccumulated]');
    var total2 = 0;

    $.each(trImportAccumulated, function (i, val) {
        var item = $(val).val();
        total2 += item != null && item != '' ? parseFloat(item) : 0;
    });

  return  total2.toFixed(4);
}

function changeRetention() {

    var Retention = $('input[name="Retention"]:checked').val();

    if (Retention === "True") {
        $('.retention_value').show("slow");
    }
    else {
        $('.retention_value').hide("slow");
    }


}
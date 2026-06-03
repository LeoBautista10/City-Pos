'use stric';
$(start);
var $table = $('#dtPriceListItems');



function start() {
    Type();
    $('.infoReadOnly :input').prop("disabled", true);
    $('#btnSave').click(save);
    $('#btnGeneric').html('<i class="fas fa-search-plus"></i> ' + labels.search);
    $('#btnSearch').hide();
    $('#btnGeneric').hide();

    $('#divSearchImputs').hide();
    $('#thActions').hide();
    $('#btnGeneric').click(SearchItems);
    $('.deleteItemDiscount').click(deleteItemDiscount);
    
    switch (datavalues.Action) {
        case "Create":
            $('.IsThisAPriceList').change(IsThisAPriceListChange);
            IsThisAPriceListChange();
            break;
        case "Detail":
            $('#btnSave').hide();
            $("#catalogForm :input").prop('disabled', true);
            
            break;
        case "AddPrices":
         
         
            $('#btnSearch').click(SearchItems);
            $("#cardGeneralData :input").prop('disabled', true);
            $('#CollapseGralData').collapse();
            $('.newprice').change(newPriceChnage);
          
       

            var isThisAPriceList = $('input[name="IsThisAPriceList"]:checked').val();

            if (isThisAPriceList === true || isThisAPriceList === 'true' || isThisAPriceList === 'True') {
                //lista de descuento
                $('#btnGeneric').hide();
                $('#divSearchImputs').hide();
            } else {
                $('#btnGeneric').show();

                $('#divSearchImputs').show();
            }

            break;
        case "Edit":
            $('#Folio').prop('disabled', true);
            $('.ZeroRate').prop('disabled', true);

            var isThisAPriceList = $('input[name="IsThisAPriceList"]:checked').val();

            if (isThisAPriceList === true || isThisAPriceList === 'true' || isThisAPriceList === 'True') {
              $("#dtPriceListItems :input").prop('disabled', true);
            } else {
              
            }
            

            $('.IsThisAPriceList').change(IsThisAPriceListChange);
            IsThisAPriceListChange();
            break;

    }

    $('#search').prop('disabled', false);
 
}

$(document).ready(function () {
    $("#search").keyup(function () {
        _this = this;
        // Show only matching TR, hide rest of them
        $.each($("#dtPriceListItems tbody tr"), function () {
            if ($(this).text().toLowerCase().indexOf($(_this).val().toLowerCase()) === -1)
                $(this).hide();
            else
                $(this).show();
        });
    });
});

function save() {
    showLoading(labels.processing);
    $('#catalogForm :input').prop('disabled', false);
    $("#btnSave").hide();
    $("#catalogForm").submit();

}

function getSubGroupsBygroup() {
    let Group = $('#Group').val();
    $('#SubgroupId').html('');

    if (Group !== null && Group !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetSubGroups
            , method: 'POST'
            , data: { GroupId: Group }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {

                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.anUnexpectedError,
                    timer: 2000,
                });

            }

            $('#SubgroupId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#SubgroupId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });
        });

        request.fail(function (jqXHR, textStatus) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.failConnectServer,
                timer: 2000,
            });
        });
        request.always(function () {
            hideLoading();
        });
    }

}


function SearchItems(e) {

    let searInOwnList = true;
    let fromClick = $(this);

    if (fromClick[0].id === "btnGeneric") {
        searInOwnList = false;
    }
    

    

    let GroupId = $('#Group').val();
    let SubgroupId = $('#SubgroupId').val();
    let Cl1 = $('#Cl1').val();
    let Cl2 = $('#Cl2').val();
    let Cl3 = "";//$('#Cl3').val();
    let Cl4 = $('#Cl4').val();
    let Cl5 = $('#Cl5').val();
    let AddPrice = false;
    let PriceListId = "";
    let Group3Id = $('#Group3Id').val();
    let Code = $('#CodeItem').val();

    if (datavalues.Action === "AddPrices") {
        AddPrice = true;
        PriceListId = $('#Id').val();
    }


    let CurrentItemsinTb = $('.Cat_ItemId');
    let CurrentItemsIds = [];

    if (CurrentItemsinTb.length > 0) {
        const iterator = CurrentItemsinTb.map(x => CurrentItemsinTb[x].value);
        CurrentItemsIds= iterator.toArray()
    }

    
    let IsThisAPriceList = $('input[name="IsThisAPriceList"]:checked').val();
    let ItemId = $('#ItemId').val();

    let Action = datavalues.Action;

        showLoading(labels.processing);
        ///$('#dtPriceListItems>tbody').html('');

        var request = $.ajax({
            url: urls.GetItems
            , method: 'POST'
            , data: {
                GroupId,
                SubgroupId: SubgroupId,
                Action,
                PriceListId,
                Cl1,
                Cl2,
                Cl3,
                Cl4,
                Cl5,
                Group3Id,
                ItemCode:"",
                searInOwnList,
                CurrentItemsIds,
                IsThisAPriceList,
                ItemId
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
              
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.anUnexpectedError,
                    timer: 2000,
                });

            }

            

     
            let Tbdoy = $('#dtPriceListItems>tbody');
            if (Tbdoy.length === 0) {
                $('#dtPriceListItems>tbody').html('');
            }
            Tbdoy.append(data);

            $('.newprice').change(newPriceChnage);
            $('.deleteItemDiscount').click(deleteItemDiscount);

            

        });

        request.fail(function (jqXHR, textStatus) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.failConnectServer,
                timer: 2000,
            });
        });
        request.always(function () {
            hideLoading();
        });
    

}

function GralPriceKeyPress(e) {
    
    var code = (e.keyCode ? e.keyCode : e.which);
    if (code == 13) {
        let changeValue = e.target.value;
        let _typeChange = document.getElementById('typeChangeParameter').value;
        let changeByPercentage = false;
        if (_typeChange === "percentage") {
            changeByPercentage = true;
        }
        changeValue = parseFloat(changeValue);
       // if (changeValue > 0) {
        let trs = $('#dtPriceListItems>tbody>tr:visible');
            $.each(trs, function (index, tr) {
                let _currentOldPrice = $(tr).find('input[data-oldprice]').val();
                let currentOldPrice = parseFloat(_currentOldPrice);
                let newPrice = 0;

                if (currentOldPrice == null || currentOldPrice === undefined || currentOldPrice === "")
                    currentOldPrice = 0;

                if (changeByPercentage === true) {
                    if (currentOldPrice === 0)
                        currentOldPrice = 1;

                    newPrice = ( (changeValue * currentOldPrice) / 100);
                } else {
                    newPrice =  changeValue;
                }
                $(tr).find('input[data-amountchange]').val(newPrice.toFixed(2));
                $(tr).find('input[data-newprice]').val((currentOldPrice + newPrice).toFixed(2));
                $(tr).find('span#CambioView').text(newPrice.toFixed(2));
            });

        //}

    }
}

function newPriceChnage(e) {

    let NewPrice = $(this).val();

    NewPrice = parseFloat(NewPrice);

    let tr = $(this).parent().parent().parent().parent();
    let _currentOldPrice = $(tr).find('input[data-oldprice]').val();
    let currentOldPrice = parseFloat(_currentOldPrice);
    $(tr).find('span#CambioView').text((NewPrice - currentOldPrice).toFixed(2));
    $(tr).find('input[data-amountchange]').val(NewPrice.toFixed(2));
    $(tr).find('input[data-amountchange]').val((NewPrice - currentOldPrice).toFixed(2));

}

function IsThisAPriceListChange() {

    var isThisAPriceList = $('input[name="IsThisAPriceList"]:checked').val();

    if (isThisAPriceList === false || isThisAPriceList === 'false' || isThisAPriceList==='False') {
        //lista de descuento
        $('#divSearchImputs').show('slow');
        $('#btnGeneric').show();
        $('#thActions').show();
    } else {
        $('#divSearchImputs').hide('slow')
        $('#btnGeneric').hide();
        $('#thActions').hide();
    }

}

function deleteItemDiscount(e) {
    $(this).parent().parent().remove();
    regeneraetIndexTbItems();

}

function regeneraetIndexTbItems() {
    var index = 0;
    var tbody = $("#dtPriceListItems>tbody>tr");
    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.attr('data-index', index);
        
        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]+/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]+/g, index);
            }
            
            input.attr('id', id).attr('name', name);
        });



        index++;
    });
}


function Type() {
    var isMayoreo = datavalues.IsMayoreo;
    if (isMayoreo==="True") {
       
        $('#POSMayoreoYes').prop('checked', true);
        $('#POSMayoreoYes').prop('disabled', true);
        $('#POSMayoreoNo').prop('disabled', true);
    } else {
        $('#POSMayoreoNo').prop('checked', true);
        $('#POSMayoreoYes').prop('disabled', true);
        $('#POSMayoreoNo').prop('disabled', true);
    }
}
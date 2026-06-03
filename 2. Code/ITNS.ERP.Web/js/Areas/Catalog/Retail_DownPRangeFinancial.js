'use strict';

$(start)
function start() {
    
    $('#NoDataFound').hide();
    
    $('#NoExpirationDate').change(hideShowExpirationImputs);
    hideShowExpirationImputs();
    $("#btnSearch").hide();

    $("#btnSave").click(save);

    $("#btnSearch").click(SearchWHS);
    $('#State').change(GetCities);

    $('#Financial').val(datavalues.Ranges).change();
    $('#CheckALl').change(CheckALlChange);
    $('#CheckALlModel').change(CheckALlModelChange);
    $('.TypeDiscount').change(typeDiscountChange);
    typeDiscountChange();
}


function save() {
    showLoading(labels.processing);
    $("#btnSave").hide();
    $("#catalogForm").submit();
}

function hideShowExpirationImputs() {
    if ($('#NoExpirationDate').is(":checked")) {
        $('#DateStart').val('');
        $('#DateEnd').val('');

        $('.expirationDate').hide();

    } else {
        $('.expirationDate').show();
    }

}

document.addEventListener("DOMContentLoaded", function () {
    var btnSearch = document.getElementById("btnSearch");


    function handleTabChange(event) {
        var activeTabId = event.target.id;
        if (activeTabId === 'warehouses-tab') {
            if (btnSearch) {
                $("#btnSearch").show();
            }
        } else {
            if (btnSearch) {
                $("#btnSearch").hide();
            }
        }
    }


    var tabs = document.querySelectorAll('.nav-link');
    tabs.forEach(function (tab) {
        tab.addEventListener('click', handleTabChange);
    });
});


function SearchWHS() {
    $('#NoDataFound').hide();
    var divisionFilter = $('#Division').val() || null;
    var zoneFilter = $('#Zone').val() || null;
    var stateFilter = $('#State').val() || null;
    var cityFilter = $('#City').val() || null;
    var plazaFilter = $('#Plaza').val() || null;
    var branchClassificationFilter = $('#BranchClassification').val() || null;
    var branchTypeFilter = $('#BranchType').val() || null;

    if (divisionFilter === null && zoneFilter === null && stateFilter === null &&
        cityFilter === null && plazaFilter === null && branchClassificationFilter === null &&
        branchTypeFilter === null) {
        //$('.warehouse-item').show();
        $('#dtWarehouses>tbody>tr').show();
        return;
    }

    let Found = false;
    $('#dtWarehouses>tbody>tr').each(function () {
        var $item = $(this);
        var showItem = false;

        var Division = $item.data('division') || null;
        var Zone = $item.data('zone') || null;
        var State = $item.data('state') || null;
        var City = $item.data('city') || null;
        var Plaza = $item.data('plaza') || null;
        var BranchClassification = $item.data('branch-classification') || null;
        var BranchType = $item.data('branch-type') || null;


        var Division = $item.data('division') || null;
        var Zone = $item.data('zone') || null;
        var State = $item.data('state') || null;
        var City = $item.data('city') || null;
        var Plaza = $item.data('plaza') || null;
        var BranchClassification = $item.data('branch-classification') || null;
        var BranchType = $item.data('branch-type') || null;


        if (Division === parseInt(divisionFilter)) {
            showItem = true;
        }
        if (Zone === parseInt(zoneFilter)) {
            showItem = true;
        }
        if (State === parseInt(stateFilter)) {
            showItem = true;
        }
        if (City === parseInt(cityFilter)) {
            showItem = true;
        }
        if (Plaza === parseInt(plazaFilter)) {
            showItem = true;
        }
        if (BranchClassification === parseInt(branchClassificationFilter)) {
            showItem = true;
        }
        if (BranchType === parseInt(branchTypeFilter)) {
            showItem = true;
        }


        if (showItem) {
            Found = true;
            $item.show();
        } else {
            $item.hide();
        }
    });

    if (Found === false) {
        $('#NoDataFound').show();
    } else {
        $('#NoDataFound').hide();
    }
}


function CheckALlChange() {
    let checked = $(this).is(':checked');
    $('.warehouse-checkbox').prop('checked', checked);
}

function GetCities() {
    $('#City').html('');

    let StateId = $('#State').val();

    if (!StateId || StateId === "" || StateId === null)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetCityForState
        , method: 'POST'
        , data: { state: StateId }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
     
            return;
        }

        $('#City').append($('<option>', { value: '', text: labels.select }));
        $.each(data, function (i, item) {
            $('#City').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });



        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });

}


function searchWarehouses(e) {
    let toSearch = e.value;

    toSearch = toSearch.toLowerCase();
   
         // Show only matching TR, hide rest of them
    $.each($("#dtWarehouses>tbody>tr"), function () {
        if ($(this).text().toLowerCase().indexOf(toSearch) === -1)
                $(this).hide();
            else
                $(this).show();
        });
 
    
}

function searchModels(e) {
    let toSearch = e.value;

    toSearch = toSearch.toLowerCase();

    // Show only matching TR, hide rest of them
    $.each($("#dtModels>tbody>tr"), function () {
        if ($(this).text().toLowerCase().indexOf(toSearch) === -1)
            $(this).hide();
        else
            $(this).show();
    });


}

function CheckALlModelChange() {
    let checked = $(this).is(':checked');
    $('.model-checkbox').prop('checked', checked);
}

function typeDiscountChange() {
    var externalService = $('input[name="DiscountPercentage_Amount"]:checked').val();

    if (externalService === "True" || externalService === 'true' || externalService === true) {
        $('#iconPercentageDiscount').text('%');
    } else {
        $('#iconPercentageDiscount').text('$');
    }
}
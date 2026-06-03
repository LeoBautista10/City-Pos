'use stric';
$(start);
function start() {

    $('#btnSave').click(save);
    $('#btnSearch').click(searchClick);
    //$('.newpriceGral').keydown(newPriceKeyDown);
    $('.newprice').change(newPriceChange);


    $('.newpriceGral').on('keydown blur input', newPriceKeyDown);


}



function save() {
    showLoading(labels.processing);
    $('#frmAddPricesGral :input').prop('disabled', false);
    $("#btnSave").hide();
    $("#frmAddPricesGral").submit();
}
function searchClick() {

    showLoading(labels.processing);

    $('#DivContainTb').html("");

    searchItems().then((response) => {
        if (response == 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }

        DataAppentToBody(response).then((response) => {
            hideLoading();
        });

    }).catch((err) => {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });
 
   
}

function searchItems() {

    let Mayoreo = $('#Mayoreo').val();// datavalues.IsMayoreo;
    let Brand = $('#Brand').val();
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
    let ItemId = $('#ItemId').val();

    return new Promise((resolve, reject) => {
        var request = $.ajax({
            url: urls.SearchItemsInPriceLists
            , method: 'POST'
            , data: {
                Brand,
                GroupId,
                SubgroupId: SubgroupId,
                AddPrice,
                PriceListId,
                Cl1,
                Cl2,
                Cl3,
                Cl4,
                Cl5,
                Group3Id,
                ItemId,
                ItemCode: "",
                IsMayoreo :Mayoreo
              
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

function DataAppentToBody(dataToAppend) {

    return new Promise((resolve, reject) => {
        $('#DivContainTb').append(dataToAppend);
        //$('.newprice').change(newPriceGralChange);
        //$('.newpriceGral').keyup(newPriceKeyDown);

        $('.newpriceGral').on('keydown blur input', newPriceKeyDown);



        $('.newprice').change(newPriceChange);
        resolve(true);
    });
}

function newPriceKeyDown(e) {
    var code = e.which || e.keyCode;
    if ( code === 9 || code === 13 || e.type==='blur') {
        var newPrice = $(this).val();
        if (newPrice !== "" && newPrice !== null && newPrice !== undefined) {
            newPrice = parseFloat(newPrice);

            if (newPrice < 0.01) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.TheAmountMustBeGreaterThan+" 0",
                    timer: 2000,
                });
                return;
            }

            let tr = $(this).parent().parent();

            console.warn(tr);

            tr.find('input.newprice').val(newPrice);
            tr.find('input.changePrice').val(true);

        }
        
    }
}

function newPriceChange(e) {

    let input = $(this);
    let newPrice = input.val();

    let defaultValue = input[0].defaultValue;

    if (newPrice !== "" && newPrice !== null && newPrice !== undefined) {
        newPrice = parseFloat(newPrice);

        if (newPrice < 0.01) {
            input.val(defaultValue);
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.TheAmountMustBeGreaterThan + " 0",
                timer: 2000,
            });
            return;
        } else {
            $(this).parent().find('input.changePrice').val(true);
        }
    }
    

}

$(document).ready(function () {
    $("#search").keyup(function () {
        _this = this;
        // Show only matching TR, hide rest of them
        $.each($("#dtPriceListItemsEditGral tbody tr"), function () {
            if ($(this).text().toLowerCase().indexOf($(_this).val().toLowerCase()) === -1)
                $(this).hide();
            else
                $(this).show();
        });
    });
});

function downloadExcelLayout() {
    let urlParametros = urls.DownLoadReportIndex+"?";
    $('#cardSearchInputs :input').each(function () {
        let input = this.name;
        if (input !== "" && input !== undefined && input !== null) {
            let inputValue = $(this).val();

            if (inputValue === undefined && inputValue === null)
                inputValue = "";

            let urlParemetro = `${input}=${inputValue}&`;
            urlParametros += urlParemetro;

        }
         

        
    });
    window.open(urlParametros, '_blank');
}
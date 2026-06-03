
var params = { limit: $(".page-size").text(), offset: 0, TableName :"" }

function GetJsonModel() { 
    
    if (urls.PaginationData === null || urls.PaginationData === undefined || urls.PaginationData === "") {
            return;
        }  
    var inputs = {
        limit: params.limit,
        offset: params.offset
    };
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
                                inputs[this.name] = this.value;
                                
                                inputsConfig.push(this.name);
                                break;
                            case 'select-one':
                            case 'text':
                                inputs[this.name] = this.value;
                              
                                inputsConfig.push(this.name);
                                break;
                            case 'checkbox':
                                var valueR = $('input[name=' + this.name + ']:checked').val()
                                inputs[this.name] = valueR;
                                inputsConfig.push(this.name);
                                break;
                            case 'radio':
                                var valueR = $('input[name=' + this.name + ']:checked').val() 
                                inputs[this.name] = valueR; 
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
                                inputsConfig.push(this.name);
                                break;
                            case 'checkbox':
                                var valueR = $('input[name=' + this.name + ']:checked').val()
                                inputs[this.name] = valueR;
                                inputsConfig.push(this.name);
                                break;
                            case 'radio':
                                var valueR = $('input[name=' + this.name + ']:checked').val()
                                inputs[this.name] = valueR;
                                inputsConfig.push(this.name);
                                break;
                        }
                    } else {

                    }

                }
            });

        } 
    });

    return inputs;
} 
function SearchPage(Search, model, TableName) {
    params.TableName = TableName;
    showLoading(labels.processing);
    $("#btnSearch").hide();

    //var model =
    //{
    //    limit: params.limit,
    //    offset: params.offset,
    //    Warehouse: $("#Warehouse").val(),
    //    Article: $("#Article").val(),
    //    Brand: $("#Brand").val(),
    //    Group: $("#Group").val(),
    //    SubGroup: $("#SubGroup").val(),
    //    Group3Id: $("#Group3Id").val(),
    //    TypeProduct: $("#TypeProduct").val(),
    //    NoSerie: $("#NoSerie").val(),
    //    ID: $("#ID").val(),
    //    Lot: $("#Lot").val(),
    //    WithExistence: $("#WithExistence_true").is(':checked'),
    //}

    var request = $.ajax({
        url: urls.PaginationData
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        $("#btnSearch").show();
        if (data) {
            $('#' + TableName).bootstrapTable('load', data);
            $('.page-link').click(PageCLick);
            $('.page-list').find('.dropdown-item').click(PageCLick);

            $('#TotalBalance').text(NumericFormatt(data.Result.TotalBalance, null));
            $('#TotalReserved').text(NumericFormatt(data.Result.totalRese, null));
            $('#TotalQuantity').text(NumericFormatt(data.Result.totalInvt, null));
            $('#TotalCost').text(DivisaFormatt(data.Result.TotalCost, null));

            if (Search === 1) {
                $('.page-item').removeClass("active");
                $(".pagination li:contains('1')").each(function () {
                    if ($(this).text() == '1') {
                        $(this).addClass("active");
                        return;
                    }
                });
            }
            hideLoading();

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
        $("#btnSearch").show();
    });
} 
function PageCLick() {
    params.limit = parseInt($(".page-size").text());
    if (parseInt($(this).text())) {
        params.offset = parseInt($(this).text()) * params.limit;
    }
    else {

        var item;
        if ($(this).parent().hasClass('page-pre')) { item = parseInt($(".page-item.active").text()) - 1; }
        if ($(this).parent().hasClass('page-next')) { item = parseInt($(".page-item.active").text()) + 1; }
        params.offset = item * params.limit;
    }
    SearchPage(0, GetJsonModel(),params.TableName);
}  
function DivisaFormatt(value, row) {
    return '$' + value.toFixed(2)
        .toString()
        .replace(/\B(?=(\d{3})+(?!\d))/g, ",");

}
function NumericFormatt(value, row) {
    if (value === "" || value === null || value === undefined)
        return "";
    else
        return value.toFixed(2).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");

}

function NumericFormattCases(value, row) {
    if (value === "" || value === null || value === undefined)
        return "";

    let num = Number(value);

    
    return num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
}

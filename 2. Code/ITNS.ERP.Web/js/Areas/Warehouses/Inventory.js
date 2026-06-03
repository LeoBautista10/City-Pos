'use strict';
 

$(start);

function start() {
    //$("#btnSearch").click(search);
    $("#btnAdjust").click(saveAdjust);
    $("#modalToDiscount").change(calNewQuantity);

    if (dataValues.ValueWithExistence == 'True')
        document.getElementById("WithExistence_true").checked = true;
    else
        document.getElementById("WithExistence_false").checked = false;

    $('#NationalSpan').hide();
    $('#modalToDiscountSpan').hide();
    $('#modalNewQuantitySpan').hide();

    $('#GroupId').change(Group2);
    $('#SubgroupId').change(Group3);
    Group2();
}


function saveAdjust() {
    var CurrentQuantity = $('#modalCurrentQuantity').val();
    
    var model = {
        LotItem: $('#modalLotItem').val()
        , National: $('input[name="National"]:checked').val()
        , ToDiscount: $('#modalToDiscount').val()
        , NewQuantity: $('#modalNewQuantity').val()
        , Json_LotItems: $('#Json_Lst_LotItemId').val()
    };
    var errorInputs = false;

    if (model.LotItem === '' || model.NewQuantity === null
        || model.NewQuantity === '' || model.NewQuantity === null) {
        alertModal(labels.warning, labels.AdjustError1, 'fa fa-times-circle');
        errorInputs = true;
    }

    

    if (model.ToDiscount === '' || model.ToDiscount === null || model.ToDiscount === undefined) {
        errorInputs = true;
        $('#modalToDiscountSpan').show();
    }
    else
        $('#modalToDiscountSpan').hide();


    if (model.National === '' || model.National === null || model.National === undefined) {
        alertModal(labels.warning, labels.AdjustError5, 'fa fa-times-circle');
        errorInputs = true;
        $('#NationalSpan').show();
    }
    else
        $('#NationalSpan').hide();

    if (model.NewQuantity === '' || model.NewQuantity === null || model.NewQuantity === undefined) {
        errorInputs = true;
        $('#modalNewQuantitySpan').show();
    }
    else {
        if (parseFloat(model.NewQuantity) < 0) {
            errorInputs = true;
            $('#modalNewQuantitySpan').show();
            $('#modalNewQuantitySpan').text(labels.GreaterThanOrEqualTo  + " 0");
        } else {
            $('#modalNewQuantitySpan').hide();
        }
        
    }

    if (CurrentQuantity === model.NewQuantity) {
        alertModal(labels.warning, labels.AdjustError2, 'fa fa-times-circle');
        errorInputs = true;
    }

    

    if (errorInputs)
        return;


    
    
    

    showLoading(labels.processing);
    $("#btnAdjust").hide();

    var request = $.ajax({
        url: urls.NewAdjust
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $("#btnAdjust").show();
            hideLoading();
            return;
        }

        if (data === 3) {
            alertModal(labels.warning, labels.AdjustError3, 'fa fa-times-circle');
            $("#btnAdjust").show();
            hideLoading();
            return;
        }

        if (data === 4) {
            alertModal(labels.warning, labels.AdjustError4, 'fa fa-times-circle');
            $("#btnAdjust").show();
            hideLoading();
            return;
        }

        $('#articleDetailModal').appendTo("body").modal("show");
        $('#adjustModal').appendTo("body").modal("show");

        $("#warehouseForm").submit();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        $("#btnAdjust").show();
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function openModalDetail(warehouseId, articleId, warehouse, article) {
    $('#divTable').html('');
    $('#modalWarehouse').text(warehouse);
    $('#modalArticle').text(article);
    $('#articleDetailModal').appendTo("body").modal("show");

    if (warehouseId !== null && warehouseId !== ''
        && articleId !== null && articleId !== '') {
        showLoading(labels.processing);

        var model = {
            Warehouse: warehouseId
            ,Article: articleId
            ,Action: dataValues.Action
        };

        var request = $.ajax({
            url: urls.GetArticleDetail
            ,method: 'POST'
            ,cache: false
            ,data: model
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            if (data !== -1) {
                $('#dtArticleDetail').bootstrapTable('destroy');

                var divTable = $('#divTable');

                $(data).appendTo(divTable);

                $(".bootstrapTable").bootstrapTable();
            }

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function openModalAdjust(Article, ArticleId, Warehouse, LoteItemId, Quantity, CurrentQuantity, Json_Lst_LotItemId) {
    showLoading(labels.processing);
    cleanAdjustModal();

    $('#modalArticle').val(Article);
    $('#modalLotItem').val(LoteItemId);
    $('#modalWarehouse').val(Warehouse);
    $('#modalArticleId').val(ArticleId);
    $('#Json_Lst_LotItemId').val(Json_Lst_LotItemId)

    $('#modalQuantity').val(Quantity);
    $('#modalCurrentQuantity').val(CurrentQuantity);

    $('#adjustModal').appendTo("body").modal("show");
    hideLoading();
}

function cleanAdjustModal() {
    $('#modalArticle').val(null);
    $('#modalLotItem').val(null);
    $('#modalQuantity').val(null);
    $('#modalCurrentQuantity').val(null);
    $('#modalNewQuantity').val(null);
    $('#modalArticleId').val(null);
}

function calNewQuantity() {
    var ToDiscount = parseFloat($('#modalToDiscount').val());
    var CurrentQuantity = parseFloat($('#modalCurrentQuantity').val());

    var NewQuantity = CurrentQuantity + ToDiscount;
    //if (NewQuantity < 0)
    //    $('#modalNewQuantity').val(0);
    //else
        $('#modalNewQuantity').val(NewQuantity);
}


function Group2() {
    let Group = $('#GroupId').val();
    $('#SubgroupId').html('');

    if (Group !== null && Group !== '' && Group != undefined) {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetSubgroupByGroup,
            method: 'POST',
            data: { GroupId: Group },
            cache: false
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
                    value: item.Value,
                    text: item.Text
                }));
            });

            let group2 = dataValues.group2;

            if (group2 != null && group2 != "" && group2 !== undefined)
                $('#SubgroupId').val(group2).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.failConnectServer,
                timer: 2000,
            });
            hideLoading();
        });
    }
}
function Group3() {

    let group = $('#SubgroupId').val();
    $('#Group3Id').html('');


    if (group === null || group === '' || group === undefined || group.length === 0)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetThirdGroupBySubGroup,
        method: 'POST',
        cache: false,
        data: { SubGroupId: group }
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

        $('#Group3Id').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Group3Id').append($('<option>', {
                value: item.Value,
                text: item.Text
            }));



        });



        let group3 = dataValues.group3

        if (group3 != null && group3 != "" && group3 !== undefined)
            $('#Group3Id').val(group3).change();



        hideLoading();

    });

    request.fail(function (jqXHR, textStatus) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
        hideLoading();
    });
}


function LinkArticleFormatt(Value, row) {
    var restul = '';
    restul += ' <a href="' + urls.DetailArticle + '/' + row.ArticleId + '" title="@Resource.Detail" target="_blank">' +
        row.Article + '</a >';
    return restul;
}

function buttonoption(Value, row) {

    row.Article
        .replace(/'/g, "&#39;")
        .replace(/"/g, "&quot;")

    var restul = '<div class="btn-group" role="group">';
    if (dataValues.Action === "IndexAdjust") {
        let btnAdjust = `<button type="button" class="btn btn-outline-info btn-xs" title="${labels.Detail}" 
    onclick="openModalDetail('${row.WarehouseId}','${row.ArticleId}', '${row.Warehouse}', '${row.Article.replace(/'/g, "&#39;").replace(/"/g, "&quot;")}')">
    <i class="fa fa-search-plus"></i></button>`;
        restul += btnAdjust;

         }
    else {

        restul += ' <button type="button" class="btn btn-outline-info btn-xs" title="@Resource.Detail">';
        restul += '  <a href="' + urls.LotItemsAdmin + '?WarehouseId=' + row.WarehouseId + '&ItemId=' + row.ArticleId + '&WithExistence=' + $('input[name="WithExistence"]:checked').val() + '" title="Detalle" target="_blank">';
        restul += '   <i class="fa fa-search-plus"></i> </a> </button>';
    }
    restul += '</div>';
    return restul;

}

$('#btnSearch').click(function () {
    params.limit = 100;
    params.offset = 0;
    SearchPage(1, GetJsonModel(), 'dtArticle');
});
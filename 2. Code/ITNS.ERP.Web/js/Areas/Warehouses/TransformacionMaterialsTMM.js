'use strict';
$(start);

function start() {
    $('#btnAddMP').click(OpenModalAddArticleMP);
    $('#btnAddPT').click(OpenModalAddArticlePT);
    $('#WarehouseId').change(getArticlesMP);
    getArticlesMP();
    $('#cmbArticlesPT').change(changeCmbArticlesPT);
    $('#cmbArticlesMP').change(changeCmbArticlesMP);

    $('.modalLotQuantity').change(changeQuantityModalLot);
    $('.modalLotQuantityPT').change(changeQuantityModalLotPT);

    $('#add_articlesMP').click(addTbArticleMP);
    $('#btnSave').click(save);
    total();
    $('#errorTotales').hide();
    $('#MermaTotales').hide();
    $('.ProductPT_Amount').change(total);
    $('.btn_viewLots').click(viewLotsMP);

    if (data.TransformationMaterialMerma === "False") {
        $('.ProductPT_PercentageUnitCost').change(totalUnitCostPT);
        totalUnitCostPT();
    }

    switch (dataValues.Action) {
        case "Create":
            break;
        case "Detail":
            $('.infoReadOnly :input').prop('disabled', true);
            $('.btn_viewLots').prop('disabled', false);
            $('#btnSave').hide();
            break;
    }

}

function save() {



    var rowMP = $('#dtMP tbody tr');
    var totalMP = 0;
    $.each(rowMP, function (i, val) {
        var quantity = $(val).find('input[data-amountarticlemp]');

        if (quantity !== null && quantity !== undefined)
            totalMP += parseFloat(quantity.val());

    });


    var rowPT = $('#dtPT tbody tr');
    var totalPT = 0;
    $.each(rowPT, function (i, val) {
        var quantity = $(val).find('input[data-amountarticlept]');

        if (quantity !== null && quantity !== undefined && quantity !== "")
            totalPT += parseFloat(quantity.val());

    });


    if (data.TransformationMaterialMerma === "False") {
        if (parseFloat(totalMP) === parseFloat(totalPT)) {///Save
            showLoading(labels.processing);
            $('.infoReadOnly :input').prop('disabled', false);
            $("#btnSave").hide();
            $("#frmTransfromationsMaterials").submit();


        } else {
            $('#errorTotales').show('slow');
        }
    }
    else {
        $('#WarehouseId').prop('disabled', false);
        $('#MermaTotales').show('slow');
        $("#frmTransfromationsMaterials").submit();
        $('#TotalMerma').text(parseFloat(totalPT) - parseFloat(totalMP));

    }



}

function getArticlesMP() {
    var WarehouseId = $('#WarehouseId').val();

    $('#cmbArticlesMP').html(''); 
    if (WarehouseId === null || WarehouseId === 0 || WarehouseId === undefined || WarehouseId === "")
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetArticlesByWarehouse
        , method: 'POST'
        , data: { WarwehouseId: WarehouseId, MP: 1}
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#cmbArticlesMP').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#cmbArticlesMP').append($('<option>', {
                value: item.Value
                , text: item.Text
                , Selected: item.Selected
            }));
        });
         
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
    getArticlesPT();
}


function getArticlesPT() {
    var WarehouseId = $('#WarehouseId').val();
     
    $('#cmbArticlesPT').html('');
    if (WarehouseId === null || WarehouseId === 0 || WarehouseId === undefined || WarehouseId === "")
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetArticlesByWarehouse
        , method: 'POST'
        , data: { WarwehouseId: WarehouseId, MP:0 }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
         
        $('#cmbArticlesPT').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#cmbArticlesPT').append($('<option>', {
                value: item.Value
                , text: item.Text
                , Selected: item.Selected
            }));
        });


        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function changeCmbArticlesMP() {

    if (dataValues.Action === "Detail")
        return;

    $('#DtModalMP>tbody tr').remove();

    var ArticleId = $("#cmbArticlesMP").val();
    $('#UnitMeasureIdMP').html('');
    if (ArticleId !== null && ArticleId !== '') {
        getUnitMeasurement(ArticleId, true);

        var WarehouseId = $('#WarehouseId').val();

        if (WarehouseId === null || WarehouseId === 0 || WarehouseId === undefined || WarehouseId === "")
            return;

        showLoading(labels.processing);
        var request = $.ajax({
            url: urls.GetLotSForArticle
            , method: 'POST'
            , data: { WarehouseId: WarehouseId, ArticleId: ArticleId, IsItMP: true }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            if (data == 2) {
                alertModal(labels.warning, labels.NoDataFound + " (" + labels.Lot + ")", 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#DtModalMP>tbody').append(data);
            $(".numeric").forceNumeric();
            $('.modalLotQuantity').change(changeQuantityModalLot);

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function changeCmbArticlesPT() {

    if (dataValues.Action === "Detail")
        return;

    var ArticleId = $("#cmbArticlesPT").val();

    $('#UnitMeasureIdPT').html('');
    if (ArticleId === null || ArticleId === '' || ArticleId === undefined)
        return;

    getUnitMeasurement(ArticleId, false);
}

function getUnitMeasurement(ArticleId, MP_PT) {

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetUnitMeasurement
        , method: 'POST'
        , data: { ArticleId: ArticleId }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        if (MP_PT === true) {
            $('#UnitMeasureIdMP').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#UnitMeasureIdMP').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                    , Selected: item.Selected
                }));
            });

            $("#UnitMeasureIdMP").prop('disabled', true);
        } else {
            $('#UnitMeasureIdPT').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#UnitMeasureIdPT').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                    , Selected: item.Selected
                }));
            });

            $("#UnitMeasureIdPT").prop('disabled', true);
        }

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}

function OpenModalAddArticleMP() {

    $("#modalArticlesMP").appendTo("body").modal("show");

}

function changeQuantityModalLot(e) {

    e.preventDefault();
    var tr = $(this).parent().parent();
    var existence = parseFloat($(tr).find('input[data-existence]').val());
    var Amount = parseFloat($(tr).find('input[data-lotquantity]').val());

    if (Amount > existence) {
        alertModal(labels.error, labels.ExceedTheExistenceInTheLot, 'fa fa-times-circle');
        $(tr).find('input[data-lotquantity]').val('')
        return;
    }

    if (parseFloat(Amount) < 0) {
        Amount = 1;
        $(val).find('input[data-lotquantity]').val(1);
    }


    var row = $('#DtModalMP tbody tr');

    var Total = 0;

    $.each(row, function (i, val) {
        var Amount = $(val).find('input[data-lotquantity]').val();

        if (Amount === undefined || Amount === null || Amount === "")
            Amount = 0;

        if (parseFloat(Amount) < 0) {
            Amount = 0;
            $(val).find('input[data-lotquantity]').val();
        }

        Total += parseFloat(Amount);


    });

    $('#AmountMP').val(Total);

}
function changeQuantityModalLotPT(e) {

    e.preventDefault();
    var tr = $(this).parent().parent();
    var existence = parseFloat($(tr).find('input[data-existencePT]').val());
    var Amount = parseFloat($(tr).find('input[data-lotquantityPT]').val());

    if (Amount > existence) {
        alertModal(labels.error, labels.ExceedTheExistenceInTheLot, 'fa fa-times-circle');
        $(tr).find('input[data-lotquantityPT]').val('')
        return;
    }

    if (parseFloat(Amount) < 0) {
        Amount = 1;
        $(val).find('input[data-lotquantityPT]').val(1);
    }


    var row = $('#DtModalPT tbody tr');

    var Total = 0;

    $.each(row, function (i, val) {
        var Amount = $(val).find('input[data-lotquantityPT]').val();

        if (Amount === undefined || Amount === null || Amount === "")
            Amount = 0;

        if (parseFloat(Amount) < 0) {
            Amount = 0;
            $(val).find('input[data-lotquantityPT]').val();
        }

        Total += parseFloat(Amount);


    });

    $('#AmountPT').val(Total);

}

function addTbArticleMP() {

    if (validateMP())
        return;

    $("#modalArticlesMP").appendTo("body").modal("hide");

    var cmbArticles = $('#cmbArticlesMP').select2('data');
    var UnitMeasure = $('#UnitMeasureIdMP').select2('data');
    var Amount = $('#AmountMP').val();
    var Comments = $('#ComentsMP').val();
    var AverageCost = $('#AverageCost').val();

    if (AverageCost !== "" && AverageCost !== null)
        AverageCost = parseFloat(AverageCost).toFixed(4);

     
    var tbody = $('#dtMP tbody'); 
    var row = $('#dtMP tbody tr');

    var Lots = $('#DtModalMP>tbody tr');

    var countLot = row.length;
    $.each(Lots, function (index, row) {
        var Amount = parseFloat($(row).find('input[data-lotquantity]').val()) || 0; 
        if (Amount != 0)
            countLot += 1;
    });
    if (countLot != 1) {
        alertModal(labels.error, "Solo puede selecionar 1 lote", 'fa fa-times-circle');
        return;
    }
    var ArticleMPExist = false; 
    $.each(row, function (i, val) {
        var Article = $(val).find('input[data-ArticleMP]');

        if (Article.val() == cmbArticles[0].id) {
            ArticleMPExist = true;
        }
    }); 
    if (ArticleMPExist === true) {
        alertModal(labels.error, labels.ErrorDuplicateData, 'fa fa-times-circle');
        cleanModalInputsMP();
        return;
    } 
     
    $.each(Lots, function (index, row) {

        var jsonLots = [];
        var LotId = parseFloat($(row).find('input[data-lotId]').val());
        var Lot = parseFloat($(row).find('input[data-lot]').val());
        var LotItemFolio = parseFloat($(row).find('input[data-lotitemfolio]').val());
        var existence = parseFloat($(row).find('input[data-existence]').val());
        var Amount = parseFloat($(row).find('input[data-lotquantity]').val()) || 0;
        var averagecost = parseFloat($(row).find('input[data-averagecost]').val());

        if (Amount != 0) {
            AverageCost = averagecost;


            jsonLots.push({
                LotId: LotId,
                Lot: Lot,
                LotItemFolio: LotItemFolio,
                Existence: existence,
                Quantity: Amount,
            });


            var index = tbody.children().length;
            var tbody_html = htmlAddItemsMP(index, cmbArticles[0].id, cmbArticles[0].text, UnitMeasure[0].id, UnitMeasure[0].text, Amount, Comments, JSON.stringify(jsonLots), AverageCost);
            $(tbody_html).appendTo(tbody);
        }

    });


    $(".numeric").forceNumeric();
    $(".btnDeleteItemMP").click(deleteArticleMP);
    cleanModalInputsMP();
    total();
    disabledWarehouse();
    $('.btn_viewLots').click(viewLotsMP);
    setTimeout(function () {
        $("#modalArticles").appendTo("body").modal("show");
    }, 500);

}

function validateMP() {
    var cmbArticles = $('#cmbArticlesMP').val();
    var UnitMeasureId = $('#UnitMeasureIdMP').val();
    var Amount = $('#AmountMP').val();
    var Coments = $('#ComentsMP').val();

    var error = false;




    if (cmbArticles === null || cmbArticles === "" || cmbArticles === undefined) {
        AddClassValidation(false, 'cmbArticlesMP', labels.Required)
        error = true;
    }
    else
        AddClassValidation(true, 'cmbArticlesMP', '')

    if (UnitMeasureId === null || UnitMeasureId === "" || UnitMeasureId === undefined) {
        AddClassValidation(false, 'UnitMeasureIdMP', labels.Required)
        error = true;
    }
    else
        AddClassValidation(true, 'UnitMeasureIdMP', '')


    if (Amount === null || Amount === "" || Amount === undefined) {
        AddClassValidation(false, 'AmountMP', labels.Required + " " + labels.GreaterThan + " 0")
        error = true;
    }
    else {
        var Amount1 = parseFloat(Amount);
        if (Amount1 === 0 || Amount1 <= 0 || Amount1 === undefined) {
            AddClassValidation(false, 'AmountMP', labels.Required + " " + labels.GreaterThan + " 0")
            error = true;
        }

        else
            AddClassValidation(true, 'AmountMP', '')
    }

    return error;
}

function deleteArticleMP(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();
    updateIndex_DT_MP();
    disabledWarehouse(); 
    total();
}

function updateIndex_DT_MP() {
    var index = 0;
    var tbody = $("#dtMP tbody tr");


    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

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
        tr.find('textarea').each(function (i, element) {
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

function htmlAddItemsMP(index, ArticleId, Article, UnitMeasurementId, UnitMeasurement, Amount, Comments, JsonLots, AverageCost) {

    var html = '<tr>';

    html += '<td>';
    html += '<input  type="hidden" id="Product_MP[' + index + '].JsonLots" name="Product_MP[' + index + '].JsonLots" class="form-control" data-jsonlotmp="" value=' + JsonLots + '>';
    html += '<input  type="hidden" id="Product_MP[' + index + '].Index" name="Product_MP[' + index + '].Index" class="form-control"  value="' + index + '">';
    html += '<input  type="hidden" id="Product_MP[' + index + '].ArticleId" name="Product_MP[' + index + '].ArticleId" class="form-control"  value="' + ArticleId + '" data-ArticleMP>';
    html += '<input  type="hidden" id="Product_MP[' + index + '].Article" name="Product_MP[' + index + '].Article" class="form-control"  value="' + Article + '">';
    html += '<span>' + Article + '</span>'
    html += '</td>';

    html += '<td>';
    html += '<input  type="hidden" id="Product_MP[' + index + '].UM" name="Product_MP[' + index + '].UM" class="form-control"  value="' + UnitMeasurement + '">';
    html += '<input  type="hidden" id="Product_MP[' + index + '].UMId" name="Product_MP[' + index + '].UMId" class="form-control"  value="' + UnitMeasurementId + '">';
    html += '<span>' + UnitMeasurement + '</span>'
    html += '</td>';

    html += '<td align="right">';
    html += '<input  type="hidden" id="Product_MP[' + index + '].AverageCost" name="Product_MP[' + index + '].AverageCost" class="form-control" data-averagecost=""  value="' + AverageCost + '">';
    html += '<span> $' + AverageCost + '</span>'
    html += '</td>';


    html += '<td>';
    html += '<div class="input-group">';
    html += '<input readonly="readonly"  type="number" id="Product_MP[' + index + '].Amount" name="Product_MP[' + index + '].Amount" class="form-control numeric text-right" data-AmountArticleMP=""  min="1" value="' + Amount + '">';
    html += '<div class="input-group-append">'
    html += '<button class="btn btn-outline-success btn-group-xs btn-xs " type="button">';
    html += '<i class="fas fa-boxes"></i>';
    html += '</button>';
    html += '</div>';
    html += '</div>';
    html += '</td>';

    html += '<td>';
    html += '<textarea id="Product_MP[' + index + '].Comments" name="Product_MP[' + index + '].Comments" class="form-control" rows="2" maxlength="300">' + Comments + '</textarea>';
    html += '</td>';

    html += '<td>';
    html += '<button type="button"  class="btn btn-outline-danger btn-xs btnDeleteItemMP"><i class="far fa-trash-alt"></i></button>';
    html += '</td>';

    html += '</tr>';

    return html;

}

function cleanModalInputsMP() {
    $('#cmbArticlesMP').val(null).change();
    $('#UnitMeasureIdMP').val(null).change();
    $('#AmountMP').val('');
    $('#ComentsMP').val('');
    $('#DtModalMP>tbody tr').remove();

}

function OpenModalAddArticlePT() {



    $('#tittleModalAdd').html(labels.ConvertedMaterial);
    $("#modalArticlesPT").appendTo("body").modal("show");
}

function addTbArticlePT() {


    if (validatePT())
        return;

    $("#modalArticlesPT").appendTo("body").modal("hide");

    var cmbArticles = $('#cmbArticlesPT').select2('data');
    var UnitMeasure = $('#UnitMeasureIdPT').select2('data');
    var Amount = $('#AmountPT').val();
    var UnitCost = $('#UnitCostPT').val();
    var ReceptionDate = $('#ReceptionDate').val();
    var ExpirationDate = $('#ExpirationDate').val();
    var Comments = $('#ComentsPT').val();
    //var UnitCostPercentage = $("#Product_MP[0].AverageCost").val();
    //var UnitCost = $("#Product_MP[0].AverageCost").val();//se calculara posterior al agregar a la tabla 

    var jsonLots = [];

    var jsonLots = [];
    var Lots = $('#dtMP>tbody tr');
    //$.each(Lots, function (index, row) {
    //    UnitCost = parseFloat($(row).find('input[data-averagecost]').val()); 
    //});

    var tbody = $('#dtPT tbody');
    var row = $('#dtPT tbody tr');
    var ArticlePTExist = false;
    $.each(row, function (i, val) {
        var Article = $(val).find('input[data-ArticlePT]');

        if (Article.val() == cmbArticles[0].id) {
            ArticlePTExist = true;
        }
    });
    if (ArticlePTExist === true) {
        alertModal(labels.error, labels.ErrorDuplicateData, 'fa fa-times-circle');
        cleanModalInputsPT();
        return;
    }
    var index = tbody.children().length;

    var tbody_html = htmlAddItemsPT(index, cmbArticles[0].id, cmbArticles[0].text, UnitMeasure[0].id, UnitMeasure[0].text, Amount, Comments, UnitCost, JSON.stringify(jsonLots), ReceptionDate, ExpirationDate);
    $(tbody_html).appendTo(tbody);

    $(".numeric").forceNumeric();
    $(".btnDeleteItemPT").click(deleteArticleMP);
    cleanModalInputsPT();
    total();
    //totalUnitCostPT();
  /*  $('.ProductPT_PercentageUnitCost').change(totalUnitCostPT);*/
    $('.ProductPT_Amount').change(total);
    disabledWarehouse();
    setTimeout(function () {
        $("#modalArticlesPT").appendTo("body").modal("show");
    }, 500);


}

function deleteArticlePT(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();
    updateIndex_DT_PT();
    //totalUnitCostPT();
    total();
    disabledWarehouse();
}

function updateIndex_DT_PT() {
    var index = 0;
    var tbody = $("#dtPT tbody tr");

    if (tbody.length <= 0)
        $('#WarehouseId').prop('disabled', false);


    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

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
        tr.find('textarea').each(function (i, element) {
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

function htmlAddItemsPT(index, ArticleId, Article, UnitMeasurementId, UnitMeasurement, Amount, Comments, UnitCost, JsonLots, ReceptionDate, ExpirationDate) {

    var html = '<tr>';

    html += '<td>';
    html += '<input  type="hidden" id="Product_MP[' + index + '].JsonLots" name="Product_PT[' + index + '].JsonLots" class="form-control" data-jsonlotmp="" value=' + JsonLots + '>';
    html += '<input  type="hidden" id="Product_PT[' + index + '].Index" name="Product_PT[' + index + '].Index" class="form-control"  value="' + index + '" >';
    html += '<input  type="hidden" id="Product_PT[' + index + '].ArticleId" name="Product_PT[' + index + '].ArticleId" class="form-control"  value="' + ArticleId + '"data-ArticlePT>';
    html += '<input  type="hidden" id="Product_PT[' + index + '].Article" name="Product_PT[' + index + '].Article" class="form-control"  value="' + Article + '">';
    html += '<span>' + Article + '</span>'
    html += '</td>';

    html += '<td>';
    html += '<input  type="hidden" id="Product_PT[' + index + '].UM" name="Product_PT[' + index + '].UM" class="form-control"  value="' + UnitMeasurement + '">';
    html += '<input  type="hidden" id="Product_PT[' + index + '].UMId" name="Product_PT[' + index + '].UMId" class="form-control"  value="' + UnitMeasurementId + '">';
    html += '<span>' + UnitMeasurement + '</span>'
    html += '</td>';

    html += '<td align="right">';
    html += '<input  type="hidden" id="Product_PT[' + index + '].UnitCost" name="Product_PT[' + index + '].UnitCost" class="form-control" data-ProductUnitCostPT="' + UnitCost+'"  value="' + UnitCost + '">';
    html += '<span> $' + UnitCost + '</span>'
   // html += '<input   type="number" id="Product_PT[' + index + '].UnitCost" name="Product_PT[' + index + '].UnitCost" class="form-control numeric text-right ProductPT_UnitCost" data-ProductPTUnitCost="" readonly="readonly"  min="1" value="' + UnitCost + '">';
    html += '</td>';

    html += '<td align="right">';
    html += '<input  type="hidden" id="Product_PT[' + index + '].Amount" name="Product_PT[' + index + '].Amount" class="form-control" data-AmountArticlePT="' + Amount + '"  value="' + Amount + '">';
    html += '<span>' + Amount + '</span>'
    //html += '<input   type="number" id="Product_PT[' + index + '].Amount" name="Product_PT[' + index + '].Amount" class="form-control numeric text-right ProductPT_Amount" data-AmountArticlePT=""  min="1" readonly="readonly" value="' + Amount + '">';
    html += '</td>';

    html += '<td>';
    html += '<textarea id="Product_PT[' + index + '].Comments" name="Product_PT[' + index + '].Comments" class="form-control" rows="2" maxlength="300">' + Comments + '</textarea>';
    html += '</td>';
     
    html += '<td>';
    html += '<input   id="Product_PT[' + index + '].ReceptionDate" name="Product_PT[' + index + '].ReceptionDate" class="form-control text-right ProductPT_ReceptionDate" data-ReceptionDate="" readonly="readonly" value="' + ReceptionDate + '">';
    html += '</td>';

    html += '<td>';
    html += '<input  id="Product_PT[' + index + '].ExpireDate" name="Product_PT[' + index + '].ExpireDate" class="form-control text-right ProductPT_ExpireDate" data-ExpireDate="" readonly="readonly" value="' + ExpirationDate + '">';
    html += '</td>'; 

    html += '<td>';
    html += '<button type="button"  class="btn btn-outline-danger btn-xs btnDeleteItemPT"><i class="far fa-trash-alt"></i></button>';
    html += '</td>';

    html += '</tr>';

    return html;

}

function validatePT() {
    var cmbArticles = $('#cmbArticlesPT').val();
    var UnitMeasureId = $('#UnitMeasureIdPT').val();
    var Amount = $('#AmountPT').val();

    var error = false;

    if (cmbArticles === null || cmbArticles === "" || cmbArticles === undefined) {
        AddClassValidation(false, 'cmbArticlesPT', labels.Required)
        error = true;
    }
    else
        AddClassValidation(true, 'cmbArticlesPT', '')

    if (UnitMeasureId === null || UnitMeasureId === "" || UnitMeasureId === undefined) {
        AddClassValidation(false, 'UnitMeasureIdPT', labels.Required)
        error = true;
    }
    else
        AddClassValidation(true, 'UnitMeasureIdPT', '')


    if (Amount === null || Amount === "" || Amount === undefined) {
        AddClassValidation(false, 'AmountPT', labels.Required)
        error = true;
    }
    else {
        var Amount1 = parseFloat(Amount);
        if (Amount1 === 0 || Amount1 <= 0 || Amount1 === undefined) {
            AddClassValidation(false, 'AmountPT', labels.GreaterThan + " 0")
            error = true;
        }

        else
            AddClassValidation(true, 'AmountPT', '')
    }


    return error;
}

function cleanModalInputsPT() {
    $('#cmbArticlesPT').val(null).change();
    $('#UnitMeasureIdPT').val(null).change();
    $('#AmountPT').val('');
    //$('#UnitCostPT').val('');
    $('#ComentsPT').val('');


}

function AddClassValidation(Valid, Id, text) {
    if (Valid) {
        $('#' + Id).removeClass("input-validation-error");
        $('#' + Id + 'Val').text('');
    } else {
        $("#" + Id).addClass("input-validation-error");
        $("#" + Id + "Val").text(text);
    }
}

function total() {

    var rowMP = $('#dtMP tbody tr');
    var totalMP = 0;
    var totalAverageCost = 0;
    $.each(rowMP, function (i, val) {
        var quantity = $(val).find('input[data-amountarticlemp]');

        if (quantity !== null && quantity !== undefined)
            totalMP += parseFloat(quantity.val());

        var AverageCost = $(val).find('input[data-averagecost]');

        if (AverageCost !== null && AverageCost !== undefined)
            totalAverageCost += (parseFloat(AverageCost.val()) * parseFloat(quantity.val()));

    });

    $('#tbTotalMP').html(totalMP.toFixed(4));

    $('#tbTotalAverageMP').html("$ " + totalAverageCost.toFixed(4));

    var rowPT = $('#dtPT tbody tr');
    var totalPT = 0;
    var totalAverageCostPT = 0;
    $.each(rowPT, function (i, val) {
        var quantity = $(val).find('input[data-amountarticlept]'); 
        if (quantity !== null && quantity !== undefined && quantity !== "")
            totalPT += parseFloat(quantity.val());

        var AverageCost = $(val).find('input[data-productunitcostpt]');
        if (AverageCost !== null && AverageCost !== undefined)
            totalAverageCostPT += (parseFloat(AverageCost.val()) * parseFloat(quantity.val()));

    });

    $('#tbTotalPT').html(totalPT.toFixed(4));

    $('#tbTotalAveragePT').html("$ " + totalAverageCostPT.toFixed(4));

    if (data.TransformationMaterialMerma === "False") {
        if (parseFloat(totalMP) === parseFloat(totalPT))
            $('#errorTotales').hide('slow');
        else
            $('#errorTotales').show('slow');
    } 
    else {
        if (parseFloat(totalMP) != parseFloat(totalPT)) {
            $('#MermaTotales').show('slow');
            $('#TotalMerma').text(parseFloat(totalPT) - parseFloat(totalMP));
        }
        else {
            $('#MermaTotales').show('slow');
            $('#TotalMerma').text(parseFloat(totalPT) - parseFloat(totalMP));
        }

        if (parseFloat(totalAverageCost) != parseFloat(totalAverageCostPT)) {
            $('#MermaTotales').show('slow');
            $('#TotalAmount').text((parseFloat(totalAverageCostPT) - parseFloat(totalAverageCost)).toFixed(4));
        }
        else {
            $('#MermaTotales').show('slow');
            $('#TotalAmount').text((parseFloat(totalAverageCostPT) - parseFloat(totalAverageCost)).toFixed(4));
        }
    }
}

function viewLotsMP(e) {

    $('#add_articlesMP').hide();
    e.preventDefault();
    var rowMP = $(this).parent().parent().parent().parent();
    var jsonLots = $(rowMP).find('input[data-jsonlotmp]');

    var ArticleId = $(rowMP).find('input[data-articleIidmp]').val();
    var UM_MP = $(rowMP).find('input[data-umtxtmp]').val();

    $('#cmbArticlesMP').val(ArticleId).change();
    $('#UnitMeasureIdMP').html('');
    $('#UnitMeasureIdMP').append($('<option>', { value: '', text: UM_MP }));

    var jsonParseLots = JSON.parse(jsonLots.val());



    $('#DtModalMP>tbody tr').remove();

    var html = "";
    $.each(jsonParseLots, function (index, value) {
        html += '<tr>';

        html += '<td>';
        html += '<input class="form-control" id="LotId" data-LotId type="hidden" value="@item.LotId" readonly />';
        html += '<input class="form-control" id="Lot" data-Lot type="hidden" value="@item.Lot" readonly />'
        html += value.Lot;
        html += '</td>';
        html += '<td>';
        html += '<input class="form-control" id="LotItemFolio" data-LotItemFolio type="hidden" value="@item.LotItemFolio" readonly />';
        html += value.LotItemFolio;
        html += '</td>';
        html += '<td>';
        html += '<input class="form-control" id="Existence" data-Existence type="hidden" value="@item.Existence" readonly />';
        html += 'N/A';
        html += '</td>';
        html += '<td>';
        html += '<input class="form-control numeric text-right modalLotQuantity" id="LotQuantity" data-LotQuantity type="number" min="0" step="1" value="' + value.Quantity + '" disabled="" />';
        html += '</td>';
        html += '</tr>';
    });


    $('#DtModalMP>tbody').append(html);
    $(".numeric").forceNumeric();
    $('.modalLotQuantity').change(changeQuantityModalLot);
    $("#modalArticlesMP").appendTo("body").modal("show");
}

function totalUnitCostPT() {
    //MP
    var rowMP = $('#dtMP tbody tr');
    var totalMP = 0;
    var subTotalAverageCostMP = 0;
    $.each(rowMP, function (i, val) {

        var quantity = $(val).find('input[data-amountarticlemp]');

        if (quantity !== null && quantity !== undefined)
            totalMP += parseFloat(quantity.val());  
        var AverageCost = $(val).find('input[data-averagecost]');

        if (AverageCost !== null && AverageCost !== undefined)
            subTotalAverageCostMP += parseFloat(AverageCost.val());


    });

    var totalAverageCostMP = subTotalAverageCostMP * totalMP;



    //PT
    var rowPT = $('#dtPT tbody tr');
    var totalPT = 0;
    var TotalPercentage = 0;
    $.each(rowPT, function (i, val) {

        var quantity = $(val).find('input[data-amountarticlept]');

        if (quantity !== null && quantity !== undefined && quantity !== "")
            totalPT += parseFloat(quantity.val());

        var percentage = $(val).find('input[data-productptpercentageunitcost]');

        if (percentage !== null && percentage !== undefined && percentage !== "") {
            TotalPercentage += parseFloat(percentage.val());
            var unitCost = ((parseFloat(totalAverageCostMP) / 100).toFixed(4) * parseFloat(percentage.val()).toFixed(4)) / parseFloat(quantity.val()).toFixed(4);
            $(val).find('input[data-productptunitcost]').val(parseFloat(unitCost).toFixed(4));
        } 
    });



    if (parseFloat(TotalPercentage) > 100) {
        alertModal(labels.warning, labels.TheSumOfTheValuesMustBe + "100 %", 'fa fa-times-circle');
        $("#tbTotalPercentagePT").html('<span class="badge badge-warning">' + TotalPercentage + '%</span>');
    } else {
        $("#tbTotalPercentagePT").html(parseFloat(TotalPercentage).toFixed(2) + " %");
    } 
}

function disabledWarehouse() {


    var rowPT = $('#dtPT tbody tr');
    var rowMP = $('#dtMP tbody tr');

    if (rowPT.length <= 0 && rowMP.length <= 0) {
        $('#WarehouseId').prop('disabled', false);
    } else {

        $('#WarehouseId').prop('disabled', true);
    }
}
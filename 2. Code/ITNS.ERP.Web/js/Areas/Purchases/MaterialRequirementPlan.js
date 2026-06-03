'use stric';
$(start);

function start() {

    $('#warehouseError').hide();
    $('#GroupArticleError').hide();
    $('#TypeArticleError').hide();
    $('#btnSearch').click(search);
    $('#TypeArticle').change(getWarehouses);
    getWarehouses();
    //$('#Warehouse').change(getArticles);
    
}
function search() {
    var TypeArticle = $('#TypeArticle').val();

    if (TypeArticle === null || TypeArticle === "") {
        $('#TypeArticleError').show();
        return;
    } else {
        $('#TypeArticleError').hide();
    }
    var GroupArticle = $('#GroupArticle').val();

    if (GroupArticle === null || GroupArticle === "") {
        $('#GroupArticleError').show();
        return;
    } else {
        $('#GroupArticleError').hide();
    }

    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#ReportsForm').submit();
};

function getWarehouses() {

    $('#Warehouse').html('');
    var TypeArticle = $('#TypeArticle').val();
    if(TypeArticle === null || TypeArticle === "")
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetWarehouseForTypeArticle
        , method: 'POST'
        , data: { TypeArticle: TypeArticle }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }


        $('#Warehouse').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Warehouse').append($('<option>', {
                value: item.Value
                , text: item.Text
                //, Selected: item.Selected
            }));
        });

        if (dataValues.JsonWarehouses != "")
            $('#Warehouse').val(JSON.parse(dataValues.JsonWarehouses)).change();
        
        
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}

function getArticles() {

    $('#Article').html('');

    var WarehouseId = $('#Warehouse').val();
    var TypeArticle = $('#TypeArticle').val();

    if (WarehouseId === null || WarehouseId === "")
        return;


    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetArticlesForWarehouse
        , method: 'POST'
        , data: { WarehouseId: WarehouseId, TypeArticle: TypeArticle }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }


        $('#Article').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Article').append($('<option>', {
                value: item.Value
                , text: item.Text
                //, Selected: item.Selected
            }));
        });

        
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}
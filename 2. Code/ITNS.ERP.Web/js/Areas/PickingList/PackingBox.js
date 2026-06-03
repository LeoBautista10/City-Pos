 

$(start);

function start() {
    Val0();
}

$('#btnNewBox').click(function () {
    var cmbProvider = $('#cmbProvider').val(); 

    if (cmbProvider !== '' && cmbProvider !== null) {
        $("#MSCannerBox").appendTo("body").modal("show");

        setTimeout(function () {
            $('#LotItemFolioScan').focus();
            $('#LotItemFolioScan').val('');
            $('#dtbox tbody').html('');
            $('#dtProduct tbody').html('');
            $("#LotItemFolioVal").text('');
        }, 300);
    }
    else {
        alertModal(labels.information, "Seleccione proveedor de logística", 'fa fa-times-circle');
    }
});
 
$('#LotItemFolioScan').change(function () {
    var tr = $('#dtArticle tbody tr');
    $("#LotItemFolioVal").text('');
    var LotItemFolio = $('#LotItemFolioScan').val();

    if (LotItemFolio === '' || LotItemFolio === null) {
        $('#LotItemFolioScan').val('');
        return;
    }

    var Exists = false;

    $.each(tr, function (i, e) {
        var _LotItemFolio = $(e).find('input[data-LotItemFolio]').val();
        var Quantity = $(e).find('input[data-Quantity]').val();

        if (LotItemFolio === _LotItemFolio && Quantity != 0) {
            Exists = true;
            return false;
        }
    });

    if (Exists) {
        addArticleAut();
    }
    else {
        GetArticleInventory();
    }
});
 
function addArticleAut() {
    var AddLotItemFolio = $('#LotItemFolioScan').val();
    var AddQuantity = 1;

    if (AddLotItemFolio !== '' && AddLotItemFolio !== null
        && AddQuantity !== '' && AddQuantity !== null)
    {
        showLoading(labels.processing);

        var tr = $('#dtArticle tbody tr');
        var trp = $('#dtProduct tbody tr');

        $.each(tr, function (i, e) {
            var tr_LotItemFolio = $(e).find('input[data-LotItemFolio]').val(); 
            if (AddLotItemFolio === tr_LotItemFolio) {
                var $tr_Quantity = $(e).find('input[data-Quantity]');
                var Article = $(e).find('input[data-Article]').val() ;
                var LotItemFolio = parseFloat($(e).find('input[data-LotItemFolio]').val());
                var Serie =  $(e).find('input[data-Serie]').val() ;
                var Lot = parseFloat($(e).find('input[data-Lot]').val());
              
                if ($tr_Quantity.val() !== '' && $tr_Quantity.val() !== null) {
                    var Quantity = parseFloat($tr_Quantity.val());
                    var NewQuantity = Quantity - AddQuantity;

                    $tr_Quantity.val(NewQuantity.toFixed(6));

                    var Tbody = $('#dtProduct tbody');
                    var Exist = false;
                    $.each(trp, function (ip, ep) {
                        if (AddLotItemFolio === $(ep).find('input[data-LotItemFolioBox]').val()) {
                            var $tr_Quantityp = $(ep).find('input[data-AddQuantity]');
                            var Quantityp = parseFloat($tr_Quantityp.val());
                            var NewQuantityp = Quantityp + AddQuantity;
                            $tr_Quantityp.val(NewQuantityp );
                            $(ep).find('span[data-AddQuantityString]').text(NewQuantityp);
                            Exist = true;
                        }
                    });
                   if (!Exist) {
                        Tbody.append(htmlAddSupplyTableProduct(Article, LotItemFolio, Serie, Lot, AddQuantity));
                    }
                }
                else {
                    $tr_Quantity.val(AddQuantity );  
                }

                return false;
            }
        });

        $('#LotItemFolioScan').val('');

        hideLoading();

        setTimeout(function () {
            $('#LotItemFolioScan').focus();
        }, 300);
    }
}
 
function addArticleBox(Article, LotItemFolio, Serie, Lot, AddQuantity) {
     
    var Tbody = $('#dtbox tbody');
    var tr = $('#dtbox tbody tr');

    if (tr.length == 0) {
        Tbody.append(htmlAddSupplyTableProduct(Article, LotItemFolio, Serie, Lot, AddQuantity));
    }
    else {
        var Exist = false;
        $.each(tr, function (ip, ep) {
            if (LotItemFolio+"" === $(ep).find('input[data-LotItemFolioBox]').val()) {
                    var $tr_Quantityp = $(ep).find('input[data-AddQuantity]');
                    var Quantityp = parseFloat($tr_Quantityp.val());
                    var NewQuantityp = Quantityp + AddQuantity;
                    $tr_Quantityp.val(NewQuantityp);
                    $(ep).find('span[data-AddQuantityString]').text(NewQuantityp);
                    Exist = true;
                }
            });
            if (!Exist) {
                Tbody.append(htmlAddSupplyTableProduct(Article, LotItemFolio, Serie, Lot, AddQuantity));
            } 
    }
    $('#LotItemFolioScan').val('');

    hideLoading();

    setTimeout(function () {
        $('#LotItemFolioScan').focus();
    }, 300);
}
 
function GetArticleInventory() {

    var LotItemFolio = $('#LotItemFolioScan').val();
    if (LotItemFolio != null && LotItemFolio != '') {
        showLoading(labels.processing);
        var request = $.ajax({
            url: urls.GetArticleInventory
            , method: 'POST'
            , data: { Code: LotItemFolio }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                $("#LotItemFolioVal").text('No se tiene inventario de ese producto');
                $('#LotItemFolioScan').val('');

                hideLoading();

                setTimeout(function () {
                    $('#LotItemFolioScan').focus();
                }, 300); 
                return;
            }else {
                addArticleBox(data.Article, data.LotItemFolio, data.Serie, data.Lot, data.AddQuantity)
            }
            hideLoading();

        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading(); 
        });
    }
}

function htmlAddSupplyTableProduct(Article, LotItemFolio, Serie, Lot, AddQuantity) {

    var html = '<tr style=" background-color: white;">';
    html += '<td>';
    html += '<input disabled  type="hidden" id="Article" name="Article" class="form-control input-sm text-right " data-Article=""  value="' + Article + '">';
    html += '<span>' + Article + '</span>'
    html += '</td> ';
    html += '<td class="text-right">';
    html += '<input disabled  type="hidden" id="LotItemFolioBox" name="LotItemFolioBox" class="form-control input-sm text-right" data-LotItemFolioBox=""  value="' + LotItemFolio + '">';
    html += '<span>' + LotItemFolio + '</span>'
    html += '</td> ';
    html += '<td class="text-right">';
    html += '<input disabled  type="hidden" id="Lote" name="Lote" class="form-control input-sm text-right " data-Lot=""  value="' + Lot + '">';
    html += '<span>' + Lot + '</span>'
    html += '</td> ';
    html += '<td>';
    html += '<input disabled  type="hidden" id="Serie" name="Serie" class="form-control input-sm text-right" data-Serie=""  value="' + Serie + '">';
    html += '<span>' + Serie + '</span>'
    html += '</td> ';
    html += '<td class="text-right">';
    html += '<input disabled  type="hidden" id="AddQuantity" name="AddQuantity" class="form-control " data-AddQuantity=""  value="' + AddQuantity + '">';
    html += '<span data-AddQuantityString="" >' + AddQuantity + '</span>'
    html += '</td> ';

    html += '</tr> ';

    return html;
}

$('#btnSaveBox').click(function () {

    var tr = $('#dtbox tbody tr');
    var trp = $('#dtProduct tbody tr');
    var dtfinalBox = $('#dtfinalBox tbody tr.BoxFolioCount');

    var Tbody = $('#dtfinalBox tbody');
    if (tr.length != 0 && trp.length != 0) {
        SaveBD(dtfinalBox.length + 1, tr, trp);
    }

}); 

function htmlAddNewBox(Folio, tr, trp,Id) {

    var html = '<tr class="BoxFolioCount BoxFolio' + Folio + '">';
    html += '<td rowspan="' + (tr.length + trp.length + 2) + '" style="text-align:center;  background-color: #e9ecef; "> ';
    html += '<button type = "button" onclick = "DeleteBox(' + Id + ')" class="btn btn-danger btn-xs" title = "Cancelar" > <i class="fa fa-ban"></i></button> <br /> <br />';
    html += '<a  target="_blank" href="' + urls.PDFPackingBOX +'/'+ Id + '" class="btn btn-success btn-xs" title="Etiqueta"><i class="fa fa-tag"></i></a> ';
    html += '<h6 class="no-margin no-padding">  <span class="badge badge-primary">Cerrada </span>  </h6> ';
    html += '</td>';

    html += '<td rowspan="' + (tr.length + trp.length + 2) + '" style="  text-align:center; font-weight: bold; font-size: large; background-color: #e9ecef; "> ' + $("#PILFolio").val()+' - ' + Folio + '</td>';
    html += '<td class="font-weight-bold text-center BoxArtFolio' + Folio + '" style ="background-color: #e9ecef;"  colspan="5"> Caja</td>';
    html += '<td rowspan="' + (tr.length + trp.length + 2) + '" style="  text-align:center; font-weight: bold; font-size: large; background-color: #e9ecef; "> </td>';
    html += '</tr> '; 

    $.each(tr, function (i, e) {
        var Article = $(e).find('input[data-Article]').val();
        var LotItemFolio = $(e).find('input[data-LotItemFolioBox]').val();
        var Lot = $(e).find('input[data-Lot]').val();
        var Serie = $(e).find('input[data-Serie]').val();
        var AddQuantity = $(e).find('input[data-AddQuantity]').val();
        html += htmlAddSupplyTableProduct(Article, LotItemFolio, Serie, Lot, AddQuantity);
    });


    html += '<tr>'; 
    html += '<td class="font-weight-bold text-center BoxPicFolio' + Folio + '" style ="background-color: #e9ecef;" colspan="5">Producto</td>';
    html += '</tr> ';  
    $.each(trp, function (i, e) {
        var Article = $(e).find('input[data-Article]').val();
        var LotItemFolio = $(e).find('input[data-LotItemFolioBox]').val();
        var Lot = $(e).find('input[data-Lot]').val();
        var Serie = $(e).find('input[data-Serie]').val();
        var AddQuantity = $(e).find('input[data-AddQuantity]').val();
        html += htmlAddSupplyTableProduct(Article, LotItemFolio, Serie, Lot, AddQuantity);
    });

    html += ' <tr> <td class="" style="background-color: darkslateblue;" colspan="8"></td> </tr>';
    return html;
}

function SaveBD(Folio,tr, trp) {
    var Box = [];
    var Product = [];

    var dtfinalBox = $('#dtfinalBox tbody tr.BoxFolioCount'); 
    var Tbody = $('#dtfinalBox tbody');

    $.each(tr, function (i, e) {
        Box.push({
            "Article": $(e).find('input[data-Article]').val(),
            "LotItemFolioBox": $(e).find('input[data-LotItemFolioBox]').val(),
            "Lot": $(e).find('input[data-Lot]').val(),
            "Serie": $(e).find('input[data-Serie]').val(),
            "AddQuantity": $(e).find('input[data-AddQuantity]').val() 
        });
    });
    $.each(trp, function (i, e) {
        Product.push({
            "Article": $(e).find('input[data-Article]').val(),
            "LotItemFolioBox": $(e).find('input[data-LotItemFolioBox]').val(),
            "Lot": $(e).find('input[data-Lot]').val(),
            "Serie": $(e).find('input[data-Serie]').val(),
            "AddQuantity": $(e).find('input[data-AddQuantity]').val()
        });
    });
    console.log(Box);
    console.log(Product);
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.SaveBox
        , method: 'POST'
        , data: {
            Id: $("#Id").val(),
            //cmbProvider: $("#cmbProvider").val(),
            Folio: Folio,
            Box:  Box ,
            Picking: Product 
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
        } else {
            Tbody.append(htmlAddNewBox(dtfinalBox.length + 1, tr, trp, data));
            $('#dtbox tbody').html('');
            $('#dtProduct tbody').html('');
            $("#LotItemFolioVal").text('');
            $("#MSCannerBox").modal("hide");
            hideLoading();
            Val0(); 
        }
        hideLoading(); 
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    });
}
 
function Val0() {

    $('#btnNewBox').show();
    $('#btnLogistic').hide();
    var iszero = true;
    var tr = $('#dtArticle tbody tr');
    $.each(tr, function (i, e) {
        var $tr_Quantity = $(e).find('input[data-Quantity]').val();
        if (parseFloat($tr_Quantity) != 0) {
            iszero = false;
        }
    });

    if (iszero) {
        $('#btnLogistic').show();
        $('#btnNewBox').hide();
        $('#cmbProvider').prop('disabled', true);
    }
}
 
function DeleteBox(Id) {
    $("#CancelId").val(Id)
    $("#MCancel").appendTo("body").modal("show");
}


$('#btnCancelok').click(function () {
    $("#MCancel").modal("hide");
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.DeleteBox
        , method: 'POST'
        , data: {
            Id: $("#CancelId").val()
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
        } else {
            location.reload();
        }
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    });

});
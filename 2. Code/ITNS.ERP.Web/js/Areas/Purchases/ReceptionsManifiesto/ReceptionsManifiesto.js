'use strict';
$(start);

function start() {
    $('.infoReadOnly1 :input').prop('disabled', true);
    $('#btnSave').click(onlySave);
    $('#btnGeneric').html(' ' + labels.SaveAndSend);
    getArticles()
    $('#modalArticleId').change(getInfoArticle);
    $('.UnitCost').change(subtotalChange);
    //$('#btnAddItem').click(showModal);
    $('#btnModalAddItem').click(addItemToTb);
    $('.btnDeleteArticle').click(deleteArticle);



}




function onlySave() {
    $('#SaveSendOrOnlySave').val(false);
    save();
}
function saveSend() {
    $('#SaveSendOrOnlySave').val(true);
    save();
}
function save() {
    showLoading(labels.processing);
    $('.infoReadOnly1 :input').prop('disabled', false);
    $('.infoReadOnly :input').prop('disabled', false);
    $('#btnSave').hide();
    $('#EntryOrderForm').submit();

}
function GetProviders() {
    $('#ProviderId').html('');

    var model = {
        Group: $('#GroupId').val()
    };

    if (model.Group !== null && model.Group !== "") {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetProviders
            , method: 'POST'
            , cache: false
            , data: model
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#ProviderId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#ProviderId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (dataValues.ProviderId !== '0')
                $('#ProviderId').val(dataValues.ProviderId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}
function getArticles() {
    $('#modalArticleId').html('').change();


    var Ids = dataValues.groupsIds;


    var model = {
        Service: true//$('input[name="TypePurchase"]:checked').val()
        , Group: Ids
    };

    if (model.Service === null || model.Service === "" || model.Service === undefined
        || model.Group === "" || model.Group === null
    ) {
        $('#divOpenModal').hide();
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetArticlesByGroupListTypePurchase
        , method: 'POST'
        , cache: false
        , data: { Group: JSON.parse(Ids), Service:true },
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#modalArticleId').html('');

        $('#modalArticleId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#modalArticleId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.Action === 'Detail' || dataValues.Action === 'Authorization')
            $('#divOpenModal').hide();
        else
            $('#divOpenModal').show();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
function getInfoArticle() {

    var ArticleId = $('#modalArticleId').val();
    var CurrencyId = parseInt(dataValues.currency);
        //$('#CurrencyId').val();



    $('#modalArticleCode').val(null);
    $('#modalArticleName').val(null);
    $('#modalArticleUnitOfMeasure').val(null);
    $('#modalUnitOfMeasure').html('');


    if (ArticleId === null || ArticleId === '' || CurrencyId === '' || CurrencyId === null)
        return;

    $('#btnModalAddArticle').hide();
    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetInfoArticle
        , method: 'POST'
        , cache: false
        , data: { ArticleId: ArticleId, CurrencyId: CurrencyId }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        if (data.ConversionsUnitMeasurement !== "" && data.ConversionsUnitMeasurement !== null) {
            $.each(data.ConversionsUnitMeasurement, function (index, value) {
                $('#modalUnitOfMeasure').append($('<option>', {
                    value: value.Value
                    , text: value.Text
                    , Selected: value.Selected
                }));
            });
        }


        $('#modalArticleCode').val(data.Code);
        $('#modalArticleName').val(data.Name);
        $('#modalArticleUnitOfMeasure').val(data.UnitOfMeasure);





        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
//function showModal() {
//    $('#modalAddItem').modal({ backdrop: 'static', keyboard: false })
//    $('#modalAddItem').appendTo('body').modal('show');

//}


let selectedRowIndex;
let selectedRowIndexSub;

function showModal(button) {
    selectedRowIndex = $(button).closest('tr').data('index');
    $('#modalAddItem').modal({ backdrop: 'static', keyboard: false });
    $('#modalAddItem').appendTo('body').modal('show');
}
function showModalRefresH(selectedRowIndex) {
    selectedRowIndex = selectedRowIndex;
    //$('#modalAddItem').modal({ backdrop: 'static', keyboard: false });
    $('#modalAddItem').appendTo('body').modal('show');
}
let rowIndex = 0;
function addItemToTb() {
    const inputToValidate = ['modalArticleId', 'modalUnitOfMeasure'];

    var isvalid = validateModal(inputToValidate);

    if (!isvalid)
        return;

    var articleId = $('#modalArticleId').val();
    var uMId = $('#modalUnitOfMeasure').val();
    var quantityBox = $('#QuantityBox').val();
    var kgGross = $('#kgGross').val();
    var ArticleCode = $('#modalArticleCode').val();
    var ArticleName = $('#modalArticleName').val();
    var arrticleUnitOfMeasure = $('#modalArticleUnitOfMeasure').val();
    var ObservationModal = ""; // $('#ObservationModal').val();

    if (quantityBox === '' || quantityBox <= 0 || quantityBox === "0") {
        $('#QuantityBoxError').removeClass('field-validation-valid');
        $('#QuantityBoxError').addClass('field-validation-error');
        return;
    } else {
        $('#QuantityBoxError').removeClass('field-validation-error');
        $('#QuantityBoxError').addClass('field-validation-valid');
    }

    if (kgGross === '' || kgGross <= 0 || kgGross === "0") {
        $('#kgGrossError').removeClass('field-validation-valid');
        $('#kgGrossError').addClass('field-validation-error');
        return;
    } else {
        $('#kgGrossError').removeClass('field-validation-error');
        $('#kgGrossError').addClass('field-validation-valid');
    }

    $('#modalAddItem').appendTo('body').modal('hide');
    showLoading(labels.processing);

    var tbody = $('#dtReceptionsManifiestoItems tbody');
    var rowCount = tbody.find('tr.sub-row').length;
    var index = getMaxIndexSub(selectedRowIndex);

     var   numerTarima = rowCount+1 ;

    var html = htmlToAdd(index, ArticleCode, ArticleName, articleId, arrticleUnitOfMeasure, uMId, quantityBox, kgGross, ObservationModal, selectedRowIndex, numerTarima);

    var maxIndexSub = getMaxIndexSubUlimate(selectedRowIndex);
 

    var selectedRowIndexSubCount = tbody.find('tr.sub-row[data-parentIndex="' + selectedRowIndex + '"]').length;


    var targetRow = tbody.find(`tr[data-index='${selectedRowIndex}']`);

    if (selectedRowIndexSubCount === 0) {
        $(html).insertAfter(targetRow);
    } else {
        var subRow = tbody.find(`tr.sub-row[data-indexsub='${maxIndexSub}'][data-parentIndex='${selectedRowIndex}']`);

        $(html).insertAfter(subRow);
    }



    $('.btnDeleteArticle').click(deleteArticle);
    //$('#modalArticleId').val('').change();
    //$('#modalUnitOfMeasure').val('').change();
    var amount = $('#amount').val('');
    var tara = $('#tare').val('');
    var articlecode = $('#modalarticlecode').val('');
    var articlename = $('#modalarticlename').val('');
    var arrticleunitofmeasure = $('#modalarticleunitofmeasure').val('');
    var observationmodal = "";
    $('#QuantityBox').val('');
    $('#kgGross').val('');
    //  //disabledinputs();
   

    setTimeout(function () {
        $('#modalAddItem').appendTo('body').modal('show');
    }, 500);

    hideLoading();
    
}



function getMaxIndexSubUlimate(parentIndex) {
    var tbody = $('#dtReceptionsManifiestoItems tbody');
    var maxIndexSub =0;

    // Buscar todas las sub-filas con el mismo parentIndex
    tbody.find('tr.sub-row[data-parentIndex="' + parentIndex + '"] ').each(function () {
        var indexSub = $(this).data('indexsub');
        if (indexSub > maxIndexSub) {
            maxIndexSub = indexSub;
        }
    });

    // Si no hay sub-filas, maxIndexSub será -1, y devolveremos 0.
    return maxIndexSub ;
}

function getMaxIndexSub(parentIndex) {
    var tbody = $('#dtReceptionsManifiestoItems tbody');
    var maxIndexSub = -1;

    
    tbody.find('tr.sub-row[data-parentIndex="' + parentIndex + '"]').each(function () {
        var indexSub = $(this).data('indexsub');
        if (indexSub > maxIndexSub) {
            maxIndexSub = indexSub;
        }
    });

   
    return maxIndexSub + 1;
}


function subtotalChange(e) {

    var row = $(this).parent().parent();

    var totalweight = $(row).find('input[data-totalweight]').val();
    var unitcost = $(row).find('input[data-unitcost]').val();
    if (parseFloat(unitcost) <= 0) {
        unitcost = 0;
        $(row).find('input[data-unitcost]').val(0)
    }


    var Subtotal = parseFloat(totalweight) * parseFloat(unitcost);

    $(row).find('input[data-subtotal]').val(Subtotal.toFixed(2));

    totalCost();




}
function deleteArticle(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();

    updateIndexTableArticle();
    var trows = $("#dtEntryOrdersItems tbody tr");

    if (trows.length === 0) {
        $('#GroupId').prop('disabled', false);
        //$('.rbt_TypePurchase').prop('disabled', false);
        //$('#CurrencyId').prop('disabled', false);
    }
    disabledInputs();
 
}
function updateIndexTableArticle() {
    var index = 0;
    var tbody = $("#dtEntryOrdersItems tbody tr");

    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/\d+/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/\d+/g, index);
            }

            input.attr('id', id).attr('name', name);
        });

        tr.find('textarea').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/\d+/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/\d+/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
        index++;
    });
}
function validateModal(inputToValidate) {

    var valid = true;

    $.each(inputToValidate, function (index, valor) {
        var input = $('#' + valor).val();

        if (input === "" || input === null || input === undefined) {

            $('#' + valor + "Val").removeClass("field-validation-valid");
            $('#' + valor + "Val").addClass("field-validation-error");
            valid = false;
        } else {


            $('#' + valor + "Val").removeClass("field-validation-error");
            $('#' + valor + "Val").addClass("field-validation-valid");


        }

    });

    return valid;
}
function getForeingProvider() {
    var Id = $('#ProviderId').val();

    if (Id === null || Id === "")
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetProviderForeing
        , method: 'POST'
        , cache: false
        , data: { ProviderId: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }


        var retention = true;
        if ($('input[name="TypePurchase"]:checked').val() === "False")
            retention = false;

        //showHideDivRentention(data, retention);
        $('#ProviderForeign').val(data);
        if (data == false)
            $('.withIVA').show();
        else
            $('.withIVA').hide();


        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}
function htmlToAdd(index, ArticleCode, ArticleName, ArticleId, UMCode, UMId, quantityBox, kgGross, ObservationModal, parentIndex, numerTarima) {


    var kgGross = parseFloat(kgGross).toFixed(2);
    var quantityBox = parseFloat(quantityBox);
    var BoxWt = parseFloat(dataValues.BoxWt);
    var pallet = parseFloat(dataValues.PalletWt);

    var operation = ((quantityBox * BoxWt) + pallet)
    var KgNetos = parseFloat(kgGross - operation).toFixed(2);
    var total = (KgNetos / quantityBox).toFixed(4);

    //if (numerTarima === -1)
    //    numerTarima = 0;
    var displayIndex = numerTarima ;

    var html = '<tr class="sub-row" data-indexSub="' + (index) + '"  data-child="' + parentIndex + '"  data-parentIndex="' + parentIndex + '"   >';


    html += '<td>';
    html += '<input type="number" id="Item[' + parentIndex + '].Manifiesto[' + index + '].NumberPallet" name="Item[' + parentIndex + '].Manifiesto[' + index + '].NumberPallet" class="form-control numeric " data-netweight="" value=' + displayIndex + ' readonly />';
    html += '</td>'

    html += '<td>';
    html += '<input type="number" id="Item[' + parentIndex + '].Manifiesto[' + index + '].NumberBox"  name="Item[' + parentIndex + '].Manifiesto[' + index + '].NumberBox" class="form-control numeric text-right" data-netweight="" value=' + quantityBox + ' readonly />';
    html += '</td>'

    html += '<td>';
    html += '<input type="number" id="Item[' + parentIndex + '].Manifiesto[' + index + '].GrossWeigth"  name="Item[' + parentIndex + '].Manifiesto[' + index + '].GrossWeigth" class="form-control numeric text-right" data-netweight="" value=' + kgGross + ' readonly />';
    html += '</td>'

    html += '<td>';
    html += '<input type="" id="Item[' + parentIndex + '].Manifiesto[' + index + '].NetWeigth"  name="Item[' + parentIndex + '].Manifiesto[' + index + '].NetWeigth" class="form-control  text-right" data-netweight="" value=' + KgNetos + ' readonly />';
    html += '</td>'

    html += '<td>';
    html += '<input type="hidden" id="Item[' + parentIndex + '].Manifiesto[' + index + '].ArticleId"  name="Item[' + parentIndex + '].Manifiesto[' + index + '].ArticleId"  value="' + ArticleId + '"/>';
    html += '<input type="text" id="Item[' + parentIndex + '].Manifiesto[' + index + '].Article"  name="Item[' + parentIndex + '].Manifiesto[' + index + '].Article"  value="' + ArticleCode + '|' + ArticleName.replace(/"/g, '&quot;') + '" class="form-control text-left" readonly />';
    html += '</td>'



    html += '<td>';
    html += '<input type="number" id="Item[' + parentIndex + '].Manifiesto[' + index + '].PalletWeigth"  name="Item[' + parentIndex + '].Manifiesto[' + index + '].PalletWeigth" class="form-control numeric text-right" data-netweight="" value=' + pallet + ' readonly />';
    html += '</td>'
   

   

    html += '<td>';
    html += '<input type="number" id="Item[' + parentIndex + '].Manifiesto[' + index + '].BoxAverageWeigth"  name="Item[' + parentIndex + '].Manifiesto[' + index + '].BoxAverageWeigth" class="form-control tara numeric text-right" data-tara="" value=' + total + ' readonly min="0" />';
    html += '</td>'


    html += '<td>';

    html += '<button  type="button" class="btn btn-outline-danger btn-xs btnDeleteArticle">';
    html += '<i class="far fa-trash-alt"></i></button>';
    html += '</td>';
    html += '</tr>';

    return html;
}
$('.trToggle').click(function (e) {

    $('.item_' + $(this).attr("data-itemid")).toggle();

    var icon = $(this).find("i");

    if (icon.hasClass("fas fa-angle-double-down")) {
        icon.removeClass("fas fa-angle-double-down");
        icon.addClass("fas fa-angle-double-up");

    } else {
        icon.removeClass("fas fa-angle-double-up");
        icon.addClass("fas fa-angle-double-down");
    }


});
function configConnectionToHub() {
    //Referencia al proxy autogenerado para el hub (concentrador).
    var chat = $.connection.eRPHub;
    //-----PARTE 2 (Opcional): JQUERY PARA CONTAR LOS CLIENTES CONECTADOS-----/
    //Crear una función que el hub (concentrador) puede devolver la llamada para mostrar mensajes.
    //chat.client.mostrarConectados = function (contador) {
    //    $("#cantidad").html(contador);
    //}
    //-----FIN PARTE 2-----/
    //Crear una función que el hub (concentrador) puede devolver la llamada para mostrar mensajes.
    chat.client.addNuevoMensajeEnPagina = function (nombre, mensaje) {
        if (nombre == $('#DeviceCode').val()) {

            if ($("#Amount").is(":focus")) {
                $("#Amount").val(mensaje);
            } else {

                if ($("#Tare").is(":focus")) {
                    if (!$('#TareManual').is(":checked"))
                        $("#Tare").val(mensaje);
                }
            }
        }

    };
    ;
    //Iniciar la conexión al Hub, Esto es muy importante, si no se inicializa no tenra conexion.
    $.connection.hub.start().done(function () {
        $('#enviarmensaje').click(function () {

        });
    });
}
function disabledInputs() {
    var dt = $('#dtEntryOrdersItems tbody tr')

    if (dt.length > 0) {
        $('#LocationId').prop('disabled', true);
        $('#GroupId').prop('disabled', true);
        $('#WarehouseId').prop('disabled', true);
        $('#DepartmentId').prop('disabled', true);
    } else {
        $('#LocationId').prop('disabled', false);
        $('#GroupId').prop('disabled', false);
        $('#WarehouseId').prop('disabled', false);
        $('#DepartmentId').prop('disabled', false);
    }
}
'use strict';
$(start);

function start() {
    $('.infoReadOnly1 :input').prop('disabled', true);
    $('#ProviderId').prop('disabled', false)
    $('#btnSave').click(onlySave);
    $('#btnGeneric').click(saveSend);
    $('#btnGeneric').html(labels.saveSend);

    switch (dataValues.Action) {
        case "Create":
            configConnectionToHub();
            break;
        case "Edit":
            configConnectionToHub();
            $('#LocationId').prop('disabled', true);
            $('#GroupId').prop('disabled', true);
            $('#WarehouseId').prop('disabled', true);
            $('#DepartmentId').prop('disabled', true);
            break;
        case "AddCost":
            $('#LocationId').prop('disabled', true);
            $('#GroupId').prop('disabled', true);
            $('#WarehouseId').prop('disabled', true);
            $('#btnAddItem').prop('disabled', true);
            $('#btnAddItem').hide();
            $('#DeviceId').prop('disabled', true);
            break;
        case "Detail":
            $('.infoReadOnly1 :input').prop('disabled', true);
            $('.infoReadOnly :input').prop('disabled', true);
            $('.UnitCost').prop('disabled', true);
            $('#btnAddItem').hide();
            break;
        case "ReturnItems":
            $('.tara').prop('disabled', true);
            
            $('#btnAddItem').prop('disabled', true);
            $('.infoReadOnly :input').prop('disabled', true);
            $('.ToReturn').prop('disabled', false);
            $('#btnAddItem').hide();
            break;
    }

    $('#LocationId').change(getDepartament);
    $('#ProviderId').change(getDeafultDataProvider);
    $('#GroupId').change(groupChange); 
    $('#modalArticleId').change(getInfoArticle);
   
    groupChange();
    getDeafultDataProvider();
    getDepartament();
    getForeingProvider();

    $('.UnitCost').change(subtotalChange);
    TotalItems();
    totalCost();
    $('#btnAddItem').click(showModal);
    $('#btnModalAddItem').click(addItemToTb);
    $('.tara').change(taraChange);
    $('#Tare').change(taraModalChange);
    $('#DeviceId').change(deviceChange);
    deviceChange();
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
function getDepartament() {
    var Id = $('#LocationId').val();
    $('#DepartmentId').html('');
    if (Id === null || Id === "")
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDepartament
        , method: 'POST'
        , cache: false
        , data: { LocationdId: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        var DepartmentId = '';
        $('#DepartmentId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#DepartmentId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
            if (item.Selected == true)
                DepartmentId = item.Value;


        });
        if (dataValues.DepartamentId !== "" && dataValues.DepartamentId !== null && dataValues.DepartamentId !== 0)
            $('#DepartmentId').val(dataValues.DepartamentId).change();
        else
            $('#DepartmentId').val(DepartmentId).change();


        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function getDeafultDataProvider() {
    var Id = $('#ProviderId').val();

    if (Id === null || Id === "")
        return;
    getForeingProvider();

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDeafultDataProvider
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

        $('#ProviderForeign').val(data.Foreign);

        if (data.Foreign) {
            $('.ProviderForeign').show('slow');
            $('.ZeroRateCompany').hide('slow');

        }
        else {
            $('.ProviderForeign').hide('slow');

            if ($('input[name="TypePurchase"]:checked').val() === 'True')
                $('.ZeroRateCompany').show('slow');
        }

        if (dataValues.CurrencyId !== "" && dataValues.CurrencyId !== null && dataValues.CurrencyId !== 0)
            $('#CurrencyId').val(dataValues.CurrencyId).change();
        else
            $('#CurrencyId').val(data.CurrencyId).change();

        if (dataValues.PayTemrId !== "" && dataValues.PayTemrId !== null && dataValues.PayTemrId !== 0)
            $('#PaymentTermsId').val(dataValues.PayTemrId).change();
        else
            $('#PaymentTermsId').val(data.PaymentTermId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function groupChange() {
    var GroupId = $('#GroupId').val();
    if (GroupId !== null || GroupId !== "") {
        GetProviders();
        getArticles();
    }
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

    var model = {
        Service: true//$('input[name="TypePurchase"]:checked').val()
        , Group: $('#GroupId').val()
    };

    if (model.Service === null || model.Service === "" || model.Service === undefined
        || model.Group === "" || model.Group === null
    ) {
        $('#divOpenModal').hide();
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetArticlesByGroupTypePurchase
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
    var CurrencyId = $('#CurrencyId').val();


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

function showModal() {
    $('#modalAddItem').modal({ backdrop: 'static', keyboard: false })  
    $('#modalAddItem').appendTo('body').modal('show');

}

function addItemToTb() {

    const inputToValidate = ['modalArticleId', 'modalUnitOfMeasure', 'Amount'];

    var isvalid = validateModal(inputToValidate);

    if (isvalid == false)
        return;

    var articleId = $('#modalArticleId').val();
    var uMId = $('#modalUnitOfMeasure').val();
    var amount = $('#Amount').val();
    var tara = $('#Tare').val();
    var ArticleCode = $('#modalArticleCode').val();
    var ArticleName = $('#modalArticleName').val();
    var arrticleUnitOfMeasure = $('#modalArticleUnitOfMeasure').val();
    var ObservationModal = "";// $('#ObservationModal').val();

    if (amount <= 0 || amount == "0") {
        $('#AmountVal').removeClass('field-validation-valid')
        $('#AmountVal').addClass("field-validation-error");
        return;
    } else {
        $('#AmountVal').removeClass("field-validation-error");
        $('#AmountVal').addClass('field-validation-valid')
    }

    $('#modalAddItem').appendTo('body').modal('hide');
    showLoading(labels.processing);

    var tbody = $('#dtEntryOrdersItems tbody');
    

    var index = tbody.children().length;

    var html = htmlToAdd(index, ArticleCode, ArticleName, articleId, arrticleUnitOfMeasure, uMId, amount, tara, ObservationModal);

    $(html).appendTo(tbody);

    $('.btnDeleteArticle').click(deleteArticle);
    TotalItems();
    $('.tara').change(taraChange);



    $('#modalArticleId').val('').change();
    $('#modalUnitOfMeasure').val('').change();
    var amount = $('#Amount').val('');
    var tara = $('#Tare').val('');
    var ArticleCode = $('#modalArticleCode').val('');
    var ArticleName = $('#modalArticleName').val('');
    var arrticleUnitOfMeasure = $('#modalArticleUnitOfMeasure').val('');
    var ObservationModal = "";

    disabledInputs();
    setTimeout(function () {
        $('#modalAddItem').appendTo('body').modal('show');
    }, 500);




    hideLoading();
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
    TotalItems();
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

function htmlToAdd(index, ArticleCode, ArticleName, ArticleId, UMCode, UMId, amount, Tara, ObservationModal) {

    var AmountVal = parseFloat(amount);
    var taraVal = 0;

    if (Tara === "" || Tara === null || Tara === undefined)
        taraVal = 0;
    else 
        taraVal = parseFloat(Tara);
    
    

    var total = AmountVal - taraVal;

    var html = '<tr>';
    html += '<td>';
    html += '<input type="hidden" id="Lst_EntryNoteItems[' + index + '].ArticleId" name="Lst_EntryNoteItems[' + index + '].ArticleId" value="' + ArticleId + '"/>';
    html += '<input type="text" id="Lst_EntryNoteItems[' + index + '].Article" name="Lst_EntryNoteItems[' + index + '].Article" value=' + ArticleCode + '|' + ArticleName +' class="form-control" readonly />';
    html += '</td>'
    html += '<td>';
    html += '<input type="hidden" id="Lst_EntryNoteItems[' + index + '].UnitOfMeasureConversionId" name="Lst_EntryNoteItems[' + index + '].UnitOfMeasureConversionId" value=' + UMId+' />';
    html += '<input type="text" id="Lst_EntryNoteItems[' + index + '].UnitOfMeasureConversion" name="Lst_EntryNoteItems[' + index + '].UnitOfMeasureConversion" value=' + UMCode +' class="form-control" readonly />';
    html += '</td>'

    html += '<td>';
    html += '<input type="number" id="Lst_EntryNoteItems[' + index + '].NetWeight" name="Lst_EntryNoteItems[' + index + '].NetWeight" class="form-control numeric text-right" data-netweight="" value=' + amount +' readonly />';
    html += '</td>'

    html += '<td>';
    html += '<input type="number" id="Lst_EntryNoteItems[' + index + '].Tara"  name="Lst_EntryNoteItems[' + index + '].Tara" class="form-control tara numeric text-right" data-tara="" value=' + taraVal + ' min="0" />';
    html += '</td>'

    html += '<td>';
    html += '<input type="number" id="Lst_EntryNoteItems[' + index + '].TotalWeight"  name="Lst_EntryNoteItems[' + index + '].TotalWeight"  class="form-control numeric text-right" data-totalweight="" value=' + total + ' readonly />';
    html += '</td>'

    //html += '<td>';
    //html += '<textarea id="Lst_EntryNoteItems[' + index + '].Observations" name="Lst_EntryNoteItems[' + index + '].Observations" rows="2" cols="1" class="form-control">' + ObservationModal + '</textarea>';
    //html += '</td>';
    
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

function taraChange(e) {
    var tara = $(this).val();
    var tr = $(this).parent().parent();
    var netWeight = $(tr).find('input[data-netweight]').val();

    

    if (tara === "" || tara === null || tara === undefined)
        $(this).val(0);
    else {

        if (parseFloat(tara) < 0) {
            $(this).val(0);
        } else {
            if (parseFloat(tara) >= parseFloat(netWeight)) 
                $(this).val(0);
            
        }
    }

    var netWeight = $(tr).find('input[data-netweight]').val();
    var tara= $(tr).find('input[data-tara]').val();
    var totalWeight = 0;

    var netWeightV = netWeight === null || netWeight === "" || netWeight === undefined ? 0 : parseFloat(netWeight);
    var taraV = tara === null || tara === "" || tara === undefined ? 0 : parseFloat(tara);

    totalWeight = (netWeightV - taraV);

    $(tr).find('input[data-totalweight]').val(totalWeight.toFixed(2));
    
    TotalItems();
}

function TotalItems() {
    var row = $('#dtEntryOrdersItems tbody tr');

    var total = 0;
    $.each(row, function (i, val) {
        if (val !== null || val !== undefined) {
            var Amount = $(val).find('input[data-totalweight]').val();

            if (Amount !== undefined && Amount !== "") {
                if (parseFloat(Amount) < 0.01) {
                    Amount = 0.01;
                    $(val).find('input[data-totalweight]').val(Amount);
                }

                total += parseFloat(Amount);

            }
        }

    });


    $('#td_total').html("<span>" + total.toFixed(2) + "</span>");
}

function taraModalChange() {

    var amount = $('#Amount').val();
    var tara = $('#Tare').val();

    var amountV = amount === '' || amount === undefined ? 0 : parseFloat(amount);
    var taraV = tara === '' || tara === undefined ? 0 : parseFloat(tara);

    if (amountV => 0) {
        if (amountV <= taraV) {
            $('#Tare').val(0);
            //alertModal(labels.error, "Tara", 'fa fa-times-circle');
        }
    } else {
        $('#Tare').val(0);
    }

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

function totalCost() {
    var row = $('#dtEntryOrdersItems tbody tr');

    var total = 0;
    $.each(row, function (i, val) {
        if (val !== null || val !== undefined) {
            var Amount = $(val).find('input[data-subtotal]').val();

            if (Amount !== undefined && Amount !== "") {
                if (parseFloat(Amount) < 1) {
                    Amount = 0;
                    $(val).find('input[data-subtotal]').val(0);
                }

                total += parseFloat(Amount);

            }
        }

    });


    $('#td_totalCost').html("<span>" + total.toFixed(2) + "</span>");
}

function deviceChange() {
    

    var Id = $('#DeviceId').val();

    $('#DeviceCode').val('');

    if (Id === null || Id === "")
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDataDevice
        , method: 'POST'
        , cache: false
        , data: { DeviceId: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#DeviceCode').val(data);
      
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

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
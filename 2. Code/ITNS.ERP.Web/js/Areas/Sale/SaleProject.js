'use stric';

$(start);

function start() {
    $('#AddItem').click(AddItem);
    $('#btnModal_AddConcept').click(addConcept);
    $('.btnDeleteConcept').click(deleteArticle);
    $('#btnAddConcept').click(openModalConcept);
    $('#btnAuthorize').click(openModalAuthorize);
    $('#btnModal_AddAuthorize').click(saveAuthorize);
    $('.btnDeleteItem').click(deleteItem);
    
    $('#btnSave').click(save);

    $('#CustomerId').change(getCustomerDefault);
    $('.txtGroup').change(changeGroup);
    $('#fileToUpload').change(doReCreate);
    $('.calSubtotal').change(calSubtotal);
    $('.calSubtotalIcon').change(calSubtotalIcon);
    //$('input[name="Retention"]').change(changeRetation);

    if (dataValues.Action === 'DetailSaleProject' || dataValues.Action === 'AuthorizeSaleProject') {
        $('.infoReadOnly :input').prop('disabled', true);

        if (dataValues.Action === 'AuthorizeSaleProject')
            $('.authorize').prop('disabled', false);
    }

    getCustomerShipTo();
    $('#WarehouseId').change(changeWarehouse);
    changeWarehouse();
    $('.articlefromcatalog').change(articlefromcatalogChange);
    //$('.cmbArticleId').change(cmbArticleChange);
}

function cmbArticleChange(e) {
    e.preventDefault();
    var tr = $(this).parent().parent().parent();


    var ArticleId = $(this).val();

    if (ArticleId === null || ArticleId === "" || ArticleId === undefined)
        return;
    //cmbunitmeasurement

    var request = $.ajax({
        url: urls.GetUM_DefaultArticle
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


        $(tr).find('select[data-cmbunitmeasurement]').val(data.UM_Id).change();
        $(tr).find('select[data-unitprice]').val(data.AverageCost);
        
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}
function articlefromcatalogChange(e) {
    e.preventDefault();
    var tr = $(this).parent().parent();
    
    if ($(this).prop('checked')=== true) {
        $(tr).find('div[data-cmbarticle]').removeClass('d-none');
        $(tr).find('div[data-cmbarticle]').addClass('d-block');

        $(tr).find('textarea[data-textarearticle]').addClass('d-none');
        $(tr).find('textarea[data-textarearticle]').removeClass('d-block');
    } else {
        $(tr).find('div[data-cmbarticle]').addClass('d-none');
        $(tr).find('div[data-cmbarticle]').removeClass('d-block');

        $(tr).find('textarea[data-textarearticle]').removeClass('d-none');
        $(tr).find('textarea[data-textarearticle]').addClass('d-block');
    }
}

function changeWarehouse() {

    var WarehouseId = $('#WarehouseId').val();

    if (WarehouseId === null || WarehouseId === "" || WarehouseId === undefined)
        return;

    
        var request = $.ajax({
            url: urls.GetItemsPerWarehouse
            , method: 'POST'
            , data: { WarehouseId: WarehouseId}
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }
            dataValues.ItemsPerWarehouse = data;        
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
}

function getCustomerDefault() {
    var model = {
        Customer: $('#CustomerId').val()
    };

    if (model.Customer !== '' && model.Customer !== null) {
        var request = $.ajax({
            url: urls.GetCustomerDefaults
            ,method: 'POST'
            ,data: model
            ,cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }
            if (!data.Suspended) {
                $('#PaymentTermsId').val(data.PaymentTerms).change();
                $('#CurrencyId').val(data.Currency).change();
                $('#IncotermId').val(data.Incoterm).change();

                dataValues.IVA = data.IVA;

                $('#IVA').val(dataValues.IVA);
                $('#textIVA').text('IVA (' + dataValues.IVA + ' %)');

                //$('#Foreign').val(data.Foreign);
                //$('#ValueTaxesId').val('').change();
                //document.getElementById("Retention_Y").checked = false;
                //document.getElementById("Retention_N").checked = true;


                $('#CustomerShipToId').html('');
                $('#CustomerShipToId').append($('<option>', { value: '', text: labels.select + '...' }));
                $.each(data.ShipTo, function (i, item) {
                    $('#CustomerShipToId').append($('<option>', {
                        value: item.Value
                        ,text: item.Text
                    }));
                });

                calTotal();
                //showHideRetention();
            } else {
                $('#CustomerId').val('').change();
                alertModal(labels.error, labels.TextAlertCustomerSuspended, 'fa fa-times-circle');
            }
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function showHideRetention() {
    var Foreign = $('#Foreign').val();

    if (Foreign === 'False' || Foreign === 'false') {
        $('.retention').show();
    }
    else {
        $('.retention').hide();
        $('#ValueTaxesId').val('').change();

        document.getElementById("Retention_Y").checked = false;
        document.getElementById("Retention_N").checked = true;

        $('#valueTaxes').val('').change();
    }

    changeRetation();
}

function changeRetation() {
    var Retention = $('input[name="Retention"]:checked').val();

    if (Retention === "False")
        $('.valueTaxes').hide();
    else
        $('.valueTaxes').show();
}

function getCustomerShipTo() {
    var model = {
        Customer: $('#CustomerId').val()
    };

    if (model.Customer !== '' && model.Customer !== null) {
        var request = $.ajax({
            url: urls.GetCustomerDefaults
            ,method: 'POST'
            ,data: model
            ,cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#CustomerShipToId').html('');
            $('#CustomerShipToId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data.ShipTo, function (i, item) {
                $('#CustomerShipToId').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));
            });

            if (dataValues.CustomerShipToId !== '0')
                $('#CustomerShipToId').val(dataValues.CustomerShipToId).change();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function AddItem() {
    var tbody = $('#dtProjectArticle tbody');
    var index = tbody.children().length;
    var group = $(this).val();

    

    var html = htmlToAdd(index, group);

    $(html).appendTo(tbody);

    $('.txtGroup').change(changeGroup);
    $(".comboBox").select2();
    $(".integer").forceInteger();
    $(".numeric").forceNumeric();
    $('.calSubtotal').change(calSubtotal);
    $('.calSubtotalIcon').change(calSubtotalIcon);
    $('.btnDeleteItem').click(deleteItem);
    $('.articlefromcatalog').change(articlefromcatalogChange);
}

function htmlToAdd(index, Group) {
    var html = '';
    html += '<tr>';
    html += '<td><select id="Item[' + index + '].ConcepId" name="Item[' + index + '].ConcepId" class="form-control cmbConcept comboBox">';
    html += '<option value="">' + labels.select + '</option>';

    $.each(dataValues.Concept, function (i, item) {
        html += '<option value="' + item.Value + '">' + item.Text + '</option>';
    });

    html += '</select></td>';

    html += '<td><input type="number" name="Item[' + index + '].Index" class="form-control text-right integer" />';
    html += '</td>';

    html += '<td><input type="checkbox" value="true" name="Item[' + index + '].ArticlefromCatalog" class="form-control articlefromcatalog" />';
    html += '</td>';
    //dataValues.ItemsPerWarehouse

    html += '<td>';
    html += '<div class="d-none" data-cmbarticle=""> <select  id="Item[' + index + '].ArticleId" name="Item[' + index + '].ArticleId" class="form-control cmbArticleId comboBox hidden" >';
    html += '<option value="">' + labels.select + '</option>';
    $.each(dataValues.ItemsPerWarehouse, function (i, item) {
        html += '<option value="' + item.Value + '">' + item.Text + '</option>';
    });

    html += '</select></div>';
    
    html+='<textarea name="Item[' + index + '].Name" class="form-control" data-textarearticle></textarea>';
    html += '</td>';
    html += '<td><select id="Item[' + index + '].UnitOfMeasureId" name="Item[' + index + '].UnitOfMeasureId" class="form-control comboBox" data-cmbunitmeasurement="">';
    html += '<option value="">' + labels.select + '</option>';

    $.each(dataValues.UnitOfMeasure, function (i, item) {
        if (item.Value === '4')
            html += '<option value="' + item.Value + '" selected>' + item.Text + '</option>';
        else
            html += '<option value="' + item.Value + '">' + item.Text + '</option>';
    });

    html += '</select></td>';
    html += '<td><input type="number" name="Item[' + index + '].Quantity" class="form-control text-right numeric calSubtotal" step = "0.01" data-Quantity="" />';
    html += '</td>';
    html += '<td><div class="input-group">';
    html += '<div class="input-group-append"><span class="input-group-text">$</span></div>';
    html += '<input type="number" name="Item[' + index + '].UnitPrice" class="form-control text-right numeric calSubtotalIcon" step = "0.01" data-UnitPrice="" />';
    html += '</div></td>';
    html += '<td><div class="input-group">';
    html += '<div class="input-group-append"><span class="input-group-text">$</span></div>';
    html += '<input type="number" name="Item[' + index + '].SubTotal" class="form-control text-right numeric" step = "0.01" data-SubTotal="" readonly="readonly" />';
    html += '</div></td>';
    html += '<td>';
    html += '<button type="button" class="btn btn-outline-danger btn-xs btnDeleteItem">';
    html += '<i class="far fa-trash-alt"></i></button>';
    html += '</td>';
    html += '</tr>';

    return html;
}

function deleteItem(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();

    updateIndexTableProjectArticle();
    calTotal();
}

function updateIndexTableProjectArticle() {
    var index = 0;
    var tbody = $("#dtProjectArticle tbody tr");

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

        tr.find('select').each(function (i, element) {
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

function changeGroup() {
    var group = $(this).val();
    $('#AddItem').val(group);
}

function calSubtotal() {
    var $tr = $(this).parent().parent();

    var Quantity = $tr.find('input[data-Quantity]').val();
    var UnitPrice = $tr.find('input[data-UnitPrice]').val();
    var $SubTotal = $tr.find('input[data-SubTotal]');

    if (Quantity !== null && Quantity !== ''
        && UnitPrice !== null && UnitPrice !== '') {
        var subTotal = parseFloat(Quantity) * parseFloat(UnitPrice);

        $SubTotal.val(subTotal.toFixed(4));
    }
    else {
        $SubTotal.val('');
    }

    calTotal();
}

function calSubtotalIcon() {
    var $tr = $(this).parent().parent().parent();

    var Quantity = $tr.find('input[data-Quantity]').val();
    var UnitPrice = $tr.find('input[data-UnitPrice]').val();
    var $SubTotal = $tr.find('input[data-SubTotal]');

    if (Quantity !== null && Quantity !== ''
        && UnitPrice !== null && UnitPrice !== '') {
        var subTotal = parseFloat(Quantity) * parseFloat(UnitPrice);

        $SubTotal.val(subTotal.toFixed(4));
    }
    else {
        $SubTotal.val('');
    }

    calTotal();
}

function calTotal() {
    var subtotals = $('#dtProjectArticle input[data-SubTotal]');
    var Subtotal = 0;
    $.each(subtotals, function (key, value) {
        var item = $(value).val();
        if (item !== null && item !== '')
            Subtotal += parseFloat(item);

        var IVA = parseFloat(dataValues.IVA) / 100 * Subtotal;
        var Total = IVA + Subtotal;

        $('#SubTotal').val(Subtotal.toFixed(4));
        $('#IVA_Amount').val(IVA.toFixed(4));
        $('#Total').val(Total.toFixed(4));
    });
}

function doReCreate(e) {
    showLoading(labels.processing);
    if (!e.target.files) {
        $("#fileToUpload").val(null);
        $("#PurchaseOrderFileName").val('');
        hideLoading();
        return;
    }

    if (e.target.files.length === 0) {
        $("#fileToUpload").val(null);
        $("#PurchaseOrderFileName").val('');
        hideLoading();
        return;
    }

    var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substr(fileName.length - 4);
    //var fileExtensionLong = fileName.substr(fileName.length - 5);
    var extensionIsValid = false;

    if (fileExtension === '.pdf')
        extensionIsValid = true;

    if (!extensionIsValid) {
        $("#fileToUpload").val(null);
        $("#PurchaseOrderFileName").val("");
        hideLoading();
        alertModal(labels.error, labels.PDFFilesOnly, 'fa fa-times-circle');
    }
    else {
        $("#PurchaseOrderFileName").val(fileName);
    }
    hideLoading();
}

function save() {
    showLoading(labels.processing);
    $("#btnSave").hide();

    if (dataValues.Action === 'AuthorizeSaleProject')
        $('.infoReadOnly :input').prop('disabled', false);

    $('#SaleForm').submit();
}

//Concept
function openModalConcept() {
    cleanModalConcept();
    $('#modal_AddConcept').appendTo('body').modal('show');
}

function cleanModalConcept() {
    $('#modalConceptIndex').val('');
    $('#modalConceptName').val('');
    $('#modalConceptDescription').val('');

    $('#spanConceptIndex').hide();
    $('#spanConceptName').hide();
    $('#spanConceptDescription').hide();
}

function addConcept() {
    var model = {
        SaleId: $('#Id').val()
        ,Index: $('#modalConceptIndex').val()
        ,Name: $('#modalConceptName').val()
        ,Description: $('#modalConceptDescription').val()
    };

    if (validationConcept(model)) {
        if (dataValues.Action === 'CreateSaleProject') {
            var tbody = $('#dtProjectConcept tbody');
            var index = tbody.children().length;
            var html = htmlConcept(index, 0, model.Index, model.Name, model.Description);

            $(html).appendTo(tbody);
        }
        else {
            var request = $.ajax({
                url: urls.SaveConcept
                ,method: 'POST'
                ,data: model
                ,cache: false
            });

            request.done(function (data) {
                if (data === 0) {
                    alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                    hideLoading();
                    return;
                }

                dataValues.Concept = data.Concepts;

                var tbody = $('#dtProjectConcept tbody');
                var index = tbody.children().length;
                var html = htmlConcept(index, data.Id, model.Index, model.Name, model.Description);

                $(html).appendTo(tbody);

                var cmbs = $('.cmbConcept');
                $.each(cmbs, function (a, b) {
                    var $cmb = $(b);
                    var currentId = $cmb.val();
                    $cmb.html('');

                    $cmb.append($('<option>', { value: '', text: labels.select + '...' }));
                    $.each(data.Concepts, function (i, item) {
                        $cmb.append($('<option>', {
                            value: item.Value
                            ,text: item.Text
                        }));
                    });

                    if (currentId !== 0 && currentId !== '' && currentId !== null)
                        $cmb.val(currentId).change();
                });

                $('#modal_AddConcept').appendTo('body').modal('show');
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
            });
        }

        $('.btnDeleteConcept').click(deleteArticle);

        $('#modal_AddConcept').modal('hide');
        cleanModalConcept();

        if (dataValues.Action === 'CreateSaleProject') {
            setTimeout(function () {
                $('#modal_AddConcept').appendTo('body').modal('show');
            }, 500);
        }
    }
}

function validationConcept(model) {
    var isValid = true;

    if (model.Index === '' || model.Index === null) {
        $('#spanConceptIndex').show();
        isValid = false;
    }

    if (model.Name === '' || model.Name === null) {
        $('#spanConceptName').show();
        isValid = false;
    }

    //if (model.Description === '' || model.Description === null) {
    //    $('#spanConceptDescription').show();
    //    isValid = false;
    //}

    return isValid;
}

function htmlConcept(index, id, Index, Name, Description) {
    var html = '';
    html += '<tr>';
    html += '<input type="hidden" name="Concept[' + index + '].Id" value="' + id + '" data-Id="" />';
    html += '<td>';
    html += '<input type="number" name="Concept[' + index + '].Index" value="' + Index + '" class="form-control text-right numeric" />';
    html += '</td>';
    html += '<td><input type="text" name="Concept[' + index + '].Name" value="' + Name + '" class="form-control" />';
    html += '</td>';
    html += '<td><textarea name="Concept[' + index + '].Description" class="form-control">' + Description + '</textarea>';
    html += '</td>';
    html += '<td>';
    html += '<button type="button" class="btn btn-outline-danger btn-xs btnDeleteConcept">';
    html += '<i class="far fa-trash-alt"></i></button>';
    html += '</td>';
    html += '</tr>';

    return html;
}

function deleteArticle(e) {
    e.preventDefault();

    var parent = $(this).parent().parent();

    if (dataValues.Action === 'EditSaleProject') {
        showLoading(labels.processing);

        var $tr = $(this).parent().parent();

        var model = {
            SaleId: $('#Id').val()
            ,ConceptId: $tr.find('input[data-Id]').val()
        };

        var request = $.ajax({
            url: urls.DeleteConcept
            ,method: 'POST'
            ,data: model
            ,cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            if (data === 2) {
                alertModal(labels.error, labels.ConceptError2, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            var cmbs = $('.cmbConcept');
            $.each(cmbs, function (a, b) {
                var $cmb = $(b);
                var currentId = $cmb.val();
                $cmb.html('');

                $cmb.append($('<option>', { value: '', text: labels.select + '...' }));
                $.each(data.Concepts, function (i, item) {
                    $cmb.append($('<option>', {
                        value: item.Value
                        ,text: item.Text
                    }));
                });

                if (currentId !== 0 && currentId !== '' && currentId !== null)
                    $cmb.val(currentId).change();
            });

            parent.remove();

            updateIndexTableConcept();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
        
    }
    else {

        parent.remove();

        updateIndexTableConcept();
    }
}

function updateIndexTableConcept() {
    var index = 0;
    var tbody = $("#dtProjectConcept tbody tr");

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

//Authorize
function openModalAuthorize() {
    $('#modal_Authorize').appendTo('body').modal('show');
}

function saveAuthorize() {
    showLoading(labels.processing);

    $("#btnModal_AddAuthorize").hide();
    $("#btnSave").hide();

    var model = {
        SaleId: $('#Id').val()
    };

    var request = $.ajax({
        url: urls.AuthorizeInternalSaleProject
        ,method: 'POST'
        ,data: model
        ,cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $("#btnModal_AddAuthorize").show();
            $("#btnSave").show();
            hideLoading();
            return;
        }

        if (data === 2) {
            alertModal(labels.error, labels.SaleProjectError2, 'fa fa-times-circle');
            $("#btnModal_AddAuthorize").show();
            $("#btnSave").show();
            hideLoading();
            return;
        }

        alertModal(labels.information, labels.successfullyProcessed, 'fas fa-check-circle');
        hideLoading();

        setTimeout(function () {
            location.href = urls.Index;
        }, 500);
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        $("#btnModal_AddAuthorize").show();
        $("#btnSave").show();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
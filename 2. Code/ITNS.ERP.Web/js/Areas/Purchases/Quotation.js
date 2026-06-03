'use strict';
$(start);

function start() {
    $('#btnSave').click(save);
    $('#GroupId').change(changeGroup);
    $('#RequisitionIds').change(getTree);

    
    $('#btnCollapse').click(treeCollapse);
    $('#btnExpand').click(treeExpand);

    if (dataValues.Action === 'Create') {
        $('.btnAddUploadDirect').change(doReCreateDirect);
        $('#btncheckAll').click(treeCheckAll);
        $('#btnUncheckAll').click(treeUncheckAll);

        changeGroup();
    }

    if (dataValues.Action === 'Detail') {
        $('#divBtnFile').hide();
        $('.infoReadOnly :input').prop('disabled', true);
    }
}

function save() {
    var checked = $('#tree').jstree('get_checked');

    if (!isValid(checked))
        return;

    setRequisitionItems(checked);

    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#quotationForm').submit();
}

function isValid(checked) {
    var valid = true;

    var GroupId = $('#GroupId').val();
    var CurrencyId = $('#CurrencyId').val();
    var Name = $('#Name').val();
    var ExpirationDate = $('#ExpirationDate').val();
    var RequisitionIds = $('#RequisitionIds').val();
    var ProvidersIds = $('#ProvidersIds').val();

    if (checked.length < 1) {
        alertModal(labels.error, labels.QuotationError2, 'fa fa-times-circle');
        valid = false;
    }

    if (GroupId === null || GroupId === ''
        || CurrencyId === null || CurrencyId === ''
        || Name === null || Name === ''
        || ExpirationDate === null || ExpirationDate === ''
        || RequisitionIds === null || RequisitionIds === '' || RequisitionIds.length < 1
        || ProvidersIds === null || ProvidersIds === '' || ProvidersIds.length < 1
    ) {
        alertModal(labels.error, labels.QuotationError3, 'fa fa-times-circle');
        valid = false;
    }

    return valid;
}

function setRequisitionItems(checked) {
    var div = $('#divRequisitionItem');
    div.html('');

    var html = '';
    for (var i = 0; i < checked.length; i++) {
        html += '<input type="hidden" name="RequisitionItemIds[' + i + ']" value="' + checked[i] + '" />';
    }

    $(html).appendTo(div);
}

function changeGroup() {
    $('#RequisitionIds').html('');
    $('#ProvidersIds').html('');
    $('#divLinks').html('');

    var model = {
        Group: $('#GroupId').val()
    };

    if (model.GroupId === null || model.GroupId === '')
        return;

    showLoading(labels.processing);

    getRequsitionItems(model);
    getProviders(model);
}

function getRequsitionItems(model) {
    var request = $.ajax({
        url: urls.GetRequsitionItems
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

        //$('#DepartmentId').append($('<option>', { value: '', text: labels.select + '...' }));
        var html = '';
        var requisitionItemIds = [];
        $.each(data, function (i, item) {
            $('#RequisitionIds').append($('<option>', {
                value: item.Value
                ,text: item.Text
            }));

            requisitionItemIds.push(item.Value);
            html += htmlLink(item.Value, item.Text);
        });

        $('#RequisitionIds').val(requisitionItemIds).change();

        var divLinks = $('#divLinks');
        $(html).appendTo(divLinks);

        //getTree(requisitionItemIds);

        //hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function getProviders(model) {
    var request = $.ajax({
        url: urls.GetProviders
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

        //$('#DepartmentId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#ProvidersIds').append($('<option>', {
                value: item.Value
                ,text: item.Text
            }));
        });

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function htmlLink(Value, Text) {
    var html = '';
    html += '<a class="links" href="';
    html += '/Purchases/Requisitions/Detail/';
    html += Value;
    html += '">(';
    html += Text;
    html += ')</a> ';
    return html;
}


//************ Tree
function getTree() {
    showLoading(labels.processing);

    $('#tree').html('');
    $('#tree').jstree('destroy');

    var model = {
        RequisitionIds: $('#RequisitionIds').val()
    };

    var request = $.ajax({
        url: urls.GetTree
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

        var tree = $('#tree');
        $(data).appendTo(tree);
        configTree();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function configTree() {
    $('#tree').jstree({
        plugins: ['types', 'wholerow', 'checkbox']
        ,core: {
            themes: {
                name: 'default'
                ,responsive: true
            }
        }
        ,types: {
            'default': {
                icon: 'fas fa-shopping-cart'
            }
        }
    });
}

function treeCheckAll() {
    $('#tree').jstree('check_all');
}

function treeUncheckAll() {
    $('#tree').jstree('uncheck_all');
}

function treeCollapse() {
    $('#tree').jstree('close_all');
}

function treeExpand() {
    $('#tree').jstree('open_all');
}


//************ Direct File
function doReCreateDirect(e) {
    if (!e.target.files)
        return;

    var files = e.target.files;
    var fileName = files[0].name;
    var fileExtension = fileName.substr(fileName.length - 4);

    if (fileExtension !== ".pdf") {
        $(this).val(null);
        return alertModal(labels.error, labels.QuotationError1, 'fa fa-times-circle');
    }

    if (!ExistFile(fileName)) {
        $(this).val(null);
        return;
    }

    var inputFile = $('#inputsFile');
    var tbody = $('#dtFiles tbody');
    var index = tbody.children().length + 1;

    var _htmlFile = htmlFile(fileName, index);
    var htmlInput = "<input name='fileUpload' id='fileToUpload[" + index + "]' type='file' class='btnAddUploadDirect'/>";

    $(htmlInput).appendTo(inputFile);
    $(_htmlFile).appendTo(tbody);

    $(this).hide();
    var inputAdd = document.getElementById('fileToUpload[' + index + ']');
    $(inputAdd).change(doReCreateDirect);

    var buttonDelete = document.getElementById('btnUploadDelete[' + index + ']');
    $(buttonDelete).click(function (e) {
        e.preventDefault();
        var tbody = $('#dtFiles tbody');
        var MaxIndex = tbody.children().length;

        var parent = $(this).parent().parent().parent();

        var stringId = $(this)[0].id;
        var index = stringId.replace(/\D+/g, '');

        var input = document.getElementById('fileToUpload[' + index + ']');

        parent.remove();
        $(input).remove();

        updateIndexDirect(MaxIndex);
    });
}

function ExistFile(fileName) {
    var valid = true;
    var tr = $('#dtFiles tbody tr');

    $.each(tr, function (i, e) {
        var FileName = $(e).find('td[data-FileName]').text();
        if (fileName === FileName) {
            valid = false;
            return false;
        }
    });

    return valid;
}

function updateIndexDirect(MaxIndex) {
    var index = 1;
    var tbody = $('#dtFiles tbody tr');

    $.each(tbody, function (a, b) {
        var c = $(b);
        c.find('a').each(function (i, element) {
            var a = $(element);

            var id = a.attr('id');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            a.attr('id', id);
        });
        index++;
    });

    var index2 = 0;
    var inputsFile = $('#inputsFile');
    $.each(inputsFile, function (a, b) {
        var c = $(b);
        c.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index2);
            }

            input.attr('id', id);
            index2++;

            if (index2 === MaxIndex) {
                input.show();
            }
        });
    });
}

function htmlFile(fileName, index) {
    var html = '<tr><td data-FileName="">' + fileName + '</td>';
    html += '<td><div class="btn-group" role="group">';
    html += '<a href="#" class="btn btn-outline-danger btn-xs" id="btnUploadDelete[' + index + ']" >';
    html += '<i class="far fa-trash-alt"></i></a>';
    html += '</td></tr>';

    return html;
}
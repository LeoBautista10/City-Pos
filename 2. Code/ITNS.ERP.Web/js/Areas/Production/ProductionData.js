'use stric';
$(start);

function start() {
    $('#btnSave').click(save);

    //******* Article
    $('#btnAddArticle').click(openModalArticle);
    $('#btnModalAddArticle').click(addArticle);
    $('.btnDeleteArticle').click(deleteArticle);
    getArticle();
    getProvider();

    //******* Machine
    $('#btnAddMachine').click(openModalMachine);
    $('#btnModalAddMachine').click(addMachine);
    $('#modalProcess').change(changeProcess);
    $('.btnDeleteMachine').click(deleteMachine);
    getProcess();

    if (dataValues.Action === "Detail" || dataValues.Action === "DetailHistory") {
        $('.infoReadOnly :input').prop('disabled', true);
        $('#btnAddArticle').remove();
        $('#btnAddMachine').remove();
    }

    if (dataValues.Action === "Edit")
        infoReadOnly(true);
}

function save() {
    showLoading(labels.processing);
    infoReadOnly(false);
    $("#btnSave").hide();
    $("#ProductionDataForm").submit();
}

function infoReadOnly(bool) {
    $('#ArticleId').prop('disabled', bool);
   // $('#CustomerId').prop('disabled', bool);
}


//************** Article
function getArticle() {
    var request = $.ajax({
        url: urls.GetArticle
        ,method: 'POST'
        ,cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#modalArticle').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#modalArticle').append($('<option>', {
                value: item.Value
                ,text: item.Text
            }));
        });
    });

    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function getProvider() {
    var request = $.ajax({
        url: urls.GetProvider
        ,method: 'POST'
        ,cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#modalProvider').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#modalProvider').append($('<option>', {
                value: item.Value
                ,text: item.Text
            }));
        });
    });

    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function openModalArticle() {
    cleanModalArticle();
    $('#ArticleModal').appendTo('body').modal("show");
}

function cleanModalArticle() {
    $('#modalArticle').val(null).change();
    $('#modalProvider').val(null).change();
    $('#modalQuantity').val(null);

    cleanSpanModalArticle();
}

function cleanSpanModalArticle() {
    $('#spanModalArticle').hide();
    $('#spanModalProvider').hide();
    $('#spanModalQuantity').hide();
    $('#spanModalExistsArticle').hide();
}

function addArticle() {
    cleanSpanModalArticle();

    var ArticleId = $('#modalArticle').val();
    var Article = $('#modalArticle option:selected').text();
    var ProviderId = $('#modalProvider').val();
    var Provider = $('#modalProvider option:selected').text();
    var Quantity = $('#modalQuantity').val();

    if (!validationAddArticle(ArticleId, ProviderId, Quantity))
        return;

    showLoading(labels.processing);

    var tbody = $('#dtArticle tbody');
    var index = tbody.children().length;
    var html = htmlToAddArticle(index, ArticleId, Article, ProviderId, Provider, Quantity);

    $(html).appendTo(tbody);

    $('.btnDeleteArticle').click(deleteArticle);

    $('#ArticleModal').modal('hide');
    cleanModalArticle();

    setTimeout(function () {
        $('#ArticleModal').appendTo('body').modal('show');
    }, 500);

    hideLoading();
}

function validationAddArticle(ArticleId, ProviderId, Quantity) {
    var valid = true;

    if (ArticleId === null || ArticleId === '') {
        valid = false;
        $('#spanModalArticle').show();
    }

    if (ProviderId === null || ProviderId === '') {
        valid = false;
        $('#spanModalProvider').show();
    }

    if (Quantity === null || Quantity === '' || Quantity === '0') {
        valid = false;
        $('#spanModalQuantity').show();
    }

    if (!ExistArticle(ArticleId)) {
        valid = false;
        $('#spanModalExistsArticle').show();
    }

    return valid;
}

function ExistArticle(ArticleId) {
    var valid = true;
    var tr = $('#dtArticle tbody tr');

    $.each(tr, function (i, e) {
        var _ArticleId = $(e).find('input[data-ArticleId]').val();
        if (ArticleId === _ArticleId) {
            valid = false;
            return false;
        }
    });

    return valid;
}

function htmlToAddArticle(index, ArticleId, Article, ProviderId, Provider, Quantity) {
    var html = '';
    html += '<tr>';
    html += '<td><input type="hidden" name="Article[' + index + '].Article" value="' + Article + '" />';
    html += '<input type="hidden" name="Article[' + index + '].ArticleId" value="' + ArticleId + '" data-ArticleId="" />';
    html += Article + '</td>';
    html += '<td><input type="hidden" name="Article[' + index + '].Provider" value="' + Provider + '" />';
    html += '<input type="hidden" name="Article[' + index + '].ProviderId" value="' + ProviderId + '" />';
    html += Provider + '</td>';
    html += '<td><input type="number" name="Article[' + index + '].Quantity" value="' + Quantity + '" class="form-control text-right numeric" />';
    html += '</td>';
    html += '<td>';
    html += '<button type="button" class="btn btn-outline-danger btn-xs btnDeleteArticle" title="' + labels.Delete + '" >';
    html += '<i class="far fa-trash-alt"></i></button>';
    html += '</td>';
    html += '</tr>';

    return html;

}

function deleteArticle(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();

    updateIndexTableArticle();
}

function updateIndexTableArticle() {
    var index = 0;
    var tbody = $("#dtArticle tbody tr");

    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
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


//************** Machine
function getProcess() {
    var request = $.ajax({
        url: urls.GetProcess
        ,method: 'POST'
        ,cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#modalProcess').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#modalProcess').append($('<option>', {
                value: item.Value
                ,text: item.Text
            }));
        });
    });

    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function openModalMachine() {
    clearModalMachine();
    $('#modalMachines').appendTo('body').modal("show");
}

function clearModalMachine() {
    $('#modalProcess').val(null).change();
    $('#modalMachine').val(null).html('');
    $('#modalOptionalMachine').val(null).html('');
    $('#modalHours').val(null);
}

function cleanSpanModalMachine() {
    $('#spanModalProcess').hide();
    $('#spanModalMachine').hide();
    $('#spanModalOptionalMachine').hide();
    $('#spanModalHours').hide();
}

function changeProcess() {
    $('#modalMachine').val(null).html('').change();
    $('#modalOptionalMachine').val(null).html('').change();

    var model = {
        Process: $('#modalProcess').val()
    };

    if (model.Process !== null && model.Process !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetMachineByProcess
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

            $('#modalMachine').append($('<option>', { value: '', text: labels.select + '...' }));
            $('#modalOptionalMachine').append($('<option>', { value: '', text: "N/A" }));
            $.each(data, function (i, item) {
                $('#modalMachine').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));

                $('#modalOptionalMachine').append($('<option>', {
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
}

function addMachine() {
    cleanSpanModalMachine();

    var ProcessId = $('#modalProcess').val();
    var Process = $('#modalProcess option:selected').text();
    var MachineId = $('#modalMachine').val();
    var Machine = $('#modalMachine option:selected').text();
    var OptionalMachineId = $('#modalOptionalMachine').val();
    var OptionalMachine = $('#modalOptionalMachine option:selected').text();
    var Hours = $('#modalHours').val();

    if (!validationAddMachine(ProcessId, MachineId, OptionalMachineId, Hours))
        return;

    showLoading(labels.processing);

    var tbody = $('#dtMachine tbody');
    var index = tbody.children().length;
    var html = htmlToAddMachine(index, ProcessId, Process, MachineId, Machine, OptionalMachineId, OptionalMachine, Hours);

    $(html).appendTo(tbody);

    $('.btnDeleteMachine').click(deleteMachine);

    $('#modalMachines').modal('hide');
    clearModalMachine();

    setTimeout(function () {
        $('#modalMachines').appendTo('body').modal('show');
    }, 500);

    hideLoading();
}

function validationAddMachine(ProcessId, MachineId, OptionalMachineId, Hours) {
    var valid = true;

    if (ProcessId === null || ProcessId === '') {
        valid = false;
        $('#spanModalProcess').show();
    }

    if (MachineId === null || MachineId === '') {
        valid = false;
        $('#spanModalMachine').show();
    }
    else if (MachineId === OptionalMachineId) {
        valid = false;
        $('#spanModalOptionalMachine').show();
    }

    

    if (Hours === null || Hours === '' || Hours === '0') {
        valid = false;
        $('#spanModalHours').show();
    }

    return valid;
}

function htmlToAddMachine(index, ProcessId, Process, MachineId, Machine, OptionalMachineId, OptionalMachine, Hours) {
    var html = '';
    html += '<tr>';
    html += '<td><input type="number" name="Machine[' + index + '].Order" value="' + parseInt(index + 1) + '" class="form-control text-right numeric" readonly="readonly" />';
    html += '</td>';
    html += '<td><input type="hidden" name="Machine[' + index + '].Process" value="' + Process + '" />';
    html += Process + '</td>';
    html += '<td><input type="hidden" name="Machine[' + index + '].Machine" value="' + Machine + '" />';
    html += '<input type="hidden" name="Machine[' + index + '].MachineId" value="' + MachineId + '" />';
    html += Machine + '</td>';
    html += '<td><input type="hidden" name="Machine[' + index + '].OptionalMachine" value="' + OptionalMachine + '" />';
    html += '<input type="hidden" name="Machine[' + index + '].OptionalMachineId" value="' + OptionalMachineId + '" />';
    html += OptionalMachine + '</td>';
    html += '<td><input type="number" name="Machine[' + index + '].Hours" value="' + Hours + '" class="form-control text-right numeric" />';
    html += '</td>';
    html += '<td>';
    html += '<button type="button" class="btn btn-outline-danger btn-xs btnDeleteMachine" title="' + labels.Delete + '" >';
    html += '<i class="far fa-trash-alt"></i></button>';
    html += '</td>';
    html += '</tr>';

    return html;

}

function deleteMachine(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();

    updateIndexTableMachine();
}

function updateIndexTableMachine() {
    var index = 0;
    var tbody = $("#dtMachine tbody tr");

    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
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
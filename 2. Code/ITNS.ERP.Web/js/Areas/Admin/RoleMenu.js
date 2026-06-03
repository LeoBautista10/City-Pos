'use strict';
$(start);

function start() {
    $('#btncheckAll').click(treeCheckAll);
    $('#btnUncheckAll').click(treeUncheckAll);
    $('#btnCollapse').click(treeCollapse);
    $('#btnExpand').click(treeExpand);

    $('#btnNext').click(saveStep1);
    $('#btnSave').hide();

    configTree();
}

//------------ STEP 1 ---------------//
function saveStep1() {
    var checked = $('#tree').jstree('get_checked');
    if (checked.length < 1)
        return alertModal(labels.error, labels.RoleMenuError1, 'fa fa-times-circle');

    showLoading(labels.processing);

    var undetermined = [], ids = [];
    ids = checked;

    $('.jstree-undetermined').each(function () {
        var li = $(this).parent().parent();
        if (li.length > 0)
            undetermined.push(li[0].id);
    });

    $.each(undetermined, function (i, e) {
        if ($.inArray(e, ids) === -1)
            ids.push(e);
    });

    var model = {
        RoleId: dataValues.RoleId
        ,MenuIds: ids
    };

    var request = $.ajax({
        url: urls.SaveRoleMenu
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

        $('#cardStep1').hide();
        $('#cardStep2').show();

        $('#btnNext').hide();
        $('#btnSave').show();
        
        var tbody = $('#dtRoleMenu tbody');
        $(data).appendTo(tbody);

        hideLoading();

        $('#checkWrite').change(changeCheckWrite);
        $('#checkEdit').change(changeCheckEdit);
        $('#checkDetail').change(changeCheckDetail);
        $('#btnSave').click(saveStep2);
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function configTree() {
    $('#tree').jstree({
        plugins: ['types', 'wholerow', 'checkbox']
        , core: {
            themes: {
                name: 'default'
                ,responsive: true
            }
        }
        , types: {
            'default': {
                icon: 'fas fa-key'
            }
        }
    });

    $('#ulMenu').show();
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


//------------ STEP 2 ---------------//
function changeCheckWrite() {
    var checked = document.getElementById('checkWrite').checked;
    if (checked)
        $('.checkWrite').attr('checked', true);
    else
        $('.checkWrite').attr('checked', false);
}

function changeCheckEdit() {
    var checked = document.getElementById('checkEdit').checked;
    if (checked)
        $('.checkEdit').attr('checked', true);
    else
        $('.checkEdit').attr('checked', false);
}

function changeCheckDetail() {
    var checked = document.getElementById('checkDetail').checked;
    if (checked)
        $('.checkDetail').attr('checked', true);
    else
        $('.checkDetail').attr('checked', false);
}

function saveStep2() {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#roleMenuForm').submit();
}
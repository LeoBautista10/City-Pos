'use strict';

$(start);

var isNew = true; // Para verificar si el elemento menú es de nueva creación o si es uno ya existente
var items = [];
var previous_items = [];
var copiedItem = null;
var itemCloneId = 0;

var menuItem = {
    Id: 0,
    Name: "",
    Url: "",
    Icon: "",
    Active: false,
    ParentId: 0,
    Es_mx: ""
};


function start() {
    resetMenuData();
    $("#btnSave").click(saveMenu);
    $("#btnOK").click(modifyItem);
    $('#nestable').nestable().on('change', updateOutput);
    $('.dd').nestable('collapseAll');
    $(".menu-edit").click(function () {
        isNew = false;
        resetMenuData();
        SetMenuData($(this));
        $(".modal-title").html($(this).attr("menu-text") + " > " + labelsAdmin.detailMenu);
        $("#MenuData").appendTo("body").modal().show();
    });
    $(".menu-new").click(function () {
        isNew = true;
        resetMenuData($(this));
        SetNewData($(this));
        $(".modal-title").html($(this).attr("menu-text") + " > " + labelsAdmin.newMenu);
        $("#MenuData").appendTo("body").modal().show();
    });
    $(".menu-reset").click(resetMenuItem);
    $(".menu-copy").click(copyItem);
    $(".menu-paste").click(pasteItem);
    $("#copy-paste").click(clearClone);
    updateOutput($('#nestable').data('output', $('#nestable-output')));
}

function clearClone() {
    itemCloneId = 0;
    $("#copy-paste").removeClass("text-success").addClass("text-muted");
    $(".menu-paste").removeClass("text-success").addClass("text-muted");
}

function copyItem() {
    var itemId = $(this).attr("menu-id");
    itemCloneId = parseInt(itemId);
    $("#copy-paste").removeClass("text-muted").addClass("text-success");
    $(".menu-paste").removeClass("text-muted").addClass("text-success");
}

function pasteItem(e) {

    if (itemCloneId == 0) { return; }

    var itemId = $(this).attr("menu-id");
    itemId = parseInt(itemId);

    $('#Text').val('');
    $('#Url').val('');
    $('#Icon').val('');
    $('#Active').prop('checked',false);
    $('#ParentId').val('');
    $('#Text').val('');


    var ol = $("li[data-id='" + itemId + "'] ol");
    if (ol != null) {
        var html = getClone();
        alert(html);
        ol.append(html);
    }
    updateOutput($('#nestable').data('output', $('#nestable-output')));
}

function getClone() {
    var html = "";
    var li = $("li[data-id='" + itemCloneId + "']").not('[cloned]');
    if (li != null) {
        var html = $("span[menu-id='" + itemCloneId + "']").html();
        html = newMenuHtml(html);
    }
    return html;
}

function resetMenuItem() {
    var i = 0;
    var item = null;
    var itemId = $(this).attr("menu-id");
    itemId = parseInt(itemId);
    for (i = 0; i < items.length; i++) {
        item = items[i];
        if (item.Id == itemId) {
            items.splice(i, 1);
            break;
        }
    }
    i = 0;
    item = null;
    for (i = 0; i < previous_items.length; i++) {
        item = previous_items[i];
        if (item.Id == itemId) {
            $("a[menu-id='" + itemId + "']").attr("menu-active", item.Active).attr("menu-parent", item.ParentId).attr("menu-icon", item.Icon).attr("menu-url", item.Url).attr("menu-text", item.Name);
            $("span[menu-id='" + itemId + "']").html(item.Name);
            previous_items.splice(i, 1);
            break;
        }
    }
    if (window.JSON) {
        $("#nestable2-output").val(window.JSON.stringify(items));
        $("#nestable3-output").val(window.JSON.stringify(previous_items));
    }
}



function modifyItem() {
    var item = null;
    var itemId = $("#Id").val();
    itemId = parseInt(itemId);
    if (isNew) {
        item = createNewItem();
    } else {
        item = findThisItem(itemId);
    }

    if(item!=null)
        findPreviousItem(itemId);

    if (window.JSON) {
        $("#nestable2-output").val(window.JSON.stringify(items));
        $("#nestable3-output").val(window.JSON.stringify(previous_items));
    }

    if (isNew) {
        var html = $("span[menu-parent='" + item.ParentId + "']").html();
        var text = item.Name + "*";
        $("span[menu-parent='" + item.ParentId + "']").html("<strong>" + text + "</strong>");
    } else {
        var html = $("span[menu-id='" + $("#Id").val() + "']").html();
        var text = item.Name + "*";
        $("span[menu-id='" + $("#Id").val() + "']").html("<strong>" + text + "</strong>");
    }

}

function addItem() {
    var itemId = $("#Id").val();
    itemId = parseInt(itemId);
}

function createNewItem() {
    var item = {
        Id: 0,
        Name: $('#Text').val(),
        Url: $('#Url').val(),
        Icon: $('#Icon').val(),
        Active: $('#Active').prop('checked'),
        ParentId: parseInt($('#ParentId').val()),
        Es_mx: $('#Text').val()
    }
    items.push(item);
    // Nuevo item a nivel raíz (top level menu)
    if (parseInt(item.ParentId) == 0) {
        var newItem = newMenuHtml(item.Es_mx);
        var parent = $("#nestable");
        if (parent != null) {
            var ol = '<ol class="dd-list">' + newItem + '</ol>';
            $(parent).append(ol);
        }
    } else {
        // Nuevo item en elemento ya existente
        var ol = null;
        //  Se busca el tag <ol> que depende directamente del tag <li> del elemento ya existente
        var li = $("li[data-id='" + item.ParentId + "'] > ol");
        if (li != null) {
            $(li).append(newMenuHtml(item.Es_mx));
            /*
                 Se expande el menu padre para 
                 que se vea el nuevo elemento 
                 que se acaba de agregar
             */
            var btn = $("li[data-id='" + item.ParentId + "'] button[data-action='expand'] ");
            if (btn != null) {
                $(btn).click();
            }
        }
    }
    $('#nestable').nestable().on('change', updateOutput);
    return item;
}

function findItem(Id, arr) {
    var found = false;
    var itemId = $("#Id").val();
    var item = null;
    itemId = parseInt(itemId);
    for (var i = 0; i < arr.length; i++) {
        item = items[i];
        if (item.Id == itemId) {
            return item;
        }
    }
    return null;
}


function findThisItem(Id) {
    var found = false;
    var itemId = $("#Id").val();
    var item = null;
    itemId = parseInt(itemId);
    for (var i = 0; i < items.length; i++) {
        item = items[i];
        if (item.Id == itemId) {
            items[i].Id = parseInt($('#Id').val());
            items[i].Name = $('#Text').val();
            items[i].Url = $('#Url').val();
            items[i].Icon = $('#Icon').val();
            items[i].Active = $('#Active').prop('checked');
            items[i].ParentId = parseInt($('#ParentId').val());
            found = true;
            $("a[menu-id='" + itemId + "']").attr("menu-active", $('#Active').prop('checked')).attr("menu-parent", $('#ParentId').val()).attr("menu-icon", $('#Icon').val()).attr("menu-url", $('#Url').val()).attr("menu-text", $('#Text').val());
            break;
        }
    }
    if (!found) {
        item = {
            Id: parseInt($('#Id').val()),
            Name: $('#Text').val(),
            Url: $('#Url').val(),
            Icon: $('#Icon').val(),
            Active: $('#Active').prop('checked'),
            ParentId: parseInt($('#ParentId').val()),
            Es_mx: $('#Text').val()
        }
        items.push(item);
    }
    return item;
}

function findPreviousItem(itemId) {
    var found = false;
    for (var i = 0; i < previous_items.length; i++) {
        var item = items[i];
        if (item.Id == itemId) {
            items[i].Id = parseInt($('#Id').val());
            items[i].Name = $('#Text').val();
            items[i].Url = $('#Url').val();
            items[i].Icon = $('#Icon').val();
            items[i].Active = $('#Active').prop('checked');
            items[i].ParentId = parseInt($('#ParentId').val());
            found = true;
            previous_items.push(item);
            break;
        }
    }
    if (!found) {
        var node = $("a[menu-id='" + itemId + "']");
        if (node) {
            item = {
                Id: itemId,
                Name: node.attr("menu-text"),
                Url: node.attr("menu-url"),
                Icon: node.attr("menu-icon"),
                Active: node.attr("menu-active") == "True",
                ParentId: parseInt(node.attr("menu-parent")),
                Es_mx: node.attr("menu-text")
            }
            previous_items.push(item);
        }
    }
}

var updateOutput = function (e) {
    var list = e.length ? e : $(e.target),
        output = list.data('output');
    if (window.JSON) {
        output.val(window.JSON.stringify(list.nestable('serialize')));
    } else {
        output.val('');
    }
};

function SetMenuData(e) {

    var id = $(e).attr("menu-id");
    var parent = $(e).attr("menu-parent");
    var text = $(e).attr("menu-text");
    var url = $(e).attr("menu-url");
    var icon = $(e).attr("menu-icon");
    var active = $(e).attr("menu-active") == "True";

    var item = findItem(id, items);
    if (item != null) {
        parent = item.ParentId;
        text = item.Name;
        url = item.Url;
        icon = item.Icon;
        active = item.Active;
    }

    $('#Id').val(id);
    $('#ParentId').val(parent);
    $('#Text').val(text);
    $('#Url').val(url);
    $('#Icon').val(icon);
    $('#Active').prop('checked', active);
}

function SetNewData(e) {
    var id = $(e).attr("menu-id");
    $('#Id').val(0);
    $('#ParentId').val(id);
}


function resetMenuData() {
    $('#Id').val("");
    $('#Text').val("");
    $('#Url').val("");
    $('#Icon').val("");
    $('#ParentId').val("");
    $('#Active').prop('checked', false);
}

function saveMenu() {
    var btn = $(this);
    btn.hide();
    var form = $('#MenuForm')[0];
    var data = new FormData(form);
    showLoading(labelsAdmin.Processing);
    $.ajax({
        type: "POST",
        enctype: 'multipart/form-data',
        url: "/Admin/Menu/UpdateMenu",
        data: data,
        processData: false,
        contentType: false,
        cache: false,
        timeout: 600000,
        success: function (data) {
            hideLoading();
            alertModal(labelsAdmin.succesAlert);
            btn.show();
        },
        error: function (e) {
            hideLoading();
            alertModal(labelsAdmin.errorMessage, "Error: <br/>" + e.responseText);
            btn.show();
        }
    });
}

function newMenuHtml(text) {
    var html = '';
    html += '<li class="dd-item dd3-item" data-id="0">';
    html += '<div class="dd-handle dd3-handle"></div>';
    html += '<div class="dd3-content">';
    html += '<span menu-id="0"><strong>' + text + '*</strong></span>';
    html += '</div>';
    html += '</li>';
    return html;

}



function cloneHtml(text,id) {
    var html = '';
    html += '<li class="dd-item dd3-item" data-id="' + id + '" cloned="true">';
    html += '<div class="dd-handle dd3-handle"></div>';
    html += '<div class="dd3-content">';
    html += '<span menu-id="' + id+ '"><strong>' + text + '*</strong></span>';
    html += '</div>';
    html += '</li>';
    return html;

}

// Nuevo item a nivel raíz (top level menu)
function newTopLevelMenu() {
    resetMenuData();
    $('#Id').val(0);
    $('#ParentId').val(0);
    $(".modal-title").html("Menú Raíz > " + labelsAdmin.newMenu);
    $("#MenuData").appendTo("body").modal().show();
}
'use strict';

$(start);

function start() {
    $(".infoReadOnly :input").prop("disabled", true);

    $("#MaterialData_QtyMonthly").change(changeQtyMonthly);
    $("#btnSave").click(save);
    $("#btnAddMaterialDataMaterials").click(addMaterialData_Material);
    $('.Adhesive').change(changeAdhesive);
    $('.btnAddUploadDirect').change(doReCreateDirect);

    changeAdhesive();
    DeleteMaterial();

    //if ("@ViewBag.Files" == "True")
    //    addFiles();

}

function save() {
    showLoading(labels.processing);
    $("#btnSave").hide();
    $(".infoReadOnly :input").prop("disabled", false);
    $("#frmRequestQuotation").submit();
}

function changeAdhesive() {
    var Adhesive = $('input[name="MaterialData.Adhesive"]:checked').val();

    if (Adhesive == "True")
        $("#AdhesiveInformation").show("slow");
    else
        $("#AdhesiveInformation").hide("slow");
}

function changeQtyMonthly() {
    var qtyMonthly = $("#MaterialData_QtyMonthly").val();
    if (!isNaN(qtyMonthly)) {
        var annual = qtyMonthly * 12;
        $("#MaterialData_QtyAnnual").val(annual);
    }
    else
        $("#MaterialData_QtyAnnual").val(null);
}

function addFiles() {
    $("#btnSave").hide();
    //$("#fileModal").modal("show");
    $("#fileModal").appendTo("body").modal("show");


    $("#upload_Folio").val("@ViewBag.Folio");
    $("#upload_Status").val("@ViewBag.Status");
}

//************ Direct File
function doReCreateDirect(e) {
    if (!e.target.files)
        return;

    var files = e.target.files;
    var fileName = files[0].name;

    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);
    var extensionIsValid = false;
    var extensions = ['jpg', 'png', 'pdf', 'jpeg'];

    extensionIsValid = validateImage(fileExtension, extensions);

    if (!extensionIsValid) {
        $(this).val(null);
        var msj = "@Resource.OnlyExtension"
        $.each(extensions, function (index, itemData) {
            msj += ", " + itemData
        });

        return alertModal(labels.error, msj, 'fa fa-times-circle');
    }

    var tbody = $('#selectedFiles tbody');
    var index = tbody.children().length + 1;
    var html = '<tr><td>' + fileName + '</td>';
    html = html + "<td><div class='widget-toolbar' role='menu'><a href='#' class='btn btn-outline-danger btn-xs' id='btnUploadDelete[" + index + "]'>";
    html = html + "<i class='far fa-trash-alt' title=" + labelMD.Delete + "></i>" + "</a></div></td></tr>";

    var inputFile = $('#inputsFile');
    var inputHtml = "<input name='fileUpload' id='fileToUpload[" + index + "]' type='file' class='btnAddUploadDirect'/>";

    $(inputHtml).appendTo(inputFile);
    $(html).appendTo(tbody);

    $(this).hide();
    var inputAdd = document.getElementById('fileToUpload[' + index + ']');
    $(inputAdd).change(doReCreateDirect);

    var buttonDelete = document.getElementById('btnUploadDelete[' + index + ']');
    $(buttonDelete).click(function (e) {
        e.preventDefault();
        var tbody = $('#selectedFiles tbody');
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

function updateIndexDirect(MaxIndex) {
    var index = 1;
    var tbody = $('#selectedFiles tbody tr');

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

function addMaterialData_Material() {
    var tbody = $('#dtMaterialDataMaterials tbody');
    var index = tbody.children().length;
    var d = '<tr><td>';
    d += '<input name="MaterialData.Materials[' + index + '].Material" class="form-control input-sm" type="text"';
    d += '</td><td><div class="widget-toolbar" role="menu">';
    d += '<a href="#" class="btn btn-outline-danger btn-xs btnMaterialsDelete">';
    d += "<i class='far fa-trash-alt' title=" + labelMD.Delete + "></i>" + "</a></div></td></tr>";


    $(d).appendTo(tbody);

    var $botonElimina = $(".btnMaterialsDelete");
    //var $botonElimina = $("#btnAddItemDelete_" + index);
    $botonElimina.click(function (e) {
        e.preventDefault();
        var parent = $(this).parent().parent().parent();
        parent.remove();

        updateIndexTable();
    });
}

function DeleteMaterial() {
    var $botonElimina = $(".btnMaterialsDelete");
    //var $botonElimina = $("#btnAddItemDelete_" + index);
    $botonElimina.click(function (e) {
        e.preventDefault();
        var parent = $(this).parent().parent().parent();
        parent.remove();

        updateIndexTable();
    });
}

function updateIndexTable() {
    var index = 0;
    var tbody = $("#dtMaterialDataMaterials tbody tr");

    $.each(tbody, function (a, tr) {
        var tr = $(tr);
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
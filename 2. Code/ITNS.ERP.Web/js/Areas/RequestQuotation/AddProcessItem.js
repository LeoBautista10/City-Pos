'use strict';
$(start);

function start() {
    $('#btnAddProcess').click(btnAddProcessClick);
    $('#btnModalProcessAdd').click(addProcessdt);
    
}

function btnAddProcessClick() {
    clearModal();
    $("#myModal").appendTo("body").modal("show");
}

function clearModal() {
    $("#cmbmodalMachine").html('');
    $("#cmbmodalMachineOptional").html('');
    $("#cmbmodalProcess").val(null).change();
    $("#cmbmodalMachine").val(null).change();
    $("#cmbmodalMachineOptional").val(null).change();
}

function addProcessdt() {
    
    var process = $("#cmbmodalProcess").val();
    if (process == '' || process == null) {
        alertModal(label.error, label.noprocess, "fa fa-times-circle");
        $("#btnModalProcessAdd").show();
        return;         
    }

    $("#myModal").appendTo("body").modal("hide");

    var machine = $("#cmbmodalMachine").val();
    if (machine == '' || machine == null) {
        alertModal(label.error, label.nomachine, "fa fa-times-circle"); 
        $("#btnModalProcessAdd").show();
        //$("#myModal").appendTo("body").modal("hide");
        return;
    }

    var machineOptional = $('#cmbmodalMachineOptional').val()
    if (machine === machineOptional) {
        alertModal(label.error, label.noOptionalmachine, "fa fa-times-circle");
        $("#btnModalProcessAdd").show();
        //$("#myModal").appendTo("body").modal("hide");
        return;
    }

    var ProcessText = $("#cmbmodalProcess").select2('data')[0].text;
    var Machinetext = $("#cmbmodalMachine").select2('data')[0].text;
    var MachineOptionaltext = machineOptional == "" || machineOptional == null || machineOptional == undefined ? "N/A" : $("#cmbmodalMachineOptional").select2('data')[0].text;

    var tbody = $('#dtProcessItem tbody');

    var index = tbody.children().length;

    var html = htmlToAddItemSales(
        index
        , process
        , ProcessText
        , machine
        , Machinetext
        , machineOptional
        , MachineOptionaltext
    );

    $(html).appendTo(tbody);

    $(".btnDeleteItemSale").click(deleteArticle);

    setTimeout(function () {
        clearModal();
        $("#myModal").appendTo("body").modal("show");
    }, 500);

}

function htmlToAddItemSales(
    index
    , process
    , ProcessText
    , machine
    , Machinetext
    , machineOptional
    , MachineOptionaltext
) {
    var order = index;
    order++;

    var html = '<tr>';
    html += '<td class="text-center">';
    html += '<input type="hidden" name="RQ_Process.ProcessItem[' + index + '].ProcessId" class="form-control text-center index"  value="' + process + '" readonly="readonly">';
    html += '<input type="hidden" name="RQ_Process.ProcessItem[' + index + '].MachineId" class="form-control text-center index"  value="' + machine + '" readonly="readonly">';
    html += '<input type="hidden" name="RQ_Process.ProcessItem[' + index + '].OptionalMachineId" class="form-control text-center index"  value="' + machineOptional + '" readonly="readonly">';
    html += '<input type="hidden" name="RQ_Process.ProcessItem[' + index + '].Process" class="form-control text-center index"  value="' + ProcessText + '" readonly="readonly">';
    html += '<span>' + ProcessText + '</span>';
    html += '</td>';
    html += '<td class="text-center">';
    html += '<input type="hidden" name="RQ_Process.ProcessItem[' + index + '].Machine" class="form-control text-center index"  value="' + Machinetext + '" readonly="readonly">';
    html += '<span>' + Machinetext + '</span>';
    html += '</td>';
    html += '<td class="text-center">';
    html += '<input type="hidden" name="RQ_Process.ProcessItem[' + index + '].OptionalMachine" class="form-control text-center index"  value="' + MachineOptionaltext + '" readonly="readonly">';
    html += '<span>' + MachineOptionaltext + '</span>';
    html += '</td>';
    html += '<td class="text-center">';
    html += '<input type="hidden" name="RQ_Process.ProcessItem[' + index + '].Order" class="form-control text-center index"  value="' + order + '" readonly="readonly">';
    html += '<span>' + order + '</span>';
    html += '<td><button type="button"  class="btn btn-outline-danger btn-xs btnDeleteItemSale"><i class="far fa-trash-alt"></i></button> </td>';
    html += '</td>';
    html += '</tr>';
    return html;
}


function deleteArticle(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();
    updateIndexTableEvaluation();
}

function updateIndexTableEvaluation() {
    var index = 0;
    var tbody = $("#dtProcessItem tbody tr");

    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/\d+/g, index);
            }

            if (name !== undefined) {
                id = id.replace(/\d+/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
        index++;
    });

}
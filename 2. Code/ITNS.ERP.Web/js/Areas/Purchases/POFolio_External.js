'use strict';


$(start);

function start() {
    $("#btnSearch").click(search);
    //$('.ToDisable').click(OpeModalEnabledDisabled);
    $('#btPoenbaledDisabled').click(ToDisablePO);

    if (dataValues.used === 'True')
        document.getElementById("Used_true").checked = true;
    else
        document.getElementById("Used_false").checked = true;

    if (dataValues.IncPO === 'True')
        document.getElementById("IncPO_true").checked = true;
    else
        document.getElementById("IncPO_false").checked = true;

    $('#PurchaseOrderId').select2({
        minimumInputLength: 4,
        ajax: {
            url: urls.getPos,
            type: 'POST',
            dataType: 'json',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            processResults: function (data) {
                return {
                    results: $.map(data, function (item) {
                        return {
                            text: item.Text,
                            id: item.Value
                        }
                    })
                };
            }

        }
    });
}

function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#PurchaseOrderForm").submit();
}

function OpeModalEnabledDisabled(Id, foliopo, OP, incPO) {

 
    if (Id === null || Id === "")
        return;

    $('#POId').val(Id);
    $('.PoTxt').text(foliopo);
    //$('#OperationPOE').text(OP);

    if (OP == "true" || OP === true)
        $('#Authorize').prop('checked', true);
    else
        $('#Reject').prop('checked', true);


    if (incPO == "true" || incPO === true)
        $('#IncPO').prop('checked', true);
    else
        $('#NoIncPO').prop('checked', true);

    $("#modalEnabledDisabled").appendTo("body").modal("show");
    
}

function ToDisablePO() {

    var Id = $('#POId').val();


    if (Id === null || Id === "")
        return;
    var status = $('input[name="StatusInvoice"]:checked').val();
    if (status == "" || status == undefined) {
        $('#StatusInvoiceVal').addClass("field-validation-error");
        $('#StatusInvoiceVal').removeClass("field-validation-valid");
    } else {
        $('#StatusInvoiceVal').addClass("field-validation-valid");
        $('#StatusInvoiceVal').removeClass("field-validation-error");
    }

    var IncPO = $('input[name="IncPOs"]:checked').val();

    if (IncPO == "" || IncPO == undefined) {
        $('#IncPOVal').addClass("field-validation-error");
        $('#IncPOVal').removeClass("field-validation-valid");
    } else {
        $('#IncPOVal').removeClass("field-validation-error");
        $('#IncPOVal').addClass("field-validation-valid");
    }
        

    //if (status === false || status === 'false' || status === 'False') {
    //    $("#modalEnabledDisabled").appendTo("body").modal("hide");
    //    return;
    //}

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.EnableDisablePO_external
        , method: 'POST'
        , cache: false
        , data: { Id: Id, Active: status, IncPO: IncPO}
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        hideLoading();
        alertModal(labels.successfullyProcessed, labels.successfullyProcessed, 'fa fa-times-circle');
        search();

        

     
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}
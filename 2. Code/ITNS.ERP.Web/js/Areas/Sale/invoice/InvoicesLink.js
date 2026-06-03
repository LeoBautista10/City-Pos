'use stric';
$(startLink);
function startLink() {


    switch (dataValues.Action) {
        case "Create":

            $('.AddInvoicesToLink').change(AddInvoicesToLinkChange);
            AddInvoicesToLinkChange();
            $('#btnAddInvoicesToLink').click(OpenModalInvoicesToLink);
            $('#TypeRealtionSATId').change(TypeRealtionSATIdChnage);
            break;
        case "InvoiceWitPickingList":
            $('.col_InvoicesToLink').hide();
            $('.AddInvoicesToLink').change(AddInvoicesToLinkChange);
            AddInvoicesToLinkChange();
            $('#btnAddInvoicesToLink').click(OpenModalInvoicesToLink);
            $('#TypeRealtionSATId').change(TypeRealtionSATIdChnage);
            break;
        case "Edit":

            break;
        case "Detail":
            AddInvoicesToLinkChange();
            break;


    }
}


function AddInvoicesToLinkChange() {
    var addInvoicesToLink = $('input[name="AddInvoicesToLink"]:checked').val();

    if (addInvoicesToLink === "true" || addInvoicesToLink === "True") {
        $('.col_InvoicesToLink').show();
    } else {
        $('.col_InvoicesToLink').hide();
    }
}


function OpenModalInvoicesToLink() {


    let CustomerId = $('#CustomerId').val();
    if (CustomerId === "" || CustomerId === null)
        return;

    if ($('#dtInvoicesRelated>tbody>tr').length > 0) {
        $('#TypeRealtionSATId').prop('disabled', true);
    } else {
        $('#TypeRealtionSATId').val("").change();
        $('#dtInvoicesToLink>tbody>tr').remove();
    }
    
    $('#ModalInvoicesToLink').appendTo('body').modal('show');

}

function TypeRealtionSATIdChnage() {
    let TypeRealtionSATId = $('#TypeRealtionSATId').val();
    let CustomerId = $('#CustomerId').val();
    if (CustomerId === "" || CustomerId === null || TypeRealtionSATId === "" || TypeRealtionSATId === null)
        return;
    getInvoicestoLink(CustomerId, TypeRealtionSATId);
}

function getInvoicestoLink(CustomerId, TypeRelationSAT) {
    showLoading(labels.processing);

    $('#dtInvoicesToLink>tbody>tr').remove();
    var request = $.ajax({
        url: urls.GetInvoicesToLink
        , method: 'POST'
        , data: { __RequestVerificationToken: getToken(), CustomerId, TypeRelationSAT }
        , cache: false
    });

    request.done(function (data) {

        if (data === 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }
        $('#dtInvoicesToLink>tbody').append(data);
        hideLoading();


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });

    });


}

$(document).ready(function () {
    $(".searchInvoicesToLink>#search").keyup(function () {
        _this = this;
        // Show only matching TR, hide rest of them
        $.each($("#dtInvoicesToLink>tbody>tr"), function () {
            if ($(this).text().toLowerCase().indexOf($(_this).val().toLowerCase()) === -1)
                $(this).hide();
            else
                $(this).show();
        });
    });
});

function AddInvoicesToLink() {

    let TypeRealtionSATId = $('#TypeRealtionSATId').val();

    let valid = true;
    if (TypeRealtionSATId === "") {
        $('#TypeRealtionSATId').addClass("input-validation-error")
            .parent()
            .find("span[data-valmsg-for]")
            .removeClass("field-validation-valid")
            .addClass("field-validation-error")
            .text(labels.Required);
        valid = false;
    } else {
        $('#TypeRealtionSATId').removeClass("input-validation-error")
            .parent()
            .find("span[data-valmsg-for]")
            .addClass("field-validation-valid")
            .removeClass("field-validation-error")
            .text("");
    }

    let IndexTbLink = $('#dtInvoicesRelated>tbody>tr').length;
    let checks = $('#dtInvoicesToLink>tbody>tr :input.cboxInvoicesLinked:checkbox:checked');

    if (checks.length === 0) {
        $('#dtInvoicesToLinkCaption').find("span[data-valmsg-for]")
            .removeClass("field-validation-valid")
            .addClass("field-validation-error")
            .text(labels.SelectAtLeastOneInvoice);
        valid = false;
    } else {
        $('#dtInvoicesToLinkCaption').find("span[data-valmsg-for]")
            .addClass("field-validation-valid")
            .removeClass("field-validation-error")
            .text("");
    }

    if (!valid)
        return;

    let TypeRealtionSATText = $('#TypeRealtionSATId option:selected').text();

    let html = '';
    $.each(checks, function (index, val) {
        let tr = $(val).parent().parent();
        let Id = $(tr).find('input.rInvoiceId').val();
        let UUid = $(tr).find('input.rUUIdInvoice').val();
        let Folio = $(tr).find('input.rfolioInvoice').val();

        if ($(`#dtInvoicesRelated>tbody>tr.${Id}`).length == 0) {
            html += `<tr class="${Id}"><td>
                        <input name="Lst_InvoicesRelated[${IndexTbLink}].InvoiceRelatedId" type="hidden" value="${Id}" />
                        <input name="Lst_InvoicesRelated[${IndexTbLink}].InvoiceReltedUUID" type="hidden" value="${UUid}" />
                        <input name="Lst_InvoicesRelated[${IndexTbLink}].InvoiceRelatedFolio" type="hidden" value="${Folio}" />
                        <span>${UUid}</span>
                    </td>
                    <td>
                        <input name="Lst_InvoicesRelated[${IndexTbLink}].TypeRelation" type="hidden" value="${TypeRealtionSATText}" />
                        <input name="Lst_InvoicesRelated[${IndexTbLink}].SAT_TypeRelationId" type="hidden" value="${TypeRealtionSATId}" />
                        <span>${TypeRealtionSATText}</span>
                    </td>
                    <td>
                        <button type="button" class="btn btn-outline-danger btn-xs InvoiceLinkDeleteRow" onclick=removeInvoicesLink(this)><i class="far fa-trash-alt"></i></button>
                    </td>
                </tr>`;
            IndexTbLink++;
        }

       

    });

    $('#dtInvoicesRelated>tbody').append(html);
    $('#ModalInvoicesToLink').appendTo('body').modal('hide');
}


function removeInvoicesLink(e) {
    $(e).parent().parent().remove();
    var index = 0;
    var tbody = $("#dtInvoicesRelated>tbody>tr");

    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.attr('data-index', index);

        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');
            if (id !== undefined)
                id = id.replace(/[0-9]+/g, index);
            if (name !== undefined)
                name = name.replace(/[0-9]+/g, index);
            input.attr('id', id).attr('name', name);
        });



        index++;
    });

}
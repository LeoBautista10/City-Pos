
function getManifiestoDiscounts() {

    let tbody = $('#dtManifiestoDiscounts>tbody');
    tbody.html('');
    var CustomerShiptoId = $('#CustomerShipToId').val();

    if (CustomerShiptoId === null || CustomerShiptoId === "" || CustomerShiptoId == undefined)
        return;

    showLoading(labels.processing);


    var request = $.ajax({
        url: urls.GetDiscountByCustomerPlaceShipto
        , method: 'POST'
        , data: { CustomerShiptoId }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }
        $(data).appendTo(tbody);
        numeric()
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });

}

function addDiscountManifuiesto() {

    console.warn(dataValues.ManifiestoDiscounts);

    let index = $('#dtManifiestoDiscounts>tbody>tr').length;
    let tbody = $('#dtManifiestoDiscounts>tbody');
    let html = getManifiestoDiscountTr(index, dataValues.ManifiestoDiscounts);
    $(html).appendTo(tbody);
    numeric();
    //comboBox();   

  

    


  
}

const getManifiestoDiscountTr = (index, discounts) => {
    let discountsOptions = `<option value="">${labels.select}</option>`;

    $.each(discounts, function (i, val) {
        discountsOptions += `<option value="${val.Value}">${val.Text}</option>`;
    });

    return `<tr>
                    <td>
                        <select name="Lst_ManifiestoDiscountsVM[${index}].Cat_DiscountId" class="form-control comboBox">
                        ${discountsOptions}
                        </select>
                    </td>
                    <td>
                        <input type="checkbox" name="Lst_ManifiestoDiscountsVM[${index}].Percentage" value="True"  checked class="form-control comboBox">
                    </td>
                    <td class="text-center">
                        <input type="number" name="Lst_ManifiestoDiscountsVM[${index}].Value" class="form-control numeric text-right">
                    </td>
                    <td class="text-right">
                        <button type="button" class="btn btn-outline-danger btn-xs btnDeleteItem" onclick='deleteDiscountManifiesto(this,event)'>
                            <i class="far fa-trash-alt"></i>
                        </button>
                    </td>
               </tr>`
}

function deleteDiscountManifiesto(e) {

    let tr = $(e).parent().parent();
    if (tr === null || tr === undefined)
        return;
    tr.remove();

    var index = 0;
    let tbody = $('#dtManifiestoDiscounts>tbody>tr');
    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);
            var name = input.attr('name');
            if (name !== undefined)
                name = name.replace(/[0-9]/g, index);
            input.attr('name', name);
        });

        tr.find('select').each(function (i, element) {
            var input = $(element);
            var name = input.attr('name');
            if (name !== undefined)
                name = name.replace(/[0-9]/g, index);
            input.attr('name', name);
        });

        index++;
    });
}
'use strict';



$(start);

function start() {
    $('#btnAddSellerCenter').click(AddSellerCenter);
    $('.btnDeleteItemSellerCenter').click(deleteItemSellerCenter);
    $('.sellercenterid').change(sellerCenterIdChange);
}

function AddSellerCenter() {


    var tbody = $('#table_ItemSellerCenter tbody');

    var index = tbody.children().length;

    let html_td = '<tr>';
    html_td += '<td>';

    html_td += '<div class="form-group">';
            
    html_td += '<div class="RadioCheckboxStyle">';
    html_td += '<div class="radio">';
    html_td += '<input type="radio" name="ItemSellerCenter[' + index + '].Active" value="true" class="form-control" id="ItemSellerCenter[' + index + '].ActiveYes">';
    

html_td += '<label for="ItemSellerCenter[' + index + '].ActiveYes">' + labels.Yes + '</label>';
    html_td += '<input type="radio" name="ItemSellerCenter[' + index + '].Active" value="false" class="form-control" id="ItemSellerCenter[' + index + '].ActiveNo">';
    html_td += '<label for="ItemSellerCenter[' + index + '].ActiveNo">' + labels.No + '</label>';
html_td += '</div>';
html_td += '</div>';
            
html_td += '</div>';
    
    html_td += '</td>';
    html_td += '<td>';
    html_td+= '<input type="text" name="ItemSellerCenter[' + index + '].SKU" class="form-control">';
    html_td += '</td>';
    html_td += '<td>';
    html_td += '<select id="ItemSellerCenter[' + index + '].SellerCenterId" name="ItemSellerCenter[' + index + '].SellerCenterId" class=" form-control sellercenterid" data-sellercenterid>';
    html_td += '<option value = ""> ' + labels.select + '</option>'
    if (dataValues.SellerCenters != "") {
        $.each(dataValues.SellerCenters, function (index, value) {
            html_td += '<option value = "' + value.Value + '"> ' + value.Text + '</option>'
        });
    }
    
    html_td += '</select'

    
    html_td += '</td>';
    html_td += '<td>';
    html_td += '<textarea class="form-control" cols="1" rows="2" name="ItemSellerCenter[' + index + '].Description"></textarea>';                     
    html_td += '</td>';
    html_td += '<td>';
    html_td += '<input type="number" name="ItemSellerCenter[' + index + '].Price" class="form-control numeric">';
    html_td += '</td>';
    html_td += '<td>';
    html_td += '<select id="ItemSellerCenter[' + index + '].Gift_ArticleId" name="ItemSellerCenter[' + index + '].Gift_ArticleId" class=" form-control giftarticleid" data-giftarticleid>';
    html_td += '<option value = ""> ' + labels.select + '</option>'
    if (dataValues.Gifts != "") {
        $.each(dataValues.Gifts, function (index, value) {
            html_td += '<option value = "' + value.Value + '"> ' + value.Text + '</option>'
        });
    }

    html_td += '</select'


    html_td += '</td>';
    html_td += '<td><button type="button"  class="btn btn-outline-danger btn-xs btnDeleteItemSellerCenter"><i class="far fa-trash-alt"></i></button> </td>'
    html_td += '</tr>';

    $(html_td).appendTo(tbody);

    $('.btnDeleteItemSellerCenter').click(deleteItemSellerCenter);
    $('.sellercenterid').change(sellerCenterIdChange);
}


function deleteItemSellerCenter(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();
    
    updateIndexTbItemSellerCenter();
}

function updateIndexTbItemSellerCenter() {
    var index = 0;
    var tbody = $("#table_ItemSellerCenter>tbody>tr");

  

    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]+/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]+/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
        tr.find('textarea').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]+/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]+/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
        index++;
    });

}

function sellerCenterIdChange(e) {
    e.preventDefault();
    var sellerId = $(this).val();
    var inputChange = $(this);

    if (sellerId === null || sellerId === undefined || sellerId === "")
        return;

    var rows = $('#table_ItemSellerCenter>tbody>tr');


    $.each(rows, function (i, val) {
        var row_Sellerid = $(val).find('select[data-sellercenterid]').val();

        if (row_Sellerid === sellerId) {

            var FindedImput = $(val).find('select[data-sellercenterid]');
            if (inputChange[0].id !== FindedImput[0].id) {
                inputChange.val("").change();
                alertModal(labels.error, "No se pueden repetir los Seller Center", 'fa fa-times-circle');
            }
            
            
        }
    });
    
}
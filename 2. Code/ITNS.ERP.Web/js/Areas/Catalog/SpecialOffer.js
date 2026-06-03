'use strict';

$(start)
function start() {
    
    $('#btnSave').click(save);
    $('.btnDeleteSpecialOfferItem').click(deleteItemSellerCenter);
    $('.offerquantity').change(qauntityChange);
    $('.giftquantity').change(qauntityChange);

    
    $('.btnAddGift').click(AddGift);
    $(".comboBox").select2();
    if (datavalues.Action == "Detail") {
        $('#catalogForm :input').prop('disabled', true);
        $('.nav-link').prop('disabled', false);
    }
    $("#btnSearch").hide();
    $("#btnSearch").click(SearchWHS);


    $('#CheckALl').change(CheckALlChange);
}

function save() {
    showLoading(labels.processing);
    $("#btnSave").hide();
    $("#catalogForm").submit();
}

function addNewRow() {
    let dtTrs = $('#dtOfferItems>tbody>tr');
    $('#dtOfferItems>tbody').append(getNewRow(dtTrs.length, datavalues.GroupSpecialOffer, datavalues.GroupSpecialOfferGifts));
    $('.btnDeleteSpecialOfferItem').click(deleteItemSellerCenter);

    $('.offerquantity').change(qauntityChange);
    $('.giftquantity').change(qauntityChange);
}

const getNewRow = (Index, Promociones,Regalos) => {
    let html = '<tr>';
    html += '<td>';
    html += '<select id="Items[' + Index + '].Cat_GroupSpecialOfferId" name="Items[' + Index + '].Cat_GroupSpecialOfferId" class=" form-control groupspecialofferid " >';
    html += '<option value = ""> ' + labels.select + '</option>'
    if (Promociones) {
        $.each(Promociones, function (i, value) {
            html += '<option value = "' + value.Value + '"> ' + value.Text + '</option>'
        });
    }

    html += '</select'
    html += '</td>';
    html += '<td>';
    html += '<input type="number" name="Items[' + Index + '].SpecialOffer_Quantity" class="form-control numeric text-right offerquantity">';
    html +='<span class="field-validation-valid" data-valmsg-for="Name" data-valmsg-replace="true"></span>'
    html += '</td>';

    html += '<td>';
    html += '<select id="Items[' + Index + '].Cat_GroupGiftId" name="Items[' + Index + '].Cat_GroupGiftId" class=" form-control groupgiftid " >';
    html += '<option value = ""> ' + labels.select + '</option>'
    if (Regalos) {
        $.each(Regalos, function (i, value) {
            html += '<option value = "' + value.Value + '"> ' + value.Text + '</option>'
        });
    }

    html += '</select'
    html += '</td>';
    html += '<td>';
    html += '<input type="number" name="Items[' + Index + '].Gift_Quantity" class="form-control numeric text-right giftquantity ">';
    html += '<span class="field-validation-valid" data-valmsg-for="Name" data-valmsg-replace="true"></span>'
    html += '</td>';
    html += '<td><button type="button"  class="btn btn-outline-danger btn-xs btnDeleteSpecialOfferItem"><i class="far fa-trash-alt"></i></button> </td>'
    html += '</tr>';
    return html;
};

function deleteItemSellerCenter(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();

    updateIndexTbSpecialOffer();
}

function updateIndexTbSpecialOffer() {
    var index = 0;
    var tbody = $("#dtOfferItems>tbody>tr");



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

function qauntityChange(e) {

    let inputValue = $(this).val();

    if (inputValue === "" || inputValue === null || inputValue == undefined)
        return;

    let inputToShowInvalid = $(this);
    if (parseInt(inputValue) <= 0) {
        inputToShowInvalid.addClass("input-validation-error");;
        inputToShowInvalid.parent().find("span[data-valmsg-for]").removeClass("field-validation-valid")
            .addClass("field-validation-error")
            .text(labels.QuantityGreatherThanZero);
    } else {
        inputToShowInvalid.removeClass("input-validation-error");;
        inputToShowInvalid.parent().find("span[data-valmsg-for]").removeClass("field-validation-error")
            .addClass("field-validation-valid")
            .text("");
    }
        

}


function addNewRow2() {
    let Index = $('#UlOffers>li').length;
    $('#UlOffers').append(getNewLiParenthtml(Index, datavalues.GroupSpecialOffer, datavalues.GroupSpecialOfferGifts));
    $('.offerquantity').change(qauntityChange);
    $('.giftquantity').change(qauntityChange);
}

function DeleteLiOffer(e) {
    ($(e.currentTarget).parent().parent().parent().parent()).remove();
    updateIndexliParent();
}
const getNewLiParenthtml = (Index, Promociones,Regalos) => {
    let html = '';
    html += '<li class="list-group-item" >';
    html += '<div class="row">';
        html += '<div class="col-md-6">';
            html += '<div class="form-group">';
                html += '<label class="control-label requiredform " for="Items[' + Index + '].Cat_GroupSpecialOfferId">'+labels.SpecialOffer+' </label>';
                html += '<select id="Items[' + Index + '].Cat_GroupSpecialOfferId" name="Items[' + Index + '].Cat_GroupSpecialOfferId" class=" form-control groupspecialofferid inputParent" >';
                html += '<option value = ""> ' + labels.select + '</option>'
                if (Promociones) {
                    $.each(Promociones, function (i, value) {
                        html += '<option value = "' + value.Value + '"> ' + value.Text + '</option>'
                    });
                }

                 html += '</select>';
            html += '</div>';
        html += '</div>';


        html += '<div class="col-md-3">';
            html += '<div class="form-group ">';
                html += '<label class="control-label requiredform " for="Items[' + Index + '].SpecialOffer_Quantity">' + labels.Quantity + ' </label>';
    html += '<input type="number" name="Items[' + Index + '].SpecialOffer_Quantity" class="form-control numeric text-right offerquantity inputParent">';
                html += '<span class="field-validation-valid" data-valmsg-for="Name" data-valmsg-replace="true"></span>'
            html += '</div>';
    html += '</div>';

    html += '<div  class="col-md-3">'
    html += '<div class="btn-group" role="group">';
    html += '<br>'
    html += '<button type = "button"  class="btn btn-outline-success btn-sm btnAddGift" onclick="AddGift(event)" > <i class="fas fa-gift"></i></button >';
    html += '<button type = "button"  class="btn btn-outline-danger btn-sm " onclick="DeleteLiOffer(event)" > <i class="far fa-trash-alt"></i></button >';
    html += '</div>';
    html += '</div>';
    html += '</div>';


    html += '<ul class="ulgifts">';
    html += '<li class="list-group-item">';
    html += '<div class="row">';
    html += '<div class="col-md-6">';

    html += '<select id="Items[' + Index + '].SpecialOfferItemGifts[0].Cat_GroupGiftId" name="Items[' + Index + '].SpecialOfferItemGifts[0].Cat_GroupGiftId" class=" form-control groupspecialofferid " >';
    html += '<option value = ""> ' + labels.select + '</option>'
    if (Regalos) {
        $.each(Regalos, function (i, value) {
            html += '<option value = "' + value.Value + '"> ' + value.Text + '</option>'
        });
    }

    html += '</select>';


    html += '</div>';
    html += '<div class="col-md-3">';
    html += '<input type="number" name="Items[' + Index + '].SpecialOfferItemGifts[0].Gift_Quantity" class="form-control numeric text-right giftquantity">';
    html += '<span class="field-validation-valid" data-valmsg-for="Name" data-valmsg-replace="true"></span>'


    html += '</div>';
    html += '</div>';
    html += '</li>';

    html += '</ul>';

html += '</li>';
   

    return html;
}

function AddGift(e) {
    console.warn("sI LLEGA");
    let lastLi = $(e.currentTarget).parent().parent().parent().parent();
    let LastUlInli = $(lastLi).children('ul.ulgifts').last()
    let indexGifts = $(LastUlInli).children().length;
    let IndexParent = $(lastLi).index();;
    let ChildLi = getNewLiChildHtml(IndexParent, indexGifts, datavalues.GroupSpecialOfferGifts);
    LastUlInli.append(ChildLi);
    $('.giftquantity').change(qauntityChange);
}

const getNewLiChildHtml = (indexParent,index, Regalos) => {

    let html = '';
    html += '<li class="list-group-item">';
    html += '<div class="row">';
    html += '<div class="col-md-6">';

        html += '<select  name="Items[' + indexParent + '].SpecialOfferItemGifts['+index+'].Cat_GroupGiftId" class=" form-control groupspecialofferid " >';
        html += '<option value = ""> ' + labels.select + '</option>'
        if (Regalos) {
            $.each(Regalos, function (i, value) {
                html += '<option value = "' + value.Value + '"> ' + value.Text + '</option>'
            });
        }
        html += '</select>';
    html += '</div>';
    html += '<div class="col-md-3">';
        html += '<input type="number" name="Items[' + indexParent + '].SpecialOfferItemGifts[' + index+'].Gift_Quantity" class="form-control numeric text-right giftquantity">';
        html += '<span class="field-validation-valid" data-valmsg-for="Name" data-valmsg-replace="true"></span>'
    html += '</div>';

    html += '<div  class="col-md-1">'
    
    html += '<button type = "button"  class="btn btn-outline-danger btn-xs " onclick="deleteGift(event)" > <i class="far fa-trash-alt"></i></button >';
    
    html += '</div>';

    html += '</div>';
    html += '</li>';

    return html;
}

function deleteGift(e) {
    let ul = $(e.currentTarget).parent().parent().parent().parent();

    ($(e.currentTarget).parent().parent().parent()).remove();

    let index = 0;
    $.each(ul.children(), function (ig, li) {

        $(li).find('input').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

            var name = input.attr('name');

            if (name !== undefined) {
                //name = name.replace('[0-9]/', index);
                let arrayName = name.split('.')
                //replace(/[0-9]/g, index)

                let IndexOk = arrayName[1];
                IndexOk = IndexOk.replace(/[0-9]/g, index);
                name = arrayName[0] + "." + IndexOk + "." + arrayName[2];

            }

            input.attr('name', name);
        });

        $(li).find('select').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace([0 - 9], index);
            }

            if (name !== undefined) {
                //name = name.replace('[0-9]', index);
                let arrayName = name.split('.')
                let IndexOk = arrayName[1];
                IndexOk = IndexOk.replace(/[0-9]/g, index);
                name = arrayName[0] + "." + IndexOk + "." + arrayName[2];
            }

            input.attr('id', id).attr('name', name);
        });

        index++;
    });

   
}

function updateIndexliParent() {
    let index = 0;
   let list= $('#UlOffers>li');

    $.each(list, function (i, li) {
        //var tr = $(b);
        $(li).find('input').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]/, index);
            }

            input.attr('id', id).attr('name', name);
        });

        $(li).find('select').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]/, index);
            }

            input.attr('id', id).attr('name', name);
        });
  
        index++;
    });

  
}

function updateIndexLiChild() {
    let index = 0;
    let ulChild = $('#UlOffers>li ul');

    $.each(ulChild, function (i, li) {

        $(li).find('input').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace([0-9], index);
            }

            if (name !== undefined) {
                name = name.replace('[0-9]', index);
            }

            input.attr('id', id).attr('name', name);
        });

        $(li).find('select').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace([0 - 9], index);
            }

            if (name !== undefined) {
                name = name.replace('[0-9]', index);
            }

            input.attr('id', id).attr('name', name);
        });

        index++;
    });
}


document.addEventListener("DOMContentLoaded", function () {
    var btnSearch = document.getElementById("btnSearch");


    function handleTabChange(event) {
        var activeTabId = event.target.id;
        if (activeTabId === 'nav-warehouse-tab') {
            if (btnSearch) {
                $("#btnSearch").show();
            }
        } else {
            if (btnSearch) {
                $("#btnSearch").hide();
            }
        }
    }


    var tabs = document.querySelectorAll('.nav-link');
    tabs.forEach(function (tab) {
        tab.addEventListener('click', handleTabChange);
    });
});



function SearchWHS() {
    var divisionFilter = $('#Division').val() || null;
    var zoneFilter = $('#Zone').val() || null;
    var stateFilter = $('#State').val() || null;
    var cityFilter = $('#City').val() || null;
    var plazaFilter = $('#Plaza').val() || null;
    var branchClassificationFilter = $('#BranchClassification').val() || null;
    var branchTypeFilter = $('#BranchType').val() || null;
    if (divisionFilter === null && zoneFilter === null && stateFilter === null
        && cityFilter === null && plazaFilter === null && branchClassificationFilter === null
        && branchTypeFilter === null) {
        $('.warehouse-item').show();
        return;
    }
    


    $('.warehouse-item').each(function () {
        var $item = $(this);
        var showItem = false; 

        var Division = $item.data('division') || null;
        var Zone = $item.data('zone') || null;
        var State = $item.data('state') || null;
        var City = $item.data('city') || null;
        var Plaza = $item.data('plaza') || null;
        var BranchClassification = $item.data('branch-classification') || null;
        var BranchType = $item.data('branch-type') || null;

        
        if (Division === parseInt(divisionFilter)) {
            showItem = true;
        }
        if (Zone === parseInt(zoneFilter)) {
            showItem = true;
        }
        if (State === parseInt(stateFilter)) {
            showItem = true;
        }
        if (City === parseInt(cityFilter)) {
            showItem = true;
        }
        if (Plaza === parseInt(plazaFilter)) {
            showItem = true;
        }
        if (BranchClassification === parseInt(branchClassificationFilter)) {
            showItem = true;
        }
        if (BranchType === parseInt(branchTypeFilter)) {
            showItem = true;
        }

   
        if (showItem) {
            $item.show();
            console.log("Item mostrado:", Division, Zone, State, City, Plaza, BranchClassification, BranchType);
        } else {
            $item.hide();
        }
    });
}

function CheckALlChange() {
    let checked = $(this).is(':checked');
    $('.warehouse-checkbox').prop('checked', checked);
}



$('#State').change(
    function () {
        $('#City').html('');

        var model = {
            StateId: $('#State').val()
        };

        if (model.StateId !== null && model.StateId !== '') {
            showLoading(labels.processing);

            var request = $.ajax({
                url: urls.GetCityForState
                        , method: 'POST'
                , data: model
                , cache: false
            });

            request.done(function (data) {
                if (data === 0) {
                    alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                    hideLoading();
                    return;
                }

                $('#City').append($('<option>', { value: '', text: labels.select + '...' }));
                $.each(data, function (i, item) {
                    $('#City').append($('<option>', {
                        value: item.Value
                        , text: item.Text
                    }));
                });
               

                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
            });
        }
    });
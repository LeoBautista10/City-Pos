'use stric';
$(start);
function start() {
    $('#btnSave').click(save);
    $('#Group').change(getSubGroupsBygroup);
    $('#SubgroupId').change(Group3);
    //
    $('#btnSearch').click(SearchItems);
    $('#CheckAll').change(ChekedAll);
    switch (datavalues.Action) {
        case "Create":

            break;
        case "Detail":
            $('#btnSearch').hide();
            $('#btnSave').hide();
            $("#catalogForm :input").prop('disabled', true);
            $('.cardFilters').hide();
            break;
      
        case "Edit":
            $('#Folio').prop('disabled', true);
            $('.ZeroRate').prop('disabled', true);
            $("#dtPriceListItems :input").prop('disabled', true);
            break;

    }

}

function save() {
    showLoading(labels.processing);
    $('#catalogForm :input').prop('disabled', false);
    $("#btnSave").hide();
    $("#catalogForm").submit();

}

function getSubGroupsBygroup() {
    let Group = $('#Group').val();
    $('#SubgroupId').html('');

    if (Group !== null && Group !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetSubGroups
            , method: 'POST'
            , data: { GroupId: Group }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {

                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.anUnexpectedError,
                    timer: 2000,
                });

            }

            $('#SubgroupId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#SubgroupId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });
        });

        request.fail(function (jqXHR, textStatus) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.failConnectServer,
                timer: 2000,
            });
        });
        request.always(function () {
            hideLoading();
        });
    }

}

function Group3() {

    let valGroupThird = $('#Group3Id').val();

    console.log(valGroupThird);

    let group = $('#SubgroupId').val();
    $('#Group3Id').html('');


    if (group === null || group === '' || group === undefined || group.length === 0)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetThirdGroupBySubGroup,
        method: 'POST',
        cache: false,
        data: { SubGroupId: group }
    });

    request.done(function (data) {
        if (data === 0) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
        }

        $('#Group3Id').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Group3Id').append($('<option>', {
                value: item.Value,
                text: item.Text
            }));



        });





        //let subGroupTwo = JSON.parse('@Html.Raw(Json.Encode(subGroupTwo))');

        //let tempSelected = valGroupThird;

        //let result = tempSelected.filter(onlyUnique);



        //if (result != null && result != "" && result !== undefined)
        //    $('#Group3Id').val(result).change();

        hideLoading();

    });

    request.fail(function (jqXHR, textStatus) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
        hideLoading();
    });
}
function onlyUnique(value, index, array) {
    return array.indexOf(value) == index;
}

function SearchItems() {
    let Type = $('#Type').val();
    let Class = $('#Class').val();
    let Brand = $('#Brand').val();
    let ArticleId = $('#ArticleId').val();
    let GroupId = $('#Group').val();
    let SubgroupId = $('#SubgroupId').val();
    let Group3Id = $('#Group3Id').val();
    let Cl1 = $('#Cl1').val();
    let Cl2 = $('#Cl2').val();
    let Cl3 = $('#Cl3').val();
    let Cl4 = $('#Cl4').val();
    let Cl5 = $('#Cl5').val();


    showLoading(labels.processing);


    var request = $.ajax({
        url: urls.GetItems
        , method: 'POST'
        , data: {
            Type,
            Class,
            Brand,
            ArticleId,
            GroupId,
            SubgroupId: SubgroupId,

            Cl1,
            Cl2,
            Cl3,
            Cl4,
            Cl5,
            Group3Id
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {

            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });

        }

        let trs = $('#dtOffersItems>tbody>tr');
        let HtmlTrs = '';

        let NextIndex = trs.length;

        //if (NextIndex > 0)
        //    NextIndex += 1;


        let dtTbody = $('#dtOffersItems>tbody');
        $.each(data, function (i, data) {
            let htmlTr = Htmltr(NextIndex + i, data)
            dtTbody.append(htmlTr);
        });



    });

    request.fail(function (jqXHR, textStatus) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });
    request.always(function () {
        hideLoading();
    });
}

function Htmltr(index, data) {
    let html = '<tr>'
    html += '<td valign="middle" align="center">'
    html += '<input  value="' + data.Id + '" type="hidden"  name="Items[' + index + '].ItemId">'
    html += '<input name="Items[' + index + '].Selected" type="checkbox" value="true" class = "form-control selectedItem">'
    html += '</td>'
    html += '<td>'
    html += '<input type="hidden" value="' + data.Name + '"  name="Items[' + index + '].ItemName">'
    html += '<span>' + data.Name + '<span>'
    html += '</td>'

    html += '</tr>'

    return html;
}

function ChekedAll() {

    $('.selectedItem').prop('checked', $('#CheckAll').prop('checked'));
}
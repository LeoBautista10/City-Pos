'use stric';
$(start);
function start() {
    $('#Group').change(getSubGroupsBygroup);
    $('#SubgroupId').change(Group3);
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


'use strict';
$(start);

function start() {

    $('#Cat_GroupId').change(changeGroup);
    changeGroup();
    console.log(ids.groupIds);

}

function changeGroup() {
    $('#IdsGroup2').html('');
    var group = $('#Cat_GroupId').val();
    if (group === null || group === '')
        return;

    //showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetSubgroupByGroup
        , method: 'POST'
        , cache: false
        , data: { GroupId: group }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#IdsGroup2').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#IdsGroup2').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (ids.groupIds !== '0')
            $('#IdsGroup2').val(ids.groupIds).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}



'use strict';
$(start);

function start() {



    $('#btnSave').click(save);

    $('#GroupId').change(changeGroup);
    $('#SubgroupId').change(changeSubGroup);
 

   

    if (dataValues.Action === "Edit") {
        $('#AverageCost').prop("disabled", true);
        if (dataValues.Branch === "True") {
            $('#Code').prop("disabled", true);
        }
    }

    if (dataValues.Action === "Detail") {
        $('.infoReadOnly :input').prop("disabled", true);

        $('#btnSave').remove();
    }

    if (dataValues.Action === "EditM") {
        $('.infoReadOnly :input').prop("disabled", true);
        $('#Name').prop("disabled", false);
        $('#NameUS').prop("disabled", false);
        $('#Description').prop("disabled", false);
        $('#DescriptionUS').prop("disabled", false);

    }

    changeGroup();
    changeSubGroup();

}

function changeGroup() {
    $('#SubgroupId').html('');
    var group = $('#GroupId').val();
    if (group === null || group === '')
        return;

    showLoading(labels.processing);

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

        $('#SubgroupId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#SubgroupId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.subgroup !== '0')
            $('#SubgroupId').val(dataValues.subgroup).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}


function changeSubGroup() {
    $('#ThirdgroupId').html('');
    var group = $('#SubgroupId').val();
    if (group === null || group === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetThirdGroupBySubGroup
        , method: 'POST'
        , cache: false
        , data: { SubGroupId: group }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#ThirdgroupId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#ThirdgroupId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.subgroup !== '0')
            $('#ThirdgroupId').val(dataValues.thirdgroup).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function save() {
    showLoading(labels.processing);
    

    if (dataValues.Action === "EditM") {
        $('.infoReadOnly :input').prop("disabled", false);
    }
  
    $('#btnSave').hide();
    $('#articleForm').submit();
}








function start() {
    $('#GroupId').change(Group2);
    Group2()
}

function Group2() {
    let Group = $('#GroupId').val();
    $('#SubGroupId').html('');

    if (Group !== null && Group !== '' && Group != undefined) {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetSubgroupByGroup,
            method: 'POST',
            data: { GroupId: Group },
            cache: false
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

            $('#SubGroupId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#SubGroupId').append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            let group2 = dataValues.subgroup;

            if (group2 != null && group2 != "" && group2 !== undefined)
                $('#SubGroupId').val(group2).change();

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
}
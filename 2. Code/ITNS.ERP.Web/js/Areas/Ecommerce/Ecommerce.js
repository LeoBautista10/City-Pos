'use strict';


$(start);

function start() {
    //$("#btnSearch").click(search);
    $('#GroupId').change(Group2);
    $('#SubgroupId').change(Group3);
    Group2();
    if (dataValues.Action !=="Index") {
        $('#btnSearch').html(labels.Sync);
    }

    
}





function Group2() {
    let Group = $('#GroupId').val();
    $('#SubgroupId').html('');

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

            $('#SubgroupId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#SubgroupId').append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            let group2 = dataValues.group2;

            if (group2 != null && group2 != "" && group2 !== undefined)
                $('#SubgroupId').val(group2).change();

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
function Group3() {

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



        let group3 = dataValues.group3

        if (group3 != null && group3 != "" && group3 !== undefined)
            $('#Group3Id').val(group3).change();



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

function OpenDelte(Id, NameIndex) {
    $('#ItemId').val(Id);
    // Cambiar el texto del título del modal
    $('#exampleModalLongTitle').text(labels.Deactivate + " " + labels.Item + ": " + NameIndex);

    $('#pvDelete').appendTo('body').modal('show');
}

function CancelItem() {
    var itemId = $('#ItemId').val();
    console.log(itemId);




    if (itemId === null || itemId === undefined) {
        alertModal(labels.error, 'No se ecnotro el ID del Item', 'fa fa-times-circle');
        return;
    }


    showLoading(labels.processing);



    var request = $.ajax({
        url: urls.CancelItem
        , method: 'post'
        , cache: false
        , data: { Id: itemId }
    });


    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }



        Swal.fire({
            icon: "success",
            title: "¡Guardado!",
            text: "El Item se Desactivo.",
            timer: 2000,
            showConfirmButton: false
        }).then(() => {
            $('#pvDelete').modal('hide');
            window.location.href = urls.Index;
        });
        hideLoading();


    });

    request.fail(function (jqxhr, textstatus) {

        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}



'use stric';
$(start);

function start() {
    $('#Equivalent1_1span').hide();
    $('#Edit1_1').click(Edit);


}



function Edit() {
    
    var Id=$("#Id1_1").val();
    var Id_Base1 = $("#UnitOfMeasureIdBase1_1").val();
    var Convert_1 = $("#ConvertaUnitOfMeasureId1_1").val();
    var Equivalent_1 = $("#Equivalent1_1").val();

    if (Equivalent_1 === "" || Equivalent_1 == null) {
        $('#Equivalent1_1span').text(labels.Required);
        $('#Equivalent1_1span').show();
        return;
    }

    if (parseFloat(Equivalent_1) <= 0) {
        $('#Equivalent1_1span').text(labels.GreaterThan);
        $('#Equivalent1_1span').show();
        return;
    }
    showLoading(labels.processing);
    $('#Equivalent1_1span').hide();

    var Active_1 = $("#Active1_1").is(':checked');
    

    if (Equivalent_1 != "") {
        var JsonData =
            {
                "0": {
                    'Id': Id,
                    'UnitOfMeasureIdBase': Id_Base1,
                    'ConvertaUnitOfMeasureId': Convert_1,
                    'Equivalent': Equivalent_1,
                    'Active': Active_1
                }
            }
        
        SaveEdit(JsonData);
    }
    
};

function SaveEdit(json)
{
    var request = $.ajax({
        url: urls.Edit
        , method: 'POST'
        , data: {
            Data: json
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        
        location.reload();
        
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}


function EditShowModal(Id) {
    if (Id != "") {
        showLoading(labels.processing);
        var request = $.ajax({
            url: urls.GetConversionEdit
            , method: 'POST'
            , data: {
                Id:Id
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $("#Id1_1").val(data[0].Id);
            $("#UnitOfMeasureIdBase1_1").val(data[0].UM_Base_UnitOfMeasureId_FK).change();
            $("#ConvertaUnitOfMeasureId1_1").val(data[0].UM_Convert_UnitOfMeasureId_FK).change();
            $("#Equivalent1_1").val(data[0].Equivalent);
            $("#Active1_1").is(':checked', data[0].Active);

            $("#modalUMConversionEdit").appendTo("body").modal("show");
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });


    }

};






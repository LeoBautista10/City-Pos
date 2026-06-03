'use strict';
$(start);

function start() {
    $("#btnSearch").click(search);
    $("#btnToTransfer").click(saveTransfer);
    $("#btnModalRelocate").click(saveRelocate);
    $("#btnToConvert").click(saveConvert);
    $('#modalQuantity').change(modalQuantityChange); 

    document.getElementById("Expiration_1").checked = true;

    if (dataValues.ValueWithExistence == 'True')
        document.getElementById("WithExistence_true").checked = true;
    else
        document.getElementById("WithExistence_false").checked = true;

    if (dataValues.JsonWarehouses != "") 
        $('#Warehouse').val(JSON.parse(dataValues.JsonWarehouses)).change();


    if (dataValues.ValueWithExpiration === '1')
        document.getElementById("Expiration_1").checked = true;
    else
        document.getElementById("Expiration_2").checked = true;

    $('#modalWarehouseToTransfer').change(getRolHavePermission);
    //$('#UbicationX').change(GetRelocateY);
    //$('#UbicationY').change(GetRelocateZ);
    $('#UbicationZ').change(GetVolumeZ);

    //$('#TUbicationX').change(GetTransferY);
    //$('#TUbicationY').change(GetTransferZ);
    $('#TUbicationZ').change(GetTransVolumeZ);

    $('#RelocateUbication').change(RelocateUbication);
    $('#modalQuantity').change(TransferUbication);

    $('#btnSaveChangeExpirationDate').click(saveChangeExpirationDate);
    $('#Expiration_1').change();


    $('#Group').change(Group2);
    $('#SubGroup').change(Group3);
    Group2();


}

$('#Expiration_1,#Expiration_2').change(function (){
    if ($('#Expiration_1').is(':checked')) { 
        $(".DateSee").hide();
    }
    else { 
        $(".DateSee").show();
    }
});


function search() {
    showLoading(labels.processing);
    GetJson();
    $("#btnSearch").hide();
    $("#LotItemsForm").submit();
}

function saveTransfer() {
    var model = {
        LotItem: $('#modalLotItem').val()
        ,Warehouse: $('#modalWarehouseToTransfer').val()
        ,Quantity: $('#modalQuantity').val()
        , NewShelf: $('#modalNewShelf').val()
        , Json_LotItems: $('#Json_Lst_LotItemId').val()
        , UbicationZ: $('#TUbicationZ').val()
        , Comments: $('#modalComments').val()
    };

    if (!validation(model))
        return;

    showLoading(labels.processing);
    $("#btnToTransfer").hide();

    var request = $.ajax({
        url: urls.NewTransfer
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $("#btnToTransfer").show();
            hideLoading();
            return;
        }

        if (data === 2) {
            alertModal(labels.warning, labels.TransferError2, 'fa fa-times-circle');
            $("#btnToTransfer").show();
            hideLoading();
            return;
        }

        if (data === 3) {
            alertModal(labels.warning, labels.TransferError3, 'fa fa-times-circle');
            $("#btnToTransfer").show();
            hideLoading();
            return;
        }

        if (data === 4) {
            alertModal(labels.warning, labels.TransferError4, 'fa fa-times-circle');
            $("#btnToTransfer").show();
            hideLoading();
            return;
        }

        if (data === 5) {
            alertModal(labels.warning, labels.TransferError1, 'fa fa-times-circle');
            $("#btnToTransfer").show();
            hideLoading();
            return;
        }

        if (data === 50) {
            alertModal(labels.warning, labels.ErrorConsolidated, 'fa fa-times-circle');
            $("#btnToTransfer").show();
            hideLoading();
            return;
        }

        $("#LotItemsForm").submit();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        $("#btnToTransfer").show();
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function validation(model) {
    cleanSpan();
    var valid = true;
    var WarehouseId = $('#modalWarehouseId').val();
    var Balance = parseFloat($('#modalBalance').val());
    var Quantity = parseFloat(model.Quantity);

    if (model.Warehouse === null || model.Warehouse === '') {
        valid = false;
        $('#spanWarehouseToTransfer').show();
    }
    else if (model.Warehouse === WarehouseId) {
        valid = false;
        $('#spanEquals').show();
    }

    if (model.Quantity === null || model.Quantity === '') {
        valid = false;
        $('#spanQuantity').show();
    }
    else {
        if (parseFloat(Quantity) <= 0) {
            valid = false;
            $('#spanQuantity').show();
        } else if (Quantity > Balance) {
            valid = false;
            $('#spanGreaterQuantity').show();
        }
    }

    if ((model.NewShelf === null || model.NewShelf === '') && model.UbicationZ === '') {
        valid = false;
        $('#spanNewShelf').show();
    }

    return valid;
}

function cleanSpan() {
    $('#spanWarehouseToTransfer').hide();
    $('#spanEquals').hide();
    $('#spanQuantity').hide();
    $('#spanGreaterQuantity').hide();
    $('#spanNewShelf').hide();
}

function openModalToTransfer(Warehouse, WarehouseId, LotItemId, Article, CurrentQuantity, Json_Lst_LotItemId, Volume) {
    showLoading(labels.processing);  
    $(".UbicationTrue").hide();
    $(".UbicationFalse").hide();
    $("#btnToTransfer").hide();
    var request = $.ajax({
        url: urls.GetStatusWarehouse
        , method: 'POST'
        , cache: false
        , data: { Id: WarehouseId }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');

            hideLoading();
            return;
        }

        if (!data) {
        getWarehouses(WarehouseId);
            hideLoading();
            $('#modalWarehouse').val(Warehouse);
            $('#modalWarehouseId').val(WarehouseId);
            $('#modalLotItem').val(LotItemId);
            $('#modalArticle').val(Article);
            $('#modalBalance').val(CurrentQuantity);
            $('#TmodalVolume').val(Volume);
            $('#modalWarehouseToTransfer').val('').change();
            $('#modalQuantity').val(CurrentQuantity);
            $('#Json_Lst_LotItemId').val(Json_Lst_LotItemId); 

            $("#btnToTransfer").show();
            cleanSpan(); 
            $('#toTransferModal').appendTo("body").modal("show");
        } else {
            hideLoading();
            alertModal(labels.error, labels.WarehouseInventory, 'fa fa-times-circle');
        }

    });

    request.fail(function (jqXHR, textStatus) {
        $("#btnToTransfer").show();
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}
    
function openModalRelocate(Warehouse, LotItemId, Article, CurrentQuantity, Shelf, Volume) {
    dataValues.LotItem = LotItemId;
     
    $('#spanNewShelf').hide();
    $('#modalRelocateWarehouse').val(Warehouse);
    $('#modalRelocateArticle').val(Article);
    $('#modalRelocateBalance').val(CurrentQuantity);
    $('#RelocateUbication').val(CurrentQuantity);
    $('#modalRelocateShelf').val(Shelf);
    $('#modalVolume').val(Volume);
    $('#modalRelocateNewShelf').val('');
    $('#spanRelocateNewShelf').hide();
    $('#RelocateModal').appendTo("body").modal("show");
    $('#VolumeUbication').val(CurrentQuantity*Volume);
    GetRelocate();
}

function openModalConvert(Warehouse,WarehouseId,LotItemId, Article, CurrentQuantity) {
   
    showLoading(labels.processing);
     
    var request = $.ajax({
        url: urls.GetStatusWarehouse
        , method: 'POST'
        , cache: false
        , data: { Id: WarehouseId }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');

            hideLoading();
            return;
        }

    /*if (!data) {*/
        hideLoading();
            $('#modalWarehouseCon').val(Warehouse);
            $('#modalLotItem').val(LotItemId);
            $('#modalArticleCon').val(Article);
            $('#modalBalanceCon').val(CurrentQuantity);
            $('#modalArticleToConvert').val('').change();
            $('#modalQuantityToConvert').val('');
            $('#modalQuantityEquals').val('');
            GetMaterial();
            $('#toConvertModal').appendTo("body").modal("show");

        /*} else {
            hideLoading();
            alertModal(labels.error, labels.WarehouseInventory, 'fa fa-times-circle');
        }*/

    });

    request.fail(function (jqXHR, textStatus) {
        $("#btnToTransfer").show();
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function openModalReserved(LotItem) {
    if (LotItem === '' || LotItem === null)
        return;
    var model = {
        LotItem: LotItem
    };
    $('#TableReserved').empty();
    $('#ReservedModal').appendTo("body").modal("show");

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetReserved
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#TableReserved').html(data);
        $('#dtInventoryReserved').bootstrapTable();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function saveRelocate() {
    var model = {
        LotItem: dataValues.LotItem
        , NewShelf: $('#modalRelocateNewShelf').val()
        , UbicationZ: $('#UbicationZ').val()
        , RelocateUbication: $('#RelocateUbication').val()
    };

    if ((model.NewShelf === '' || model.NewShelf === null) && model.UbicationZ  ==='') {
        $('#spanRelocateNewShelf').show();
        return;
    }

    showLoading(labels.processing);
    $("#btnModalRelocate").hide();

    var request = $.ajax({
        url: urls.SaveRelocate
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $("#btnModalRelocate").show();
            hideLoading();
            return;
        }

        $("#LotItemsForm").submit();
    });

    request.fail(function (jqXHR, textStatus) {
        $("#btnModalRelocate").show();
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function saveConvert() {
    var model = {
          LotItem: $('#modalLotItem').val()
        ,Warehouse: $('#modalWarehouseToTransfer').val()
        ,Quantity: $('#modalQuantityToConvert').val()
        ,EqualsQuantity: $('#modalQuantityEquals').val()
        ,Article: $('#modalArticleToConvert').val()
    };
     
    showLoading(labels.processing);
    $("#btnToConvert").hide();

    var request = $.ajax({
        url: urls.NewConvert
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $("#btnToConvert").show();
            hideLoading();
            return;
        }

        if (data === 2) {
            alertModal(labels.warning, labels.ConvertError2, 'fa fa-times-circle');
            $("#btnToConvert").show();
            hideLoading();
            return;
        }

        if (data === 3) {
            alertModal(labels.warning, labels.ConvertError3, 'fa fa-times-circle');
            $("#btnToConvert").show();
            hideLoading();
            return;
        }

        if (data === 4) {
            alertModal(labels.error, labels.WarehouseInventory, 'fa fa-times-circle');
            $("#btnToConvert").show();
            hideLoading();
            return;
        } 

        if (data === 50) {
            alertModal(labels.error, labels.ErrorConsolidated, 'fa fa-times-circle');
            $("#btnToConvert").show();
            hideLoading();
            return;
        } 

        if (data === 1) {
            $("#LotItemsForm").submit(); 
            hideLoading();
        }
    });

    request.fail(function (jqXHR, textStatus) {
        $("#btnToConvert").show();
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function GetMaterial() {
    var model = {
        LotItem: $('#modalLotItem').val() 
    }; 
  
    var request = $.ajax({
         url: urls.GetMaterialConvert
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data) {
            $('#modalArticleToConvert').find('option').remove().end();
            $('#modalArticleToConvert').append($('<option>').text(labels.select).attr('value', ''));
            $.each(data, function (index, value) {
                $('#modalArticleToConvert').append($('<option>').text(value.Text).attr('value', value.Value));
            });
        }  
    });

    request.fail(function (jqXHR, textStatus) { });
}

function getWarehouses(Id) {

    $('#modalWarehouseToTransfer').html('');
    var request = $.ajax({
        url: urls.GetWarehouses
        , method: 'POST'
        , cache: false
        , data: { Id: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        console.log(data);

        $('#modalWarehouseToTransfer').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#modalWarehouseToTransfer').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });
       

    });

    request.fail(function (jqXHR, textStatus) {
        
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function getRolHavePermission() {

    var WSH_Id = $('#modalWarehouseToTransfer').val();

    if (WSH_Id === null || WSH_Id === undefined || WSH_Id === 0 || WSH_Id==="")
        return;
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetRolHavePermission
        , method: 'POST'
        , cache: false
        , data: { WHS_Id: WSH_Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        hideLoading();
        if (data === false || data === "False" || data === "false") {
            alertModal(labels.error, labels.ErrorPermision, 'fa fa-times-circle');
            $('#modalWarehouseToTransfer').val('').change();
            return;
        }
        GetTransfer()   
    });

    request.fail(function (jqXHR, textStatus) {

        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function GetJson() {
    var o = {};
    $('#divExtrafield').find('input').each(function () {
        if (this.type != "hidden") {
            if (this.type != "checkbox") {
                if (o[this.name]) {
                    if (!o[this.name].push) {
                        o[this.name] = [o[this.name]];
                    }
                    o[this.name].push(this.value || '');
                } else {
                    o[this.name] = this.value || '';
                }
            }
            else {
                if (o[this.name]) {
                    if (!o[this.name].push) {
                        o[this.name] = [o[this.name]];
                    }
                    o[this.name].push(this.checked);
                } else {
                    o[this.name] = this.checked;
                }
            }
        }
    })
    $("#JsonExtraField").val(JSON.stringify(o));
    console.log($("#JsonExtraField").val());
}

function modalQuantityChange() {

    var dataValue = $('#modalQuantity').val();

    if (dataValue == null || dataValue === "" || dataValue === undefined)
        return;

    if ($.isNumeric(dataValue)) {
        if (parseFloat(dataValue) < 0)
            $('#modalQuantity').val(0);    
    } else
        $('#modalQuantity').val(0);
}
 
function GetRelocate() {
    var model = {
        LotItem: dataValues.LotItem 
    };

    showLoading(labels.processing);
    $("#btnToConvert").hide();

    var request = $.ajax({
        url: urls.GetRelocate
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data.Ubication) {
            $(".UbicationTrue").show();
            $(".UbicationFalse").hide(); 
            $('#VolumeAvailable').val('');
            $('#UbicationZ').html('');
            $('#btnModalRelocate').hide();
        }
        else { 
            $('#UbicationZ').html('');
            $(".UbicationTrue").hide();
            $(".UbicationFalse").show();
        }
           
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
  
function GetTransfer() { 

    var model = {
        WSH_Id: $('#modalWarehouseToTransfer').val()
    };

    showLoading(labels.processing);
    $("#btnToConvert").hide();

    var request = $.ajax({
        url: urls.GetTransfer
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        $('#UbicationT').val(data.Ubication);
        if (data.Ubication) {
            $('#TVolumeAvailable').val('');
            $(".UbicationTrue").show();
            $(".UbicationFalse").hide(); 
            $('#btnToTransfer').hide();
            $('#TUbicationZ').html('');
        }
        else { 
            $('#TUbicationZ').html('');
            $(".UbicationTrue").hide();
            $(".UbicationFalse").show();
            $('#btnToTransfer').show();
        }

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {

        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
} 


function GetVolumeZ() {
    var model = {
        Id: $('#UbicationZ').val()
    };

    showLoading(labels.processing); 

    var request = $.ajax({
        url: urls.GetVolumeZ
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data) {
            $('#VolumeAvailable').val(data);
            $('#RelocateUbication').change();

        }
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {

        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}


function GetTransVolumeZ() {
    var model = {
        Id: $('#TUbicationZ').val()
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetVolumeZ
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data) {
            $('#TVolumeAvailable').val(data);
            $('#modalQuantity').change();
        }
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {

        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}


function RelocateUbication() {

    if ($("#UbicationR").val() === 'true') {
        $('#btnModalRelocate').hide();
        $('#VolumeUbication').val($('#RelocateUbication').val() * $('#modalVolume').val());
        if (parseFloat($('#VolumeUbication').val()) != 0) {
            if (parseFloat($('#VolumeAvailable').val()) >= parseFloat($('#VolumeUbication').val())) {
                $('#btnModalRelocate').show();
            }
            else {
                $('#btnModalRelocate').hide();
            }
        }
    }
}

function TransferUbication() {
    if ($("#UbicationT").val() === 'true') {
        $('#btnToTransfer').hide();
        $('#TVolumeUbication').val($('#modalQuantity').val() * $('#TmodalVolume').val());
        if (parseFloat($('#TVolumeUbication').val()) != 0) {
            if (parseFloat($('#TVolumeAvailable').val()) >= parseFloat($('#TVolumeUbication').val())) {
                $('#btnToTransfer').show();
            }
            else {
                $('#btnToTransfer').hide();
            }
        }
    }
}

function OpenModalChangeExpirationDate(LotItem, CurrentExpirationDate) {
    if (LotItem === '' || LotItem === null)
        return;

    $('#LotItemFolioExpirationDate').val(LotItem);
    $('#CurrentExpirationDate').val(CurrentExpirationDate);
    datepicker();

    $('#ModalExpirationDate').appendTo("body").modal("show");


}

function saveChangeExpirationDate() {

    var NewExpirationDate = $('#NewExpirationDate').val();
    if (NewExpirationDate === null || NewExpirationDate === "" || NewExpirationDate === undefined) {
        $('#spanNewExpirationDate').show();
        return;
    } else {
        $('#spanNewExpirationDate').hide();
    }


    var LotItem = $('#LotItemFolioExpirationDate').val();

    //if (LotItem === null || LotItem === "" || LotItem === undefined) {
    //    {
    //        console.warn("xxxx");
    //        return;
    //    }

        showLoading(labels.processing);


        var request = $.ajax({
            url: urls.ChangeExpirationDateLot
            , method: 'POST'
            , cache: false
            , data: { LotItemFolio: LotItem, ExpireDate: NewExpirationDate }
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#ModalExpirationDate').appendTo("body").modal("hide");
            hideLoading();
            search();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });

    }

function Group2() {
    let Group = $('#Group').val();
    $('#SubGroup').html('');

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

            $('#SubGroup').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#SubGroup').append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            let group2 = dataValues.group2;

            if (group2 != null && group2 != "" && group2 !== undefined)
                $('#SubGroup').val(group2).change();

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

    let group = $('#SubGroup').val();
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

function OpenModalChangeAVGWeight(LotItemId, BoxAverangeWeight, UM) {

    let _um = UM.split('|');
    if (_um.length >= 1)
        _um = _um[1];

    Swal.fire({
        title: `${labels.Edit} ${labels.AverageWeight.toLocaleLowerCase()}`,
        html: `<h4>${labels.Current} ${labels.AverageWeight.toLocaleLowerCase()}: ${BoxAverangeWeight.toLocaleLowerCase()} ${_um}</h4>
                        <input id="swal-inputNewAVGWeight" class="swal2-input " type="number" placeholder="${labels.New} ${labels.AverageWeight}" >`,
        allowOutsideClick: false,
        focusConfirm: false,
        confirmButtonText: labels.save,
        showCancelButton: true,
        denyButtonText: labels.Cancel,
        preConfirm: () => {
            let Weight = document.getElementById("swal-inputNewAVGWeight").value;

            if (Weight === "") {

                Swal.showValidationMessage(`${labels.Required} ${labels.New.toLocaleLowerCase()} ${labels.AverageWeight.toLocaleLowerCase()} `);
                    return;
            }
            if (parseFloat(Weight) <= 0) {
                Swal.showValidationMessage(`  ${labels.AverageWeight.toLocaleLowerCase()}  ${labels.GreatherThan.toLocaleLowerCase()}`);
                return;
            }

            return Weight;
        }
    }).then((formValues) => {
        if (formValues.isConfirmed === true) {
            saveChangeAVGWeight(LotItemId, formValues.value);
        }
    });

    $('#swal-inputCurrengAVGWeight').addClass('numeric');
    $('#swal-inputNewAVGWeight').addClass('numeric');
    numeric();
    $('#swal-inputNewAVGWeight').focus();
}

function saveChangeAVGWeight(lotItemId, NewAvgWeight) {
    showLoading(labels.processing);


    var request = $.ajax({
        url: urls.ChangeAVGWeightLot
        , method: 'POST'
        , cache: false
        , data: { LotItemFolio: lotItemId, NewAVGWeight: NewAvgWeight }
    });

    request.done(function (data) {
        if (data === 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 6000,
            });

            return;
        }
        hideLoading();
        search();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 6000,
        });
    });
}
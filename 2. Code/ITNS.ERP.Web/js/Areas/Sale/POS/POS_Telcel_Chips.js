'use stric';



$(start);
function start() {
 

    $('#modalBtnSaveCHIP').click(SaveChips);

    $('#ProspectPhone').change(EmailChnageCHIP);
}




function itemRowHtmlTelcel(Index, ItemLotId, ItemId, ItemName, IsSerial, Existence, Quantity, Price, Subtotal, Series, Gift = false, Images = []) {
    let Number = "";
    let ConfirmNumber = "";
    let html = '';
    if (Gift == true) {
        html += '<tr class="tr_gift">'
    } else {
        html += '<tr>'
    }

    html += '<td>'
    if (IsSerial === true) {
        html += '<input type="hidden" data-whswarehouselotitemid="" name="PosItems[' + Index + '].WHS_WarehouseLotItemId"  value="' + ItemLotId + '" />';
    } else {
        html += '<input type="hidden" data-whswarehouseitemid="" name="PosItems[' + Index + '].WHS_WarehouseItemId"  value="' + ItemLotId + '" />';
    }

    if (Series !== "" && Series !== null && Series !== undefined) {

        let serieArr = []
        if (Series.includes(";") || Series.includes(",")) {
            if (Series.includes(";")) {
                let tempSerieArr = Series.split(";");

                if (tempSerieArr.length > 0)
                    serieArr = tempSerieArr;
            }

            if (Series.includes(",")) {
                let serireArr2 = Series.split(",");
                if (serireArr2.length > 0)
                    serieArr = serieArr.concat(serireArr2);
            }
        } else {
            serieArr.push(Series);
        }

        $.each(serieArr, function (i, _serie) {
            html += '<input type="hidden" class="posItemsSeries" data-series="" name="PosItems[' + Index + '].Series[' + i + ']"  value="' + _serie + '" />';
        });
    }

    if (Images !== [] && Images !== "") {
        $.each(Images, function (i, img) {
            html += '<input type="hidden" class="" data-imgs="" name="PosItems[' + Index + '].Images[' + i + ']"  value="' + img + '" />';
        });
    }

    html += '<input type="hidden" data-gift="" name="PosItems[' + Index + '].Gift"  value="' + Gift + '" />';
    html += '<input type="hidden" data-swap="" name="PosItems[' + Index + '].Swap"  value="false" />';
    html += '<input type="hidden" data-ItemId="" name="PosItems[' + Index + '].ItemId"  value="' + ItemId + '" />';
    html += '<input type="hidden" data-itemserie="" name="PosItems[' + Index + '].ItemSerie"  value="' + IsSerial + '" />';
    html += '<span>' + ItemName + '</span>'
    html += '<input type="hidden" data-ItemDescription="" name="PosItems[' + Index + '].ItemDescription"  value="' + ItemName + '" />';
    html += '</td>'
 
  
   
  
    html += '<td align="center">';
    html += '<input type="number" name="PosItems[' + Index + '].PhoneNumber" value="' +'" class="form-control text-right numeric  Cels" data-phonenumber = "" @required = ""  minlength = "10" maxlength = "10" />'
    html += '<span class="error-messagephonenumber" style="color: red;"></span>'
    html += '</td>';

    html += '<td align="center">';
    html += '<input type="number" name="PosItems[' + Index + '].Price" value="' + ConfirmNumber + '" class="form-control text-right numeric  CelConfirms" @required = "" data-CelConfirms = ""  />'
    html += '<span class="error-messageCelConfirms" style="color: red;"></span>'
    html += '</td>';

    html += '</tr>'

    return html;
}




function SaveChips() {
    console.log("se ghuarda aqui")
    let inputsDta = $('.DataTelcelChip :input');

    let DataValid = validateInputs(inputsDta);
    let PhonesValid = validatePhoneNumber();
    if (DataValid === false || PhonesValid === false)
        return;



    openModalPayment();
   
}


function validatePhoneNumber(e) {

    let valid = true;

    let firstValidPhoneNumber = "";
    //let value = $(this).val();
    {
        //let tr = $(this).parent().parent();
        let trs = $('#dtPOSItemsChips>tbody>tr');


        $.each(trs, function (i, tr) {
            let Phone1 = $(tr).find('input[data-phonenumber]').val();
            let Phone2 = $(tr).find('input[data-CelConfirms]').val();

            if (Phone1 === "" || Phone1 === undefined) {
                let errorMessageSpanPhone1 = $(tr).find('.error-messagephonenumber');
                errorMessageSpanPhone1.text('Campo Requerido');
            } else if (Phone2 === "" || Phone2 === undefined) {
                let errorMessageSpanPhone2 = $(tr).find('.error-messageCelConfirms');
                errorMessageSpanPhone2.text('Campo Requerido');
            } else if (Phone1 !== Phone2) {
                let errorMessageSpan = $(tr).find('.error-messageCelConfirms');
                errorMessageSpan.text('Los teléfonos no coinciden');
            } else {
                firstValidPhoneNumber = Phone1;
                valid = true;
                return false; 
            }
        });
        if (valid) {
            
            $('#ProspectPhone').val(firstValidPhoneNumber);
            EmailChnageCHIP();
            return true;
        } else {
            return false;
        }
    }


}

function digitosValidPhone() {
    {
        let tr = $(this).parent().parent();

        let Phone1 = $(tr).find('input[data-phonenumber]').val();
        let Phone2 = $(tr).find('input[data-CelConfirms]').val();

        console.warn(Phone1);
        console.warn(Phone2);



        if (Phone1.length !==10) {
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: "El numero telefonico contiene 10 digistos solamente.",
                timer: 2000,
            });
            $(tr).find('input[data-phonenumber]').val('');
        }
        

    }
}


function digitosValidConfirm() {
    {
        let tr = $(this).parent().parent();
        
        let Phone1 = $(tr).find('input[data-phonenumber]').val();
        let Phone2 = $(tr).find('input[data-CelConfirms]').val();

        console.warn(Phone1);
        console.warn(Phone2);



        if (Phone2.length !==10) {
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: "El numero telefonico contiene 10 digistos solamente.",
                timer: 2000,
            });
            $(tr).find('input[data-CelConfirms]').val('');
        }


    }
}

function EmailChnageCHIP() {
    let phone = $('#ProspectPhone').val();
    let email = "";//$('#ProspectEmail').val();
    if (phone === '' || phone == null) {
        return;
    }

    searchProspecCHIP("", email, phone);
}

function searchProspecCHIP(RFC, Email, PhoneNumber) {

    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.SearchCustomer
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            RFC,
            Email,
            PhoneNumber
        }
        , cache: false
    });


    request.done(function (data) {

        console.warn(data);
        if (data === 0) {
            hideLoading();
            return;
        }

        if (data) {
            console.log(data)
            $("#ProspectEmail").val(data.Email);
            $("#ProspectName").val(data.Name);
            $('#Cat_ProspectId').val(data.Id);
            hideLoading();
        }


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();

    });
}

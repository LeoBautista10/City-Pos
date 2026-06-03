

function payJoy_SelectSallerOrFindTag() {
    switch (dataValues.TypePOS) {
        case "1"://cty
        default:
            payJoy_FindTag();
            break;
        case "2": //ckt
            let SellerId = $('#SellerId').val();
            if (SellerId === null || SellerId === undefined || SellerId === "") {
                $('#SellerId')
                    .addClass("input-validation-error")
                    .parent()
                    .find("span[data-valmsg-for]")
                    .removeClass("field-validation-valid")
                    .addClass("field-validation-error")
                    .text(labels.Required);
                return; 
            }
            //if (SellerId === null || SellerId === undefined || SellerId === "") {
            //    let html = '    <div class="form-group"><select id="Modal-SellerId" class="comboBox form-control pb-3">';
            //    var allSellerOptions = $('#SellerId').find('option');
            //    allSellerOptions.each(function () {
            //        var value = $(this).val();
            //        var text = $(this).text();
            //        html += `<option value="${value}">${text}</option>`;
            //    });
            //    html += '</select><br /></div><br />'



            //    Swal.fire({
            //        title: "<strong>Seleccione un vendedor</strong>",
            //        html: html,
            //        allowOutsideClick: false,
            //        focusConfirm: false,
            //        confirmButtonText: labels.Save,
            //        showCancelButton: true,
            //        denyButtonText: labels.Cancel,

            //        preConfirm: () => {

            //            let SellerId = document.getElementById("Modal-SellerId").value;


            //            if (SellerId === "") {
            //                Swal.showValidationMessage(`Favor seleccionar al vendedor`);
            //                return;
            //            }
            //            return SellerId;
            //        },


            //    }).then((formValues) => {
            //        if (formValues.isConfirmed === true) {
            //            $('#SellerId').val(formValues.value).change();
            //            payJoy_FindTag()
            //        }

            //    });
            //    comboBox();
            //}
            break;
    }
}



function payJoy_FindTag() {

    let BranchPayJoyPaymentgV2 = $('#BranchPayJoyPaymentgV2').val();

    if (BranchPayJoyPaymentgV2 === 'False' || BranchPayJoyPaymentgV2 === 'false' || BranchPayJoyPaymentgV2 === false)
        return;

    Swal.fire({
        title: "<strong>Datos del credito a pagar</strong>",
        html: `
                <input id="swal-inputTag" max class="swal2-input" maxlength="10" placeholder="Ingresar TAG"  onkeydown="return /[a-zA-Z]/i.test(event.key)" >
                <input id="swal-inputPhone" class="swal2-input" maxlength="10" placeholder="Numero de teléfono">
                <input id="swal-inputImei" class="swal2-input" maxlength="15" placeholder="IMEI">
               `,
        allowOutsideClick: false,
        focusConfirm: false,
        confirmButtonText: labels.Search,
        showCancelButton: true,
        denyButtonText: labels.Cancel,
        preConfirm: () => {

            let Tag = document.getElementById("swal-inputTag").value;
            let Phone = document.getElementById("swal-inputPhone").value;
            let Imei = document.getElementById("swal-inputImei").value;

            if (Tag === "" && Phone === "" && Imei === "") {
                Swal.showValidationMessage(`Favor de ingresar al menos un dato de busqueda`);
                return;
            }
            return [Tag, Phone, Imei];
        }
    }).then((formValues) => {
        if (formValues.isConfirmed === true) {
            showLoading(labels.processing);
            let Tag = formValues.value[0];
            let PhoneNumber = formValues.value[1];
            let Imei = formValues.value[2];

            var request = $.ajax({
                url: urls.Payjoy_FindCustomer
                , method: 'POST'
                , data: {
                    __RequestVerificationToken: getToken(),
                    Tag,
                    PhoneNumber,
                    Imei
                }
                , cache: false
            });


            request.done(function (data) {
                hideLoading();
                if (data === 0) {
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        html: labels.anUnexpectedError,
                        timer: 2000,
                    });

                    return;
                }

                if (data === 1) {
                    hideLoading();
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        html: labels.NoDataFound+" PayJoy",
                        timer: 6000,
                    });
                    return;
                }

                Payjoy_ShowCreditData(data);
                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {

                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.failConnectServer,
                    timer: 2000,
                });
            });




        }
      
    });


    //$('#swal-inputPhone').addClass('integer');
    //$('#swal-inputImei').addClass('integer');
    integer();
    $('#swal-inputTag').focus();
}

function Payjoy_ShowCreditData(PayJoyData) {

    let htmlToShow = `
                        <table>
                            <tbody>
                                <tr>
                                    <td align="left">Cliente:</td>
                                    <td align="left"><b>${PayJoyData.customerName}</b></td>
                                </tr>
                                <tr>
                                    <td align="left">TAG:</td>
                                    <td align="left">${PayJoyData.deviceTag}</td>
                                </tr>
                                <tr>
                                    <td align="left">Telefono:</td>
                                    <td align="left">${PayJoyData.phoneNumber}</td>
                                </tr>
                                <tr>
                                    <td align="left">Pago:</td>
                                    <td align="left">${PayJoyData.minimumPaymentAmount} MXN</td>
                                </tr>
                            </tbody>
                        </table>`;
    Swal.fire({
        icon: "info",
        title: "Datos credito PayJoy",
        html: htmlToShow,
        allowOutsideClick: false,
        showCancelButton: true,
        confirmButtonText: "Pagar",
        cancelButtonText:"Cancelar"
    }).then((result) => {

        if (result.isConfirmed) {
            
            let inputTag = `<input  name="POSMonthlyPaymentVM.Tag" id="POSMonthlyPaymentVM_Tag"  type="hidden" value="${PayJoyData.deviceTag}" />`;
            $('#MonthlyPaymentsData').append(inputTag);
            $('#dtPOSItems>tbody>tr :input.Tag').val(PayJoyData.deviceTag);
            $('#dtPOSItems>tbody>tr :input.Price').val(PayJoyData.minimumPaymentAmount)
                .prop('disabled', true)
                .trigger('change');

            switch (dataValues.TypePOS) {
                case "1"://cty
                default:
                    PayJoy_GetPayReference();
                    break;
                case "2": //ckt
                    let SellerId = $('#SellerId').val();
                    PayJoy_GetPayReference(SellerId);
            }
            
        }
        

    });
}

function PayJoy_GetPayReference(SellerId="") {

    showLoading(labels.processing);
    let totalToPay = getSubtotalRows();
    let Tag = $('#POSMonthlyPaymentVM_Tag').val();
    let WarehouseId = $('#BranchOfficeId').val();
    

    var request = $.ajax({
        url: urls.Payjoy_GetPaymentRefenre
        , method: 'POST'
        , data: {
            __RequestVerificationToken: getToken(),
            WarehouseId,
            Tag,
            Amount: totalToPay,
            UserId: SellerId
        }
        , cache: false
    });


    request.done(function (data) {
      
        if (data === 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "Ocurrio un error al generar la referencia de pago en PayJoy",
                timer: 6000,
            });

            return;
        }


        if (data === 1 || data==2) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "No se cuenta con Credencial PayJoy valida para esta sucursal,favor de validar los datos de la sucursal-financieras",
            });

            return;
        }

        if (data === 3) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "Su usuario no tiene registrado el Identificador PayJoy. Contacte a su Administración",
            });

            return;
        }



        let inputTag = `<input  name="POSMonthlyPaymentVM.Cat_TagPayReferenceId" id="POSMonthlyPaymentVM_Cat_TagPayReferenceId"  type="hidden" value="${data.PayJoy_PaymentReferenceId}" />`;
        $('#MonthlyPaymentsData').append(inputTag);
        
        hideLoading();
        _ToPayModal()
        

    });

    request.fail(function (jqXHR, textStatus) {

        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });
}

let TiempoAireItems = [];

const modalBtnReturnTiempoAire = document.querySelector('#modalBtnReturnTiempoAire');

let CurrentTabRecargas = "", currentOperator="" , currentCategory;

function getDataTiempoAire() {

    showLoading(labels.processing);

    $('#modalTiempoAireBody').html("");

    $('#modalTiempoAireBodyOperadores').show('slow');
    $('#modalTiempoAireBodyCategorias').hide('slow');
    $('#modalTiempoAireBodyItems').hide('slow');

    $('#modalTiempoAireBodyOperadores').html("");
    $('#modalTiempoAireBodyCategorias').html("");
    $('#modalTiempoAireBodyItems').html("");

    let dataId = $('#RetailTypeSaleId').val();

    if (dataId == null || dataId === "" || dataId === undefined)
        return;

    


    
    let request = $.ajax({
        url: urls.GetExternalCatalog + '?Retail_TypeSaleId=' + dataId
        , method: 'POST'
        , cache: true
    });

    request.done(function (data) {

        if (data === 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });

            return;
        }


        $('#modalTiempoAireBody').append(data);
        $('.OperadorCategorias').hide();
   

        $('#modalTiempoAire').appendTo('body').modal('show');
        $('.OperadorCategorias').hide();
        $('.services_items').hide();
        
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



function ItemSelectedPagoServicios(e,Id) {
    let cardSelected = $('#Card_TiempoAire_' + Id);

    $('.SelectedItem').toggleClass("SelectedItem");
    $(cardSelected).toggleClass("SelectedItem");

    $('#radio_TiempoAire_' + Id).prop("checked", true);
   

}

function  SaveRecarga() {

    
  
    var PaqueteSelected = $('input[name=PaqueteSelected]:checked', '#OperadoresRow').val();
    

    if (PaqueteSelected === null || PaqueteSelected === undefined || PaqueteSelected === "") {

        Swal.fire({
            icon: "info",
            title: "Oops...",
            html: labels.YouHaveToSelectAtLeastOneOption,
            timer: 2000,
        });
        return;
    }
    
    let ArrayTiempoAire = (PaqueteSelected.slice(1, PaqueteSelected.length - 1)).split(",");

    let CatagoriaService = ArrayTiempoAire[0]
    let sku = ArrayTiempoAire[2];
    let Precio = ArrayTiempoAire[3];
    let SupplierTAE = ArrayTiempoAire[4];
    let TAE = SupplierTAE.toUpperCase();
    if (sku && Precio) {


        switch (TAE) {
            case 'HIT':
                $('#dtPOSItems > tbody > tr :input.CellPhoneMinutesId').val(sku);


                switch (CatagoriaService.toLowerCase()) {
                    case 'servicios':
                        $('#dtPOSItems > tbody > tr :input.Price').first().val(0)
                            .prop('disabled', false)
                            .prop('readonly', false)
                            .focus();
                        break
                    //case 'pin':
                    //    Swal.fire({
                    //        title: "Correo electrónico donde se enviará PIN",
                    //        input: "email",
                    //        inputLabel: "",
                    //        inputPlaceholder: "ejemplo@cty.mx",
                    //        showCancelButton: true,
                    //        allowOutsideClick: false,
                    //        allowEscapeKey: false,
                    //        inputValidator: (value) => {
                    //            if (!value) {
                    //                return labels.Required + "!!";
                    //            } else {

                    //                if (!validateEmail(value)) {
                    //                    return "Email invalido";
                    //                }
                    //            }
                    //        }
                    //    }).then((formValues) => {
                          

                    //        if (formValues.isConfirmed === true) {
                    //            //formValues.value

                    //            $('#dtPOSItems > tbody > tr :input.Price').first().val(Precio)
                    //                .prop('disabled', true)
                    //                .trigger('change');
                    //            $('#ItsTAE').val(true);
                    //            openModalPayment();
                    //        }
                    //    });
                    //    return
                    //    break;
                    default:
                        $('#dtPOSItems > tbody > tr :input.Price').first().val(Precio)
                            .prop('disabled', true)
                            .trigger('change');
                        $('#ItsTAE').val(true);
                        openModalPayment();
                        break;
                        
                }
           

            case 'MASCELULAR':
                $('#dtPOSItems > tbody > tr :input.Price').val(Precio)
                    .prop('disabled', true)
                    .trigger('change');

                $('#dtPOSItems > tbody > tr :input.CellPhoneMinutesId').val(sku);
                $('#ItsTAE').val(true);
                openModalPayment();
                break;

            case 'ARCADIAL':
                $('#dtPOSItems > tbody > tr :input.External_SKU').val(sku);

                // cuando es pago de un servicio, se debe de capturar la cantidad a pagar
                if (CatagoriaService.toUpperCase() === 'SERVICIOS') {
                    $('#dtPOSItems > tbody > tr :input.Price').first().val(0)
                        .prop('disabled', false)
                        .prop('readonly', false)
                        .focus();
                } else {
                    $('#dtPOSItems > tbody > tr :input.Price').first().val(Precio)
                        .prop('disabled', true)
                        .trigger('change');
                    $('#ItsTAE').val(true);
                    openModalPayment();
                }
                break;

            default:
                break;
        }

    }
        
        
        
        $('#modalTiempoAire').appendTo('body').modal('hide');
        ///savePOS();
       
    }

  


function ConfirmPhoneNumber() {



    let anyPaymentService = $('#AnyPaymentService').val();
    let anyRegex = $('#Regex').val();
  
    let payAservice = (anyPaymentService === true || anyPaymentService === 'true' || anyPaymentService === 'True');
    let htmlInputTitle = '<strong>Numero de telefono a recargar</strong>';
    let htmlInputToShow = `
                        <input id="swal-inputPhone1" max class="swal2-input" maxlength="10" placeholder="Número de teléfono" >
                        <input id="swal-inputPhone2" class="swal2-input" maxlength="10" placeholder="Confirmar teléfono">
                    `;
    let titleSucces = ' "Recarga Exitosa!"';
    let HmtlBodySucces = "La recarga se género satisfactoriamente"
    let  itsPin = false;

    if (payAservice) {
        
        let typeService = "";

        let TAEServiceTypes = $('#dtPOSItems>tbody>tr :input.TAEServiceType');
        if (TAEServiceTypes) {
            let _TAEServiceType = TAEServiceTypes.filter(a => (a.value !== "")).first();
            if (_TAEServiceType) {
                typeService = $(_TAEServiceType).val().toLowerCase();
            }
        }

        switch (typeService) {
            case "pin":
                htmlInputTitle="Datos para la entrega del PIN"
                htmlInputToShow += '<input  id="swal-inputEmail" type="email" class="swal2-input"  placeholder="Email del cliente">'
                titleSucces = 'Operación exitosa!';
                HmtlBodySucces = 'favor de revisar el correo/SMS, para el seguimiento del PIN';
                itsPin = true;
                break;
            default:
                //pago de servicio con referencia
                htmlInputTitle = '<strong>Referencia a pagar</strong>'
                htmlInputToShow = `
                        <input id="swal-inputPhone1" max class="swal2-input" maxlength="120" placeholder="Referencia" >
                        <input id="swal-inputPhone2" class="swal2-input" maxlength="120" placeholder="Confirmar referencia">
                      `;
                titleSucces = 'Pago exitoso!';
                HmtlBodySucces = 'El pago del servicio se género exitosamente ';
                break;

        }
        

       
    }

    Swal.fire({
        title: htmlInputTitle,
        html: htmlInputToShow,
        allowOutsideClick: false,
        focusConfirm: false,
        confirmButtonText: labels.Save,
        showCancelButton: true,
        denyButtonText: labels.Cancel,
        preConfirm: () => {

            
            let phone1 = document.getElementById("swal-inputPhone1").value;
            let phone2 = document.getElementById("swal-inputPhone2").value;
            let email = "";

          

            if (payAservice == true) {

                if (itsPin) {

                    email = document.getElementById("swal-inputEmail").value;

                    if (phone1 === "" || phone2 === "") {

                        Swal.showValidationMessage(`Favor de ingresar el numero de telefono del cliente y la confirmación del mismo`);
                        return;
                    }
                    if (phone1 !== phone2) {
                        Swal.showValidationMessage(`Los numeros de telefono no coinciden`);
                        return;
                    }

                    if (email === "") {
                        Swal.showValidationMessage(`Favor de ingresar el email del cliente`);
                        return;
                    }

                    if (email) {
                        if (!validateEmail(email)) {
                            Swal.showValidationMessage(`Email invalido`);
                        }
                    }
                    

                    if (anyRegex) {
                        let regex = new RegExp(anyRegex);
                        if (!regex.test(phone1) || !regex.test(phone2)) {
                            Swal.showValidationMessage(`los datos no cumplen la estructura esperada`);
                            return;
                        }
                    }
                } else {
                    //pago servicios
                    if (phone1 === "" || phone2 === "") {

                        Swal.showValidationMessage(`Favor de ingresarla reeferencia a pagar  y la confirmación del mismo`);
                        return;
                    }
                    if (phone1 !== phone2) {
                        Swal.showValidationMessage(`Las referencias no coinciden`);
                        return;
                    }

                    if (anyRegex) {
                        let regex = new RegExp(anyRegex);
                        if (!regex.test(phone1) || !regex.test(phone2)) {
                            Swal.showValidationMessage(`La referencia no cumple con el formato requerido`);
                            return;
                        }
                    }
                }
                    

            } else {
                //TAE
                if (phone1 === "" || phone2 === "") {

                    Swal.showValidationMessage(`Favor de ingresar el teléfono y la confirmación del mismo`);
                    return;
                }
                if (phone1.length !== 10 || phone2.length !== 10) {
                    Swal.showValidationMessage(`Los números de teléfono tiene que ser a 10 posiciones`);
                    return;
                }
                if (phone1 !== phone2) {
                    Swal.showValidationMessage(`Los números de teléfono no coinciden`);
                    return;
                }
            }

            


            return [phone1, phone2, email];
        }
    }).then((formValues) => {
        if (formValues.isConfirmed === true) {
            
            let Telefono = formValues.value[0];
            let PosId = $('#Id').val();
            let email = "";
            if (itsPin) {
                email= formValues.value[2];
            }

            showLoading(labels.processing);
            $('#btnSave').hide();
            GenerarRecarga(Telefono, PosId, email).then((response) => {
                hideLoading();

                if (response === 0) {
                    
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        html: labels.anUnexpectedError,
                        timer: 2000,
                    });
                    return;
                }

                if (response.IsSuccess === true) {
                  
                    Swal.fire({
                        icon: "success",
                        title: titleSucces,
                        html: HmtlBodySucces,
                        timer: 5000,
                        allowOutsideClick: false,
                    }).then((result) => {
                        
                        showLoading(labels.processing);
                        window.location.href = urls.ExitPOSWithTicket;

                    });
                } else {

                    let MessageToShow = labels.anUnexpectedError;
                    if (response.result !== "" && response.result !== null && response.result != undefined) {
                        MessageToShow = response.result;

                        
                    }

                    if (response.PosCancelId != "" && response.PosCancelId !== null && response.PosCancelId != undefined) {
                        MessageToShow +=', EL ticket ha sido <b>CANCELADO</b >  de manera automatica, favor de regresar el dinero al cliente!!'
                    }
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        allowOutsideClick: false,
                        html: MessageToShow,
                        timer: 6000,
                    }).then((result) => {
                        $('#btnSave').hide();
                        showLoading(labels.processing);
                        let UrlToRedirection = `${urls.ExitPOSWitOutId}?GenerateTicketId=${response.PosCancelId}`;
                        window.location.href = UrlToRedirection;

                    });
                
                }
          
                

            }).catch((e) => {
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.anUnexpectedError,
                    timer: 2000,
                });
            });
            

        }
        //Swal.fire(JSON.stringify(formValues));
    });

    if (dataValues.AdminUser !== 'True' && dataValues.AdminUser !== 'true') {
        $('#swal-inputPhone1').addClass('integer');
        $('#swal-inputPhone2').addClass('integer');
        integer();
    }
    
    $('#swal-inputPhone1').focus();


}

function GenerarRecarga(telefono, PosId, email) {

    
    return new Promise((resolve, reject) => {

        
        var request = $.ajax({
            url: urls.GenerarRecarga
            , method: 'POST'
            , data: {
                __RequestVerificationToken: getToken(),
                PosId,
                PhoneNumber: telefono,
                timeLocal: (new Date()).toISOString(),
                email
            }
            , cache: false
        });


        request.done(function (data) {
            resolve(data);
        });

        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
           
        });
    });
}

function modalTiempoAireHide () {
    $('#dtPOSItems>tbody').html("");
    subtotalRows();
    enabledDisabledBtnSave();
    $('#RetailTypeSaleId').val("").change();
    CurrentTabRecargas = "";
    $('#modalTiempoAire').appendTo('body').modal('hide');
};

function returnTab() {

    switch (CurrentTabRecargas) {
        case "Categories":
            $('#modalBtnReturnTiempoAire').fadeToggle();
            CurrentTabRecargas = "";
            ShowOperators();
            break;
        case "Items":
            CurrentTabRecargas = "Categories";
            showCategory(currentOperator);
            break;
        case "":
            break;
    }

}

function ShowOperators() {
    $('.col_operadores').fadeToggle();
    $('.OperadorCategorias').hide();
    $('.services_items').hide();
    $('#modalBtnReturnTiempoAire').hide();
  
}

function showCategory(operador) {
    $('.services_items').hide();
    $('.col_operadores').hide();
    $('.OperadorCategorias_' + operador).fadeToggle('slow');
    CurrentTabRecargas = "Categories";
    currentOperator = operador;
    $('#modalBtnReturnTiempoAire').show();
    maganeItemFee();
}


function showServiceItems(operator, category) {
    $('.OperadorCategorias').hide();
    $('.services_items').hide();
    //$('.OperadorCategoriaItems_' + operator + '_' + category).fadeToggle('slow');
    $('.' + CSS.escape('OperadorCategoriaItems_' + operator + '_' + category)).fadeToggle('slow');

    CurrentTabRecargas = "Items";
    currentCategory = category;
    currentOperator = operator;
    $('#modalBtnReturnTiempoAire').show();
}

function maganeItemFee() {
    if (currentOperator.toUpperCase() === "SERVICIOS") {
        ProcessingItemsFee();
    } else{
        RemoveItemsFee()
    }
}

function isStringNumeric(str) {
    if (typeof str != "string") return false // solo verifica strings
    return !isNaN(str) && // usa `!isNaN()` para verificar si es un número
        !isNaN(parseFloat(str)) // verifica que no sea NaN después de convertir a flotante
}
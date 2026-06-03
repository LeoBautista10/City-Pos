'use stric';
$(start);

let placeholderDropDownSearch = "Teclee 3 letras del producto deseado o seleccione";
var ItemsInBranch = [];
let DefaultItemsId = [];
let ItemsFeeId = [];
const boxSuggestions = document.querySelector('.container-suggestions');
const searchContainer = document.querySelector('.search-input-box');
const inputSearch = document.querySelector('#inputSearch');
const FinancialCompanyId = document.querySelector('#FinancialCompany');

let TotalEfectivo = 0;//esto se ocupa solo en cancelaciones
let PercentageDiscountByCoupon = false;
let IsTelcel = true;
var ItsPayment = false;
var ItsWithdrawal = false;

function start() {



    if (dataValues.Loocked === 'true' || dataValues.Loocked === 'True') {
        Swal.fire({
            icon: "error",
            title: "!BLOQUEADO!",
            html: "LA SUCURSAL HA SIDO BLOQUEADA EN VENTA POR NO CUMPLIR CON LOS PREINVENTARIOS!",
            timer: 5000,
            allowOutsideClick: false,
        }).then((result) => {
            showLoading(labels.processing);
            window.location.href = urls.ExitCreate;

        });
    }

    enabledDisabledBtnSave();
    $('#ReasonDiv').hide();

    $('#Cat_GrupoId').change(changeGroup);
    $('#Cat_SubGrupoId').change(changeSubGroup);


    $('.PosItemDeleteRow').click(removeRowTbPoItems);

    $('#btnPosponer').click(SavePosponer);
    $('#modalBtnSavArqueo').click(SaveArqueo);
    $('#modalBtnSavRetiro').click(SaveRetiro);

    $('.Quantity').change(quantityChange);
    $('.Price').change(priceChange);

    $('.cellphone').hide();
    subtotalRows();

   
    $('#BranchOfficeId').change(function () {
        paymethodsByTypeSale();
        getItemsByTypesaleBranch();
        cleanAndSetFocusInSearch();
        if (dataValues.companyRFC === 'RIGR880531N59') {
            GetCKT_Vendedor();
            GetCKT_Prospectador();
        }
        if (dataValues.action == "Create") {
            ValLimitEfect();
        }
        GetUsersByBranch();

    });


    if (dataValues.CanYouChangeBranch === false || dataValues.CanYouChangeBranch === 'False' || dataValues.CanYouChangeBranch === 'false')
        $('#BranchOfficeId').prop('disabled', true);



    $('#inputSearch').keypress(function (e) {
        if (e.key === "Enter") {
            e.preventDefault();
        }
    });

    $('#POSMonthlyPaymentVMPhoneNumber').prop('disabled', true);


    switch (dataValues.action) {
        case "Create":
         

            $('#RetailTypeSaleId').change(getDataTypeSale);
            getDataTypeSale();




            $('#dtPOSItems>tbody>tr.tr_gift').remove();
            $('#dtPOSItems>tbody>tr.tr_insuranse').remove();

            $('.InsuranceShow').hide();
            ValLimitEfect();
            $('#btnSave').html('<i class="fas fa-dollar-sign"></i> ' + labels.Pay);
            //$('#btnSave').click(savePOS);

            // Validación del módulo de crédito para la venta del producto

            var _RetailTypeSaleId = parseInt($("#RetailTypeSaleId option:selected").val());

            if (_RetailTypeSaleId == 5 || _RetailTypeSaleId == 25) {
                console.log("ValidarProducto(dataValues.action)");
                $('#btnSave').on("click", function () {
                    ValidarProducto(dataValues.action);
                });
            } else {
                //$('#btnSave').click(SearchSpecialOffers);
                $('#btnSave').click(savePOS);
            }



            $('#modalFullPayment').on('shown.bs.modal', function () {
                //let modalPaymentAmount = $('.modalPaymentAmount').first();
                //if (modalPaymentAmount.length > 0) {
                //    modalPaymentAmount[0].focus();
                //}

                $('#RecibiDinero').focus();
            })
            $('.modalPaymentAmount').change(modalPaymentAmountChange);
            $('.modalpayCheck').change(modalpayCheckChange);
            $('.voucherFile').change(voucherSelected);

            $('#inputSearch').keyup(inputSearchKeyUp);

            $('#modalBtnSavMonthlyPayment').click(saveMonthlyPayment);
            //paymethodsByTypeSale();
            $('#POSMonthlyPaymentVM_Tag').change(POSMonthlyPaymentVM_TagChange);
            //$('#POSMonthlyPaymentVM_PhoneNumber').change(POSMonthlyPaymentVM_PhoneNumberChange);
            $('#modalBtnSavMonthlyPayment').prop('disabled', true);
            $('#RecibiDinero').change(recibiDineroChange);
            $('#modalBtnReturnTiempoAire').hide();
            $('.lettersOnly').keypress(validateLettersOnly);
            $('#BranchOfficeId').change(BranchOfficeChange);
            BranchOfficeChange();
            break;
        case "AddInvoiceData":

            //$('#btnSave').html('<i class="fas fa-dollar-sign"></i> ' + labels.Pay);
            $('#btnSave').click(save);

            $('#POSForm :input').prop('disabled', true);
            $('#CardPosInvoiceData :input').prop('disabled', false);
            $('#dataPayments :input').prop('disabled', true);
            $('#dataCredit :input').prop('disabled', true);

            $('#CollapseGralData').collapse()

            $('#POSInvoiceDataVM_PhoneNumber').change(InvoiceDataEmailChange);
            break;
        case "AddAuditData":
            $('#btnSave').click(save);
            $('#POSForm :input').prop('disabled', true);
            $('#CarAudit :input').prop('disabled', false);
            $('#CollapseGralData').collapse()

            break;

        case "Detail":

            $('#POSForm :input').prop('disabled', true);

            let IsTag = $('#IsTag').val();
            if (IsTag == 'False') {
                $('.hideTag').hide();

            }
            break;
        case "Cancel":
        case "CT_Cancel_WithSwap":
            $('#btnSave').click(save);
            $('#POSForm :input').prop('disabled', true);
            $('.RequireInvoices').prop('disabled', true);
            $('.RequireInsurance').prop('disabled', true);
            $('.cancelCbx').prop('disabled', false);
            $('.cancelCbx').change(cancelCbxChnage);
            $('#CbxCancelAllItems').change(cancelCheckAll);
            TotalEfectivo = parseFloat(dataValues.TotalEfectivo);
            $('#Comments').prop('disabled', false);
            $('#ReasonCancelationId').prop('disabled', false);
            break;

        case "Swap":
            $('#btnSave').click(SwapValidateNewIme);
            $('#POSForm :input').prop('disabled', true);
            $('.swap :input').prop('disabled', false);

            $('#inputSearch').keyup(inputSearchKeyUp);
            $('#inputSearch').prop('disabled', false);
            $('#Comments').prop('disabled', false);
            $('#ReasonCancelationId').prop('disabled', false);
            let NewTag = $('#POSSwapVM_TAG').val();
            if (NewTag === "" || NewTag === null || NewTag === undefined)
                SwapOpenModalGetIMEI();

            $('#RecibiDinero').change(recibiDineroChange);

            $('#RetailTypeSaleId').change(getDataTypeSale);
            getDataTypeSale();
            break;
        case "Return":
            $('#btnSave').click(save);
            $('#POSForm :input').prop('disabled', true);

            $('.QuantityReturn ').prop('disabled', false);
            //$('.CardReturn :input').prop('disabled', false);
            $('#Comments').prop('disabled', false);
            $('#ReasonCancelationId').prop('disabled', false);


            break;
        case "LayawayAddProspectData":
            $('#btnSave').click(save);
            $('#POSForm :input').prop('disabled', true);
            $('.cardlayaway :input').prop('disabled', false);
            break;

        case "RecargasTiempoAire":
            $('#POSForm :input').prop('disabled', true);
            $('#btnSave').click(ConfirmPhoneNumber);
            ConfirmPhoneNumber();
            break;
        case "ChaneSellerProspect":
            $('#POSForm :input').prop('disabled', true);
            $('#btnSave').click(save);
            // Hacer visibles los elementos si IsTag es False
            let IsTags = $('#IsTag').val();
            if (IsTags == 'False') {
                $('.hideTag').hide();
            }

            // Habilitar específicamente los dropdowns
            $('#ProspectadorId').prop('disabled', false);
            $('#SellerId').prop('disabled', false);
            break;


    }


    $('#Phone').change(EmailChnage);


    if (dataValues.companyRFC === 'RIGR880531N59') {
        GetCKT_Vendedor();
        GetCKT_Prospectador();
        //$('#Modal_SellerId').on('select2:open', () => {
        //    $('.select2-container').css('z-index', 99999999);
        //});

    }
   

    if (ItsPayment == false && ItsWithdrawal === false && (dataValues.IsPrice_Fijo === 'True' || dataValues.IsPrice_Fijo === 'true' || dataValues.IsPrice_Fijo === true)) {
        $('.PosItemsPrice').each(function () {
            $(this).prop('readonly', true);
        });
    }

   
    
}



function savePOS() {

    cleanTelcel();
    let FinancialCompany = $('#FinancialCompany').val();
    let TypeSaleItsAPayment = $('#TypeSaleItsAPayment').val();
    let IsChip = $('#IsChips').val();
    let IsTag = $('#IsTag').val();

    let chipsGift = $('#chipsGift').val();
    let ChipGiftOptional = $('#ChipGiftOptional').val();
 

    let InsuranceValue = document.querySelector('input[name="RequireInsurance"]:checked').value;
    if (chipsGift === true || chipsGift === 'true' || chipsGift === 'True') {
        GetItemsByTypesaleBranchDown()
        $('#pvModalChipsGift')
            .data('params', {
                FinancialCompany,
                TypeSaleItsAPayment,
                IsChip,
                IsTag,
                ChipGiftOptional
            })
            .appendTo('body')
            .modal('show');
    } else {
        openModales(FinancialCompany, TypeSaleItsAPayment, IsChip, IsTag)
    }
    


    if (InsuranceValue === true || InsuranceValue === 'true' || InsuranceValue === 'True') {
        $('.InsuranceShow').show();
    } else {
        $('.InsuranceShow').hide();
    }
}

function openModales(FinancialCompany, TypeSaleItsAPayment, IsChip, IsTag) {
    let NameDataTypeSale = $('#NameDataTypeSale').val();

    switch (FinancialCompany) {
        case "1"://PayJoy
            $('#POSCreditPayJoyVM_TotalAmount').val(getSubtotalRows());
            $('#modalDataCredits').appendTo('body').modal('show');
            break;
        case "2": //CreditoTotal
            $(`input[name="POS_CreditoTotalVM.DownPaymentAmount"]`).val(getSubtotalRows());
            openModalCreditoTotal(NameDataTypeSale);
            break;
        case "3"://AmigoPaguito

            ///veridficamos que sea de tipo chip el tipo de venta

            //GetItemsByTypesaleBranchDown();//se obienem los chips

            if (NameDataTypeSale === 'TELCEL VENTA PREPAGO') {
                $('.numberFolio').hide();
                $('.DownPaymentAmounts').hide();
            } else {
                $('.numberFolio').show();
                $('.DownPaymentAmounts').show();
            }

            if (NameDataTypeSale === 'TELCEL VENTA  POSPAGO') {
                $('#simReq').hide();
                $('.simcardDropdown').prop('required', false);
            } else {
                $('#labelSIM').addClass('requiredform');
                $('#simReq').show();
                $('.simcardDropdown').prop('required', true);
            }
            $('#POS_TelcelVM_TotalAmount').val(getSubtotalRows());



            $('#pvModalIMEI').appendTo('body').modal('show');
            break;
        case "4"://Otros

            $('#POSCreditPayJoyVM_TotalAmount').val(getSubtotalRows());
            $('#modalDataCredits').appendTo('body').modal('show');


            break;

        default:
            if (dataValues.SA_POS_OriginId == "" && (TypeSaleItsAPayment === 'true' || TypeSaleItsAPayment === 'True' || TypeSaleItsAPayment === true)) {
                if (IsTag === false || IsTag === 'false') {
                    if (dataValues.TypePOS == 1 || dataValues.TypePOS == "1") {
                        $('.TagShow').show();
                        $('#tagLabel').text('Contrato');
                        $('.cellphone').show();
                        $('.payjoy').hide();
                        IsTelcel = true;
                    }
                    else {
                        $('.TagShow').show();
                        $('#tagLabel').text('Folio');
                        $('#confirmTagLabel').text('Confirmar folio');
                        $('.cellphone').show();
                        $('.payjoy').hide();
                        IsTelcel = true;
                    }

                } else {


                    $('.CellShow').hide();
                    $('#tagLabel').text('TAG');
                    IsTelcel = false;


                    let TypeSaleCOde = $('#TypeSale_Code').val();
                    if (dataValues.action === "Create" && TypeSaleCOde === "PAGOPAYJOY") {
                        let BranchPayJoyPaymentgV2 = $('#BranchPayJoyPaymentgV2').val();

                        if (BranchPayJoyPaymentgV2 === 'True' || BranchPayJoyPaymentgV2 === 'true' || BranchPayJoyPaymentgV2 === true) {
                            payJoy_FindTag();
                            return;
                        }
                    }





                }


                $('#ModalMonthlyPayment').appendTo('body').modal('show');
                return;
            }

            if (IsChip === true || IsChip === 'true') {

                $('#pvModalChips').appendTo('body').modal('show');
                return;
            }


            openModalPayment();
            break;

    }
}



function save() {

    var BranchOfficeId = $('#BranchOfficeId').val();
    $('#modalBtnSaveFullPayment').prop('disabled', true);

    let valid = true, ShowMsjFinishPayments = false;
    $('#Cat_CustomerId>option').prop('disabled', false);

    var ReasonCancelationId = $('#ReasonCancelationId').val();

    switch (dataValues.action) {
        case "AddInvoiceData":
        case "AddAuditData":
            $('#btnSave').hide();
            showLoading(labels.processing);
            //$('#PaymentsData').append($('#lisGrpPayments'));

            $('#POSForm :input').prop('disabled', false);
            $('#POSForm').submit();
            break;
        case "Cancel":
        case "CT_Cancel_WithSwap":


            if (ReasonCancelationId === "" || ReasonCancelationId === null || ReasonCancelationId === undefined) {

                $('#ReasonCancelationId')
                    .addClass("input-validation-error")
                    .parent()
                    .find("span[data-valmsg-for]")
                    .removeClass("field-validation-valid")
                    .addClass("field-validation-error")
                    .text(labels.Required);
                valid = false;
            }



            let checkedCancel = $('#dtPOSItems>tbody>tr :input.cancelCbx');//.prop('checked');
            let anyChecked = false;
            if (checkedCancel) {
                $.each(checkedCancel, function (index, check) {

                    if ($(check).prop('checked')) {
                        anyChecked = true;
                    }
                });
            }
            if (!anyChecked) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.DirectQuotationError2,
                    timer: 2000,
                });
                valid = false;
            }



            let regalos = $("#dtPOSItems>tbody>tr.tr_gift").length;

            if (regalos > 0) {
                let checks = $('#dtPOSItems>tbody>tr :input.cancelCbx:checkbox:checked');
                if ($('#dtPOSItems>tbody>tr').length != checks.length) {

                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "Cuando hay regalos de por medio, es necesario cancelar la venta completa (incluyendo los regalos)"

                    });

                    valid = false;

                }
            }


            if (valid)
                valid = validateCancelItems();

            break;
        case "Swap":
            let trs_swap = $('#dtPOSItems>tbody>tr.tr_swap');
            let trs_swapNew = $('#dtPOSItems>tbody>tr.tr_swapNew');

            if (trs_swap.length != trs_swapNew.length) {
                valid = false;
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: "Es obligatorio tener equipo a cambiar y equipo de cambio"

                });

            }


            if (ReasonCancelationId === "" || ReasonCancelationId === null || ReasonCancelationId === undefined) {

                $('#ReasonCancelationId')
                    .addClass("input-validation-error")
                    .parent()
                    .find("span[data-valmsg-for]")
                    .removeClass("field-validation-valid")
                    .addClass("field-validation-error")
                    .text(labels.Required);
                valid = false;

            }

            var financial_company = $('#FinancialCompany').val();

            if (financial_company == "1") {
                let NewTag = $('#POSSwapVM_TAG').val();
                if (NewTag === "" || NewTag === null || NewTag === undefined) {

                    $('#POSSwapVM_TAG')
                        .addClass("input-validation-error")
                        .parent()
                        .find("span[data-valmsg-for]")
                        .removeClass("field-validation-valid")
                        .addClass("field-validation-error")
                        .text(labels.Required);
                    valid = false;
                }
            }




            if (valid)
                valid = validateInputs($('#POSForm :input'));



            break;
        case "Return":

            let quantityReturn = $('#dtPOSItems>tbody>tr :input.QuantityReturn');

            let valitTemp = false;
            $.each(quantityReturn, function (i, input) {
                let valueReturn = $(input).val();
                if (valueReturn != null && valueReturn != "" && valueReturn !== undefined) {
                    if (parseFloat(valueReturn) > 0)
                        valitTemp = true;
                }
            })

            if (valitTemp === false) {
                Swal.fire({
                    icon: "error",
                    title: labels.error,
                    text: labels.ReturnError

                });
            }
            else {
                valitTemp = validateInputs($('.CardReturn :input'));
            }
            valid = valitTemp;

            let validaReturn = true;
            if (dataValues.PartialCancellationAllowed === "false" || dataValues.PartialCancellationAllowed === "False") {

                let tbItemsReturns = $('#dtPOSItems>tbody>tr');

                $.each(tbItemsReturns, function (index, value) {
                    let CantidadVenta = $(value).find('input[data-quantity]').val();
                    let CantidadRegrerso = $(value).find('input[data-quantityreturn]').val();

                    CantidadVenta = parseFloat(CantidadVenta);

                    if (CantidadRegrerso === null || CantidadRegrerso === "" || CantidadRegrerso === undefined)
                        CantidadRegrerso = 0;
                    else
                        CantidadRegrerso = parseFloat(CantidadRegrerso);

                    if (CantidadVenta !== CantidadRegrerso) {
                        validaReturn = false;
                    }


                });
            }

            if (validaReturn === false) {
                Swal.fire({
                    icon: "error",
                    title: labels.error,
                    text: "Favor de hacer la devolución completa, no se permiten hacer devoluciones parciales cuando hay mas de un metodo de pago o el metodo de pago es diferente a efectivo"

                });
                valid = false;
            }
            if (ReasonCancelationId === "" || ReasonCancelationId === null || ReasonCancelationId === undefined) {

                $('#ReasonCancelationId')
                    .addClass("input-validation-error")
                    .parent()
                    .find("span[data-valmsg-for]")
                    .removeClass("field-validation-valid")
                    .addClass("field-validation-error")
                    .text(labels.Required);
                valid = false;
            }
            break;
        case "LayawayAddProspectData":
            valid = validateInputs($('.cardlayaway :input'));
            break;
        case "ChaneSellerProspect":

        
            break;
        default:


            let subtotalRows = getSubtotalRows();
            let totalPayments = getTotalPayments();



            let liDatas = $('#lisGrpPayments>li');



            $.each(liDatas, function (index, liData) {

                let modalpay = $(liData).find('input[data-modalpay]').prop('checked');
                if (modalpay === true) {

                    let requirereference = $(liData).find('input[data-requirereference]').val();;
                    let requirevoucher = $(liData).find('input[data-requirevoucher]').val();

                    let requiretpv = $(liData).find('input[data-requiretpv]').val();;
                    let data_requireine = $(liData).find('input[data-requireine]').val();

                    let generatecoupon = $(liData).find('input[data-generatecoupon]').val();
                    let couponid = $(liData).find('input[data-couponid]').val();

                    if (generatecoupon !== true && generatecoupon !== "True" && generatecoupon !== "true") {
                        //    (couponid === "" || couponid === null || couponid === undefined)) {
                        if (requirereference === true || requirereference === "True" || requirereference === 'true') {
                            let modalreference = $(liData).find('input[data-modalreference]').val();

                            if (modalreference === "" || modalreference === null || modalreference === undefined) {
                                $(liData).find('input[data-modalreference]').addClass("input-validation-error");

                                $(liData).find('input[data-modalreference]')
                                    .parent()
                                    .find("span[data-valmsg-for]").removeClass("field-validation-valid")
                                    .addClass("field-validation-error")
                                    .text(labels.Required);

                                valid = false;
                            } else {
                                $(liData).find('input[data-modalreference]').removeClass("input-validation-error");
                                $(liData).find('input[data-modalreference]')
                                    .parent()
                                    .find("span[data-valmsg-for]")
                                    .removeClass("field-validation-error")
                                    .addClass("field-validation-valid")
                                    .text(labels.Required);
                            }
                        }

                        if (requirevoucher === true || requirevoucher === "True" || requirevoucher === 'true') {
                            let voucherfile = $(liData).find('input[data-voucherfile]').val();

                            if (voucherfile === "" || voucherfile === null || voucherfile === undefined) {
                                $(liData).find('input[data-voucherfilename]').addClass("input-validation-error");

                                $(liData).find('input[data-voucherfilename]')
                                    .parent().parent()
                                    .find("span[data-valmsg-for]").removeClass("field-validation-valid")
                                    .addClass("field-validation-error")
                                    .text(labels.Required);

                                valid = false;
                            } else {
                                $(liData).find('input[data-voucherfilename]').removeClass("input-validation-error");

                                $(liData).find('input[data-voucherfilename]')
                                    .parent().parent()
                                    .find("span[data-valmsg-for]").removeClass("field-validation-error")
                                    .addClass("field-validation-valid")
                                    .text(labels.Required);
                            }
                        }


                        if (requiretpv === true || requiretpv === "True" || requiretpv === 'true') {
                            let tpv = $(liData).find('select[data-modaltpv]').val();

                            if (tpv === "" || tpv === null || tpv === undefined) {
                                $(liData).find('select[data-modaltpv]').addClass("input-validation-error");

                                $(liData).find('select[data-modaltpv]')
                                    .parent().parent()
                                    .find("span[data-valmsg-for]").removeClass("field-validation-valid")
                                    .addClass("field-validation-error")
                                    .text(labels.Required);

                                valid = false;
                            } else {
                                $(liData).find('select[data-modaltpv]').removeClass("input-validation-error");

                                $(liData).find('select[data-modaltpv]')
                                    .parent().parent()
                                    .find("span[data-valmsg-for]").removeClass("field-validation-error")
                                    .addClass("field-validation-valid")
                                    .text(labels.Required);
                            }
                        }

                        if (data_requireine === true || data_requireine === "True" || data_requireine === 'true') {
                            let ine = $(liData).find('input[data-modalfolioine]').val();

                            if (ine === "" || ine === null || ine === undefined) {
                                $(liData).find('input[data-modalfolioine]').addClass("input-validation-error");

                                $(liData).find('input[data-modalfolioine]')
                                    .parent().parent()
                                    .find("span[data-valmsg-for]").removeClass("field-validation-valid")
                                    .addClass("field-validation-error")
                                    .text(labels.Required);

                                valid = false;
                            } else {
                                $(liData).find('input[data-modalfolioine]').removeClass("input-validation-error");

                                $(liData).find('input[data-modalfolioine]')
                                    .parent().parent()
                                    .find("span[data-valmsg-for]").removeClass("field-validation-error")
                                    .addClass("field-validation-valid")
                                    .text(labels.Required);
                            }
                        }
                    }


                }


            });

            let TypeSaleItsALayaway = $('#TypeSaleItsALayaway').val();
            //Total A pagar
            if (TypeSaleItsALayaway === 'true' || TypeSaleItsALayaway === 'True' || TypeSaleItsALayaway === true) {
                let PercentPayLayaway = $('#PercentPayLayaway').val();
                subtotalRows *= parseFloat(PercentPayLayaway); //parseFloat(dataValues.PercentPayLayaway);
                subtotalRows /= 100;




                if (subtotalRows.toFixed(2) > totalPayments.toFixed(2)) {
                    valid = false;
                }

            } else {
                if ((subtotalRows.toFixed(2)) !== (totalPayments.toFixed(2)))
                    valid = false;
            }

            if (dataValues.action === "Create") {
                let ItsAPayment = $('#TypeSaleItsAPayment').val();
                if (ItsAPayment === 'true' || ItsAPayment === 'True' || ItsAPayment === true) {
                    let OriginId = $('#SA_POS_OriginId').val();
                    if (OriginId !== null && OriginId !== "" && OriginId !== undefined) {

                        let PendingP = $('#AmountPendingPayment').val();

                        if (PendingP !== "" && PendingP !== null && PendingP !== undefined) {
                            if (parseFloat(PendingP) <= totalPayments) {
                                ShowMsjFinishPayments = true;
                            }
                        }
                    }
                }
            }


            break;

    }
    let ItsTAE = $('#ItsTAE').val();
    ValidateTAE(BranchOfficeId, getTotalPayments(), ItsTAE  ).then(function (result) {
        if (result !== 2 && result !== 4) {
            return; 
        }

        if (valid === true) {
            $('#modalFullPayment').appendTo('body').modal('hide');

            if (ShowMsjFinishPayments == true) {
                Swal.fire({
                    icon: "info",
                    title: "Apartado cubierto al 100%",
                    html: "El apartado se pagado en su totalidad, favor de entregar el producto!",
                    allowOutsideClick: false,
                }).then(() => {
                    $('#btnSave').hide();
                    showLoading(labels.processing);
                    $('#PaymentsData').append($('#lisGrpPayments'));
                    $('#PayJoyData').append($('#DataPayJoyInputs'));
                    $('#TelcelData').append($('#DataTelcelInputs'));
                    $('#DataTelcelChip').append($('#DataTelcelChipsInputs'));
                    $('#MonthlyPaymentsData').append($('#ModalMonthlyPaymentInputs'));

                    $('#POSForm :input').prop('disabled', false);
                    $('#POSForm').submit();
                });
            } else {
                $('#btnSave').hide();
                showLoading(labels.processing);
                $('#PaymentsData').append($('#lisGrpPayments'));
                $('#PayJoyData').append($('#DataPayJoyInputs'));
                $('#TelcelData').append($('#DataTelcelInputs'));
                $('#DataTelcelChip').append($('#DataTelcelChipsInputs'));
                $('#MonthlyPaymentsData').append($('#ModalMonthlyPaymentInputs'));

                $('#POSForm :input').prop('disabled', false);
                $('#POSForm').submit();
            }
        } else {
            $('#modalBtnSaveFullPayment').prop('disabled', false);
        }
    });

    // else {
    //    $('#modalFullPayment').appendTo('body').modal('show');
    //}

}

function closeModalPayment() {

    $('#dtPOSItems>tbody>tr.tr_gift').remove();
    $('#dtPOSItems>tbody>tr.tr_insuranse').remove();
    $('#modalDataCredits').appendTo('body').modal('hide');
    $('#modalFullPayment').appendTo('body').modal('hide');

    // Crédito Total
    reset_plazos();

}

function increaseSalesQuantity(LotItemIdOrLotId, IsSerial) {

    let serialAdded = false;
    let ImagesToShow = [];
    let trs = $('#dtPOSItems>tbody>tr');
    if (IsSerial === true) {
        $.each(trs, function (index, tr) {
            let added = $(tr).find('input[data-whswarehouselotitemid]').val();

            if (added !== null && added != undefined && added !== "") {
                if (added === LotItemIdOrLotId) {
                    serialAdded = true;
                    let images = $(tr).find('input[data-imgs]');
                    if (images != "" && images !== undefined && images !== null) {

                        $.each(images, function (img_index, img) {
                            ImagesToShow.push($(img).val());
                        });
                    }

                }
            }

            //let existence = $(parent).find('input[data-existence]').val();
        });



    } else {

        $.each(trs, function (index, tr) {
            let added = $(tr).find('input[data-whswarehouseitemid]').val();

            if (added !== null && added != undefined && added !== "") {
                if (added === LotItemIdOrLotId) {
                    let images = $(tr).find('input[data-imgs]');
                    if (images != "" && images !== undefined && images !== null) {

                        $.each(images, function (img_index, img) {
                            ImagesToShow.push($(img).val());
                        });
                    }

                    let quantity = $(tr).find('input[data-quantity]').val();
                    let newQuantity = parseFloat(quantity) + 1;

                    let existence = $(tr).find('input[data-existence]').val();
                    if (existence !== "" && existence !== null && existence !== undefined) {
                        if (parseFloat(existence) < parseFloat(newQuantity)) {
                            newQuantity = existence;
                            Swal.fire({
                                icon: "error",
                                title: "Oops...",
                                text: labels.QuantityExceedsInventory

                            });
                        }
                    }


                    $(tr).find('input[data-quantity]').val(newQuantity)
                    serialAdded = true;
                }
            }

            //let existence = $(parent).find('input[data-existence]').val();
        });

        if (ImagesToShow.length > 0)
            showImages(ImagesToShow);

        if (serialAdded === true)
            return serialAdded;
        //return;
    }

    if (ImagesToShow.length > 0)
        showImages(ImagesToShow);

    if (serialAdded) {
        hideLoading();
        Swal.fire({
            icon: "warning",
            title: "Oops...",
            html: "Este serial ya se agrego!",
            timer: 1000,
        });
        return serialAdded;
        //return false;
    }
}

function itemRowHtml(Index, ItemLotId, ItemId, ItemName, IsSerial, Existence, Quantity, Price, Subtotal, Series, Gift = false, Images = [], IsInsurance = false, ShowDeletIcon = true, ChangePrice = true) {

    let IsPrice_Fijo = dataValues.IsPrice_Fijo;


    let html = '';
    let className = "";
    if (Gift === true)
        className = "tr_gift";

    if (IsInsurance === true)
        className = "tr_insuranse";

    if (dataValues.action === 'Swap') {
        className = "tr_swapNew"
    }

    html += '<tr class=' + className + '>'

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
    html += '<input type="hidden" class="CellPhoneMinutesId" data-cellphoneminutesid="" name="PosItems[' + Index + '].Cat_CellPhoneMinutesId"  value="" />';
    html += '<input type="hidden" class="Tag" data-tag="" name="PosItems[' + Index + '].Tag"  value="" />';
    html += '<input type="hidden" class="Cat_TagPayReferenceId" data-tagpayreferenceid="" name="PosItems[' + Index + '].Cat_TagPayReferenceId"  value="" />';

    html += '<input type="hidden" class="External_SKU" data-externalsku="" name="PosItems[' + Index + '].External_SKU"  value="" />';
    html += '<input type="hidden" data-insurance="" name="PosItems[' + Index + '].IsInsurance"  value="' + IsInsurance + '" />';
    html += '<input type="hidden" data-gift="" name="PosItems[' + Index + '].Gift"  value="' + Gift + '" />';
    html += '<input type="hidden" data-swap="" name="PosItems[' + Index + '].Swap"  value="false" />';
    html += '<input type="hidden" data-ItemId="" name="PosItems[' + Index + '].ItemId"  value="' + ItemId + '" class="itemid" />';
    html += '<input type="hidden" data-itemserie="" name="PosItems[' + Index + '].ItemSerie"  value="' + IsSerial + '" />';
    html += '<span>' + ItemName + '</span>'
    html += '<input type="hidden" data-ItemDescription="" name="PosItems[' + Index + '].ItemDescription"  value="' + ItemName + '" />';
    html += '</td>'
    html += '<td align="right">'
    html += '<input type="hidden" data-existence name="PosItems[' + Index + '].Avalaible"  value="' + Existence + '" />';
    html += '<span data-existencespan="">' + Existence.toFixed(2) + '</span>'
    html += '</td>'
    html += '<td>'
    if (IsSerial === true || Gift == true) {

        html += '<input type="number" name="PosItems[' + Index + '].Quantity" value="' + Quantity + '" class="form-control text-right integer Quantity" readonly="True" data-quantity = "" />'
    } else {
        html += '<input type="number" name="PosItems[' + Index + '].Quantity" value="' + Quantity + '" class="form-control text-right integer Quantity" data-quantity = "" />'
    }
    html += '</td>'
    html += '<td>'
    if (Gift === true) {
        html += '<input type="number" name="PosItems[' + Index + '].Price" value="' + Price.toFixed(2) + '" class="form-control text-right numeric Price" readonly="True" data-price = "" />'
    } else {

        if ((IsPrice_Fijo === 'True' || IsPrice_Fijo === 'true' || IsPrice_Fijo === true) && (ItsPayment === false && ItsWithdrawal === false)) {
            html += '<input type="number" name="PosItems[' + Index + '].Price" value="' + Price.toFixed(2) + '" class="form-control text-right numeric Price" readonly="True" data-price = "" />'
        } else {
            html += '<input type="number" name="PosItems[' + Index + '].Price" value="' + Price.toFixed(2) + '" class="form-control text-right numeric Price" data-price = "" />'
        }


    }


    //html += `<input type="number" name="PosItems[${Index}].Price" value="${Price.toFixed(2)}" class="form-control text-right numeric Price" readonly="${(Gift === true || ChangePrice == false) ? true : false}" data-price = "" />`;

    //if (Gift === true) {
    //    html += '<input type="number" name="PosItems[' + Index + '].Price" value="' + Price.toFixed(2) + '" class="form-control text-right numeric Price" readonly="True" data-price = "" />'
    //} else {

    //    html += '<input type="number" name="PosItems[' + Index + '].Price" value="' + Price.toFixed(2) + '" class="form-control text-right numeric Price" data-price = "" />'
    //}

    html += '</td>'
    html += '<td align="right">'
    html += '<input type="hidden" data-subtotal name="PosItems[' + Index + '].Subtotal" class="" value="' + Subtotal.toFixed(2) + '" />';
    html += '<span data-subtotalSpan="">' + Subtotal + '</span>'
    html += '</td>'
    html += '<td align="center">';
    if (ShowDeletIcon) {
        if (Gift === false) {
            html += '<button type="button" class="btn btn-outline-danger btn-xs PosItemDeleteRow"><i class="far fa-trash-alt"></i></button>';
        }
    }

    html += '</td>';

    html += '</tr>'

    return html;
}

function getDataTypeSale(e) {
    ItsPayment = false;
    ItsWithdrawal = false;
    ItemsInBranch = [];
    //if ($('.search-input-box').attr('class')) 
    searchContainer.classList.remove('active');
    //if (boxSuggestions !== undefined && boxSuggestions !== null)
    boxSuggestions.innerHTML = "";
    //if (inputSearch !== undefined && inputSearch !== null) 
    inputSearch.value = "";



    let dataId = $('#RetailTypeSaleId').val();

    if (dataId == null || dataId === "" || dataId === undefined)
        return;

    showLoading(labels.processing);

    let request = $.ajax({
        url: urls.GetDataTypeSale
        , method: 'POST'
        , data: {
            //__RequestVerificationToken: _token,
            RetailTypeSaleId: dataId
        }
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
        if (dataValues.action === "Create") {
            $('#Cat_CustomerId').val(data.Cat_CustomerId).change();
            if (data.SpecificCustomer === true)
                $('#Cat_CustomerId').prop('disabled', true);
            else
                $('#Cat_CustomerId').prop('disabled', false);


        }


        $('#FinancialCompany').val(data.FinancialCompanyData);
        $('#TypeSaleItsAPayment').val(data.ItsAPayment);
        $('#TypeSaleItsALayaway').val(data.ItsALayaway);
        $('#MaximumAmountPerPayment').val(data.MaximumAmountPerTransaction);
        $('#IsChips').val(data.IsChips);
        $('#IsTag').val(data.IsTag);
        $('#Insurance').val(data.insurance);
        $('#Cat_ArticleId_Insurance').val(data.Cat_ArticleId_Insurance);
        $('#ArticleName_Insurance').val(data.ArticleNameInsurance);
        $('#NameDataTypeSale').val(data.NameDataTypeSale);
        $('#IsItSellingTelephoneRecharges').val(data.IsItSellingTelephoneRecharges);
        $('#TypeSale_Code').val(data.Code);
        $('#chipsGift').val(data.chipsGift);
        $('#ChipGiftOptional').val(data.ChipGiftOptional);
        if (data.Withdrawal == true || data.Withdrawal === "true" || data.Withdrawal === 'True') {
            ItsWithdrawal = true;
            $('#Withdrawal').val(true);
            $('#ReasonDiv').show();
            GetUsersByBranch();
            $('.SellerIdDiv').hide();
            //$('#ProspectadorId').hide();
            $('.ProspectadorId').html("Beneficiario");
        } else {
            $('#Withdrawal').val(false);
            $('.SellerIdDiv').show();
            $('.ProspectadorId').html("Prospectador");
            $('#ReasonDiv').hide();
        }
        if (data.ItsALayaway == true || data.ItsALayaway === "true" || data.ItsALayaway === 'True' ||
            data.ItsAPayment == true || data.ItsAPayment === "true" || data.ItsAPayment === 'True'
        ) {
            ItsPayment = true;
            $('.RequireInvoice').prop('disabled', true);
        } else {
            $('.RequireInvoice').prop('disabled', false);
        }

        if (data.Invoice === false || data.Invoice === 'False') {
            $('.Invoice').hide();
        } else {
            $('.Invoice').show();
        }
        if (data.Insurance === false || data.Insurance === 'False' || data.Insurance === 'false') {
            $('.Insurance').hide();
        } else {
            $('.Insurance').show();
        }

        hideLoading();

        if (data.IsItSellingTelephoneRecharges == true) {
            getDataTiempoAire();
        }

        DefaultItemsId = data.DefaultItems;


        hideLoading();
        if (data.TransaccionFee === true || data.TransaccionFee === 'true' || data.TransaccionFee === 'True') {
            ItemsFeeId = [{ 'ItemFeeId': data.ItemFeeId, 'AmountTransaccionFee': data.AmountTransaccionFee }];
        }




        if (dataValues.action === "Create" && data.ItsAPayment === true && dataValues.SA_POS_OriginId === "" && data.IsTag === true && data.Code === "PAGOPAYJOY") {
            //payJoy_FindTag();
           payJoy_SelectSallerOrFindTag();
        }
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

    request.always(function (jqXHR, textStatus) {
        if (dataValues.action === "Create" || dataValues.action === 'Swap' || dataValues.action === 'Return') {
            paymethodsByTypeSale();
            getItemsByTypesaleBranch();
            cleanAndSetFocusInSearch();
        }





    });

}

function removeRowTbPoItems(e) {

    e.preventDefault();

    var parent = $(this).parent().parent();
    var indexx = parent.index();
    removeRowByIndex(indexx);
    parent.remove();
    recalculeIndexdtPOSItems();


}

function recalculeIndexdtPOSItems() {
    var index = 0;
    var tbody = $("#dtPOSItems>tbody>tr");


    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.attr('data-index', index);

        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]+/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]+/g, index);

            }

            input.attr('id', id).attr('name', name);
        });



        index++;
    });

    subtotalRows();
    enabledDisabledBtnSave();
}
function removeRowByIndex(indexToRemove) {

    var telcelRow = $('#dtPOSItemsChips > tbody > tr').eq(indexToRemove);


    if (telcelRow.length > 0) {

        telcelRow.remove();

    }
}

function quantityChange(e) {
    let value = $(this).val();
    if (value === "" || value === null || value === undefined) {
        $(this).val(1);
    } else {

        if (parseFloat(value) <= 0)
            $(this).val(1);
        else {
            var parent = $(this).parent().parent();


            let existence = $(parent).find('input[data-existence]').val();

            if (existence !== "" && existence !== null && existence !== undefined) {
                if (parseFloat(existence) < parseFloat(value)) {
                    $(this).val(existence);
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "Rebasa el stock"

                    });
                }
            }


        }
    }
    subtotalRows();
}

function priceChange(e) {

    let value = $(this).val();
    let DefaultValue = e.currentTarget.defaultValue;

    let MaximumAmountPerTransaction = 0;

    let MaxPayTemp = $('#MaximumAmountPerPayment').val();
    if (MaxPayTemp !== null && MaxPayTemp !== undefined && MaxPayTemp !== "")
        MaximumAmountPerTransaction = parseFloat(MaxPayTemp);

    if (value !== "" && value !== undefined && value !== null) {

        if (parseFloat(value) <= 0) {

            $(this).val(DefaultValue);

            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "El precio no puede ser 0.00"

            });
            return;
        }
        if (MaximumAmountPerTransaction > 0) {

            if (parseFloat(value) > MaximumAmountPerTransaction) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: "El limite de operacion es de " + MaximumAmountPerTransaction.toFixed(2)

                });

                $(this).val('');

                subtotalRows();
                return;
            }


        }




        if (dataValues.AbonoAparatado === "true" || dataValues.AbonoAparatado === "True") {
            let PendingP = $('#AmountPendingPayment').val();

            if (PendingP !== "" && PendingP !== null && PendingP !== undefined) {
                let _PendingP = parseFloat(PendingP);
                if (parseFloat(value) > _PendingP) {

                    $(this).val(_PendingP);

                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "Rebasa el monto pendiente de pago"

                    });
                }
            }
        } else {
            if (DefaultValue !== "" && DefaultValue !== undefined && DefaultValue !== null) {



                if (parseFloat(value) < parseFloat(DefaultValue)) {

                    $(this).val(DefaultValue);

                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "El precio no puede ser menor al precio de lista"

                    });
                }
            }
        }


    }

    subtotalRows();

}

function subtotalRows() {

    let subtTotalGral = getSubtotalRows();
    let subtotalSwap = GetSUbtotalItemsSwap();

    let total = (subtTotalGral - subtotalSwap);

    if (total < 0)
        total = 0;

    $('#SubTotalGral').text("$ " + total.toFixed(2));

    if ($('#dtPOSItems>tbody>tr').length > 0) {
        $('#RetailTypeSaleId').prop('disabled', true);
        $('#BranchOfficeId').prop('disabled', true);
        //$('#SellerId').prop('disabled', true);
        if (ItsWithdrawal === true || ItsWithdrawal === 'True' || ItsWithdrawal === 'true')
            $('#BranchOfficeId').prop('disabled', false);
        
    } else {
        $('#RetailTypeSaleId').prop('disabled', false);
        $('#SellerId').prop('disabled', false);
        if (dataValues.CanYouChangeBranch === false || dataValues.CanYouChangeBranch === 'False' || dataValues.CanYouChangeBranch === 'false')
            $('#BranchOfficeId').prop('disabled', true);


    }
}

function getSubtotalRows() {

    var trs = $('#dtPOSItems>tbody>tr');
    let subtTotalGral = 0;

    $.each(trs, function (index, tr) {
        let swap = $(tr).find('input[data-swap]').val();
        if ((swap !== true && swap !== 'true' && swap !== 'True') || swap === undefined) {
            let price = $(tr).find('input[data-price]').val();
            let quantity = $(tr).find('input[data-quantity]').val();
            if (price != "" && price != undefined && price != null && quantity != "" && quantity != undefined && quantity != null) {
                let subtTotal = (parseFloat(price) * parseFloat(quantity));
                $(tr).find('input[data-subtotal]').val(subtTotal);
                $(tr).find('span[data-subtotalspan]').text(subtTotal.toFixed(2));
                subtTotalGral += subtTotal;
            }
        }

    });

    var _ot = CT_Operation();
    if (_ot == 1 && dataValues.action != "Swap") {//Venta Equipo Crédito Total
        var _subtTotalGral = parseFloat($(`input[name="POS_CreditoTotalVM.PagoInicial"]`).val());
        if (!isNaN(_subtTotalGral)) { subtTotalGral = _subtTotalGral; }
        if (SalesWithin_Soriana) {
            _subtTotalGral = parseFloat($("#POS_CreditoTotalVM_PrecioVentaEquipo").val());
            if (!isNaN(_subtTotalGral)) { subtTotalGral = _subtTotalGral; }
        }
    }

    return subtTotalGral;
}

function getSubtotalWithOutInsuranceRows() {
    var trs = $('#dtPOSItems>tbody>tr');
    let subtTotalGral = 0;
    $.each(trs, function (index, tr) {
        let swap = $(tr).find('input[data-swap]').val();
        let insurance = $(tr).find('input[data-insurance]').val();

        if (((swap !== true && swap !== 'true' && swap !== 'True') || swap === undefined) && ((insurance !== true && insurance !== 'true' && insurance !== 'True') || insurance === undefined)) {
            let price = $(tr).find('input[data-price]').val();
            let quantity = $(tr).find('input[data-quantity]').val();
            if (price != "" && price != undefined && price != null && quantity != "" && quantity != undefined && quantity != null) {
                let subtTotal = (parseFloat(price) * parseFloat(quantity));
                $(tr).find('input[data-subtotal]').val(subtTotal);
                $(tr).find('span[data-subtotalspan]').text(subtTotal.toFixed(2));
                subtTotalGral += subtTotal;
            }
        }

    });


    return subtTotalGral;
}

function GetSUbtotalItemsSwap() {
    let OldTotal = 0;

    let NewTotal = getSubtotalRows();
    let trs_swap = $('#dtPOSItems>tbody>tr.tr_swap');

    $.each(trs_swap, function (index, tr) {
        let swap = $(tr).find('input[data-swap]').val();
        if (swap === true || swap === 'true' || swap === 'True') {
            let price = $(tr).find('input[data-price]').val();
            let quantity = $(tr).find('input[data-quantity]').val();
            if (price != "" && price != undefined && price != null && quantity != "" && quantity != undefined && quantity != null) {
                let subtTotal = (parseFloat(price) * parseFloat(quantity));
                //$(tr).find('input[data-subtotal]').val(subtTotal);
                //$(tr).find('span[data-subtotalspan]').text(subtTotal.toFixed(2));
                OldTotal += subtTotal;
            }
        }
    });

    return OldTotal;


}

function enabledDisabledBtnSave() {

    if (labels.action === "Swap") {

    } else {
        var trs = $('#dtPOSItems>tbody>tr').length;
        if (trs > 0)
            $('#btnSave').prop('disabled', false);
        else
            $('#btnSave').prop('disabled', true);
    }
}

function paymethodsByTypeSale() {

    let retailTypeSaleId = $('#RetailTypeSaleId').val();
    let branchOfficeId = $('#BranchOfficeId').val();
    let fromReturnId = $('#FromReturnId').val();
    let customerId = $('#Cat_CustomerId').val();
    let IsSwap = false;

    if (retailTypeSaleId === null || retailTypeSaleId === '' || retailTypeSaleId === undefined ||
        branchOfficeId === null || branchOfficeId === '' || branchOfficeId === undefined ||
        customerId === null || customerId === '' || customerId === undefined
    ) {
        return;
    }

    if (dataValues.action === "Swap") {
        fromReturnId = $('#Id').val();
        IsSwap = true;
    }

    $('#modalFullPaymentBody').html('');

    let _token = getToken();
    var request = $.ajax({
        url: urls.GetPaymentMethodByTypeSale
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            RetailTypeSaleId: retailTypeSaleId,
            BranchId: branchOfficeId,
            CustomerId: customerId,
            ReturnPosId: fromReturnId,
            IsSwap
        }
        , cache: false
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


        $('#modalFullPaymentBody').append(data);
        $('.modalPaymentAmount').change(modalPaymentAmountChange);
        $('.modalpayCheck').change(modalpayCheckChange);
        $('.voucherFile').change(voucherSelected);
        $('.ReturnPOSId').change(returnPOSIdChnage);
        $('#RecibiDinero').change(recibiDineroChange);
        $('.validateCoupon').change(CouponChange);
        numeric();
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

function modalpayCheckChange(e) {

    let liData = $(this).parent().parent().parent();


    if ($(this).prop('checked') == true) {
        //liData.find('input').show();
        //liData.find('select').show();

        liData.find('select').prop('disabled', false);

        liData.find('input').prop('disabled', false);
        liData.find('select').prop('disabled', false);


    } else {

        liData.find('input').each(function (index) {
            //let TypeInput = $(this).prop("type");
            //switch (TypeInput) {
            //    case "hidden":
            //        break;
            //    case "text":
            //        $(this).value('');
            //        break;

            //}

            if ($(this).prop("type") !== "hidden" && $(this).prop("type") !== "checkbox") {
                $(this).val('');
            }
        });//.val(null);
        liData.find('input').prop('disabled', true);
        liData.find('select').prop('disabled', true).val('').change();
        $(this).prop('disabled', false);

        //liData.find('input').hide();
        //liData.find('select').hide()
        //$(this).show();
    }

    enableDisableBtnSavePaymentModal();
    modalPaymentAmountChange();
}

function openModalPayment() {

    if (FinancialCompanyId.value === "") {
        SearchSpecialOffers();
        return;
    }

    $('#GenerateCoupon').val(false);

    let _downPaymentAmount = 0;
    let PhoneNumber_Customer = "";
    switch (FinancialCompanyId.value) {
        case "1"://PayJoy
        case "4"://Otros
            _downPaymentAmount = parseFloat($('#POSCreditPayJoyVM_DownPaymentAmount').val());
            PhoneNumber_Customer = $('#POSCreditPayJoyVM_PhoneNumber').val();
            break;
        case "2"://CreditoTotal
            _downPaymentAmount = parseFloat($("#POS_CreditoTotalVM_PagoInicial").val());
            // Obtener número de teléfono
            // Deshabilitar para seguir haciendo pruebas
            PhoneNumber_Customer = $(`input[name="POS_CreditoTotalVM.PhoneNumber"]`).val();

            break;

        case "3"://AmigoPaguito
            if (NameDataTypeSale === 'TELCEL VENTA PREPAGO')
                _downPaymentAmount = parseFloat($('#POS_TelcelVM_TotalAmount').val());
            else
                _downPaymentAmount = parseFloat($('#POS_TelcelVM_DownPaymentAmount').val());
            break;
            PhoneNumber_Customer = $('#POS_TelcelVM_PhoneNumber').val();
        default:

            break;

    }

    

    GetDiscountByFinancial(_downPaymentAmount).then((data) => {

        hideLoading();
        if (data === false || data === 1) {
            LimpiarModalPagos(true).then(() => {
                _ToPayModal();
            });

            return;
        }


        let _inputOptions = [];


        if (FinancialCompanyId.value !== "" && FinancialCompanyId.value !== null) {
            if (data.PercentageDiscount > 0) {
                if (data.DiscountPercentage_Amount == true) {
                    _inputOptions["PercentageDiscount"] = `${labels.Discount} ${data.PercentageDiscount}% `;
                } else {
                    _inputOptions["PercentageDiscount"] = `${labels.Discount} $ ${data.PercentageDiscount} MXN `;
                }
                
            }

            if (data.Coupon > 0) {
                _inputOptions["Coupon"] = `${labels.Coupon} $ ${data.Coupon} `;
            }

            if (data.AnyOfferActive === true) {
                _inputOptions["Offers"] = `Promocion del día`;
            }

            _inputOptions["NA"] = `No Aplica`;

            if (data.PercentageDiscount <= 0 && data.Coupon <= 0 && data.AnyOfferActive === false) {
                LimpiarModalPagos(true).then(() => {
                    _ToPayModal();
                });
                return;
            }



        } else {
            if (data.AnyOfferActive == true) {

                // SWAP de Crédito Total
                if (_IsSwap) {
                    // En SWAP de Crédito Total no se muestran promociones
                    hideLoading();
                    _ToPayModal();
                    return;
                }

                SearchSpecialOffers();
                return;
            } else {
                //No hay ninguna ofewrta activa para este tipo de venta
                //se va directo a pagar
                LimpiarModalPagos(true).then(() => {
                    _ToPayModal();
                });
                return;
            }
        }



        Swal.fire({
            title: "Seleccione una opción",
            allowOutsideClick: false,
            allowEscapeKey: false,
            input: "radio",
            inputOptions: _inputOptions,
            inputValidator: (value) => {
                if (!value) {
                    return "Favor de seleccionar una opción!";
                }
            }
        }).then(function (SelectOption) {



            switch (SelectOption.value) {
                case "Offers":
                    SearchSpecialOffers(null, true);
                    break;
                case "Coupon":
                    $('#GenerateCoupon').val(true);
                    PercentageDiscountByCoupon = false;



                    let liDatas1 = $('#lisGrpPayments>li');
                    $.each(liDatas1, function (index, liData) {
                        let itscounpon = $(liData).find('input[data-itscounpon]').val();
                        if (itscounpon === true || itscounpon === 'True' || itscounpon === 'true') {
                            $(liData).find('input[data-modalpay]').prop('checked', false);//.trigger('change');
                            $(liData).find('input[data-modalpay]').prop('disabled', false);


                            $(liData).find('input[data-modalpaymentamount]').val(0).trigger('change');
                            $(liData).find('input[data-generatecoupon]').val(false);



                        }
                    })
                    _ToPayModal();

                    break;
                case "PercentageDiscount":
                    hideLoading();

                    if ((dataValues.SendCupon_WhatsApp === "True" || dataValues.SendCupon_WhatsApp === 'true') && PhoneNumber_Customer!="") {

                        Swal.fire({
                            //  icon: "question",
                            //title: "Favor de confirmar con el cliente como desea recibir el cupon de descuento",
                            html: "Favor de confirmar con el cliente como desea recibir el cupon de descuento",
                            input: "radio",
                            allowOutsideClick: false,
                            inputOptions: {
                                "WhatsApp": "WhatsApp",
                                "SMS": "SMS"
                            },
                            inputValidator: (value) => {
                                if (!value) {
                                    return "Favor de seleccionar una opción!!";
                                }
                            }

                        }).then((result) => {
                            let channelToSendNontifications= result.value;
                            GenerateCouponByFinmancialSale(_downPaymentAmount, PhoneNumber_Customer, channelToSendNontifications).then((result) => {
                                hideLoading();
                                if (result === 0) {
                                    Swal.fire({
                                        icon: "error",
                                        title: "Oops...",
                                        html: 'Ocurrion un error al tratar de generar el cupon!!',
                                        timer: 2000
                                    }).then(() => { _ToPayModal(); })

                                    return;
                                }

                                if (result === 1) {// ya se ha enviado un cupon..
                                    Swal.fire({
                                        icon: "info",
                                        tittle: `Cupon enviado anteriormente`,
                                        html: "Favor de solicitarle al cliente el codigo enviado con anterioridad...",
                                        timer: 6000
                                    }).then(() => { _ToPayModal(); })
                                    return;
                                }

                                if (result.MessageSent === false) {
                                    SetCodeCoupon(result.Code);
                                    _ToPayModal();
                                } else {
                                    Swal.fire({
                                        icon: "info",
                                        tittle: `Cupon enviado por ${channelToSendNontifications}`,
                                        html: "Se ha enviado un codigo de descuento al cliente, favor de solicitarle...",
                                        timer: 6000
                                    }).then(() => { _ToPayModal(); })
                                    return;
                                }

                            }).catch(function () {
                                hideLoading();
                                _ToPayModal();
                                //Swal.fire({
                                //    icon: "error",
                                //    title: "Oops...",
                                //    html: labels.failConnectServer,
                                //    timer: 2000
                                //}).then(() => { _ToPayModal(); })
                                return;
                            });

                        });



                    } else {
                        PercentageDiscountByCoupon = true;
                        $('#GenerateCoupon').val(false);
                        let liDatas = $('#lisGrpPayments>li');
                        $.each(liDatas, function (index, liData) {
                            let itscounpon = $(liData).find('input[data-itscounpon]').val();
                            if (itscounpon === true || itscounpon === 'True' || itscounpon === 'true') {
                                $(liData).find('input[data-modalpay]').prop('checked', true);//.trigger('change');
                                $(liData).find('input[data-modalpay]').prop('disabled', true);

                                let amountToDiscount = 0;
                                if (data.DiscountPercentage_Amount == true) {
                                    amountToDiscount = ((data.PercentageDiscount / 100) * _downPaymentAmount).toFixed(2);
                                } else {
                                    amountToDiscount = data.PercentageDiscount.toFixed(2);
                                }

                                
                                if (amountToDiscount > 0) {

                                    console.warn($(liData).find('input[data-modalpaymentamount]'));

                                    $(liData).find('input[data-modalpaymentamount]').val(amountToDiscount).trigger('change');

                                    $(liData).find('input[data-modalpaymentamount]').prop('disabled', true);
                                    $(liData).find('input[data-modalreference]').prop('disabled', true);
                                    $(liData).find('input[data-voucherfile]').prop('disabled', true);
                                    $(liData).find('select[data-returnposid]').prop('disabled', true);
                                    $(liData).find('input[data-generatecoupon]').val(true);

                                }

                                //$(liData).find('input[data-modalpay]').prop('checked', false).trigger('change');

                                return true;
                            }
                        });
                        _ToPayModal();

                        }
                   
                    break;

                case "NA":
                default:
                    _ToPayModal();
                    break;


            }
        });





    }).catch((ex) => {


        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: "No se han podido obtener las promociones/descuentos",
            timer: 2000,
        }).then(() => { _ToPayModal() });

    }).finally(() => {


        /*hideLoading();*/
    });





}

function _ToPayModal() {
    LimpiarModalPagos().then((data) => {

        let NameDataTypeSale = $('#NameDataTypeSale').val();
        let totalToPay = getSubtotalRows();

        if (totalToPay <= 0) {
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                text: "No es posible hacer pagos con cantidades menores o iguales a 0"

            });
            return;
        }


        let TypeSaleItsALayaway = $('#TypeSaleItsALayaway').val();
        $('#ModalTotalToPay').text("$ " + totalToPay.toFixed(2));

        if (TypeSaleItsALayaway === 'true' || TypeSaleItsALayaway === 'True' || TypeSaleItsALayaway === true) {

            let PercentPayLayaway = $('#PercentPayLayaway').val();
            if (PercentPayLayaway === null || PercentPayLayaway === "" || PercentPayLayaway === undefined) {

                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: "No fue posible localizar el porcentaje de enganche, favor de contactar a administración"

                });
                return;
            }

            let tempTotalToPay = totalToPay * parseFloat(PercentPayLayaway);
            tempTotalToPay /= 100;

            $('#ModalTotalToPay').text("$ " + totalToPay.toFixed(2));
            $('#textPendingPayment').text(labels.Pending2 + "(" + PercentPayLayaway + " % $" + tempTotalToPay.toFixed(2) + ")")
        }

        enableDisableBtnSavePaymentModal();
        modalPayInputEnabledFirts();

        let remainingPayment = parseFloat(totalToPay.toFixed(2));

        switch (FinancialCompanyId.value) {
            case "1"://PayJoy
            case "4"://Otros

                //let Apagar = getSubtotalWithOutInsuranceRows();
                let downPaymentAmount = parseFloat($('#POSCreditPayJoyVM_DownPaymentAmount').val());
                let inputCredit = $('#lisGrpPayments>li :input[data-modalcreditamount]');
                if (inputCredit.length > 0) {
                    let totalPayments = (getSubtotalRows() - parseFloat(downPaymentAmount));;
                    inputCredit[0].value = totalPayments;

                    let TotalPagos = getTotalPayments();
                    remainingPayment = totalToPay - TotalPagos;//totalPayments;

                    $('#ModalPendingPayment').text("$ " + remainingPayment.toFixed(2));




                }
                break;

            case "2"://CreditoTotal

                if (dataValues.action != "Swap") {
                    if (SalesWithin_Soriana) {
                        var POS_CreditoTotalVM_PrecioVentaEquipo = parseFloat($("#POS_CreditoTotalVM_PrecioVentaEquipo").val());
                        remainingPayment = parseFloat($("#POS_CreditoTotalVM_PagoInicial").val());
                        $("#Lst_PaymentMethods_0__Amount").val($("#POS_CreditoTotalVM_MontoAFinanciar").val());
                        $("#ModalTotalToPay").val(POS_CreditoTotalVM_PrecioVentaEquipo.toFixed(2));
                    }
                    else {
                        remainingPayment = ActualizarPantallaCobro();
                    }
                }

                break;

            case "3"://AmigoPaguito
                let downPaymentAmoun = 0;
                if (NameDataTypeSale === 'TELCEL VENTA PREPAGO') {
                    downPaymentAmoun = parseFloat($('#POS_TelcelVM_TotalAmount').val());
                } else {
                    downPaymentAmoun = parseFloat($('#POS_TelcelVM_DownPaymentAmount').val());
                }

                //let downPaymentAmoun = parseFloat($('#POS_TelcelVM_DownPaymentAmount').val());
                let inputCredi = $('#lisGrpPayments>li :input[data-modalcreditamount]');
                if (inputCredi.length > 0) {
                    //let totalPayments = (getSubtotalRows() - parseFloat(downPaymentAmoun));;
                    //inputCredi[0].value = totalPayments;

                    //remainingPayment = totalToPay - totalPayments;

                    let totalPayments = (getSubtotalRows() - parseFloat(downPaymentAmoun));;
                    inputCredi[0].value = totalPayments;

                    let TotalPagos = getTotalPayments();
                    remainingPayment = totalToPay - TotalPagos;//totalPayments;

                    $('#ModalPendingPayment').text("$ " + remainingPayment.toFixed(2));
                }
                break;
            default:

                break;

        }

        if (dataValues.action === "Swap") {

            let OldTotal = 0;

            let NewTotal = getSubtotalRows();
            let trs_swap = $('#dtPOSItems>tbody>tr.tr_swap');

            $.each(trs_swap, function (index, tr) {
                let swap = $(tr).find('input[data-swap]').val();
                if (swap === true || swap === 'true' || swap === 'True') {
                    let price = $(tr).find('input[data-price]').val();
                    let quantity = $(tr).find('input[data-quantity]').val();
                    if (price != "" && price != undefined && price != null && quantity != "" && quantity != undefined && quantity != null) {
                        let subtTotal = (parseFloat(price) * parseFloat(quantity));
                        //$(tr).find('input[data-subtotal]').val(subtTotal);
                        //$(tr).find('span[data-subtotalspan]').text(subtTotal.toFixed(2));
                        OldTotal += subtTotal;
                    }
                }
            });

            if (NewTotal <= OldTotal) {
                save();
                return;
            } else {
                remainingPayment = NewTotal - OldTotal;
            }
        }
        $('#ModalPendingPayment').text("$ " + remainingPayment.toFixed(2));

        $('#modalFullPayment').appendTo('body').modal('show');

    });
}

function LimpiarModalPagos(allClean = false) {

    let _FinancialCompanyId = $('#FinancialCompany').val();

    return new Promise((resolve, reject) => {



        let liDatas = $('#lisGrpPayments>li');
        $.each(liDatas, function (index, liData) {
            let itscounpon = $(liData).find('input[data-itscounpon]').val();


            if ((itscounpon === true || itscounpon === 'True' || itscounpon === 'true') &&
                _FinancialCompanyId !== "" && _FinancialCompanyId !== null &&
                allClean == false
            ) {
                //no se limpia cuando viene de payjoy el cupon
                //v2 no sew limpina cuando viene de alguina financiera 

            } else {
                let electronicpayment = $(liData).find('input[data-electronicpayment]').val();
                if (index == 1 && (electronicpayment === false || electronicpayment === 'false' || electronicpayment === 'False')) {
                    $('#RecibiDinero').val('').trigger('change');

                } else {
                    let IsThisPaymentMethodCredit = $(liData).find('input[data-isthispaymentmethodcredid]').val();
                    if (IsThisPaymentMethodCredit !== true && IsThisPaymentMethodCredit !== 'True' && IsThisPaymentMethodCredit !== 'true') {
                        $(liData).find('input[data-modalpay]').prop('checked', false).trigger('change');
                    }



                }
            }






        });
        resolve(true);

    });
}

function getTotalToPay() {
    let totalToPay = 0;
    let FinancialCompany = $('#FinancialCompany').val();
    switch (FinancialCompany) {
        case "1"://PayJoy
        case "2"://CreditoTotal
            totalToPay = parseFloat($(`input[name="POS_CreditoTotalVM.PagoInicial"]`).val());
            break;
        //case "3"://AmigoPaguito
        case "4"://Otros
            totalToPay = parseFloat($('#POSCreditPayJoyVM_DownPaymentAmount').val());

            break;
        case "3"://Otros
            totalToPay = parseFloat($('#POS_TelcelVM_DownPaymentAmount').val());

            break;
        default:
            totalToPay = getSubtotalRows();
            break;

    }

    return parseFloat(totalToPay.toFixed(2));
}

function modalPayInputEnabledFirts() {
    let liDatas = $('#lisGrpPayments>li');

    if (liDatas.length > 0) {
        $(liDatas[0]).find('input[data-modalpay]').prop('checked', true);
        ///$(liData).find('input[data-modalpay]').prop('checked', true).trigger('change');
    }


    $.each(liDatas, function (index, liData) {
        let modalpay = $(liData).find('input[data-modalpay]').prop('checked');
        let itscounpon = $(liData).find('input[data-itscounpon]').val();

        if (modalpay === true && itscounpon !== 'true' && PercentageDiscountByCoupon === false) {
            $(liData).find('input[data-modalpaymentamount]').prop('disabled', false);
            $(liData).find('input[data-modalreference]').prop('disabled', false);
            $(liData).find('input[data-voucherfile]').prop('disabled', false);
            $(liData).find('select[data-returnposid]').prop('disabled', false);
        }

    });


}

function getTotalPayments() {
    let liDatas = $('#lisGrpPayments>li');


    let TotalPay = 0;
    $.each(liDatas, function (index, liData) {
        let modalpaymentamount = $(liData).find('input[data-modalpaymentamount]').val();

        if ($(liData).find('input[data-modalpaymentamount]').prop("readonly") === true) {
            $(liData).find('input[data-modalpaymentamount]').prop("readonly", false);
            modalpaymentamount = $(liData).find('input[data-modalpaymentamount]').val();
            $(liData).find('input[data-modalpaymentamount]').prop("readonly", true);
        }

        if (isNaN(modalpaymentamount)) { modalpaymentamount = 0; }

        let modalpay = $(liData).find('input[data-modalpay]').prop('checked');
        let exchangeRate = $(liData).find('input[data-exchangerate]').val();
        let amountMXN = $(liData).find('input[data-modalpaymentamountmxn]');

        if (modalpaymentamount !== undefined && modalpay !== undefined) {

            if (modalpay === true && modalpaymentamount !== "" && modalpaymentamount !== null) {
                let totalMXN = (parseFloat(modalpaymentamount) * parseFloat(exchangeRate));;
                TotalPay += totalMXN;
                if (amountMXN !== null && amountMXN !== "" && amountMXN !== undefined) {
                    amountMXN.val(totalMXN);
                }
            }
        }
    });
    return parseFloat(TotalPay.toFixed(2));
}

function modalPaymentAmountChange(e) {

    let li = $(this).parent().parent().parent().parent();
    let electronicpayment = $(li).find('input[data-electronicpayment]').val();

    if (e !== undefined) {
      
        let maxPerpayment = $(this).data('maxval');
        let val = $(this).val();
        if (maxPerpayment !== "" && maxPerpayment !== null && maxPerpayment !== undefined) {
            if (parseFloat(maxPerpayment) < parseFloat(val)) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: "Este metodo de pago solo permite hacer pagos por $ " + maxPerpayment,
                    timer: 2000,
                });
                $(this).val(0);
            }
        } else {
            if (parseFloat(val) < 0) {
                let RecibiDinero = $(li).find('input#RecibiDinero').val();
                if (RecibiDinero !== undefined && RecibiDinero !== "" && RecibiDinero !== null) {
                    $(li).find('input#RecibiDinero').val(0);
                }
                $(this).val(0);

            }
        }



    }



    let subtotalRows = getSubtotalRows();//getTotalToPay();
    let totalPayments = getTotalPayments();

    if (dataValues.action === "Swap") {

        let OldTotal = 0;


        let trs_swap = $('#dtPOSItems>tbody>tr.tr_swap');

        $.each(trs_swap, function (index, tr) {
            let swap = $(tr).find('input[data-swap]').val();
            if (swap === true || swap === 'true' || swap === 'True') {
                let price = $(tr).find('input[data-price]').val();
                let quantity = $(tr).find('input[data-quantity]').val();
                if (price != "" && price != undefined && price != null && quantity != "" && quantity != undefined && quantity != null) {
                    let subtTotal = (parseFloat(price) * parseFloat(quantity));

                    OldTotal += subtTotal;
                }
            }



        });

        totalPayments += OldTotal;
        ////if (NewTotal <= OldTotal) {
        ////    save();
        ////    return;
        ////} else {
        ////    remainingPayment = NewTotal - OldTotal;
        ////}
    }

    let remainingPayment = subtotalRows - totalPayments;

    if (electronicpayment == true || electronicpayment === "True" || electronicpayment === 'true') {
        electronicpayment = true;
    } else {
        electronicpayment = false;
    }


    ////if (electronicpayment === undefined || (electronicpayment == true || electronicpayment === "True" || electronicpayment === 'true')) {
    ////    if (remainingPayment < 0) {
    ////        $('#Lst_PaymentMethods_Cambio').text("$ "+(remainingPayment * -1).toFixed(2));

    ////        $('#ModalPendingPayment').text("$ " + 0.00);
    ////    } else {
    ////        $('#ModalPendingPayment').text("$ " + remainingPayment.toFixed(2));
    ////    }
    ////    return;

    ////}

    if (remainingPayment < 0 && electronicpayment === true) {
        $(this).val(0);
        Swal.fire({
            icon: "warning",
            title: labels.warning,
            html: labels.ExceedsTheTotalPayable,
            timer: 2000,
        });
    } else {
        if (remainingPayment < 0) {
            //$('#Lst_PaymentMethods_Cambio').text("$ "+(remainingPayment * -1).toFixed(2));
            $('#ModalPendingPayment').text("$ " + 0.00);
        } else {

            $('#ModalPendingPayment').text("$ " + remainingPayment.toFixed(2));
        }


    }
    enableDisableBtnSavePaymentModal();

}

function recibiDineroChange(e) {

   
    let li = $(this).parent().parent().parent().parent();
    $(li).find('input[data-modalpaymentamount]').val(0);
    $(li).find('input[data-modalpaymentamount]').trigger('change');

    let ValMoney = $(this).val();

    if (ValMoney === "" || ValMoney === undefined)
        ValMoney = 0;

    let subtotalRows = getSubtotalRows();//getTotalToPay();
    let totalPayments = getTotalPayments();

    if (dataValues.action === "Swap") {

        let OldTotal = 0;

        let NewTotal = getSubtotalRows();
        let trs_swap = $('#dtPOSItems>tbody>tr.tr_swap');

        $.each(trs_swap, function (index, tr) {
            let swap = $(tr).find('input[data-swap]').val();
            if (swap === true || swap === 'true' || swap === 'True') {
                let price = $(tr).find('input[data-price]').val();
                let quantity = $(tr).find('input[data-quantity]').val();
                if (price != "" && price != undefined && price != null && quantity != "" && quantity != undefined && quantity != null) {
                    let subtTotal = (parseFloat(price) * parseFloat(quantity));
                    //$(tr).find('input[data-subtotal]').val(subtTotal);
                    //$(tr).find('span[data-subtotalspan]').text(subtTotal.toFixed(2));
                    OldTotal += subtTotal;
                }
            }



        });



        subtotalRows = NewTotal - OldTotal;

    }


    let remainingPayment = subtotalRows - totalPayments;


    let efectivoAcobrar = remainingPayment;
    ValMoney = parseFloat(ValMoney);
    if (remainingPayment > 0) {

        let Restante = remainingPayment - ValMoney;

        if (Restante > 0) {
            efectivoAcobrar = ValMoney;
        }

    }



    $(li).find('input[data-modalpaymentamount]').val(efectivoAcobrar.toFixed(2));
    $(li).find('input[data-modalpaymentamount]').trigger('change');

    $('#Lst_PaymentMethods_Cambio').text("$ " + (ValMoney - efectivoAcobrar).toFixed(2));



}

function enableDisableBtnSavePaymentModal() {



    //let subtotalRows = getSubtotalRows();
    let totalToPay = getSubtotalRows();// truncar a 2 digitos
    let totalPayments = getTotalPayments();
    let disabledBtnSavePayments = false;


    let liDatas = $('#lisGrpPayments>li');
    let modalPaymentsOk = true;
    $.each(liDatas, function (index, liData) {
        let modalpay = $(liData).find('input[data-modalpay]').prop('checked');
        if (modalpay === true) {
            let modalpaymentamount = $(liData).find('input[data-modalpaymentamount]').val();

            if (modalpaymentamount === undefined || modalpaymentamount === "" || modalpaymentamount === null) {
                modalPaymentsOk = false;
            }
        }

    });


    let TypeSaleItsALayaway = $('#TypeSaleItsALayaway').val();

    if (TypeSaleItsALayaway === 'true' || TypeSaleItsALayaway === 'True' || TypeSaleItsALayaway === true) {
        let PercentPayLayaway = $('#PercentPayLayaway').val();

        totalToPay *= parseFloat(PercentPayLayaway),//parseFloat(dataValues.PercentPayLayaway);
            totalToPay /= 100;
        totalToPay = totalToPay.toFixed(2);

        disabledBtnSavePayments = !((totalToPay <= totalPayments) && modalPaymentsOk === true);

    } else {
        totalToPay = totalToPay.toFixed(2);

        if (dataValues.action === "Swap") {

            let OldTotal = 0;


            let trs_swap = $('#dtPOSItems>tbody>tr.tr_swap');

            $.each(trs_swap, function (index, tr) {
                let swap = $(tr).find('input[data-swap]').val();
                if (swap === true || swap === 'true' || swap === 'True') {
                    let price = $(tr).find('input[data-price]').val();
                    let quantity = $(tr).find('input[data-quantity]').val();
                    if (price != "" && price != undefined && price != null && quantity != "" && quantity != undefined && quantity != null) {
                        let subtTotal = (parseFloat(price) * parseFloat(quantity));
                        //$(tr).find('input[data-subtotal]').val(subtTotal);
                        //$(tr).find('span[data-subtotalspan]').text(subtTotal.toFixed(2));
                        OldTotal += subtTotal;
                    }
                }



            });

            totalPayments += OldTotal;

        }


        totalPayments = totalPayments.toFixed(2);
        disabledBtnSavePayments = !((parseFloat(totalToPay) === parseFloat(totalPayments)) && modalPaymentsOk === true);

    }

    $('#modalBtnSaveFullPayment').prop('disabled', disabledBtnSavePayments);



}

function voucherSelected(e) {

    showLoading(labels.processing);

    let groupInput = $(this).parent().parent().parent().parent();


    if (!e.target.files) {
        $(groupInput).find('input[data-voucherfilename]').val("");
        hideLoading();
        return;
    }

    if (e.target.files.length === 0) {
        $(groupInput).find('input[data-voucherfilename]').val("");
        hideLoading();
        return;
    }

    var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);

    let extensionValid = ['pdf', 'jpg', 'png', 'jpeg', 'gif'];

    if (!validateImage(fileExtension, extensionValid)) {

        $(groupInput).find('input[data-voucherfilename]').val("");
        $(this).val(null);
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.OnlyFile + ": " + extensionValid.join(','),
            timer: 5000,
        });

    } else {
        $(groupInput).find('input[data-voucherfilename]').val(fileName);
        hideLoading();
    }

}

function InvoiceDataEmailChange() {
    var RFC = $('#POSInvoiceDataVM_CustomerBillToVM_RFC').val();
    var Phone = $('#POSInvoiceDataVM_PhoneNumber').val();
    var Email = "";


    if (Phone === null || Phone === undefined || Phone === "")
        return;

    //if (Email === null || Email === undefined || Email === "")
    //    return;

    searchCustomer(RFC, Email, Phone);
}

function searchCustomer(RFC, Email, Phone) {

    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.SearchCustomer
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            RFC,
            Email,
            PhoneNumber: Phone
        }
        , cache: false
    });


    request.done(function (data) {


        if (data === 0) {
            hideLoading();
            return;
        }

        if (data) {
            $("#POSInvoiceDataVM_Email").val(data.Email);
            $("#POSInvoiceDataVM_ProspectName").val(data.Name);

            //$("#POSInvoiceDataVM_PhoneNumber").val(data.PhoneNumber);
            $("#POSInvoiceDataVM_CustomerBillToVM_LegalName").val(data.LegalName);
            $('#POSInvoiceDataVM_SAT_UseOfCfdiId').val(data.Cat_SAT_UseCFDIId).change();
            $('#POSInvoiceDataVM_SAT_TaxRegimeId').val(data.SAT_TaxRegimeId).change();
            $('#POSInvoiceDataVM_SAT_PaymentMethodId').val(data.SAT_PaymentMethodId).change();
            $("#POSInvoiceDataVM_PostalCode").val(data.PostalCode);
            $('#Cat_ProspectId').val(data.Id);
            hideLoading();
        }


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();

    });
}

function changeCountry() {
    $('#POSInvoiceDataVM_CustomerBillToVM_Cat_StateId').html('');
    $('#POSInvoiceDataVM_CustomerBillToVM_Cat_CityId').html('');

    var country = $('#POSInvoiceDataVM_CustomerBillToVM_Cat_CountryId').val();
    if (country !== null && country !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetStatesForCountry
            , method: 'POST'
            , data: { country: country }
            , cache: false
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

            $('#POSInvoiceDataVM_CustomerBillToVM_Cat_StateId').append($('<option>', { value: '', text: labels.select }));
            $.each(data, function (i, item) {
                $('#POSInvoiceDataVM_CustomerBillToVM_Cat_StateId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (dataValues.InvoiceToStateId != 0 && dataValues.InvoiceToStateId != "null")
                $("#POSInvoiceDataVM_CustomerBillToVM_Cat_StateId").val(dataValues.InvoiceToStateId).change();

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


}

function changeState() {
    $('#POSInvoiceDataVM_CustomerBillToVM_Cat_CityId').html('');

    var country = $('#POSInvoiceDataVM_CustomerBillToVM_Cat_CountryId').val();
    var state = $('#POSInvoiceDataVM_CustomerBillToVM_Cat_StateId').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetCityForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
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
            $('#POSInvoiceDataVM_CustomerBillToVM_Cat_CityId').append($('<option>', { value: '', text: labels.select }));
            $.each(data, function (i, item) {
                $('#POSInvoiceDataVM_CustomerBillToVM_Cat_CityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });


            if (dataValues.InvoiceToCityId != 0 && dataValues.InvoiceToCityId != "null")
                $('#POSInvoiceDataVM_CustomerBillToVM_Cat_CityId').val(dataValues.InvoiceToCityId).change();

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
}

function getItemsByTypesaleBranch() {
    $('#ItemId').html('');



    var retailTypeSaleId = $('#RetailTypeSaleId').val();
    var branchOfficeId = $('#BranchOfficeId').val();



    if (retailTypeSaleId === null || retailTypeSaleId === '' || retailTypeSaleId === undefined ||
        branchOfficeId === null || branchOfficeId === '' || branchOfficeId === undefined
    ) {
        return;
    }


    
    showLoading(labels.processing);


    

    var request = $.ajax({
        url: urls.GetItemsByTypesaleBranch
        , method: 'POST'
        , data: { BranchId: branchOfficeId, RetailTypeSaleId: retailTypeSaleId }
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

        if (data === 1) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "Esta sucursal no cuenta con una lista de precios, favor de contactar a administración",
                //timer: 2000,
            });

            $('#inputSearch').hide('slow');
            return;
        }
        if (data === 2) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "Esta sucursal no cuenta con una lista de precios activa, favor de contactar a administración",
                //timer: 2000,
            });

            $('#inputSearch').hide('slow');
            return;
        }


        $('#inputSearch').show('slow');

        ItemsInBranch = data;
        var tbody = $('#dtPOSItems>tbody>tr');
        //let len = tbody.children().length;

        if (ItsWithdrawal === true && tbody.length > 0) {
            return;
        }

        if (DefaultItemsId !== "" && DefaultItemsId !== [] && (dataValues.AnyItems === "false" || dataValues.AnyItems === "False")) {
            ProcessingItemsDeault();
        }

        if (ItemsFeeId !== "" && ItemsFeeId !== [] && (dataValues.AnyItems === "false" || dataValues.AnyItems === "False")) {
            ProcessingItemsFee();
        }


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

    request.always(function (jqXHR, textStatus) {


        hideLoading();

    });
}


function POSMonthlyPaymentVM_TagChange(e) {
    let tag = $('#POSMonthlyPaymentVM_Tag').val();
    if ((dataValues.TypePOS == 2 || dataValues.TypePOS == "2") && IsTelcel === true) {
        let tag = $('#POSMonthlyPaymentVM_Tag').val()?.trim();
        let phone = $('#POSMonthlyPaymentVM_PhoneNumber').val()?.trim();
        if (!tag || !phone) {
            $('#modalBtnSavMonthlyPayment').prop('disabled', true);
            return;
        }

        if (tag === phone) {
            $('#modalBtnSavMonthlyPayment').prop('disabled', false);
        } else {
            $('#modalBtnSavMonthlyPayment').prop('disabled', true);

            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "El folio y el número telefónico deben ser iguales",
                timer: 2000,
                didClose: () => {
                    $('#POSMonthlyPaymentVM_PhoneNumber').focus();
                }
            });
        }

        return;


    }
       

        showLoading(labels.processing);
        let _token = getToken();
        var request = $.ajax({
            url: urls.ExistTag
            , method: 'POST'
            , data: {
                __RequestVerificationToken: _token,
                tag,
                IsTelcel

            }
            , cache: false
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

            hideLoading();
            if (data == false) {

                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: IsTelcel == true ? "No se ha podido localizar el Contrato introducido" : "No se ha podido localizar el tag introducido",
                    timer: 2000,
                    didClose: () => {
                        $('#POSMonthlyPaymentVM_Tag').val("").focus();
                    }
                }).then(() => {
                    $('#POSMonthlyPaymentVM_Tag').val("").focus();
                });



                $('#modalBtnSavMonthlyPayment').prop('disabled', true);
                $('#POSMonthlyPaymentVMPhoneNumber').prop('disabled', true);


            } else {
                $('#POSMonthlyPaymentVMPhoneNumber').prop('disabled', false);
                $('#modalBtnSavMonthlyPayment').prop('disabled', false);
            }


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

$('#POSMonthlyPaymentVM_Tag, #POSMonthlyPaymentVM_PhoneNumber').on('blur', function () {

    if ((dataValues.TypePOS == 2 || dataValues.TypePOS == "2") && IsTelcel === true) {
        POSMonthlyPaymentVM_TagChange();
    }

});


function addListDenied(model) {



    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.AddDataToDenyList
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            ItemsDeined: model
        }
        , cache: false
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

        if (data == 1) {
            //Swal.fire("Guardado!", "", "success");
            Swal.fire({
                icon: "success",
                title: "Guardado!",
                timer: 2000,
            });
            $('#pvModalAddItemsDenied').modal('hide');

            hideLoading();
        }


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

function saveProductDenied() {

    var articleId = $("#ArticleId").val();

    
    var Name = $("#Name_Denaied").val();
    var Description = $("#Description").val();

    var quantity = $("#Quantity").val();
    var price = $("#Price").val();

    var Marca = $("#BrandId").val();
    var Atributo = $("#ClassificatonId").val();
    var Grupo = $("#Cat_GrupoId").val();
    var Subgrupo = $("#Cat_SubGrupoId").val();
    var Thirdgrupo = $("#Cat_ThirdgrupoId").val();
    var Model = $("#ModelId").val();

    var quantityNumeric = quantity === "" ? 0 : parseFloat(quantity);
    var priceNumeric = price === "" ? 0 : parseFloat(price);
    $("#QuantityError").text("");
    $("#PriceError").text("");
    $("#BrandError").text("");
    $("#ClassificatonError").text("");
    $("#GroupError").text("");
    $("#SubGroupError").text("");
    $("#ThirdGroupError").text("");
    $("#ModelError").text("");


    //if (quantityNumeric == 0) {
    //    $("#QuantityError").text(labels.GreaterThan + " 0");

    //}
    //if (priceNumeric == 0) {
    //    $("#PriceError").text(labels.GreaterThan + " 0");

    //}


    let isValid = true;

    if (articleId === '') {
        if (Name === '' || Name === null) {
            $("#NameError").text(labels.Required);
            isValid = false;
        } else {
            $("#NameError").text('');
        }

        if (Description === '' || Description === null) {
            $("#DescriptionError").text(labels.Required);
            isValid = false;
        } else {
            $("#DescriptionError").text('');
        }

        if (Marca === '' || Marca === null) {
            $("#BrandError").text(labels.Required);
            isValid = false;
        } else {
            $("#BrandError").text('');
        }

        if (Atributo === '' || Atributo === null) {
            $("#ClassificatonError").text(labels.Required);
            isValid = false;
        } else {
            $("#ClassificatonError").text('');
        }

        if (Grupo === '' || Grupo === null) {
            $("#GroupError").text(labels.Required);
            isValid = false;
        } else {
            $("#GroupError").text('');
        }

        if (Subgrupo === '' || Subgrupo === null) {
            $("#SubGroupError").text(labels.Required);
            isValid = false;
        } else {
            $("#SubGroupError").text('');
        }


        if (!isValid) {
            return;
        }
    }






    var model = {
        LotItemIdOrLotId: $("#ArticleId").val(),
        Cat_ProspectId: $("#Cat_ProspectId").val(),
        Quantity: quantityNumeric,
        Observation: $("#Observation").val(),
        Price: priceNumeric,

        Code: $("#Code").val(),
        Name: $("#Name_Denaied").val(),
        Description: $("#Description").val(),
        ProductLine: $("#ProductLine").val(),
        Category: $("#Category").val(),
        Cat_BrandId: $("#BrandId").val(),

        Cat_WarehouseId: $("#BranchOfficeId").val(),

        Atributo_CatC1_Id: $("#ClassificatonId").val(),
        Cat_SubGrupoId: $("#Cat_SubGrupoId").val(),
        Cat_ThirdgrupoId: $("#Cat_ThirdgrupoId").val(),
        Model_CatC4_Id: $("#ModelId").val(),


        NameCustomer: $("#NameCustomer").val(),
        LastName: $("#LastName").val(),

        vm: {
            Name: $("#NameCustomer").val(), //+ " " + $("#LastName").val(),
            PhoneNumber: $("#Phone").val(),
            Email: $("#Email").val(),
            //RFC: $("#RFC").val(),
            BranchId: $("#BranchOfficeId").val()
        }
    };





    addListDenied(model);




}

function SearchArticle(LotItemIdOrLotId, customerId) {

    $("#CustomerId").val(customerId).change();
    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.SearchArticle
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            LotItemIdOrLotId,
        }
        , cache: false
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

        if (data) {
            $("#ArticleId").val(data.ArticleId);

            $("#ItemIds").val(data.ArticleId).change();





            hideLoading();
        }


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

function CleanModal() {
    $('#ArticleId').val(null);
    $('#CustomeId').val(null);
    $('#Code').val(null);
    $('#Name_Denaied').val(null);
    $('#Description').val(null);
    $('#ProductLine').val(null);
    $('#Category').val(null);
    $('#Observation').val(null);
    $('#Quantity').val(null);
    $('#Price').val(null);
    $("#NameCustomer").val(null).prop('readonly', false);
    $("#LastName").val(null).prop('readonly', false);
    $("#Phone").val(null).prop('readonly', false);
    $("#Email").val(null).prop('readonly', false);
    $("#RFC").val(null).prop('readonly', false);
    $("#CustomerId").val(null);
    $("#QuantityError").text("");
    $("#PriceError").text("");
}

function searchCustomerProspect() {


    var RFC = $("#RFC").val();
    var Email = $("#Email").val();




    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.SearchCustomer
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            RFC,
            Email,
            PhoneNumber: ""
        }
        , cache: false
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
        if (data === 1) {
            hideLoading();
            //Swal.fire({
            //    icon: "error",
            //    title: "Oops...",
            //    html: labels.CustomerNotFound,
            //    timer: 2000,
            //});
            $("#NameCustomer").val(null).prop('readonly', false);
            $("#LastName").val(null).prop('readonly', false);
            $("#Phone").val(null).prop('readonly', false);
            $("#Email").val(null).prop('readonly', false);
            $("#RFC").val(null).prop('readonly', false);
            $("#CustomerId").val(null);
            return;
        }
        if (data) {


            $("#NameCustomer").val(data.Name).prop('readonly', true);
            $("#LastName").val(null).prop('readonly', true);
            $("#Phone").val(data.PhoneNumber).prop('readonly', true);
            $("#Email").val(data.Email).prop('readonly', true);
            $("#RFC").val(data.RFC).prop('readonly', true);

            $("#CustomeId").val(data.Id);
            hideLoading();
        }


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


/////Busqueda de items
function inputSearchKeyUp(e) {

    e.preventDefault();
    let dataToSearch = e.target.value;
    
    var codeKeypress = e.which || e.keyCode;
    // Backspace, Tab , Enter 
   let AutomaticAdd = (codeKeypress === 8 || codeKeypress === 9 || codeKeypress === 13);
        
    

    if (dataToSearch === "" || dataToSearch === null || dataToSearch === undefined)
        return;

    if (dataToSearch.length < 3) {
        searchContainer.classList.remove('active');
        boxSuggestions.innerHTML = "";
        return;
    }


 


    let emptyArray = [];

    if (dataToSearch) {

        showLoading(labels.processing);

        if (dataToSearch === "***") {
            emptyArray = ItemsInBranch.filter(data => data.Existence > 0);
        } else {
            if (AutomaticAdd === true) {
                emptyArray = ItemsInBranch.filter(data => data.Existence > 0);
                emptyArray = ItemsInBranch.filter(data => {
                    return data.Name.toLocaleLowerCase().indexOf(dataToSearch.toLocaleLowerCase()) >= 0;
                })
            } else {
                emptyArray = ItemsInBranch.filter(data => {
                    return data.Name.toLocaleLowerCase().indexOf(dataToSearch.toLocaleLowerCase()) >= 0;
                })
            }
          
        }


        console.log(dataValues.TypePOS)


        emptyArray = emptyArray.sort((a, b) => Number(b.Existence) - Number(a.Existence)).map((data, index) => {
            let clsSpan = "info";
            if (data.Existence <= 0)
                clsSpan = "danger"
            //return (data = `<li class="list-group-item d-flex justify-content-between align-items-center" data-found="true" data-group='${data.Group}' data-lotidorlotitemid='${data.Id}' data-existence='${data.Existence}' data-name='${data.Name}' data-price='${data.Price}'  data-itemid='${data.ItemId}' data-series='${data.Series}'  id='${index}' tabindex="0"  onkeydown='switchFocus(this,event,${index})'>${data.Name} <span class="badge badge-${clsSpan} badge-pill"> ${data.Existence} </span></li>`);

            return (data = `<li class="list-group-item d-flex justify-content-between align-items-center" data-found="true" data-group='${data.Group}' data-lotidorlotitemid='${data.Id}' data-existence='${data.Existence}' data-name='${data.Name}' data-price='${data.Price}' data-itemid='${data.ItemId}' data-series='${data.Series}' id='${index}' tabindex="0" onkeydown='switchFocus(this,event,${index})'> ${data.Name}

                   ${
                        dataValues.TypePOS === "2"
                        ? (data.Existence < 1
                        ? `<span class="badge badge-${clsSpan} badge-pill">${data.Existence}</span>`
                        : '')
                    : `<span class="badge badge-${clsSpan} badge-pill">${data.Existence}</span>`
                    }
                    </li>`);
        });

        searchContainer.classList.add('active');

        showSuggestions(emptyArray);

        if (AutomaticAdd === true && emptyArray.length === 1) {
            let allList = $('#container-suggestions>li');
            if (allList !== "" && allList !== undefined) {
                $.each(allList, function (index, li) {
                    li.setAttribute('onclick', 'selectItem(this)');
                    $(li).trigger('onclick');
                });
            }
        } else {
            let allList = $('#container-suggestions>li');
            if (allList !== "" && allList !== undefined) {
                $.each(allList, function (index, li) {
                    li.setAttribute('onclick', 'selectItem(this)');
                });
            }
        }


        
    } else {
        searchContainer.classList.remove('active');
    }
}

function selectItem(element) {


    let FinancialCompany = $('#FinancialCompany').val();

    if (dataValues.action === 'Create' && FinancialCompany === '2') //Credito Total
    {
        if (!UnSoloItemCreditoTotal()) {
            cleanAndSetFocusInSearch();
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: 'En este tipo de venta no es posible vender mas de un producto',
                timer: 2000,
            });
            return;
        }
    }

    if (dataValues.action === 'Create' && FinancialCompany === '1') //Payjoy, Credito Total
    {
        let ItemsAdded = $('#dtPOSItems>tbody>tr');
        let TotalItemsAdded = 0;
        if (ItemsAdded.length > 0) {
            $.each(ItemsAdded, function (i, tr) {

                let gift = $(tr).find('input[data-gift]').val();
                let insurance = $(tr).find('input[data-insurance]').val();
                let swap = $(tr).find('input[data-swap]').val();

                if ((gift === false || gift === 'false' || gift === 'False') &&
                    (insurance === false || insurance === 'false' || insurance === 'False') &&
                    (swap === false || swap === 'false' || swap === 'False')
                ) {
                    TotalItemsAdded++;
                }
            });
        }

        if (TotalItemsAdded > 0) {
            cleanAndSetFocusInSearch();
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: 'En este tipo de venta no es posible vender mas de un producto',
                timer: 2000,
            });
            return;
        }


    }



    let IsChip = $('#IsChips').val();

    $('#carousel_body').html('');

    if (element.dataset.found === "false" || element.dataset.found === "False") {
        openModalDenied(element.dataset.name, false, null);
        $('.articleName').show();

    } else {


        let IsSerial = false;
        let existence = parseFloat(element.dataset.existence);
        let itemId = element.dataset.itemid;
        let itemName = element.dataset.name;
        let lotIdorLotItemId = element.dataset.lotidorlotitemid;
        let series = element.dataset.series;

        switch (element.dataset.group) {
            case "Series":
                IsSerial = true;
                if (existence <= 0) {
                    openModalDenied(itemName, true, itemId);
                    $("#ArticleId").val(itemId);
                    $("#ItemIds").val(itemId).change();
                    $('.articleName').hide();
                    return;
                }
                break;
            case "Productos":
                if (existence <= 0) {
                    openModalDenied(itemName, true, itemId);
                    $("#ArticleId").val(itemId);
                    $("#ItemIds").val(itemId).change();
                    $('.articleName').hide();
                    return;
                }
                break;
            case "Servicios":


                break;
        }

        showLoading(labels.processing);

        let Added = increaseSalesQuantity(lotIdorLotItemId, IsSerial)


        if (Added === true) {
            hideLoading();
            cleanAndSetFocusInSearch();
            return;
        }
        let BranchId = $('#BranchOfficeId').val();
        var tbody = $('#dtPOSItems>tbody');
        var index = tbody.children().length;
        let TotalMXN = '';
        if (dataValues.action === 'Swap') {
            TotalMXN = dataValues.TotalMXN;
        }

        getDataItemSelected(BranchId, IsSerial, lotIdorLotItemId, TotalMXN).then((data) => {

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

            if (data === 1) {
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.OutOfStock,
                    timer: 2000,
                });
                return;
            }

            if (data === 2 || data == 3) {
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.PriceListNotFound,
                    timer: 2000,
                });
                return;
            }

            if (data === 4) {
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.SwapExceedsTotal,
                    timer: 2000,
                });
                return;
            }




            let price = data.UnitPrice;
            let existence2 = data.Existence;


            //parseFloat(element.dataset.price);
            if (data.DownPaymentPercentage !== "" && data.DownPaymentPercentage !== null && data.DownPaymentPercentage !== "") {
                $('#PercentPayLayaway').val(data.DownPaymentPercentage);
            }

            if (data.Images != "") {
                showImages(data.Images);
            }
            if (IsChip === true || IsChip === 'true') {

                var tbody2 = $('#dtPOSItemsChips>tbody');
                var index2 = tbody2.children().length;

                var html = itemRowHtmlTelcel(
                    index2,
                    lotIdorLotItemId,
                    itemId,
                    itemName,
                    IsSerial,
                    existence2,
                    1,
                    price,
                    price,
                    series, false, data.Images
                );
                $(html).appendTo(tbody2);
            }

            var html = itemRowHtml(
                index,
                lotIdorLotItemId,
                itemId,
                itemName,
                IsSerial,
                existence2,
                1,
                price,
                price,
                series, false, data.Images
            );




            $(html).appendTo(tbody);
            $('.PosItemDeleteRow').click(removeRowTbPoItems);
            numeric();
            integer();
            $('.Quantity').change(quantityChange);
            $('.Price').change(priceChange);
            $('.Cels').change(digitosValidPhone);
            $('.CelConfirms').change(digitosValidConfirm);
            $('.CelConfirms').change(validatePhoneNumber);
            subtotalRows();
            enabledDisabledBtnSave();

            //hideLoading();
        }).catch((error) => {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.failConnectServer,
                timer: 2000,
            });
            //hideLoading();
        }).finally(() => {
            hideLoading();
            cleanAndSetFocusInSearch();
        });

    }

    return;
}


function getDataItemSelected(BranchId, IsSerial, LotItemIdOrLotId, TotalMXN) {

    //showLoading(labels.processing);
    let _token = getToken();
    return new Promise((resolve, reject) => {
        var request = $.ajax({
            url: urls.FindDataItems
            , method: 'POST'
            , data: {
                __RequestVerificationToken: _token,
                BranchId,
                IsSerial,
                LotItemIdOrLotId,
                PriceLimit: TotalMXN
            }
            , cache: false
        });


        request.done(function (data) {
            resolve(data);
        });

        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
            //hideLoading();
            //Swal.fire({
            //    icon: "error",
            //    title: "Oops...",
            //    html: labels.failConnectServer,
            //    timer: 2000,
            //});
        });
    });

}


const showSuggestions = list => {
    let listData;

    if (!list.length) {
        userValue = inputSearch.value;
        listData = `<li class="list-group-item" id='0' tabindex="0" data-found="false" data-name='${userValue}'  onkeydown='switchFocus(this,event,0)'>${userValue}</li>`;
    } else {
        listData = list.join(' ');
    }

    boxSuggestions.innerHTML = listData;
    hideLoading();

    
};

function switchFocus(element, key, current) {
    key.preventDefault();

    switch (key.code) {
        case "ArrowDown":
            document.getElementById(current + 1).focus();
            break;
        case "ArrowUp":
            let itemIndex = current - 1;
            if (itemIndex < 0) {

                const end = inputSearch.value.length;
                inputSearch.setSelectionRange(end, end);
                inputSearch.focus();
            }
            else
                document.getElementById(itemIndex).focus();
            break;
        case "Escape":
        case "BracketRight":
            break;
        case "Enter":
            selectItem(element);
            break;
    }

    //if (key.code == "ArrowDown") document.getElementById(current + 1).focus();
    //else if (key.code == "ArrowUp") document.getElementById(current - 1).focus();
    //else if (key.code == "Enter") alert(`Seleccionando el elemento ${current}`);
}

function openModalDenied(ItemDenied, outOfStock, IdArticle) {
    Swal.fire({
        title: (outOfStock ? 'Sin Stock' : labels.NoDataFound),
        text: labels.AddToDenyList,
        icon: "question",
        showConfirmButton: true,
        showDenyButton: true,
        showCancelButton: false,
        confirmButtonText: labels.Save,
        cancelButtonText: labels.Cancel,
        focusConfirm: true,
        allowOutsideClick: false,
    }).then((result) => {
        if (result.isConfirmed) {
            //Swal.fire("Saved!", "", "success");
            //$('.articleName').show();
            //$('.articleFk').first().hide();
            CleanModal();
            $("#Name_Denaied").val(ItemDenied).change();
            $("#ArticleId").val(IdArticle).change();

            $('#pvModalAddItemsDenied').appendTo('body').modal('show');
            cleanAndSetFocusInSearch();
        }

    });


}

function cleanAndSetFocusInSearch() {


    if ($('.search-input-box').attr('class')) {
        searchContainer.classList.remove('active');
    }

    if (boxSuggestions !== undefined && boxSuggestions !== null)
        boxSuggestions.innerHTML = "";
    if (inputSearch !== undefined && inputSearch !== null) {
        inputSearch.value = "";
        if (dataValues.action !== "Swap") {
            inputSearch.focus();
        }


    }

}

function saveMonthlyPayment() {

    let IsTag = $('#IsTag').val();
    let inputs;
    if (IsTag === true || IsTag === 'true') {
        inputs = $('#ModalMonthlyPaymentInputs :input').not('[name$=".PhoneNumber"]');
    } else {
        inputs = $('#ModalMonthlyPaymentInputs :input').not('[name$=".Tag"]');
        if (dataValues.TypePOS == 2 || dataValues.TypePOS=="2") {
            inputs = $('#ModalMonthlyPaymentInputs :input').not('[name$=".PhoneNumber"]');
        }
    }
    if (validateInputs(inputs)) {
        openModalPayment();

        $('#ModalMonthlyPayment').appendTo('body').modal('hide');
    }



}

function cancelCbxChnage(e) {




    let cancelValid = validateCancelItems();

    if (!cancelValid)
        $(this).prop('checked', false);
}

function validateCancelItems() {


    let checks = $('#dtPOSItems>tbody>tr :input.cancelCbx:checkbox:checked');

    let TotalToCancel = 0;
    $.each(checks, function (i, check) {
        let tr = $(check).parent().parent().parent();
        let subtotal = tr.find('input[data-subtotalinput]').val();
        TotalToCancel += parseFloat(subtotal);


    });

    if ($('#dtPOSItems>tbody>tr').length != checks.length) {
        if (TotalToCancel > parseFloat(TotalEfectivo)) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "No es posible regresar mas efectivo del que se vendio"

            });

            return false;
        }
    }

    return true;

}
function cancelCheckAll() {
    $('#dtPOSItems>tbody>tr :input.cancelCbx').prop('checked', $('#CbxCancelAllItems').prop('checked'));
}

function ValLimitEfect() {

    let BranchOfficeId = $('#BranchOfficeId').val();
    if (BranchOfficeId === null || BranchOfficeId === "" || BranchOfficeId == undefined)
        return;

    var request = $.ajax({
        url: urls.ValLimitEfect
        , method: 'POST'
        , data: {
            Id: BranchOfficeId
        }
        , cache: false
    });

    request.done(function (data) {

        if (data.LC) {
            $('#modalBtnSavRetiro').hide();
            $('#CashRe').val('');
            $("#CashAct").val(data.E);
            $('#ModalRetiro').appendTo('body').modal('show');
            $("#divCash").html('');

            $.each(data.CB, function (index, value) {

                input = '<tr><td  class="text-right">' + value.Bill + '</td>' +
                    '<td><input class="form-control numeric NoNegativo text-right "   id="' + value.Bill + '" name="' + value.Bill + '"  data-id ="' + value.CurrencyBillId + '" data-rate ="' + value.CurrencyBillCode + '" onChange = "updateValue(this)"></td>' +
                    '<td class="text-right "><label  id="Total' + value.Bill + '" name="Total' + value.Bill + '"  data-id ="' + value.CurrencyBillId + '"data-id ="' + value.CurrencyBillId + '" readonly ></label></td>' +
                    '</tr >';


                $("#divCash").append(input);

                integer();
                numeric();
            });
        }
        if (data.LC == 0) {
            $('#ModalRetiro').appendTo('body').modal('hide');
        }
        if (data.A == 1) {
            $('#ModalRetiro').modal('hide');
            Swal.fire({
                title: "Captura de Arqueo",
                confirmButtonText: "Capturar",
                showDenyButton: true,
                denyButtonText: "Posponer",
                html: "Se debe generar un Arqueo",
                allowOutsideClick: false
            }).then((result) => {
                if (result.isConfirmed) {
                    //$('#ModalArqueo').appendTo('body').modal('show');

                    $('#ModalArqueo').appendTo('body').modal({
                        show: true,
                        keyboard: false
                    });
                    $("#btnPosponer").show();
                    $('#Withdrawal').val(data.P);
                    $("#divArqItem").html('');
                    var input = '';
                    var TotalSystem = 0;
                    $.each(data.AI, function (index, value) {

                        if (value.ExchangeRate == 1) {
                            input = '<tr><td  class="text-right">' + value.RetailPaymentMethod + '</td>' +
                                '<td><input class="form-control numeric  NoNegativo text-right " id="' + value.RetailPaymentMethodId + '" name="' + value.RetailPaymentMethodId + '"  data-id ="' + value.RetailPaymentMethodId + '" data-rate ="' + value.ExchangeRate + '" onChange = "updateValueArq(this)"></td>' +
                                '<td class="text-right "><label  >$' + value.TotalSystem + '</label></td>' +
                                '</tr >';
                            TotalSystem += parseFloat(value.TotalSystem);
                        }
                        else {
                            input = '<tr><td  class="text-right">' + value.RetailPaymentMethod + '</td>' +
                                '<td> <div class="row" >' +
                                '<div class="col-6"><input class="form-control numeric NoNegativo  text-right " id="' + value.RetailPaymentMethodId + '" name="' + value.RetailPaymentMethodId + '"  data-id ="' + value.RetailPaymentMethodId + '" data-rate ="' + value.ExchangeRate + '" onChange = "updateValueArq(this)"></div>' +
                                '<div class="col-6 text-right"><label id="Total' + value.RetailPaymentMethodId + '"></label></div>' +
                                ' </div ></td > ' +
                                '<td class="text-right "><label  >$' + value.TotalSystem + '</label></td>' +
                                '</tr >';
                            TotalSystem += parseFloat(value.TotalSystem);
                        }
                        $("#divArqItem").append(input);
                        integer();
                        numeric();
                    });
                    $('#ArqTotalSystem').text("$" + TotalSystem.toFixed(2));

                } else if (result.isDenied) {
                    SavePosponer();
                }
            });
        }
        if (data.A == 2) {

            Swal.fire({
                title: "Captura de Arqueo",
                confirmButtonText: "Capturar",
                html: "Se debe generar un Arqueo",
                allowOutsideClick: false
            }).then((result) => {
                if (result.isConfirmed) {
                    //$('#ModalArqueo').appendTo('body').modal('show');
                    $('#ModalArqueo').appendTo('body').modal({
                        show: true,
                        keyboard: false
                    });
                    $("#btnPosponer").hide();
                    $('#Withdrawal').val(data.P);
                    $("#divArqItem").html('');
                    var input = '';
                    var TotalSystem = 0;
                    $.each(data.AI, function (index, value) {

                        if (value.ExchangeRate == 1) {
                            input = '<tr><td >' + value.RetailPaymentMethod + '</td>' +
                                '<td><input class="form-control numeric NoNegativo  text-right " id="' + value.RetailPaymentMethodId + '" name="' + value.RetailPaymentMethodId + '" data-totals ="' + value.TotalSystem + '"  data-id ="' + value.RetailPaymentMethodId + '" data-rate ="' + value.ExchangeRate + '" onChange = "updateValueArq(this)"></td>' +
                                '<td class="text-right "><label  >$' + value.TotalSystem + '</label></td>' +
                                '</tr >';
                            TotalSystem += parseFloat(value.TotalSystem);
                        }
                        else {
                            input = '<tr><td >' + value.RetailPaymentMethod + ' <label  class="text-right">TC: $' + value.ExchangeRate + ' </label> </td>' +
                                '<td> <div class="row" >' +
                                '<div class="col-6"><input class="form-control numeric  NoNegativo text-right "  id="' + value.RetailPaymentMethodId + '" name="' + value.RetailPaymentMethodId + '"   data-totals ="' + value.TotalSystem + '"  data-id ="' + value.RetailPaymentMethodId + '" data-rate ="' + value.ExchangeRate + '" onChange = "updateValueArq(this)"></div>' +
                                '<div class="col-6 text-right"><label id="Total' + value.RetailPaymentMethodId + '"></label></div>' +
                                ' </div ></td > ' +
                                '<td class="text-right "><label  > $' + value.TotalSystem + '</label></td>' +
                                '</tr >';
                            TotalSystem += parseFloat(value.TotalSystem);
                        }


                        $("#divArqItem").append(input);

                        integer();
                        numeric();
                    });

                    $('#ArqTotalSystem').text("$" + TotalSystem.toFixed(2));
                } else {
                    ValLimitEfect();
                }
            });
        }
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

function updateValueArq(e) {

    $(e).val($(e).val().replace('-', ''));

    if (parseFloat($(e).data("rate")) != 1) {
        var resultItem = parseFloat($(e).val() == '' ? '0' : $(e).val()) * parseFloat($(e).data("rate"));
        $("#Total" + $(e).data("id")).text("$" + resultItem.toFixed(2));
    }

    var result = 0
    var divArqItem = $("#divArqItem");
    var inputs = divArqItem.find("input");
    inputs.each(function () {
        if ($(this).val() != "") {
            var add = parseFloat($(this).val() == '' ? '0' : $(this).val()) * parseFloat($(this).data("rate"));
            result = result + add;
        }
    });
    $("#ArqTotal").val(result.toFixed(2));
}

function updateValue(e) {
    var result = 0
    var resulttotal = 0
    $(e).val($(e).val().replace('-', ''));
    var add = parseFloat($(e).val() == '' ? '0' : $(e).val()) * parseFloat($(e).data("rate"));
    result = result + add;
    $("#Total" + $(e).attr('id')).val(result.toFixed(2));
    $("#Total" + $(e).attr('id')).text(result.toFixed(2));

    var divCash = $("#divCash");
    var inputs = divCash.find("input");
    inputs.each(function () {
        if ($("#Total" + $(this).attr('id')).text() != "") {
            var add = parseFloat($("#Total" + $(this).attr('id')).text());
            resulttotal = resulttotal + add;
        }
    });
    $('#CashRe').val(resulttotal.toFixed(2));

    if (parseFloat($('#CashRe').val()) > parseFloat($('#CashAct').val())) {

        $('#modalBtnSavRetiro').hide();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: "Supero el máximo  de efectivo a retirar"
        });
    } else {
        $('#modalBtnSavRetiro').show();
    }
}

function SaveRetiro() {
    $('#modalBtnSavRetiro').hide();
    var CB = [];
    var divCash = $("#divCash");
    var inputs = divCash.find("input");
    inputs.each(function () {
        if ($(this).data("id") != "" && $(this).data("id") != undefined) {
            CB.push({
                CurrencyBillId: $(this).data("id"),
                Total: this.value
            })
        }
    });

    var request = $.ajax({
        url: urls.SaveRetiro
        , method: 'POST'
        , data: {
            Id: $('#BranchOfficeId').val(),
            total: $('#CashRe').val(),
            CB: CB
        }
        , cache: false
    });

    request.done(function (data) {
        if (data > 0) {
            //Swal.fire("Guardado!", "", "success");
            Swal.fire({
                icon: "success",
                title: "Guardado!",
                timer: 2000,
            });
            window.open(urls.TicketWithdrawalPDF + "/" + data, '_blank');

        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "Ocurrio un error inesperado"
            });
        }
        ValLimitEfect();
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

function SavePosponer() {
    var request = $.ajax({
        url: urls.SavePosponer
        , method: 'POST'
        , data: {
            Id: $('#BranchOfficeId').val()
        }
        , cache: false
    });

    request.done(function (data) {
        if (data) {
            $('#ModalArqueo').appendTo('body').modal('hide');
            Swal.fire({
                icon: "success",
                title: "Guardado!",
                timer: 1000,
            });


        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "Ocurrio un error inesperado"
            });
            $('#ModalArqueo').appendTo('body').modal('hide');
        }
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

function SaveArqueo() {
    var AI = [];
    var divArqItem = $("#divArqItem");
    var inputs = divArqItem.find("input");
    inputs.each(function () {
        if ($(this).data("id") != "" && $(this).data("id") != undefined) {
            AI.push({
                RetailPaymentMethodId: $(this).data("id"),
                Total: this.value,
                TotalSystem: $(this).data("totals"),
                ExchangeRate: $(this).data("rate"),
            })
        }
    });

    var request = $.ajax({
        url: urls.SaveArqueo
        , method: 'POST'
        , data: {
            WHS_WarehouseId_FK: $('#BranchOfficeId').val(),
            Withdrawal: $('#Withdrawal').val(),
            ArqueoItemVM: AI,
            IsAudit: false
        }
        , cache: false
    });

    request.done(function (data) {
        if (data > 0) {
            Swal.fire({
                icon: "success",
                title: "Guardado!",
                timer: 2000,
            });
            //Swal.fire("Guardado!", "", "success");
            $('#ModalArqueo').appendTo('body').modal('hide');
            window.open(urls.TicketPDF + "/" + data, '_blank');
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "Ocurrio un error inesperado"
            });
            $('#ModalArqueo').appendTo('body').modal('hide');
        }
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

function Valnumber(input) {

    var emailReg = false;
    if (input.val().length >= 1) {
        emailReg = true;
    }
    return emailReg;
}

function SwapOpenModalGetIMEI() {

    Swal.fire({
        title: 'Ingresar IMEI a devolver',//`${labels.Enter} IMEI`,
        input: "text",
        inputLabel: '',// `${labels.Enter} IMEI`,
        showCancelButton: true,
        allowOutsideClick: false,
        allowEscapeKey: false,
        inputValidator: (value) => {
            if (!value) {
                return labels.Required + "!!";
            }
        }
    }).then(function (e) {


        if (e.isDismissed) {
            showLoading(labels.processing);
            window.location.href = urls.ExitCreate;
        }
        let imei = e.value;

        if (imei) {
            var trsSeriesInput = $('#dtPOSItems>tbody>tr :input.serieunidatrio');
            let ImeiFound = false;
            $.each(trsSeriesInput, function (i, input) {
                if ($(input).val().toLocaleLowerCase() === imei.toLocaleLowerCase()) {
                    ImeiFound = true;
                    return true;
                }
            });

            if (ImeiFound === false) {
                Swal.fire({
                    icon: "warning",
                    title: "Oops...",
                    html: `IMEI ${labels.NotFound} `,
                    timer: 2000,
                }).then(function (e) { SwapOpenModalGetIMEI() });
            } else {
                $('#ReasonCancelationId').focus();
            }

        }

    });
    if (dataValues.AdminUser !== 'true' && dataValues.AdminUser !== 'True') {
        $('#swal2-input').addClass('integer');
        integer();
    }

    $('#swal2-input').focus();


}


function showImages(ImgesToShow) {
    var carouselBody = "";
    var imgFirts = true;
    $.each(ImgesToShow, function (index, img) {
        imagen = img.replace('~', '');
        if (imgFirts)
            carouselBody += '<div class="carousel-item active">';
        else
            carouselBody += '<div class="carousel-item">';
        imgFirts = false;

        carouselBody += '<div class="text-center"> <img  style="height: 300px !important;width: 300px !important;"  src="' + img.replace('~', '') + '" class="img-responsive center-block mh-10" alt = "...">';

        carouselBody += '</div> </div> ';

    });



    $('#carousel_body').append(carouselBody);
    $('.carousel-item');
}


function EmailChnage() {
    let phone = $('#Phone').val();
    let email = "";//$('#Email').val();
    if (phone === '' || phone == null) {
        return;
    }

    searchProspec("", email, phone);
}

function searchProspec(RFC, Email, PhoneNumber) {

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


        if (data === 0) {
            hideLoading();
            return;
        }

        if (data) {
            $("#Email").val(data.Email);
            $("#NameCustomer").val(data.Name);
            $('#Cat_ProspectId').val(data.Id);
            hideLoading();
        }


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();

    });
}


function SwapValidateNewIme() {

    Swal.fire({
        title: 'Ingresar nuevo IMEI',//`${labels.Enter} IMEI`,
        input: "text",
        inputLabel: '',// `${labels.Enter} IMEI`,
        showCancelButton: true,
        allowOutsideClick: false,
        allowEscapeKey: false,
        inputValidator: (value) => {
            if (!value) {
                return labels.Required + "!!";
            }
        }
    }).then(function (e) {


        if (e.isDismissed) {
            //showLoading(labels.processing);
            //window.location.href = urls.ExitCreate;
            return;
        }
        let imei = e.value;
        ///savePOS();
        if (imei) {

            let ImeiFound = validateImei(imei, true);

            if (ImeiFound === false) {
                Swal.fire({
                    icon: "warning",
                    title: "Oops...",
                    html: `IMEI ${labels.NotFound} `,
                    timer: 2000,
                }).then(function (e) { SwapValidateNewIme() });
            } else {
                savePOS();
            }

        }

    });
    $('#swal2-input').addClass('integer');
    integer();
}


function validateLettersOnly(e) {
    console.log("Evento de tecla presionada");
    var keyCode = e.which;

    if (!(keyCode >= 65 && keyCode <= 90) &&
        !(keyCode >= 97 && keyCode <= 122) &&
        !(keyCode == 32) &&
        !(keyCode == 8)) {
        e.preventDefault();
    }
}

function changeGroup() {
    $('#Cat_SubGrupoId').html('');
    var group = $('#Cat_GrupoId').val();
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
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }

        $('#Cat_SubGrupoId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Cat_SubGrupoId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        //if (dataValues.subgroup !== '0')
        //    $('#Cat_SubGrupoId').val(dataValues.subgroup).change();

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

function changeSubGroup() {
    $('#Cat_ThirdgrupoId').html('');
    var group = $('#Cat_SubGrupoId').val();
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
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }

        $('#Cat_ThirdgrupoId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Cat_ThirdgrupoId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.subgroup !== '0')
            $('#Cat_ThirdgrupoId').val(dataValues.subgroup).change();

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


function BranchOfficeChange() {
    $('#SalesWithin_Soriana').val("");

    let branchOfficeId = $('#BranchOfficeId').val();

    if (!branchOfficeId)
        return;

    GetBranchData(branchOfficeId);
    if (dataValues.TypePOS === "1") {
        $('#RetailTypeSaleId').html('');
        GetTypeSalesByBranch(branchOfficeId)
    }
}


function GetBranchData(BranchOfficeId) {

    
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetBranchDataById
        , method: 'POST'
        , cache: false
        , data: { __RequestVerificationToken: getToken(), BranchId: BranchOfficeId }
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

        $('#SalesWithin_Soriana').val(data.SalesWithin_Soriana);
        $('#BranchPayJoyPaymentgV2').val(data.BranchPayJoyPaymentgV2);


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
function GetTypeSalesByBranch(BranchOfficeId) {
    var request = $.ajax({
        url: urls.GetTypeSalesByBranchOffice
        , method: 'POST'
        , cache: false
        , data: { __RequestVerificationToken: getToken(), BranchOfficeId}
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

        
        $('#RetailTypeSaleId').append($('<option>', { value: '', text: labels.select }));
        let RetailTypeSaleId = dataValues.RetailTypeSaleId;

        if (RetailTypeSaleId != "" && RetailTypeSaleId != "null" && RetailTypeSaleId !== undefined)
            RetailTypeSaleId = parseInt(RetailTypeSaleId);

        $.each(data, function (index, item) {

            if (RetailTypeSaleId > 0) {
                $('#RetailTypeSaleId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                    , Selected: item.Value == RetailTypeSaleId
                }));

            } else {
                $('#RetailTypeSaleId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                    , Selected: item.Selected
                }));
            }
        });


        getDataTypeSale();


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


function ValidateTAE(WarehouseId, Total, ItsTAE) {
    if (WarehouseId == null || Total == null)
        return Promise.resolve(2); 
    if (ItsTAE === false || ItsTAE === "False" || ItsTAE === "false")
        return Promise.resolve(2);

    return $.ajax({
        url: urls.ValidationTAE,
        method: 'POST',
        cache: false,
        data: {
            __RequestVerificationToken: getToken(),
            WarehouseId: WarehouseId,
            TotalTAE: Total
        }
    }).then(function (data) {
        if (data === 1) {
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: "El límite de recargas por día ha sido excedido, consulte con un Administrador",
                timer: 3000
            });
        } else if (data === 3) {
            Swal.fire({
                icon: "warning",
                title: "Atención",
                html: "El almacén no existe",
                timer: 2000
            });
        } else if (data === 0) {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "Ocurrió un error inesperado en el servidor",
                timer: 2000
            });
        }
        return data; 
    }).catch(function () {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000
        });
        return 0; 
    });
}




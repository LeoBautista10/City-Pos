'use stric';
$(start);

var arrArticle = [];

function start() {
    $('#btnSavePOClose').click(saveCloseContract);
    $('#btnSearch').click(search);
    $('#btnToPrint').click(printLegder);
    $('#btnSavePOAuthroize').click(saveAuthorizeContract);

    if (dataValues.closedContract  != "") {
        var closedContract = JSON.parse(dataValues.closedContract );
        $("#StatusContract").val(closedContract).change();
    }

    $('.POClose').change(changerbtnCloseCOntract);
    ///$('#CommentsRow').hide();
    $('#row_reject').hide();

    $('#PurchaseOrder').select2({

        minimumInputLength: 3,
        ajax: {
            url: urls.GetPOS,
            type: 'POST',
            dataType: 'json',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            processResults: function (data) {
                return {
                    results: $.map(data, function (item) {
                        return {
                            text: item.Text,
                            id: item.Value
                        }
                    })
                };
            }
        }
    });
}

function search () {
    showLoading(labels.processing);
    let PurchaseOrderFOlio = $('#PurchaseOrder option:selected').text();
    $('#PO_Folio').val(PurchaseOrderFOlio);

    $('#btnSearch').hide();
    $('#ReportsForm').submit();
};

function getValidatePO(Id, folio, Special = false) {
    
    
    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.summaryClosedContracts
        , method: 'POST'
        , data: { Id, Special}
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.AnUnexpectedError, "error");
                hideLoading();
                return;
            }
            if (data.status == 1) {

                

                $('#ContractSpecial').val(Special);
                $('#IdContract').val(Id);
                $('#Contract').html(folio);
                $('#Modal_POClosed').appendTo('body').modal('show');

            } else {
                var msj = labels.DoesNotAccomplishTheRequirements + ": ";
                msj += labels.Inventory + " " + labels.Quantity + ": " + data[0].QuantityWarehouseKG + " ";
                msj += labels.PendingReceivable + ": " + data[0].Quanityt_PendingReceivable;

                alertModal(labels.DoesNotAccomplishTheRequirements + "!", msj,);
            }
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.FailConnectServer, "error");
        });

    
}

function saveCloseContract() {

    let Id = $('#IdContract').val();
    if (Id === "" || Id === null && Id === undefined) {
        Alert(labels.AnUnexpectedError, "error");
        return;
    }

    let Special = $('#ContractSpecial').val();

    let Close = $('input[name="POClose"]:checked').val();

    if (Close === "" || Close === undefined || Close === null) {
        $('#POCloseVal').removeClass("field-validation-valid");
        $('#POCloseVal').addClass("field-validation-error");

        return;
    } else {
        $('#POCloseVal').addClass("field-validation-valid");
        $('#POCloseVal').removeClass("field-validation-error");

    }
    let Coments = $('#Comments').val();

    if (Close === "false" || Close === false || Close === "False") {
        if (Coments === "" || Coments === null || Coments.length < 5) {
            //$('#CommentsRow').show("slow");
            $('#CommentsVal').removeClass("field-validation-valid");
            $('#CommentsVal').addClass("field-validation-error");
            return;
        }
        

    } else {
        
        $('#CommentsVal').addClass("field-validation-valid");
        $('#CommentsVal').removeClass("field-validation-error");
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.save_SummaryClosedContracts
        , method: 'POST'
        , data: { Id: Id, Close: Close, Coments: Coments, Special }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.AnUnexpectedError, "error");
            hideLoading();
            return;
        }

        
        if (data == 1) {
            $('#Modal_POClosed').appendTo('body').modal('hide');
            Alert(labels.SuccessfullyProcessed, "success");
            $('#btn_closed_' + Id).hide('slow');
        }

        

        if (data.length >= 1) {
            let Errors = "";

            $.each(data, function (index, val) {
                Errors += " Contrato";
                Errors += val.Contract;
                Errors += ", Producto:";
                Errors += val.Article;
                Errors += ", Por recibir:";
                Errors += val.Quanityt_PendingReceivable;
                Errors += ", Cantidad en almacen: ";
                Errors += val.QuantityWarehouseKG;
                Errors += ", Total factura de anticipo: ";
                Errors += val.CfdiAdvance;
                

            });
                
          

            alertModal(labels.error, "revisar lo sig." + Errors, 'fas fa-exclamation-circle');
            
        }
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.FailConnectServer, "error");
    });


}

function printLegder() {


    var printPOs = $('input[name="printPO"]:checked');
    var idsPO = [];
    $.each(printPOs, function (index, val) {
        idsPO.push(val.value);
    });

    var DateStart = $('#DateStart').val();
    var DateEnd = $('#DateEnd').val();
    var Warehouse = $('#Warehouse').val();
    var Provider = $('#Provider').val();
    var Currency = $('#Currency').val();
    var Article = $('#Article').val();
    var ClosedContract = $('#StatusContract').val(); //$('input[name="ClosedContract"]:checked').val();

    

    if (Warehouse === undefined || Warehouse === null)
        Warehouse = "";

    if (Provider === undefined || Provider === null)
        Provider = "";

    if (Currency === undefined || Currency === null)
        Currency = "";
    if (Article === undefined || Article === null)
        Article = "";
    if (ClosedContract === undefined || ClosedContract === null)
        ClosedContract = "";
    

    var url = urls.PrintLedger + '?DateStart=' + DateStart + '&&DateEnd=' + DateEnd;
    url += '&&Warehouse=' + Warehouse;
    url += '"&&Provider="' + Provider + '"&&Currency="' + Currency;
    url += '"&&Article="' + Article + '"&&PurchaseOrder=' + JSON.stringify(idsPO);
    url += '&&StatusContract=' + JSON.stringify(ClosedContract) ;
    //window.location = url;
     window.open(url,'_blank');
}

function getAuthorizeValidatePO(Id, folio, Special = false) {

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.summaryClosedContracts
        , method: 'POST'
        , data: { Id: Id, Special }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.AnUnexpectedError, "error");
            hideLoading();
            return;
        }

        
        let Msj = "";
        if (data.msj?.length > 0) {
            Msj = `${labels.Comments} ${labels.Rejection.toLowerCase()}: ${data.msj}`
        }

        if (data.status == 1) {
            let _inputOptions = [];
            _inputOptions["YES"] = `${labels.Yes.toUpperCase()}`;
            _inputOptions["NO"] = `${labels.No.toUpperCase()}`;
            Swal.fire({
                title: `${labels.Authorize} ${labels.Contract} <br> ${folio}`,
                text: Msj,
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

                let Autorizar = false;
                if (SelectOption.value === 'YES') {
                    saveAuthorizeContract(Id, true, Special)
                }

               
            });


            ////////$('#IdContract').val(Id);
            ////////$('#Contract').html(folio);
            ////////$('#Modal_POAuthorize').appendTo('body').modal('show');


            ////////if (data.msj !== "" && data.msj !== null) {
            ////////    $('#row_reject').show('slow');
            ////////    $('#observations_reject').val(data.msj);
            ////////}
            

        } else {
            let htmlToShow = "<ul>";
            if (data.length > 0) {
                for (let i = 0; i < data.length; i++) {
                    let li = `<li class="pb-2">${data[i].Article}, 
                                  ${labels.Inventory} ${labels.Quantity}: ${data[i].QuantityWarehouseKG}
                                  ${labels.PendingReceivable}: ${data[i].Quanityt_PendingReceivable}
                              </li>`;
                    htmlToShow += li;
                }
            }
            htmlToShow += "</ul>";

            Swal.fire({
                icon: "error",
                title: labels.DoesNotAccomplishTheRequirements + " " + Msj,
                html: htmlToShow,
                allowOutsideClick: false,
            })

            //var msj = labels.DoesNotAccomplishTheRequirements + ": ";
            //msj += labels.Inventory + " " + labels.Quantity + ": " + data[0].QuantityWarehouseKG+" ";
            //msj += labels.PendingReceivable + ": " + data[0].Quanityt_PendingReceivable;
            //alertModal(labels.DoesNotAccomplishTheRequirements + "!", msj, );
        }
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.FailConnectServer, "error");
    });

}

function saveAuthorizeContract(Id, Authorize, Special) {

    //var Id = $('#IdContract').val();
    //if (Id === "" || Id === null && Id === undefined) {
    //    Alert(labels.AnUnexpectedError, "error");
    //    return;
    //}

    //var Authorize = $('input[name="POAuthorize"]:checked').val();

    //if (Authorize === "" || Authorize === undefined || Authorize === null) {
    //    $('#errorPoAuthroize').removeClass("field-validation-valid");
    //    $('#errorPoAuthroize').addClass("field-validation-error");

    //    return;
    //} else {
    //    $('#errorPoAuthroize').addClass("field-validation-valid");
    //    $('#errorPoAuthroize').removeClass("field-validation-error");

    //}

    //if (Authorize == "false" || Authorize == false || Authorize == "False") {
    //    $('#Modal_POAuthorize').appendTo('body').modal('hide');
    //    return;
    //}

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.AuthorizeLedger
        , method: 'POST'
        , data: {
            Id,
            Authorize,
            Special
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.AnUnexpectedError, "error");
            hideLoading();
            return;
        }
        if (data == 1) {
            $('#Modal_POAuthorize').appendTo('body').modal('hide');
            Alert(labels.SuccessfullyProcessed, "success");
            $('#btn_authorize_' + Id).hide('slow');
        }
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.FailConnectServer, "error");
    });


}

function changerbtnCloseCOntract() {
    
    var Authorize = $('input[name="POClose"]:checked').val();

    if (Authorize === "" || Authorize === undefined || Authorize === null) {
        $('#POCloseVal').removeClass("field-validation-valid");
        $('#POCloseVal').addClass("field-validation-error");

        return;
    } else {
        $('#POCloseVal').addClass("field-validation-valid");
        $('#POCloseVal').removeClass("field-validation-error");

    }

    /*
    if (Authorize == "false" || Authorize == false || Authorize == "False") {
        $('#CommentsRow').show("slow");
    } else {
        $('#CommentsRow').hide("slow");
    }*/
    
}
'use stric';
$(start);

function start() {
    $.fn.modal.Constructor.prototype.enforceFocus = function () { };
    $('#btnSearhMovements').hide();
    $('#btnAddLocation').hide();
    $('#btnAddGoods').hide();
    
    $('#btnSave').click(save);
    $('#CustomerId').change(getInvoicesByCustomer);
    $('.FromInvoice').change(fromInvoiceChange);
    fromInvoiceChange();
    getInvoicesByCustomer();
    $('#cbmWarehouse').change(warehouseChnage);
    $('#btnSearhMovements').click(searchMovements);
    $('#chekAll').change(chekAllChange);

    if (DataValues.Action == "Detail") {
        $('#FormInvoiceTraslate :input').prop('disabled', true);
        $('#btnSave').hide();
    }
    $('.cPorteInput').hide();
    $('.WithCartaPorter').change(withCartaPorteChange);
    withCartaPorteChange();
    $('#InvoiceId').change(invoiceChage);
    $('#ArticleId').change(articleChange);
    //invoiceChage();
    
}

function save() {

    $('#btnSave').hide();
    showLoading(labels.processing);
    $('#FormInvoiceTraslate').submit();
}


function getInvoicesByCustomer() {

    let customerId = $('#CustomerId').val();
    $('#InvoiceId').html('');

    if (customerId === null || customerId === undefined || customerId === "")
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetInvoicesByCustomer
        , method: 'POST'
        , data: {
            CustomerId: customerId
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
        $('#InvoiceId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#InvoiceId').append($('<option>', {
                value: item.Value
                , text: item.Text
                , selected: item.Selected
            }));
        })

        if (ids.InvoiceId !== null && ids.InvoiceId !== undefined && ids.InvoiceId !== "") {
            $('#InvoiceId').val(ids.InvoiceId).change();
        }
        invoiceChage();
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

function fromInvoiceChange() {


    
    var status = $('input[name="FromInvoice"]:checked').val();

    if (status === undefined || status === null || status === "") {
        $('.cardProductInvoice').hide('slow');
        //$('.cardTransfersBetweenWarehouses').hide('slow');
    } else {
        $('#btnAddLocation').show('slow');
        $('#btnSearhMovements').show('slow');
        if (status === true || status === 'True' || status === 'true') {
            $('.cardProductInvoice').show('slow');
            $('#btnAddGoods').hide('slow');
            $('#btnSearhMovements').hide('slow');
            
            //$('.cardTransfersBetweenWarehouses').hide('slow');
        } else {
            $('.cardProductInvoice').hide('slow');
            $('#btnAddGoods').show('slow');
            //$('.cardTransfersBetweenWarehouses').show('slow');
        }
    }


}

function warehouseChnage() {

    //let FromTransfer = $('#FromTransfer').val();

    //if (FromTransfer === 'True' || FromTransfer === 'true')
    //    return;

    let warehouseId = $('#cbmWarehouse').val();

    if (warehouseId === null || warehouseId === "" || warehouseId === undefined)
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetDataByWarehouse
        , method: 'POST'
        , data: {
            WarehouseId: warehouseId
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
        

        $('#RFC').val(data.RFC);
        $('#Name').val(data.LegalName);
        $('#Street').val(data.Street);
        $('#OutdoorNumber').val(data.OutdoorNumber);
        $('#InteriorNumber').val(data.InteriorNumber);
        $('#Colony').val(data.Colony);
        $('#CountryId').val(data.CountryId).change();

        ids.CityId = data.CityId;
        ids.stateId = data.StateId;

        $('#PostalCode').val(data.PostalCode);;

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

function searchMovements() {



    let tbody = $('#dtLocations tbody');
    let index = tbody.children().length;

    if (index === 0) {
        alertModal(labels.error, "Agregue almenos un origen y un destino en localizaciones", 'fa fa-times-circle');
        return;
    }


    let originsArray = [];
    let destinationArray = [];


    let _destinationsGoods = [];

    ////originsArray.push({ _IDLocation: "OR000001", _warehouseid: "1006" });
    ////destinationArray.push({ _IDLocation: "DE000001", _warehouseid: "4" });
    ////_destinationsGoods.push(106);
    ////_destinationsGoods.push(4);
    let anyOrigin = false, anyDestination = false;
    let rows = $('#dtLocations tbody tr');
    $.each(rows, function (index, val) {
        let _typeLocation = $(val).find('input[data-typelocation]').val();
        let _warehouseid = $(val).find('input[data-warehouseid]').val();
        let _IDLocation = $(val).find('input[data-idlocation]').val();


        if (_warehouseid != "" && _warehouseid !== null && _warehouseid !== undefined)
            _destinationsGoods.push(_warehouseid);


        if (_typeLocation === 0 || _typeLocation === '0') {

            anyOrigin = true
            originsArray.push({ _IDLocation, _warehouseid })

        }
        else {
            destinationArray.push({ _IDLocation, _warehouseid });
            anyDestination = true;

        }

    });


    if (!anyOrigin) {
        alertModal(labels.error, "Agregue almenos un Origen", 'fa fa-times-circle');
        return;
    }

    if (!anyDestination) {
        alertModal(labels.error, "Agregue almenos un Destino", 'fa fa-times-circle');
        return;
    }

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetHistoricTransferByWarehouses
        , method: 'POST'
        , data: {
            WarehouseDestinationsIds: _destinationsGoods
        }
        , cache: false
    });

    request.done(function (_data) {
        if (_data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }

        console.warn(_data);
        if (_data === 1) {
            alertModal(labels.error, labels.NoDataFound, 'fa fa-times-circle');
            hideLoading();
            return;
        }


        let htmlTbody = '';
        $.each(_data, function (index, data) {
            htmlTbody += '<tr>';
            htmlTbody += '<td>';//Origen
            htmlTbody += '<input type="hidden" id="historic[' + index + '].Cat_ArticleId" name="historic[' + index + '].Cat_ArticleId" class="form-control " data-articleid=""  value="' + data.Cat_ArticleId + '">';

            htmlTbody += '<input type="hidden" id="historic[' + index + '].HazardousMaterial" name="historic[' + index + '].HazardousMaterial" class="form-control " data-hazardousmaterial=""  value="' + data.HazardousMaterial + '">';
            if (data.HazardousMaterialId === null || data.HazardousMaterialId === "null") {
                htmlTbody += '<input type="hidden" id="historic[' + index + '].HazardousMaterialId" name="historic[' + index + '].HazardousMaterialId" class="form-control " data-hazardousmaterialid=""  value="">';
            } else {
                htmlTbody += '<input type="hidden" id="historic[' + index + '].HazardousMaterialId" name="historic[' + index + '].HazardousMaterialId" class="form-control " data-hazardousmaterialid=""  value="' + data.HazardousMaterialId + '">';
            }

            htmlTbody += '<input type="hidden" id="historic[' + index + '].HazardousMaterial_Description" name="historic[' + index + '].HazardousMaterial_Description" class="form-control " data-hazardousmaterialdescription=""  value="' + data.HazardousMaterial_Code + "  " + data.HazardousMaterial_Description + '">';

            htmlTbody += '<input type="hidden" id="historic[' + index + '].PackagingType_Description" name="historic[' + index + '].PackagingType_Description" class="form-control " data-packagingtypedescription=""  value="' + data.PackagingType_Code + "  " + data.PackagingType_Description + '">';

            if (data.Sys_SAT_CPorte_PackagingTypeId === null || data.Sys_SAT_CPorte_PackagingTypeId === 'null') {
                htmlTbody += '<input type="hidden" id="historic[' + index + '].PackagingTypeId" name="historic[' + index + '].PackagingTypeId" class="form-control " data-packagingtypeid=""  value="">';
            } else {
                htmlTbody += '<input type="hidden" id="historic[' + index + '].PackagingTypeId" name="historic[' + index + '].PackagingTypeId" class="form-control " data-packagingtypeid=""  value="' + data.Sys_SAT_CPorte_PackagingTypeId + '">';
            }

            htmlTbody += '<select class="originSelect comboBox form-control" id="historic[' + index + '].Origin" name="historic[' + index + '].Origin" data-origin="" >';
            htmlTbody += '<option value = ""> ' + labels.select + '</option>'
            $.each(originsArray, function (i, val) {
                if (val._warehouseid !== "" && val._warehouseid !== null && val._warehouseid !== undefined) {
                    if (data.Origin === parseInt(val._warehouseid))
                        htmlTbody += '<option selected="selected" value = "' + val._IDLocation + '">' + val._IDLocation + '</option>'
                    else
                        htmlTbody += '<option value = "' + val._IDLocation + '">' + val._IDLocation + '</option>'
                } else
                    htmlTbody += '<option value = "' + val._IDLocation + '">' + val._IDLocation + '</option>'
            });

            htmlTbody += '</select>';
            htmlTbody += '</td>';

            htmlTbody += '<td>';//Destino
            htmlTbody += '<select class="destinationSelect  comboBox form-control" id="historic[' + index + '].Destination" name="historic[' + index + '].Destination" data-destination="" >';
            htmlTbody += '<option value = "">' + labels.select + '</option>'
            $.each(destinationArray, function (i, val) {

                if (val._warehouseid !== "" && val._warehouseid !== null && val._warehouseid !== undefined) {
                    if (data.Destination === parseInt(val._warehouseid))
                        htmlTbody += '<option selected="selected" value = "' + val._IDLocation + '">' + val._IDLocation + '</option>'
                    else
                        htmlTbody += '<option value = "' + val._IDLocation + '"> ' + val._IDLocation + '</option>'
                } else
                    htmlTbody += '<option value = "' + val._IDLocation + '"> ' + val._IDLocation + '</option>'
            });

            htmlTbody += '</select >';
            htmlTbody += '</td>'

            htmlTbody += '<td>';
            htmlTbody += '<span>' + data.PrefixTransfer + data.Folio + '</span>'
            htmlTbody += '<input type="hidden" id="historic[' + index + '].Folio" name="historic[' + index + '].Folio" class="form-control " data-folio=""  value="' + data.PrefixTransfer + data.Folio + '">';
            htmlTbody += '</td>';
            htmlTbody += '<td>';
            htmlTbody += '<span>' + data.SAT_ProdServ_Key + '</span>'
            htmlTbody += '<input type="hidden" id="historic[' + index + '].BienesATransportar" name="historic[' + index + '].BienesATransportar" class="form-control " data-bienesatransportar=""  value="' + data.SAT_ProdServ_Key + '">';
            htmlTbody += '</td>';
            htmlTbody += '<td>';
            htmlTbody += '<textarea cols="2" rows="2" id="historic[' + index + '].Descripcion" name="historic[' + index + '].Descripcion" class="form-control " data-descripcion="">' + data.ItemName + '</textarea>'
            htmlTbody += '</td>';
            htmlTbody += '<td>';
            htmlTbody += '<select class="unitMeasurement comboBox form-control" id="historic[' + index + '].UnitOfMeasureId" name="historic[' + index + '].UnitOfMeasureId" data-unitmeasurementid="" >';
            htmlTbody += '<option value = ""> ' + labels.select + '</option>'
            $.each(DataValues.UnitOfMeasure, function (i, val) {

                if (data.UnitOfMeasureId === parseInt(val.Value))
                    htmlTbody += '<option selected="selected" value = "' + val.Value + '">' + val.Text + '</option>'
                else
                    htmlTbody += '<option  value = "' + val.Value + '">' + val.Text + '</option>'

            });

            htmlTbody += '</select>';

            htmlTbody += '</td>';
            htmlTbody += '<td>';

            htmlTbody += '<input type="number" id="historic[' + index + '].Movement" name="historic[' + index + '].Movement" class="form-control numeric" min="1" data-movement=""  value="' + data.Movement + '">';
            htmlTbody += '</td>';
            htmlTbody += '<td>';

            htmlTbody += '<input type="number" id="historic[' + index + '].WeightKg" name="historic[' + index + '].WeightKg" class="form-control numeric" min="1" data-weightkg=""  value="' + data.WeightKg + '">';
            htmlTbody += '</td>';

            htmlTbody += '<td style="text-align:center;">';
            htmlTbody += '<input type="checkbox" id="historic[' + index + '].Transport" name="historic[' + index + '].Transport"  class="form-check-input " data-transport="" value="true"  />';
            htmlTbody += '</td>';
            htmlTbody += '</tr>';
        });

        let tbody = $('#dtHistoricMovements tbody');
        tbody.html('');
        $(htmlTbody).appendTo(tbody);
        comboBox();
        numeric();
        $('#modalGoodsHistoricMovements').appendTo('body').modal('show');

        hideLoading();
    });
}
function addGoodsHistoric() {
    let trs = $('#dtHistoricMovements tbody tr');

    let trGoods = $('#dtGoods tbody tr');
    let validarRepetidos = false;

    if (trGoods.length > 1)
        validarRepetidos = true;

    let foliosNoAgregados = "";
    let indexGral = trGoods.length;
    $.each(trs, function (index, cell) {

        let _add = $(cell).find('input[data-transport]').is(':checked');



        if (_add) {
            let _folioTransferencia = $(cell).find('input[data-folio]').val();

            let addValid = true;
            if (validarRepetidos === true) {
                $.each(trGoods, function (i, cellGood) {

                    let folio = $(cellGood).find('input[data-inputextra]').val();
                    if (_folioTransferencia === folio) {
                        addValid = false;
                        foliosNoAgregados += folio + ", ";
                    }

                });
            }

            let BienesTransp = $(cell).find('input[data-bienesatransportar]').val();
            let Descripcion = $(cell).find('textarea[data-descripcion]').val();
            let Cantidad = $(cell).find('input[data-movement]').val();
            let UnitOfMeasureId = $(cell).find('select[data-unitmeasurementid]').val();
            let UnitOfMeasureName = $(cell).find('select[data-unitmeasurementid]  option:selected').html(); //$('#UnitOfMeasureId option:selected').html();
            if (UnitOfMeasureId === "" || UnitOfMeasureId === undefined || UnitOfMeasureId == null) {
                UnitOfMeasureName = "";
            }

            if (addValid) {

                let articleid = $(cell).find('input[data-articleid]').val();
                let Dimensiones = "";
                let Peso_Kg = $(cell).find('input[data-weightkg]').val();

                let MaterialPeligroso = $(cell).find('input[data-hazardousmaterial]').val();
                let MaterialPeligrosoId = $(cell).find('input[data-hazardousmaterialid]').val();
                let CveMaterialPeligroso = $(cell).find('input[data-hazardousmaterialdescription]').val();


                let TipoEmbalajeId = $(cell).find('input[data-packagingtypeid]').val();
                let TipoEmbalajeName = $(cell).find('input[data-packagingtypedescription]').val();
                let DescripEmbalaje = "";
                let CurrencyId = "";
                let CurrencyName = "";


                let ValorMercancia = "";
                let FraccionArancelaria = "";
                let UUIDComercioExt = "";
                let Pedimentos = "";

                let locationsData = [];
                let _origin = $(cell).find('select[data-origin]').val();
                let _destination = $(cell).find('select[data-destination]').val();

                let location = {
                    "origin": _origin,
                    "destination": _destination,
                    "quantity": Cantidad
                };
                locationsData.push(location);


                let tbody = $('#dtGoods tbody');
                let index = tbody.children().length;

                let html = goodsHtmlAdd(
                    //index,
                    indexGral,
                    BienesTransp,
                    Descripcion,
                    Cantidad,
                    UnitOfMeasureId,
                    UnitOfMeasureName,
                    Dimensiones,
                    Peso_Kg,
                    MaterialPeligroso,
                    MaterialPeligrosoId,
                    CveMaterialPeligroso,
                    TipoEmbalajeId,
                    TipoEmbalajeName,
                    DescripEmbalaje,
                    CurrencyId,
                    CurrencyName,
                    ValorMercancia,
                    FraccionArancelaria,
                    UUIDComercioExt,
                    locationsData,
                    Pedimentos,
                    articleid,
                    _folioTransferencia
                );

                $(html).appendTo(tbody)
                $('.btnDeleteGoods').click(deteleGoodsTb);
                ///$('.btnEditGoods').click(editGoods);
                $('#chekAll').prop('checked', false);

               
                $('.pesokg').change(calcularPesoBrutoTotal);
                calcularPesoBrutoTotal();

                indexGral += 1;


            }
        }

    });

    if (foliosNoAgregados !== "") {
        alertModal(labels.error, "Los folios " + foliosNoAgregados + ", No se agregaron, ya existen en la tabla de productos", 'fa fa-times-circle');

    }
    calcularPesoBrutoTotal();

    $('#modalGoodsHistoricMovements').appendTo('body').modal('hide');

}

function chekAllChange() {

    let selectAll = $('#chekAll').is(':checked');
    let trs = $('#dtHistoricMovements tbody tr');
    $.each(trs, function (index, cell) {
        if (selectAll === true)
            $(cell).find('input[data-transport]').prop('checked', true);
        else
            $(cell).find('input[data-transport]').prop('checked', false);
    });


}

function withCartaPorteChange() {
    var withCartaPorte = $('input[name="WithCartaPorte"]:checked').val();

    if (withCartaPorte === 'true' || withCartaPorte === 'True' || withCartaPorte === true)
        $('.cPorteInput').show('slow');
    else
        $('.cPorteInput').hide('slow');

}

function invoiceChage() {
    let invoiceId = $('#InvoiceId').val();

    if (invoiceId === null || invoiceId === "" || invoiceId === undefined)
        return;

    if (ids.InvoiceId !== "")
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetInvoiceData
        , method: 'POST'
        , data: {
            InvoiceId: invoiceId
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
            hideLoading();
            return;
        }

        $.each(data.listOrigins, function (i, Origin) {
            addLocationAuto(Origin);
        });
        addLocationAuto(data.Destination);
        $('.btnDeleteLocation').click(deteleLocationTb);
        $('.btnEditLocation').click(editLocation);
        datepickerToday();

        let tbody = $('#dtGoods tbody');
        let index = tbody.children().length;
        let htmlBodyGoods = "";
        $.each(data.Goods, function (i, goods) {
            htmlBodyGoods += addGoodsAuto(goods, index);
            index++;
        });

        $(htmlBodyGoods).appendTo(tbody);
        $('.btnDeleteGoods').click(deteleGoodsTb);
        //$('.btnEditGoods').click(editGoods);
        $('.pesokg').change(calcularPesoBrutoTotal);
        calcularPesoBrutoTotal();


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

function addLocationAuto(OrigenDestino) {
    let _TypeLocation = OrigenDestino.TipoUbicacion;
    let _TypeLocationText = "";
    if (_TypeLocation === "0" || _TypeLocation === 0) {
        _TypeLocationText = labels.Origin;
    }
    else {
        _TypeLocationText = labels.Destiny;
    }

    let TypeLocation = _TypeLocation;
    let TypeLocationText = _TypeLocationText;

    let IDLocation = OrigenDestino.ID_Ubicacion;
    let RFC = OrigenDestino.RFC_RemitenteDestinatario;
    let Name = OrigenDestino.NombreRemitenteDestinatario
    let numRegIdTrib = "";
    let ResidenciaFiscal = "";
    let RecidenciaFiscalName = "";

    if (ResidenciaFiscal === "" || ResidenciaFiscal === undefined || ResidenciaFiscal == null) {
        RecidenciaFiscalName = "";
    }
    let FechaHoraSalidaLlegada = OrigenDestino._FechaHora_SalidaLlegada;
    let DistanciaRecorrida = OrigenDestino.DistanciaRecorrida;
    let Street = OrigenDestino.Street;
    let OutdoorNumber = OrigenDestino.OutdoorNumber;
    let InteriorNumber = "";
    let Colony = "";
    let CountryId = OrigenDestino.CountryId;
    let CountryName = OrigenDestino.Country;

    let StateId = OrigenDestino.StateId;
    let StateName = OrigenDestino.State;

    let CityId = OrigenDestino.CityId;
    let CityName = OrigenDestino.City;

    let PostalCode = OrigenDestino.PostalCode;

    let warehouseId = "";
    let warehouseCode = "";
    let tbody = $('#dtLocations tbody');

    let index = tbody.children().length;

    let html = locationsHtmlAdd(
        index,
        TypeLocation,
        TypeLocationText,
        IDLocation,
        RFC,
        Name,
        numRegIdTrib,
        ResidenciaFiscal,
        RecidenciaFiscalName,
        FechaHoraSalidaLlegada,
        DistanciaRecorrida,
        Street,
        OutdoorNumber,
        InteriorNumber,
        Colony,
        CountryId,
        CountryName,
        StateId,
        StateName,
        CityId,
        CityName,
        PostalCode,
        warehouseId,
        warehouseCode,
        false
    );

    $(html).appendTo(tbody);

}

function addGoodsAuto(goods, index) {

    let MaterialPeligroso = goods.MaterialPeligroso;

    let BienesTransp = goods.BienesTransp;
    let Descripcion = goods.Descripcion;
    let Cantidad = goods.Cantidad;
    let UnitOfMeasureId = goods.UnitOfMeasureId;
    let UnitOfMeasureName = goods.UnitOfMeasure;


    let Dimensiones = "";
    let Peso_Kg = goods.Peso_Kg;


    let MaterialPeligrosoId = "";
    if (goods.MaterialPeligrosoId !== null && goods.MaterialPeligrosoId !== "null" && goods.MaterialPeligrosoId !== undefined)
        MaterialPeligrosoId = goods.MaterialPeligrosoId;

    let CveMaterialPeligroso = goods.CveMaterialPeligroso;


    let TipoEmbalajeId = "";

    if (goods.TipoEmbalajeId !== "null" && goods.TipoEmbalajeId !== null && goods.TipoEmbalajeId !== undefined)
        TipoEmbalajeId = goods.TipoEmbalajeId;

    let TipoEmbalajeName = goods.TipoEmbalaje;

    let DescripEmbalaje = "";
    let CurrencyId = "";
    let CurrencyName = ""


    let ValorMercancia = "";
    let FraccionArancelaria = "";
    let UUIDComercioExt = "";
    let Pedimentos = goods.Pedimentos;
    let ItemId = goods.Cat_ArticleId;

    let locationsData = [];

    $.each(goods.Lst_QuantityTransportedVM, function (i, row) {

        let _origin = row.IDOrigen;
        let _destination = row.IDDestino;
        let _quantity = row.Quantity;

        let location = {
            "origin": _origin,
            "destination": _destination,
            "quantity": _quantity
        };
        locationsData.push(location);
    });


    let html = goodsHtmlAdd(
        index,
        BienesTransp,
        Descripcion,
        Cantidad,
        UnitOfMeasureId,
        UnitOfMeasureName,
        Dimensiones,
        Peso_Kg,
        MaterialPeligroso,
        MaterialPeligrosoId,
        CveMaterialPeligroso,
        TipoEmbalajeId,
        TipoEmbalajeName,
        DescripEmbalaje,
        CurrencyId,
        CurrencyName,
        ValorMercancia,
        FraccionArancelaria,
        UUIDComercioExt,
        locationsData,
        Pedimentos,
        ItemId,
        "",
        false
    );
    return html;

}

function articleChange() {

    

    let goodsAction = $('#goodsAction').val();
    if (goodsAction==='edit')
        return;


    let ArticleId = $('#ArticleId').val();
    if (ArticleId === null || ArticleId === "" || ArticleId === undefined)
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetDataItem
        , method: 'POST'
        , data: {
            ItemId: ArticleId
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

        console.warn(data);
        $('#BienesTransp').val(data.SAT_ProdServ_Key);
        $('#Descripcion').val(data.Name);
        $('#UnitOfMeasureId').val(data.UnitOfMeasureId).change();

        if (data.HazardousMaterial === true)
            document.getElementById("MaterialPeligrosoYes").checked = true;
        else
            document.getElementById("MaterialPeligrosoNo").checked = true;
        $('#CveMaterialPeligroso').val(data.HazardousMaterialId);
        $('#TipoEmbalajeId').val(data.PackagingTypeId);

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
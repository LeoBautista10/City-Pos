'use strict';




$(start);

let tempItemFound = '';
let foundItemInIndex = -1;


function start() {

    $('#Group').change(changeGroup);
    $('#SubGroup').change(changeSubGroup);

    $('#btnSave').disabled = true;


    //$('#btnSaveSerie').change(saveSerie);


    switch (parseInt(dataValues.day)) {

        case 1:
            search();
            $("#GroupDays").val('1').change();


            break;
        case 2:
            $("#GroupDays").val('2').change();

            break;
        case 3:
            $("#GroupDays").val('3').change();

            break;
        case 4:
            $("#GroupDays").val('4').change();

            break;
        case 5:
            $("#GroupDays").val('5').change();

            break;
        case 6:
            $("#GroupDays").val('6').change();

            break;
        case 7:
            $("#GroupDays").val('7').change();

            break;
        case 8:
            $("#GroupDays").val('8').change();

            break;
        case 9:


            break;

        default:
            break;

    }

    DataSuggestions();

}


function saveSerie() {


    var serieValue = $('#Serie').val(); /// serie
    var itemIdValue = $('#Item_Id').val(); /// id del item
    if (itemIdValue == null || itemIdValue === '') {
        document.getElementById('spanItem').classList.remove('no-display');
        return;
    }

    var WarehouseId = dataValues.WarehouseId;
    var InventoryId = dataValues.Inventory;


    console.log('Serie:', serieValue);
    console.log('Item ID:', itemIdValue)


    console.log('Warehouse :', WarehouseId);
    console.log('Inventory :', InventoryId)

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.SaveSerie
        , method: 'POST'
        , cache: false
        , data: { WarehouseId: WarehouseId, InventoryId: InventoryId, CodeItem: itemIdValue, Serie: serieValue }
    });


    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }



        let Group1 = data.Grupo1;
        let Group2 = data.Grupo2;
        let Group3 = data.Grupo3;
        let Code = data.Code;
        let ItenName = data.ItenName;
        let ItemDescription = data.ItemDescription;
        let Quantity = data.Quantity;
        let Price = data.Price;
        let Serie = data.ItemSerie;
        let Group1Id = data.Grupo1Id;
        let Group2Id = data.Grupo2Id;
        let Group3Id = data.Grupo3Id;
        let LotItemFolio = data.LotItemFolio;
        let WarehouseItemId = data.WarehouseItemId;
        let IsSerie = data.IsSerie;

        var tbody = $('#dtControlS>tbody');
        var index = tbody.children().length;
        var html = itemRowHtml(
            index,
            Group1,
            Group2,
            Group3,
            Code,
            ItenName,
            ItemDescription,
            Quantity,
            Price,
            Serie,
            Group1Id,
            Group2Id,
            Group3Id,
            LotItemFolio,
            WarehouseItemId,
            IsSerie
        );
        $(html).appendTo(tbody);
        $('#pvItemSerialized').appendTo('body').modal('hide');
        $("#scanner").focus();
        countedRowsInexistentes++;

        $('#btnSave').prop('disabled', false);
        console.log(countedRowsInexistentes)
        hideLoading();



    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });



}


function search() {
    $('#divTableAudit').html('');


    var group = $('#Group').val();
    var subGroup = $('#SubGroup').val();
    var thirdGroup = $('#ThirdGroup').val();

    //var ShowDetail = $('input[name="ShowDetail"]:checked').val();

    var model = {
        Inventory: dataValues.Inventory,
        Group: group,
        SubGroup: subGroup,
        ThirdGroup: thirdGroup
        //, ShowDetail: ShowDetail// === 'True' ? 1 : 0
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetControlDesk
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#divTableAudit').html(data);
        $(".bootstrapTable").bootstrapTable();
        //filterTable();
        hideLoading();

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function changeGroup() {
    $('#SubGroup').html('');
    var group = $('#Group').val();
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
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#SubGroup').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#SubGroup').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.subgroup !== '0')
            $('#SubGroup').val(dataValues.subgroup).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}



function changeSubGroup() {
    $('#ThirdGroup').html('');
    var group = $('#SubGroup').val();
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
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#ThirdGroup').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#ThirdGroup').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.subgroup !== '0')
            $('#ThirdGroup').val(dataValues.subgroup).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}



$(document).ready(function () {
    $("#btnSearch").click(function () {

        var grupo1Select = $("#Group").val();
        var grupo2Select = $("#SubGroup").val();
        var grupo3Select = $("#ThirdGroup").val();
        var semaforoId = $("#SemaforoId").val();

        $("tr:not(:first)").hide();

        // Mostrar todas las filas si no hay filtros aplicados
        if ((grupo1Select === "" || grupo1Select === undefined || grupo1Select === null) &&
            (grupo2Select === "" || grupo2Select === undefined || grupo2Select === null) &&
            (grupo3Select === "" || grupo3Select === undefined || grupo3Select === null) &&
            (semaforoId === "" || semaforoId === null || semaforoId === undefined)) {
            $("tr").show();
            return;
        }

        // Filtrar por semáforo
        if (semaforoId !== '' && semaforoId !== undefined && semaforoId !== null && (grupo1Select === "" || grupo1Select === null) && (grupo2Select === "" || grupo2Select === null) && (grupo3Select === "" || grupo3Select === null)) {
            $("tr[data-semaforoid='" + semaforoId + "']").show();
            return;
        }

        // Filtrar por grupo1
        if (grupo1Select !== "" && (grupo2Select === "" || grupo2Select === null) && (grupo3Select === "" || grupo3Select === null)) {
            if (semaforoId !== '' && semaforoId !== undefined) {
                $("tr[data-groupid='" + grupo1Select + "'][data-semaforoid='" + semaforoId + "']").show();
            } else {
                $("tr[data-groupid='" + grupo1Select + "']").show();
            }
            return;
        }

        // Filtrar por grupo2
        if (grupo1Select !== "" && grupo2Select !== "" && (grupo3Select === "" || grupo3Select === null)) {
            if (semaforoId !== '' && semaforoId !== undefined) {
                $("tr[data-filterGroup2='" + grupo2Select + "'][data-semaforoid='" + semaforoId + "']").show();
            } else {
                $("tr[data-filterGroup2='" + grupo2Select + "']").show();
            }
            return;
        }

        // Filtrar por grupo3
        if (grupo1Select !== "" && grupo2Select !== "" && grupo3Select !== "") {
            if (semaforoId !== '' && semaforoId !== undefined) {
                $("tr[data-filterGroup3='" + grupo3Select + "'][data-semaforoid='" + semaforoId + "']").show();
            } else {
                $("tr[data-filterGroup3='" + grupo3Select + "']").show();
            }
            return;
        }
    });
});




var countedRows = [];
var countedRowsInexistentes = 0;
var found = false;
$(document).ready(function () {
    $(document).ready(function () {



        $('#btnSerie').click(clean);
        $('#btnClave').click(clean);
        $('#btnScanner').click(clean);


        let scanTimeout;
        
        $("#scanner").on("input", function () {
            clearTimeout(scanTimeout); // Cancelamos si hay nueva entrada

            scanTimeout = setTimeout(() => {
                let CodeItem = $(this).val().toLowerCase().replace("plows", "").trim().substring(0, 18);

                if (CodeItem === '' || CodeItem == null) return;

                if (CodeItem.length <= 1) {
                    $("#dtControlS tbody tr").removeClass("row-hidden");
                    return;
                }
               
                if (CodeItem.length >= 8) {
                    searchSerie(CodeItem)
                } else { searchItem(CodeItem) }
             



                if (!found) {
                    //Swal.fire({
                    //    icon: "warning",
                    //    title: "Artículo no encontrado",
                    //    html: "¿Desea Buscar, Guardar y Contar el Artículo en esta Auditoría?",
                    //    showConfirmButton: true,
                    //    showDenyButton: true,
                    //    focusConfirm: true,
                    //    allowOutsideClick: false,
                    //}).then((result) => {
                    //    if (result.isConfirmed) {
                    //        CodeItem.length >= 8 ? searchSerie(CodeItem) : searchItem(CodeItem);
                    //        $('#btnCloseInventory').prop('disabled', true);
                    //        setTimeout(() => {
                    //            //$rows.removeClass("row-hidden");
                    //            clean();
                    //            $("#scanner").focus();
                    //        }, 500);
                    //    } else {
                    //        //$rows.removeClass("row-hidden");
                    //        clean();
                    //        $("#scanner").focus();
                    //    }
                    //});


                   
                    let itemFound = 0;
                    let $rows = $("#dtControlS tbody tr");
                    $rows.addClass("row-hidden");

                    $rows.each(function () {
                        const $row = $(this);
                        const code = $row.find("td:eq(3)").text().trim().toLowerCase();
                        const serie = $row.find("td:eq(7)").text().trim().toLowerCase();
                        const Description = $row.find("td:eq(5)").text().trim().toLowerCase();
                        const serieMatch = serie.split(',').some(s => s.slice(0, 18) === CodeItem);
                        const IsSerie = $row.find('input[name="IsSerie"]').val() === 'true';

                        if (code === CodeItem || serieMatch) {
                            //found = true;
                            itemFound++;

                            const nombreIndice = $row.find("td:eq(4)").text().trim();
                            const StockIndice = $row.find("td:eq(8)").text().trim();
                            tempItemFound = $row.find("td:eq(3)");

                            if (itemFound > 1 && IsSerie) {
                                Swal.fire({
                                    icon: "warning",
                                    title: "Oops...",
                                    html: "Código serializado duplicado.",
                                    timer: 2000,
                                    didClose: () => {
                                        clean();
                                        $rows.removeClass("row-hidden");
                                        $("#scanner").focus();
                                    }
                                });
                                return false;
                            }

                            $('#Quantity').val(1).trigger('keydown', { isSerie: true });

                            const RegistroCantidad = $row.find("td:eq(9)").text().trim().toLowerCase();

                            $("#Article").val(nombreIndice + "  /   Descripción: " + Description + "  /    Stock " + StockIndice + "  /   Serie " + serie + "  /   Registro de Cantidad: " + RegistroCantidad);



                            $row.removeClass("row-hidden");

                            //clean();
                            $("#scanner").focus();
                            return false;
                        }
                    });
                  
                    
                    //CodeItem.length >= 8 ? searchSerie(CodeItem) : searchItem(CodeItem);

                }
                console.log(found)

            }, 200); // Espera 200ms sin teclear
        });

    
        $("#search").on("keyup change", function (e) {
            var keyCode = e.keyCode || e.which;
            if (keyCode === 13 || keyCode === 9 || e.type === 'change') {
                e.preventDefault();
                var CodeItem = $(this).val().toLowerCase();
                CodeItem = CodeItem.replace("plows", "").trim().substring(0, 18);

                if (CodeItem === '' || CodeItem == null) return;

                if (CodeItem.length === 1) {
                    $("#dtControlS tbody tr").show();
                    return;
                }

                if (CodeItem.length >= 8) {
                    searchSerie(CodeItem)
                } else { searchItem(CodeItem) }


                if (CodeItem !== '') {
                    //var found = false;
                  



                    // Si no se encuentra el código llama a searchItem
                    if (!found) {
                        //Swal.fire({
                        //    icon: "warning",
                        //    title: "Articulo no encontrado",
                        //    html: "¿Desea Buscar, Guardar y Contar el Artículo en esta Auditoría?",
                        //    //timer: 5000,
                        //    showConfirmButton: true,
                        //    showDenyButton: true,
                        //    showCancelButton: false,
                        //    cancelButtonText: labels.Cancel,
                        //    focusConfirm: true,
                        //    allowOutsideClick: false,
                        //}).then((result) => {
                        //    if (result.isConfirmed) {

                        //        if (CodeItem.length >= 8) {
                        //            ///busqueda de serie
                        //            searchSerie(CodeItem)
                        //        } else {
                        //            ///busqueda de articulo
                        //            searchItem(CodeItem);
                        //        }

                        //        $('#btnCloseInventory').prop('disabled', true);
                        //        setTimeout(function () {
                        //            $("#dtControlS tbody tr").show();
                        //            clean();
                        //        }, 1000);
                        //    }

                        //});


                        var ItemFound = 0;
                        $("#dtControlS tbody tr").each(function (index, trs) {
                            var rowText = $(this).text().toLowerCase();
                            var code = $(this).find("td:eq(3)").text().trim().toLowerCase();
                            var serie = $(this).find("td:eq(7)").text().trim().toLowerCase();
                            const Description = $(this).find("td:eq(5)").text().trim().toLowerCase();
                            var serieArray = serie.split(',');


                            //var serieMatch = serieArray.some(function (serieItem) {
                            //    return serieItem.trim().includes(CodeItem);
                            //});




                            var serieMatch = serieArray.some(function (serieItem) {
                                // Obtener los primeros 18 caracteres de CodeItem

                                var serieItemPrefix = serieItem.slice(0, 18);

                                return serieItemPrefix === CodeItem;
                            });



                            //if ((rowText.indexOf(CodeItem) !== -1) &&

                            //    (
                            //        //code.startsWith(CodeItem) ||
                            //    (//code.startsWith(CodeItem)
                            //        code === CodeItem  || serieMatch)
                            //    )
                            //)
                            if (rowText.indexOf(CodeItem) !== -1 && (code === CodeItem || serieMatch)) {

                                found = true;
                                ItemFound += 1;
                                foundItemInIndex = index;
                                console.log(rowText)
                                var nombreIndice = $(this).find("td:eq(4)").text().trim();
                                const StockIndice = $(this).find("td:eq(8)").text().trim();
                                let rowAffected = $(this).find("td:eq(3)");
                                let td_count = $(this).find('td.td_count').text();
                                var IsSerie = $(this).find('input[name="IsSerie"]').val();
                                //if (IsSerie === 'true') {

                                //    $('#Quantity').val(1);
                                //    $('#Quantity').focus();
                                //}

                                if (rowAffected != null && rowAffected !== undefined) {
                                    tempItemFound = rowAffected;
                                }
                                if (ItemFound > 1 && IsSerie === 'true') {
                                    Swal.fire({
                                        icon: "warning",
                                        title: "Oops...",
                                        html: "Código serializado, ingrese su serie.",
                                        timer: 2000,
                                        timerProgressBar: true,
                                        didClose: () => {
                                            clean();
                                            $("#dtControlS tbody tr").show();
                                        }
                                    });
                                    return
                                }

                                if (IsSerie === 'false') {
                                    $('#Quantity').focus();
                                    //$("#dtControlS tbody tr").hide(); // Hide all rows first
                                    $(this).show();
                                    const RegistroCantidad = $(this).find("td:eq(9)").text().trim().toLowerCase();

                                    $("#Article").val(nombreIndice + "  /   Descripción: " + Description + "  /    Stock " + StockIndice + "  /   Serie " + serie + "  /   Registro de Cantidad: " + RegistroCantidad);
                                    return false;
                                }



                                if (IsSerie === 'true') {
                                    $('#Quantity').val(1).trigger('keydown', { isSerie: true });
                                    $(this).show();
                                    const RegistroCantidad = $(this).find("td:eq(9)").text().trim().toLowerCase();

                                    $("#Article").val(nombreIndice + "  /   Descripción: " + Description + "  /    Stock " + StockIndice + "  /   Serie " + serie + "  /   Registro de Cantidad: " + RegistroCantidad);
                                    setTimeout(function () {
                                        // $("#dtControlS tbody tr").hide();
                                        $(this).show();
                                        clean();
                                    }, 1000);
                                    return;
                                }
                            } else {
                                //$(this).hide();
                            }
                        });


                    }
                } else {
                   // $("#dtControlS tbody tr").show();
                }
            }
        });



        $("#BySerie").on("keyup change", function (e) {
            var keyCode = e.keyCode || e.which;
            if (keyCode === 13 || keyCode === 9 || e.type === 'change') {
                e.preventDefault();
                var CodeItem = $(this).val().toLowerCase();
                CodeItem = CodeItem.replace("plows", "");

                if (CodeItem !== '') {
                    var found = false;
                    var ItemFound = 0;
                    $("#dtControlS tbody tr").each(function (index, trs) {
                        var rowText = $(this).text().toLowerCase();
                        //var code = $(this).find("td:eq(3)").text().trim().toLowerCase();
                        var serie = $(this).find("td:eq(7)").text().trim().toLowerCase();

                        var serieArray = serie.split(',');

                        var serieMatch = serieArray.some(function (serieItem) {
                            serieItem = serieItem.trim();
                            return CodeItem.length >= 4 && serieItem.slice(-CodeItem.length) === CodeItem;
                        });

                        if ((serieMatch)) {
                            found = true;
                            ItemFound += 1;
                            foundItemInIndex = index;
                            console.log(rowText)
                            var nombreIndice = $(this).find("td:eq(3)").text().trim();
                            let rowAffected = $(this).find("td:eq(3)");
                            let td_count = $(this).find('td.td_count').text();
                            var IsSerie = $(this).find('input[name="IsSerie"]').val();
                            if (rowAffected != null && rowAffected !== undefined) {
                                tempItemFound = rowAffected;
                            }

                            if (ItemFound > 1 && IsSerie === 'true') {
                                Swal.fire({
                                    icon: "warning",
                                    title: "Oops...",
                                    html: "Código serializado, ingrese su serie.",
                                    timer: 2000,
                                    timerProgressBar: true,
                                    didClose: () => {
                                        clean();
                                        $("#dtControlS tbody tr").show();
                                    }
                                });
                                return
                            }

                            if (IsSerie === 'false') {
                                $('#Quantity').focus();
                            }



                            if (IsSerie === 'true') {

                                $(this).show();
                                $("#Article").val(nombreIndice);
                                setTimeout(function () {

                                    $("#dtControlS tbody tr").show();
                                    clean();
                                    $('#Quantity').val(1).trigger('keydown', { isSerie: true });
                                }, 1000);
                                return;
                            }
                        } else {
                            $(this).hide();
                        }
                    });

                    // Si no se encuentra el código llama a searchItem
                    if (!found) {
                        Swal.fire({
                            icon: "warning",
                            title: "Articulo no encontrado",
                            html: "IMEI NO LOCALIZABLE",
                            //timer: 5000,
                            showConfirmButton: true,
                            showCancelButton: false,
                            focusConfirm: true,
                            allowOutsideClick: false,
                        }).then((result) => {
                            $("#dtControlS tbody tr").show();
                            clean();
                        });
                    }
                } else {
                    $("#dtControlS tbody tr").show();
                }
            }
        });


        $("#Quantity").on("keydown", function (e, data) {
            var code = e.which || e.keyCode;
            let NewQuantity;

            if (data && data.isSerie) {
                NewQuantity = 1;
            } else {
                NewQuantity = $(this).val();
                if (code !== 8 && code !== 9 && code !== 13)
                    return;
            }

            $("#spanQuantityMore").addClass("no-display");


            $('#btnCloseInventory').prop('disabled', true);
            $('#btnSave').prop('disabled', false);


            if (NewQuantity === undefined || NewQuantity === '' || NewQuantity === null)
                return;

            NewQuantity = parseInt(NewQuantity);


          

            let tRow = tempItemFound.parent();
            let nombreIndice = tRow.find("td:eq(4)").text().trim();
            //let code = tRow.find("td:eq(3)").text().trim().toLowerCase();
            let serie = tRow.find("td:eq(7)").text().trim().toLowerCase();
            let Description = tRow.find("td:eq(5)").text().trim().toLowerCase();
            let RegistroCantidad = tRow.find("td:eq(9)").text().trim().toLowerCase();
            const StockIndice = tRow.find("td:eq(8)").text().trim();

         
            let tRowParent = tempItemFound.parent();
            //if ($("#hiddenNewQuantity").length === 0) {
            //    $('<input>').attr({
            //        type: 'hidden',
            //        id: 'hiddenNewQuantity',
            //        name: 'hiddenNewQuantity',
            //        value: NewQuantity
            //    }).appendTo(tRow);
            //} else {
            //    $("#hiddenNewQuantity").val(NewQuantity);
            //}
            if (tRow !== null && tRow !== undefined && tRow.length > 0) {

                var WHSItem = tRow[0].dataset['whsitem'];
                var WHSILottem = tRow[0].dataset['whslotitem'];
                let td_count = tRow.find('td.td_count').text();
                var IsSerie = tRow.find('input[name="IsSerie"]').val();

                if (IsSerie === 'true') {
                    if (NewQuantity > 1) {
                        $("#spanQuantityMore").removeClass("no-display");
                        return;
                    }
                }

                let tRowSobranteFaltante;
                let tRowTotal;
                let agrupador = tRowParent[0].dataset['agroupadorid'];
                let group = tRow[0].dataset['groupid'];
                let subgroup = tRow[0].dataset['subgroupid'];
                //let tRowChild = $('.child_' + agrupador);
                let missingMoney = 0;
                let spareMoney = 0;
                let excess = 0;
                let missing = 0;

                let tRowCountPre = $('.total-count-' + group + '-' + subgroup);
                if (group === '') {
                    tRowSobranteFaltante = $('.total-row-sobrantefaltanteSubgrupo-' + agrupador);
                    tRowTotal = $('.total-row-total-pagoSubgrupo-' + agrupador);
                } else {
                    tRowSobranteFaltante = $('.total-row-sobrantefaltanteGurpo-' + agrupador);
                    tRowTotal = $('.total-row-total-pagoGrupo-' + agrupador);
                }


                let lastPriceText = $(tRow).find('td.td_UltimatePrice').text().replace(/[^\d.]/g, '');
                let lastPrice = parseFloat(lastPriceText);

                let stockText = $(tRow).find('td.td_CurrentQuantity').text().replace(/[^\d.]/g, '');
                let stock = parseFloat(stockText);

                if (NewQuantity === 1 && IsSerie === 'true' && parseInt(td_count) == 1) {




                    Swal.fire({
                        icon: "warning",
                        title: "Oops...",
                        html: "La serie ya fue contabilizada",
                        timer: 6000,
                        timerProgressBar: true,
                        showDenyButton: true,
                        denyButtonText: 'Regresar a 0',
                        showConfirmButton: true,
                        confirmButtonText: 'OK',
                    }).then((result) => {
                        if (result.isConfirmed || result.isDenied) {

                            clean();
                            $("#dtControlS tbody tr").show();

                            if (result.isDenied) {
                                console.log('Regresar a 0');

                                $(tRow).find('td.td_count').text(0);
                                $(tRow).find('td.td_Missing').html(stock);
                                $(tRow).find('td.td_Spare').html(0);

                                $(tRow).find('td.td_MissingMoney').html((stock * lastPrice).toFixed(2));
                                $(tRow).find('td.td_SpareMoney').html(0);

                                if (tRowSobranteFaltante !== null && tRowSobranteFaltante !== undefined) {
                                    let totalFaltente = $(tRowSobranteFaltante).find('td.tdFaltantes');
                                    let totalSobrante = $(tRowSobranteFaltante).find('td.td_sobrantes');

                                    totalFaltente.html("-$" + updateFaltantes(group, subgroup).toFixed(2));
                                    totalSobrante.html("$" + updateSobrante(group, subgroup).toFixed(2));

                                    var faltante = totalFaltente.text().replace(/\$/g, '').replace(/\s+/g, '');
                                    var sobrenate = totalSobrante.text().replace(/\$/g, '').replace(/\s+/g, '');

                                    let Totaltotal = $(tRowCountPre).find('td.tdTotalCount');
                                    var sums = sumCounts(group, subgroup);

                                    Totaltotal.html((sums));

                                    $("#dtControlS tbody tr").show();
                                }

                                if (tRowTotal !== null && tRowTotal !== undefined) {
                                    let Totaltotal = $(tRowTotal).find('td.tdTotal');

                                    let totalFaltante = -1 * parseFloat(faltante);
                                    let totalSobrante = parseFloat(sobrenate);
                                    Totaltotal.html("$" + (totalSobrante - totalFaltante).toFixed(2));
                                }

                                if (!countedRows.includes(tRow)) {
                                    let AddArray = false;
                                    let countedRowsJQuery = countedRows.map(function (element) {
                                        return $(element);
                                    });
                                    if (WHSItem !== null && WHSItem !== '' && WHSItem !== "") {
                                        countedRowsJQuery.forEach(function ($row) {

                                            var abcx = $row.data('whsitem');

                                            if (abcx === parseInt(WHSItem)) {
                                                AddArray = true;

                                            }
                                            console.log('Valor de data-whsitem:', abcx);
                                        });
                                    } else {
                                        countedRowsJQuery.forEach(function ($row) {

                                            var abcx = $row.data('whslotitem');

                                            if (abcx === parseInt(WHSILottem)) {
                                                AddArray = true;

                                            }
                                            console.log('Valor de data-whsitem:', abcx);
                                        });
                                    }



                                    if (AddArray === false) {
                                        countedRows.push(tRow);
                                    }
                                }
                                document.getElementById('btnSave').disabled = false;
                                updateStockBadge(tRow, 0, stock, 0)
                                
                            }
                        }
                    });
                    $("#Article").val(nombreIndice + "  /   Descripción: " + Description + "  /    Stock " + StockIndice + "  /   Serie " + serie + "  /   Registro de Cantidad: " + 0);

                    return

                }

                if (NewQuantity == 0) {
                    $(tRow).find('td.td_count').text(0);
                    $(tRow).find('td.td_Missing').html(stock);
                    $(tRow).find('td.td_Spare').html(0);

                    $(tRow).find('td.td_MissingMoney').html((stock * lastPrice).toFixed(2));
                    $(tRow).find('td.td_SpareMoney').html(0);
                    if (tRowSobranteFaltante !== null && tRowSobranteFaltante !== undefined) {
                        let totalFaltente = $(tRowSobranteFaltante).find('td.tdFaltantes');
                        let totalSobrante = $(tRowSobranteFaltante).find('td.td_sobrantes');



                        totalFaltente.html("-$" + updateFaltantes(group, subgroup).toFixed(2));
                        totalSobrante.html("$" + updateSobrante(group, subgroup).toFixed(2));

                        var faltante = totalFaltente.text().replace(/\$/g, '').replace(/\s+/g, '');
                        var sobrenate = totalSobrante.text().replace(/\$/g, '').replace(/\s+/g, '');

                        let Totaltotal = $(tRowCountPre).find('td.tdTotalCount');
                        var sums = sumCounts(group, subgroup)

                        Totaltotal.html((sums));

                        $("#dtControlS tbody tr").show();
                    }


                    if (tRowTotal !== null && tRowTotal !== undefined) {
                        let Totaltotal = $(tRowTotal).find('td.tdTotal');

                        let totalFaltante = -1 * parseFloat(faltante);
                        let totalSobrante = parseFloat(sobrenate);
                        Totaltotal.html("$" + (totalSobrante - totalFaltante).toFixed(2));
                    }

                    if (!countedRows.includes(tRow)) {
                        let AddArray = false;
                        let countedRowsJQuery = countedRows.map(function (element) {
                            return $(element);
                        });
                        if (WHSItem !== null && WHSItem !== '' && WHSItem !== "") {
                            countedRowsJQuery.forEach(function ($row) {

                                var abcx = $row.data('whsitem');

                                if (abcx === parseInt(WHSItem)) {
                                    AddArray = true;

                                }
                                console.log('Valor de data-whsitem:', abcx);
                            });
                        } else {
                            countedRowsJQuery.forEach(function ($row) {

                                var abcx = $row.data('whslotitem');

                                if (abcx === parseInt(WHSILottem)) {
                                    AddArray = true;

                                }
                                console.log('Valor de data-whsitem:', abcx);
                            });
                        }



                        if (AddArray === false) {
                            countedRows.push(tRow);
                        }
                    }
                    document.getElementById('btnSave').disabled = false;
                    updateStockBadge(tRow, 0, 1, NewQuantity)
                    
                    clean();
                    $("#Article").val(nombreIndice + "  /   Descripción: " + Description + "  /    Stock " + StockIndice + "  /   Serie " + serie + "  /   Registro de Cantidad: " + 0);
                    return;

                } else {

                    let td_count = $(tRow).find('td.td_count').text();

                    td_count = td_count.replace(/\s+/g, '');
                    if (td_count === '') {
                        td_count = 0;
                    } else {
                        td_count = parseInt(td_count);
                    }

                    var currentCount = td_count + NewQuantity;
                    $(tRow).find('td.td_count').html(currentCount);

                    missing = stock - currentCount;

                    if (missing < 0) {
                        excess = (missing * -1);
                        missing = 0;

                    }
                    if (td_count > stock) {
                        missingMoney = 0;
                    } else {
                        missingMoney = lastPrice * missing;
                    }





                }
                spareMoney = lastPrice * excess;
                $(tRow).find('td.td_Missing').html(missing);
                $(tRow).find('td.td_Spare').html(excess);

                $(tRow).find('td.td_MissingMoney').html(missingMoney.toFixed(2));
                $(tRow).find('td.td_SpareMoney').html(spareMoney.toFixed(2));




                if (dataValues.TypeInventory === '5') {

                    if (tRowCountPre !== null && tRowCountPre !== undefined) {
                        console.log("total preinventarios")
                        let Totaltotal = $(tRowCountPre).find('td.tdTotalCount');
                        var sums = sumCounts(group, subgroup)

                        Totaltotal.html((sums));
                    }



                }



                if (tRowSobranteFaltante !== null && tRowSobranteFaltante !== undefined) {
                    let totalFaltente = $(tRowSobranteFaltante).find('td.tdFaltantes');
                    let totalSobrante = $(tRowSobranteFaltante).find('td.td_sobrantes');
                    totalFaltente.html("-$" + updateFaltantes(group, subgroup).toFixed(2));
                    totalSobrante.html("$" + updateSobrante(group, subgroup).toFixed(2));

                    var faltante = totalFaltente.text().replace(/\$/g, '').replace(/\s+/g, '');
                    var sobrenate = totalSobrante.text().replace(/\$/g, '').replace(/\s+/g, '');

                }


                if (tRowTotal !== null && tRowTotal !== undefined) {
                    let Totaltotal = $(tRowTotal).find('td.tdTotal');

                    let totalFaltante = -1 * parseFloat(faltante);
                    let totalSobrante = parseFloat(sobrenate);
                    Totaltotal.html((totalSobrante - totalFaltante).toFixed(2));
                }
                clean();

                $("#scanner").focus();
                if (!countedRows.includes(tRow)) {
                    let AddArray = false;
                    let countedRowsJQuery = countedRows.map(function (element) {
                        return $(element);
                    });
                    if (WHSItem !== null && WHSItem !== '' && WHSItem !== "") {
                        countedRowsJQuery.forEach(function ($row) {

                            var abcx = $row.data('whsitem');

                            if (abcx === parseInt(WHSItem)) {
                                AddArray = true;

                            }
                            console.log('Valor de data-whsitem:', abcx);
                        });
                    } else {
                        countedRowsJQuery.forEach(function ($row) {

                            var abcx = $row.data('whslotitem');

                            if (abcx === parseInt(WHSILottem)) {
                                AddArray = true;

                            }
                            console.log('Valor de data-whsitem:', abcx);
                        });
                    }



                    if (AddArray === false) {
                        countedRows.push(tRow);
                    }
                }
                document.getElementById('btnSave').disabled = false;
                let conteo = $(tRow).find('td.td_count').text();
                $("#Article").val(nombreIndice + "  /   Descripción: " + Description + "  /    Stock " + StockIndice + "  /   Serie " + serie + "  /   Registro de Cantidad: " + currentCount);
                updateStockBadge(tRow, parseInt(conteo), stock, NewQuantity)
            }

        });
        $("#search, #Quantity").on("keydown", function (e) {
            var keyCode = e.keyCode || e.which;
            if (keyCode === 13 || keyCode === 9) {
                e.preventDefault();
            }
        });


        $('#btnAply').click(SaveDirect);
        function SaveDirect() {

            var NewQuantityConvertir = $("#Quantity").val();
            var NewQuantity = parseInt(NewQuantityConvertir);

            let tRow = tempItemFound.parent();
            let tRowParent = tempItemFound.parent();


            if (tRow !== null && tRow !== undefined && tRow.length > 0) {
                var WHSItem = tRow[0].dataset['whsitem'];
                var WHSILottem = tRow[0].dataset['whslotitem'];

                let td_count = tRow.find('td.td_count').text();
                var IsSerie = tRow.find('input[name="IsSerie"]').val();

                if (IsSerie === 'true') {
                    if (NewQuantity > 1) {
                        $("#spanQuantityMore").removeClass("no-display");
                        return;
                    }
                }


                let tRowSobranteFaltante;
                let tRowTotal;
                let agrupador = tRowParent[0].dataset['agroupadorid'];
                let group = tRow[0].dataset['groupid'];
                let subgroup = tRow[0].dataset['subgroupid'];
                //let tRowChild = $('.child_' + agrupador);
                let missingMoney = 0;
                let spareMoney = 0;
                let excess = 0;
                let missing = 0;
                tRowSobranteFaltante = $('.total-row-sobrantefaltanteGurpo-' + agrupador);

                if (tRowSobranteFaltante === null && tRowSobranteFaltante === undefined) {
                    tRowSobranteFaltante = $('.total-row-sobrantefaltanteSubgrupo-' + agrupador);
                }


                let tRowCountPre = $('.total-count-' + group + '-' + subgroup);
                tRowTotal = $('.total-row-total-pagoGrupo-' + agrupador);

                if (tRowTotal === null && tRowTotal === undefined) {
                    tRowTotal = $('.total-row-total-pagoSubgrupo' + agrupador);
                }

                let lastPriceText = $(tRow).find('td.td_UltimatePrice').text().replace(/[^\d.]/g, '');
                let lastPrice = parseFloat(lastPriceText);

                let stockText = $(tRow).find('td.td_CurrentQuantity').text().replace(/[^\d.]/g, '');
                let stock = parseFloat(stockText);


                if (NewQuantity === 1 && IsSerie === 'true' && parseInt(td_count) == 1) {




                    Swal.fire({
                        icon: "warning",
                        title: "Oops...",
                        html: "La serie ya fue contabilizada",
                        timer: 6000,
                        timerProgressBar: true,
                        showDenyButton: true,
                        denyButtonText: 'Regresar a 0',
                        showConfirmButton: true,
                        confirmButtonText: 'OK',
                    }).then((result) => {
                        if (result.isConfirmed || result.isDenied) {

                            clean();
                            $("#dtControlS tbody tr").show();

                            if (result.isDenied) {
                                console.log('Regresar a 0');

                                $(tRow).find('td.td_count').text(0);
                                $(tRow).find('td.td_Missing').html(stock);
                                $(tRow).find('td.td_Spare').html(0);

                                $(tRow).find('td.td_MissingMoney').html((stock * lastPrice).toFixed(2));
                                $(tRow).find('td.td_SpareMoney').html(0);

                                if (tRowSobranteFaltante !== null && tRowSobranteFaltante !== undefined) {
                                    let totalFaltente = $(tRowSobranteFaltante).find('td.tdFaltantes');
                                    let totalSobrante = $(tRowSobranteFaltante).find('td.td_sobrantes');

                                    totalFaltente.html("-$" + updateFaltantes(group, subgroup).toFixed(2));
                                    totalSobrante.html("$" + updateSobrante(group, subgroup).toFixed(2));

                                    var faltante = totalFaltente.text().replace(/\$/g, '').replace(/\s+/g, '');
                                    var sobrenate = totalSobrante.text().replace(/\$/g, '').replace(/\s+/g, '');

                                    let Totaltotal = $(tRowCountPre).find('td.tdTotalCount');
                                    var sums = sumCounts(group, subgroup);

                                    Totaltotal.html((sums));

                                    $("#dtControlS tbody tr").show();
                                }

                                if (tRowTotal !== null && tRowTotal !== undefined) {
                                    let Totaltotal = $(tRowTotal).find('td.tdTotal');

                                    let totalFaltante = -1 * parseFloat(faltante);
                                    let totalSobrante = parseFloat(sobrenate);
                                    Totaltotal.html("$" + (totalSobrante - totalFaltante).toFixed(2));
                                }

                                if (!countedRows.includes(tRow)) {
                                    let AddArray = false;
                                    let countedRowsJQuery = countedRows.map(function (element) {
                                        return $(element);
                                    });

                                    if (WHSItem !== null && WHSItem !== '' && WHSItem !== "") {
                                        countedRowsJQuery.forEach(function ($row) {

                                            var abcx = $row.data('whsitem');

                                            if (abcx === parseInt(WHSItem)) {
                                                AddArray = true;

                                            }
                                            console.log('Valor de data-whsitem:', abcx);
                                        });
                                    } else {
                                        countedRowsJQuery.forEach(function ($row) {

                                            var abcx = $row.data('whslotitem');

                                            if (abcx === parseInt(WHSILottem)) {
                                                AddArray = true;

                                            }
                                            console.log('Valor de data-whsitem:', abcx);
                                        });
                                    }



                                    if (AddArray === false) {
                                        countedRows.push(tRow);
                                    }
                                }
                                document.getElementById('btnSave').disabled = false;
                                updateStockBadge(tRow, 0, stock, 0)
                            }
                        }
                    });


                    return

                }



                if (NewQuantity == 0) {
                    $(tRow).find('td.td_count').text(0);
                    $(tRow).find('td.td_Missing').html(stock);
                    $(tRow).find('td.td_Spare').html(0);

                    $(tRow).find('td.td_MissingMoney').html((stock * lastPrice).toFixed(2));
                    $(tRow).find('td.td_SpareMoney').html(0);
                    if (tRowSobranteFaltante !== null && tRowSobranteFaltante !== undefined) {
                        let totalFaltente = $(tRowSobranteFaltante).find('td.tdFaltantes');
                        let totalSobrante = $(tRowSobranteFaltante).find('td.td_sobrantes');



                        totalFaltente.html("$" + updateFaltantes(group, subgroup).toFixed(2));
                        totalSobrante.html("$" + updateSobrante(group, subgroup).toFixed(2));

                        var faltante = totalFaltente.text().replace(/\$/g, '').replace(/\s+/g, '');
                        var sobrenate = totalSobrante.text().replace(/\$/g, '').replace(/\s+/g, '');

                        let Totaltotal = $(tRowCountPre).find('td.tdTotalCount');
                        var sums = sumCounts(group, subgroup)

                        Totaltotal.html((sums));
                        $("#dtControlS tbody tr").show();

                    }


                    if (tRowTotal !== null && tRowTotal !== undefined) {
                        let Totaltotal = $(tRowTotal).find('td.tdTotal');

                        let totalFaltante = -1 * parseFloat(faltante);
                        let totalSobrante = parseFloat(sobrenate);
                        Totaltotal.html((totalSobrante - totalFaltante).toFixed(2));
                    }

                    if (!countedRows.includes(tRow)) {
                        let AddArray = false;
                        let countedRowsJQuery = countedRows.map(function (element) {
                            return $(element);
                        });

                        if (WHSItem !== null && WHSItem !== '' && WHSItem !== "") {
                            countedRowsJQuery.forEach(function ($row) {

                                var abcx = $row.data('whsitem');

                                if (abcx === parseInt(WHSItem)) {
                                    AddArray = true;

                                }
                                console.log('Valor de data-whsitem:', abcx);
                            });
                        } else {
                            countedRowsJQuery.forEach(function ($row) {

                                var abcx = $row.data('whslotitem');

                                if (abcx === parseInt(WHSILottem)) {
                                    AddArray = true;

                                }
                                console.log('Valor de data-whsitem:', abcx);
                            });
                        }



                        if (AddArray === false) {
                            countedRows.push(tRow);
                        }
                    }
                    document.getElementById('btnSave').disabled = false;
                    updateStockBadge(tRow, 0, 1, NewQuantity)
                    clean();
                    return;

                } else {

                    let td_count = $(tRow).find('td.td_count').text();

                    td_count = td_count.replace(/\s+/g, '');
                    if (td_count === '') {
                        td_count = 0;
                    } else {
                        td_count = parseInt(td_count);
                    }

                    let currentCount = td_count + NewQuantity;
                    $(tRow).find('td.td_count').html(currentCount);

                    missing = stock - currentCount;

                    if (missing < 0) {
                        excess = (missing * -1);
                        missing = 0;
                        missingMoney = lastPrice * missing;
                    }





                }
                spareMoney = lastPrice * excess;
                $(tRow).find('td.td_Missing').html(missing);
                $(tRow).find('td.td_Spare').html(excess);

                $(tRow).find('td.td_MissingMoney').html(missingMoney.toFixed(2));
                $(tRow).find('td.td_SpareMoney').html(spareMoney.toFixed(2));




                if (dataValues.TypeInventory === '5') {

                    if (tRowCountPre !== null && tRowCountPre !== undefined) {
                        console.log("total preinventarios")
                        let Totaltotal = $(tRowCountPre).find('td.tdTotalCount');
                        var sums = sumCounts(group, subgroup)

                        Totaltotal.html((sums));
                    }



                }



                if (tRowSobranteFaltante !== null && tRowSobranteFaltante !== undefined) {
                    let totalFaltente = $(tRowSobranteFaltante).find('td.tdFaltantes');
                    let totalSobrante = $(tRowSobranteFaltante).find('td.td_sobrantes');
                    totalFaltente.html("$" + updateFaltantes(group, subgroup).toFixed(2));
                    totalSobrante.html("$" + updateSobrante(group, subgroup).toFixed(2));

                    var faltante = totalFaltente.text().replace(/\$/g, '').replace(/\s+/g, '');
                    var sobrenate = totalSobrante.text().replace(/\$/g, '').replace(/\s+/g, '');

                }


                if (tRowTotal !== null && tRowTotal !== undefined) {
                    let Totaltotal = $(tRowTotal).find('td.tdTotal');

                    let totalFaltante = -1 * parseFloat(faltante);
                    let totalSobrante = parseFloat(sobrenate);
                    Totaltotal.html((totalSobrante - totalFaltante).toFixed(2));
                }
                clean();
                var WHSItem = tRow[0].dataset['whsitem'];
                $("#scanner").focus();
                if (!countedRows.includes(tRow)) {
                    let AddArray = false;
                    let countedRowsJQuery = countedRows.map(function (element) {
                        return $(element);
                    });

                    if (WHSItem !== null && WHSItem !== '' && WHSItem !== "") {
                        countedRowsJQuery.forEach(function ($row) {

                            var abcx = $row.data('whsitem');

                            if (abcx === parseInt(WHSItem)) {
                                AddArray = true;

                            }
                            console.log('Valor de data-whsitem:', abcx);
                        });
                    } else {
                        countedRowsJQuery.forEach(function ($row) {

                            var abcx = $row.data('whslotitem');

                            if (abcx === parseInt(WHSILottem)) {
                                AddArray = true;

                            }
                            console.log('Valor de data-whsitem:', abcx);
                        });
                    }



                    if (AddArray === false) {
                        countedRows.push(tRow);
                    }
                }
                document.getElementById('btnSave').disabled = false;
                let conteo = $(tRow).find('td.td_count').text();

                updateStockBadge(tRow, parseInt(conteo), stock, NewQuantity)
                $("#dtControlS tbody tr").show();
            }

        }




        $('#btnSave').click(tempSAVE)

        //    function tempSAVE() {

        //        console.log("DEBED ENTRAR PARA GURDAR EN LE AAREGLO")
        //        console.log(countedRows);

        //        ////se va a guardar los datos que nos interesan
        //        var modifiedRowsArray = [];



        //        Object.values(countedRows).forEach(function (row) {
        //            var quantity;
        //            var priceNumber;
        //            quantity = parseFloat(row.find('td.td_count').text().trim());
        //            var priceText = row.find('td.td_price').text().trim();
        //            priceNumber = parseFloat(priceText.replace(/[^\d.-]/g, ''));
        //            var lotItem = row.find('input[name="LotItem"]').val();
        //            var warehouseItem = row.find('input[name="WarehouseItem"]').val();






        //            var rowData = {
        //                Inventory: dataValues.Inventory,
        //                LotItemFolio: lotItem,
        //                Quantity: quantity,
        //                Price: priceNumber,
        //                WarehouseItem: warehouseItem,
        //            };


        //            modifiedRowsArray.push(rowData);



        //        });
        //        if (modifiedRowsArray.length === 0) {
        //            alertModal(labels.warning, 'Realice al menos un cambio para poder Guardar avance en el inventario.', 'fa fa-times-circle');
        //            return;
        //        }
        //        console.log(modifiedRowsArray);
        //        showLoading(labels.processing);

        //        $.ajax({
        //    url: urls.Count,
        //    type: 'POST',
        //    contentType: 'application/json',
        //    data: JSON.stringify({ model: modifiedRowsArray }),
        //    success: function (response) {
        //        switch (response) {
        //            case 0:
        //                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
        //                break;
        //            case 2:
        //                alertModal(labels.error, labels.CountError2, 'fa fa-times-circle');
        //                break;
        //            case 3:
        //                alertModal(labels.error, labels.CountError3, 'fa fa-times-circle');
        //                break;
        //            case 4:
        //                alertModal(labels.error, labels.CountError4, 'fa fa-times-circle');
        //                break;
        //            case 5:
        //                alertModal(labels.error, labels.CountError5, 'fa fa-times-circle');
        //                break;
        //            case 6:
        //                alertModal(labels.error, labels.CountError6, 'fa fa-times-circle');
        //                break;
        //            case 7:
        //                alertModal(labels.error, labels.CountError7, 'fa fa-times-circle');
        //                break;
        //        }


        //        if (response.success) {



        //            window.location = urls.Index;


        //            setTimeout(function () {
        //                hideLoading();
        //            }, 1500)

        //            //window.location = urls.Index;
        //        } else if (response === 3) {
        //            alertModal(labels.warning, 'Realice al menos un cambio para poder Guardar avance en el inventario.', 'fa fa-times-circle');
        //        }



        //    },
        //    error: function () {
        //        alert("Error",labels.failConnectServer);
        //    }
        //});

        //    }



        function tempSAVE() {
            console.log("DEBE ENTRAR PARA GUARDAR EN EL ARREGLO");
            console.log(countedRows);

            const TAMANO_LOTE = 50;
            let lotes = [];


            while (countedRows.length > 0) {
                lotes.push(countedRows.splice(0, TAMANO_LOTE));
            }

            function procesarLote(indice) {
                if (indice >= lotes.length) {
                    hideLoading();
                    return;
                }

                const lote = lotes[indice];
                const modifiedRowsArray = lote.map(row => {
                    const quantity = parseFloat(row.find('td.td_count').text().trim());
                    const priceText = row.find('td.td_price').text().trim();
                    const priceNumber = parseFloat(priceText.replace(/[^\d.-]/g, ''));
                    const lotItem = row.find('input[name="LotItem"]').val();
                    const warehouseItem = row.find('input[name="WarehouseItem"]').val();

                    return {
                        Inventory: dataValues.Inventory,
                        LotItemFolio: lotItem,
                        Quantity: quantity,
                        Price: priceNumber,
                        WarehouseItem: warehouseItem
                    };
                });

                if (modifiedRowsArray.length === 0) {
                    alertModal(labels.warning, 'Realice al menos un cambio para poder Guardar avance en el inventario.', 'fa fa-times-circle');
                    return;
                }

                console.log(modifiedRowsArray);
                showLoading(labels.processing);

                $.ajax({
                    url: urls.Count,
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify({ model: modifiedRowsArray }),
                    success: function (response) {
                        switch (response) {
                            case 0:
                                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                                break;
                            case 2:
                                alertModal(labels.error, labels.CountError2, 'fa fa-times-circle');
                                break;
                            case 3:
                                alertModal(labels.error, labels.CountError3, 'fa fa-times-circle');
                                break;
                            case 4:
                                alertModal(labels.error, labels.CountError4, 'fa fa-times-circle');
                                break;
                            case 5:
                                alertModal(labels.error, labels.CountError5, 'fa fa-times-circle');
                                break;
                            case 6:
                                alertModal(labels.error, labels.CountError6, 'fa fa-times-circle');
                                break;
                            case 7:
                                alertModal(labels.error, labels.CountError7, 'fa fa-times-circle');
                                break;
                            default:
                            /* alertModal(labels.warning, 'Procesado con éxito', 'fa fa-times-circle');*/
                        }

                        if (response.success) {
                            if (indice + 1 < lotes.length) {
                                procesarLote(indice + 1);
                            } else {

                                Swal.fire({
                                    icon: "success",
                                    title: "Ëxito",
                                    html: "Guardado con Ëxito",
                                    timer: 2000,
                                    timerProgressBar: true,
                                    didClose: () => {
                                        $('#btnSave').prop('disabled', true);
                                        countedRows = [];
                                        countedRowsInexistentes = 0;
                                    }
                                });

                                //window.location = urls.Index; 

                            }
                        } else if (response === 3) {
                            alertModal(labels.warning, 'Realice al menos un cambio para poder Guardar avance en el inventario.', 'fa fa-times-circle');
                        }
                        hideLoading();
                    },
                    error: function () {
                        alertModal(labels.error, 'Error de conexión con el servidor.', 'fa fa-times-circle');
                    }
                });
            }

            procesarLote(0);
            if (countedRowsInexistentes>0) {
                Swal.fire({
                    icon: "success",
                    title: "Ëxito",
                    html: "Guardado con Ëxito",
                    timer: 2000,
                    timerProgressBar: true,
                    didClose: () => {
                        $('#btnSave').prop('disabled', true);
                        countedRows = [];
                        countedRowsInexistentes = 0;
                    }
                });
            }

        }


    });
    function clean() {
        $("#search").val('');
        $("#Quantity").val('');
        //$("#search").focus();
        $("#Article").val('');
        $("#Clave").val('');
        $("#BySerie").val('');
        $("#scanner").val('');
        //$("#dtControlS tbody tr").show();
    }


    function updateFaltantes(grupo, subgrupo) {
        let parsedSubgrupo;
        let parsedGrupo;


        if (grupo == '') {
            parsedGrupo = '';
        } else {
            parsedGrupo = parseInt(grupo);
        }

        if (subgrupo == '') {
            parsedSubgrupo = '';
        } else {
            parsedSubgrupo = parseInt(subgrupo);
        }


        let totalMissingMoney = 0;
        $("#dtControlS tbody tr").each(function () {

            let groupId = $(this).data("groupid");
            let subgroupId = $(this).data("subgroupid");


            if (groupId === parsedGrupo && subgroupId === parsedSubgrupo) {
                var missingMoney = $(this).find('td.tdMIssingMoney').text().replace(/[^\d.]/g, '');
                if (missingMoney === '') {
                    missingMoney = 0;
                }

                totalMissingMoney += parseFloat(missingMoney);
            }
        });
        return parseFloat(totalMissingMoney);
    }
    function updateSobrante(grupo, subgrupo) {

        let parsedSubgrupo;
        let parsedGrupo;


        if (grupo == '') {
            parsedGrupo = '';
        } else {
            parsedGrupo = parseInt(grupo);
        }

        if (subgrupo == '') {
            parsedSubgrupo = '';
        } else {
            parsedSubgrupo = parseInt(subgrupo);
        }
        let totalMissingMoney = 0;
        $("#dtControlS tbody tr").each(function () {

            let groupId = $(this).data("groupid");
            let subgroupId = $(this).data("subgroupid");


            if (groupId === parsedGrupo && subgroupId === parsedSubgrupo) {
                var missingMoney = $(this).find('td.tdSpareMoney').text().replace(/[^\d.]/g, '');
                if (missingMoney === '') {
                    missingMoney = 0;
                }

                totalMissingMoney += parseFloat(missingMoney);
            }
        });
        return parseFloat(totalMissingMoney);
    }
    function updateStockBadge(row, quantitySum, stock, register) {
        var stockMatch = quantitySum === stock ? 1 : stock > quantitySum ? 2 : 3;

        var badgeCell = row.find('td.badge');
        let foro;

        switch (stockMatch) {
            case 1:
                badgeCell.html('<span class="badge badge-success"><i class="fa fa-check"></i> C</span>');
                foro = 1;
                break;
            case 2:
                badgeCell.html('<span class="badge badge-danger"><i class="fa fa-close"></i> X</span>');
                foro = 2;
                break;
            default:

                badgeCell.html('<span class="badge badge-warning"><i class="fa fa-exclamation-triangle"></i> A</span>');
                foro = 0;
                break;
        }

        // Actualiza el valor de 'semaforoid' en el dataset
        row[0].dataset['semaforoid'] = foro;
    }



    function sumCounts(grupo, subgrupo) {
        let parsedGrupo = parseInt(grupo);
        let parsedSubgrupo = parseInt(subgrupo);
        let totalMissingMoney = 0;
        $("#dtControlS tbody tr").each(function () {

            let groupId = $(this).data("groupid");
            let subgroupId = $(this).data("subgroupid");


            if (groupId === parsedGrupo && subgroupId === parsedSubgrupo) {
                var missingMoney = $(this).find('td.td_count').text().replace(/[^\d.]/g, '');
                if (missingMoney === '') {
                    missingMoney = 0;
                }

                totalMissingMoney += parseFloat(missingMoney);
            }
        });
        return parseFloat(totalMissingMoney);
    }


    function searchItem(CodeItem) {
        var WarehouseId = dataValues.WarehouseId;
        var InventoryId = dataValues.Inventory;
        console.log("Almacen: " + WarehouseId + " Codigo Item: " + CodeItem);


        if ((InventoryId === null || InventoryId === '') && (WarehouseId === null || WarehouseId === undefined) && (CodeItem === null || CodeItem === undefined || CodeItem.trim() === ''))
            return;




        let _token = getToken();
        $.ajax({
            url: urls.VerifiyItem,
            method: 'POST',
            data: {
                __RequestVerificationToken: _token,
                WarehouseId: WarehouseId,
                InventoryId: InventoryId,
                CodeItem: CodeItem
            },
            cache: false
        }).done(function (data) {

            if (data === 0) {
                Swal.fire({
                    icon: "warning",
                    title: "Artículo no encontrado",
                    html: "¿Desea Buscar, Guardar y Contar el Artículo en esta Auditoría?",
                    showConfirmButton: true,
                    showDenyButton: true,
                    focusConfirm: true,
                    allowOutsideClick: false,
                }).then((result) => {
                    if (result.isConfirmed) {
                        $('#btnCloseInventory').prop('disabled', true);

                        let _token = getToken();
                        $.ajax({
                            url: urls.SearchAndAddItemMaster,
                            method: 'POST',
                            data: {
                                __RequestVerificationToken: _token,
                                WarehouseId: WarehouseId,
                                InventoryId: InventoryId,
                                CodeItem: CodeItem
                            },
                            cache: false
                        }).done(function (data) {
                            if (data === 0) {
                                hideLoading();
                                Swal.fire({ icon: "error", title: "Oops...", html: "El almacen no existe", timer: 2000 });
                                return;
                            }
                            if (data === 3) {
                                hideLoading();
                                Swal.fire({ icon: "error", title: "Oops...", html: "El articulo no existe", timer: 2000 });
                                return;
                            }
                            if (data === 4) {
                                hideLoading();
                                Swal.fire({ icon: "error", title: "Oops...", html: "Lo siento, solo damos de alta articulos no serializados.", timer: 2000 });
                                return;
                            }
                            if (data === 10) {
                                hideLoading();
                                Swal.fire({ icon: "error", title: "Oops...", html: "El Código es serializado", timer: 2000 });
                                return;
                            }

                            if (data === 150 || data === 155) {
                                found = false;
                                return;
                            }

                            setTimeout(() => {
                                let {
                                    Grupo1: Group1,
                                    Grupo2: Group2,
                                    Grupo3: Group3,
                                    Code,
                                    ItenName,
                                    ItemDescription,
                                    Quantity,
                                    Price,
                                    ItemSerie: Serie,
                                    Grupo1Id: Group1Id,
                                    Grupo2Id: Group2Id,
                                    Grupo3Id: Group3Id,
                                    LotItemFolio,
                                    WarehouseItemId,
                                    IsSerie
                                } = data;

                                var tbody = $('#dtControlS>tbody');
                                var index = tbody.children().length;
                                var html = itemRowHtml(
                                    index,
                                    Group1,
                                    Group2,
                                    Group3,
                                    Code,
                                    ItenName,
                                    ItemDescription,
                                    Quantity,
                                    Price,
                                    Serie,
                                    Group1Id,
                                    Group2Id,
                                    Group3Id,
                                    LotItemFolio,
                                    WarehouseItemId,
                                    IsSerie
                                );

                                $(html).appendTo(tbody);
                                countedRowsInexistentes++;
                                $('#btnSave').prop('disabled', false);
                                console.log(countedRowsInexistentes);
                            }, 500);

                            clean();
                        });
                    } else {
                        clean();
                        $("#scanner").focus();
                    }
                });
            } else {
                found = false;
                return;
            }
         
         
        });


    }

    function searchSerie(CodeItem) {
        var WarehouseId = dataValues.WarehouseId;
        var InventoryId = dataValues.Inventory;
        console.log("Almacen: " + WarehouseId + "Codigo Item: " + CodeItem)


        if ((InventoryId === null || InventoryId === '') && (WarehouseId === null || WarehouseId === undefined) && (CodeItem === null || CodeItem === undefined || CodeItem.Trim() === ''))
            return;

        let _token = getToken();
        var request = $.ajax({
            url: urls.SearchSerie
            , method: 'POST'
            , data: {
                __RequestVerificationToken: _token,
                WarehouseId: WarehouseId,
                InventoryId: InventoryId,
                CodeItem: CodeItem
            }
            , cache: false
        });


        request.done(function (data) {


            if (data === 5) {
                hideLoading();
                var serie18characters = CodeItem.substring(0, 18);

                $('#hiddenInputCodeItem').val(serie18characters);
                $('#Serie').val(serie18characters);
                //Swal.fire({
                //    icon: "warning",
                //    title: "Serie no encontrada",
                //    html: "¿Desea agregar la serie a la auditoría?",
                //    showConfirmButton: true,
                //    showDenyButton: true,
                //    showCancelButton: false,
                //    cancelButtonText: labels.Cancel,
                //    focusConfirm: true,
                //    allowOutsideClick: false,
                //}).then((result) => {
                //    if (result.isConfirmed) {


                //        setTimeout(function () {
                //            $('#pvItemSerialized').appendTo('body').modal('show');
                //            clean();
                //        }, 500);
                //    }
                //});

                $('#pvItemSerialized').appendTo('body').modal('show');
                clean();
                return;
            }
            if (data === 1) {
                found = false;
                return;
            }

            if (data === 0) {
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: "El almacen no existe",
                    timer: 2000,
                });
                return;
            }

           
            if (data === 3) {
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: "El articulo no existe",
                    timer: 2000,
                });
                return;
            }
            if (data === 4) {
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: "Lo siento, solo damos de alta articulos no serializados.",
                    timer: 2000,
                });
                return;
            }
         

            if (parseInt(data.data) === 7) {
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: "La serie se encuentra en el Almacén: " + data.WHS + ". Contacte un Administrativo.",
                    timer: 2000,
                });
                return;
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



});



function itemRowHtml(Index, Grupo1, Grupo2, Grupo3, Code, ItenName, ItemDescription, Quantity, Price, Serie, Group1Id, Group2Id, Group3Id, LotItemFolio, WarehouseItemId, IsSerie) {
    let html = '';
    //html += `<tr data-index="${Index}">`;

    html += `<tr data-index="${Index}" class="child_${Group1Id}" data-agroupadorid="${Group1Id}" data-groupid="${Group1Id}" data-subgroupid="${Group2Id}" data-group3groupid="${Group3Id}" data-semaforoid=0 >`;


    html += `<td>${Grupo1}</td>`;
    html += `<td>${Grupo2}</td>`;
    html += `<td>${Grupo3}</td>`;
    //html += `<td>${ItenName}</td>`;
    html += `<td>${Code}</td>`;
    html += `<td>${ItenName}
                    <input type="hidden" name="LotItem" ${LotItemFolio != null ? `value="${LotItemFolio}"` : ''} />
                    <input type="hidden" name="WarehouseItem" ${WarehouseItemId != null ? `value="${WarehouseItemId}"` : ''} />
                    <input type="hidden" name="IsSerie" value="${IsSerie}" />
                    </td>`;

    html += `<td>${ItemDescription}</td>`;
    html += `<td class="text-right td_UltimatePrice td_price">$${Price.toFixed(2)}</td>`; // Ultimate Price
    html += `<td>${Serie}</td>`;  // Serie
    html += `<td class="text-right td_CurrentQuantity">0</td>`;
    html += `<td class="text-right td_count">${Quantity}</td>`;  // Count
    html += `<td class="text-right td_Missing">0</td>`;  // Missing
    html += `<td class="text-right td_Spare">0</td>`;  // Spare
    html += `<td class="text-right td_MissingMoney">$0.00</td>`;  // Missing Money
    html += `<td class="text-right td_SpareMoney">$${(Price * Quantity).toFixed(2)}</td>`;  // Spare Money
    html += `<td class="badge"><span class="badge badge-warning"><i class="fa fa-exclamation-triangle"></i> A</span></td>`;  // Status
    html += `</tr>`;


    return html;
}



//let suggestions = [];


//function DataSueggestions() {

//    var Id = dataValues.Inventory

//    console.log(Id);


//    showLoading(labels.processing);


//    var request = $.ajax({
//        url: urls.GetSuggestions
//        , method: 'POST'
//        , cache: false
//        , data: { Id: Id }
//    });

//    request.done(function (data) {
//        if (data === 0) {
//            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');

//            hideLoading();
//            return;
//        }

//        if (data === 3) {
//            alertModal(labels.warning, labels.AdjustError3, 'fa fa-times-circle');

//            hideLoading();
//            return;
//        }

//        if (data === 4) {
//            alertModal(labels.warning, labels.AdjustError4, 'fa fa-times-circle');

//            hideLoading();
//            return;
//        }
//        suggestions = data;

//        console.log(suggestions);
//        hideLoading();
//    });

//    request.fail(function (jqXHR, textStatus) {

//        hideLoading();
//        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
//    });


//}


//document.getElementById('Clave').addEventListener('input', function () {
//    const input = this.value.toLowerCase();
//    const suggestionBox = document.getElementById('suggestions');
//    suggestionBox.innerHTML = '';

//    if (input) {
//        const filteredSuggestions = suggestions.filter(suggestion =>
//            suggestion.toLowerCase().includes(input)
//        );

//        filteredSuggestions.forEach(suggestion => {
//            const suggestionItem = document.createElement('div');
//            suggestionItem.classList.add('suggestion-item');
//            suggestionItem.textContent = suggestion;
//            suggestionItem.addEventListener('click', function () {
//                document.getElementById('Clave').value = suggestion;
//                suggestionBox.innerHTML = '';
//            });
//            suggestionBox.appendChild(suggestionItem);
//        });
//    }
//});


//document.addEventListener('click', function (event) {
//    const suggestionBox = document.getElementById('suggestions');
//    if (!document.getElementById('Clave').contains(event.target) && !suggestionBox.contains(event.target)) {
//        suggestionBox.innerHTML = '';
//    }
//});







let suggestions = [];

function DataSuggestions() {
    var Id = dataValues.Inventory;

    console.log(Id);

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetSuggestions,
        method: 'POST',
        cache: false,
        data: { Id: Id }
    });

    request.done(function (data) {
        hideLoading();

        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            return;
        }

        if (data === 3) {
            alertModal(labels.warning, labels.AdjustError3, 'fa fa-times-circle');
            return;
        }

        if (data === 4) {
            alertModal(labels.warning, labels.AdjustError4, 'fa fa-times-circle');
            return;
        }

        suggestions = data;
        console.log(suggestions);
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

document.getElementById('Clave').addEventListener('input', function () {
    const input = this.value.toLowerCase();
    const suggestionBox = document.getElementById('suggestions');
    suggestionBox.innerHTML = '';

    if (input) {
        const filteredSuggestions = suggestions.filter(suggestion => {
            // Si la sugerencia es un objeto, compararla con `namedataNoSerie`, si es un string, compararlo directamente
            return typeof suggestion === 'object'
                ? suggestion.namedataNoSerie.toLowerCase().includes(input)
                : suggestion.toLowerCase().includes(input);
        });

        filteredSuggestions.forEach(suggestion => {
            const suggestionItem = document.createElement('div');
            suggestionItem.classList.add('suggestion-item');
            suggestionItem.textContent = typeof suggestion === 'object' ? suggestion.namedataNoSerie : suggestion;

            suggestionItem.addEventListener('click', function () {
                document.getElementById('Clave').value = typeof suggestion === 'object' ? suggestion.namedataNoSerie : suggestion;
                suggestionBox.innerHTML = '';

                // Ejecuta la lógica de búsqueda al seleccionar una sugerencia
                if (typeof suggestion === 'object') {
                    executeSearchLogic(suggestion.code);
                }
            });

            suggestionBox.appendChild(suggestionItem);
        });
    }
});

document.addEventListener('click', function (event) {
    const suggestionBox = document.getElementById('suggestions');
    if (!document.getElementById('Clave').contains(event.target) && !suggestionBox.contains(event.target)) {
        suggestionBox.innerHTML = '';
    }
});

//function executeSearchLogic(CodeItem) {
//    CodeItem = CodeItem.toLowerCase();
//    CodeItem = CodeItem.replace("plows", "");

//    if (CodeItem !== '') {
//        var found = false;
//        var ItemFound = 0;
//        $("#dtControlS tbody tr").each(function (index, trs) {
//            var rowText = $(this).text().toLowerCase();
//            var code = $(this).find("td:eq(3)").text().trim().toLowerCase();
//            var serie = $(this).find("td:eq(6)").text().trim().toLowerCase();
//            var serieArray = serie.split(',');

//            var serieMatch = serieArray.some(function (serieItem) {
//                return serieItem.trim().startsWith(CodeItem);
//            });

//            if ((rowText.indexOf(CodeItem) !== -1) && (code.contains(CodeItem) || serieMatch)) {
//                found = true;
//                ItemFound += 1;
//                foundItemInIndex = index;
//                console.log(rowText);
//                var nombreIndice = $(this).find("td:eq(3)").text().trim();
//                let rowAffected = $(this).find("td:eq(3)");
//                let td_count = $(this).find('td.td_count').text();
//                var IsSerie = $(this).find('input[name="IsSerie"]').val();

//                if (rowAffected != null && rowAffected !== undefined) {
//                    tempItemFound = rowAffected;
//                }
//                if (ItemFound > 1 && IsSerie === 'true') {
//                    Swal.fire({
//                        icon: "warning",
//                        title: "Oops...",
//                        html: "Código serializado, ingrese su serie.",
//                        timer: 2000,
//                        timerProgressBar: true,
//                        didClose: () => {
//                            clean();
//                            $("#dtControlS tbody tr").show();
//                        }
//                    });
//                    return;
//                }

//                if (IsSerie === 'false') {
//                    $('#Quantity').focus();
//                }

//                $("#Article").val(nombreIndice);

//                if (IsSerie === 'true') {
//                    $('#Quantity').val(1).trigger('keydown', { isSerie: true });
//                    $(this).show();
//                    $("#Article").val(nombreIndice);
//                    setTimeout(function () {
//                        $("#dtControlS tbody tr").show();
//                        clean();
//                    }, 1000);
//                    return;
//                }
//            } else {
//                $(this).hide();
//            }
//        });

//        if (!found) {
//            Swal.fire({
//                icon: "warning",
//                title: "Articulo no encontrado",
//                html: "¿Desea Guardar y Contar el Artículo en esta Auditoría?",
//                showConfirmButton: true,
//                showDenyButton: true,
//                showCancelButton: false,
//                cancelButtonText: labels.Cancel,
//                focusConfirm: true,
//                allowOutsideClick: false,
//            }).then((result) => {
//                if (result.isConfirmed) {
//                    searchItem(CodeItem);
//                    setTimeout(function () {
//                        $("#dtControlS tbody tr").show();
//                        clean();
//                    }, 1000);
//                }
//            });
//        }
//    } else {
//        $("#dtControlS tbody tr").show();
//    }
//}

// Llamar a la función para obtener sugerencias al cargar la página





function normalizeString(str) {
    return str.replace(/[^a-zA-Z0-9]/g, '').toLowerCase();
}

function executeSearchLogic(CodeItem) {
    CodeItem = normalizeString(CodeItem);

    if (CodeItem !== '') {
        var found = false;
        var ItemFound = 0;
        $("#dtControlS tbody tr").each(function (index, trs) {
            var rowText = normalizeString($(this).text());
            var code = normalizeString($(this).find("td:eq(3)").text().trim());
            var serie = normalizeString($(this).find("td:eq(6)").text().trim());
            var serieArray = serie.split(',');

            var serieMatch = serieArray.some(function (serieItem) {
                return normalizeString(serieItem).startsWith(CodeItem);
            });

            // Verificar que las primeras 5 posiciones coincidan
            function startsWithFirstFivePositions(code, item) {
                return code.substring(0, 5) === item.substring(0, 5);
            }

            if (
                /*(rowText.indexOf(CodeItem) !== -1) &&*/
                (startsWithFirstFivePositions(code, CodeItem) || serieMatch)) {
                found = true;
                ItemFound += 1;
                foundItemInIndex = index;
                console.log(rowText);
                var nombreIndice = $(this).find("td:eq(3)").text().trim();
                let rowAffected = $(this).find("td:eq(3)");
                let td_count = $(this).find('td.td_count').text();
                var IsSerie = $(this).find('input[name="IsSerie"]').val();

                if (rowAffected != null && rowAffected !== undefined) {
                    tempItemFound = rowAffected;
                }
                if (ItemFound > 1 && IsSerie === 'true') {
                    Swal.fire({
                        icon: "warning",
                        title: "Oops...",
                        html: "Código serializado, ingrese su serie.",
                        timer: 2000,
                        timerProgressBar: true,
                        didClose: () => {
                            clean();
                            $("#dtControlS tbody tr").show();
                        }
                    });
                    return;
                }

                if (IsSerie === 'false') {
                    $('#Quantity').focus();
                }

                $("#Article").val(nombreIndice);

                if (IsSerie === 'true') {
                    $('#Quantity').val(1).trigger('keydown', { isSerie: true });
                    $(this).show();
                    $("#Article").val(nombreIndice);
                    setTimeout(function () {
                        $("#dtControlS tbody tr").show();
                        clean();
                    }, 1000);
                    return;
                }
            } else {
                $(this).hide();
            }
        });

        if (!found) {
            Swal.fire({
                icon: "warning",
                title: "Articulo no encontrado",
                html: "¿Desea Guardar y Contar el Artículo en esta Auditoría?",
                showConfirmButton: true,
                showDenyButton: true,
                showCancelButton: false,
                cancelButtonText: labels.Cancel,
                focusConfirm: true,
                allowOutsideClick: false,
            }).then((result) => {
                if (result.isConfirmed) {
                    searchItem(CodeItem);
                    $('#btnCloseInventory').prop('disabled', true);

                    setTimeout(function () {
                        $("#dtControlS tbody tr").show();
                        clean();
                    }, 1000);
                }
            });
        }
    } else {
        $("#dtControlS tbody tr").show();
    }
}



$(document).ready(function () {
    $('#SemaforoId').select2({
        templateResult: formatState,
        templateSelection: formatState
    });

    function formatState(state) {
        if (!state.id) {
            return state.text;
        }
        var $state;
        switch (state.id) {
            case "0":
                $state = $(
                    '<span class="badge badge-warning"><i class="fa fa-exclamation-triangle"></i> A</span>'
                );
                break;
            case "1":
                $state = $(
                    '<span class="badge badge-success"><i class="fa fa-check"></i> C</span>'
                );
                break;
            case "2":
                $state = $(
                    '<span class="badge badge-danger"><i class="fa fa-close"></i> X</span>'
                );
                break;
            default:
                $state = state.text;
        }
        return $state;
    };
});








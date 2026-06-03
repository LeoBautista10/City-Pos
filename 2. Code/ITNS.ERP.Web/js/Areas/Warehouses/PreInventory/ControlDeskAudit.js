'use strict';


$(start);

let tempItemFound = '';
let foundItemInIndex = -1;


function start() {

    $('#Group').change(changeGroup);
    $('#SubGroup').change(changeSubGroup);

    $('#btnSave').disabled = true;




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

    
    DataSueggestions();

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
        var Days = $("#GroupDays").val();


        $("tr:not(:first)").hide();
        if ((grupo1Select === "" || grupo1Select === undefined || grupo1Select === null) &&
            (grupo2Select === "" || grupo2Select === undefined || grupo2Select === null) &&
            (grupo3Select === "" || grupo3Select === undefined || grupo3Select === null) &&
            (Days === "" || Days === null || Days == undefined)


        ) {
            $("tr").show();
        }
        if (Days !== '' && (grupo1Select === "" || grupo1Select === "todos" || grupo1Select === null) && (grupo2Select === "" || grupo2Select === "todos" || grupo2Select === null)
            && (grupo3Select === "" || grupo3Select === "todos" || grupo3Select === null)
        ) {
            $("[data-daygroupid='" + Days + "']").show();
            return;
        }

        if (grupo1Select !== "" && (grupo2Select === "" || grupo2Select === null) && (grupo3Select === "" || grupo3Select === null)) {
            //$("tr[data-groupid='" + grupo1Select + "']").show();
            if (Days !== '' && Days !== undefined) {
                $("tr[data-groupid='" + grupo1Select + "'][data-daygroupid='" + Days + "']").show();
            } else {
                $("tr[data-groupid='" + grupo1Select + "']").show();
            }


        } else {

            if (grupo1Select !== "" && grupo2Select !== "" && (grupo3Select === "" || grupo3Select === null)) {
                //$("tr[data-subgroupid='" + grupo2Select + "']").show();
                if (Days !== '' && Days !== undefined) {
                    $("tr[data-filterGroup2='" + grupo2Select + "'][data-daygroupid='" + Days + "']").show();
                } else {
                    $("tr[data-filterGroup2='" + grupo2Select + "']").show();
                }

            } else {

                if (grupo1Select !== "" && grupo2Select !== "" && grupo3Select !== "") {
                    //$("tr[data-group3groupid='" + grupo3Select + "']").show();
                    if (Days !== '' && Days !== undefined) {
                        $("tr[data-filterGroup3='" + grupo3Select + "'][data-daygroupid='" + Days + "']").show();
                    } else {
                        $("tr[data-filterGroup3='" + grupo3Select + "']").show();
                    }
                }
            }
        }
    });
});


var countedRows = [];
///search/count
$(document).ready(function () {
    $(document).ready(function () {

        

        $('#btnSerie').click(clean);





        $("#search").on("keyup change", function (e) {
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
                        var code = $(this).find("td:eq(3)").text().trim().toLowerCase();
                        var serie = $(this).find("td:eq(7)").text().trim().toLowerCase();

                        var serieArray = serie.split(',');

                        var serieMatch = serieArray.some(function (serieItem) {
                            return serieItem.trim().startsWith(CodeItem);
                        });

                        if ((rowText.indexOf(CodeItem) !== -1) && (code===CodeItem || serieMatch)) {
                            found = true;
                            ItemFound += 1;
                            foundItemInIndex = index;
                            console.log(rowText)
                            var nombreIndice = $(this).find("td:eq(4)").text().trim();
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

        $("#Serie").on("keyup change", function (e) {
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




        $("#Quantity").on("keydown", function (e,data) {
            var code = e.which || e.keyCode;
            let NewQuantity ;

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
            // Backspace and Tab and Enter
            

            if (NewQuantity === undefined || NewQuantity === '' || NewQuantity === null)
                return;

            NewQuantity = parseInt(NewQuantity);





            let tRow = tempItemFound.parent();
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
                if (NewQuantity === 1 && IsSerie === 'true' && parseInt(td_count) == 1) {




                    Swal.fire({
                        icon: "warning",
                        title: "Oops...",
                        html: "La serie ya fue contabilizada",
                        timer: 2000,
                        timerProgressBar: true,
                        didClose: () => {
                            clean();
                            $("#dtControlS tbody tr").show();
                        }
                    });
                    return

                }


                let agrupador = tRowParent[0].dataset['agroupadorid'];
                let group = tRow[0].dataset['groupid'];
                let subgroup = tRow[0].dataset['subgroupid'];
                //let tRowChild = $('.child_' + agrupador);
                let missingMoney = 0;
                let spareMoney = 0;
                let excess = 0;
                let missing = 0;
                let tRowSobranteFaltante = $('.total-row-sobrantefaltante-' + agrupador);
                let tRowCountPre = $('.total-count-' + group + '-' + subgroup);
                let tRowTotal = $('.total-row-total-pago-' + agrupador);

                let lastPriceText = $(tRow).find('td.td_UltimatePrice').text().replace(/[^\d.]/g, '');
                let lastPrice = parseFloat(lastPriceText);

                let stockText = $(tRow).find('td.td_CurrentQuantity').text().replace(/[^\d.]/g, '');
                let stock = parseFloat(stockText);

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

                        let totalFaltante = parseFloat(faltante);
                        let totalSobrante = parseFloat(sobrenate);
                        Totaltotal.html((totalFaltante - totalSobrante).toFixed(2));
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

                    let totalFaltante = parseFloat(faltante);
                    let totalSobrante = parseFloat(sobrenate);
                    Totaltotal.html((totalFaltante - totalSobrante).toFixed(2));
                }
                clean();

            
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
                autosave();
                updateStockBadge(tRow, parseInt(conteo), stock, NewQuantity)
             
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
                if (NewQuantity === 1 && IsSerie === 'true' && parseInt(td_count) == 1) {




                    Swal.fire({
                        icon: "warning",
                        title: "Oops...",
                        html: "La serie ya fue contabilizada",
                        timer: 2000,
                        timerProgressBar: true,
                        didClose: () => {
                            clean();
                            $("#dtControlS tbody tr").show();
                        }
                    });
                    return

                }


                let agrupador = tRowParent[0].dataset['agroupadorid'];
                let group = tRow[0].dataset['groupid'];
                let subgroup = tRow[0].dataset['subgroupid'];
                //let tRowChild = $('.child_' + agrupador);
                let missingMoney = 0;
                let spareMoney = 0;
                let excess = 0;
                let missing = 0;
                let tRowSobranteFaltante = $('.total-row-sobrantefaltante-' + agrupador);
                let tRowCountPre = $('.total-count-' + group + '-' + subgroup);
                let tRowTotal = $('.total-row-total-pago-' + agrupador);

                let lastPriceText = $(tRow).find('td.td_UltimatePrice').text().replace(/[^\d.]/g, '');
                let lastPrice = parseFloat(lastPriceText);

                let stockText = $(tRow).find('td.td_CurrentQuantity').text().replace(/[^\d.]/g, '');
                let stock = parseFloat(stockText);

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

                        let totalFaltante = parseFloat(faltante);
                        let totalSobrante = parseFloat(sobrenate);
                        Totaltotal.html((totalFaltante - totalSobrante).toFixed(2));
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

                    let totalFaltante = parseFloat(faltante);
                    let totalSobrante = parseFloat(sobrenate);
                    Totaltotal.html((totalFaltante - totalSobrante).toFixed(2));
                }
                clean();

                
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


        $("#search, #Quantity").on("keydown", function (e) {
            var keyCode = e.keyCode || e.which;
            if (keyCode === 13 || keyCode === 9) {
                e.preventDefault();
            }
        });




        $('#btnSave').click(tempSAVE)

        function tempSAVE() {
            console.log("DEBE ENTRAR PARA GUARDAR EN EL ARREGLO");
            console.log(countedRows);

            const TAMANO_LOTE = 50;
            let lotes = [];
            let modifiedRowsArray = [];
            const Comment = $("#Comment").val();

            // Dividir los registros en lotes
            while (countedRows.length > 0) {
                lotes.push(countedRows.splice(0, TAMANO_LOTE));
            }

            function procesarLote(indice) {
                if (indice >= lotes.length) {
                    hideLoading();
                    return;
                }

                const lote = lotes[indice];
                modifiedRowsArray = lote.map(row => {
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
                    data: JSON.stringify({ model: modifiedRowsArray, Comment: Comment }),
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
                                //alertModal(labels.warning, 'Procesado con éxito', 'fa fa-check-circle');
                        }

                        if (response.success) {
                            if (indice + 1 < lotes.length) {
                                procesarLote(indice + 1);
                            } else {
                                //if (dataValues.TypeInventory === '4') {
                                //    window.location = urls.Index;
                                //}
                                //if (dataValues.TypeInventory === '5') {
                                //    window.location = urls.IndexB;
                                //}


                                Swal.fire({
                                    icon: "success",
                                    title: "Exito",
                                    html: "Guardado con Exito",
                                    timer: 2000,
                                    timerProgressBar: true,
                                    didClose: () => {
                                        countedRows = [];
                                    }
                                });


                            }
                        } else if (response === 3) {
                            alertModal(labels.warning, 'Realice al menos un cambio para poder Guardar avance en el inventario.', 'fa fa-times-circle');
                        }

                        hideLoading();
                    },
                    error: function () {
                        alert("Error", labels.failConnectServer);
                    }
                });
            }

            procesarLote(0);
        }


        function autosave() {
            console.log("entra el auto guardado");
            console.log(countedRows);

            var AutoSave = dataValues.AutoSave;

            if (countedRows.length == parseInt(AutoSave)) {
                Swal.fire({
                    icon: "success",
                    title: "Exito",
                    html: "Se han autoguardado los primeros 50 claves capturadas",
                    timer: 2000,
                    timerProgressBar: true,
                    didClose: () => {
                        $("#dtControlS tbody tr").show();
                        $('#btnSave').prop('disabled', true);
                        tempSAVE()
                        countedRows = [];
                    }
                });
            }
        }



    });
    function clean() {
        $("#search").val('');
        $("#Quantity").val('');
        $("#search").focus();
        $("#Article").val('');
        $("#Serie").val('');

    }


    function updateFaltantes(grupo, subgrupo) {

        let parsedGrupo = parseInt(grupo);
        let parsedSubgrupo = parseInt(subgrupo);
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

        let parsedGrupo = parseInt(grupo);
        let parsedSubgrupo = parseInt(subgrupo);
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
        var stockMatch = quantitySum === stock ? 1 : parseFloat(register) === 0 ? 2 : 3;

        var badgeCell = row.find('td.badge');
        switch (stockMatch) {
            case 1:
                badgeCell.html('<span class="badge badge-success"><i class="fa fa-check"></i> C</span>');
                break;
            case 2:
                badgeCell.html('<span class="badge badge-warning"><i class="fa fa-exclamation-triangle"></i> A</span>');
                break;
            default:
                badgeCell.html('<span class="badge badge-danger"><i class="fa fa-close"></i> X</span>');
                break;
        }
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
        console.log("Almacen: " + WarehouseId + "Codigo Item: " + CodeItem)


        if ((InventoryId === null || InventoryId === '') && (WarehouseId === null || WarehouseId === undefined) && (CodeItem === null || CodeItem === undefined || CodeItem.Trim() === ''))
            return;

        let _token = getToken();
        var request = $.ajax({
            url: urls.SearchAndAddItemMaster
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

            let Group1 = data.Grupo1;
            let Group2 = data.Grupo2;
            let Group3 = data.Grupo3;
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


    function itemRowHtml(Index, Grupo1, Grupo2, Grupo3, ItenName, ItemDescription, Quantity, Price, Serie, Group1Id, Group2Id, Group3Id, LotItemFolio, WarehouseItemId, IsSerie) {
        let html = '';
        //html += `<tr data-index="${Index}">`;

        html += `<tr data-index="${Index}" class="child_${Group1Id}" data-agroupadorid="${Group1Id}" data-groupid="${Group1Id}" data-subgroupid="${Group2Id}" data-group3groupid="${Group3Id}" >`;


        html += `<td>${Grupo1}</td>`;
        html += `<td>${Grupo2}</td>`;
        html += `<td>${Grupo3}</td>`;
        //html += `<td>${ItenName}</td>`;
        html += `<td>${ItenName}
                    <input type="hidden" name="LotItem" ${LotItemFolio != null ? `value="${LotItemFolio}"` : ''} />
                    <input type="hidden" name="WarehouseItem" ${WarehouseItemId != null ? `value="${WarehouseItemId}"` : ''} />
                    <input type="hidden" name="WarehouseItem" value="${IsSerie}" />
                    </td>`;

        html += `<td>${ItemDescription}</td>`;
        html += `<td class="text-right td_UltimatePrice td_price">$${Price.toFixed(2)}</td>`; // Ultimate Price
        html += `<td>${Serie}</td>`;  // Serie
        html += `<td class="text-right td_CurrentQuantity">${Quantity}</td>`;
        html += `<td class="text-right td_count">${Quantity}</td>`;  // Count
        html += `<td class="text-right td_Missing">0</td>`;  // Missing
        html += `<td class="text-right td_Spare">0</td>`;  // Spare
        html += `<td class="text-right td_MissingMoney">$0.00</td>`;  // Missing Money
        html += `<td class="text-right td_SpareMoney">$0.00</td>`;  // Spare Money
        html += `<td class="badge"><span class="badge badge-success"><i class="fa fa-check"></i> C</span></td>`;  // Status
        html += `</tr>`;


        return html;
    }


});



let suggestions = [];


function DataSueggestions() {

    var Id = dataValues.Inventory

    //console.log(Id);


    showLoading(labels.processing);


    var request = $.ajax({
        url: urls.GetSuggestions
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

        if (data === 3) {
            alertModal(labels.warning, labels.AdjustError3, 'fa fa-times-circle');

            hideLoading();
            return;
        }

        if (data === 4) {
            alertModal(labels.warning, labels.AdjustError4, 'fa fa-times-circle');

            hideLoading();
            return;
        }
        suggestions = data;

        //console.log(suggestions);
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {

        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}
























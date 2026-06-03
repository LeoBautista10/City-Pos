
'use stric';
$(start);

let TotalPagesInItems = 1, CurrentPageInItems = 1;
let ItemsLoaded = false;
let CountLoaded = false;
let ConciliationLoaded = false;
const $tableAuditInventotyItems = $('#dtAuditInventotyItems');

function start() {

    $('#myTab').on('shown.bs.tab', function (event) {

        switch (event.target.id) {
            case 'general-tab':
                if (ItemsLoaded === false) {
                    getAuditItems();
                }
                break;
            case 'navCount':
                if (CountLoaded === false) {
                    getAuditCounts();
                }
                break;
        }
      
        
    });
    $('#search').keyup(searh);

    switch (datavalues.action) {
        case 'Detail':
            $('#AuditInventoryFrm :input').prop('disabled', true);
       
            break;
        case 'AddSanctions':
            $('#btnSave').click(save);
            break;
        case 'Summary':
            $('#nav-sanctions :input').prop('disabled', true);
            $('#btnSave').click(save);
            $('.MissingOrSurplus').change(MissingOrSurplusChange);
            break;
        case 'Authorization':

            $('.percentageToPaySeller').change(percentageToPaySellerChange);
            $('#nav-sanctions :input').prop('disabled', true);
            $('#nav-summary :input').prop('disabled', true);
            $('#btnSave').click(save);
            break;
        case 'UploadContract':
            $('#nav-sanctions :input').prop('disabled', true);
            $('#nav-summary :input').prop('disabled', true);
            $('#nav-Authorization :input').prop('disabled', true);
            $('#btnSave').click(save);
            break;
        case 'Conciliation':
            $('#nav-sanctions :input').prop('disabled', true);
            $('#nav-summary :input').prop('disabled', true);
            $('#nav-Authorization :input').prop('disabled', true);
            getConciliation();
            $('#btnSave').click(function () {
                Swal.fire({
                    icon: "question",
                    title: "¿Desea conciliar inventario?",
                    html:"<b>Una vez conciliado no se pueden revertir los impactos al invetario!</b>",
                    showDenyButton: true,
                    confirmButtonText: "Guardar",
                    denyButtonText: `Cancelar`
                }).then((result) => {
                    /* Read more about isConfirmed, isDenied below */
                    if (result.isConfirmed) {
                        save();
                    } else{
                        return;
                    }
                });
            });
            break;

    }

    $('.fixed-table-toolbar :input').prop('disabled', false);
    
  
   
}



function save() {

    switch (datavalues.action) {
     
        case 'Authorization':
            let tbDataAutorizationTrs = $('#dtAutorizationPaySellersP>tbody>tr');

            if (tbDataAutorizationTrs == null || tbDataAutorizationTrs.length == 0)
                return;

            let total = 0;
            $.each(tbDataAutorizationTrs, function (index, tr) {
                let percentage = $(tr).find('input.percentage').val();
                if (percentage !== '' && percentage !== null) {
                    percentage = parseFloat(percentage);
                    total += percentage;
                }

            });

            if (total < 100) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: "La suma de los porcentajes debe ser el 100%",
                    timer: 2000,
                });
                return;
            }
            break;
        case 'UploadContract':
            break;
        case 'Conciliation':
          
            let Id = $('#Id').val();
            if (!Id)
                return;

            showLoading(labels.processing);
            var request = $.ajax({
                url: urls.SaveConciliation
                , method: 'POST'
                , data: {
                    Id,
                }
                , cache: false
            });

            request.done(function (data) {
                
                if (data === 1) {

                    Swal.fire({
                        icon: "success",
                        title: "Conciliación satisfactoria!!",
                        timer: 4000,
                    }).then(() => {
                        window.location.replace(urls.InveotryAuditIndex);
                    })



                } else {
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        html: labels.anUnexpectedError,
                        timer: 2000,
                    });
                }
                hideLoading();
             
                return;
               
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
            return;
            break;

    }

    showLoading(labels.processing);
    $("#btnSave").hide();
    $('#AuditInventoryFrm :input').prop('disabled', false);
    $('#AuditInventoryFrm').submit();
}
function toggleChild(parentId) {
    $('.child-' + parentId).toggle();
    $('#parent-IconToggle-' + parentId).toggleClass("fa-caret-right fa-caret-down");
}

function getAuditItems(NextPage = false) {
    //

    if (ItemsLoaded === true)
        return;

    let Id = $('#Id').val();

    if (Id === null || Id === "" || Id === undefined)
        return;

    //showLoading(labels.processing);

    if (NextPage)
        CurrentPageInItems++;

    var request = $.ajax({
        url: urls.GetAuditItems
        , method: 'POST'
        , data: {
            Id,
            PageNumber: CurrentPageInItems
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            //hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });

            return;
        }

        $tableAuditInventotyItems.bootstrapTable('append', data.Data);
        if (NextPage == false)
            TotalPages = data.ToTalPages;
       // hideLoading();

        if (TotalPages > CurrentPageInItems) {
            getAuditItems(true);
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

function getAuditCounts() {

    if (CountLoaded === true)
        return;

    $('#dtInventoryAuditCount>tBody').html('');
    let Id = $('#Id').val();

    if (Id === null || Id === "" || Id === undefined)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetCountAudit
        , method: 'POST'
        , data: {
            Id,
        }
        , cache: false
    });

    request.done(function (data) {

        if (data === 0) {
        
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }
        $('#dtInventoryAuditCount>tBody').html(data);
        CountLoaded = true;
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

function getConciliation() {

    if (CountLoaded === true)
        return;

    $('#dtConciliation>tBody').html('');
    let Id = $('#Id').val();

    if (Id === null || Id === "" || Id === undefined)
        return;

    showLoading(labels.processing);



    var request = $.ajax({
        url: urls.GetConciliationAudit
        , method: 'POST'
        , data: {
            Id,
        }
        , cache: false
    });

    request.done(function (data) {

        if (data === 0) {

            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }
        $('#dtConciliation>tBody').html(data);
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

function downloadFileCount(InventoryId, Folio) {
    if (!InventoryId)
        return;

    let inputOptions = {
        "Complete": "Completo",
        "Diferences": "Sólo Diferencias"
    }
    Swal.fire({
        icon: "question",
        title: `¿Como desea descargar el archivo?`,
        input: "radio",
        inputOptions,
        inputValidator: (value) => {
            if (!value) {
                return "Favor de seleccionar una Opción!";
            }
        },
        allowOutsideClick: false,
        showCancelButton: true,
        confirmButtonText: "Descargar",
        cancelButtonText: labels.Cancel,
    }).then((result) => {
        if (result.isConfirmed === true)
            downloadExcel(InventoryId, result.value === 'Complete');
    });
}

function downloadExcel(InventoryId, complete) {
    const url = `${urls.GetFileExcel}?InventoryId=${InventoryId}&Complete=${complete}`;
    window.location.href = url;
}

function searh() {
    var value = $(this).val().toLowerCase();
    $("#dtInventoryAuditCount>tbody>tr").filter(function () {
        $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
    });
}

function MissingOrSurplusChange(e) {
    
    let FromMissingMoney = $(this).hasClass('MissingMoney');

    if (FromMissingMoney) {
        let val = $(this).val();

        if (val > 0) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "No se permiten valores positivos",
                timer: 2000,
            });
            $(this).val(0);
            return;
        }
    } 

    let tr = $(this).parent().parent().parent();
    let MissingMoney = tr.find('input.MissingMoney').val();
    let SpareMoney = tr.find('input.SpareMoney').val();
    MissingMoney = parseFloat(MissingMoney);
    SpareMoney = parseFloat(SpareMoney);

     tr.find('input.ToPay').val((MissingMoney + SpareMoney).toFixed(2));

    TotalesSummary();

}

function TotalesSummary() {
    let TotalMultas = $('#TotalMultas').val();

    if (TotalMultas === "")
        TotalMultas = 0;
    else
        TotalMultas = parseFloat(TotalMultas);

    let faltantes = 0;
    let sobrantes = 0;
    let trs = $('#dtSummaryAudit>tbody>tr')
    $.each(trs, function (index, _tr) {
        let tr = $(_tr);
        let MissingMoney = tr.find('input.MissingMoney').val();
        let SpareMoney = tr.find('input.SpareMoney').val();
        MissingMoney = parseFloat(MissingMoney);
        SpareMoney = parseFloat(SpareMoney);

        let faltante = MissingMoney + SpareMoney;

        faltantes += faltante > 0 ? 0 : faltante;
        

    });
    $('#FaltanteInvetario_txt').text("$ " + faltantes.toFixed(2));
    $('#diferenciaPagarTxt').text("$ "+(faltantes  + TotalMultas).toFixed(2));

}

function percentageToPaySellerChange() {
    let Percetange = $(this).val();
    if (!Percetange)
        return;
    let tr = $(this).parent().parent().parent();

    Percetange = parseFloat(Percetange);

    let ToTalPendingTopay = $('#ToPayInventory').val();

    if (ToTalPendingTopay)
        ToTalPendingTopay = parseFloat(ToTalPendingTopay);

    let ToPay = (ToTalPendingTopay * Percetange) / 100;
    tr.find('input.QuantityToPaySeller').val(ToPay);
}

function AddSellers() {

    let sellers = $('#dtAutorizationPaySellersP>tbody>tr :input.UserdId')
    if (sellers !== "" && sellers !== null && sellers != undefined) {
        let sellerIds = [];
        $.each(sellers, function (index, data) {
            sellerIds.push($(data).val());
        });
        $('#Modal_Sellers').val(sellerIds).change();
    }

    $('#modalSellers').appendTo('body').modal('show');
}


function saveSellers() {
    let sellers = $('#Modal_Sellers').val();
    let Id = $('#Id').val();

    if (Id === null || Id === "" || Id === undefined)
        return;

    if (sellers === "" || sellers === null || sellers === undefined) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: 'Debe de dejar almenos un vendedor',
            timer: 2000,
        });

    } else {
        $('#modalSellers').appendTo('body').modal('hide');
        $('#dtAutorizationPaySellersP>tbody>tr').remove();
        showLoading(labels.processing);
        var request = $.ajax({
            url: urls.AddSellerToAudit
            , method: 'POST'
            , data: {
                AuditId: Id,
                SellerIds: sellers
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
            $('#dtAutorizationPaySellersP>tbody').append(data);
            $('.percentageToPaySeller').change(percentageToPaySellerChange);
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


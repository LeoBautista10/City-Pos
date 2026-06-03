'use strict';
$(start);

function start() {

    $("#btnSearch").click(search);
    $('#btnGeneric').html('<i class="fas fa-search"></i> ' + labels.search);
    $('#btnGeneric').click(search);
    $('#btnSave').click(save);
    $('.checkByCol').change(checkByColChange)
    //$('.checkByRow').change(checkByRowChange)
    if (dataValues.succesSave === "true" || dataValues.succesSave === "True") {
        Swal.fire({
            icon: "success",
            title: "Ok",
            html: labels.successfullyProcessed,
            timer: 2000,
        })
    }

    $("#btnSave").click(save);
}

function search() {

    let BranchClassification = $('#BranchClassificationId').val();
    let BranchType = $('#BranchType').val();
    let Division = $('#DivisionId').val();
    let Zone = $('#ZoneId').val();
    let State = $('#StateId').val();
    let City = $('#CityId').val();
    let Plaza = $('#PlazaId').val();

    let TypeWarehouse = "";



    showLoading(labels.processing);
    let tbody = $('#dtBranchTypeSales>tbody');
    tbody.html("");
    var request = $.ajax({
        url: urls.GetWarehouses
        , method: 'POST'
        , data: {
            TypeWarehouse,
            BranchClassification,
            BranchType,
            Division,
            Zone,
            State,
            City,
            Plaza,
            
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

        }

        let tbody = $('#dtBranchTypeSales>tbody');
        tbody.append(data);
        console.warn(data);
    });

    request.fail(function (jqXHR, textStatus) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });
    request.always(function () {
        hideLoading();
    });

}

function save() {
    showLoading(labels.processing);
    $("#btnSave").hide();
    $("#BranchTypeSalesForm").submit();
}

function checkByColChange(e) {
    let th = $(this).parent();
    let colparentid = $(th).data("colparentid")
    $('#dtBranchTypeSales>tbody>tr>td.child-' + colparentid + " :input.typeSaleCheckBox")
        .prop('checked', $(this).prop('checked'));;

    
    
}

function checkByRowChange(e) {
    let tr = $(e).parent().parent().parent();
    $(tr).find(':input.typeSaleCheckBox').prop('checked', $(e).prop('checked'));;

}
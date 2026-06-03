$(start);

function start() {
    $("#dtInvoiceP").bootstrapTable('uncheckAll'); 
    $("#btSelectAll").hide();
}

function totalTextFormatter(data) {
    return '<h6><b>Total</b><h6>';
}

function sumFormatter(data) {
    field = this.field;
    var total_sum = data.reduce(function (sum, row) {
        var val = row[field].replace("$", "")
        return (sum) + (parseFloat(val.replace(/,/g, "")) || 0);
    }, 0);
    return "<b>$" + total_sum.toFixed(2).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString() + "</b>";
}

function stateFormatter(value, row, index) {
    if (row.StatusID === "4") {
        return {
            disabled: false
        };
    }
    return value;
}

function DowloadFileId(Id) {
    var url = urls.DownloadFile;
    url = url.replace("ID", String(Id));
    window.open(url, '_blank');
}
 
$('#btnSearch').click(function () {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#CXPForm').submit();
});
 
$('#dtInvoiceP').on('check.bs.table', function (e, row) {
    var sum = parseFloat($("#totalProgram").text().replace("$", "").replace(/,/g, "")) || 0;
    var val = parseFloat(row.AmountER.replace("$", "").replace(/,/g, ""));
    var total = sum + val;
    $("#totalProgram").text("$" + total.toFixed(2).replace(/\d(?=(\d{3})+\.)/g, "$&,"));
});

$('#dtInvoiceP').on('uncheck.bs.table', function (e, row) {
    var sum = parseFloat($("#totalProgram").text().replace("$", "").replace(/,/g, "")) || 0;
    var val = parseFloat(row.AmountER.replace("$", "").replace(/,/g, ""));
    var total = sum - val;
    $("#totalProgram").text("$" + total.toFixed(2).replace(/\d(?=(\d{3})+\.)/g, "$&,"));
});

$('#dtInvoiceP').on('check-all.bs.table', function (e, rows) {
    var total = rows.reduce(function (acc, row) {
        return acc + parseFloat(row.AmountER.replace("$", "").replace(/,/g, ""));
    }, 0);
    $("#totalProgram").text("$" + total.toFixed(2).replace(/\d(?=(\d{3})+\.)/g, "$&,"));
});

$('#dtInvoiceP').on('uncheck-all.bs.table', function (e, rows) {
    $("#totalProgram").text("$0.00");
});


//Funccion de programación. 
$("#btnSelect").click(function () {
    showLoading(labels.processing);
    var list = [];
    $.each($("#dtInvoiceP").bootstrapTable('getSelections'),function (i, item) {
        console.log(item.InvoiceId);
        list.push(item.InvoiceId);
    });
    var model = {
          ProgramDate: $("#ProgramDate").val()
        , Invoices: list
    };

    var request = $.ajax({
        url: urls.UpdateProgram
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            $("#btnSearch").click();

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
});

function EditComment(InvoceId,Id, Comment) { 
    $('#MEditComment').appendTo("body").modal("show");
    $('#InvoiceID').val(InvoceId);
    $('#CommentID').val(Id);
    $('#CommentInvoice').val(Comment);  
}

$("#btnAuthorize").click(function () {
    showLoading(labels.processing);

    var Comment = $("#CommentInvoice").val();

    //if (Comment === "" || Comment === null) {
    //    $('#spanErrorCommentInvoice').addClass('field-validation-error');
    //    $('#spanErrorCommentInvoice').removeClass('field-validation-valid');
    //    $('#CommentInvoice').addClass('input-validation-error');
    //    hideLoading();
    //    return;
    //} else {
    //    $('#spanErrorCommentInvoice').removeClass('field-validation-error');
    //    $('#spanErrorCommentInvoice').addClass('field-validation-valid');
    //    $('#CommentInvoice').removeClass('input-validation-error');
    //}

    var model = {
        InvoceId: $("#InvoiceID").val() ,
        Id: $("#CommentID").val(),
        InovicePComment: $("#cmbInovicePCommentId").val(),
        Comment: Comment
    };

    var request = $.ajax({
        url: urls.EditComment
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data == "1") { 
            $("#btnSearch").click();

        } else if (data == "0") {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        } else {
            if (data == "2") {
                $('#spanErrorCommentInvoice').addClass('field-validation-error');
                $('#spanErrorCommentInvoice').removeClass('field-validation-valid');
                $('#CommentInvoice').addClass('input-validation-error');
                hideLoading();
            } else
                alertModal(labels.error, data, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
});

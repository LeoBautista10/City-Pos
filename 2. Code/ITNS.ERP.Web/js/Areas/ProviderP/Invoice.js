
function optionEx()
{
    if (option.ExpensesPurchaseOrder === "False") {
        $("#pnloption").hide();
    }
}

function AutInvoice(Id, StatusId, TypeInvoiceId, IsLogistic) {
    showLoading(labels.processing);
    $('#MAuthorize').appendTo("body").modal("show");
    $('#InvoiceID').val(Id);
    $('#StatusID').val(StatusId);
    $('#MAuthorizeTitle').text(labels.AutInvoice);
    $('#MAuthorizeMessage').text(labels.AutQuestion);
    $('.CKSendEmail').hide();
    if (TypeInvoiceId === 3 || TypeInvoiceId === 10 || TypeInvoiceId === 36)
    {
        $('.CKOutbound').show();
    }
    else  
    if (TypeInvoiceId === 0 && IsLogistic === 1) {
        $('.CKOutbound').show();
    }
    else {
        $('.CKOutbound').hide();
    }
    hideLoading();
}


function changeboundInvoice(Id, Outbound) {
    showLoading(labels.processing);
    $('#MChange').appendTo("body").modal("show");
    $('#InvoiceID').val(Id); 
    $('#MChangeTitle').text('');
    if (Outbound) {
        $('#OutboundChange_1').prop('checked', true);
    }
    hideLoading();
}

function ReyectInvoice(Id, StatusId, Reception) {
    showLoading(labels.processing); 
    $('#InvoiceID').val(Id);
    $('#StatusID').val(StatusId);

    if (StatusId == 9 && Reception != 0)
    {
        $('#MError').appendTo("body").modal("show");
    }
    else {
        $('.CKSendEmail').show();
        $('.CKOutbound').hide();
        $('#MAuthorize').appendTo("body").modal("show");
        $('#MAuthorizeTitle').text(labels.RejInvoice);
        $('#MAuthorizeMessage').text(labels.RejQuestion);
    }
    hideLoading();
}

function SeeArticle(ItemList) {
    showLoading(labels.processing);
    $('#MPOArticle').appendTo("body").modal("show");
    $("#dtArticlesPP").bootstrapTable('load', ItemList);
    hideLoading();
}

function SeeHistorical(PPinvoiceHistoricalList) {
    showLoading(labels.processing);
    $('#MPOLog').appendTo("body").modal("show");
    $("#dtProcessPO").bootstrapTable('load', PPinvoiceHistoricalList);
    hideLoading();
}
function CurrencyFormatter(value) {
    return "$" + value;
}

function DowloadFileId(Id)
{
    var url = urls.DownloadFile;
    url = url.replace("ID", String(Id));
    window.open(url, '_blank');
}

function POsearch(Id, x , Complement) { 
    $('#InvoiceID').val(Id);
    $('#Complement').val(Complement);  

    if (Complement === 1)
    {
        $('.PnlComplement').show();
        $('.PnlChangeCom').hide();
    }
    else {
        $('.PnlComplement').hide();
        $('.PnlChangeCom').show();
    }
    LoadPO(); 
}

function LoadPO() {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $("#InvoiceID").val(),
        Start: $("#PO_DateStart").val(),
        End: $("#PO_DateEnd").val() 
    };

    var request = $.ajax({
        url: urls.LoadPO
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            $('#MPOsearch').appendTo("body").modal("show");
            $("#dtPoLoad").bootstrapTable('load', data);

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
}

$("#btnSaveCom").click(function () {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $("#InvoiceID").val(),
        PurchaseOrderId: $("#dtPoLoad").bootstrapTable('getSelections')
    };

    var request = $.ajax({
        url: urls.SelectPO
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            //$("#btnSearch").click();
            alertModal(labels.information, labels.successfullyProcessed, "fa fa-check-circle");
            $('#MPOsearch').modal("hide");
            hideLoading();

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
});

function DeletePO(Id) {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $("#InvoiceID").val(),
        PurchaseOrderId: Id
    };

    var request = $.ajax({
        url: urls.DeletePO
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            //$("#btnSearch").click();
            alertModal(labels.information, labels.successfullyProcessed, "fa fa-check-circle");
            $('#MPOsearch').modal("hide");
            hideLoading();

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
}
 
function DeleteNC(Id) {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $("#InvoiceID").val(),
        PPInvoiceNCId: Id
    };

    var request = $.ajax({
        url: urls.DeleteNC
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
}

function ButtonSelect(value, row) {  
    if (row.Received == true) {
        if (row.in_use == false) {
            return '<button type="button" onclick="DeletePO(' + row.Id + ')" class="btn btn-outline-danger btn-xs" >  Eliminar  </button >';
        } 
    }
    else
        if (row.in_use == false) {
            return '<button type="button" onclick="DeletePO(' + row.Id + ')" class="btn btn-outline-danger btn-xs" >  Eliminar  </button >';

        }
    return '';
}

function NCsearch(Id) {
    $('#InvoiceID').val(Id); 
    LoadNC();
}

function LoadNC() {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $("#InvoiceID").val() 
    };

    var request = $.ajax({
        url: urls.LoadNC
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            $('#MNCsearch').appendTo("body").modal("show");
            $("#dtNCLoad").bootstrapTable('load', data);

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
}

function SelectNC(Id) {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $("#InvoiceID").val(),
        Amount: $("#Amount_" + Id).val(),
        NCId: Id
    };

    var request = $.ajax({
        url: urls.SelectNC
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data == 1) {
            $("#btnSearch").click();

        } else {
            alertModal(labels.error, labels.anUnexpectedError + " " + data, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
}

function ButtonSelectNC(value, row) {

    if (row.in_use) {
        return '<button type="button" onclick="DeleteNC(' + row.ID + ')" class="btn btn-outline-danger btn-xs" >  Eliminar  </button >';
    }
    else {
        return '<button type="button" onclick="SelectNC(' + row.ID + ')" class="btn btn-outline-info btn-xs" >  Seleccionar  </button >';
    }

}

function AmountSelectNC(value, row) {
    if (row.in_use) {
        return row.ToPay;
    }
    else {
        return '<input class="form-control text-right" id="Amount_' + row.ID + '" name="Amount" type="number" value="' + row.ToPay.replace('$','') + '">';
    }

 
}

//-------------Autorizacion


$("#btnAuthorize").click(function () {
    showLoading(labels.processing);

    var Comment= $("#CommentInvoice").val();

    if (Comment === "" || Comment === null) {
        $('#spanErrorCommentInvoice').addClass('field-validation-error');
        $('#spanErrorCommentInvoice').removeClass('field-validation-valid');
        $('#CommentInvoice').addClass('input-validation-error');
        hideLoading();
        return;
    } else {
        $('#spanErrorCommentInvoice').removeClass('field-validation-error');
        $('#spanErrorCommentInvoice').addClass('field-validation-valid');
        $('#CommentInvoice').removeClass('input-validation-error');
    }

    var model = {
          PPInvoiceId: $("#InvoiceID").val()
        , PPInvoiceStatusId: $("#StatusID").val()
        , Comment: Comment
        , SendEmail: $("#SendEmail").is(':checked')
        , Outbound: $("#Outbound_1").is(':checked')
    };

    var request = $.ajax({
        url: urls.ChangeStatusInvoice
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data=="1") {
            $("#InvoiceID").val('');
            $("#StatusID").val('');
            $("#CommentInvoice").val('');   
            $('#MAuthorize').appendTo("body").modal("hide"); 
            $("#btnSearch").click();

        } else if (data == "0")
        {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        } else
        {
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


$("#btnAuthorizeBound").click(function () {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $("#InvoiceID").val() 
        , Outbound: $("#OutboundChange_1").is(':checked')
    };

    var request = $.ajax({
        url: urls.ChangeBoundInvoice
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data == "1") {
            $("#InvoiceID").val('');
            $('#MChange').appendTo("body").modal("hide");
            $("#btnSearch").click();

        } else if (data == "0") {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }  
    });
    request.fail(function (jqXHR, textStatus) {
    });
});

$("#btnSearch").click(function () {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#InvoiceForm').submit();
});


//-------------ChangeComInvoice

$("#btnChangeCom ").click(function () {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $("#InvoiceID").val()
    };

    var request = $.ajax({
        url: urls.ChangeComInvoice
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data == "1") {
            $('#Complement').val(1);
            LoadPO();
            $('.PnlComplement').show();
            $('.PnlChangeCom').hide();

        }else if (data == "0") {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        } else {
            alertModal(labels.error, data, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
});

$("#btnSearchCom ").click(function () { LoadPO(); });


function NewPolicy(Id, Thrie) {

    $('#btnTypePolicyBranch').hide();
    $('#btnTypePolicy').show();

    if (Thrie === 0) { 

        showLoading(labels.processing);
        $('#MAuthorizePolicy').appendTo("body").modal("show");
        $('#PPInvoiceID').val(Id);
        hideLoading();

    }
    else
    {
        showLoading(labels.processing);
        $('#MTypePolicy').appendTo("body").modal("show");
        $('#TPInvoiceID').val(Id);  
        hideLoading();
    }
} 

function ChangeTypePolicy(Id) {
    showLoading(labels.processing);
    $('#MTypePolicy').appendTo("body").modal("show");
    $('#TPInvoiceID').val(Id);
    $('#btnTypePolicyBranch').show();
    $('#btnTypePolicy').hide();
    hideLoading();
}

$("#btnTypePolicy").click(function () {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $('#TPInvoiceID').val(),
        TypePolicy: $('#TypeThird_Parties').val()/*, $("input[name=TypeThird_Parties]:checked").val()*/
    };

    var request = $.ajax({
        url: urls.NewPolicy
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data === '1') {
            alertModal(labels.error, labels.successfullyProcessed, "fa fa-check-circle");
            setTimeout($("#btnSearch").click(), 9000000);
        } else if (data === '0') {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        } else {
            alertModal(labels.error, data, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
});


$("#btnTypePolicyBranch").click(function () {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $('#TPInvoiceID').val(),
        TypePolicy: $('#TypeThird_Parties').val() 
    };

    var request = $.ajax({
        url: urls.ChangeTypePolicy
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data === '1') {
            alertModal(labels.error, labels.successfullyProcessed, "fa fa-check-circle");
            setTimeout($("#btnSearch").click(), 9000000);
        } else if (data === '0') {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        } else {
            alertModal(labels.error, data, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
});
 
$("#btnAuthorizePolicy").click(function () {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $("#PPInvoiceID").val(),
        TypePolicy: 0
    };

    var request = $.ajax({
        url: urls.NewPolicy
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        $("#PPInvoiceID").val('');
        $('#MAuthorizePolicy').appendTo("body").modal("hide"); 

        if (data === '1') {
            alertModal(labels.error, labels.successfullyProcessed, "fa fa-check-circle");
            setTimeout($("#btnSearch").click(), 9000000); 
        } else if (data === '0') {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        } else {
            alertModal(labels.error, data, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
});

$("input[name=TypeThird_Parties]").click(function () {
    console.log($("input[name=TypeThird_Parties]:checked").val());
});

function LogSee(Id) { 
    showLoading(labels.processing);

    var model = {
        Id: Id
    };

    var request = $.ajax({
        url: urls.LogSee
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            $('#MNCsearchLog').appendTo("body").modal("show");
            $("#dtLoadLog").bootstrapTable('load', data);

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
}

//Funccion de programación. 
$("#btnAut").click(function () {
    showLoading(labels.processing);
    var list = [];
    var count = 0;
    $.each($("#dt_PPInvoice").bootstrapTable('getSelections'), function (i, item) {
        console.log(item.InvoiceId);
        list.push(item.InvoiceId);
        showLoading(labels.processing);

        var model = {
            PPInvoiceId: item.InvoiceId
            , PPInvoiceStatusId: 2
            , Comment: "Autorizacion automatica"
            , SendEmail: false
            , Outbound: false
        };

        var request = $.ajax({
            url: urls.ChangeStatusInvoice
            , method: "POST"
            , data: model
            , cache: false
        });

        request.done(function (data) {
            if (data == "0") {
                alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
            }
            count = count + 1;
            if (list.length === count) {
                hideLoading();
                $("#btnSearch").click();
            }
        });
        request.fail(function (jqXHR, textStatus) {
        });
    });
});


function ReclaCP(Id) {
    showLoading(labels.processing);

    var model = {
        Id: Id
    };

    var request = $.ajax({
        url: urls.ReclaCP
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
}
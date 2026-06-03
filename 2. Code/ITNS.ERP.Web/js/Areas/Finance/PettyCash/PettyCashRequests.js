'use stric';
$(start);

function start() {
    $('#btnSave').click(save);
    $('#btnGeneric').click(requestSave);

    $('#btnAddToAttend').click(searhFolio);
    $('.btnDeleteFolio').click(DeleteFolioFromTb);

  

    switch (datavalues.Action) {
        case "Create":
        case "Edit":
            $('#btnGeneric').append('<i class="fas fa-dollar-sign"></i> ' + labels.Request)
            break;
        case "Detail":
            $('#PettyCashRequestsForm :input').prop('disabled', true);
            $('#btnSave').hide();
            $('#btnGeneric').hide();
            break;
        case "Authorize":
            $('#PettyCashRequestsForm :input').prop('disabled', true);
            $('#cardAuthorize :input').prop('disabled', false);
            $('#btnGeneric').hide();
            $('#VoucherFile').change(fileSelected);
            $('#Voucher').click(function () { console.warn("xxxx") });
            break;
    }
    

}
function requestSave() {
    $('#btnGeneric').hide();
    $('#SaveAndRequest').val(true);
    save();
}
function save() {

    if (datavalues.Action === "Authorize") {
        var status = $('input[name="Authorization"]:checked').val();
        var CommentsAuthorization = $('#CommentsAuthorization').val();
        if (status === "" || status === undefined) {
            $('input[name="Authorization"]').parent().parent()
                                            .find("span[data-valmsg-for]")
                                            .removeClass("field-validation-valid")
                                            .addClass("field-validation-error")
                .text(labels.Required);

            alertModal(labels.error, labels.MessageToRecject, 'fa fa-times-circle');
            return;
        }

        if (status === "Rejected" && CommentsAuthorization === "") {
            
                alertModal(labels.error, labels.MessageToRecject, 'fa fa-times-circle');
                $('#CommentsAuthorization').addClass("input-validation-error");
            $('#CommentsAuthorization').parent()
                                        .find("span[data-valmsg-for]")
                                        .removeClass("field-validation-valid")
                                        .addClass("field-validation-error")
                                        .text(labels.Required);
                return;
        }
    }

    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#PettyCashRequestsForm :input').prop('disabled', false);
    $('#PettyCashRequestsForm').submit();
}
function searhFolio() {
    let FolioId = $('#FolioId').val();
    if (FolioId === "" || FolioId === null || FolioId == undefined)
        return;



    showLoading(labels.processing);

    if (searchFolioInTb(FolioId) === true) {
        alertModal(labels.error, labels.TheFolioHasAlreadyBeenAdded, 'fa fa-times-circle');
        hideLoading();
        return;
    }
    

    let _token = getToken();

    var request = $.ajax({
        url: urls.GetFolioDataById
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            FolioId: FolioId,
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }

        addFolioToAttend(data, FolioId);
        $('#FolioId').val('').change();
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
}
function addFolioToAttend(dataToadd, FolioId) {
    htmlFolioAttend

    let tbody = $('#dtFoliosToAttend tbody');
    let index = tbody.children().length;

    let html = htmlFolioAttend(index, FolioId, dataToadd.Folio, dataToadd.Comment, dataToadd.Address);
    $(html).appendTo(tbody);

    $('.btnDeleteFolio').click(DeleteFolioFromTb);
}

function htmlFolioAttend(index,FolioId, Folio, Description, Address) {

    let html = '<tr>';
    html += '<td>';
    html += '<input  type="hidden" name="FoliosToAttend[' + index + '].FolioId" data-folioid="" value="' + FolioId + '"/>';
    html += '<input  type="hidden" name="FoliosToAttend[' + index + '].Folio" value=' + Folio + '/>';
    html += '<span>' + Folio+'</span>';
    html += '</td>'
    html += '<td>';
    html += '<input  type="hidden" name="FoliosToAttend[' + index + '].Description" value="' + Description + '"/>';
    html += '<span>' + Description + '</span>';
    html += '</td>'
    html += '<td>';
    html += '<input  type="hidden" name="FoliosToAttend[' + index + '].CustomerCity" value="' + Address + '"/>';
    html += '<span>' + Address + '</span>';
    html += '</td>'
    html += '<td>';
    html += '<button type="button"  class="btn btn-outline-danger btn-xs btnDeleteFolio"><i class="far fa-trash-alt"></i></button>'
    html += '</td>'

    html+='</tr>'

    return html;
}

function searchFolioInTb(folioId) {
    let trs = $('#dtFoliosToAttend>tbody>tr');
    let exist = false;
    $.each(trs, function (index, row) {
        let _folioId = $(row).find('input[data-folioid]').val();

        if (_folioId === folioId)
            exist = true;
    });

    return exist;
}
function DeleteFolioFromTb(e) {
    e.preventDefault();

    var parent = $(this).parent().parent();
    parent.remove();

    var index = 0;
    var tbody = $("#dtFoliosToAttend tbody tr");


    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]/g, index);
            }

            input.attr('id', id).attr('name', name);
        });

        index++;
    });

    
}

function getToken() {
    let token = $('input[name="__RequestVerificationToken"]').val();
    return token;
}

function fileSelected(e) {


    showLoading(labels.processing);
    if (!e.target.files) {
        $("#Voucher").val("");
        hideLoading();
        return;
    }

    if (e.target.files.length === 0) {
        $("#Voucher").val("");
        hideLoading();
        return;
    }

    var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);

    let extensionValid = ['pdf', 'jpg', 'png', 'jpeg'];

    if (!validateImage(fileExtension, extensionValid)) {

        $("#Voucher").val("");
        $(this).val(null);
    } else {
        $("#Voucher").val(fileName);
    }
    hideLoading();
}

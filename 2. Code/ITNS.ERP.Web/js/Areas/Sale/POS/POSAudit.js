'use stric';
$(start);
function start() {
    $('.auditFile').change(auditFileSelected);
}

function auditFileSelected(e) {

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


    let file = e.target.files;
    let fileName = file[0].name;
    let fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);

    let extensionValid = ['pdf', 'jpg', 'png', 'jpeg', 'gif'];

    let extensions = e.target.dataset.extensions;
    if (extensions !== null && extensions !== undefined && extensions !== "" && extensions.length > 0) {
        extensionValid = extensions.split(',');
    }

    let dtFilesAuditable = $('#dtFilesAuditable>tbody>tr :input.auditfilename');

    let FileExisteInTb = false;
    $.each(dtFilesAuditable, function (index, val) {
        let _fileName = $(val).val();

        if (_fileName !== "" && _fileName !== null && _fileName !== undefined) {
            if (fileName == _fileName) {
                FileExisteInTb = true;
                return;
               
                
            }
        }

    });

    if (FileExisteInTb === true) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.TheFileIsAlreadyUploaded,
            timer: 5000,
        });
        (groupInput).find('input[data-auditfilename]').val("");
        $(this).val(null);
        hideLoading();
        return;
    }

    if (!validateImage(fileExtension, extensionValid)) {

        $(groupInput).find('input[data-auditfilename]').val("");
        $(this).val(null);
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.OnlyFile + ": " + extensionValid.join(','),
            timer: 5000,
        });

        return;
    }



    let fileSize = file[0].size;//Bytes
    let maxMbImg = 5000000;///5 mb
    if (fileSize > maxMbImg) {
        (groupInput).find('input[data-auditfilename]').val("");
        $(this).val(null);
        
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: "Rebasa el peso permitido(5MB)",
            timer: 5000,
        });
        hideLoading();
        return;
    }


        $(groupInput).find('input[data-auditfilename]').val(fileName);
        hideLoading();
   

}


function verifyAuditFiles() {
    let result = true;
    let auditFile = document.querySelectorAll('.auditFile');
    for (var i = 0; i < auditFile.length; i++) {
        if (auditFile[i].files.length == 0) {
            result = false;
        }
    }
    return result;
}
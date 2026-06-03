'use stric';
$(start);

function start() {
    $("#btnSearch").click(search);

}

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#POSForm').submit();
};
function statusChanged(select, id) {
    var selectedValue = select.value;
    var errorSpan = document.getElementById("Error_" + id);
    var comments = document.getElementById("comments_" + id).value;
    if (selectedValue === "2" && comments==="") {
        errorSpan.innerText =labels.Required;
        errorSpan.style.display = "inline";
        return;
    } else {
        errorSpan.innerText = "";
        errorSpan.style.display = "none";
    }
    Save(id, selectedValue, comments)


}


function validateComments(textArea, id) {
    var comments = textArea.value.trim();
    var statusId = document.getElementById("status_" + id).value;
    if (comments !== "" && statusId==="2") {
        Save(id, statusId, comments)
    }
}


function Save(id, selectedValue, comments) {

    if ((id === null || id === '') && (selectedValue === null || selectedValue === ''))
        return;


    showLoading(labels.processing);
    let _token = getToken();
    let request = $.ajax({
        url: urls.Save
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            Id: id,
            StatusId: selectedValue,
            Comment: comments

        }
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data === 0) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });

            return;
        }
        Swal.fire({
            icon: "success",
            title: labels.successfullyProcessed,
            //html: labels.failConnectServer,
            timer: 2000,
        }).then((res) => {
            search();
        });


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

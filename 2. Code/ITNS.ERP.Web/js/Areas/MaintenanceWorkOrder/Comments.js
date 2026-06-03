

'use strict';
$(start);

function start() {


}


function saveComment(Id) {

    const comment = document.querySelector('textarea[name="Comment"]').value;
    const fileInput = document.getElementById("Images");

    if (!comment && fileInput.files.length === 0) {
        Swal.fire({
            icon: 'warning',
            title: 'Atención',
            text: 'Escribe un comentario o selecciona imágenes',
            confirmButtonText: 'OK'
        });
        return;
    }

    let formData = new FormData();

    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
    formData.append("__RequestVerificationToken", token);
    formData.append("Id", Id);
    formData.append("Comment", comment);


    for (let i = 0; i < fileInput.files.length; i++) {
        formData.append("Images", fileInput.files[i]);
    }

    fetch(urls.AddComments, {
        method: 'POST',
        body: formData
    })
        .then(res => {
            if (res.ok) {
                document.querySelector('textarea[name="Comment"]').value = "";

             
                fileInput.value = "";
                location.reload();
            }
        });
}
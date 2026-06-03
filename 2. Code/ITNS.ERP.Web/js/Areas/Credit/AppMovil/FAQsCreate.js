'use strict';
$(function () {
    tinymce.init({
        selector: "#MensajeDetalle"
        , plugins: [
            "lists link  preview searchreplace fullscreen table paste textcolor autoresize",
            "pagebreak searchreplace visualblocks code fullscreen"
        ]
        , toolbar: "undo redo | styleselect | bold italic | forecolor backcolor | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | pagebreak link  preview"
        , autoresize_max_height: 450
        , autoresize_min_height: 260
        , readonly: false
    });

});

function convertToBase64AndPreview(event) {
    var input = event.target;
    if (input.files && input.files[0]) {
        var file = input.files[0];
        var validTypes = ["image/jpeg", "image/jpg"];
        var maxSizeInBytes = 5 * 1024 * 1024;

        if (!validTypes.includes(file.type)) {
            Swal.fire({
                icon: 'error',
                title: 'Archivo inválido',
                text: 'Solo se permiten imágenes JPEG o JPG.',
            });
            input.value = "";
            return;
        }

        if (file.size > maxSizeInBytes) {
            Swal.fire({
                icon: 'warning',
                title: 'Archivo muy grande',
                text: 'Archivo: ' + file.name + ' rebasa el peso permitido (5MB).',
            });
            input.value = "";
            var preview = document.getElementById('imagePreview');
            preview.src = "";
            preview.style.display = "none";

            document.getElementById('ImagenBase64').value = "";
            document.getElementById('MimeType').value = "";

            return;
        }


        var reader = new FileReader();
        reader.onload = function (e) {
            var result = e.target.result;
            var preview = document.getElementById('imagePreview');
            preview.src = result;
            preview.style.display = 'block';

            var mimeType = result.substring(result.indexOf(":") + 1, result.indexOf(";"));
            var base64String = result.split(',')[1];

            document.getElementById('ImagenBase64').value = base64String;
            document.getElementById('MimeType').value = mimeType;
        };

        reader.readAsDataURL(file);
    }
}





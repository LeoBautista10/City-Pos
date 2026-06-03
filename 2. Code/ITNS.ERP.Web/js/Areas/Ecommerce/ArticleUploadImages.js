'use strict';
$(start);

function start() {
    $('.fileToUploadValidationTypeProyect').change(UploadFilesValidationInfoTypeProject);
    $('#btn_DeleteCofirm').click(ImageDelete);
}

function UploadFilesValidationInfoTypeProject(e) {

    if (!e.target.files)
        return;

    showLoading(labels.processing);

    var files = e.target.files;
    var fileName = files[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);
    var extensionIsValid = false;
    var extensions = ['jpeg', 'jpg', 'png'];

    extensionIsValid = validateImage(fileExtension, extensions);

    if (extensionIsValid) {

        var reader = new FileReader();
        var img_base64 = "";
        reader.onload = function (e) {
            //$('#blah').attr('src', e.target.result);
            img_base64 = e.target.result;

            var tbody = $('#Tb_filesValidationTypeProject tbody');
            var index = tbody.children().length + 1;
            var html = '<tr><td>  <img id="" class="img-thumbnail" width="200" height="200" src=' + img_base64 + ' alt="" />' + fileName + '</td>';
            html = html + "<td><div class='widget-toolbar' role='menu'><a href='#' class='btn btn-outline-danger btn-xs' id='btnUploadDelete[" + index + "]'>";
            html = html + '<i class="fa fa-trash-alt"></i></a></div></td></tr>';

            var inputFile = $('#inputsFileValidationTypeProyect');
            var inputHtml = "<input name='fileToUploadValidationTypeProyect' id='fileToUploadValidationTypeProyect[" + index + "]' accept='image/x-png,image/jpeg' type='file' class='fileToUploadValidationTypeProyect'/>";

            $(inputHtml).appendTo(inputFile);
            $(html).appendTo(tbody).show(800);;

            $(this).hide();
            var inputAdd = document.getElementById('fileToUploadValidationTypeProyect[' + index + ']');
            $(inputAdd).change(UploadFilesValidationInfoTypeProject);

            var buttonDelete = document.getElementById('btnUploadDelete[' + index + ']');
            $(buttonDelete).click(function (e) {
                e.preventDefault();
                var tbody = $('#Tb_filesValidationTypeProject tbody');
                var MaxIndex = tbody.children().length;

                var parent = $(this).parent().parent().parent();

                var stringId = $(this)[0].id;
                var index = stringId.replace(/\D+/g, '');

                var input = document.getElementById('fileToUploadValidationTypeProyect[' + index + ']');

                parent.remove();
                $(input).remove();

                updateIndexesTb_filesValidationTypeProject(MaxIndex);
            });
        }
        reader.readAsDataURL(files[0]);
        hideLoading();
    
    } else {
        hideLoading();
        $(this).val(null);
        return alertModal(labels.fileExtensionError, labels.OnlyFile , 'fa fa-times-circle');
    }
}


function updateIndexesTb_filesValidationTypeProject(MaxIndex) {
    var index = 1;
    var tbody = $('#Tb_filesValidationTypeProject tbody tr');

    $.each(tbody, function (a, b) {
        var c = $(b);
        c.find('a').each(function (i, element) {
            var a = $(element);

            var id = a.attr('id');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            a.attr('id', id);
        });
        c.find('.btnAddUploadDirect').each(function (i, element) {
            var a = $(element);

            var id = a.attr('id');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            a.attr('id', id);
        });
        index++;
    });

    var index2 = 0;
    var inputsFile = $('.fileToUploadValidationTypeProyect');
    $.each(inputsFile, function (a, b) {
        var c = $(b);
        c.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index2);
            }

            input.attr('id', id);
            index2++;

            if (index2 === MaxIndex) {
                input.show();
            }
        });
    });
}

function imageEnabledDisabled(Id, Active) {



    if (Id == null || Id === "" || Active === null || Active === "")
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.DisabledEnabledImage
        , method: 'POST'
        , cache: false
        , data: { Id: Id, Active: Active }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        hideLoading();
        alertModal(labels.successfullyProcessed, labels.successfullyProcessed, '');
        location.reload();
        
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

//function ImageDelete(Id) {

//    if (Id == null || Id === "" )
//        return;

//    showLoading(labels.processing);

//    var request = $.ajax({
//        url: urls.DeleteImage
//        , method: 'POST'
//        , cache: false
//        , data: { Id: Id }
//    });

//    request.done(function (data) {
//        if (data === 0) {
//            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
//            hideLoading();
//            return;
//        }
//        hideLoading();

//        alertModal(labels.successfullyProcessed, labels.successfullyProcessed, 'far fa-check-circle');

//        location.reload();
        
//    });

//    request.fail(function (jqXHR, textStatus) {
//        hideLoading();
//        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
//    });
//}




//****************************

function OpenModalConfirmDelete(Id,Variant) {
    $('#IdDeleteImage').val(Id);
    $('#IdVariant').val(Variant);
    $('#modalQuestionDeleteIMG').appendTo('body').modal('show');
    //Abrir modal
}

function ImageDelete() {

    var Id = $('#IdDeleteImage').val();
    var VariantId = $('#IdVariant').val();
    if (Id == null || Id == "")
        return;
    $('#modalQuestionDeleteIMG').appendTo('body').modal('hide');




    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.DeleteImage
        , method: 'POST'
        , cache: false
        , data: { Id: Id, VariantId:VariantId }
    });

    request.done(function (data) {
        if (data === 0) {
            alert(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }        
        hideLoading();

        alertModal(labels.successfullyProcessed, labels.successfullyProcessed, 'far fa-check-circle');
        location.reload();

       

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
}


//const dataTransfer = new DataTransfer();
//const variantContainer = document.getElementById("VariantContainer");

//function addFiles(input, variantId) {

//    Array.from(input.files).forEach(file => {

//        dataTransfer.items.add(file);

//        const hidden = document.createElement("input");
//        hidden.type = "hidden";
//        hidden.name = "VariantIds";
//        hidden.value = variantId;

//        variantContainer.appendChild(hidden);

//        preview(file, variantId);
//    });

//    document.getElementById("Images").files = dataTransfer.files;
//    input.value = "";
//}

//function preview(file, variantId) {

//    const reader = new FileReader();
//    reader.onload = e => {

//        const col = document.createElement("div");
//        col.className = "col-3 mb-2";

//        const img = document.createElement("img");
//        img.src = e.target.result;
//        img.className = "img-thumbnail";
//        img.style.height = "100px";
//        img.style.objectFit = "cover";

//        col.appendChild(img);
//        document.getElementById("preview_" + variantId).appendChild(col);
//    };

//    reader.readAsDataURL(file);
//}
const dataTransfer = new DataTransfer();
const hiddenVariant = document.getElementById("HiddenVariantContainer");


function rebuildDataTransfer(removeIndex) {

    const newDT = new DataTransfer();

    Array.from(dataTransfer.files).forEach((file, index) => {
        if (index !== removeIndex) {
            newDT.items.add(file);
        }
    });

    dataTransfer.items.clear();
    newDT.files && Array.from(newDT.files).forEach(f => dataTransfer.items.add(f));

    document.getElementById("Images").files = dataTransfer.files;
}

function addFiles(input, variantId) {

    const preview = document.getElementById("preview_" + variantId);
    if (!preview) return; // blindaje

    Array.from(input.files).forEach(file => {

        const index = dataTransfer.files.length;
        dataTransfer.items.add(file);

        // Hidden VariantId
        const vInput = document.createElement("input");
        vInput.type = "hidden";
        vInput.name = "VariantIds";
        vInput.value = variantId;
        vInput.dataset.index = index;
        hiddenVariant.appendChild(vInput);

        const reader = new FileReader();
        reader.onload = e => {

            const col = document.createElement("div");
            col.className = "col-md-3 mb-2 text-center preview-item";
            col.dataset.index = index;

            col.innerHTML = `
                <img src="${e.target.result}"
                     class="img-fluid border"
                     style="max-height:120px" />
                <button type="button"
                        class="btn btn-sm btn-outline-danger mt-1"
                        onclick="removeNewImage(${index})">
                    Eliminar
                </button>
            `;

            preview.appendChild(col);
        };

        reader.readAsDataURL(file);
    });

    document.getElementById("Images").files = dataTransfer.files;
    input.value = "";
}

function addFilesNoVariant(input) {

    const preview = document.getElementById("preview_simple");
    if (!preview) return;

    Array.from(input.files).forEach(file => {

        const index = dataTransfer.files.length;
        dataTransfer.items.add(file);

        const reader = new FileReader();
        reader.onload = e => {

            const col = document.createElement("div");
            col.className = "col-md-3 mb-2 text-center preview-item";
            col.dataset.index = index;

            col.innerHTML = `
                <img src="${e.target.result}"
                     class="img-fluid border"
                     style="max-height:120px" />
                <button type="button"
                        class="btn btn-sm btn-outline-danger mt-1"
                        onclick="removeNewImage(${index})">
                    Eliminar
                </button>
            `;

            preview.appendChild(col);
        };

        reader.readAsDataURL(file);
    });

    document.getElementById("Images").files = dataTransfer.files;
    input.value = "";
}

function removeNewImage(index) {

    
    const item = document.querySelector(`.preview-item[data-index='${index}']`);
    if (item) item.remove();

 
    const hidden = document.querySelector(
        `#HiddenVariantContainer input[data-index='${index}']`
    );
    if (hidden) hidden.remove();

    
    const newDT = new DataTransfer();
    Array.from(dataTransfer.files).forEach((file, i) => {
        if (i !== index) newDT.items.add(file);
    });

    dataTransfer.items.clear();
    Array.from(newDT.files).forEach(f => dataTransfer.items.add(f));

    document.getElementById("Images").files = dataTransfer.files;

   
    document.querySelectorAll(".preview-item").forEach((el, i) => {
        el.dataset.index = i;
        el.querySelector("button")
            .setAttribute("onclick", `removeNewImage(${i})`);
    });

    document.querySelectorAll("#HiddenVariantContainer input").forEach((el, i) => {
        el.dataset.index = i;
    });
}

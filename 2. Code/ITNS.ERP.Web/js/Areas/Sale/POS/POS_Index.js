'use stric';
$(start);
const extensionValid = ['jpg', 'png', 'jpeg', 'gif'];
function start() {
    $("#btnSearch").click(search);


    if (dataValues.GenerateTicketId !== "" && dataValues.GenerateTicketId !== null) {
        window.open(urls.TicketPDF, "_blank")
    }

    $("#files-close-ecommerce").change(filesCloseEcommerceChange);
}

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#POSForm').submit();
};

function FinishExpireSaleLayaway(saleId) {
    if (saleId == null || saleId == "" || saleId == undefined)
        return;

    Swal.fire({
        title: "La venta se finalizara, favor de dar una observacion",
        input: "textarea",
        inputAttributes: {
            autocapitalize: "on",

            //required: 'true'
        },
        showDenyButton: true,
        denyButtonText: labels.cancel,
        showCancelButton: false,
        confirmButtonText: labels.save,
        showLoaderOnConfirm: true,
        allowOutsideClick: false,
        preConfirm: async (value) => {
            if (!value) {
                Swal.showValidationMessage(labels.Required)
                return;
            }

     
        },
        //allowOutsideClick: () => !Swal.isLoading()
    }).then((result) => {
        console.log(result);
        if (result.isConfirmed) {

            saveFinishExpireSaleLayaway(saleId, result.value);
        }
    });

   

   
}


function saveFinishExpireSaleLayaway (saleId, Comments){
     showLoading(labels.processing);



    let _token = getToken();
    let request = $.ajax({
        url: urls.CloseLayawayExpired
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            Id: saleId,
            Comments: Comments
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


function UpdateImei(PosId) {

    showLoading(labels.processing);
    GetDataImei(PosId).then((response) => {
        hideLoading();
        Swal.fire({
            title: "<strong>Actualizar IMEI</strong>",
            html: `

    <input id="swal-IMEI1" max class="swal2-input" maxlength="50" placeholder="IMEI 1" >

    <input id="swal-IMEI2" class="swal2-input" maxlength="50" placeholder="IMEI 2">
  `,
            allowOutsideClick: false,
            focusConfirm: false,
            confirmButtonText: labels.save,
            showCancelButton: true,
            denyButtonText: labels.cancel,
            preConfirm: () => {

                let IMEI1 = document.getElementById("swal-IMEI1").value;
                let IMEI2 = document.getElementById("swal-IMEI2").value;

                if (IMEI1 === "" && IMEI2 === "") {
                    Swal.showValidationMessage(`Favor de ingresar al menos un imei`);
                    return;
                }


                return [IMEI1, IMEI2];


            }
        }).then((formValues) => {
            if (formValues.isConfirmed === true) {

                let ime1 = formValues.value[0];
                let ime2 = formValues.value[1];

                showLoading(labels.processing);
                saveUpdateImei(PosId, ime1, ime2).then((response) => {
                    hideLoading();

                    if (response === 0) {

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
                            title: "Cambio exitoso!",
                            //html: "La recarga se género satisfactoriamente",
                            timer: 3000,
                            allowOutsideClick: false,
                        });
                    



                }).catch((e) => {
                    hideLoading();
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        html: labels.anUnexpectedError,
                        timer: 2000,
                    });
                });


            }
            //Swal.fire(JSON.stringify(formValues));
        });

    }).catch((err) => {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.anUnexpectedError,
            timer: 2000,
        });
    })


   


    //$('#swal-inputPhone1').addClass('integer');
    //$('#swal-inputPhone2').addClass('integer');
    //integer();
    $('#swal-IMEI1').focus();


}

function GetDataImei(PosId) {
    return new Promise((resolve, reject) => {
        var request = $.ajax({
            url: urls.GetPayJoyData
            , method: 'POST'
            , data: {
                __RequestVerificationToken: getToken(),
                PosId,
            }
            , cache: false
        });


        request.done(function (data) {
            resolve(data);
        });

        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
        });
    });
}


function saveUpdateImei(PosId, Imei1, Imei2) {
        return new Promise((resolve, reject) => {
            var request = $.ajax({
                url: urls.UpdatePayJoyImei
                , method: 'POST'
                , data: {
                    __RequestVerificationToken: getToken(),
                    PosId,
                    Imei1, Imei2,
                }
                , cache: false
            });


            request.done(function (data) {
                resolve(data);
            });

            request.fail(function (jqXHR, textStatus) {
                reject(textStatus);
            });
        });
    

}

function openModal_closeEcommerceSale(PosId, Folio, Tracking) {
    $('#FolioEcommerce').text(Folio);
    $('#PosEcommerceId').val(PosId);
    $('#TrackingNumber').text(Tracking);
    $('#ItemsEcommerce>tbody').empty();
    $('#Commets_Ecommerce').val('');
    $('#files-close-ecommerce').val('');
    $('#preview-container-close').empty();

    getInfoEcommerceSale(PosId).then((response) => {
        hideLoading();

        if (response === 0) {

            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }

        let htmlToShow = '';
        $.each(response, function (index, val) {
            htmlToShow+='<tr>'
            if (val.Series!=null && val.Series.length > 0) {

                $.each(val.Series, function (i, serie) {
                    htmlToShow += `<td>${val.ItemDescription}</td><td>${serie}</td>`
                });

            } else {
                htmlToShow += `<td>${val.ItemDescription}</td><td></td>`
            }
            htmlToShow += `<td>${val.Quantity.toFixed(2)}</td>`
        });

        $('#ItemsEcommerce>tbody').append(htmlToShow);
        console.log(response);

        $('#pvModalCLoseEcommerceSale').appendTo('body').modal('show');

    }).catch((e) => {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.anUnexpectedError,
            timer: 2000,
        });



    });
    
}

function getInfoEcommerceSale(PosId) {
    
    return new Promise((resolve, reject) => {
        var request = $.ajax({
            url: urls.GetItemsByPOsEcommerce
            , method: 'POST'
            , data: {
                __RequestVerificationToken: getToken(),
                Id:PosId,
            }
            , cache: false
        });


        request.done(function (data) {
            resolve(data);
        });

        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
        });
    });
}

function filesCloseEcommerceChange() {
    var files = $(this)[0].files;
    $("#preview-container-close").empty();
    let ToCleanIFiles = false;
    if (files.length > 0) {
        for (var i = 0; i < files.length; i++) {

            let Filename = files[i].name;

            var fileExtension = Filename.substring(Filename.lastIndexOf('.') + 1);

            if (!validateImage(fileExtension, extensionValid)) {
                ToCleanIFiles = true;
                break;
            }
            var reader = new FileReader();
            reader.onload = function (e) {

                let htmlPreviewIMG = `<div class='preview'><img src='${e.target.result}'> <button class='deleteCloseImg icon-overlay btn btn-outline-danger' onclick="removeImgCloseInventory(this,'${Filename}')"><i class="fas fa-trash"></i></button></div>`;
                $(htmlPreviewIMG).appendTo("#preview-container-close");
            };
            reader.readAsDataURL(files[i]);
        }

    }

    if (ToCleanIFiles === true) {
        let ExtensionTxt = extensionValid.join(',');
        Swal.fire({
            icon: "warning",
            title: "Archivos con extensión invalida",
            html: `Solo se permiten archivos con extensión ${ExtensionTxt}`,
            allowOutsideClick: false,
            //confirmButtonText: labels.Save,
        }).then((result) => {
            $("#files-close-ecommerce").val("");
            $("#preview-container-close").empty();
        });
    }
}
function removeImgCloseInventory(e, fileName) {
    const dt = new DataTransfer()
    const input = document.getElementById('files-close-ecommerce');
    const { files } = input;

    for (let i = 0; i < files.length; i++) {
        const file = files[i];

        if (file.name !== fileName) {
            dt.items.add(file);
        }
    }
    $(e).parent('.preview').remove();
    document.getElementById('files-close-ecommerce').files = dt.files;


}

function saveCloseEcommerceClick() {

    let inputsToValidte = $('#pvModalCLoseEcommerceSale :input');

    let valid = validateInputs(inputsToValidte);
    if (valid)
        saveCloseEcommerce();
}

function saveCloseEcommerce() {
    let PosEcommerceId = $('#PosEcommerceId').val();
    let Commets_Ecommerce = $('#Commets_Ecommerce').val();
    let fileUpload = $("#files-close-ecommerce").get(0);

    if (PosEcommerceId === null || PosEcommerceId === undefined || PosEcommerceId == "")
        return;

    showLoading(labels.processing);
    let formData = new FormData();
    formData.append('__RequestVerificationToken', getToken());
    formData.append('Id', PosEcommerceId);
    formData.append('Comments', Commets_Ecommerce);

    var files = fileUpload.files;
    for (let i = 0; i < files.length; i++)
        formData.append('FilesClose', files[i]);

    var request = $.ajax({
        url: urls.CloseSaleEcommerce
        , method: 'POST'
        , data: formData
        , cache: false
        , processData: false
        , contentType: false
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


        hideLoading();
        $('#pvModalCLoseEcommerceSale').appendTo('body').modal('hide');

        Swal.fire({
            icon: "success",
            html: labels.successfullyProcessed,
            timer: 2000,
        }).then(() => {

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

function updatePricePJ(PosId, Price) {

    Swal.fire({
        title: "<strong>Actualizar Precio PayJoy</strong>",
        html: `

    <label>Precio actual: ${Price}</label>

    <input id="swal-newPrice" class="swal2-input numeric text-center" type="number" maxlength="50" placeholder="Nuevo Precio">
  `,
        allowOutsideClick: false,
        focusConfirm: false,
        confirmButtonText: labels.save,
        showCancelButton: true,
        denyButtonText: labels.cancel,
        preConfirm: () => {

            let newPrice = document.getElementById("swal-newPrice").value;
           

            if (newPrice === "") {
                Swal.showValidationMessage(`Favor de ingresar le nuevo precio`);
                return;
            } else {

                if (parseFloat(newPrice) <= 0) {
                    Swal.showValidationMessage(`EL nuevo precio debera ser mayor a 0`);
                    return;
                }
            }


            


            return [newPrice];


        }
    }).then((formValues) => {
        if (formValues.isConfirmed === true) {

            let newPrice = formValues.value[0];
            saveUpdatePricePJ(PosId, newPrice);

            
           

        }
        //Swal.fire(JSON.stringify(formValues));
    });
    numeric();
}

function saveUpdatePricePJ(PosId, NewPrice) {
    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.UpdatePricePJ
        , method: 'POST'
        , data: {
            __RequestVerificationToken: getToken(),
            PosId,
            NewPrice
        }
        , cache: false
    });


    request.done(function (response) {
        hideLoading();
            if (response === 0) {

                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        html: labels.anUnexpectedError,
                        timer: 6000,
                    });
                    return;
                }

        if (response === 1) {
            Swal.fire({
                icon: "success",
                title: "Cambio exitoso!",
                //html: "La recarga se género satisfactoriamente",
                timer: 3000,
                allowOutsideClick: false,
            });
        }
    });

    request.fail(function (jqXHR, textStatus) {
           hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.failConnectServer,
                    timer: 6000,
                });
    });
}
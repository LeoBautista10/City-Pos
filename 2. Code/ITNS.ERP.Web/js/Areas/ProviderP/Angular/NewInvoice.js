/*
 *  AngularJS v1.0.5
 */
app.controller("PPInvoices", function ($scope) {
   
});

app.controller('addDivController', function ($scope) {

});

app.directive('addDivDirective', function () {
    return {
        restrict: 'A',
        scope: true,
        template: '<button id="addDiv" class="btn btn-outline-success btn-xs" ng-click="click()" type="button">Agregar Factura</button>',
        controller: function ($scope, $element, $compile) {
            $scope.clicked = 0;
            $scope.click = function () {
                var Count = $('#InvoceFiles .informationType').length;

                $('#InvoceFiles0').find("select").each(function () {
                    $('#' + this.id).select2('destroy');  
                });

                $('.input-group.date').datepicker('destroy');

                var InvoceFiles0 = $('#InvoceFiles0').clone(true); 

                InvoceFiles0.each(function () {
                    if (this.id) {
                        this.val = "";
                        this.id = this.id.replace('0', Count)
                        console.log(this.id);
                    } if (this.name) {
                        this.name = this.name.replace('0', Count)
                        console.log(this.name);
                    }
                });
                 
                InvoceFiles0.find("#Invoice0").each(function () {  
                    this.id = this.id.replace('0', Count)
                    this.innerText = Count + 1;
                    this.val = "";
                }); 

                InvoceFiles0.find("input").each(function () {
                    if (this.id) {
                        this.val = "";
                        this.id = this.id.replace('0', Count)
                        console.log(this.id);
                    } if (this.name) {
                        this.name = this.name.replace('0', Count)
                        console.log(this.name);
                    }
                });

                InvoceFiles0.find("select").each(function () {
                    if (this.id) {
                        this.val = "";
                        this.id = this.id.replace('0', Count)
                        console.log(this.id);
                    } if (this.name) {
                        this.name = this.name.replace('0', Count)
                        console.log(this.name);
                    }
                });
                 
                InvoceFiles0.find("label").each(function () {
                    if (this.htmlFor) {
                        this.val = "";
                        this.htmlFor = this.htmlFor.replace('0', Count)
                        console.log(this.htmlFor);
                    }  
                });

                InvoceFiles0.find("button").each(function () {
                    if (this.id) {
                        this.id = this.id.replace('0', Count)
                        console.log(this.id);
                    } 
                });
                InvoceFiles0.find("div").each(function () {
                    if (this.id) {
                        this.id = this.id.replace('0', Count)
                        console.log(this.id);
                    }
                });
                  
                $('#InvoceFiles').append($compile(InvoceFiles0)($scope));  

                $('#InvoceFiles' + Count).find("select").each(function () { 
                    $('#' + this.id).select2(); 
                });

                $("#FileNameXML" + Count).val('');
                $("#FileNamePDF" + Count).val('');
                $("#FileNameOTHER" + Count).val('');

                $('.input-group.date').datepicker({
                    autoclose: true
                    , language: Language
                    , format: 'yyyy-mm-dd'
                });

                $('#InvoceFiles0').find("select").each(function () { 
                    $('#' + this.id).select2();
                });
                   
                $('.National').change();
            }
        }
    }
});

$(start)

function start() {
    $('.National').change(); 
}
//-------------Archivo
$('.xml').change(function (e) {
    var string = e.target.id.split('_');
    if (string.length > 0) {
        var fileExtension = ['xml'];
        if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

            return false;
        } else {
            var file = this.files[0]
            if (file) {
                $("#FileNameXML" + string[1]).val(file.name);
            }
        }
    }
});

$('.pdf').change(function (e) {
    var string = e.target.id.split('_');
    if (string.length > 0) {
        var fileExtension = ['pdf'];
        if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

            return false;
        } else {
            var file = this.files[0]
            if (file) {
                $("#FileNamePDF" + string[1]).val(file.name);
            }
        }
    }
});

$('.Other').change(function (e) {
    var string = e.target.id.split('_');
    if (string.length > 0) {
        var file = this.files[0]
        if (file) {
            $("#FileNameOTHER" + string[1]).val(file.name);
        }
    }
});

$('#ProviderId').change(function () { 
    getPO();
});

function getPO() {

        showLoading(labels.processing);
        $('#poId').html('');
        var model = {
            Cat_ProviderId_FK: $('#ProviderId').val(),
            Cat_CurrencyId_FK: $('#CurrencyId').val(),
            Third_Parties: true
        };

        var request = $.ajax({
            url: urls.LoadPOinvoice
            , method: "POST"
            , data: model
            , cache: false
        });

        request.done(function (data) {
            hideLoading();
            if (data) {

                $('.poId option').remove();
                $('.poId').append($('<option>', {
                    value: ""
                    , text: labels.select
                }));

                $.each(data, function (i, item) {
                    $('.poId').append($('<option>', {
                        value: item.Value
                        , text: item.Text
                    }));
                });

            } else {
            }
        });
        request.fail(function (jqXHR, textStatus) {
        });
}

$('.National').change(function (e) {
    var string = e.target.id.split('_');
    if (string.length > 0) {
        var PanelId = "#InvoceFiles" + string[1];
        if ($('#' + e.target.id).is(':checked')) {
            if (e.target.id.indexOf("true") >= 0) {
                $(PanelId + ' #PanelNational').show();
                $(PanelId + ' #PanelNationalVs').show();
                $(PanelId + ' .CFDI').hide();
                if ($("#FileNameXML" + string[1]).val() == "") {
                    $(PanelId + '  #PanelFiles' + string[1]).hide();
                }
            }
            else {
                $(PanelId + ' #PanelFiles' + string[1]).show();
                $(PanelId + '  #PanelNational').hide();
                $(PanelId + '  #PanelNationalVs').hide();
                $(PanelId + ' .CFDI').show();
            }
        }
    }
});
 
$('.xml').change(function (e) {
    var file = this.files[0]; 
    var string = e.target.id.split('_');
    var count = parseInt(string[1]) + 1;
    $("#FileNameXML" + string[1]).removeClass("input-validation-error");
    if (file) {
        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file);

        formdata.append("Amount", 0);
        formdata.append("Provider", $('#ProviderId').val());
        formdata.append("Third_Parties", true);
        //formdata.append("Vsr", $('#Invoices_'+ string[1]+'__Vsr_true').is(':checked'));

        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.ValidCFDI);
        xhr.send(formdata);
        xhr.responseType = "json";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4 && xhr.status == 200) {
                var error = "";
                if (xhr.response) {
                    $.each(xhr.response.Error, function (index, value) {
                        error = error + "<li>" + value + "</li>";
                    });
                    if (error != "") {
                        alertModalMD(labels.error + " en Factura " + count, error, "fa fa-check-circle");
                        $("#FileNameXML" + string[1]).val("");
                        $("#Invoices_" + string[1]+"__xml").val("");
                        $("#FileNameXML" + string[1]).addClass("input-validation-error");
                    }
                    else {
                        $("#PanelFiles"+string[1]).show();
                        alertModal(labels.information, labels.InvoiceValid, "fa fa-check-circle");
                    }
                    hideLoading();
                }
                else {
                    $("#PanelFiles" + string[1]).hide();
                    alertModal(labels.information, labels.InvoiceValid, "fa fa-check-circle");
                    hideLoading();
                }

            }
        }
    }
});
 
function alertModalMD(title, message, titleIcon) {
    $("#alertSpanMD").remove();

    if (title != null && title != "")
        $("#AlertTitleMD").text(title);

    if (message != null && message != "") {
        $("#alertMessageMD li").remove();
        $("#alertMessageMD").append(message);
    }

    if (titleIcon != null && titleIcon != "")
        $("#AlertTitleMD").before("<span id='alertSpanMD' style='width: 35px; height: 30px; float: left;'><i style='margin-top: 4px;' class='" + titleIcon + " fa-2x'></i></span>")

    $("#alertModalMD").appendTo("body").modal("show");
}
 
$("#btnSave").click(function () {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#NewComplementInvForm').submit();
});


$('.DeleteInvoice').click(function (e) {

    var string = e.currentTarget.id.split('_');
    var Count = parseInt(string[1]); 
    if (Count != 0) {
        $("#InvoceFiles" + Count).remove(); 
        for (let i = Count; i < $('#InvoceFiles .informationType').length; i++) {

            var CountNext = i + 1;
            var InvoceFiles0 = $('#InvoceFiles' + CountNext);

            InvoceFiles0.each(function () {
                if (this.id) {
                    this.id = this.id.replace(i + 1, i)
                } if (this.name) {
                    this.name = this.name.replace(i + 1, i)
                }
            });

            InvoceFiles0.find("#Invoice" + CountNext).each(function () {
                this.id = this.id.replace(i + 1, i)
                this.innerText = i + 1;
            });

            InvoceFiles0.find("input").each(function () {
                if (this.id) {
                    this.id = this.id.replace(i + 1, i)
                } if (this.name) {
                    this.name = this.name.replace(i + 1, i)
                }
            });

            InvoceFiles0.find("select").each(function () {
                if (this.id) {
                    this.id = this.id.replace(i + 1, i)
                } if (this.name) {
                    this.name = this.name.replace(i + 1, i)
                }
            });

            InvoceFiles0.find("label").each(function () {
                if (this.htmlFor) {
                    this.htmlFor = this.htmlFor.replace(i + 1, i)
                }
            });

            InvoceFiles0.find("button").each(function () {
                if (this.id) {
                    this.id = this.id.replace(i + 1, i)
                }
            });
            InvoceFiles0.find("div").each(function () {
                if (this.id) {
                    this.id = this.id.replace(i + 1, i)
                }
            });
        }
    }
});


$('#xml').change(function (e) {
    $.each(this.files, function (index, value) {
        if (index != 0) {
            $('#addDiv').click();
        }
    });
    $.each(this.files, function (index, value) {
        var file = value;
        var count = index + 1;
        let list = new DataTransfer();
        list.items.add(file);
        let myFileList = list.files;

        $('#Invoices_' + index + '__xml').prop('files', myFileList).change();
        $("#FileNameXML" + index).removeClass("input-validation-error");
        $("#FileNameXML" + index).val(file.name);
        if (file) {
            showLoading(labels.processing);
            var formdata = new FormData();
            formdata.append(file.name, file);
            formdata.append("Amount", 0);
            formdata.append("Provider", $('#ProviderId').val());
            formdata.append("Third_Parties", true);
            //formdata.append("Vsr", $('#Invoices_' + index + '__Vsr_true').is(':checked'));

            var xhr = new XMLHttpRequest();
            xhr.open('POST', urls.ValidCFDI);
            xhr.send(formdata);
            xhr.responseType = "json";
            xhr.onreadystatechange = function () {
                if (xhr.readyState == 4 && xhr.status == 200) {
                    var error = "";
                    if (xhr.response) {
                        $.each(xhr.response.Error, function (index, value) {
                            error = error + "<li>" + value + "</li>";
                        });
                        if (error != "") {
                            alertModalMD(labels.error + " en Factura " + count, error, "fa fa-check-circle");
                            $("#FileNameXML" + index).val("");
                            $("#Invoices_" + index + "__xml").val("");
                            $("#FileNameXML" + index).addClass("input-validation-error");
                        }
                        else {
                            $("#PanelFiles" + index).show();
                            alertModal(labels.information, labels.InvoiceValid, "fa fa-check-circle");
                        }
                        hideLoading();
                    }
                    else {
                        $("#PanelFiles" + index).hide();
                        alertModal(labels.information, labels.InvoiceValid, "fa fa-check-circle");
                        hideLoading();
                    }

                }
            }
        }
    });
});

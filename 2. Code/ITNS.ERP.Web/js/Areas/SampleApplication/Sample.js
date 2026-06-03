'use strict';

$(start);

function start() {
    $(".infoReadOnly :input").prop("disabled", true);
    if ("Model.RequestQuotation == true")
        $(".dataReadOnly").prop("disabled", true);

    $('#cmbmodalProcess').change(changeProcess);

    if (ViewBag.DeteleEngineerProcess != 'False') {
        $("#btnAddEngineer").click(openModal);
        $("#btnModalEngineerAdd").click(addToGrid);
        updateIndexEngineerProcessPost();
    }

    multiSelect()

    if ("ViewBag.Files" == "True")
        addFiles();
}


function multiSelect() {
    var Material = JSON.parse(Html.Raw(Json.Encode(Model.Engineer.MaterialsID)));

    $("#Engineer_MaterialsID").val(Material).change();
}

function addFiles() {
    $("#btnSave").hide();
    $("#fileModal").appendTo('body').modal("show");
    $("#upload_Folio").val(ViewBag.Folio);
    $("#upload_Status").val(ViewBag.Status);
}



/************  Modal Process  **************/
function openModal() {
    clearModal();
    $('#myModal').appendTo('body').modal('show');
}

function clearModal() {
    $("#cmbmodalMachine").html('');
    $("#cmbmodalMachineOptional").html('');
    $("#cmbmodalProcess").val(null).change();
    $("#cmbmodalMachine").val(null).change();
    $("#cmbmodalMachineOptional").val(null).change();
}

function changeProcess() {
    var process = $('#cmbmodalProcess').val();
    $("#cmbmodalMachine").html('');
    $("#cmbmodalMachineOptional").html('');

    if (process !== '' && process !== null) {
        showLoading(labelSample.processing);

        var request = $.ajax({
            url: Url.Action("GetMachineProcess")
            , method: "POST"
            , data: { process: process }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labelSample.error, labelSample.anUnexpectedError, "fa fa-times-circle")
                hideLoading();
                return;
            }

            $('#cmbmodalMachine').append($('<option>', { value: '', text: labelSample.select + '...' }));
            $('#cmbmodalMachineOptional').append($('<option>', { value: '', text: labelSample.select + '...' }));
            $.each(data, function (i, item) {
                $('#cmbmodalMachine').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));

                $('#cmbmodalMachineOptional').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            alertModal(labelSample.error, labelSample.failConnectToServer, "fa fa-times-circle")
            hideLoading();
            $("#btnReturnModal").show();
            $("#btnSave").show();
        });
    }
}

function addToGrid() {
    $("#btnModalEngineerAdd").hide();
    var process = $("#cmbmodalProcess").val();
    if (process == '' || process == null) {
        alertModal(labelSample.warning, labelSample.process, "fa fa-exclamation-triangle");
        $("#btnModalEngineerAdd").show();
        return;
    }

    var machine = $("#cmbmodalMachine").val();
    if (machine == '' || machine == null) {
        alertModal(labelSample.warning, labelSample.machine, "fa fa-exclamation-triangle");
        $("#btnModalEngineerAdd").show();
        return;
    }

    var machineOptional = $('#cmbmodalMachineOptional').val()
    if (machine === machineOptional) {
        alertModal(labelSample.warning, labelSample.engineerError, "fa fa-exclamation-triangle");
        $("#btnModalEngineerAdd").show();
        return;
    }

    showLoading(labelSample.processing);

    var tbody = $('#dtEngineerProcesses tbody');
    var index = tbody.children().length;
    var model = {
        machine: machine
        , optionalMachine: machineOptional
        , order: index
    };

    var request = $.ajax({
        url: Url.Action("AddProcess")
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        var d = data.replace(/Row_ID/g, index);

        $(d).appendTo(tbody);

        var $botonElimina = $(".btnAddProcessDelete");

        $botonElimina.click(function (e) {
            e.preventDefault();
            var parent = $(this).parent().parent().parent();
            parent.remove();

            updateIndexEngineerProcess();
        });

        $("#btnModalEngineerAdd").show();
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        alertModal(labelSample.error, labelSample.failConnectToServer, "fa fa-times-circle")
        hideLoading();
    });

    $("#myModal").modal("hide");
    setTimeout(function () {
        $("#btnModalEngineerAdd").show();
        openModal();
    }, 500);
}

function updateIndexEngineerProcess() {
    var index = 0;
    var tbody = $("#dtEngineerProcesses tbody tr");

    $.each(tbody, function (a, tr) {
        var tr = $(tr);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');
            var value = input.attr('value');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }
            if (name !== undefined) {
                name = name.replace(/[0-9]/g, index);
            }
            if (value !== undefined) {
                var inputName = 'Engineer.Process[' + index + '].Order'
                if (name == inputName) {
                    value = value.replace(/[0-9]/g, index);

                    input.attr('value', parseInt(value) + 1);
                }
            }


            input.attr('id', id).attr('name', name);
        });
        index++;
    });
}

function updateIndexEngineerProcessPost() {
    if (ViewBag.DeteleEngineerProcess != 'False') {
        var $botonElimina = $(".btnAddProcessDelete");
        $botonElimina.click(function (e) {
            e.preventDefault();
            var parent = $(this).parent().parent().parent();
            parent.remove();

            updateIndexEngineerProcess();
        });
    }

    updateIndexEngineerProcess();

    var index = 0;
    var tbody = $("#dtEngineerProcesses tbody tr");

    $.each(tbody, function (a, tr) {
        var tr = $(tr);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/Row_ID/g, index);
            }
            if (name !== undefined) {
                name = name.replace(/Row_ID/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
        index++;
    });
}

//fileUpload(dataFiles);
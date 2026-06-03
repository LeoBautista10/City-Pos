'use strict';

$(start);

function start() {
    $("#btnSave").click(save);
    //$("#Email").change(toggleEmailVisibility);
    //$(".showEmail").hide();

    if (dataValues.action == "Edit" || dataValues.action == "Detail") {
        toggleEmailVisibility();
        togglePushVisibility();
        toggleSMSVisibility();
        toggleWhatsAppVisibility();
    }

    if (dataValues.action == "Detail") {
        $('.infoReadOnly :input').prop("disabled", false);
    }
    
        $("input[name='Email']").change(toggleEmailVisibility);
        $("input[name='Push']").change(togglePushVisibility);
        $("input[name='SMS']").change(toggleSMSVisibility);
        $("input[name='WhatsApp']").change(toggleWhatsAppVisibility);
    

   

    configEditor();

    if (dataValues.action == "Detail") {
        $('#catalogForm :input').prop('disabled', true);
    }


   
}
function save() {
    showLoading(labels.processing);
    $("#btnSave").hide();
    $("#catalogForm").submit();
}

function configEditor() {
    var readOnly = false;
    if (dataValues.action == "Detail")
        readOnly = true;

    tinymce.init({
        selector: "#TemplateEmail"
        , plugins: [
            "lists link  preview searchreplace fullscreen table paste textcolor autoresize",
            "searchreplace visualblocks code fullscreen"
        ]
        , toolbar: "undo redo | styleselect | bold italic | forecolor backcolor | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | link  preview"
        , autoresize_max_height: 450
        , autoresize_min_height: 260
        , readonly: readOnly
    });
}


function toggleEmailVisibility() {
    if ($("#Email_Yes").is(":checked")) {
        $(".showEmail").show();
    } else {
        $(".showEmail").hide();
    }
}


function togglePushVisibility() {
    if ($("#Push_Yes").is(":checked")) {
        $(".showPush").show();
    } else {
        $(".showPush").hide();
    }
}

function toggleSMSVisibility() {
    if ($("#SMS_Yes").is(":checked")) {
        $(".showSMS").show();
    } else {
        $(".showSMS").hide();
    }
}

function toggleWhatsAppVisibility() {
    if ($("#WhatsApp_Yes").is(":checked")) {
        $(".showWhatsApp").show();
    } else {
        $(".showWhatsApp").hide();
    }
}




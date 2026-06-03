'use strict';
$(start);

function start() {

    if (dataValues.Action==="Detail") {
        $('.infoReadOnly :input').prop("disabled", true);
        $('#btnSave').remove();
    }

}
'use strict';
$(start);

function start() {
    $("#btnSearch").click(function () {
        showLoading(Resource.Processing);
        $("#btnSearch").hide();
        $(".FormToSubmit").submit();
    });
}


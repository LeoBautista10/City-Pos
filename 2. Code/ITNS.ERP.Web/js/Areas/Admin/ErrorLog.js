/*
 *  AngularJS v1.0.5
 */
app.controller("LogOptions", function ($rootScope, $scope, $http) {
    $scope.delete = "*";
    $scope.ConfirmDelete = function () {
        showModal('deleteLog');
    }
    $scope.DeleteLog = function () {
        showLoading("Procesando");
        $("#ErrorLogForm").submit();
    }
    $scope.ShowDeleteButton = function () {

        if ($scope.ItemCount == 0)
            return false;

        switch ($scope.delete) {
            case '*':
                return true;
                break;
            case 'controller':
                if ($scope.controller != undefined)
                    return true;
                break;
            case 'process':
                if ($scope.process != undefined)
                    return true;
                break;
        }
        return false;
    }
    $scope.Controllers = aControllers;
    $scope.Process = aProcess;
    $scope.ItemCount = ItemCount;
    $scope.controller = Controller;
    $scope.process = Process;
    if ($scope.controller != '') {
        $scope.delete = 'controller';
    }
    if ($scope.Process != 0) {
        $scope.delete = 'process';
    }
});


'use strict';
$(start);
function start() {
    $("#btnGeneric").html("<i class='fa fa-redo'></i>" + labelErrorLog.update).attr("title", labelErrorLog.updateInfo).click(function () { showLoading(labelErrorLog.readingLog); document.location = '/Admin/ErrorLog'; });
    $("#btnSearch").click(Search);
}

function Search() {
    showLoading(labelErrorLog.processing);
    $("#ErrorLogForm").attr("Action", "/Admin/ErrorLog/Index").submit();
}

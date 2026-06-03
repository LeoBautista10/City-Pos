/*
 *  AngularJS v1.0.5
 */
app.controller("Options", function ($rootScope, $scope, $http) {

    $scope.ConfirmDelete = function () {
        $scope.processText = $("#process option:selected").text();
        showModal('deletePolicies');
    }
    $scope.DeletePolicies = function () {
        showLoading("Procesando");
        $("#OptionsForm").submit();
    }
    $scope.DoProcess = function () {
        if ($scope.process == undefined) {
            ProcessAllPolicies();
        } else {
            processThis($scope.process);
        }
    }


    $scope.Process = PolicyProcess;
    $scope.Processing = Processing;

    //if ($scope.Processing != null) {

    //    var data = $scope.Processing.Data;
    //    var a = data.split("|");
    //    var val = a[0];
    //    val = val.replace("Procesando ", "");

    //    var _this = $("a.policy-process[data-ref='" + parseInt(val) + "']");
    //    _this.show();
    //    _this.find('i').addClass('fa-spin');

    //    var td = _this.parent().parent().find('td:first-child');
    //    if (td != null) {
    //        td.parent().addClass('bg-info').addClass('text-white');
    //    }

    //    showModal('confirmProcess');

    //}

    /*
     *  PIOLAX
     */
    $scope.ConfirmPIOLAX = function () {
        showModal('ProcessPIOLAX');
    }
    $scope.DoProcessPIOLAX = function () {
        showLoading("Procesando");
        $("#PIOLAXForm").submit();
    }

    /*
     *  RE | 
     */
    $scope.ConfirmRE = function () {
        showModal('ConfirmProcessRE');
    }
    $scope.DoProcessRE = function () {
        showLoading("Procesando");
        $("#REForm").submit();
    }

});


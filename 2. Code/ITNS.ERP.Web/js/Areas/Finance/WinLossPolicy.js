/*
 *  AngularJS v1.0.5
 */
app.controller("WinLoss", function ($scope) {

    $scope.data = [];

    $scope.policies = {
        "DateTime": "",
        "Customers": { "Win": 0, "Loss": 0 },
        "Providers": { "Win": 0, "Loss": 0 },
        "Banks": [],
        "ExchangeRate": ""
    };
    
    $scope.DataComplete = function () {

        var result = false;

        if ($scope.data.length == 0)
            return false;

        $scope.policies.DateTime = $("#EndDate").val();
        $scope.policies.ExchangeRate = $("#ExchangeRate").val();
        $scope.policies.Customers.Win = parseFloat($("#Win_C").val());
        $scope.policies.Customers.Loss = parseFloat($("#Lost_C").val());
        $scope.policies.Customers.N_Win = parseFloat($("#NWin_C").val());
        $scope.policies.Customers.N_Loss = parseFloat($("#NLost_C").val());

        $scope.policies.Providers.Win = parseFloat($("#Win_P").val());
        $scope.policies.Providers.Loss = parseFloat($("#Lost_P").val());
        $scope.policies.Providers.NWin = parseFloat($("#NWin_P").val());
        $scope.policies.Providers.NLoss = parseFloat($("#NLost_P").val());

        var c = 0;
        angular.forEach($scope.data, function (record) {
            var TotalMXN = parseFloat(record.TotalMXN);
            if (!isNaN(TotalMXN))
                if (TotalMXN != 0)
                    c++;
        });

        result = c == $scope.data.length;

        return result;
    }
    $scope.ShowConfirmDialog = function () {
        showModal('ConfirmPolicies');
    }
    $scope.CreatePolicies = function () {
        $scope.SetBanks();
        $("#PolicyData").val(angular.toJson($scope.policies));
        showLoading(labels.processing);
        $("#WinLossForm").submit();
    }
    $scope.SetBanks = function () {
        $scope.banks = [];
        angular.forEach($scope.data, function (record) {
            var win = false;
            var TotalMXN = parseFloat(record.TotalMXN);
            var TotalMXN_ToDay = parseFloat(record.TotalMXN_ToDay);
            var Total = parseFloat(record.Total_USD);
            var Diff = parseFloat(TotalMXN_ToDay - TotalMXN);
            if (!isNaN(TotalMXN) && !isNaN(TotalMXN_ToDay)) {
                var r = Diff;
                if (r > 0)
                    win = true;
            }
            var bank = { "id": record.Id, "win": win, "value": Diff, "AmountCap": TotalMXN, "AmountToDay": TotalMXN_ToDay, "AmountUSD": Total }
            $scope.banks.push(bank);
        });
        $scope.policies.Banks = $scope.banks;
    }
});

'use strict';
$(start);
function start() {
    $('#dtBank_WL').on('editable-save.bs.table', function ($el, field, row, index) {
        var scope = angular.element($("#WinLoss")).scope();
        if (scope) {
            scope.$apply(function () {
                scope.data = $('#dtBank_WL').bootstrapTable('getData', true);
            });
        }
    });
    var scope = angular.element($("#WinLoss")).scope();
    if (scope) {
        scope.$apply(function () {
            scope.data = $('#dtBank_WL').bootstrapTable('getData', true);
        });
    }
}




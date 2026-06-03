/*
 *  AngularJS v1.0.5
 */
app.controller("ngPolicyTemplate", function ($scope) {

    $scope.Accounts = Accounts;

    $scope.PolicyTemplate = PolicyTemplate;
    if ($scope.PolicyTemplate.PolicyItems == null)
        $scope.PolicyTemplate.PolicyItems = [];

    $scope.CurrentItemId = -1;

    $scope.SetItem = function () {

        if ($scope.CurrentItemId == -1)
            $scope.AddItem();
        else
            $scope.UpdateItem();

    }

    $scope.AddItem = function () {
        var idx = 0;
        if ($scope.PolicyTemplate.PolicyItems.length > 0)
            idx = $scope.PolicyTemplate.PolicyItems.length;

        $scope.NewPolicyItem = {
            'Id' : idx,
            'Cat_AccountId_FK': $("#Cat_AccountId_FK option:selected").val(),
            'Percent': $scope.Percent,
            'Type': $scope.Type,
            'AccountDescription': $("#Cat_AccountId_FK option:selected").text()
        }
        $scope.PolicyTemplate.PolicyItems.push($scope.NewPolicyItem);
        setTimeout(function () {
            $scope.CurrentItemId = -1;
            $scope.ResetItem();
            $('.option').click(function () {
                currentOption = $(this);
            });
        }, 200);
    }

    $scope.UpdateItem = function () {
        if ($scope.CurrentItemId == -1)
            return;

        var item = $scope.PolicyTemplate.PolicyItems[$scope.CurrentItemId];

        if (item == null)
            return;

        item.Cat_AccountId_FK = $("#Cat_AccountId_FK option:selected").val();
        item.Percent = $scope.Percent;
        item.Type = $scope.Type;
        item.AccountDescription = $("#Cat_AccountId_FK option:selected").text();

        $scope.CurrentItemId = -1;

        hideModal('PolicyItemDetail');
        $scope.ResetItem();

    }

    $scope.ItemComplete = function () {
        var result = (
            $scope.Cat_AccountId_FK != null &&
            $scope.Percent != null &&
            $scope.Type != null
        );

        return result;
    }

    $scope.NewItem = function () {
        $("#PolicyItemDetail").appendTo("body").modal().show();
    }

    $scope.ResetItem = function() {
        $scope.Cat_AccountId_FK = null;
        $scope.Percent = null;
        $scope.Type = null;
        $("#Cat_AccountId_FK").val('').trigger('change');
        $("#Percent").val('');
        $("#Type1").prop('checked', false);
        $("#Type2").prop('checked', false);
    }

    $scope.RemoveItem = function (idx) {
        $scope.PolicyTemplate.PolicyItems.splice(idx, 1);
    }

    $scope.EditItem = function (idx) {

        var item = $scope.PolicyTemplate.PolicyItems[idx];

        if (item == null)
            return;

        $scope.CurrentItemId = idx;
        $scope.Percent = item.Percent;
        $scope.Type = item.Type;
        $("#Cat_AccountId_FK").val(item.Cat_AccountId_FK).trigger('change');
        showModal('PolicyItemDetail');

    }

    $scope.SavePolicyTemplate = function () {
        $scope.PolicyTemplate.PolicyItems = $scope.SortItems();
        $("#PolicyData").val(angular.toJson($scope.PolicyTemplate));
        $('#btnSave').hide();
        showLoading("Procesando");
        $('#PolicyTemplateForm').submit();
    }

    $scope.SumItemType=function(Type) {
        var total = 0;
        angular.forEach($scope.PolicyTemplate.PolicyItems, function (record) {
            if (record.Type == Type)
                total += parseFloat(Math.abs(record.Percent));
        });
        return total;
    }

    $scope.SortItems = function () {
        var data = [];
        $(".template-items tbody").find('tr').each(function (rowIndex, r) {
            var id = $(this).attr("id");
            if (id!='')
                data.push($scope.PolicyTemplate.PolicyItems[id]);
        });
        return data;
    }
    

});

'use strict';
$(start);

var currentOption = null;

function start() {
    $('#btnSave').click(save);

    $('.option').click(function () {
        currentOption = $(this);
    });

    $(".up,.down").click(function () {
        if (currentOption == null)
            return;

        var row = $(currentOption).parents("tr:first");
        if (row) {
            if ($(this).is(".up")) {
                row.insertBefore(row.prev());
            } else {
                row.insertAfter(row.next());
            }
        }
    });

}

function save() {
    var scope = angular.element($("#ngPolicyTemplate")).scope();
    if (scope) {
        scope.$apply(function () {
            scope.SavePolicyTemplate();
        })
    }
}

function UpDown() {

}


$(document).ready(function () {
    $(document).bind('keydown', 'alt+s', function () { showLoading(dataLanguage.processing); window.location.href = urlMenu.MenuSaleOrder; });
    $(document).bind('keydown', 'alt+b', function () { showLoading(dataLanguage.processing); window.location.href = urlMenu.MenuPickingList });
    $(document).bind('keydown', 'alt+o', function () { showLoading(dataLanguage.processing); window.location.href = urlMenu.MenuPurchaseOrder });
    $(document).bind('keydown', 'alt+i', function () { showLoading(dataLanguage.processing); window.location.href = urlMenu.MenuInvoices });
    $(document).bind('keydown', 'alt+p', function () { showLoading(dataLanguage.processing); window.location.href = urlMenu.MenuItemMaster });
    $(document).bind('keydown', 'alt+r', function () { showLoading(dataLanguage.processing); window.location.href = urlMenu.MenuReception });
});




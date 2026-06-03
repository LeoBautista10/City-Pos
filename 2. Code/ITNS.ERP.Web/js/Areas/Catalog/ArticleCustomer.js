'use strict';
$(start);

function start() {
    $('#btnModalSave').click(save);
    $('#btnSearch').click(search);
    $('#btnNew').click(openModal);
    $('#modalArticle').change(changeArticle);
}

function save() {
    var model = {
        New: $('#modalNew').val()
        ,CustomerId: $('#modalCustomer').val()
        ,ArticleId: $('#modalArticle').val()
        ,ArticlePriceId: $('#modalArticlePrice').val()
    };

    if (!validationModel)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.SaveArticleCustomer
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        if (data === 2) {
            alertModal(labels.error, labels.ArticleCustomerError1, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        location.reload();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}


function deleteArticleCustomer(ArticleCustomerId) {
    var model = {
        ArticleCustomerId: ArticleCustomerId
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.DeleteArticleCustomer
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        location.reload();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function validationModel(model) {
    var valid = true;

    if (model.CustomerId === null || model.CustomerId === '') {
        valid = false;
        $('#spanCustomer').show();
    }

    if (model.ArticleId === null || model.ArticleId === '') {
        valid = false;
        $('#spanArticle').show();
    }

    if (model.ArticlePriceId === null || model.ArticlePriceId === '') {
        valid = false;
        $('#spanArticlePrice').show();
    }

    return valid;
}

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#articleCustumerForm').submit();
}

function openModal(e) {
    e.preventDefault();
    clean();
    $('#modalNew').val(true);
    $('#ArticleCustomerModal').appendTo('body').modal('show');
}

function openModaltoEdit(customerId, ArticleId, ArticlePriceId) {
    clean();
    $('#modalNew').val(false);
    $('#modalCustomer').val(customerId).change();
    $('#modalArticle').val(ArticleId).change();
    $('#modalHArticlePrice').val(ArticlePriceId);

    $('#ArticleCustomerModal').appendTo('body').modal('show');
}

function clean() {
    $('#modalNew').val('');
    $('#modalHArticlePrice').val('');
    $('#modalCustomer').val('').change();
    $('#modalArticle').val('').change();
    $('#ArticlePrice').html('');

    cleanSpan();
}

function cleanSpan() {
    $('#spanExist').hide();
    $('#spanCustomer').hide();
    $('#spanArticle').hide();
    $('#spanArticlePrice').hide();
}

function toEdit() {

}

function changeArticle() {
    $('#modalArticlePrice').html('');
    
    var model = {
        Article: $('#modalArticle').val()
    };

    if (model.Article === null || model.Article === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetArticlePrice
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#modalArticlePrice').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#modalArticlePrice').append($('<option>', {
                value: item.Value
                ,text: item.Text
            }));
        });

        var articlePrice = $('#modalHArticlePrice').val();
        if (articlePrice !== null && articlePrice !== '')
            $('#modalArticlePrice').val(articlePrice).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}
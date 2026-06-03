'use strict';

$('[class*="decimal"]').on('input', function () {
    var classes = $(this).attr('class').split(' ');
    var decimals = 2;

    classes.forEach(function (cls) {
        if (cls.startsWith('decimal-')) {
            decimals = parseInt(cls.split('-')[1]) || 2;
        }
    });

    var value = this.value;

    value = value.replace(/[^0-9.]/g, '');

    if (value.startsWith('.')) {
        value = value.substring(1);
    }

    var parts = value.split('.');
    if (parts.length > 2) {
        value = parts[0] + '.' + parts[1];
    }

    if (parts.length === 2) {
        parts[1] = parts[1].substring(0, decimals);
        value = parts[0] + '.' + parts[1];
    }

    this.value = value;
});

$('[class*="decimal"]').on('blur', function () {
    var classes = $(this).attr('class').split(' ');
    var decimals = 2;

    classes.forEach(function (cls) {
        if (cls.startsWith('decimal-')) {
            decimals = parseInt(cls.split('-')[1]) || 2;
        }
    });

    var value = this.value.trim();

    if (value === '') return;

    if (!value.includes('.')) {
        value = value + '.' + '0'.repeat(decimals);
    } else {
        var parts = value.split('.');
        var decimalPart = (parts[1] || '').padEnd(decimals, '0').substring(0, decimals);
        value = parts[0] + '.' + decimalPart;
    }

    this.value = value;
});
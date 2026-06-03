'use strict';

$(document).on('input', '[class*="decimal-signed"]', function () {
    var value = this.value;
    var classes = $(this).attr('class').split(' ');
    var decimals = 2;

    classes.forEach(function (cls) {
        if (cls.startsWith('decimal-signed-')) {
            decimals = parseInt(cls.split('-')[2]) || 2;
        }
    });

    var sign = '';
    if (value.charAt(0) === '+' || value.charAt(0) === '-') {
        sign = value.charAt(0);
        value = value.slice(1);
    }

    var lastCharTyped = value.slice(-1);
    if (lastCharTyped === '+' || lastCharTyped === '-') {
        this.value = lastCharTyped;
        this.setSelectionRange(1, 1);
        return;
    }

    value = value.replace(/[^0-9.]/g, '');

    if (value.charAt(0) === '.') {
        value = value.substring(1);
    }

    var parts = value.split('.');
    if (parts.length > 2) {
        value = parts[0] + '.' + parts[1];
        parts = value.split('.');
    }

    if (parts.length === 2) {
        parts[1] = parts[1].substring(0, decimals);
        value = parts[0] + '.' + parts[1];
    }

    if (parts[0].length > 1) {
        parts[0] = parts[0].replace(/^0+/, '');
        value = parts.length === 2 ? parts[0] + '.' + parts[1] : parts[0];
    }

    if (!sign && value !== '' && value.charAt(0) !== '0') {
        sign = '+';
    }

    this.value = sign + value;
    this.setSelectionRange(this.value.length, this.value.length);
});

$(document).on('blur', '[class*="decimal-signed"]', function () {
    var classes = $(this).attr('class').split(' ');
    var decimals = 2;

    classes.forEach(function (cls) {
        if (cls.startsWith('decimal-signed-')) {
            decimals = parseInt(cls.split('-')[2]) || 2;
        }
    });

    var value = this.value.trim();
    if (value === '' || value === '+' || value === '-') return;

    var sign = '';
    if (value.startsWith('+') || value.startsWith('-')) {
        sign = value[0];
        value = value.substring(1);
    }

    if (!value.includes('.')) {
        value = value + '.' + '0'.repeat(decimals);
    } else {
        var parts = value.split('.');
        var decimalPart = (parts[1] || '').padEnd(decimals, '0').substring(0, decimals);
        value = parts[0] + '.' + decimalPart;
    }

    this.value = sign + value;
});

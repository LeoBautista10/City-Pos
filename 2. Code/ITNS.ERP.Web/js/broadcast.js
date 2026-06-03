broadcast = function (event) {
    let broadcast = event.target.getAttribute('broadcasting');
    let elements = document.querySelectorAll(`[listening-to="${broadcast}"]`);
    elements.forEach(element => {
        if (element instanceof HTMLInputElement) {
            element.value = event.target.value;
        } else {
            element.textContent = event.target.value;
        }
    });
}

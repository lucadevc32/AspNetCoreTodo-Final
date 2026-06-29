$(document).ready(function () {

    // Detectar cuando se hace clic en cualquier checkbox con la clase 'done-checkbox'
    $('.done-checkbox').on('click', function (e) {
        markAsDone(e.target);
    });

});

function markAsDone(checkbox) {
    checkbox.disabled = true;

    var row = checkbox.closest('tr');
    $(row).addClass('done');

    var form = checkbox.closest('form');
    form.submit();
}

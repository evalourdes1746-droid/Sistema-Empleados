// Confirmación antes de enviar formularios de baja / reactivación
document.querySelectorAll("form.js-confirmar").forEach(function (form) {
    form.addEventListener("submit", function (e) {
        if (!confirm(form.dataset.mensaje || "¿Confirmas la acción?")) {
            e.preventDefault();
        }
    });
});

// Formulario de empleado: mostrar el salario base del puesto elegido
// y proponerlo si el campo de salario está vacío.
(function () {
    var puesto = document.getElementById("IdPuesto");
    var salario = document.getElementById("Salario");
    var ayuda = document.getElementById("salarioBase");
    if (!puesto || !salario || !ayuda) return;

    function actualizar(proponer) {
        var opcion = puesto.options[puesto.selectedIndex];
        var base = opcion ? opcion.dataset.salario : null;
        if (!base) {
            ayuda.textContent = "";
            return;
        }
        var formato = Number(base).toLocaleString("es-MX", { minimumFractionDigits: 2 });
        ayuda.textContent = "Salario base del puesto: $" + formato;
        if (proponer && !salario.value) {
            salario.value = base;
        }
    }

    puesto.addEventListener("change", function () { actualizar(true); });
    actualizar(false);
})();

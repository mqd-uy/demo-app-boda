document.addEventListener("DOMContentLoaded", () => {
    const sexoSelect = document.getElementById('Sexo');
    const invitadoDeSelect = document.getElementById('InvitadoDe');
    const parentescoSelect = document.getElementById("parentescoSelect");
    const titulo = document.getElementsByTagName("h1")[0];
    const textoTitulo = "¡Bienvenido a nuestra boda!";

    const parentescoMap = {
        hombre: {
            novio: ["Amigo", "Hermano", "Padre", "Padrino", "Primo", "Tío", "Familiar"],
            novia: ["Amigo", "Padrino", "Primo", "Primo político", "Sobrino", "Tío", "Familiar"],
        },
        mujer: {
            novio: ["Ahijada", "Amiga", "Cuñada", "Hermana", "Madre", "Madrina", "Prima", "Sobrina", "Tía", "Familiar"],
            novia: ["Ahijada", "Amiga", "Hermana", "Madre", "Madrina", "Prima", "Prima política", "Sobrina", "Tía", "Familiar"],
        }
    };

    function actualizarParentescos(parentesco) {
        const sexo = sexoSelect.selectedOptions[0].innerText.toLowerCase();
        const invitadoDe = invitadoDeSelect.selectedOptions[0].innerText.toLowerCase();

        parentescoSelect.innerHTML = `<option value="" disabled ${parentesco ? "selected" : ""}>Selecciona tu parentesco</option>`;

        if (sexo && invitadoDe && parentescoMap[sexo] && parentescoMap[sexo][invitadoDe]) {
            parentescoMap[sexo][invitadoDe].forEach((opcion) => {
                const optionElement = document.createElement("option");
                optionElement.value = opcion;
                optionElement.textContent = opcion;
                if (opcion == parentesco)
                    optionElement.selected = true;
                parentescoSelect.appendChild(optionElement);
            });
        }
    }

    function cargaInicialListadoEnEditar() {
        const parentesco = parentescoSelect.selectedOptions[0].innerText;
        actualizarParentescos(parentesco);
    }

    function actualizarTitulo() {
        const sexo = sexoSelect.selectedOptions[0].innerText.toLowerCase();
        titulo.innerText = sexo == "mujer" ? "¡Bienvenida a nuestra boda!" : textoTitulo;
    }

    sexoSelect.addEventListener("change", actualizarParentescos);
    sexoSelect.addEventListener("change", actualizarTitulo);
    invitadoDeSelect.addEventListener("change", actualizarParentescos);
    cargaInicialListadoEnEditar();
});

// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

function showUploadIcon() {
    const form = event.currentTarget;
    if (!form.checkValidity())
        return

    const button = document.getElementById("upload-btn");
    const loadingIconClassName = 'fas fa-angles-up fa-beat-fade';

    const loadingIcon = document.createElement('i');
    loadingIcon.className = loadingIconClassName;
    button.removeChild(button.firstElementChild)
    button.insertBefore(loadingIcon, button.firstChild);
    button.disabled = true;
}

function toggleLoadingIcon(button, idTipo) {
    const loadingIconClassName = 'fas fa-spinner fa-spin';
    const reaccionesMap = {
        1: '👍',
        2: '❤️',
        3: '😄',
    };
    if (idTipo) {
        button.removeChild(button.firstChild);
        const tipoReaccion = document.createTextNode(reaccionesMap[idTipo]);
        button.insertBefore(tipoReaccion, button.firstChild);
        button.disabled = false;
    } else {
        const loadingIcon = document.createElement('i');
        loadingIcon.className = loadingIconClassName;
        button.removeChild(button.firstChild)
        button.insertBefore(loadingIcon, button.firstChild);
        button.disabled = true;
    }
}

function reaccionarPublicacion(idPublicacion, idTipo) {
    const button = event.currentTarget;
    toggleLoadingIcon(button, null);
    const idParcialContador = `contador_p${idPublicacion}r`;

    $.ajax({
        type: "POST",
        url: '/Publicaciones/Reaccionar',
        data: { idPublicacion, idTipo },
        success: function (response) {
            if (response.success) {
                for (i = 1; i <= 3; i++) {
                    const idContador = idParcialContador + i;
                    const contador = document.getElementById(idContador);
                    contador.innerText = response.reaccionesPorTipo[i] || 0;
                }
            }
        },
        complete: function () {
            toggleLoadingIcon(button, idTipo);
        }
    });
}

function reaccionarComentario(idPublicacion, idComentario, idTipo) {
    const button = event.currentTarget;
    toggleLoadingIcon(button, null);
    const idParcialContador = `contador_c${idComentario}r`;

    $.ajax({
        type: "POST",
        url: '/Publicaciones/ReaccionarComentario',
        data: { idPublicacion, idComentario, idTipo },
        success: function (response) {
            if (response.success) {
                for (i = 1; i <= 3; i++) {
                    const idContador = idParcialContador + i;
                    const contador = document.getElementById(idContador);
                    contador.innerHTML = response.reaccionesPorTipo[i] || 0;
                }
            }
        },
        error: function (e) {
            console.log("Error al enviar la reacción.", e);
        },
        complete: function () {
            toggleLoadingIcon(button, idTipo);
        }
    });
}

addEventListener("beforeinstallprompt", (event) => {
    const ls = window.localStorage;
    if (ls.getItem('pwa')) {
        ls.pwa--;
        if (ls.pwa == 5 || ls.pwa == 0) {
            const modal = new bootstrap.Modal('#modal');
            modal.show();
            const installButton = document.getElementById("installButton");
            installButton.addEventListener("click", async () => {
                if (!event) {
                    return;
                }
                const result = await event.prompt();
                console.log(`Install prompt was: ${result.outcome}`);
                installButton.setAttribute("hidden", "");
                modal.dispose();
            });
        }
    } else
        ls.setItem('pwa', 10);
});



import Compress from "../lib/compress/compress.min.js";
const compress = new Compress();

document.addEventListener("DOMContentLoaded", () => {
    const imageInput = document.getElementById("imageInput");
    const preview = document.getElementById("imagePreview");

    imageInput.addEventListener("change", async (event) => {
        const file = event.target.files[0];
        const optionsPerfil = {
            size: 1, // Tamaño máximo en MB
            quality: 0.9, // Calidad de la imagen
            maxWidth: 512,
            maxHeight: 512,
            resize: true
        };
        const optionsPublicacion = {
            size: 2, // Tamaño máximo en MB
            quality: 1, // Calidad de la imagen
            maxWidth: 1920,
            maxHeight: 1920,
            resize: true
        };

        const options = imageInput.name == "fotoPerfil" ? optionsPerfil : optionsPublicacion;
        try {
            const compressedFile = await compress.compress(file, options);

            // Mostrar vista previa
            preview.src = URL.createObjectURL(compressedFile);
            preview.style.display = "block";

            // Reemplazar el archivo en el formulario
            const fileInput = document.getElementById("imageInput");
            const dataTransfer = new DataTransfer();
            dataTransfer.items.add(compressedFile); // Añade el archivo al DataTransfer
            fileInput.files = dataTransfer.files;    // Asigna el nuevo FileList al input
        } catch (error) {
            preview.src = URL.createObjectURL(file);
            preview.style.display = "block";
            console.error("Error al comprimir la imagen:", error);
        }
    });
});

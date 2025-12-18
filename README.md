# AppBoda (Versión Anonimizada)

Esta es una versión anonimizada de una aplicación web desarrollada para que los invitados de una boda puedan compartir momentos, historias, dedicatorias, reacciones y comentarios de manera privada y segura.

## Descripción General

La aplicación permite a los invitados:
- Registrarse y crear un perfil con foto.
- Publicar fotos y descripciones de momentos especiales.
- Comentar y reaccionar a publicaciones de otros invitados.
- Escribir y compartir dedicatorias para los anfitriones.
- Editar o eliminar sus propios comentarios, publicaciones y dedicatorias.
- Administrar el estado de la app (por ejemplo, habilitar/deshabilitar el acceso) mediante un panel de administración.

**Nota:** Todos los datos personales, nombres y ubicaciones han sido removidos o anonimizados para esta versión pública.

## Funcionalidades Principales

### 1. Registro y Perfil de Usuario
- Los invitados pueden registrarse proporcionando nombre, sexo, parentesco y una foto de perfil.
- Cada usuario puede editar su información y actualizar su foto de perfil.

### 2. Publicaciones
- Los usuarios pueden crear publicaciones subiendo una foto y agregando una descripción.
- Las publicaciones pueden ser editadas o eliminadas por su autor.
- Cada publicación puede recibir comentarios y reacciones.

### 3. Comentarios
- Los usuarios pueden comentar en las publicaciones de otros invitados.
- Los comentarios pueden ser editados o eliminados por su autor.
- Los comentarios pueden recibir reacciones.

### 4. Reacciones
- Se pueden agregar reacciones (por ejemplo, "me gusta", "corazón", "risa") tanto a publicaciones como a comentarios.
- Cada usuario puede reaccionar una sola vez en cada publicación o comentario.

### 5. Dedicatorias
- Los usuarios pueden escribir una dedicatoria especial para los novios.
- Las dedicatorias pueden ser editadas o eliminadas por su autor.
- Existe una sección para ver todas las dedicatorias compartidas.

### 6. Panel de Administración
- Acceso restringido para administración del estado de la app (por ejemplo, habilitar, suspender o cancelar el acceso temporalmente).
- No se incluyen credenciales reales en esta versión.
- Este panel se ideó por el improbable caso que usuarios malintencionados intentaran acceder a la aplicación, cuyo registro priorizó la agilidad y solo se precisa el enlace provisto mediante QD.

### 7. Seguridad y Privacidad
- No se almacena información sensible en el repositorio.
- Los datos personales y referencias geográficas han sido anonimizados.
- Las credenciales y configuraciones sensibles deben ser gestionadas mediante variables de entorno o servicios de secretos en producción.

## Tecnologías Utilizadas
- .NET 8 (ASP.NET Core MVC)
- Entity Framework Core
- Bootstrap 5

## Notas para Desarrolladores
- Esta versión es solo para referencia y aprendizaje. No contiene datos reales ni credenciales válidas.
- Para desplegar una versión funcional, deberás configurar tus propios servicios de almacenamiento, autenticación y base de datos.

---

**AppBoda** es un ejemplo de cómo crear una red social privada y segura para eventos especiales, promoviendo la interacción y el recuerdo de momentos únicos entre los invitados.

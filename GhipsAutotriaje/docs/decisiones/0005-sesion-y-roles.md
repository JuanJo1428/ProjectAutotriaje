# 5. Inicio de sesión y roles

**Estado:** aceptada (2026-12-26). La asignación de permisos por rol está pendiente de confirmar con el Product Owner.

## Contexto
La aplicación anterior no pide iniciar sesión: cualquiera que abra la dirección puede buscar pacientes y ver la sala
de espera. Con una API, además, se podrían consultar documentos en masa.

## Decisión
- Tres roles: `Quiosco` (registra pacientes), `Personal` (además ve la sala) y `Administrador` (además gestiona usuarios).
- El quiosco también tiene usuario. Alguien del hospital inicia sesión una vez en ese equipo y se renueva sola con el uso.
  Vence tras 30 días sin usarse. La del personal y los administradores dura 12 horas.
- La sesión va en una cookie cifrada que JavaScript no puede leer. No se usan tokens guardados en el navegador (JWT),
  porque un script malicioso podría robarlos.
- Cada solicitud comprueba en la base que el usuario siga activo: desactivarlo o cambiarle la clave lo saca de inmediato.
- Cinco intentos fallidos bloquean al usuario 15 minutos.
- De las contraseñas solo se guarda un valor irreversible (PBKDF2). Mínimo 8 caracteres, sin exigir símbolos
  (eran 12; se redujo el 2026-12-26 por decisión del responsable del producto).

## Consecuencias
- El front y la API deben servirse desde el mismo dominio.
- Cada solicitud hace una consulta más a la base.
- Quien conozca un nombre de usuario puede bloquearlo a propósito. Las sesiones ya abiertas no se afectan.

## Diferencias con la aplicación anterior en el registro
| Antes | Ahora |
|---|---|
| La edad se calculaba con la fecha UTC: desde las 7 p. m. ya contaba el día siguiente | Se usa la fecha de Colombia |
| Una cédula mal leída producía un error de la página | Se pide intentar de nuevo |
| Un menor de 11 años no veía la pregunta de maternidad, pero el servidor no lo comprobaba | El servidor también lo comprueba |

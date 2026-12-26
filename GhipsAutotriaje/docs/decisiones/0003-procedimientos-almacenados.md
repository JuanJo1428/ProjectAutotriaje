# 3. Acceso a datos con procedimientos almacenados

**Estado:** aceptada (2026-12-26).

## Contexto
El sistema anterior usa Entity Framework 6. Se decidió pasar a procedimientos almacenados.

## Decisión
La API llama procedimientos con Dapper. Tablas y procedimientos se versionan en el repositorio y se aplican con DbUp.
Los procedimientos leen, guardan y ordenan; el recorrido del árbol Manchester queda en `Domain`.

## Consecuencias
- Las reglas clínicas se pueden probar caso por caso sin base de datos.
- Los procedimientos necesitan sus propias pruebas contra un SQL Server real.
- Las bases que ya usa la aplicación anterior se pueden actualizar sin perder datos.

## Diferencias con la aplicación anterior
Las reglas del hospital no cambian. Solo cambia cómo se guarda:

| Antes | Ahora |
|---|---|
| Dos solicitudes simultáneas podían duplicar un paciente o una atención | Se guarda una sola vez |
| La prioridad se guardaba al pulsar "Terminar"; si el paciente se iba antes, se perdía | Se guarda con la última respuesta |
| El motivo y el flujo se guardaban al final | Se guardan al elegirse, así que el personal puede verlos antes |
| Si el paciente repetía el cuestionario, se mezclaban las respuestas viejas y las nuevas | Las viejas quedan inactivas, como historial |
| Un autotriaje terminado se podía sobrescribir | Se rechaza |

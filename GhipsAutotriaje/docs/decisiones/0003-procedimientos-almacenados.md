# 3. Acceso a datos con procedimientos almacenados

**Estado:** aceptada (2026-12-26). Se implementa en la fase 2.

## Contexto
El sistema anterior usa Entity Framework 6. Se decidió pasar a procedimientos almacenados.

## Decisión
La API llama procedimientos con Dapper. Tablas y procedimientos se versionan en el repositorio y se aplican con DbUp.
Los procedimientos leen, guardan y ordenan; el recorrido del árbol Manchester queda en `Domain`.

## Consecuencias
- Las reglas clínicas se pueden probar caso por caso sin base de datos.
- Los procedimientos necesitan sus propias pruebas contra un SQL Server real.

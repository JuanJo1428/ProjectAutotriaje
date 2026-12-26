# 4. Los logs no contienen datos de pacientes

**Estado:** aceptada (2026-12-26)

## Contexto
El sistema maneja datos de salud. ASP.NET Core agrega la URL a cada línea de log, y los errores de SQL Server
pueden incluir los valores que fallaron, como un documento.

## Decisión
- Se registra la plantilla de la ruta (`pacientes/{id}`), nunca la URL real.
- Fuera de desarrollo se registran el tipo y la traza de una excepción, pero no su mensaje.

## Consecuencias
- Diagnosticar exige partir del `traceId` y la traza. En desarrollo sí se ve el detalle completo.
- Las pruebas de `ErroresTests` verifican que no se filtren datos.

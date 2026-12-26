# 1. Monolito modular por capas

**Estado:** aceptada (2026-12-26)

## Contexto
En urgencias importa más no caerse, no perder datos y poder explicar cada clasificación que atender un gran volumen.

## Decisión
Una sola API sin estado, separada en `Domain`, `Application`, `Infrastructure` y `Api`.
Sin microservicios, Kubernetes, colas ni Redis por ahora.

## Consecuencias
- Menos piezas que instalar y vigilar en cada cliente.
- Se puede escalar agregando copias de la API detrás de un balanceador.
- La separación depende de la disciplina del equipo; por eso hay pruebas de arquitectura.

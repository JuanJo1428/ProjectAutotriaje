# 2. Un despliegue independiente por cliente

**Estado:** aceptada (2026-12-26)

## Contexto
GHIPS se comercializa. Cada cliente o sede se instala en su propia máquina virtual.

## Decisión
Cada despliegue atiende a un solo cliente, con su propia base de datos. Todos usan la misma imagen de Docker
y solo cambia la configuración. El sistema se muestra siempre como GHIPS.

## Consecuencias
- Los datos de cada cliente quedan aislados y una falla no afecta a los demás.
- El modelo de datos no necesita identificar al cliente.
- Cada actualización se repite por cliente, así que instalar y migrar la base debe estar automatizado.
- Puede haber clientes en versiones distintas; `/api/v1/sistema` informa cuál tiene cada uno.
- No se hacen cambios de código para un cliente en particular: lo que varíe debe ser configuración o datos.

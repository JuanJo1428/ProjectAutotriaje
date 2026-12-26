# 6. Front en Angular: quiosco y pantallas del personal

**Estado:** aceptada (2026-12-26). Los textos nuevos del quiosco están pendientes de revisar con el Product Owner.

## Contexto
Los pacientes se registran en una tablet, muchos sin costumbre de usar una, con dolor o con poca visión. El personal ve
la sala de espera en computadores. La aplicación anterior mostraba formularios con listas desplegables y calendario.

## Decisión
- Una sola aplicación Angular con dos partes: quiosco y personal. El rol del usuario define qué abre.
- **Quiosco:** una pregunta por pantalla, botones y letra grandes, sin listas desplegables ni calendario. El lector de
  cédulas funciona sin tocar nada antes. Se puede agrandar la letra y, si el equipo tiene voz en español, escuchar.
- **Privacidad del quiosco:** el registro vive solo en memoria y no tiene una dirección por paso, así el botón "atrás"
  no muestra a la persona anterior. Tras 90 segundos sin uso avisa y a los 20 borra todo. La voz no lee datos personales.
- **Sala de espera:** se muestra en el orden que entrega la API, que es la regla del hospital. La pantalla solo filtra.
- **Apariencia:** se conserva la de la aplicación anterior (colores, encabezado, títulos centrados, botones, tarjetas e
  íconos), por pedido del responsable del producto. El blanco sobre el turquesa `#00bab3` viene de ahí y tiene poco
  contraste (2,4 a 1; se recomienda al menos 3 a 1): por eso esos textos van grandes y en negrilla.
- Sin bibliotecas de componentes ni recursos de internet: los íconos van incluidos.
- El front y la API salen por el mismo dominio (nginx reenvía `/api`), como exige la sesión por cookie.

## Diferencias con la aplicación anterior
| Antes | Ahora |
|---|---|
| Finaliza con "¿Desea adelantar su Triage?" | Se registra la llegada. La pregunta vuelve cuando exista el pretriaje (fase 4) |
| Con un registro sin terminar, ofrecía continuarlo | Por lo mismo, se avisa que ya está registrado |
| Las respuestas se enviaban sin repasarlas | Hay un resumen para corregirlas |
| La sala mostraba solo tarjetas | Las mismas tarjetas, con puesto, nivel, tiempo de espera, búsqueda y filtros |
| Había que tocar "Escanear Documento" | El lector funciona en cualquier paso de la identificación |

## Consecuencias
- Si se cambia el orden o las reglas, se hace en la API; el front no las conoce.
- El texto de las tres preguntas es el original. Cambiarlo requiere validación de los médicos.

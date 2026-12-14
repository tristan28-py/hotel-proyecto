# Documentación del Proyecto — Hotel Costa Dorada

Esta carpeta centraliza todos los entregables documentales, diagramas y la presentación formal del **Sistema de Reservaciones y Gestión Hotelera** (Programación III).

## Índice de entregables

| Archivo | Contenido | Formato |
|---|---|---|
| [01_Diagrama_Entidad_Relacion.md](01_Diagrama_Entidad_Relacion.md) | Diagrama Entidad-Relación (Mermaid) de las 10 tablas de `hotel_db` y diccionario de restricciones e índices. | Markdown + Mermaid |
| [02_Diagrama_Arquitectura_Capas.md](02_Diagrama_Arquitectura_Capas.md) | Diagrama de Arquitectura Limpia en 5 capas, flujo de comunicación HTTP/SignalR y responsabilidad de cada proyecto. | Markdown + Mermaid |
| [03_Decisiones_de_Diseno.md](03_Decisiones_de_Diseno.md) | Explicación técnica de `IEnumerable` vs `IQueryable`, prevención de traslapes, transacciones `Serializable`, `RowVersion`, moneda local (`₡`) y seguridad. | Markdown |
| [04_Manual_de_Usuario.md](04_Manual_de_Usuario.md) | Manual completo para Administrador, Recepcionista y Cliente: guía de los 13 formularios, matriz de permisos, ejemplo tarifario, asistente, solución de problemas y glosario. | Markdown |
| [05_Manual_Tecnico.md](05_Manual_Tecnico.md) | Requisitos del entorno, paquetes NuGet, scripts SQL, configuración externa, catálogo de endpoints REST/SignalR, compilación y pruebas. | Markdown |
| [06_Diagramas_de_Flujo.md](06_Diagramas_de_Flujo.md) | 9 diagramas de flujo, estados y secuencia: autenticación, reservaciones, tarifas, Check-in/Check-out, restaurante/comandas, habitaciones, concurrencia End-to-End y asistente por roles. | Markdown + Mermaid |
| [07_Guia_Demostracion_y_Casos_de_Prueba.md](07_Guia_Demostracion_y_Casos_de_Prueba.md) | Guion minuto a minuto para el video demostrativo de 10 minutos, resumen de las 200 pruebas xUnit y matriz de cumplimiento de la rúbrica (100 puntos). | Markdown |
| [Presentacion_Hotel_Costa_Dorada.pptx](Presentacion_Hotel_Costa_Dorada.pptx) | Presentación ejecutiva de **10 diapositivas** (formato 16:9 PowerPoint editable) con notas del orador e identidad visual de Hotel Costa Dorada. | PowerPoint (`.pptx`) |
| [Presentacion_Hotel_Costa_Dorada.html](Presentacion_Hotel_Costa_Dorada.html) | Versión web interactiva de la misma presentación de **10 diapositivas** con gráficos `Chart.js`, navegación por teclado y modo 16:9 adaptable. | HTML5 interactivo |

> **Consejo para visualizar los diagramas Mermaid:** puede abrir los archivos `.md` directamente en **Visual Studio Code** (con vista previa Markdown / extensión Mermaid), en **GitHub**, o exportarlos a PDF desde VS Code si necesita entregarlos en formato impreso.

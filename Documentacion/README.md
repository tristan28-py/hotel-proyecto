# Documentación del Proyecto — Hotel Costa Dorada

Esta carpeta centraliza todos los entregables documentales, diagramas de flujo, manuales y presentaciones del **Sistema de Reservaciones y Gestión Hotelera** (Programación III).

## Índice de entregables

| Archivo | Contenido | Formato |
|---|---|---|
| [01_Diagrama_Entidad_Relacion.md](01_Diagrama_Entidad_Relacion.md) | Diagrama Entidad-Relación (Mermaid) de las 10 tablas de `hotel_db` y diccionario de restricciones e índices. | Markdown + Mermaid |
| [02_Diagrama_Arquitectura_Capas.md](02_Diagrama_Arquitectura_Capas.md) | Diagrama de Arquitectura Limpia en 5 capas, flujo de comunicación HTTP/SignalR y responsabilidad de cada proyecto. | Markdown + Mermaid |
| [03_Decisiones_de_Diseno.md](03_Decisiones_de_Diseno.md) | Explicación técnica de `IEnumerable` vs `IQueryable`, prevención de traslapes, transacciones `Serializable`, `RowVersion`, moneda local (`₡`) y seguridad. | Markdown |
| [04_Manual_de_Usuario.md](04_Manual_de_Usuario.md) | Manual completo para Administrador, Recepcionista y Cliente: guía de los 14 formularios (incluyendo Auditoría en Vivo), matriz de permisos, ejemplo tarifario, asistente, solución de problemas y glosario. | Markdown |
| [05_Manual_Tecnico.md](05_Manual_Tecnico.md) | Requisitos del entorno, paquetes NuGet, scripts SQL, configuración externa, catálogo de endpoints REST/SignalR, compilación y pruebas. | Markdown |
| [06_Diagramas_de_Flujo.md](06_Diagramas_de_Flujo.md) | Diagramas de flujo, estados y secuencia: autenticación, reservaciones, tarifas, Check-in/Check-out, restaurante/comandas, habitaciones, concurrencia y asistente por roles. | Markdown + Mermaid |
| [07_Guia_Demostracion_y_Casos_de_Prueba.md](07_Guia_Demostracion_y_Casos_de_Prueba.md) | Guion minuto a minuto para la demostración en clase, resumen de las pruebas automatizadas xUnit y criterios de calidad. | Markdown |
| [Diagrama_Flujos_Comunicacion_Sistema.pptx](Diagrama_Flujos_Comunicacion_Sistema.pptx) | Presentación de **6 diapositivas con diagramas vectoriales de flujos** que explican cómo se comunican cliente WinForms, API REST/SignalR, lógica de negocio y SQL Server. | PowerPoint (`.pptx`) |
| [Presentacion_Hotel_Costa_Dorada.pptx](Presentacion_Hotel_Costa_Dorada.pptx) | Presentación ejecutiva para exposición en clase (**11 diapositivas**, formato 16:9 editable): problema que resuelve, en qué ayuda, arquitectura, módulos, UX y resultados de pruebas. | PowerPoint (`.pptx`) |

> **Consejo para visualizar los diagramas Mermaid:** puede abrir los archivos `.md` directamente en **Visual Studio Code** (con vista previa Markdown / extensión Mermaid) o en **GitHub**.

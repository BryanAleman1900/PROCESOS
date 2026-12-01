# Reporte de pruebas funcionales - SIGCA

**Fecha:** 2026-11-30
**Entorno:** sitio local en `http://localhost:8080`
**Método:** pruebas manuales de interfaz con las cuentas demo y revisión de las pantallas.

## Resumen

| Área | Resultado |
|---|---|
| Inicio de sesión, roles y control de acceso | Aprobado |
| Profesionales y disponibilidad | Aprobado |
| Pacientes | Fallido: funcionalidad pendiente |
| Citas | Fallido: funcionalidad pendiente |
| Pruebas automatizadas .NET | Bloqueadas: no se pudo ejecutar `dotnet test` |

## Casos ejecutados

### Acceso y roles

| Prueba | Resultado | Observación |
|---|---|---|
| Ingreso con credenciales incorrectas | Aprobado | Se muestra «Credenciales inválidas» y no se inicia sesión. |
| Envío de credenciales vacías | Aprobado | El servidor muestra validaciones para correo y contraseña. |
| Ingreso de Recepción | Aprobado | Se muestra Inicio, Pacientes y Citas. |
| Ingreso de Coordinación | Aprobado | Se muestra Inicio y Disponibilidad. |
| Ingreso de Profesional | Aprobado | Se muestra Inicio; no aparecen opciones de otros roles. |
| Cierre de sesión | Aprobado | Se regresa a la pantalla de inicio de sesión. |
| Visita anónima a `/Citas` | Aprobado | Se redirige al inicio de sesión conservando `ReturnUrl`. |
| Profesional intenta abrir `/Disponibilidad` | Aprobado | Se muestra Acceso denegado. |

### Profesionales y disponibilidad

| Prueba | Resultado | Observación |
|---|---|---|
| Crear y editar profesional | Aprobado | Se guardaron los cambios y se reflejaron en la lista. |
| Eliminar profesional de prueba | Aprobado | El registro temporal se eliminó. |
| Crear horario válido | Aprobado | El horario aparece bajo el profesional seleccionado. |
| Rechazar rango con inicio posterior al fin | Aprobado | Se muestra el mensaje de validación y no se guarda. |
| Rechazar horario traslapado | Aprobado | Se muestra el mensaje de traslape y no se crea otro bloque. |
| Aceptar horarios contiguos | Aprobado | Se guardó el bloque que comienza al terminar el anterior. |
| Editar y eliminar horarios | Aprobado | Se reflejaron los cambios y se eliminaron los bloques. |
| Limpiar datos temporales de prueba | Aprobado | Se confirmó que no quedaran registros con el nombre de prueba. |

### Pacientes y citas

| Funcionalidad | Resultado | Observación |
|---|---|---|
| Consultar y registrar pacientes | Fallido | `/Pacientes` solo muestra «Pendiente: HU-03 Pacientes»; no hay listado ni formulario funcional. |
| Consultar y agendar citas | Fallido | `/Citas` solo muestra «Pendiente: HU-04 Agendar cita»; no hay listado, formulario ni validación de doble reserva. |
| Cancelación de citas y protección al eliminar profesionales con citas | No probado | Depende de que la gestión de citas esté implementada. |

## Pruebas automatizadas

No se pudo ejecutar `dotnet test tests\Sigca.Tests\Sigca.Tests.csproj --no-restore`: el entorno no tiene `dotnet` disponible. La ejecución mediante el descubridor de pruebas de VS Code tampoco fue posible porque no hay un controlador de pruebas .NET registrado.

El repositorio contiene pruebas para reglas y acciones de disponibilidad en `tests/Sigca.Tests`. Estas pruebas no se consideran aprobadas porque no fue posible ejecutarlas en este entorno.

## Conclusión

Los flujos disponibles de acceso, autorización por rol y mantenimiento de profesionales/disponibilidad funcionaron en la interfaz. El sistema todavía no cumple las funcionalidades de Pacientes y Citas, que aparecen como pendientes y requieren implementación antes de considerar completo el sitio.

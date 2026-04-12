# PlusService-Prueba

- Bienvenido a este manual de instrucciones de mi prueba, este proyecto esta construido mediante una arquitectura de Micro-servicios con comunicación síncrona mediante HTTP pero la idea es simular que PS.External funciona como una API de terceros y PS.Chatbot consume sus datos, esto con la intención de poder lograr algo más realista y demostrar mis habilidades al reclutador y analista de esta prueba.

- Cabe mencionar que ambas APIs ocupan arquitectura limpia, principios de código, middlewares para capturar errores del sistema y excepciones de manera Senior cumpliendo con cada requisito de la prueba.

## Recomendaciones:

- Clonar proyecto

```
git clone https://github.com/alexyepez-dev/PlusService-Prueba.git
cd PlusService-Prueba
```

- De preferencia abrir dos ventanas en su editor de código, una con PS.Chatbot y otra con PS.External. Estando dentro del repositorio vaya con:

```json
cd PS.Chatbot
cd PS.External
```

- El propósito es que cada ventana del editor tenga en la raíz la solución

- Primero levante el PS.External y luego el PS.Chatbot siguiendo las siguientes instrucciones para cada uno:

- Instalar dependencias

```json
dotnet restore
```

- Compilar el proyecto

```json
dotnet build
```

- Ejecutar el proyecto PS.Chatbot

```json
dotnet run --project src/PS.Chatbot.App --launch-profile https
```

- Ejecutar el proyecto PS.External

```json
dotnet run --project src/PS.External.App --launch-profile https
```

## Endpoints PS.Chatbot

```json
https://localhost:7163/api/messages
```

## Inicialmente solo debe mandar:

```json
{
  "text": "crear ticket"
}
```

## Le responderá con un mensaje y su id de conversación:

```json
{
  "conversationId": "b659c3c5-5d92-4d56-a199-25d476b7dbad",
  "text": "Perfecto, ¿cuál es tu nombre?"
}
```

## Para los siguientes pasos debe responder con el id generado y el texto basado en la pregunta:

```json
{
  "conversationId": "b659c3c5-5d92-4d56-a199-25d476b7dbad",
  "text": "Alex"
}
```

**Bot:**

```json
"Perfecto, ¿cuál es tu nombre?"
```

**Estado:** `RequestingName`

**Usuario:**

```json
{
  "conversationId": "123",
  "text": "Juan Pérez"
}
```

**Bot:**

```json
"Gracias, ahora dime tu email"
```

**Estado:** `RequestingEmail`

---

## 2. Solicitar Email

**Usuario:**

```json
{ "conversationId": "123", "text": "juan@example.com" }
```

**Bot:**

- Si el email es válido:

```json
"Perfecto, describe tu problema."
```

**Estado:** `RequestingDescription`

- Si el email es inválido:

```json
"Email inválido, por favor ingrésalo nuevamente."
```

**Error manejado mediante:** `Errors.INVALID_EMAIL`

---

## 3. Solicitar Descripción

**Usuario:**

```json
{ "conversationId": "123", "text": "No puedo iniciar sesión en mi cuenta" }
```

**Bot:**
Muestra un resumen de los datos ingresados y pide confirmación:

```json
Resumen:
Nombre: Juan Pérez
Email: juan@example.com
Descripción: No puedo iniciar sesión en mi cuenta
¿Confirmas que deseas crear el ticket? (sí/no)
```

**Estado:** `Confirmation`

---

## 4. Confirmación

- **Usuario confirma:**

```json
{ "conversationId": "123", "text": "sí" }
```

**Bot:**

```json
"Tu ticket ha sido creado con éxito. ID: 789"
```

La conversación se cierra automáticamente.

- **Usuario cancela:**

```json
{ "conversationId": "123", "text": "no" }
```

**Bot:**

```json
"Flujo cancelado. No se creó ningún ticket."
```

La conversación se reinicia.

---

## 5. Consultar Estado de Ticket

**Usuario:**

```json
{ "conversationId": "123", "text": "ver estado del ticket 789" }
```

**Bot:**

```json
"El estado del ticket 789 es: [estado actual]"
```

---

## 6. Comandos Especiales

- `"cancelar"` → Cancela cualquier flujo activo.
- `"crear ticket"` → Inicia un nuevo flujo de creación de ticket.
- `"ver estado del ticket <ticketId>"` → Consulta el estado de un ticket existente.

---

## 7. Manejo de Errores y Validaciones

- Email inválido: `Errors.INVALID_EMAIL`
- Token inválido o expirado: `Errors.INVALID_OR_EXPIRED_TOKEN`
- Recurso no encontrado: `Errors.RESOURCE_NOT_FOUND`
- No autorizado: `Errors.YOU_ARE_NOT_AUTHORIZED`
- Error interno del servidor: `Errors.INTERNAL_SERVER_ERROR`

**Mensajes especiales:**

- Mensaje no reconocido por el bot:

```
"No entendí tu mensaje"
```

- Error en el flujo del bot:

```json
"Ocurrió un error en el flujo."
```

Todos los errores se envían como JSON con:

- `StatusCode`
- `Message`
- `Detail` (detalle interno para depuración)

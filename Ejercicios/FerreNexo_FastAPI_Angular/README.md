# FerreNexo — Actividad 5.2 / Taller de Base de Datos

Proyecto CRUD local de ferretería: **FastAPI + Angular + SQLite**. Catálogo con 20 productos iniciales ficticios, búsqueda, filtros, existencias, valoración del inventario y altas, bajas y modificaciones persistentes. No requiere Docker, Laragon ni servidor de BD. No incluye autenticación ni pagos: es un ejercicio de consumo de API, no un sistema de producción.

## 1. Requisitos Windows

- Node.js 22.12+ o 24.x (recomendado 24 LTS), npm y Git para Windows.
- Python 3.11 o 3.12 con el lanzador py; comprueba `py -3 --version`.
- Internet para instalar dependencias por primera vez. El proyecto no incluye node_modules ni dependencias descargadas.

## 2. Ejecutar desde PowerShell

Abre la carpeta descomprimida, escribe `powershell` en la barra de direcciones de Explorer y ejecuta:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\01_INSTALAR.ps1
```

En la misma carpeta, abre dos terminales independientes y ejecuta un comando en cada una:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\02_BACKEND.ps1
```

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\03_FRONTEND.ps1
```

Mantén ambas terminales abiertas. Accede a **http://localhost:4200**. Para detenerlas usa Ctrl+C.

- API: http://localhost:8000/api/productos
- Salud: http://localhost:8000/health
- Documentación: http://localhost:8000/docs
- Frontend: http://localhost:4200

La base de datos se crea automáticamente en backend al iniciar el servidor. `schema.sql` define la tabla y restricciones; `seed.json` contiene los 20 productos. El marcador app_meta evita volver a insertar los productos eliminados. Para reiniciar los datos, detén el backend y elimina `ferre_nexo.db` (se perderán cambios). No borres la base si quieres conservar la práctica.

## 3. Arquitectura

Navegador (Angular) → HTTP/JSON (proxy de desarrollo) → FastAPI → SQLite. FastAPI valida los datos con Pydantic y usa sqlite3 con consultas parametrizadas. El frontend no contiene inventario de respaldo: los datos se consultan mediante la API.

| Método | Ruta | Función |
|---|---|---|
| GET | /api/productos | Listar |
| GET | /api/productos/{id} | Consultar uno |
| POST | /api/productos | Crear (201) |
| PUT | /api/productos/{id} | Modificar |
| DELETE | /api/productos/{id} | Eliminar (204) |

Errores de validación: 422; SKU duplicado: 409; registro inexistente: 404. Stock entero no negativo, precio no negativo, SKU único. Pruebas de ejemplo en `pruebas.http` (VS Code REST Client u otro cliente HTTP); ajusta el ID a la respuesta de POST.

## 4. Evidencias para el reporte

1. Terminal del backend iniciada y documentación de la API.
2. Frontend mostrando los 20 productos y API conectada.
3. Alta de un producto de prueba y respuesta del servidor (DevTools > Network).
4. Edición del producto y confirmación al recargar.
5. Eliminación del producto de prueba y lista actualizada.
6. Repositorio Git publicado, con enlace real para el anexo.

No presentar ejemplos como pruebas realizadas si todavía no se han ejecutado.

## 5. Git (anexo obligatorio)

Ejecuta `powershell -NoProfile -ExecutionPolicy Bypass -File .\04_GIT.ps1` en la raíz. Si es tu primer repositorio, configura tu nombre y correo de Git:

```powershell
git config user.name "Tu nombre"
git config user.email "Tu correo"
git commit -m "Proyecto CRUD FerreNexo"
```

Crea un repositorio vacío en GitHub (sin README inicial). Copia su URL HTTPS real y ejecuta:

```powershell
git remote add origin URL_REAL_DE_TU_REPOSITORIO
git branch -M main
git push -u origin main
```

Sustituye URL_REAL_DE_TU_REPOSITORIO por tu enlace. Adjunta ese enlace en el PowerPoint. No se incluye un enlace inventado ni se publica en tu cuenta automáticamente.

## 6. Fuentes oficiales

- https://fastapi.tiangolo.com/tutorial/
- https://angular.dev/guide/http
- https://angular.dev/reference/versions
- https://www.sqlite.org/docs.html
- https://git-scm.com/book/es/v2

## 7. Si algo falla

- No reconocido: instala el requisito correspondiente y reinicia PowerShell.
- Puerto ocupado: cierra el proceso previo que usa el puerto; no cambies el puerto sin actualizar el proxy del frontend.
- Si no conecta la interfaz: abre primero /health y revisa la terminal del backend.
- Ejecuta `npm.cmd run build` dentro de frontend para compilar. La API se ejecuta con Uvicorn; no requiere compilación.
- Mantén el servidor local; no está configurado para publicación en Internet.

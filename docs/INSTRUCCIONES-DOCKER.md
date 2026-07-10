# Cómo correr la versión Docker

## 1. Ubicación de los archivos (tras la reorganización por capas)

```
LoginApp/
├── docker/
│   ├── Dockerfile
│   └── docker-compose.yml
├── src/LoginApp/        ← contexto real del build de Docker
│   ├── .dockerignore
│   └── ... (resto del proyecto .NET)
├── database/
└── docs/
```

El Dockerfile y el docker-compose.yml viven en `/docker`, separados del
código fuente, pero el **contexto de build** sigue siendo `src/LoginApp`
(la carpeta del proyecto .NET) — así el `.dockerignore` y los `COPY` del
Dockerfile seguían funcionando exactamente igual que antes de la
reorganización.

## 2. Cómo levantarlo

```powershell
cd docker
docker compose up --build
```

La primera vez tarda varios minutos (descarga las imágenes de .NET y de SQL
Server, y compila el proyecto). La propia aplicación crea la base de datos,
la tabla y los usuarios de prueba automáticamente al arrancar — no hace
falta ejecutar ningún script `.sql` a mano.

Cuando la consola muestre:
```
loginapp-web  | info: Program[0]
loginapp-web  |       Database 'GestionUsuariosDB' verified/created successfully.
```

Abre: **http://localhost:5000**

## 3. Usuario de prueba

| Campo | Valor |
|---|---|
| Usuario | `46844596` |
| Contraseña | `Ceplan2026*` |

## 4. Comandos útiles

Todos ejecutados desde la carpeta `docker/`:

```powershell
docker compose down       # apaga los contenedores (conserva los datos)
docker compose up         # los vuelve a levantar sin recompilar
docker compose down -v    # apaga y borra también los datos de SQL Server
```

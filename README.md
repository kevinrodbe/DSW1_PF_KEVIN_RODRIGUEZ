# DSW1_PF_KEVIN_RODRIGUEZ

Sistema para una asociación de comerciantes: socios, puestos, conceptos de cobro, deudas, pagos y reportes.

## Proyectos

| Proyecto | Contenido | URL |
|---|---|---|
| `DSW1_PF_KEVIN_RODRIGUEZ` | MVC, API REST, SignalR y cliente gRPC | http://localhost:5200 |
| `DSW1_PF_KEVIN_RODRIGUEZ.Grpc` | Servidor gRPC de reportes | http://localhost:5201 |

Capas: `Controllers`, `Models`, `Views`, `Hubs`, `Services` y `Repositories` (ADO.NET).

## Ejecución

Desde esta carpeta, con el contenedor `sqlserver` encendido:

1. Crear la base de datos:

```bash
docker exec -i sqlserver /opt/mssql-tools18/bin/sqlcmd -C -b -S localhost -U sa -P 'Mipwd123456!' < database/script.sql
```

2. Levantar el servicio gRPC:

```bash
dotnet run --project DSW1_PF_KEVIN_RODRIGUEZ.Grpc
```

3. En otra terminal, levantar la aplicación web:

```bash
dotnet run --project DSW1_PF_KEVIN_RODRIGUEZ
```

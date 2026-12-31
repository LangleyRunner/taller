# Gestión de vehículos en ASP.NET Core MVC

Tarea 12 del taller de principios SOLID y patrones de diseño. El proyecto parte del [repositorio de juanjoleong](https://github.com/juanjoleong/Best-Practices-Udla-Workshop/tree/e7af2dd7d5cfe3158e8a684ec0831ad847ad93c3).

## Ejecución local

Se utilizó el SDK .NET Core 3.1.426 con ASP.NET Core 3.1.32. Desde la raíz del repositorio, compila la solución y ejecuta las comprobaciones de consola.

```powershell
dotnet build "Best Practices.sln"
dotnet run --project Pruebas/Pruebas.csproj --no-build
```

Para iniciar el sitio, ejecuta el siguiente comando y abre [la página de inicio](http://127.0.0.1:5127/).

```powershell
dotnet run --project "BestPractices/Best Practices.csproj" --no-build --no-launch-profile --urls http://127.0.0.1:5127
```

El repositorio en memoria comparte la lista entre las solicitudes del mismo proceso. Al reiniciar se vacía. Para detener el sitio, pulsa Ctrl+C.

## Comprobación funcional

1. Agrega Mustang, Explorer y Escape. Comprueba que cada fila tenga un ID distinto y el año actual. Mustang y Escape son rojos. Explorer es negro.
2. Recarga la página y verifica que se conserven las tres filas.
3. Intenta encender un motor sin combustible. Carga 0,1 galones, enciende el motor y apágalo.
4. Elimina un vehículo y comprueba que desaparezca del listado.

## Decisiones de diseño

- **Repository**. El controlador usa la interfaz IVehicleRepository para consultar y modificar vehículos. InMemoryVehicleRepository devuelve copias y comprueba la versión antes de actualizar.
- **Factory Method**. Cada subclase de Creator define un modelo. VehicleCatalog proporciona las claves que la vista usa para generar los formularios.
- **Builder**. CarBuilder construye cada automóvil con los valores de VehicleDefaults. El año se calcula en cada alta. Las veinte propiedades del siguiente sprint se incorporarán cuando se definan sus tipos y valores.

El proyecto Pruebas verifica el cambio de año, el límite de 10 galones, las reglas del motor, los duplicados, el aislamiento de las copias, los cambios concurrentes y la eliminación. Si falla una comprobación, el proceso termina con un error.

# Sistema de matrícula universitaria

Abra ProyectoFinal_PorrasMarco.sln en Visual Studio 2022 con desarrollo web y compatibilidad para .NET 8. La solución contiene la aplicación MVC. El proyecto de integración se ejecuta por separado. El archivo global.json solicita 8.0.425 con latestFeature. La versión comprobada es 8.0.428. Identity y Entity Framework Core usan 8.0.11.

## Inicio con el respaldo

Siga [Restauración y acceso](../BaseDatos/Restauracion.md). Configure la conexión y las dos claves antes de iniciar. En Visual Studio seleccione el proyecto web y el perfil http. Pulse F5 y abra http://localhost:5142/ingresar manualmente. El perfil no abre el navegador. Detenga la aplicación después del primer inicio y desactive el restablecimiento. La aplicación aplica las migraciones al iniciar.

También puede ejecutar desde Proyecto en una terminal con el SDK instalado.

```text
dotnet restore ProyectoFinal_PorrasMarco.sln
dotnet build ProyectoFinal_PorrasMarco.sln
dotnet run --project ProyectoFinal_PorrasMarco --launch-profile http
```

## Pruebas de integración

Use una instancia local de pruebas con permisos para crear y eliminar bases temporales. En PowerShell, dentro de Proyecto, adapte la instancia y mantenga el nombre de catálogo indicado.

```powershell
$env:MATRICULA_PRUEBAS_CONNECTION = 'Server=localhost\SQLEXPRESS;Database=MatriculaUniversitaria_Pruebas;Trusted_Connection=True;TrustServerCertificate=True'
dotnet test .\ProyectoFinal_PorrasMarco.Pruebas\ProyectoFinal_PorrasMarco.Pruebas.csproj
Remove-Item Env:MATRICULA_PRUEBAS_CONNECTION
```

La suite exige ese catálogo como marca de prueba, añade un identificador aleatorio, migra la nueva base, carga datos ficticios y elimina únicamente la base de esa ejecución al terminar. No utilice una conexión de producción. El proyecto está incluido en el paquete aunque queda fuera del seguimiento habitual del repositorio.

## Alcance

El registro público crea estudiantes. Administración gestiona usuarios, carreras, cursos, matrículas y correcciones. La relación del docente con cada carrera se obtiene de los cursos asignados. La baja lógica excluye la oferta inactiva y conserva el historial. El docente gestiona listas y notas de sus cursos. El estudiante elige carrera, consulta disponibilidad por periodo y revisa su reporte personal.

Estas funciones quedan publicadas en el repositorio. El paquete de entrega puede traer, además, la base y las pruebas, que no reemplazan este historial.

https://github.com/mlporras/Programacion_Avanzada_sistema-matricula-universitaria

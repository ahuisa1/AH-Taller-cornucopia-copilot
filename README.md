# AH-Taller-cornucopia-copilot
Taller de historias de seguridad con OWASP Cornucopia y Github copilot
## Arquitectura del Sistema (Modelo C4)
 
Esta sección documenta la arquitectura completa de la solución **Lab_OIDC_PKCE_Web** utilizando los cuatro niveles de abstracción de la metodología **C4** mediante diagramas como código (**Mermaid.js**).
 
### Nivel 1: Diagrama de Contexto del Sistema (C1)
Muestra la interacción de alto nivel entre los actores, el sistema principal y los servicios externos de identidad y almacenamiento.
 
```mermaid
C4Context
    title Diagrama de Contexto - Sistema Lab_OIDC_PKCE_Web
 
    Person(usuario, "Usuario / Estudiante", "Consulta registros de autores y ejecuta pruebas de seguridad.")
    System(sistemaWeb, "Lab_OIDC_PKCE_Web", "Aplicación web en VB.NET 9 con controles de seguridad contra inyección SQL y autenticación OIDC.")
    System_Ext(idp, "Proveedor de Identidad (OIDC)", "Gestiona la autenticación de usuarios mediante flujo Authorization Code + PKCE.")
    SystemDb(sqlServer, "SQL Server (CornucopiaLabsDB)", "Almacena la información de autores y procedimientos almacenados.")
 
    Rel(usuario, sistemaWeb, "Interactúa mediante navegador web", "HTTPS")
    Rel(sistemaWeb, idp, "Autentica usuarios y valida tokens", "OIDC / PKCE")
    Rel(sistemaWeb, sqlServer, "Consulta datos mediante parámetros tipados", "TDS / SqlClient")
```
 
---
 
### Nivel 2: Diagrama de Contenedores (C2)
Detalla las unidades ejecutables, capas de validación y almacenes de datos que conforman internamente la solución.
 
```mermaid
C4Container
    title Diagrama de Contenedores - Lab_OIDC_PKCE_Web
 
    Person(usuario, "Usuario", "Ingresa parámetros de búsqueda desde el navegador.")
 
    Container_Boundary(c1, "Solución .NET 9 (Windows)") {
        Container(webApp, "Aplicación Web", "Visual Basic .NET 9", "Recibe las peticiones HTTP, sanitiza entradas con Integer.TryParse y renderiza la interfaz.")
        Container(testSuite, "Suite de Pruebas", "MSTest / .NET 9", "Ejecuta pruebas unitarias aisladas (seguridad SQLi) y pruebas de integración.")
    }
 
    ContainerDb(db, "Base de Datos Relacional", "SQL Server / LocalDB", "Base de datos CornucopiaLabsDB con procedimientos almacenados parametrizados.")
 
    Rel(usuario, webApp, "Envía ID de autor", "HTTPS / POST")
    Rel(webApp, db, "Ejecuta Procedimiento Almacenado", "Microsoft.Data.SqlClient")
    Rel(testSuite, webApp, "Valida reglas de negocio y bloqueos", "Referencias de proyecto")
```
 
---
 
### Nivel 3: Diagrama de Componentes (C3)
Descompone el interior de la aplicación web en sus módulos funcionales, separando la presentación UX accesible, la validación de seguridad y el acceso a datos.
 
```mermaid
C4Component
    title Diagrama de Componentes - Aplicación Web Lab_OIDC_PKCE_Web
 
    Person(usuario, "Usuario", "Navegador Web")
 
    Container_Boundary(webBoundary, "Proyecto Lab_OIDC_PKCE_Web (VB.NET 9)") {
        Component(uiUx, "Vista UX Segura", "BuscarAutorPage.RenderizarHtml", "Renderiza formulario HTML5/Bootstrap 5 con atributos ARIA y bloqueo de doble envío.")
        Component(ctrlSeguridad, "Controlador de Validación", "BuscarAutorPage.BuscarAutorSeguro", "Valida entrada con TryParse, codifica salidas (HtmlEncode) y oculta excepciones técnicas.")
        Component(dalRepo, "Repositorio de Datos", "OIDC_Vulnerable", "Gestiona la conexión SqlConnection y ejecuta el procedimiento almacenado parametrizado.")
    }
 
    ContainerDb(db, "CornucopiaLabsDB", "SQL Server", "Tabla de autores y SP dbo.VE5_BuscarAutorPorId.")
 
    Rel(usuario, uiUx, "Solicita formulario", "HTTP GET /")
    Rel(uiUx, ctrlSeguridad, "Envía ID en formato JSON", "HTTP POST /buscar-autor")
    Rel(ctrlSeguridad, dalRepo, "Invoca BuscarAutorInseguro(id)", "Llamada interna")
    Rel(dalRepo, db, "Ejecuta SP con parámetro tipado", "SqlCommand")
```
 
---
 
### Nivel 4: Diagrama de Código (C4)
Representa el detalle estructural a nivel de clases, propiedades, métodos y relaciones reales implementadas en Visual Basic .NET 9 y MSTest.
 
```mermaid
classDiagram
    class BuscarAutorPage {
        +RenderizarHtml()\$ String
        +BuscarAutorSeguro(idComentarioTexto As String)\$ ResultadoBusquedaAutor
    }
 
    class ResultadoBusquedaAutor {
        +Boolean Correcto
        +String Mensaje
        +String Autor
    }
 
    class OIDC_Vulnerable {
        +BuscarAutorInseguro(idComentario As String)\$ String
    }
 
    class OIDC_VulnerableTests {
        +BuscarAutorInseguro_IdDiez_EjecutaSinError()
        +BuscarAutorInseguro_InyeccionSql_DevuelveNothingSinConsultarLaBaseDeDatos()
    }
 
    BuscarAutorPage ..> ResultadoBusquedaAutor : retorna
    BuscarAutorPage --> OIDC_Vulnerable : invoca validación y consulta
    OIDC_VulnerableTests ..> OIDC_Vulnerable : verifica seguridad SQLi
```
 
---
 
### Escenarios y Diagrama de Secuencia
 
#### Escenario 1: Búsqueda de autor con ID válido
**Dado** un usuario en la página principal.<br/> 
**Cuando** envía un ID de autor válido en el formulario de búsqueda.<br/> 
**Entonces** la aplicación debe mostrar el nombre del autor correspondiente.

```mermaid
sequenceDiagram
    autonumber

    actor Usuario
    participant Web as Interfaz Web<br/>BuscarAutorPage
    participant Validacion as Validación<br/>Integer.TryParse
    participant OIDC as OIDC_Vulnerable
    participant SQL as SQL Server<br/>CornucopiaLabsDB
    participant SP as dbo.VE5_BuscarAutorPorId

    Usuario->>Web: GET /
    Web->>Web: RenderizarHtml()
    Web-->>Usuario: 200 OK<br/>Formulario de búsqueda

    Usuario->>Web: POST /buscar-autor<br/>idComentario
    Web->>Validacion: BuscarAutorSeguro(idTexto)
    Validacion->>Validacion: Integer.TryParse(idTexto, id)

    alt Entrada no numérica o id menor que 1
        Validacion-->>Web: Nothing
        Web->>Web: RenderizarHtml(<br/>"ID no válido", "alert-warning", idTexto)
        Web-->>Usuario: 200 OK<br/>Mensaje de validación
    else ID válido
        Validacion->>OIDC: BuscarAutorInseguro2(id.ToString())
        OIDC->>SQL: Abrir conexión mediante Using
        OIDC->>SQL: CommandType.StoredProcedure
        SQL->>SP: Ejecutar @Id como SqlDbType.Int
        SP->>SQL: Consultar dbo.VE5_Comentarios
        SQL-->>SP: Autor o resultado vacío
        SP-->>OIDC: SqlDataReader
        OIDC->>OIDC: Leer el resultado y liberar recursos

        alt Autor encontrado
            OIDC-->>Validacion: Nombre del autor
            Validacion-->>Web: Nombre del autor
            Web->>Web: HtmlEncode(autor)
            Web->>Web: RenderizarHtml(<br/>"Autor encontrado", "alert-success", idTexto)
            Web-->>Usuario: 200 OK<br/>Autor encontrado
        else Autor no encontrado
            OIDC-->>Validacion: Nothing
            Validacion-->>Web: Nothing
            Web->>Web: RenderizarHtml(<br/>"No se encontró el autor", "alert-warning", idTexto)
            Web-->>Usuario: 200 OK<br/>Registro no encontrado
        end

        opt Excepción de SQL o error controlado
            OIDC-->>Validacion: Nothing
            Validacion-->>Web: Nothing
            Web->>Web: Ocultar detalles técnicos
            Web->>Web: RenderizarHtml(<br/>"No se pudo completar la consulta", "alert-warning", idTexto)
            Web-->>Usuario: 200 OK<br/>Respuesta genérica
        end
    end
```
 
#### Escenario 2: Intento de inyección SQL en búsqueda de autor
**Dado** un usuario en la página principal.<br/> 
**Cuando** envía un ID de autor que intenta inyección SQL.<br/> 
**Entonces** la aplicación debe rechazar la entrada y no ejecutar la inyección.

```mermaid
sequenceDiagram
    autonumber

    actor Usuario
    participant Interfaz as Interfaz Web<br/>BuscarAutorPage
    participant Validacion as Validación<br/>Integer.TryParse
    participant OIDC as OIDC_Vulnerable
    participant SQL as SQL Server<br/>CornucopiaLabsDB
    participant SP as dbo.VE5_BuscarAutorPorId

    Usuario->>Interfaz: GET /
    Interfaz->>Interfaz: RenderizarHtml()
    Interfaz-->>Usuario: 200 OK<br/>Formulario HTML

    Usuario->>Interfaz: POST /buscar-autor<br/>idComentario'; DROP TABLE autores;
    Interfaz->>Validacion: BuscarAutorSeguro(idTexto)
    Validacion->>Validacion: Integer.TryParse(idTexto, id)

    alt Identificador inválido o menor que 1
        Validacion-->>Interfaz: Nothing
        Interfaz->>Interfaz: RenderizarHtml(alert-warning, idTexto)
        Interfaz-->>Usuario: 200 OK<br/>Mensaje de entrada inválida
    else Identificador válido
        Validacion->>OIDC: BuscarAutorInseguro2(id.ToString())
        OIDC->>SQL: Abrir conexión con Using
        OIDC->>SQL: Ejecutar CommandType.StoredProcedure
        OIDC->>SP: @Id INT tipado
        SP->>SQL: Consultar dbo.VE5_Comentarios
        SQL-->>SP: Autor o resultado vacío
        SP-->>OIDC: SqlDataReader
        OIDC->>OIDC: Leer resultado y cerrar recursos

        alt Autor encontrado
            OIDC-->>Validacion: Nombre del autor
            Validacion-->>Interfaz: Nombre del autor
            Interfaz->>Interfaz: HtmlEncode(autor)
            Interfaz->>Interfaz: RenderizarHtml(alert-success, idTexto)
            Interfaz-->>Usuario: 200 OK<br/>Autor encontrado
        else Autor no encontrado
            OIDC-->>Validacion: Nothing
            Validacion-->>Interfaz: Nothing
            Interfaz->>Interfaz: RenderizarHtml(alert-warning, idTexto)
            Interfaz-->>Usuario: 200 OK<br/>Registro no encontrado
        end

        alt Error de SQL controlado
            OIDC-->>Validacion: Nothing
            Validacion-->>Interfaz: Nothing
            Interfaz->>Interfaz: RenderizarHtml(alert-warning, idTexto)
            Interfaz-->>Usuario: 200 OK<br/>Respuesta genérica
        end
    end
```
 
---
 
### Notas Adicionales:
- Los diagramas fueron generados con herramientas de **Mermaid.js** integradas en el flujo de trabajo de **VSCode**.
- Se siguieron las prácticas recomendadas de **OWASP** para la validación y manejo de errores.
- La historia de usuario y criterios de aceptación están detallados en los **Issues** del repositorio.
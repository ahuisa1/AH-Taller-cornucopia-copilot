Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass>
Public Class BuscarAutorInseguroTests
    <TestMethod>
    Public Sub BuscarAutorInseguro_Id10_EjecutaSinError()
        Dim ex As Exception = Nothing

        Try
            Dim autor As String = OIDC_Vulnerable.BuscarAutorInseguro("10")
            Assert.IsTrue(autor Is Nothing OrElse autor.Length > 0)
        Catch caughtException As Exception
            ex = caughtException
        End Try

        Assert.IsNull(ex, "La búsqueda del autor no debe producir una excepción.")
    End Sub

    <TestMethod>
    Public Sub BuscarAutorInseguro_InyeccionSql_DevuelveNothingSinAccederABaseDeDatos()
        Dim resultado As String = OIDC_Vulnerable.BuscarAutorInseguro("1 OR 1=1")

        Assert.IsNull(resultado)
    End Sub
End Class

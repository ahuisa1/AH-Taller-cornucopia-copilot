Imports System.Collections.Concurrent
Imports System.Security.Cryptography
Imports System.Text
Imports Microsoft.Data.SqlClient

Public Class RegistroPKCE
    Public Property Usuario As String
    Public Property CodeChallenge As String
End Class

Public Module OIDC_Subsanado
    Private ReadOnly connectionString As String = "Server=(localdb)\MSSQLLocalDB;Database=CornucopiaLabsDB;Integrated Security=True;TrustServerCertificate=True;"
    Public CodigosProtegidos As New ConcurrentDictionary(Of String, RegistroPKCE)()

    ' 1. CLIENTE: Genera el secreto aleatorio (code_verifier)
    Public Function GenerarCodeVerifier() As String
        Dim bytes As Byte() = RandomNumberGenerator.GetBytes(32)
        Return Base64UrlEncode(bytes)
    End Function

    ' 2. CLIENTE: Calcula el hash SHA-256 (code_challenge)
    Public Function GenerarCodeChallenge(codeVerifier As String) As String
        Dim bytesVerifier As Byte() = Encoding.ASCII.GetBytes(codeVerifier)
        Dim hash As Byte() = SHA256.HashData(bytesVerifier)
        Return Base64UrlEncode(hash)
    End Function

    ' 3. SERVIDOR IDP: Valida usuario en CornucopiaLabsDB y emite code atado al code_challenge
    Public Function EmitirCodigoConPKCE(usuario As String, codeChallenge As String) As String
        If Not OIDC_Vulnerable.ExisteUsuarioEnBD(usuario) Then Return Nothing

        Dim code As String = "PKCE_CODE_" & Guid.NewGuid().ToString("N").Substring(0, 8)
        CodigosProtegidos(code) = New RegistroPKCE With {
            .Usuario = usuario,
            .CodeChallenge = codeChallenge
        }
        Return code
    End Function

    ' 4. SERVIDOR IDP: Verifica que SHA256(code_verifier) coincida con el code_challenge
    Public Function CanjearTokenConPKCE(code As String, codeVerifierRecibido As String) As String
        Dim registro As RegistroPKCE = Nothing
        If Not CodigosProtegidos.TryRemove(code, registro) Then Return Nothing
        If String.IsNullOrEmpty(codeVerifierRecibido) Then Return Nothing

        Dim challengeCalculado As String = GenerarCodeChallenge(codeVerifierRecibido)

        If CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(registro.CodeChallenge),
            Encoding.ASCII.GetBytes(challengeCalculado)) Then
            Return $"ID_TOKEN_JWT_PROTEGIDO_PARA_{registro.Usuario.ToUpper()}"
        End If

        Return Nothing ' Bloqueado: el verifier no corresponde al challenge original
    End Function

    Private Function Base64UrlEncode(input As Byte()) As String
        Return Convert.ToBase64String(input).TrimEnd("="c).Replace("+"c, "-"c).Replace("/"c, "_"c)
    End Function
End Module


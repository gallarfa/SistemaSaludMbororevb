
'importo espacio de nombre conector
Imports MySql.Data.MySqlClient

Module BaseDato
    'declaro variable/objeto conexion global
    Friend conexion As MySqlConnection
    Friend UsuarioActual As String
    Friend RolActual As String
    Friend IdProfesionalActual As Integer
    Friend IdPacienteActual As Integer
    Friend IdUsuarioActual As Integer
    Friend ReadOnly CadenaConexion As String =
        "server=localhost;user id=root;password=;database=SistemaSaludMborore;port=3308;"

    Sub Conectar()
        Try
            conexion = New MySqlConnection(CadenaConexion)
            conexion.Open()
            ' MsgBox("LA CONEXION A LA BASE DE DATOS SE REALIZO CON EXITO") ' Evitar popups molestos en inicio
            conexion.Close()
        Catch ex As Exception
            MsgBox("ERROR DE BASE DE DATOS: " & ex.Message)
        End Try
    End Sub

    Public Function ObtenerConexion() As MySqlConnection
        Return New MySqlConnection(CadenaConexion)
    End Function
End Module
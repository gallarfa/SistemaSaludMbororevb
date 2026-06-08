Public Class entPersona
    Public Property IdPersona As Integer
    Public Property Dni As String
    Public Property Apellido As String
    Public Property Nombre As String
    Public Property FechaNacimiento As Date
    Public Property LugarNacimiento As String
    Public Property Sexo As String
    Public Property Telefono As String
    Public Property Email As String
    Public Property Direccion As String
    Public Property ProfesionOcupacion As String
    Public Property EstadoCivil As String
    Public Property Foto As Byte()
    Public Property FotoTipo As String

    Public ReadOnly Property NombreCompleto As String
        Get
            Return Apellido & ", " & Nombre
        End Get
    End Property
End Class

Public Class Pacienteitem
    Public Property Id As Integer
    Public Property Nombre As String
    Public Property Dni As String
    Public Overrides Function ToString() As String
        Return Nombre & " - " & Dni
    End Function
End Class

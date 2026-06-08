Public Class entTurno
    Public Property IdTurno As Integer
    Public Property IdPaciente As Integer
    Public Property IdProfesional As Integer
    Public Property Fecha As Date
    Public Property Hora As String
    Public Property Estado As String
    Public Property MotivoConsulta As String
    Public Property FechaSolicitud As Date
    Public Property SolicitadoPor As Nullable(Of Integer)
    Public Property Observaciones As String
End Class

Module Inicio

    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Dim login As New frmLogin()
        If login.ShowDialog() = DialogResult.OK Then
            Application.Run(New frmPrincipal())
        End If
    End Sub

End Module

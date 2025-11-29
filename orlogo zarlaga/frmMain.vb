Public Class frmMain
    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblhello.Text = "Sain baina uu?" + Form1.txtUsername.Text
    End Sub
End Class
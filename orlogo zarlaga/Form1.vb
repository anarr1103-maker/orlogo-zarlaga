Imports System.Data.OleDb
Public Class Form1
    Dim accessDBAPath As String = Environment.CurrentDirectory.ToString + "\transBase.accdb"
    Dim connString As String = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={accessDBAPath};"
    Dim accessConn As New OleDbConnection(connString)

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        If txtUsername.Text.ToString.Length = 0 Then
            MsgBox("hereglegchiin ner ogno uu...", vbInformation + vbOKOnly, "Ogogdol dutuu")
        ElseIf txtpassword.Text.ToString.Length = 0 Then
            MsgBox("nuuts ug ogno uu...", vbInformation + vbOKOnly, "Ogogdol dutuu")
        Else
            Try
                accessConn.Open()
                Dim query As String = "SELECT COUNT(*) FROM userlist WHERE Username=@Uname AND Password=@Pwd;"
                Dim cmd As New OleDbCommand(query, accessConn)

                cmd.Parameters.AddWithValue("@uname", txtUsername.Text.Trim())
                cmd.Parameters.AddWithValue("@pwd", txtpassword.Text.Trim())

                Dim result As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                If result > 0 Then
                    Me.Visible = False
                    frmMain.show()
                Else
                    MsgBox("hereglegchiin ner eswel nuuuts ug buruu baina...", vbInformation + vbOKOnly, "login failed")
                End If
                accessConn.Close()
            Catch ex As Exception
                MsgBox($"aldaa garlaa: {ex.Message}")
            End Try
        End If
    End Sub

    Private Sub btnburtgeh_Click(sender As Object, e As EventArgs) Handles btnburtgeh.Click
        Me.Visible = False
        frmregister.Show()
    End Sub
End Class

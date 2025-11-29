Imports System.Data.OleDb

Public Class frmregister
    Dim accessDBAPath As String = Environment.CurrentDirectory.ToString + "\transBase.accdb"
    Dim connString As String = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={accessDBAPath};"
    Dim accessConn As New OleDbConnection(connString)

    Private Sub btnburtgeh_Click(sender As Object, e As EventArgs) Handles btnburtgeh.Click
        If txtUserNAME.Text.ToString.Length = 0 Then
            MsgBox("hereglegchiin ner ogno uu...", vbInformation + vbOKOnly, "Ogogdol dutuu")
        ElseIf txtpassword1.Text.ToString.Length = 0 Then
            MsgBox("nuuts ug ogno uu...", vbInformation + vbOKOnly, "Ogogdol dutuu")
        ElseIf txtpassword1.Text <> txtPassword2.Text Then
            MsgBox("nuuts ug adilhan ogno uu...", vbInformation + vbOKOnly, "ogogdol dutuu")
        Else
            Try
                accessConn.Open()
                Dim query As String = "SELECT COUNT(*) FROM userlist WHERE userName=@uname;"
                Dim cmd As New OleDbCommand(query, accessConn)
                cmd.Parameters.AddWithValue("@uname", txtUserNAME.Text.Trim())

                Dim result As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                If result > 0 Then
                    MsgBox(txtUserNAME.Text + "hereglegch burtgeltei baina...", vbInformation + vbOKOnly, "register failed")
                Else

                End If
                accessConn.Close()
            Catch ex As Exception
                MsgBox($"aldaa garlaa: {ex.Message}")
            End Try

        End If
    End Sub
End Class
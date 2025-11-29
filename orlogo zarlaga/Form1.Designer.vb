<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        txtUsername = New TextBox()
        Label2 = New Label()
        txtpassword = New TextBox()
        btnlogin = New Button()
        btnburtgeh = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(35, 54)
        Label1.Name = "Label1"
        Label1.Size = New Size(124, 20)
        Label1.TabIndex = 0
        Label1.Text = "hereglegchiin ner"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(35, 88)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(278, 27)
        txtUsername.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(35, 131)
        Label2.Name = "Label2"
        Label2.Size = New Size(65, 20)
        Label2.TabIndex = 2
        Label2.Text = "nuuts ug"
        ' 
        ' txtpassword
        ' 
        txtpassword.Location = New Point(35, 165)
        txtpassword.Name = "txtpassword"
        txtpassword.Size = New Size(278, 27)
        txtpassword.TabIndex = 3
        ' 
        ' btnlogin
        ' 
        btnlogin.Location = New Point(195, 219)
        btnlogin.Name = "btnlogin"
        btnlogin.Size = New Size(94, 29)
        btnlogin.TabIndex = 4
        btnlogin.Text = "newtreh"
        btnlogin.UseVisualStyleBackColor = True
        ' 
        ' btnburtgeh
        ' 
        btnburtgeh.Location = New Point(35, 219)
        btnburtgeh.Name = "btnburtgeh"
        btnburtgeh.Size = New Size(94, 29)
        btnburtgeh.TabIndex = 5
        btnburtgeh.Text = "burtgeh"
        btnburtgeh.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(378, 329)
        Controls.Add(btnburtgeh)
        Controls.Add(btnlogin)
        Controls.Add(txtpassword)
        Controls.Add(Label2)
        Controls.Add(txtUsername)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtpassword As TextBox
    Friend WithEvents btnlogin As Button
    Friend WithEvents btnburtgeh As Button

End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmregister
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtUserNAME = New TextBox()
        txtpassword1 = New TextBox()
        txtPassword2 = New TextBox()
        btnburtgeh = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(23, 27)
        Label1.Name = "Label1"
        Label1.Size = New Size(151, 20)
        Label1.TabIndex = 0
        Label1.Text = "HEREGLEGCHIIN NER"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(23, 102)
        Label2.Name = "Label2"
        Label2.Size = New Size(80, 20)
        Label2.TabIndex = 1
        Label2.Text = "NUUTS UG"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(23, 184)
        Label3.Name = "Label3"
        Label3.Size = New Size(146, 20)
        Label3.TabIndex = 2
        Label3.Text = "NUUTS UG DAWTAH"
        ' 
        ' txtUserNAME
        ' 
        txtUserNAME.Location = New Point(23, 59)
        txtUserNAME.Name = "txtUserNAME"
        txtUserNAME.Size = New Size(216, 27)
        txtUserNAME.TabIndex = 3
        ' 
        ' txtpassword1
        ' 
        txtpassword1.Location = New Point(23, 141)
        txtpassword1.Name = "txtpassword1"
        txtpassword1.Size = New Size(216, 27)
        txtpassword1.TabIndex = 4
        ' 
        ' txtPassword2
        ' 
        txtPassword2.Location = New Point(31, 223)
        txtPassword2.Name = "txtPassword2"
        txtPassword2.Size = New Size(208, 27)
        txtPassword2.TabIndex = 5
        ' 
        ' btnburtgeh
        ' 
        btnburtgeh.Location = New Point(191, 274)
        btnburtgeh.Name = "btnburtgeh"
        btnburtgeh.Size = New Size(94, 29)
        btnburtgeh.TabIndex = 6
        btnburtgeh.Text = "BURTGEH"
        btnburtgeh.UseVisualStyleBackColor = True
        ' 
        ' frmregister
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(394, 332)
        Controls.Add(btnburtgeh)
        Controls.Add(txtPassword2)
        Controls.Add(txtpassword1)
        Controls.Add(txtUserNAME)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmregister"
        Text = "frmRegister"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtUserNAME As TextBox
    Friend WithEvents txtpassword1 As TextBox
    Friend WithEvents txtPassword2 As TextBox
    Friend WithEvents btnburtgeh As Button
End Class

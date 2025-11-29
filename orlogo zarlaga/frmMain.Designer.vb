<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        lblhello = New Label()
        SuspendLayout()
        ' 
        ' lblhello
        ' 
        lblhello.AutoSize = True
        lblhello.Location = New Point(228, 72)
        lblhello.Name = "lblhello"
        lblhello.Size = New Size(53, 20)
        lblhello.TabIndex = 0
        lblhello.Text = "Label1"
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(679, 398)
        Controls.Add(lblhello)
        Name = "frmMain"
        Text = "sanhuugiin programm"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblhello As Label
End Class

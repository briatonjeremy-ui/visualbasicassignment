<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ViewCustomers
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
        lstCustomers = New ListBox()
        btnRefresh = New Button()
        SuspendLayout()
        ' 
        ' lstCustomers
        ' 
        lstCustomers.BackColor = SystemColors.Info
        lstCustomers.FormattingEnabled = True
        lstCustomers.Location = New Point(64, 12)
        lstCustomers.Name = "lstCustomers"
        lstCustomers.Size = New Size(668, 354)
        lstCustomers.TabIndex = 0
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = SystemColors.HotTrack
        btnRefresh.Location = New Point(290, 386)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(218, 52)
        btnRefresh.TabIndex = 1
        btnRefresh.Text = "Refresh List"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' ViewCustomers
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaptionText
        ClientSize = New Size(800, 450)
        Controls.Add(btnRefresh)
        Controls.Add(lstCustomers)
        Name = "ViewCustomers"
        Text = "View Customers"
        ResumeLayout(False)
    End Sub

    Friend WithEvents lstCustomers As ListBox
    Friend WithEvents btnRefresh As Button
End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class WithdrawForm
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
        lblAccountNumber = New Label()
        txtAccountNumber = New TextBox()
        lblAmount = New Label()
        txtAmount = New TextBox()
        btnWithdraw = New Button()
        btnCancel = New Button()
        SuspendLayout()
        ' 
        ' lblAccountNumber
        ' 
        lblAccountNumber.AutoSize = True
        lblAccountNumber.Location = New Point(119, 63)
        lblAccountNumber.Name = "lblAccountNumber"
        lblAccountNumber.Size = New Size(151, 25)
        lblAccountNumber.TabIndex = 0
        lblAccountNumber.Text = "Account Number:"
        ' 
        ' txtAccountNumber
        ' 
        txtAccountNumber.Location = New Point(310, 57)
        txtAccountNumber.Name = "txtAccountNumber"
        txtAccountNumber.Size = New Size(224, 31)
        txtAccountNumber.TabIndex = 1
        ' 
        ' lblAmount
        ' 
        lblAmount.AutoSize = True
        lblAmount.Location = New Point(189, 133)
        lblAmount.Name = "lblAmount"
        lblAmount.Size = New Size(81, 25)
        lblAmount.TabIndex = 2
        lblAmount.Text = "Amount:"
        ' 
        ' txtAmount
        ' 
        txtAmount.Location = New Point(310, 133)
        txtAmount.Name = "txtAmount"
        txtAmount.Size = New Size(224, 31)
        txtAmount.TabIndex = 3
        ' 
        ' btnWithdraw
        ' 
        btnWithdraw.BackColor = SystemColors.HotTrack
        btnWithdraw.Location = New Point(159, 217)
        btnWithdraw.Name = "btnWithdraw"
        btnWithdraw.Size = New Size(156, 76)
        btnWithdraw.TabIndex = 4
        btnWithdraw.Text = "Withdraw"
        btnWithdraw.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = SystemColors.HotTrack
        btnCancel.Location = New Point(386, 217)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(148, 76)
        btnCancel.TabIndex = 5
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' WithdrawForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ControlText
        ClientSize = New Size(800, 450)
        Controls.Add(btnCancel)
        Controls.Add(btnWithdraw)
        Controls.Add(txtAmount)
        Controls.Add(lblAmount)
        Controls.Add(txtAccountNumber)
        Controls.Add(lblAccountNumber)
        ForeColor = SystemColors.ControlLightLight
        Name = "WithdrawForm"
        Text = "Withdraw Money"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblAccountNumber As Label
    Friend WithEvents txtAccountNumber As TextBox
    Friend WithEvents lblAmount As Label
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents btnWithdraw As Button
    Friend WithEvents btnCancel As Button
End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DepositForm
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
        lblAccount = New Label()
        txtAccountNumber = New TextBox()
        lblAmount = New Label()
        txtAmount = New TextBox()
        btnDeposit = New Button()
        btnCancel = New Button()
        SuspendLayout()
        ' 
        ' lblAccount
        ' 
        lblAccount.AutoSize = True
        lblAccount.Location = New Point(135, 74)
        lblAccount.Name = "lblAccount"
        lblAccount.Size = New Size(151, 25)
        lblAccount.TabIndex = 0
        lblAccount.Text = "Account Number:"
        ' 
        ' txtAccountNumber
        ' 
        txtAccountNumber.Location = New Point(307, 74)
        txtAccountNumber.Name = "txtAccountNumber"
        txtAccountNumber.Size = New Size(273, 31)
        txtAccountNumber.TabIndex = 1
        ' 
        ' lblAmount
        ' 
        lblAmount.AutoSize = True
        lblAmount.Location = New Point(205, 154)
        lblAmount.Name = "lblAmount"
        lblAmount.Size = New Size(81, 25)
        lblAmount.TabIndex = 2
        lblAmount.Text = "Amount:"
        ' 
        ' txtAmount
        ' 
        txtAmount.Location = New Point(307, 148)
        txtAmount.Name = "txtAmount"
        txtAmount.Size = New Size(273, 31)
        txtAmount.TabIndex = 3
        ' 
        ' btnDeposit
        ' 
        btnDeposit.BackColor = SystemColors.HotTrack
        btnDeposit.Location = New Point(182, 232)
        btnDeposit.Name = "btnDeposit"
        btnDeposit.Size = New Size(136, 73)
        btnDeposit.TabIndex = 4
        btnDeposit.Text = "Deposit"
        btnDeposit.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = SystemColors.HotTrack
        btnCancel.Location = New Point(432, 232)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(148, 73)
        btnCancel.TabIndex = 5
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' DepositForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.InfoText
        ClientSize = New Size(800, 450)
        Controls.Add(btnCancel)
        Controls.Add(btnDeposit)
        Controls.Add(txtAmount)
        Controls.Add(lblAmount)
        Controls.Add(txtAccountNumber)
        Controls.Add(lblAccount)
        ForeColor = SystemColors.ButtonHighlight
        Name = "DepositForm"
        Text = "DepositForm"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblAccount As Label
    Friend WithEvents txtAccountNumber As TextBox
    Friend WithEvents lblAmount As Label
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents btnDeposit As Button
    Friend WithEvents btnCancel As Button
End Class

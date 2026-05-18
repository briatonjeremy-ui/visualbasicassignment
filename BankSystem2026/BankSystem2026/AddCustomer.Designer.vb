<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddCustomer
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
        lblFullName = New Label()
        txtFullName = New TextBox()
        lblAccountNumber = New Label()
        txtAccountNumber = New TextBox()
        lblPhone = New Label()
        txtPhone = New TextBox()
        lblAddress = New Label()
        txtAddress = New TextBox()
        lblEmail = New Label()
        txtEmail = New TextBox()
        lblIDNumber = New Label()
        txtIDNumber = New TextBox()
        lblBalance = New Label()
        txtBalance = New TextBox()
        lblPIN = New Label()
        txtPIN = New TextBox()
        btnSave = New Button()
        btnCancel = New Button()
        SuspendLayout()
        ' 
        ' lblFullName
        ' 
        lblFullName.AutoSize = True
        lblFullName.Location = New Point(68, 21)
        lblFullName.Name = "lblFullName"
        lblFullName.Size = New Size(95, 25)
        lblFullName.TabIndex = 0
        lblFullName.Text = "Full Name:"
        ' 
        ' txtFullName
        ' 
        txtFullName.Location = New Point(182, 18)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(441, 31)
        txtFullName.TabIndex = 1
        ' 
        ' lblAccountNumber
        ' 
        lblAccountNumber.AutoSize = True
        lblAccountNumber.Location = New Point(12, 86)
        lblAccountNumber.Name = "lblAccountNumber"
        lblAccountNumber.Size = New Size(151, 25)
        lblAccountNumber.TabIndex = 2
        lblAccountNumber.Text = "Account Number:"
        ' 
        ' txtAccountNumber
        ' 
        txtAccountNumber.Location = New Point(182, 83)
        txtAccountNumber.Name = "txtAccountNumber"
        txtAccountNumber.Size = New Size(441, 31)
        txtAccountNumber.TabIndex = 3
        ' 
        ' lblPhone
        ' 
        lblPhone.AutoSize = True
        lblPhone.Location = New Point(97, 146)
        lblPhone.Name = "lblPhone"
        lblPhone.Size = New Size(66, 25)
        lblPhone.TabIndex = 4
        lblPhone.Text = "Phone:"
        ' 
        ' txtPhone
        ' 
        txtPhone.Location = New Point(182, 146)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(441, 31)
        txtPhone.TabIndex = 5
        ' 
        ' lblAddress
        ' 
        lblAddress.AutoSize = True
        lblAddress.Location = New Point(82, 214)
        lblAddress.Name = "lblAddress"
        lblAddress.Size = New Size(81, 25)
        lblAddress.TabIndex = 6
        lblAddress.Text = "Address:"
        ' 
        ' txtAddress
        ' 
        txtAddress.Location = New Point(182, 214)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(441, 31)
        txtAddress.TabIndex = 7
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Location = New Point(105, 282)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(58, 25)
        lblEmail.TabIndex = 8
        lblEmail.Text = "Email:"
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(182, 279)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(441, 31)
        txtEmail.TabIndex = 9
        ' 
        ' lblIDNumber
        ' 
        lblIDNumber.AutoSize = True
        lblIDNumber.Location = New Point(59, 351)
        lblIDNumber.Name = "lblIDNumber"
        lblIDNumber.Size = New Size(104, 25)
        lblIDNumber.TabIndex = 10
        lblIDNumber.Text = "ID Number:"
        ' 
        ' txtIDNumber
        ' 
        txtIDNumber.Location = New Point(182, 348)
        txtIDNumber.Name = "txtIDNumber"
        txtIDNumber.Size = New Size(441, 31)
        txtIDNumber.TabIndex = 11
        ' 
        ' lblBalance
        ' 
        lblBalance.AutoSize = True
        lblBalance.Location = New Point(41, 416)
        lblBalance.Name = "lblBalance"
        lblBalance.Size = New Size(122, 25)
        lblBalance.TabIndex = 12
        lblBalance.Text = "Initial Balance:"
        ' 
        ' txtBalance
        ' 
        txtBalance.Location = New Point(182, 416)
        txtBalance.Name = "txtBalance"
        txtBalance.Size = New Size(441, 31)
        txtBalance.TabIndex = 13
        ' 
        ' lblPIN
        ' 
        lblPIN.AutoSize = True
        lblPIN.Location = New Point(28, 485)
        lblPIN.Name = "lblPIN"
        lblPIN.Size = New Size(135, 25)
        lblPIN.TabIndex = 14
        lblPIN.Text = "PIN (4-6 digits):"
        ' 
        ' txtPIN
        ' 
        txtPIN.Location = New Point(182, 482)
        txtPIN.Name = "txtPIN"
        txtPIN.Size = New Size(441, 31)
        txtPIN.TabIndex = 15
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = SystemColors.HotTrack
        btnSave.Location = New Point(182, 586)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(203, 92)
        btnSave.TabIndex = 16
        btnSave.Text = "Save Customer"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = SystemColors.HotTrack
        btnCancel.Location = New Point(441, 586)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(182, 92)
        btnCancel.TabIndex = 17
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' AddCustomer
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ControlText
        ClientSize = New Size(800, 816)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(txtPIN)
        Controls.Add(lblPIN)
        Controls.Add(txtBalance)
        Controls.Add(lblBalance)
        Controls.Add(txtIDNumber)
        Controls.Add(lblIDNumber)
        Controls.Add(txtEmail)
        Controls.Add(lblEmail)
        Controls.Add(txtAddress)
        Controls.Add(lblAddress)
        Controls.Add(txtPhone)
        Controls.Add(lblPhone)
        Controls.Add(txtAccountNumber)
        Controls.Add(lblAccountNumber)
        Controls.Add(txtFullName)
        Controls.Add(lblFullName)
        ForeColor = SystemColors.HighlightText
        Name = "AddCustomer"
        Text = "Add New Customer"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblFullName As Label
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents lblAccountNumber As Label
    Friend WithEvents txtAccountNumber As TextBox
    Friend WithEvents lblPhone As Label
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents lblAddress As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblIDNumber As Label
    Friend WithEvents txtIDNumber As TextBox
    Friend WithEvents lblBalance As Label
    Friend WithEvents txtBalance As TextBox
    Friend WithEvents lblPIN As Label
    Friend WithEvents txtPIN As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button
End Class

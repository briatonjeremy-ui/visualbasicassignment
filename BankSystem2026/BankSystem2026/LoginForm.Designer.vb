<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm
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
        lblTitle = New Label()
        lblUser = New Label()
        txtUsername = New TextBox()
        lblPin = New Label()
        txtPin = New TextBox()
        btnLogin = New Button()
        chkCustomerMode = New CheckBox()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(358, 33)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(252, 25)
        lblTitle.TabIndex = 0
        lblTitle.Text = "BANK MANAGEMENT SYSTEM"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblUser
        ' 
        lblUser.AutoSize = True
        lblUser.Location = New Point(58, 121)
        lblUser.Name = "lblUser"
        lblUser.Size = New Size(247, 25)
        lblUser.TabIndex = 1
        lblUser.Text = "Username / Account Number:"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(339, 118)
        txtUsername.Multiline = True
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(342, 31)
        txtUsername.TabIndex = 2
        ' 
        ' lblPin
        ' 
        lblPin.AutoSize = True
        lblPin.Location = New Point(261, 189)
        lblPin.Name = "lblPin"
        lblPin.Size = New Size(44, 25)
        lblPin.TabIndex = 3
        lblPin.Text = "PIN:"
        ' 
        ' txtPin
        ' 
        txtPin.Location = New Point(339, 183)
        txtPin.Name = "txtPin"
        txtPin.Size = New Size(342, 31)
        txtPin.TabIndex = 4
        txtPin.UseSystemPasswordChar = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = SystemColors.HotTrack
        btnLogin.Location = New Point(405, 353)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(205, 62)
        btnLogin.TabIndex = 5
        btnLogin.Text = "LOGIN"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' chkCustomerMode
        ' 
        chkCustomerMode.AutoSize = True
        chkCustomerMode.Location = New Point(363, 251)
        chkCustomerMode.Name = "chkCustomerMode"
        chkCustomerMode.Size = New Size(186, 29)
        chkCustomerMode.TabIndex = 6
        chkCustomerMode.Text = "Login as Customer"
        chkCustomerMode.UseVisualStyleBackColor = True
        ' 
        ' LoginForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ControlText
        ClientSize = New Size(969, 574)
        Controls.Add(chkCustomerMode)
        Controls.Add(btnLogin)
        Controls.Add(txtPin)
        Controls.Add(lblPin)
        Controls.Add(txtUsername)
        Controls.Add(lblUser)
        Controls.Add(lblTitle)
        ForeColor = SystemColors.ButtonHighlight
        Name = "LoginForm"
        Text = "Bank Management System – Login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblUser As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPin As Label
    Friend WithEvents txtPin As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents chkCustomerMode As CheckBox

End Class

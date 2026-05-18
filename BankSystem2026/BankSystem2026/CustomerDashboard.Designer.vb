<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CustomerDashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CustomerDashboard))
        lblWelcome = New Label()
        lblBalance = New Label()
        btnDeposit = New Button()
        btnWithdraw = New Button()
        btnShowHistory = New Button()
        btnLogout = New Button()
        dgvHistory = New DataGridView()
        btnPrintHistory = New Button()
        PrintDocumentHistory = New Printing.PrintDocument()
        PrintPreviewDialogHistory = New PrintPreviewDialog()
        CType(dgvHistory, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Location = New Point(63, 9)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(151, 25)
        lblWelcome.TabIndex = 0
        lblWelcome.Text = "Welcome, [Name]"
        ' 
        ' lblBalance
        ' 
        lblBalance.AutoSize = True
        lblBalance.Location = New Point(63, 59)
        lblBalance.Name = "lblBalance"
        lblBalance.Size = New Size(140, 25)
        lblBalance.TabIndex = 1
        lblBalance.Text = "Your Balance: $0"
        ' 
        ' btnDeposit
        ' 
        btnDeposit.BackColor = SystemColors.HotTrack
        btnDeposit.Location = New Point(591, 217)
        btnDeposit.Name = "btnDeposit"
        btnDeposit.Size = New Size(134, 59)
        btnDeposit.TabIndex = 2
        btnDeposit.Text = "Deposit"
        btnDeposit.UseVisualStyleBackColor = False
        ' 
        ' btnWithdraw
        ' 
        btnWithdraw.BackColor = SystemColors.HotTrack
        btnWithdraw.Location = New Point(592, 101)
        btnWithdraw.Name = "btnWithdraw"
        btnWithdraw.Size = New Size(137, 59)
        btnWithdraw.TabIndex = 3
        btnWithdraw.Text = "Withdraw"
        btnWithdraw.UseVisualStyleBackColor = False
        ' 
        ' btnShowHistory
        ' 
        btnShowHistory.BackColor = SystemColors.HotTrack
        btnShowHistory.Location = New Point(91, 425)
        btnShowHistory.Name = "btnShowHistory"
        btnShowHistory.Size = New Size(347, 50)
        btnShowHistory.TabIndex = 4
        btnShowHistory.Text = "Show Transaction History"
        btnShowHistory.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = SystemColors.HotTrack
        btnLogout.Location = New Point(590, 322)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(135, 59)
        btnLogout.TabIndex = 5
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' dgvHistory
        ' 
        dgvHistory.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        dgvHistory.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        dgvHistory.BackgroundColor = SystemColors.ActiveCaptionText
        dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvHistory.GridColor = SystemColors.HotTrack
        dgvHistory.Location = New Point(63, 101)
        dgvHistory.Name = "dgvHistory"
        dgvHistory.RowHeadersWidth = 62
        dgvHistory.Size = New Size(459, 296)
        dgvHistory.TabIndex = 6
        ' 
        ' btnPrintHistory
        ' 
        btnPrintHistory.BackColor = SystemColors.HotTrack
        btnPrintHistory.Location = New Point(592, 434)
        btnPrintHistory.Name = "btnPrintHistory"
        btnPrintHistory.Size = New Size(134, 54)
        btnPrintHistory.TabIndex = 7
        btnPrintHistory.Text = "Print History"
        btnPrintHistory.UseVisualStyleBackColor = False
        ' 
        ' PrintDocumentHistory
        ' 
        ' 
        ' PrintPreviewDialogHistory
        ' 
        PrintPreviewDialogHistory.AutoScrollMargin = New Size(0, 0)
        PrintPreviewDialogHistory.AutoScrollMinSize = New Size(0, 0)
        PrintPreviewDialogHistory.ClientSize = New Size(400, 300)
        PrintPreviewDialogHistory.Enabled = True
        PrintPreviewDialogHistory.Icon = CType(resources.GetObject("PrintPreviewDialogHistory.Icon"), Icon)
        PrintPreviewDialogHistory.Name = "PrintPreviewDialogHistory"
        PrintPreviewDialogHistory.Visible = False
        ' 
        ' CustomerDashboard
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaptionText
        ClientSize = New Size(800, 500)
        Controls.Add(btnPrintHistory)
        Controls.Add(dgvHistory)
        Controls.Add(btnLogout)
        Controls.Add(btnShowHistory)
        Controls.Add(btnWithdraw)
        Controls.Add(btnDeposit)
        Controls.Add(lblBalance)
        Controls.Add(lblWelcome)
        ForeColor = SystemColors.ControlLightLight
        Name = "CustomerDashboard"
        Text = "Customer Dashboard"
        CType(dgvHistory, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblBalance As Label
    Friend WithEvents btnDeposit As Button
    Friend WithEvents btnWithdraw As Button
    Friend WithEvents btnHistory As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents dgvHistory As DataGridView
    Friend WithEvents btnShowHistory As Button
    Friend WithEvents btnPrintHistory As Button
    Friend WithEvents PrintDocumentHistory As Printing.PrintDocument
    Friend WithEvents PrintPreviewDialogHistory As PrintPreviewDialog
End Class

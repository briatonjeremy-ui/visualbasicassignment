<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReportsForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ReportsForm))
        btnLoadReport = New Button()
        dgvCustomers = New DataGridView()
        lblTotalDeposits = New Label()
        lblTotalWithdrawals = New Label()
        btnClose = New Button()
        btnPrint = New Button()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        PrintDocument1 = New Printing.PrintDocument()
        CType(dgvCustomers, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnLoadReport
        ' 
        btnLoadReport.BackColor = SystemColors.HotTrack
        btnLoadReport.Location = New Point(519, 375)
        btnLoadReport.Name = "btnLoadReport"
        btnLoadReport.Size = New Size(117, 63)
        btnLoadReport.TabIndex = 0
        btnLoadReport.Text = "Load Report"
        btnLoadReport.UseVisualStyleBackColor = False
        ' 
        ' dgvCustomers
        ' 
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        dgvCustomers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        dgvCustomers.BackgroundColor = SystemColors.Info
        dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvCustomers.Dock = DockStyle.Top
        dgvCustomers.Location = New Point(0, 0)
        dgvCustomers.Name = "dgvCustomers"
        dgvCustomers.RowHeadersWidth = 62
        dgvCustomers.Size = New Size(800, 369)
        dgvCustomers.TabIndex = 1
        ' 
        ' lblTotalDeposits
        ' 
        lblTotalDeposits.AutoSize = True
        lblTotalDeposits.Location = New Point(39, 372)
        lblTotalDeposits.Name = "lblTotalDeposits"
        lblTotalDeposits.Size = New Size(153, 25)
        lblTotalDeposits.TabIndex = 2
        lblTotalDeposits.Text = "Total Deposits: $0"
        ' 
        ' lblTotalWithdrawals
        ' 
        lblTotalWithdrawals.AutoSize = True
        lblTotalWithdrawals.Location = New Point(12, 416)
        lblTotalWithdrawals.Name = "lblTotalWithdrawals"
        lblTotalWithdrawals.Size = New Size(180, 25)
        lblTotalWithdrawals.TabIndex = 3
        lblTotalWithdrawals.Text = "Total Withdrawals: $0"
        ' 
        ' btnClose
        ' 
        btnClose.BackColor = SystemColors.HotTrack
        btnClose.Location = New Point(668, 372)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(120, 63)
        btnClose.TabIndex = 4
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = SystemColors.HotTrack
        btnPrint.Location = New Point(349, 375)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(124, 60)
        btnPrint.TabIndex = 5
        btnPrint.Text = "Print Report"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' PrintPreviewDialog1
        ' 
        PrintPreviewDialog1.AutoScrollMargin = New Size(0, 0)
        PrintPreviewDialog1.AutoScrollMinSize = New Size(0, 0)
        PrintPreviewDialog1.ClientSize = New Size(400, 300)
        PrintPreviewDialog1.Enabled = True
        PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), Icon)
        PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        PrintPreviewDialog1.Visible = False
        ' 
        ' ReportsForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ControlText
        ClientSize = New Size(800, 450)
        Controls.Add(btnPrint)
        Controls.Add(btnClose)
        Controls.Add(lblTotalWithdrawals)
        Controls.Add(lblTotalDeposits)
        Controls.Add(dgvCustomers)
        Controls.Add(btnLoadReport)
        ForeColor = SystemColors.ControlLightLight
        Name = "ReportsForm"
        Text = "Reports – Customers & Totals"
        CType(dgvCustomers, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnLoadReport As Button
    Friend WithEvents dgvCustomers As DataGridView
    Friend WithEvents lblTotalDeposits As Label
    Friend WithEvents lblTotalWithdrawals As Label
    Friend WithEvents btnClose As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
End Class

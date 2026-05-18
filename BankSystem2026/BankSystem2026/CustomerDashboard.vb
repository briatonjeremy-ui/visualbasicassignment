Imports System.IO
Imports System.Data
Imports System.Drawing.Printing

Public Class CustomerDashboard

    Private customerAccount As String
    Private customerName As String
    Private currentBalance As Decimal

    Public Sub New(account As String, name As String, balance As Decimal)
        InitializeComponent()
        customerAccount = account
        customerName = name
        currentBalance = balance

        ' Attach event handlers
        AddHandler btnDeposit.Click, AddressOf Me.btnDeposit_Click
        AddHandler btnWithdraw.Click, AddressOf Me.btnWithdraw_Click
        AddHandler btnLogout.Click, AddressOf Me.btnLogout_Click
        AddHandler btnShowHistory.Click, AddressOf Me.btnShowHistory_Click
        AddHandler btnPrintHistory.Click, AddressOf Me.btnPrintHistory_Click
    End Sub

    Private Sub CustomerDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = "Welcome, " & customerName
        lblBalance.Text = "Your Balance: " & currentBalance.ToString("C")

        ' Initially hide history grid
        dgvHistory.Visible = False

        ' --- Set grid text to BLACK ---
        dgvHistory.DefaultCellStyle.ForeColor = Color.Black
        dgvHistory.DefaultCellStyle.BackColor = Color.White
        dgvHistory.DefaultCellStyle.SelectionBackColor = Color.LightBlue
        dgvHistory.DefaultCellStyle.SelectionForeColor = Color.Black
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        dgvHistory.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        dgvHistory.DefaultCellStyle.Font = New Font("Segoe UI", 8)
    End Sub

    ' Load transaction history from file
    Private Sub LoadTransactionHistory()
        Dim dt As New DataTable()
        dt.Columns.Add("Date")
        dt.Columns.Add("Type")
        dt.Columns.Add("Amount")

        If File.Exists(transactionFilePath) Then
            Dim lines = File.ReadAllLines(transactionFilePath)
            For Each line In lines
                Dim parts = line.Split("|"c)
                If parts.Length >= 4 AndAlso parts(0) = customerAccount Then
                    dt.Rows.Add(parts(3), parts(1), Decimal.Parse(parts(2)).ToString("C"))
                End If
            Next
        End If

        dgvHistory.DataSource = dt
        dgvHistory.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)

        If dt.Rows.Count = 0 Then
            MessageBox.Show("No transactions found for this account.", "History")
        End If
    End Sub

    ' Show History button
    Private Sub btnShowHistory_Click(sender As Object, e As EventArgs)
        LoadTransactionHistory()
        dgvHistory.Visible = True
        dgvHistory.Refresh()
    End Sub

    ' Deposit
    Private Sub btnDeposit_Click(sender As Object, e As EventArgs)
        Dim amount As Decimal = InputBox("Enter amount to deposit:", "Deposit")
        If amount <= 0 Then Return

        Dim customers = GetAllCustomers()
        For i As Integer = 0 To customers.Count - 1
            Dim parts = customers(i).Split("|"c)
            If parts(1) = customerAccount Then
                Dim newBalance As Decimal = Decimal.Parse(parts(6)) + amount
                parts(6) = newBalance.ToString()
                customers(i) = String.Join("|", parts)
                currentBalance = newBalance
                Exit For
            End If
        Next
        SaveAllCustomers(customers)
        LogTransaction(customerAccount, "Deposit", amount)

        lblBalance.Text = "Your Balance: " & currentBalance.ToString("C")
        MessageBox.Show("Deposit successful!", "Success")

        If dgvHistory.Visible Then LoadTransactionHistory()
    End Sub

    ' Withdraw
    Private Sub btnWithdraw_Click(sender As Object, e As EventArgs)
        Dim amount As Decimal = InputBox("Enter amount to withdraw:", "Withdraw")
        If amount <= 0 Then Return
        If amount > currentBalance Then
            MessageBox.Show("Insufficient balance.")
            Return
        End If

        Dim customers = GetAllCustomers()
        For i As Integer = 0 To customers.Count - 1
            Dim parts = customers(i).Split("|"c)
            If parts(1) = customerAccount Then
                Dim newBalance As Decimal = Decimal.Parse(parts(6)) - amount
                parts(6) = newBalance.ToString()
                customers(i) = String.Join("|", parts)
                currentBalance = newBalance
                Exit For
            End If
        Next
        SaveAllCustomers(customers)
        LogTransaction(customerAccount, "Withdraw", amount)

        lblBalance.Text = "Your Balance: " & currentBalance.ToString("C")
        MessageBox.Show("Withdrawal successful!", "Success")

        If dgvHistory.Visible Then LoadTransactionHistory()
    End Sub

    ' Print transaction history
    Private Sub btnPrintHistory_Click(sender As Object, e As EventArgs)
        If dgvHistory.Rows.Count = 0 Then
            MessageBox.Show("No data to print. Please load transaction history first.", "Print")
            Return
        End If
        PrintPreviewDialogHistory.Document = PrintDocumentHistory
        PrintPreviewDialogHistory.ShowDialog()
    End Sub

    Private Sub PrintDocumentHistory_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocumentHistory.PrintPage
        ' Draw the DataGridView content
        Dim bm As New Bitmap(dgvHistory.Width, dgvHistory.Height)
        dgvHistory.DrawToBitmap(bm, New Rectangle(0, 0, dgvHistory.Width, dgvHistory.Height))
        e.Graphics.DrawString("Transaction History - Account: " & customerAccount, New Font("Arial", 16), Brushes.Black, 50, 20)
        e.Graphics.DrawImage(bm, 50, 60)
        e.Graphics.DrawString("Printed: " & DateTime.Now.ToString(), New Font("Arial", 9), Brushes.Black, 50, dgvHistory.Height + 70)
    End Sub

    ' Logout
    Private Sub btnLogout_Click(sender As Object, e As EventArgs)
        Me.Close()
        Dim login As New LoginForm()
        login.Show()
    End Sub

End Class
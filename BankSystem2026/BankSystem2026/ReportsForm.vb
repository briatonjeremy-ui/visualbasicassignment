Imports System.IO
Imports System.Data
Imports System.Drawing.Printing

Public Class ReportsForm

    Private Sub btnLoadReport_Click(sender As Object, e As EventArgs) Handles btnLoadReport.Click
        LoadReport()
    End Sub

    Private Sub LoadReport()
        Dim customers = GetAllCustomers()
        Dim dt As New DataTable()
        dt.Columns.Add("Full Name")
        dt.Columns.Add("Account Number")
        dt.Columns.Add("Phone")
        dt.Columns.Add("Address")
        dt.Columns.Add("Email")
        dt.Columns.Add("ID Number")
        dt.Columns.Add("Balance")
        dt.Columns.Add("PIN")

        For Each line As String In customers
            Dim parts = line.Split("|"c)
            If parts.Length >= 8 Then
                dt.Rows.Add(parts(0), parts(1), parts(2), parts(3), parts(4), parts(5), parts(6), parts(7))
            End If
        Next

        dgvCustomers.DataSource = dt
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells

        Dim totalDeposits As Decimal = GetTotalDeposits()
        Dim totalWithdrawals As Decimal = GetTotalWithdrawals()

        lblTotalDeposits.Text = "Total Deposits: " & totalDeposits.ToString("C")
        lblTotalWithdrawals.Text = "Total Withdrawals: " & totalWithdrawals.ToString("C")

        MessageBox.Show("Report loaded with " & dt.Rows.Count & " customers.")
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    ' Print the DataGridView
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.ShowDialog()
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        ' Draw the DataGridView content on the page
        Dim bm As New Bitmap(dgvCustomers.Width, dgvCustomers.Height)
        dgvCustomers.DrawToBitmap(bm, New Rectangle(0, 0, dgvCustomers.Width, dgvCustomers.Height))
        e.Graphics.DrawImage(bm, 50, 50)
        ' Optional: add title and totals
        e.Graphics.DrawString("Customer Report", New Font("Arial", 16), Brushes.Black, 50, 20)
        e.Graphics.DrawString(lblTotalDeposits.Text, New Font("Arial", 10), Brushes.Black, 50, dgvCustomers.Height + 60)
        e.Graphics.DrawString(lblTotalWithdrawals.Text, New Font("Arial", 10), Brushes.Black, 50, dgvCustomers.Height + 80)
    End Sub

End Class
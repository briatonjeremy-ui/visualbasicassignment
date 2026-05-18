Imports System.IO

Public Class DepositForm

    Private Sub btnDeposit_Click(sender As Object, e As EventArgs) Handles btnDeposit.Click
        If txtAccountNumber.Text = "" Then
            MessageBox.Show("Please enter Account Number")
            Return
        End If

        Dim amount As Decimal
        If Not Decimal.TryParse(txtAmount.Text, amount) Or amount <= 0 Then
            MessageBox.Show("Please enter a valid positive amount")
            Return
        End If

        Dim customers = GetAllCustomers()
        Dim found As Boolean = False

        For i As Integer = 0 To customers.Count - 1
            Dim parts = customers(i).Split("|"c)
            If parts.Length >= 8 AndAlso parts(1) = txtAccountNumber.Text Then
                Dim oldBalance As Decimal = Decimal.Parse(parts(6))
                parts(6) = (oldBalance + amount).ToString()
                customers(i) = String.Join("|", parts)
                found = True
                Exit For
            End If
        Next

        If Not found Then
            MessageBox.Show("Account Number not found")
            Return
        End If

        SaveAllCustomers(customers)
        LogTransaction(txtAccountNumber.Text, "Deposit", amount)
        MessageBox.Show("Deposit successful!")
        txtAccountNumber.Clear()
        txtAmount.Clear()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

End Class
Imports System.IO

Public Class WithdrawForm

    Private Sub btnWithdraw_Click(sender As Object, e As EventArgs) Handles btnWithdraw.Click
        ' Validate inputs
        If txtAccountNumber.Text = "" Then
            MessageBox.Show("Please enter Account Number")
            Return
        End If

        Dim amount As Decimal
        If Not Decimal.TryParse(txtAmount.Text, amount) Or amount <= 0 Then
            MessageBox.Show("Please enter a valid positive amount")
            Return
        End If

        ' Read all customers
        Dim customers = GetAllCustomers()
        Dim foundIndex As Integer = -1
        Dim currentBalance As Decimal = 0
        Dim parts() As String = Nothing

        For i As Integer = 0 To customers.Count - 1
            parts = customers(i).Split("|"c)
            If parts.Length >= 8 AndAlso parts(1) = txtAccountNumber.Text Then
                foundIndex = i
                currentBalance = Decimal.Parse(parts(6))
                Exit For
            End If
        Next

        If foundIndex = -1 Then
            MessageBox.Show("Account Number not found")
            Return
        End If

        ' Check sufficient balance
        If currentBalance < amount Then
            MessageBox.Show("Insufficient balance. Available balance: " & currentBalance.ToString("C"))
            Return
        End If

        ' Update balance
        Dim newBalance As Decimal = currentBalance - amount
        parts(6) = newBalance.ToString()
        customers(foundIndex) = String.Join("|", parts)

        ' Save customers back to file
        SaveAllCustomers(customers)

        ' Log transaction (uses FileHelper)
        LogTransaction(txtAccountNumber.Text, "Withdraw", amount)

        MessageBox.Show("Withdrawal successful! New balance: " & newBalance.ToString("C"))
        txtAccountNumber.Clear()
        txtAmount.Clear()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

End Class
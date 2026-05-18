Imports System.IO

Public Class LoginForm

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Check if the "Login as Customer" checkbox is selected
        If chkCustomerMode.Checked Then
            ' --- CUSTOMER LOGIN ---
            Dim accountNo As String = txtUsername.Text
            Dim pin As String = txtPin.Text

            ' Validate customer credentials against customers.txt
            Dim isValid As Boolean = False
            Dim customerName As String = ""
            Dim customerBalance As Decimal = 0

            Dim customers = GetAllCustomers()
            For Each line As String In customers
                Dim parts = line.Split("|"c)
                If parts.Length >= 8 AndAlso parts(1) = accountNo AndAlso parts(7) = pin Then
                    isValid = True
                    customerName = parts(0)
                    customerBalance = Decimal.Parse(parts(6))
                    Exit For
                End If
            Next

            If isValid Then
                MessageBox.Show("Welcome " & customerName & "!", "Customer Login", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ' Open Customer Dashboard
                Dim custDash As New CustomerDashboard(accountNo, customerName, customerBalance)
                custDash.Show()
                Me.Hide()
            Else
                MessageBox.Show("Invalid Account Number or PIN.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            ' --- ADMIN LOGIN ---
            If txtUsername.Text = "admin" AndAlso txtPin.Text = "1234" Then
                MessageBox.Show("Login successful! Welcome Admin.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Dim dash As New Dashboard()
                dash.Show()
                Me.Hide()
            Else
                MessageBox.Show("Invalid Username or PIN. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

End Class
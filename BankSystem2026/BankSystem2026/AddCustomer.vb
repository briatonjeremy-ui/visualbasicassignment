Imports System.IO

Public Class AddCustomer

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Test message
        MessageBox.Show("Save button clicked")

        ' Validation
        If txtFullName.Text = "" Then
            MessageBox.Show("Please enter Full Name")
            Return
        End If
        If txtAccountNumber.Text = "" Then
            MessageBox.Show("Please enter Account Number")
            Return
        End If
        If txtPIN.Text.Length < 4 Then
            MessageBox.Show("PIN must be at least 4 digits")
            Return
        End If

        ' Check duplicates
        If AccountNumberExists(txtAccountNumber.Text) Then
            MessageBox.Show("Account number already exists")
            Return
        End If
        If PINExists(txtPIN.Text) Then
            MessageBox.Show("PIN already used")
            Return
        End If

        ' Balance
        Dim balance As String = "0"
        If txtBalance.Text.Trim() <> "" Then
            balance = txtBalance.Text
        End If

        ' Create record
        Dim record As String = txtFullName.Text & "|" & txtAccountNumber.Text & "|" & txtPhone.Text & "|" & txtAddress.Text & "|" & txtEmail.Text & "|" & txtIDNumber.Text & "|" & balance & "|" & txtPIN.Text

        ' Save
        Dim customers = GetAllCustomers()
        customers.Add(record)
        SaveAllCustomers(customers)

        MessageBox.Show("Customer saved successfully!")

        ' Clear form
        txtFullName.Clear()
        txtAccountNumber.Clear()
        txtPhone.Clear()
        txtAddress.Clear()
        txtEmail.Clear()
        txtIDNumber.Clear()
        txtBalance.Clear()
        txtPIN.Clear()
        txtFullName.Focus()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class
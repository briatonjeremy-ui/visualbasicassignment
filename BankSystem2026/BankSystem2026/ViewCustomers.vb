Imports System.IO

Public Class ViewCustomers

    Private Sub ViewCustomers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCustomerList()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadCustomerList()
        MessageBox.Show("Customer list refreshed successfully!", "Refresh Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub LoadCustomerList()
        lstCustomers.Items.Clear()
        Dim customers = GetAllCustomers()
        For Each line As String In customers
            Dim parts = line.Split("|"c)
            If parts.Length >= 8 Then
                Dim display As String = "Account: " & parts(1) & " | Name: " & parts(0) & " | Balance: " & parts(6) & " | PIN: " & parts(7)
                lstCustomers.Items.Add(display)
            End If
        Next
        If lstCustomers.Items.Count = 0 Then
            lstCustomers.Items.Add("No customers found.")
        End If
    End Sub

End Class
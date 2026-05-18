Imports System.IO
Imports System.Collections.Generic

Module FileHelper
    ' Path to the customers file
    Public customerFilePath As String = Application.StartupPath & "\Data\customers.txt"

    ' Path to transaction log file
    Public transactionFilePath As String = Application.StartupPath & "\Data\transactions.txt"

    ' Function to get all customers as a list of strings (each string is one line)
    Public Function GetAllCustomers() As List(Of String)
        Dim customers As New List(Of String)
        ' Ensure directory exists
        Dim dir = Path.GetDirectoryName(customerFilePath)
        If Not Directory.Exists(dir) Then
            Directory.CreateDirectory(dir)
        End If
        If File.Exists(customerFilePath) Then
            customers = File.ReadAllLines(customerFilePath).ToList()
        End If
        Return customers
    End Function

    ' Function to save all customers back to file
    Public Sub SaveAllCustomers(customers As List(Of String))
        Dim dir = Path.GetDirectoryName(customerFilePath)
        If Not Directory.Exists(dir) Then
            Directory.CreateDirectory(dir)
        End If
        File.WriteAllLines(customerFilePath, customers)
    End Sub

    ' Function to check if Account Number already exists
    Public Function AccountNumberExists(accNo As String) As Boolean
        Dim customers = GetAllCustomers()
        For Each line As String In customers
            Dim parts = line.Split("|"c)
            If parts.Length >= 2 Then
                If parts(1) = accNo Then
                    Return True
                End If
            End If
        Next
        Return False
    End Function

    ' Function to check if PIN already exists
    Public Function PINExists(pin As String) As Boolean
        Dim customers = GetAllCustomers()
        For Each line As String In customers
            Dim parts = line.Split("|"c)
            If parts.Length >= 8 Then
                If parts(7) = pin Then
                    Return True
                End If
            End If
        Next
        Return False
    End Function

    ' ========== NEW TRANSACTION FUNCTIONS ==========

    ' Log a transaction
    Public Sub LogTransaction(accountNumber As String, transType As String, amount As Decimal)
        ' Ensure directory exists
        Dim dir = Path.GetDirectoryName(transactionFilePath)
        If Not Directory.Exists(dir) Then
            Directory.CreateDirectory(dir)
        End If

        ' Create log entry: AccountNumber|Type|Amount|Date
        Dim logEntry As String = accountNumber & "|" & transType & "|" & amount.ToString() & "|" & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")

        ' Append to file
        Using writer As New StreamWriter(transactionFilePath, True)
            writer.WriteLine(logEntry)
        End Using
    End Sub

    ' Get total deposits from transaction log
    Public Function GetTotalDeposits() As Decimal
        Dim total As Decimal = 0
        If Not File.Exists(transactionFilePath) Then Return total

        Dim lines = File.ReadAllLines(transactionFilePath)
        For Each line In lines
            Dim parts = line.Split("|"c)
            If parts.Length >= 3 AndAlso parts(1) = "Deposit" Then
                total += Decimal.Parse(parts(2))
            End If
        Next
        Return total
    End Function

    ' Get total withdrawals from transaction log
    Public Function GetTotalWithdrawals() As Decimal
        Dim total As Decimal = 0
        If Not File.Exists(transactionFilePath) Then Return total

        Dim lines = File.ReadAllLines(transactionFilePath)
        For Each line In lines
            Dim parts = line.Split("|"c)
            If parts.Length >= 3 AndAlso parts(1) = "Withdraw" Then
                total += Decimal.Parse(parts(2))
            End If
        Next
        Return total
    End Function
End Module
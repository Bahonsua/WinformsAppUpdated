Imports Npgsql

Public Class Form8

    Public Function GetCurrentBalance(accountNumber As String) As Decimal
        Dim balance As Decimal = 0.0D
        Dim query As String = "SELECT balance FROM deposit WHERE account_number = @account_number ORDER BY id_no DESC LIMIT 1"

        Try
            Module1.OpenConnection()
            Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@account_number", accountNumber)
                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    balance = Convert.ToDecimal(result)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error getting balance: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try

        Return balance
    End Function

    Public Sub UpdateBalance(accountNumber As String, newBalance As Decimal)
        Dim query As String = "UPDATE deposit SET balance = @balance WHERE account_number = @account_number"

        Try
            Module1.OpenConnection()
            Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@balance", newBalance)
                cmd.Parameters.AddWithValue("@account_number", accountNumber)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating balance: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Private Sub LoadPendingDeposits()
        Try
            Module1.OpenConnection()
            Dim query As String = "SELECT id_no, account_name, account_number, amount, transaction_date, status, approved_by FROM deposit WHERE status = 'PENDING'"
            Dim adapter As New NpgsqlDataAdapter(query, Module1.GetConnection())
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView1.DataSource = table
        Catch ex As Exception
            MessageBox.Show("Error loading deposits: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Private Sub RejectDeposit(id_no As Integer)
        Try
            Module1.OpenConnection()

            Dim updateQuery As String = "UPDATE deposit SET status = 'REJECTED', approved_date = @date WHERE id_no = @id"
            Using cmd As New NpgsqlCommand(updateQuery, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@id", id_no)
                cmd.Parameters.AddWithValue("@date", DateTime.Now)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Deposit has been rejected.")
            LoadPendingDeposits() ' Refresh the grid view

        Catch ex As Exception
            MessageBox.Show("Rejection error: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Private Sub ApproveDeposit(id_no As Integer)
        Try
            Module1.OpenConnection()

            ' Get deposit record
            Dim selectQuery As String = "SELECT account_number, amount, status FROM deposit WHERE id_no = @id"
            Dim account_number As String = ""
            Dim amount As Decimal = 0
            Dim status As String = ""


            Using selectCmd As New NpgsqlCommand(selectQuery, Module1.GetConnection())
                selectCmd.Parameters.AddWithValue("@id", id_no)
                Using reader = selectCmd.ExecuteReader()
                    If reader.Read() Then
                        account_number = reader("account_number").ToString()
                        amount = Convert.ToDecimal(reader("amount"))
                        status = reader("status").ToString()

                    End If
                End Using
            End Using



            ' Update deposit status
            Dim updateQuery As String = "UPDATE deposit SET status = 'APPROVED', approved_date = @date WHERE id_no = @id"
            Using updateCmd As New NpgsqlCommand(updateQuery, Module1.GetConnection())
                updateCmd.Parameters.AddWithValue("@id", id_no)
                updateCmd.Parameters.AddWithValue("@date", DateTime.Now)
                updateCmd.ExecuteNonQuery()
            End Using

            ' Insert into transactions
            Dim hashcode = Module1.HashSHA256(amount.ToString())
            Dim transQuery As String = "INSERT INTO transactions (transaction_type, account_number_sender, account_number_receiver, amount, hashcode, transaction_date) " &
                                       "VALUES ('DEPOSIT', NULL, @receiver, @amount, @hashcode, @transaction_date)"

            Using transCmd As New NpgsqlCommand(transQuery, Module1.GetConnection())
                transCmd.Parameters.AddWithValue("@receiver", account_number)
                transCmd.Parameters.AddWithValue("@amount", amount)
                transCmd.Parameters.AddWithValue("@hashcode", hashcode)
                transCmd.Parameters.AddWithValue("@transaction_date", DateTime.Now)
                transCmd.ExecuteNonQuery()
            End Using

            ' Update balance
            Dim currentBalance = GetCurrentBalance(account_number)
            Dim newBalance = currentBalance + amount
            UpdateBalance(account_number, newBalance)

            MessageBox.Show("Deposit approved.")

        Catch ex As Exception
            MessageBox.Show("Approval error: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            Module1.OpenConnection()


            Dim query As String = "SELECT id_no, account_name, account_number, amount, transaction_date, deposit_type, status FROM deposit WHERE status = 'PENDING'"

            Dim adapter As New NpgsqlDataAdapter(query, Module1.GetConnection())
            Dim table As New DataTable()
            adapter.Fill(table)

            'Bind the full table with all selected columns to the DataGridView
            DataGridView1.DataSource = table

        Catch ex As Exception
            MessageBox.Show("Failed to load pending deposits: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try

        Try
            Module1.OpenConnection()


            Dim query As String = "SELECT id_no, account_name, account_number, amount, transaction_date, status FROM withdrawal WHERE status = 'PENDING'"

            Dim adapter As New NpgsqlDataAdapter(query, Module1.GetConnection())
            Dim table As New DataTable()
            adapter.Fill(table)

            'Bind the full table with all selected columns to the DataGridView
            DataGridView2.DataSource = table

        Catch ex As Exception
            MessageBox.Show("Failed to load pending withdrawals: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try

        Try
            Module1.OpenConnection()


            Dim query As String = "SELECT id_no, account_name_sender, account_number_receiver, amount_receive, transaction_date, status FROM transfer WHERE status = 'PENDING'"

            Dim adapter As New NpgsqlDataAdapter(query, Module1.GetConnection())
            Dim table As New DataTable()
            adapter.Fill(table)

            'Bind the full table with all selected columns to the DataGridView
            DataGridView3.DataSource = table

        Catch ex As Exception
            MessageBox.Show("Failed to load pending transfers: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Public Function GetCurrentWithdrawalBalance(accountNumber As String) As Decimal
        Dim balance As Decimal = 0.0D
        Dim query As String = "SELECT balance FROM withdrawal WHERE account_number = @account_number ORDER BY id_no DESC LIMIT 1"

        Try
            Module1.OpenConnection()
            Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@account_number", accountNumber)
                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    balance = Convert.ToDecimal(result)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error getting balance: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try

        Return balance
    End Function

    Public Sub UpdateWithdrawalBalance(accountNumber As String, newBalance As Decimal)
        Dim query As String = "UPDATE withdrawal SET balance = @balance WHERE account_number = @account_number"

        Try
            Module1.OpenConnection()
            Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@balance", newBalance)
                cmd.Parameters.AddWithValue("@account_number", accountNumber)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating balance: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Private Sub LoadPendingWithdrawal()
        Try
            Module1.OpenConnection()
            Dim query As String = "SELECT id_no, account_name, account_number, amount, transaction_date, status, approved_date FROM withdrawal WHERE status = 'PENDING'"
            Dim adapter As New NpgsqlDataAdapter(query, Module1.GetConnection())
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView2.DataSource = table
        Catch ex As Exception
            MessageBox.Show("Error loading withdrawals: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Private Sub RejectWithdrawal(id_no As Integer)
        Try
            Module1.OpenConnection()

            Dim updateQuery As String = "UPDATE withdrawal SET status = 'REJECTED', approved_date = @date WHERE id_no = @id"
            Using cmd As New NpgsqlCommand(updateQuery, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@id", id_no)
                cmd.Parameters.AddWithValue("@date", DateTime.Now)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Withdrawal has been rejected.")
            LoadPendingDeposits() ' Refresh the grid view

        Catch ex As Exception
            MessageBox.Show("Rejection error: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Private Sub ApproveWithdrawal(id_no As Integer)
        Try
            Module1.OpenConnection()

            ' Step 1: Get withdrawal details
            Dim selectQuery As String = "SELECT account_number, amount, status FROM withdrawal WHERE id_no = @id"
            Dim account_number As String = ""
            Dim amount As Decimal = 0
            Dim status As String = ""

            Using selectCmd As New NpgsqlCommand(selectQuery, Module1.GetConnection())
                selectCmd.Parameters.AddWithValue("@id", id_no)
                Using reader = selectCmd.ExecuteReader()
                    If reader.Read() Then
                        account_number = reader("account_number").ToString()
                        amount = Convert.ToDecimal(reader("amount"))
                        status = reader("status").ToString()

                        If status = "APPROVED" Then
                            MessageBox.Show("This withdrawal is already approved.")
                            Exit Sub
                        End If
                    Else
                        MessageBox.Show("Withdrawal record not found.")
                        Exit Sub
                    End If
                End Using
            End Using

            ' Step 2: Get current balance from deposit table
            Dim currentBalance As Decimal = 0
            Dim balanceQuery As String = "SELECT balance FROM deposit WHERE account_number = @account_number"
            Using balanceCmd As New NpgsqlCommand(balanceQuery, Module1.GetConnection())
                balanceCmd.Parameters.AddWithValue("@account_number", account_number)
                Dim result = balanceCmd.ExecuteScalar()
                If result IsNot Nothing Then
                    currentBalance = Convert.ToDecimal(result)
                Else
                    MessageBox.Show("Account not found in deposit table.")
                    Exit Sub
                End If
            End Using

            ' Step 3: Check for sufficient balance
            If currentBalance < amount Then
                MessageBox.Show("Insufficient balance.")
                Exit Sub
            End If

            ' Step 4: Deduct and update deposit balance
            Dim newBalance = currentBalance - amount
            Dim updateDepositQuery As String = "UPDATE deposit SET balance = @balance WHERE account_number = @account_number"
            Using updateDepositCmd As New NpgsqlCommand(updateDepositQuery, Module1.GetConnection())
                updateDepositCmd.Parameters.AddWithValue("@balance", newBalance)
                updateDepositCmd.Parameters.AddWithValue("@account_number", account_number)
                updateDepositCmd.ExecuteNonQuery()
            End Using

            ' Step 5: Update withdrawal record to APPROVED and set new balance
            Dim updateWithdrawalQuery As String = "UPDATE withdrawal SET status = 'APPROVED', approved_date = @date, balance = @balance WHERE id_no = @id"
            Using updateCmd As New NpgsqlCommand(updateWithdrawalQuery, Module1.GetConnection())
                updateCmd.Parameters.AddWithValue("@id", id_no)
                updateCmd.Parameters.AddWithValue("@date", DateTime.Now)
                updateCmd.Parameters.AddWithValue("@balance", newBalance)
                updateCmd.ExecuteNonQuery()
            End Using

            ' Step 6: Insert into transactions table
            Dim hashcode = Module1.HashSHA256(amount.ToString())
            Dim transQuery As String = "INSERT INTO transactions (transaction_type, account_number_sender, account_number_receiver, amount, hashcode, transaction_date) " &
                                   "VALUES ('WITHDRAWAL', @sender, NULL, @amount, @hashcode, @transaction_date)"
            Using transCmd As New NpgsqlCommand(transQuery, Module1.GetConnection())
                transCmd.Parameters.AddWithValue("@sender", account_number)
                transCmd.Parameters.AddWithValue("@amount", amount)
                transCmd.Parameters.AddWithValue("@hashcode", hashcode)
                transCmd.Parameters.AddWithValue("@transaction_date", DateTime.Now)
                transCmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Withdrawal approved.")

        Catch ex As Exception
            MessageBox.Show("Approval error: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Public Function GetCurrentDepositBalance(accountNumber As String) As Decimal
        Dim query As String = "SELECT balance FROM deposit WHERE account_number = @acc ORDER BY id_no DESC LIMIT 1"
        Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
            cmd.Parameters.AddWithValue("@acc", accountNumber)
            Dim result = cmd.ExecuteScalar()
            If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                Return Convert.ToDecimal(result)
            End If
        End Using
        Return 0
    End Function

    Public Sub UpdateDepositBalance(accountNumber As String, newBalance As Decimal)
        Dim query As String = "UPDATE deposit SET balance = @balance WHERE account_number = @acc"
        Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
            cmd.Parameters.AddWithValue("@balance", newBalance)
            cmd.Parameters.AddWithValue("@acc", accountNumber)
            cmd.ExecuteNonQuery()
        End Using
    End Sub
    Private Sub ApproveTransfer(id_no As Integer)
        Try
            Module1.OpenConnection()

            'Get transfer record
            Dim senderNumber As String = ""
            Dim receiverNumber As String = ""
            Dim amount As Decimal = 0
            Dim status As String = ""

            Dim selectQuery As String = "SELECT account_number_sender, account_number_receiver, amount_sent, status " &
                                    "FROM transfer WHERE id_no = @id"
            Using selectCmd As New NpgsqlCommand(selectQuery, Module1.GetConnection())
                selectCmd.Parameters.AddWithValue("@id", id_no)
                Using reader = selectCmd.ExecuteReader()
                    If reader.Read() Then
                        senderNumber = reader("account_number_sender").ToString()
                        receiverNumber = reader("account_number_receiver").ToString()
                        amount = Convert.ToDecimal(reader("amount_sent"))
                        status = reader("status").ToString()
                    Else
                        MessageBox.Show("Transfer record not found.")
                        Return
                    End If
                End Using
            End Using

            If status <> "PENDING" Then
                MessageBox.Show("Transfer already approved or invalid status.")
                Return
            End If

            'Check sender balance
            Dim senderBalance As Decimal = GetCurrentDepositBalance(senderNumber)
            If senderBalance < amount Then
                MessageBox.Show("Insufficient balance in sender's account.")
                Return
            End If

            'Deduct from sender's deposit balance
            UpdateDepositBalance(senderNumber, senderBalance - amount)

            'Add to recipient's deposit balance
            Dim receiverBalance As Decimal = GetCurrentDepositBalance(receiverNumber)
            UpdateDepositBalance(receiverNumber, receiverBalance + amount)

            'Update transfer table status to APPROVED
            Dim updateTransferQuery As String = "UPDATE transfer SET status = 'APPROVED', balance = @balance, approved_date = @approvedDate WHERE id_no = @id"
            Using updateCmd As New NpgsqlCommand(updateTransferQuery, Module1.GetConnection())
                updateCmd.Parameters.AddWithValue("@balance", amount)
                updateCmd.Parameters.AddWithValue("@approvedDate", DateTime.Now)
                updateCmd.Parameters.AddWithValue("@id", id_no)
                updateCmd.ExecuteNonQuery()
            End Using

            'Insert into transactions
            Dim hashcode = Module1.HashSHA256(amount.ToString())
            Dim transQuery As String = "INSERT INTO transactions (transaction_type, account_number_sender, account_number_receiver, amount, hashcode, transaction_date) " &
                                   "VALUES ('TRANSFER', @sender, @receiver, @amount, @hashcode, @date)"
            Using transCmd As New NpgsqlCommand(transQuery, Module1.GetConnection())
                transCmd.Parameters.AddWithValue("@sender", senderNumber)
                transCmd.Parameters.AddWithValue("@receiver", receiverNumber)
                transCmd.Parameters.AddWithValue("@amount", amount)
                transCmd.Parameters.AddWithValue("@hashcode", hashcode)
                transCmd.Parameters.AddWithValue("@date", DateTime.Now)
                transCmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Transfer approved and balances updated.")

        Catch ex As Exception
            MessageBox.Show("Approval error: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Private Sub RejectTransfer(id_no As Integer)
        Try
            Module1.OpenConnection()

            Dim updateQuery As String = "UPDATE transfer SET status = 'REJECTED', approved_date = @date WHERE id_no = @id"
            Using cmd As New NpgsqlCommand(updateQuery, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@id", id_no)
                cmd.Parameters.AddWithValue("@date", DateTime.Now)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Transfer has been rejected.")
            LoadPendingDeposits()

        Catch ex As Exception
            MessageBox.Show("Rejection error: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim somethingApproved As Boolean = False

        ' Approve Deposit
        If DataGridView1.SelectedRows.Count > 0 Then
            Dim id_no = Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("id_no").Value)
            ApproveDeposit(id_no)
            somethingApproved = True
        End If

        ' Approve Withdrawal
        If DataGridView2.SelectedRows.Count > 0 Then
            Dim id_no = Convert.ToInt32(DataGridView2.SelectedRows(0).Cells("id_no").Value)
            ApproveWithdrawal(id_no)
            somethingApproved = True
        End If

        ' Approve Transfer
        If DataGridView3.SelectedRows.Count > 0 Then
            Dim id_no = Convert.ToInt32(DataGridView3.SelectedRows(0).Cells("id_no").Value)
            ApproveTransfer(id_no)
            somethingApproved = True
        End If


        If Not somethingApproved Then
            MessageBox.Show("Please select a transaction to approve from one of the grids.")
        End If
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ' Reject Deposit
        If DataGridView1.Focused AndAlso DataGridView1.SelectedRows.Count > 0 Then
            Dim id_no As Integer = Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("id_no").Value)
            RejectDeposit(id_no)
            Return
        End If

        ' Reject Withdrawal
        If DataGridView2.Focused AndAlso DataGridView2.SelectedRows.Count > 0 Then
            Dim id_no As Integer = Convert.ToInt32(DataGridView2.SelectedRows(0).Cells("id_no").Value)
            RejectWithdrawal(id_no)
            Return
        End If

        ' Reject Transfer
        If DataGridView3.Focused AndAlso DataGridView3.SelectedRows.Count > 0 Then
            Dim id_no As Integer = Convert.ToInt32(DataGridView3.SelectedRows(0).Cells("id_no").Value)
            RejectTransfer(id_no)
            Return
        End If


        MessageBox.Show("Please select a transaction to reject from one of the grids.")
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim form6 As New Form6()
        form6.Show()
        form6.WindowState = FormWindowState.Maximized
        Me.Hide()
    End Sub

End Class
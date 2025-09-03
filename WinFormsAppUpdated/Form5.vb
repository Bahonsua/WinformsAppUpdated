Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Npgsql

Public Class Form5

    Public Sub SetEmail(email As String)
        TextBox2.Text = email
    End Sub

    Public Sub SetEmployeeId(formattedEmployeeId As Integer)
        TextBox3.Text = formattedEmployeeId.ToString()
    End Sub

    Private Function GetCurrentBalance(accountNumber As String) As Decimal
        Dim query As String = "SELECT balance FROM deposit WHERE account_number = @account_number"
        Try
            Module1.OpenConnection()

            Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@account_number", accountNumber)
                Dim result = cmd.ExecuteScalar()
                If result IsNot DBNull.Value Then
                    Return Convert.ToDecimal(result)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching current balance: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Module1.CloseConnection()
        End Try
        Return 0D
    End Function

    Private Sub UpdateBalance(accountNumber As String, newBalance As Decimal)
        Try
            Module1.OpenConnection()
            Dim conn = Module1.GetConnection()

            Dim updatedDepositQuery As String = "UPDATE deposit SET balance = @new_balance WHERE account_number = @account_number"
            Dim updateWithdrawalQuery As String = "UPDATE withdrawal SET balance = @new_balance WHERE account_number = @account_number"

            Using cmd As New NpgsqlCommand(updatedDepositQuery, conn)
                cmd.Parameters.AddWithValue("@account_number", accountNumber)
                cmd.Parameters.AddWithValue("@new_balance", newBalance)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New NpgsqlCommand(updateWithdrawalQuery, conn)
                cmd.Parameters.AddWithValue("@account_number", accountNumber)
                cmd.Parameters.AddWithValue("@new_balance", newBalance)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating balance: " & ex.Message)
            Throw
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Private Function updateDepositQuery() As String
        Throw New NotImplementedException()
    End Function

    Private Sub depositTransaction()
        Dim query As String = "SELECT MAX(id_no) FROM deposit"
        Try
            Module1.OpenConnection()

            Dim cmd As New NpgsqlCommand(query, Module1.GetConnection())
            Dim lastId As Object = cmd.ExecuteScalar()

            If lastId IsNot DBNull.Value Then
                Label1.Text = " " & lastId.ToString()
            End If
        Catch ex As Exception
            MessageBox.Show("Error fetching user ID: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim enteredAmount = InputBox("Enter the deposit amount:", "Deposit Amount").Trim

        If String.IsNullOrEmpty(enteredAmount) OrElse Not IsNumeric(enteredAmount) Then
            MessageBox.Show("Please enter a valid amount.")
            Return
        End If

        Dim amount = Convert.ToDecimal(enteredAmount)
        Dim account_name = TextBox2.Text.Trim
        Dim account_number = TextBox3.Text.Trim
        Dim hashedAmount = HashSHA256(enteredAmount)

        Try
            OpenConnection()

            ' Step 1: Save deposit as PENDING
            Dim query = "INSERT INTO deposit (account_name, account_number, hashcode, amount, transaction_date, status) " &
                              "VALUES (@account_name, @account_number, @hashcode, @amount, @transaction_date, 'PENDING')"

            Using cmd As New NpgsqlCommand(query, GetConnection)
                cmd.Parameters.AddWithValue("@account_name", account_name)
                cmd.Parameters.AddWithValue("@account_number", account_number)
                cmd.Parameters.AddWithValue("@hashcode", hashedAmount)
                cmd.Parameters.AddWithValue("@amount", enteredAmount)
                cmd.Parameters.AddWithValue("@transaction_date", Date.Now)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Deposit request submitted. Awaiting admin approval.")
            depositTransaction() ' optional

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Function GetCurrentWithdrawBalance(accountNumber As String) As Decimal
        Dim query As String = "SELECT balance FROM withdrawal WHERE account_number = @account_number"
        Try
            Module1.OpenConnection()

            Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@account_number", accountNumber)
                Dim result = cmd.ExecuteScalar()
                If result IsNot DBNull.Value Then
                    Return Convert.ToDecimal(result)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching current balance: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Module1.CloseConnection()
        End Try
        Return 0D
    End Function

    Private Function updateWithdrawalQuery() As String
        Throw New NotImplementedException()
    End Function

    Private Sub withdrawalTransaction()
        Dim query As String = "SELECT MAX(id_no) FROM withdrawal"
        Try
            Module1.OpenConnection()

            Dim cmd As New NpgsqlCommand(query, Module1.GetConnection())
            Dim lastId As Object = cmd.ExecuteScalar()

            If lastId IsNot DBNull.Value Then
                Label1.Text = " " & lastId.ToString()
            End If
        Catch ex As Exception
            MessageBox.Show("Error fetching user ID: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub



    Private Function GetAccountNumberByEmail(email As String) As String
        Dim query As String = "SELECT id_no FROM employee WHERE email = @Email"
        Try
            Module1.OpenConnection()

            Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@Email", email)
                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                    Return result.ToString()
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching account number: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try

        Return ""
    End Function


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim enteredAmount = InputBox("Enter the withdrawal amount:", "Withdrawal Amount").Trim

        If String.IsNullOrEmpty(enteredAmount) OrElse Not IsNumeric(enteredAmount) Then
            MessageBox.Show("Please enter a valid amount.")
            Return
        End If

        Dim amount = Convert.ToDecimal(enteredAmount)
        Dim account_name = TextBox2.Text.Trim
        Dim account_number = TextBox3.Text.Trim
        Dim hashedAmount = HashSHA256(enteredAmount)

        Try
            OpenConnection()

            ' Step 1: Save withdrawal as PENDING
            Dim query = "INSERT INTO withdrawal (account_name, account_number, hashcode, amount, transaction_date, status) " &
                              "VALUES (@account_name, @account_number, @hashcode, @amount, @transaction_date, 'PENDING')"

            Using cmd As New NpgsqlCommand(query, GetConnection)
                cmd.Parameters.AddWithValue("@account_name", account_name)
                cmd.Parameters.AddWithValue("@account_number", account_number)
                cmd.Parameters.AddWithValue("@hashcode", hashedAmount)
                cmd.Parameters.AddWithValue("@amount", enteredAmount)
                cmd.Parameters.AddWithValue("@transaction_date", Date.Now)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Withdrawal request submitted. Awaiting admin approval.")
            depositTransaction() ' optional

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim recipientEmail As String = InputBox("Enter the recipient's email:", "Recipient Email").Trim()
        If String.IsNullOrEmpty(recipientEmail) Then
            MessageBox.Show("Please enter a valid recipient email.")
            Return
        End If

        ' Prompt for transfer amount
        Dim enteredAmount As String = InputBox("Enter the transfer amount:", "Transfer Amount").Trim()
        If String.IsNullOrEmpty(enteredAmount) OrElse Not IsNumeric(enteredAmount) Then
            MessageBox.Show("Please enter a valid amount.")
            Return
        End If

        Dim amount As Decimal = Convert.ToDecimal(enteredAmount)
        Dim senderName As String = TextBox2.Text.Trim()
        Dim senderAccountNumber As String = TextBox3.Text.Trim()
        Dim recipientAccountNumber As String = GetAccountNumberByEmail(recipientEmail)

        If String.IsNullOrEmpty(recipientAccountNumber) Then
            MessageBox.Show("Recipient not found.")
            Return
        End If

        If senderAccountNumber = recipientAccountNumber Then
            MessageBox.Show("You cannot transfer to your own account.")
            Return
        End If

        Dim hashcode As String = HashSHA256(enteredAmount)

        Try
            OpenConnection()

            ' Insert the transfer request as PENDING
            Dim query As String = "INSERT INTO transfer (account_name_sender, account_number_sender, account_number_receiver, amount_sent, amount_receive, transaction_date, balance, status, hashcode) " &
                                  "VALUES (@account_name_sender, @sender, @receiver, @amount_sent, @amount_receive, @transaction_date, 0, 'PENDING', @hashcode)"

            Using cmd As New NpgsqlCommand(query, GetConnection())
                cmd.Parameters.AddWithValue("@account_name_sender", senderName)
                cmd.Parameters.AddWithValue("@sender", senderAccountNumber)
                cmd.Parameters.AddWithValue("@receiver", recipientAccountNumber)
                cmd.Parameters.AddWithValue("@amount_sent", amount)
                cmd.Parameters.AddWithValue("@amount_receive", amount) ' Same for now
                cmd.Parameters.AddWithValue("@transaction_date", DateTime.Now)
                cmd.Parameters.AddWithValue("@hashcode", hashcode)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Transfer request submitted. Awaiting admin approval.")

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        Dim accountNumber As String = TextBox3.Text.Trim()

        If String.IsNullOrEmpty(accountNumber) Then
            MessageBox.Show("Account number is missing. Please make sure you're logged in.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim balance As Decimal = GetCurrentBalance(accountNumber)
        TextBox4.Text = balance.ToString("F2")
        MessageBox.Show("Current balance: " & balance.ToString("C2"), "Account Inquiry", MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim form3 As New Form3()
        form3.Show()
        form3.WindowState = FormWindowState.Maximized
        Me.Hide()
    End Sub

End Class



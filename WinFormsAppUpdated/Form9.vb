Imports Npgsql

Public Class Form9
    Public Sub SetEmail(email As String)
        Label7.Text = email
    End Sub

    Public Sub SetEmployeeId(formattedEmployeeId As Integer)
        Label8.Text = formattedEmployeeId.ToString()
    End Sub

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

        If String.IsNullOrEmpty(account_name) Then
            MessageBox.Show("Please enter a email.")
            Return
        End If

        Try
            OpenConnection()

            ' Step 1: Save deposit as PENDING
            Dim query = "INSERT INTO deposit (account_name, account_number, hashcode, amount, transaction_date, status, deposit_type) " &
                              "VALUES (@account_name, @account_number, @hashcode, @amount, @transaction_date, 'PENDING', 'Teller')"

            Using cmd As New NpgsqlCommand(query, GetConnection)
                cmd.Parameters.AddWithValue("@account_name", account_name)
                cmd.Parameters.AddWithValue("@account_number", account_number)
                cmd.Parameters.AddWithValue("@hashcode", hashedAmount)
                cmd.Parameters.AddWithValue("@amount", enteredAmount)
                cmd.Parameters.AddWithValue("@transaction_date", Date.Now)
                cmd.ExecuteNonQuery()
            End Using
            depositTransaction()
            MessageBox.Show("Deposit request submitted. Awaiting admin approval.")


        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim form4 As New Form4
        form4.WindowState = FormWindowState.Maximized
        form4.Show()
    End Sub
End Class
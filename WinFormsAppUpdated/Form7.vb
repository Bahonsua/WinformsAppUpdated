Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Npgsql

Public Class Form7

    Public Sub LoadDepositsToGrid()
        Dim depositQuery As String = "SELECT account_number, account_name, hashcode AS Validation_Code, amount AS deposit_amount FROM deposit"
        Dim transactionQuery As String = "SELECT id_no, account_number_receiver, hashcode, amount, transaction_date, transaction_type FROM transactions WHERE transaction_type = 'DEPOSIT'"

        Try
            Module1.OpenConnection()
            Dim conn = Module1.GetConnection()

            ' Load deposits
            Dim depositTable As New DataTable()
            Using cmd As New NpgsqlCommand(depositQuery, conn)
                Using adapter As New NpgsqlDataAdapter(cmd)
                    adapter.Fill(depositTable)
                End Using
            End Using

            ' Load transactions
            Dim transactionTable As New DataTable()
            Using transCmd As New NpgsqlCommand(transactionQuery, conn)
                Using transAdapter As New NpgsqlDataAdapter(transCmd)
                    transAdapter.Fill(transactionTable)
                End Using
            End Using

            ' Add extra columns to transactions
            transactionTable.Columns.Add("account_name", GetType(String))
            transactionTable.Columns.Add("Validation_Code", GetType(String))
            transactionTable.Columns.Add("Remarks", GetType(String))

            ' Merge info from deposits
            For Each transRow As DataRow In transactionTable.Rows
                Dim accNumber As String = transRow("account_number_receiver").ToString()
                Dim transHash As String = transRow("hashcode").ToString()
                Dim transAmount As String = transRow("amount").ToString()

                Dim matchingDeposit = depositTable.AsEnumerable().FirstOrDefault(Function(d) _
                d.Field(Of String)("account_number") = accNumber)

                If matchingDeposit IsNot Nothing Then
                    transRow("account_name") = matchingDeposit("account_name").ToString()
                    transRow("Validation_Code") = matchingDeposit("Validation_Code").ToString()

                    ' Remarks logic based on hashcode and amount
                    Dim depositHash As String = matchingDeposit("Validation_Code").ToString()
                    Dim depositAmount As String = matchingDeposit("deposit_amount").ToString()

                    If transHash = depositHash AndAlso transAmount = depositAmount Then
                        transRow("Remarks") = "Original"
                    Else
                        transRow("Remarks") = "Tampered"
                    End If
                Else
                    transRow("account_name") = "N/A"
                    transRow("Validation_Code") = "N/A"
                    transRow("Remarks") = "No Match"
                End If
            Next

            ' Bind to DataGridView
            DataGridView1.DataSource = transactionTable
            DataGridView1.ReadOnly = True
            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None ' Prevent auto-resize
            DataGridView1.Dock = DockStyle.None ' Don't auto-fill the container
            DataGridView1.Columns("amount").DefaultCellStyle.Format = "C2"
            DataGridView1.Visible = True

        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub


    Public Sub LoadWithdrawalToGrid()
        Dim withdrawalQuery As String = "SELECT account_number, account_name, hashcode AS Validation_Code, amount AS deposit_amount FROM withdrawal"
        Dim transactionQuery As String = "SELECT id_no, account_number_sender, hashcode, amount, transaction_date, transaction_type FROM transactions WHERE transaction_type = 'WITHDRAWAL'"

        Try
            Module1.OpenConnection()
            Dim conn = Module1.GetConnection()

            ' Load deposits
            Dim withdrawalTable As New DataTable()
            Using cmd As New NpgsqlCommand(withdrawalQuery, conn)
                Using adapter As New NpgsqlDataAdapter(cmd)
                    adapter.Fill(withdrawalTable)
                End Using
            End Using

            ' Load transactions
            Dim transactionTable As New DataTable()
            Using transCmd As New NpgsqlCommand(transactionQuery, conn)
                Using transAdapter As New NpgsqlDataAdapter(transCmd)
                    transAdapter.Fill(transactionTable)
                End Using
            End Using

            ' Add extra columns to transactions
            transactionTable.Columns.Add("account_name", GetType(String))
            transactionTable.Columns.Add("Validation_Code", GetType(String))
            transactionTable.Columns.Add("Remarks", GetType(String))

            ' Merge info from deposits
            For Each transRow As DataRow In transactionTable.Rows
                Dim accNumber As String = transRow("account_number_sender").ToString()
                Dim transHash As String = transRow("hashcode").ToString()
                Dim transAmount As String = transRow("amount").ToString()

                Dim matchingwithdrawal = withdrawalTable.AsEnumerable().FirstOrDefault(Function(d) _
                d.Field(Of String)("account_number") = accNumber)

                If matchingwithdrawal IsNot Nothing Then
                    transRow("account_name") = matchingwithdrawal("account_name").ToString()
                    transRow("Validation_Code") = matchingwithdrawal("Validation_Code").ToString()

                    ' Remarks logic based on hashcode and amount
                    Dim withdrawalHash As String = matchingwithdrawal("Validation_Code").ToString()
                    Dim withdrawalAmount As String = matchingwithdrawal("deposit_amount").ToString()

                    If transHash = withdrawalHash AndAlso transAmount = withdrawalAmount Then
                        transRow("Remarks") = "Original"
                    Else
                        transRow("Remarks") = "Tampered"
                    End If
                Else
                    transRow("account_name") = "N/A"
                    transRow("Validation_Code") = "N/A"
                    transRow("Remarks") = "No Match"
                End If
            Next

            ' Bind to DataGridView
            DataGridView1.DataSource = transactionTable
            DataGridView1.ReadOnly = True
            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            DataGridView1.Dock = DockStyle.None
            DataGridView1.Columns("amount").DefaultCellStyle.Format = "C2"
            DataGridView1.Visible = True

        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Public Sub LoadTransfersToGrid()
        Dim transferQuery As String = "SELECT  account_number_sender, account_number_receiver, hashcode AS Validation_Code, amount_sent FROM transfer"
        Dim transactionQuery As String = "SELECT id_no, account_number_sender, account_number_receiver, hashcode, amount, transaction_date, transaction_type FROM transactions WHERE transaction_type = 'TRANSFER'"

        Try
            Module1.OpenConnection()
            Dim conn = Module1.GetConnection()

            ' Load transfer table
            Dim transferTable As New DataTable()
            Using cmd As New NpgsqlCommand(transferQuery, conn)
                Using adapter As New NpgsqlDataAdapter(cmd)
                    adapter.Fill(transferTable)
                End Using
            End Using

            Dim transactionTable As New DataTable()
            Using transCmd As New NpgsqlCommand(transactionQuery, conn)
                Using transAdapter As New NpgsqlDataAdapter(transCmd)
                    transAdapter.Fill(transactionTable)
                End Using
            End Using

            ' Add comparison columns
            transactionTable.Columns.Add("Validation_Code", GetType(String))
            transactionTable.Columns.Add("Remarks", GetType(String))

            ' Match logic
            For Each transRow As DataRow In transactionTable.Rows
                Dim sender = transRow("account_number_sender").ToString()
                Dim receiver = transRow("account_number_receiver").ToString()
                Dim transHash = transRow("hashcode").ToString()
                Dim transAmount = transRow("amount").ToString()

                ' Match transfer
                Dim match = transferTable.AsEnumerable().FirstOrDefault(Function(t) _
                t.Field(Of String)("account_number_sender") = sender AndAlso
                t.Field(Of String)("account_number_receiver") = receiver)

                If match IsNot Nothing Then
                    transRow("Validation_Code") = match("Validation_Code").ToString()

                    Dim transferHash = match("Validation_Code").ToString()
                    Dim transferAmount = match("amount_sent").ToString()

                    If transHash = transferHash AndAlso transAmount = transferAmount Then
                        transRow("Remarks") = "Original"
                    Else
                        transRow("Remarks") = "Tampered"
                    End If
                Else
                    transRow("Validation_Code") = "N/A"
                    transRow("Remarks") = "No Match"
                End If
            Next

            ' Display in DataGridView
            With DataGridView1
                .DataSource = transactionTable
                .ReadOnly = True
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
                .Dock = DockStyle.None
                .Columns("amount").DefaultCellStyle.Format = "C2"
                .Visible = True
            End With

        Catch ex As Exception
            MessageBox.Show("Error loading transfer transactions: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadDepositsToGrid()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        LoadWithdrawalToGrid()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        LoadTransfersToGrid()
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim form6 As New Form6()
        form6.WindowState = FormWindowState.Maximized
        form6.Show()
        Me.Hide()
    End Sub

End Class
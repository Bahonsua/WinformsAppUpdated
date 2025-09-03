Imports System.Text
Imports Npgsql
Imports System.Security.Cryptography

Public Class Form3


    Private Function GetEmployeeIdByEmail(email As String) As Integer
        Dim query As String = "SELECT id_no FROM employee WHERE email = @Email"
        Try
            Module1.OpenConnection()

            Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@Email", email)
                Dim result = cmd.ExecuteScalar()

                If result IsNot DBNull.Value Then
                    Return Convert.ToInt32(result)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching employee_id: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Module1.CloseConnection()
        End Try
        Return 0
    End Function


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim enteredEmail As String = TextBox1.Text.Trim()
        Dim enteredPassword As String = TextBox3.Text.Trim()
        Dim enteredUsername As String = TextBox2.Text.Trim()

        If String.IsNullOrEmpty(enteredEmail) Or String.IsNullOrEmpty(enteredPassword) Then
            MessageBox.Show("Please enter both email and password.")
            Return
        End If

        Dim hashedEnteredPassword As String = Module1.HashSHA256(enteredPassword)

        Try
            Module1.OpenConnection()

            Dim query As String = "SELECT password, user_name, user_role, id_no FROM employee WHERE email = @Email"
            Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@Email", enteredEmail)

                Using reader As NpgsqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim dbPassword As String = reader("password").ToString()
                        Dim userName As String = reader("user_name").ToString()
                        Dim userRole As String = reader("user_role").ToString()
                        Dim employeeId As Integer = Convert.ToInt32(reader("id_no"))

                        If dbPassword = hashedEnteredPassword Then
                            MessageBox.Show("Signin successful!")

                            Dim formattedEmployeeId As String = employeeId.ToString("D4")

                            If userRole = "Client" Then
                                Dim form5 As New Form5()
                                form5.SetEmail(enteredEmail)
                                form5.SetEmployeeId(formattedEmployeeId)
                                form5.WindowState = FormWindowState.Maximized
                                form5.Show()
                                Me.Hide()

                            ElseIf userRole = "Teller" Then
                                Dim form9 As New Form9()
                                form9.SetEmail(enteredEmail)
                                form9.SetEmployeeId(formattedEmployeeId)
                                form9.WindowState = FormWindowState.Maximized
                                form9.Show()
                                Me.Hide()

                            ElseIf userRole = "Admin" Then
                                Dim form6 As New Form6()
                                form6.SetEmail(enteredEmail)
                                form6.SetEmployeeId(formattedEmployeeId)
                                form6.WindowState = FormWindowState.Maximized
                                form6.Show()
                                Me.Hide()

                            Else
                                MessageBox.Show("Unrecognized role: " & userRole)
                            End If
                        Else
                            MessageBox.Show("Invalid email or password.")
                        End If
                    Else
                        MessageBox.Show("Account not found.")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Form1.Show()
        Form1.WindowState = FormWindowState.Maximized
        Me.Hide()
    End Sub
End Class

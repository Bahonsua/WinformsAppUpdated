
Imports Npgsql

Public Class Form4



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form2.Show()
        Form2.WindowState = FormWindowState.Maximized
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim enteredUsername As String = TextBox1.Text.Trim()

        If Not String.IsNullOrEmpty(enteredUsername) Then

            Try

                Module1.OpenConnection()


                Dim query As String = "SELECT email, first_name, last_name, address, birth_date FROM employee WHERE user_name = @User_name"


                Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
                    cmd.Parameters.AddWithValue("@User_name", enteredUsername)


                    Using reader As NpgsqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then

                            TextBox2.Text = reader("email").ToString()
                            TextBox3.Text = reader("first_name").ToString()
                            TextBox4.Text = reader("last_name").ToString()
                            TextBox5.Text = reader("address").ToString()
                            TextBox6.Text = Convert.ToDateTime(reader("birth_date")).ToShortDateString()
                        Else
                            MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using

            Catch ex As Exception
                MessageBox.Show("Error fetching data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally

                Module1.CloseConnection()
            End Try
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
    End Sub


End Class
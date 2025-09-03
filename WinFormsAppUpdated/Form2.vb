Imports Microsoft.VisualBasic.ApplicationServices
Imports Npgsql
Imports System.Security.Cryptography
Imports System.Text

Public Class Form2


    Private userIdCounter As Integer = 1

    Public savedEmail As String = ""
    Public savedUsername As String = ""
    Public savedPassword As String = ""
    Public savedPassword1 As String = ""

    Public a As New TextBox()
    Public b As New TextBox()
    Public c As New TextBox()
    Public d As New TextBox()
    Public f As New TextBox()
    Public g As New TextBox()
    Public h As New TextBox()
    Public i As New TextBox()
    Public DateTimePicker As New DateTimePicker()

    Private Sub LoadEmployeesToGrid()
        Try
            Module1.OpenConnection()
            Dim conn = Module1.GetConnection()

            ' Query your employee table
            Dim employeeQuery As String = "SELECT * FROM employee"
            Dim employeeTable As New DataTable()

            Using cmd As New NpgsqlCommand(employeeQuery, conn)
                Using adapter As New NpgsqlDataAdapter(cmd)
                    adapter.Fill(employeeTable)
                End Using
            End Using

            ' Bind the result to DataGridView1
            DataGridView1.DataSource = employeeTable
            DataGridView1.ReadOnly = True
            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Catch ex As Exception
            MessageBox.Show("Error loading employee data: " & ex.Message)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub

    Private Sub DisplayEmployee_id()

        Dim query As String = "SELECT MAX(id_no) FROM employee"

        Try

            Module1.OpenConnection()


            Dim cmd As New NpgsqlCommand(query, Module1.GetConnection())


            Dim lastEmployee_id As Object = cmd.ExecuteScalar()

            If lastEmployee_id IsNot DBNull.Value Then

                Label1.Text = "Counter: " & lastEmployee_id.ToString()

            End If

        Catch ex As Exception

            MessageBox.Show("Error fetching user ID: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally

            Module1.CloseConnection()
        End Try
    End Sub


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadEmployeesToGrid()
        ComboBox1.Items.Add("Client")
        ComboBox1.Items.Add("Admin")
        ComboBox1.Items.Add("Teller")
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList

        DisplayEmployee_id()


    End Sub



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim a As String = TextBox1.Text
        Dim b As String = TextBox2.Text
        Dim c As String = TextBox3.Text
        Dim d As String = TextBox4.Text
        Dim f As String = TextBox5.Text
        Dim g As String = TextBox6.Text
        Dim h As String = TextBox7.Text
        Dim i As String = TextBox8.Text



        Dim emailExists As Boolean = DataGridView1.Rows.Cast(Of DataGridViewRow)().Any(Function(row) row.Cells(1).Value IsNot Nothing AndAlso row.Cells(1).Value.Trim() = a)
        Dim usernameExists As Boolean = DataGridView1.Rows.Cast(Of DataGridViewRow)().Any(Function(row) row.Cells(2).Value IsNot Nothing AndAlso row.Cells(2).Value.Trim() = b)



        If emailExists Then
            MsgBox("Email already Exist!")
            Return
        End If

        If a = "" Or b = "" Or c = "" Then
            MsgBox("Please fill up form!")

        ElseIf f = g Then
            savedEmail = a
            savedPassword = f
            savedUsername = b

            Dim row As String() = {userIdCounter.ToString(), i, ComboBox1.SelectedItem.ToString(), a, h, b, c, d, dtBirthDate.Value.ToShortDateString(), f, g}
            DataGridView1.Rows.Add(row)

            userIdCounter += 1




            MsgBox("Signup Successful.")


        Else
            MsgBox("Password doesn't match. Try again!")
        End If

        Dim enteredEmail As String = a.Trim()
        Dim enteredUsername As String = h.Trim()
        Dim enteredFirstname As String = b.Trim()
        Dim enteredLastname As String = c.Trim()
        Dim enteredAddress As String = d.Trim()
        Dim enteredPassword As String = f.Trim()
        Dim selectedDate As DateTime = dtBirthDate.Value
        Dim enteredConfirmpassword As String = g.Trim()
        Dim enteredUser_role As String = ComboBox1.SelectedItem.ToString()


        If enteredEmail = "" Or enteredPassword = "" Then
            MsgBox("Please fill up the form!")
            Return
        End If

        Dim hashedPassword As String = Module1.HashSHA256(enteredPassword)

        Try


            Module1.OpenConnection()


            Dim query As String = "INSERT INTO employee (user_role, email, user_name, first_name, last_name, address, birth_date, password) VALUES (@user_role, @Email, @User_name, @First_name, @Last_name, @Address, @Birth_date, @Password)"


            Dim cmd As New NpgsqlCommand(query, Module1.GetConnection())

            cmd.Parameters.AddWithValue("@user_role", enteredUser_role)
            cmd.Parameters.AddWithValue("@Email", enteredEmail)
            cmd.Parameters.AddWithValue("@User_name", enteredUsername)
            cmd.Parameters.AddWithValue("@First_name", enteredFirstname)
            cmd.Parameters.AddWithValue("@Last_name", enteredLastname)
            cmd.Parameters.AddWithValue("@Address", enteredAddress)
            cmd.Parameters.AddWithValue("@Birth_date", selectedDate)
            cmd.Parameters.AddWithValue("@Password", hashedPassword)




            cmd.ExecuteNonQuery()




            MsgBox("Email and password saved successfully!")



        Catch ex As Exception

            MessageBox.Show("Error saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally

            Module1.CloseConnection()
        End Try

        DisplayEmployee_id()

        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
        TextBox7.Clear()
        TextBox8.Clear()
        dtBirthDate.Value = DateTime.Now

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim form3 As New Form3
        form3.WindowState = FormWindowState.Maximized
        form3.Show()

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles ButtonInsert.Click


        Dim enteredEmail As String = TextBox1.Text.Trim()
        Dim enteredUsername As String = TextBox2.Text.Trim()
        Dim enteredFirstname As String = TextBox3.Text.Trim()
        Dim enteredLastname As String = TextBox4.Text.Trim()
        Dim enteredPassword As String = TextBox5.Text.Trim()
        Dim enteredConfirmpassword As String = TextBox6.Text.Trim()
        Dim enteredAddress As String = TextBox7.Text.Trim()
        Dim selectedDate As DateTime = dtBirthDate.Value

        Dim hashedPassword As String = Module1.HashSHA256(enteredPassword)

        Try

            Module1.OpenConnection()


            Dim query As String = "INSERT INTO employee (email, username, firstname, lastname, address, birthdate, password) VALUES (@Email, @Username, @Firstname, @Lastname, @Address, @BirthDate, @Password)"


            Dim cmd As New NpgsqlCommand(query, Module1.GetConnection())

            cmd.Parameters.AddWithValue("@Email", enteredEmail)
            cmd.Parameters.AddWithValue("@Username", enteredUsername)
            cmd.Parameters.AddWithValue("@Firstname", enteredFirstname)
            cmd.Parameters.AddWithValue("@Lastname", enteredLastname)
            cmd.Parameters.AddWithValue("@Address", enteredAddress)
            cmd.Parameters.AddWithValue("@BirthDate", selectedDate)
            cmd.Parameters.AddWithValue("@Password", hashedPassword)





            cmd.ExecuteNonQuery()


            MsgBox(" User data saved direct successfully!")

        Catch ex As Exception

            MessageBox.Show("Error saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally

            Module1.CloseConnection()
        End Try

        DisplayEmployee_id()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Dim form4 As New Form4
        form4.WindowState = FormWindowState.Maximized
        form4.Show()
    End Sub

    Private Sub Button4_Click_1(sender As Object, e As EventArgs) Handles Button4.Click

        Dim updatedUsername As String = TextBox7.Text.Trim()
        Dim updatedEmail As String = TextBox1.Text.Trim()
        Dim updatedFirstName As String = TextBox2.Text.Trim()
        Dim updatedLastName As String = TextBox3.Text.Trim()
        Dim updatedAddress As String = TextBox4.Text.Trim()
        Dim updatedBirthDate As DateTime = dtBirthDate.Value
        Dim updatedPassword As String = TextBox5.Text.Trim()


        If String.IsNullOrEmpty(updatedUsername) OrElse String.IsNullOrEmpty(updatedEmail) OrElse String.IsNullOrEmpty(updatedFirstName) OrElse String.IsNullOrEmpty(updatedLastName) Then
            MessageBox.Show("Please fill in all fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If


        Dim hashedPassword As String = ""
        If Not String.IsNullOrEmpty(updatedPassword) Then
            hashedPassword = Module1.HashSHA256(updatedPassword)
        End If


        Dim query As String = "UPDATE users SET email = @Email, firstname = @FirstName, lastname = @LastName, address = @Address, birthdate = @BirthDate, password = @Password WHERE username = @Username"


        Try

            Module1.OpenConnection()


            Using cmd As New NpgsqlCommand(query, Module1.GetConnection())

                cmd.Parameters.AddWithValue("@Email", updatedEmail)
                cmd.Parameters.AddWithValue("@FirstName", updatedFirstName)
                cmd.Parameters.AddWithValue("@LastName", updatedLastName)
                cmd.Parameters.AddWithValue("@Address", updatedAddress)
                cmd.Parameters.AddWithValue("@BirthDate", updatedBirthDate)
                cmd.Parameters.AddWithValue("@Username", updatedUsername)


                If Not String.IsNullOrEmpty(updatedPassword) Then
                    cmd.Parameters.AddWithValue("@Password", hashedPassword)
                End If


                cmd.ExecuteNonQuery()


                MessageBox.Show("User information updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using



        Catch ex As Exception

            MessageBox.Show("Error updating data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally

            Module1.CloseConnection()
        End Try

        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
        TextBox7.Clear()
        dtBirthDate.Value = DateTime.Now


    End Sub

End Class

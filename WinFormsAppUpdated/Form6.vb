Imports Npgsql

Public Class Form6

    Private _email As String
    Private _employeeId As String

    Public Sub SetEmployeeId(employeeId As String)
        _employeeId = employeeId
    End Sub

    Public Sub SetEmail(email As String)
        _email = email
    End Sub

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox2.Text = _email
        TextBox1.Text = _employeeId
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Not Integer.TryParse(TextBox1.Text.Trim(), Nothing) Then
            MessageBox.Show("Please enter a valid numeric ID number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim id_no As Integer = Convert.ToInt32(TextBox1.Text.Trim())
        Dim email As String = TextBox2.Text.Trim()

        If String.IsNullOrEmpty(email) Then
            MessageBox.Show("Email must be provided.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Module1.OpenConnection()

            ' Check if employee exists and is admin
            Dim query As String = "SELECT user_role FROM employee WHERE id_no = @id_no AND email = @email"
            Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@id_no", id_no)
                cmd.Parameters.AddWithValue("@email", email)

                Dim user_role As Object = cmd.ExecuteScalar()

                If user_role Is Nothing Then
                    MessageBox.Show("Employee not found or incorrect email.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                If user_role.ToString().Trim().ToLower() <> "admin" Then
                    MessageBox.Show("Access restricted. Only admin accounts are allowed.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    Return
                End If


                Me.Hide()
                Dim form7 As New Form7
                form7.WindowState = FormWindowState.Maximized
                form7.Show()

            End Using

        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Module1.CloseConnection()
        End Try

    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim form3 As New Form3()
        form3.WindowState = FormWindowState.Maximized
        form3.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Not Integer.TryParse(TextBox1.Text.Trim(), Nothing) Then
            MessageBox.Show("Please enter a valid numeric ID number.", "Approval Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim id_no As Integer = Convert.ToInt32(TextBox1.Text.Trim())
        Dim email As String = TextBox2.Text.Trim()

        If String.IsNullOrEmpty(email) Then
            MessageBox.Show("Email must be provided.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Module1.OpenConnection()

            ' Check if employee exists and is admin
            Dim query As String = "SELECT user_role FROM employee WHERE id_no = @id_no AND email = @email"
            Using cmd As New NpgsqlCommand(query, Module1.GetConnection())
                cmd.Parameters.AddWithValue("@id_no", id_no)
                cmd.Parameters.AddWithValue("@email", email)

                Dim user_role As Object = cmd.ExecuteScalar()

                If user_role Is Nothing Then
                    MessageBox.Show("Employee not found or incorrect email.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                If user_role.ToString().Trim().ToLower() <> "admin" Then
                    MessageBox.Show("Access restricted. Only admin accounts are allowed.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    Return
                End If


                Me.Hide()
                Dim form8 As New Form8
                form8.WindowState = FormWindowState.Maximized
                form8.Show()

            End Using

        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Module1.CloseConnection()
        End Try
    End Sub
End Class
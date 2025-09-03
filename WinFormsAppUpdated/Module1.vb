
Imports System.Security.Cryptography
Imports System.Text
Imports Npgsql

Module Module1

    Private conn As New NpgsqlConnection("Host=localhost;Port=5432;Username=postgres;Password=123;Database=postgres")
    Public Sub OpenConnection()

        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
        Catch ex As Exception
            MessageBox.Show("Database connection Error; " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub


    Public Sub CloseConnection()

        Try
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Error closing connection; " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try



    End Sub

    Public Function GetConnection() As NpgsqlConnection
        Return conn
    End Function

    Public Function HashSHA256(input As String) As String

        Dim inputBytes As Byte() = Encoding.UTF8.GetBytes(input)


        Using sha256 As SHA256 = sha256.Create()

            Dim hash As Byte() = sha256.ComputeHash(inputBytes)


            Return Convert.ToBase64String(hash)
        End Using
    End Function

End Module

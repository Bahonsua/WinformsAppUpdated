Imports Microsoft.VisualBasic.ApplicationServices
Imports Npgsql
Imports System.Security.Cryptography
Imports System.Text

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.IsMdiContainer = True


    End Sub

    Public Sub New()

        InitializeComponent()
        Me.IsMdiContainer = True
    End Sub

    Private Sub Form2ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form2ToolStripMenuItem.Click
        Dim form2 As New Form2
        form2.MdiParent = Me
        form2.WindowState = FormWindowState.Maximized
        form2.Show()
    End Sub

    Private Sub Form3ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form3ToolStripMenuItem.Click
        Dim form3 As New Form3
        form3.MdiParent = Me
        form3.WindowState = FormWindowState.Maximized
        form3.Show()
    End Sub

    Private Sub Form4ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form4ToolStripMenuItem.Click
        Dim form4 As New Form4
        form4.MdiParent = Me
        form4.WindowState = FormWindowState.Maximized
        form4.Show()
    End Sub

    Private Sub Form5ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form5ToolStripMenuItem.Click
        Dim form5 As New Form5
        form5.MdiParent = Me
        form5.WindowState = FormWindowState.Maximized
        form5.Show()
    End Sub

    Private Sub Form6ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form6ToolStripMenuItem.Click
        Dim form6 As New Form6
        form6.MdiParent = Me
        form6.WindowState = FormWindowState.Maximized
        form6.Show()

    End Sub

    Private Sub Form7ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form7ToolStripMenuItem.Click
        Dim form7 As New Form7
        form7.MdiParent = Me
        form7.WindowState = FormWindowState.Maximized
        form7.Show()
    End Sub

    Private Sub Form8ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form8ToolStripMenuItem.Click
        Dim form8 As New Form8
        form8.MdiParent = Me
        form8.WindowState = FormWindowState.Maximized
        form8.Show()
    End Sub

    Private Sub TellerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TellerToolStripMenuItem.Click
        Dim form9 As New Form9
        form9.MdiParent = Me
        form9.WindowState = FormWindowState.Maximized
        form9.Show()
    End Sub
End Class

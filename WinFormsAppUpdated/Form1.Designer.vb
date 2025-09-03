<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        MenuStrip1 = New MenuStrip()
        ToolStripMenuItem1 = New ToolStripMenuItem()
        Form2ToolStripMenuItem = New ToolStripMenuItem()
        Form3ToolStripMenuItem = New ToolStripMenuItem()
        Form4ToolStripMenuItem = New ToolStripMenuItem()
        Form5ToolStripMenuItem = New ToolStripMenuItem()
        Form6ToolStripMenuItem = New ToolStripMenuItem()
        Form7ToolStripMenuItem = New ToolStripMenuItem()
        Form8ToolStripMenuItem = New ToolStripMenuItem()
        TellerToolStripMenuItem = New ToolStripMenuItem()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(24, 24)
        MenuStrip1.Items.AddRange(New ToolStripItem() {ToolStripMenuItem1})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1326, 33)
        MenuStrip1.TabIndex = 1
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ToolStripMenuItem1
        ' 
        ToolStripMenuItem1.DropDownItems.AddRange(New ToolStripItem() {Form2ToolStripMenuItem, Form3ToolStripMenuItem, Form4ToolStripMenuItem, Form5ToolStripMenuItem, Form6ToolStripMenuItem, Form7ToolStripMenuItem, Form8ToolStripMenuItem, TellerToolStripMenuItem})
        ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        ToolStripMenuItem1.Size = New Size(72, 29)
        ToolStripMenuItem1.Text = "Login"
        ' 
        ' Form2ToolStripMenuItem
        ' 
        Form2ToolStripMenuItem.Name = "Form2ToolStripMenuItem"
        Form2ToolStripMenuItem.Size = New Size(270, 34)
        Form2ToolStripMenuItem.Text = "Sign Up"
        ' 
        ' Form3ToolStripMenuItem
        ' 
        Form3ToolStripMenuItem.Name = "Form3ToolStripMenuItem"
        Form3ToolStripMenuItem.Size = New Size(270, 34)
        Form3ToolStripMenuItem.Text = "Validation"
        ' 
        ' Form4ToolStripMenuItem
        ' 
        Form4ToolStripMenuItem.Name = "Form4ToolStripMenuItem"
        Form4ToolStripMenuItem.Size = New Size(270, 34)
        Form4ToolStripMenuItem.Text = "Search"
        ' 
        ' Form5ToolStripMenuItem
        ' 
        Form5ToolStripMenuItem.Name = "Form5ToolStripMenuItem"
        Form5ToolStripMenuItem.Size = New Size(270, 34)
        Form5ToolStripMenuItem.Text = "To Transact"
        ' 
        ' Form6ToolStripMenuItem
        ' 
        Form6ToolStripMenuItem.Name = "Form6ToolStripMenuItem"
        Form6ToolStripMenuItem.Size = New Size(270, 34)
        Form6ToolStripMenuItem.Text = "Admin Login"
        ' 
        ' Form7ToolStripMenuItem
        ' 
        Form7ToolStripMenuItem.Name = "Form7ToolStripMenuItem"
        Form7ToolStripMenuItem.Size = New Size(270, 34)
        Form7ToolStripMenuItem.Text = "Validating"
        ' 
        ' Form8ToolStripMenuItem
        ' 
        Form8ToolStripMenuItem.Name = "Form8ToolStripMenuItem"
        Form8ToolStripMenuItem.Size = New Size(270, 34)
        Form8ToolStripMenuItem.Text = "Approval"
        ' 
        ' TellerToolStripMenuItem
        ' 
        TellerToolStripMenuItem.Name = "TellerToolStripMenuItem"
        TellerToolStripMenuItem.Size = New Size(270, 34)
        TellerToolStripMenuItem.Text = "Teller Login"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        ClientSize = New Size(1326, 539)
        Controls.Add(MenuStrip1)
        IsMdiContainer = True
        MainMenuStrip = MenuStrip1
        Name = "Form1"
        Text = "Form1"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents Form2ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Form3ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Form4ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Form5ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Form6ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Form7ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Form8ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TellerToolStripMenuItem As ToolStripMenuItem

End Class

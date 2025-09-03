<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        DataGridView1 = New DataGridView()
        Label3 = New Label()
        Button3 = New Button()
        Button2 = New Button()
        Button1 = New Button()
        LinkLabel1 = New LinkLabel()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(24, 90)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 62
        DataGridView1.Size = New Size(1089, 266)
        DataGridView1.TabIndex = 0
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(0), CByte(0))
        Label3.Font = New Font("Cooper Black", 16F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.White
        Label3.Location = New Point(427, 29)
        Label3.Name = "Label3"
        Label3.Size = New Size(239, 36)
        Label3.TabIndex = 9
        Label3.Text = "VALIDATION"
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.Cyan
        Button3.Font = New Font("Cooper Black", 9F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button3.ForeColor = Color.FromArgb(CByte(192), CByte(0), CByte(192))
        Button3.Location = New Point(744, 465)
        Button3.Name = "Button3"
        Button3.Size = New Size(155, 61)
        Button3.TabIndex = 12
        Button3.Text = "Transfer"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.Cyan
        Button2.Font = New Font("Cooper Black", 9F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = Color.FromArgb(CByte(192), CByte(0), CByte(192))
        Button2.Location = New Point(483, 465)
        Button2.Name = "Button2"
        Button2.Size = New Size(155, 61)
        Button2.TabIndex = 11
        Button2.Text = "Withdrawal"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Cyan
        Button1.Font = New Font("Cooper Black", 9F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = Color.FromArgb(CByte(192), CByte(0), CByte(192))
        Button1.Location = New Point(218, 465)
        Button1.Name = "Button1"
        Button1.Size = New Size(155, 61)
        Button1.TabIndex = 10
        Button1.Text = "Deposit"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(0), CByte(0))
        LinkLabel1.Font = New Font("Cooper Black", 12F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        LinkLabel1.LinkColor = Color.Red
        LinkLabel1.Location = New Point(45, 471)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(74, 27)
        LinkLabel1.TabIndex = 13
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "Back"
        ' 
        ' Form7
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.computer_motherboard_design
        ClientSize = New Size(1153, 756)
        Controls.Add(LinkLabel1)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label3)
        Controls.Add(DataGridView1)
        Name = "Form7"
        Text = "Form7"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents LinkLabel1 As LinkLabel
End Class

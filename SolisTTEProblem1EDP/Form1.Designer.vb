<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.ButtonInsert = New System.Windows.Forms.Button()
        Me.ButtonRead = New System.Windows.Forms.Button()
        Me.ButtonUpdate = New System.Windows.Forms.Button()
        Me.ButtonDelete = New System.Windows.Forms.Button()
        Me.ComboBoxCondition = New System.Windows.Forms.ComboBox()
        Me.txtArtifactName = New System.Windows.Forms.TextBox()
        Me.txtCountry = New System.Windows.Forms.TextBox()
        Me.txtYearDiscovered = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ButtonConnect = New System.Windows.Forms.Button()
        Me.TextBoxHiddenID = New System.Windows.Forms.TextBox()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(113, 12)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(665, 160)
        Me.DataGridView1.TabIndex = 9
        '
        'ButtonInsert
        '
        Me.ButtonInsert.Location = New System.Drawing.Point(320, 217)
        Me.ButtonInsert.Name = "ButtonInsert"
        Me.ButtonInsert.Size = New System.Drawing.Size(192, 33)
        Me.ButtonInsert.TabIndex = 10
        Me.ButtonInsert.Text = "CREATE "
        Me.ButtonInsert.UseVisualStyleBackColor = True
        '
        'ButtonRead
        '
        Me.ButtonRead.Location = New System.Drawing.Point(320, 281)
        Me.ButtonRead.Name = "ButtonRead"
        Me.ButtonRead.Size = New System.Drawing.Size(192, 35)
        Me.ButtonRead.TabIndex = 11
        Me.ButtonRead.Text = "READ "
        Me.ButtonRead.UseVisualStyleBackColor = True
        '
        'ButtonUpdate
        '
        Me.ButtonUpdate.Location = New System.Drawing.Point(553, 216)
        Me.ButtonUpdate.Name = "ButtonUpdate"
        Me.ButtonUpdate.Size = New System.Drawing.Size(192, 35)
        Me.ButtonUpdate.TabIndex = 12
        Me.ButtonUpdate.Text = "UPDATE "
        Me.ButtonUpdate.UseVisualStyleBackColor = True
        '
        'ButtonDelete
        '
        Me.ButtonDelete.Location = New System.Drawing.Point(553, 281)
        Me.ButtonDelete.Name = "ButtonDelete"
        Me.ButtonDelete.Size = New System.Drawing.Size(192, 35)
        Me.ButtonDelete.TabIndex = 13
        Me.ButtonDelete.Text = "DELETE "
        Me.ButtonDelete.UseVisualStyleBackColor = True
        '
        'ComboBoxCondition
        '
        Me.ComboBoxCondition.FormattingEnabled = True
        Me.ComboBoxCondition.Items.AddRange(New Object() {"Excellent", "Good", "Fair", "Poor"})
        Me.ComboBoxCondition.Location = New System.Drawing.Point(113, 325)
        Me.ComboBoxCondition.Name = "ComboBoxCondition"
        Me.ComboBoxCondition.Size = New System.Drawing.Size(159, 21)
        Me.ComboBoxCondition.TabIndex = 14
        '
        'txtArtifactName
        '
        Me.txtArtifactName.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.txtArtifactName.Location = New System.Drawing.Point(113, 217)
        Me.txtArtifactName.Name = "txtArtifactName"
        Me.txtArtifactName.Size = New System.Drawing.Size(159, 20)
        Me.txtArtifactName.TabIndex = 15
        '
        'txtCountry
        '
        Me.txtCountry.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.txtCountry.Location = New System.Drawing.Point(113, 250)
        Me.txtCountry.Name = "txtCountry"
        Me.txtCountry.Size = New System.Drawing.Size(159, 20)
        Me.txtCountry.TabIndex = 16
        '
        'txtYearDiscovered
        '
        Me.txtYearDiscovered.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.txtYearDiscovered.Location = New System.Drawing.Point(113, 289)
        Me.txtYearDiscovered.Name = "txtYearDiscovered"
        Me.txtYearDiscovered.Size = New System.Drawing.Size(159, 20)
        Me.txtYearDiscovered.TabIndex = 17
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 217)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(74, 13)
        Me.Label1.TabIndex = 18
        Me.Label1.Text = "Artifact Name:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 253)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(46, 13)
        Me.Label2.TabIndex = 19
        Me.Label2.Text = "Country:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 292)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(89, 13)
        Me.Label3.TabIndex = 20
        Me.Label3.Text = "Year Discovered:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(12, 325)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(54, 13)
        Me.Label4.TabIndex = 21
        Me.Label4.Text = "Condition:"
        '
        'ButtonConnect
        '
        Me.ButtonConnect.Location = New System.Drawing.Point(12, 12)
        Me.ButtonConnect.Name = "ButtonConnect"
        Me.ButtonConnect.Size = New System.Drawing.Size(95, 160)
        Me.ButtonConnect.TabIndex = 22
        Me.ButtonConnect.Text = "Connect MySQL"
        Me.ButtonConnect.UseVisualStyleBackColor = True
        '
        'TextBoxHiddenID
        '
        Me.TextBoxHiddenID.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.TextBoxHiddenID.Location = New System.Drawing.Point(15, 178)
        Me.TextBoxHiddenID.Name = "TextBoxHiddenID"
        Me.TextBoxHiddenID.Size = New System.Drawing.Size(92, 20)
        Me.TextBoxHiddenID.TabIndex = 25
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 367)
        Me.Controls.Add(Me.TextBoxHiddenID)
        Me.Controls.Add(Me.ButtonConnect)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtYearDiscovered)
        Me.Controls.Add(Me.txtCountry)
        Me.Controls.Add(Me.txtArtifactName)
        Me.Controls.Add(Me.ComboBoxCondition)
        Me.Controls.Add(Me.ButtonDelete)
        Me.Controls.Add(Me.ButtonUpdate)
        Me.Controls.Add(Me.ButtonRead)
        Me.Controls.Add(Me.ButtonInsert)
        Me.Controls.Add(Me.DataGridView1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents ButtonInsert As Button
    Friend WithEvents ButtonRead As Button
    Friend WithEvents ButtonUpdate As Button
    Friend WithEvents ButtonDelete As Button
    Friend WithEvents ComboBoxCondition As ComboBox
    Friend WithEvents txtArtifactName As TextBox
    Friend WithEvents txtCountry As TextBox
    Friend WithEvents txtYearDiscovered As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents ButtonConnect As Button
    Friend WithEvents TextBoxHiddenID As TextBox
End Class

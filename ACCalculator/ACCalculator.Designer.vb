<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ACCalculator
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
        Me.SourceVoltageTrackBar = New System.Windows.Forms.TrackBar()
        Me.FrequencyTextBox = New System.Windows.Forms.TextBox()
        Me.RgenComboBox = New System.Windows.Forms.ComboBox()
        Me.R1ComboBox = New System.Windows.Forms.ComboBox()
        Me.R1PrefixComboBox = New System.Windows.Forms.ComboBox()
        Me.C1ComboBox = New System.Windows.Forms.ComboBox()
        Me.C1PrefixComboBox = New System.Windows.Forms.ComboBox()
        Me.RadioButtonPolar = New System.Windows.Forms.RadioButton()
        Me.RadioButtonRect = New System.Windows.Forms.RadioButton()
        Me.NotationGroupBox = New System.Windows.Forms.GroupBox()
        Me.ResultsListBox = New System.Windows.Forms.ListBox()
        Me.CalculateButton = New System.Windows.Forms.Button()
        Me.ClearButton = New System.Windows.Forms.Button()
        Me.CloseButton = New System.Windows.Forms.Button()
        Me.RWindingTextBox = New System.Windows.Forms.TextBox()
        Me.C2ComboBox = New System.Windows.Forms.ComboBox()
        Me.C2PrefixComboBox = New System.Windows.Forms.ComboBox()
        Me.L1ComboBox = New System.Windows.Forms.ComboBox()
        Me.L1PrefixComboBox = New System.Windows.Forms.ComboBox()
        Me.GeneratorGroupBox = New System.Windows.Forms.GroupBox()
        Me.R1GroupBox = New System.Windows.Forms.GroupBox()
        Me.C1GroupBox = New System.Windows.Forms.GroupBox()
        Me.C2GroupBox = New System.Windows.Forms.GroupBox()
        Me.L1GroupBox = New System.Windows.Forms.GroupBox()
        CType(Me.SourceVoltageTrackBar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NotationGroupBox.SuspendLayout()
        Me.GeneratorGroupBox.SuspendLayout()
        Me.R1GroupBox.SuspendLayout()
        Me.C1GroupBox.SuspendLayout()
        Me.C2GroupBox.SuspendLayout()
        Me.L1GroupBox.SuspendLayout()
        Me.SuspendLayout()
        '
        'SourceVoltageTrackBar
        '
        Me.SourceVoltageTrackBar.Location = New System.Drawing.Point(6, 20)
        Me.SourceVoltageTrackBar.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.SourceVoltageTrackBar.Name = "SourceVoltageTrackBar"
        Me.SourceVoltageTrackBar.Size = New System.Drawing.Size(121, 56)
        Me.SourceVoltageTrackBar.TabIndex = 1
        Me.SourceVoltageTrackBar.TickFrequency = 10
        '
        'FrequencyTextBox
        '
        Me.FrequencyTextBox.Location = New System.Drawing.Point(6, 82)
        Me.FrequencyTextBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.FrequencyTextBox.Name = "FrequencyTextBox"
        Me.FrequencyTextBox.Size = New System.Drawing.Size(121, 22)
        Me.FrequencyTextBox.TabIndex = 2
        '
        'RgenComboBox
        '
        Me.RgenComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.RgenComboBox.FormattingEnabled = True
        Me.RgenComboBox.Location = New System.Drawing.Point(6, 110)
        Me.RgenComboBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.RgenComboBox.Name = "RgenComboBox"
        Me.RgenComboBox.Size = New System.Drawing.Size(121, 24)
        Me.RgenComboBox.TabIndex = 3
        '
        'R1ComboBox
        '
        Me.R1ComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.R1ComboBox.FormattingEnabled = True
        Me.R1ComboBox.Location = New System.Drawing.Point(6, 20)
        Me.R1ComboBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.R1ComboBox.Name = "R1ComboBox"
        Me.R1ComboBox.Size = New System.Drawing.Size(121, 24)
        Me.R1ComboBox.TabIndex = 5
        '
        'R1PrefixComboBox
        '
        Me.R1PrefixComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.R1PrefixComboBox.FormattingEnabled = True
        Me.R1PrefixComboBox.Location = New System.Drawing.Point(6, 50)
        Me.R1PrefixComboBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.R1PrefixComboBox.Name = "R1PrefixComboBox"
        Me.R1PrefixComboBox.Size = New System.Drawing.Size(65, 24)
        Me.R1PrefixComboBox.TabIndex = 6
        '
        'C1ComboBox
        '
        Me.C1ComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.C1ComboBox.FormattingEnabled = True
        Me.C1ComboBox.Location = New System.Drawing.Point(6, 20)
        Me.C1ComboBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.C1ComboBox.Name = "C1ComboBox"
        Me.C1ComboBox.Size = New System.Drawing.Size(121, 24)
        Me.C1ComboBox.TabIndex = 8
        '
        'C1PrefixComboBox
        '
        Me.C1PrefixComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.C1PrefixComboBox.FormattingEnabled = True
        Me.C1PrefixComboBox.Location = New System.Drawing.Point(6, 50)
        Me.C1PrefixComboBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.C1PrefixComboBox.Name = "C1PrefixComboBox"
        Me.C1PrefixComboBox.Size = New System.Drawing.Size(65, 24)
        Me.C1PrefixComboBox.TabIndex = 9
        '
        'RadioButtonPolar
        '
        Me.RadioButtonPolar.AutoSize = True
        Me.RadioButtonPolar.Location = New System.Drawing.Point(5, 48)
        Me.RadioButtonPolar.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.RadioButtonPolar.Name = "RadioButtonPolar"
        Me.RadioButtonPolar.Size = New System.Drawing.Size(60, 20)
        Me.RadioButtonPolar.TabIndex = 19
        Me.RadioButtonPolar.TabStop = True
        Me.RadioButtonPolar.Text = "Polar"
        Me.RadioButtonPolar.UseVisualStyleBackColor = True
        '
        'RadioButtonRect
        '
        Me.RadioButtonRect.AutoSize = True
        Me.RadioButtonRect.Location = New System.Drawing.Point(5, 21)
        Me.RadioButtonRect.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.RadioButtonRect.Name = "RadioButtonRect"
        Me.RadioButtonRect.Size = New System.Drawing.Size(101, 20)
        Me.RadioButtonRect.TabIndex = 18
        Me.RadioButtonRect.TabStop = True
        Me.RadioButtonRect.Text = "Rectangular"
        Me.RadioButtonRect.UseVisualStyleBackColor = True
        '
        'NotationGroupBox
        '
        Me.NotationGroupBox.Controls.Add(Me.RadioButtonRect)
        Me.NotationGroupBox.Controls.Add(Me.RadioButtonPolar)
        Me.NotationGroupBox.Location = New System.Drawing.Point(153, 131)
        Me.NotationGroupBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.NotationGroupBox.Name = "NotationGroupBox"
        Me.NotationGroupBox.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.NotationGroupBox.Size = New System.Drawing.Size(121, 84)
        Me.NotationGroupBox.TabIndex = 17
        Me.NotationGroupBox.TabStop = False
        Me.NotationGroupBox.Text = "Notation"
        '
        'ResultsListBox
        '
        Me.ResultsListBox.FormattingEnabled = True
        Me.ResultsListBox.ItemHeight = 16
        Me.ResultsListBox.Location = New System.Drawing.Point(294, 12)
        Me.ResultsListBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.ResultsListBox.Name = "ResultsListBox"
        Me.ResultsListBox.Size = New System.Drawing.Size(373, 420)
        Me.ResultsListBox.TabIndex = 20
        '
        'CalculateButton
        '
        Me.CalculateButton.Location = New System.Drawing.Point(294, 438)
        Me.CalculateButton.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CalculateButton.Name = "CalculateButton"
        Me.CalculateButton.Size = New System.Drawing.Size(121, 23)
        Me.CalculateButton.TabIndex = 21
        Me.CalculateButton.Text = "Calculate"
        Me.CalculateButton.UseVisualStyleBackColor = True
        '
        'ClearButton
        '
        Me.ClearButton.Location = New System.Drawing.Point(421, 438)
        Me.ClearButton.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.ClearButton.Name = "ClearButton"
        Me.ClearButton.Size = New System.Drawing.Size(121, 23)
        Me.ClearButton.TabIndex = 22
        Me.ClearButton.Text = "Clear"
        Me.ClearButton.UseVisualStyleBackColor = True
        '
        'CloseButton
        '
        Me.CloseButton.Location = New System.Drawing.Point(546, 438)
        Me.CloseButton.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(121, 23)
        Me.CloseButton.TabIndex = 23
        Me.CloseButton.Text = "Close"
        Me.CloseButton.UseVisualStyleBackColor = True
        '
        'RWindingTextBox
        '
        Me.RWindingTextBox.Location = New System.Drawing.Point(6, 80)
        Me.RWindingTextBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.RWindingTextBox.Name = "RWindingTextBox"
        Me.RWindingTextBox.Size = New System.Drawing.Size(121, 22)
        Me.RWindingTextBox.TabIndex = 16
        '
        'C2ComboBox
        '
        Me.C2ComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.C2ComboBox.FormattingEnabled = True
        Me.C2ComboBox.Location = New System.Drawing.Point(6, 21)
        Me.C2ComboBox.Name = "C2ComboBox"
        Me.C2ComboBox.Size = New System.Drawing.Size(121, 24)
        Me.C2ComboBox.TabIndex = 11
        '
        'C2PrefixComboBox
        '
        Me.C2PrefixComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.C2PrefixComboBox.FormattingEnabled = True
        Me.C2PrefixComboBox.Location = New System.Drawing.Point(6, 51)
        Me.C2PrefixComboBox.Name = "C2PrefixComboBox"
        Me.C2PrefixComboBox.Size = New System.Drawing.Size(65, 24)
        Me.C2PrefixComboBox.TabIndex = 12
        '
        'L1ComboBox
        '
        Me.L1ComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.L1ComboBox.FormattingEnabled = True
        Me.L1ComboBox.Location = New System.Drawing.Point(6, 21)
        Me.L1ComboBox.Name = "L1ComboBox"
        Me.L1ComboBox.Size = New System.Drawing.Size(121, 24)
        Me.L1ComboBox.TabIndex = 14
        '
        'L1PrefixComboBox
        '
        Me.L1PrefixComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.L1PrefixComboBox.FormattingEnabled = True
        Me.L1PrefixComboBox.Location = New System.Drawing.Point(6, 51)
        Me.L1PrefixComboBox.Name = "L1PrefixComboBox"
        Me.L1PrefixComboBox.Size = New System.Drawing.Size(65, 24)
        Me.L1PrefixComboBox.TabIndex = 15
        '
        'GeneratorGroupBox
        '
        Me.GeneratorGroupBox.Controls.Add(Me.SourceVoltageTrackBar)
        Me.GeneratorGroupBox.Controls.Add(Me.FrequencyTextBox)
        Me.GeneratorGroupBox.Controls.Add(Me.RgenComboBox)
        Me.GeneratorGroupBox.Location = New System.Drawing.Point(12, 12)
        Me.GeneratorGroupBox.Name = "GeneratorGroupBox"
        Me.GeneratorGroupBox.Size = New System.Drawing.Size(135, 147)
        Me.GeneratorGroupBox.TabIndex = 0
        Me.GeneratorGroupBox.TabStop = False
        Me.GeneratorGroupBox.Text = "Generator"
        '
        'R1GroupBox
        '
        Me.R1GroupBox.Controls.Add(Me.R1ComboBox)
        Me.R1GroupBox.Controls.Add(Me.R1PrefixComboBox)
        Me.R1GroupBox.Location = New System.Drawing.Point(12, 165)
        Me.R1GroupBox.Name = "R1GroupBox"
        Me.R1GroupBox.Size = New System.Drawing.Size(134, 82)
        Me.R1GroupBox.TabIndex = 4
        Me.R1GroupBox.TabStop = False
        Me.R1GroupBox.Text = "R1"
        '
        'C1GroupBox
        '
        Me.C1GroupBox.Controls.Add(Me.C1ComboBox)
        Me.C1GroupBox.Controls.Add(Me.C1PrefixComboBox)
        Me.C1GroupBox.Location = New System.Drawing.Point(12, 253)
        Me.C1GroupBox.Name = "C1GroupBox"
        Me.C1GroupBox.Size = New System.Drawing.Size(135, 85)
        Me.C1GroupBox.TabIndex = 7
        Me.C1GroupBox.TabStop = False
        Me.C1GroupBox.Text = "C1"
        '
        'C2GroupBox
        '
        Me.C2GroupBox.Controls.Add(Me.C2ComboBox)
        Me.C2GroupBox.Controls.Add(Me.C2PrefixComboBox)
        Me.C2GroupBox.Location = New System.Drawing.Point(12, 344)
        Me.C2GroupBox.Name = "C2GroupBox"
        Me.C2GroupBox.Size = New System.Drawing.Size(135, 86)
        Me.C2GroupBox.TabIndex = 10
        Me.C2GroupBox.TabStop = False
        Me.C2GroupBox.Text = "C2"
        '
        'L1GroupBox
        '
        Me.L1GroupBox.Controls.Add(Me.L1ComboBox)
        Me.L1GroupBox.Controls.Add(Me.RWindingTextBox)
        Me.L1GroupBox.Controls.Add(Me.L1PrefixComboBox)
        Me.L1GroupBox.Location = New System.Drawing.Point(153, 12)
        Me.L1GroupBox.Name = "L1GroupBox"
        Me.L1GroupBox.Size = New System.Drawing.Size(135, 114)
        Me.L1GroupBox.TabIndex = 13
        Me.L1GroupBox.TabStop = False
        Me.L1GroupBox.Text = "L1"
        '
        'ACCalculator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1618, 479)
        Me.Controls.Add(Me.L1GroupBox)
        Me.Controls.Add(Me.C2GroupBox)
        Me.Controls.Add(Me.C1GroupBox)
        Me.Controls.Add(Me.R1GroupBox)
        Me.Controls.Add(Me.GeneratorGroupBox)
        Me.Controls.Add(Me.CloseButton)
        Me.Controls.Add(Me.ClearButton)
        Me.Controls.Add(Me.CalculateButton)
        Me.Controls.Add(Me.ResultsListBox)
        Me.Controls.Add(Me.NotationGroupBox)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "ACCalculator"
        Me.Text = "Form1"
        CType(Me.SourceVoltageTrackBar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NotationGroupBox.ResumeLayout(False)
        Me.NotationGroupBox.PerformLayout()
        Me.GeneratorGroupBox.ResumeLayout(False)
        Me.GeneratorGroupBox.PerformLayout()
        Me.R1GroupBox.ResumeLayout(False)
        Me.C1GroupBox.ResumeLayout(False)
        Me.C2GroupBox.ResumeLayout(False)
        Me.L1GroupBox.ResumeLayout(False)
        Me.L1GroupBox.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents SourceVoltageTrackBar As TrackBar
    Friend WithEvents FrequencyTextBox As TextBox
    Friend WithEvents RgenComboBox As ComboBox
    Friend WithEvents R1ComboBox As ComboBox
    Friend WithEvents R1PrefixComboBox As ComboBox
    Friend WithEvents C1ComboBox As ComboBox
    Friend WithEvents C1PrefixComboBox As ComboBox
    Friend WithEvents RadioButtonPolar As RadioButton
    Friend WithEvents RadioButtonRect As RadioButton
    Friend WithEvents NotationGroupBox As GroupBox
    Friend WithEvents ResultsListBox As ListBox
    Friend WithEvents CalculateButton As Button
    Friend WithEvents ClearButton As Button
    Friend WithEvents CloseButton As Button
    Friend WithEvents RWindingTextBox As TextBox
    Friend WithEvents C2ComboBox As ComboBox
    Friend WithEvents C2PrefixComboBox As ComboBox
    Friend WithEvents L1ComboBox As ComboBox
    Friend WithEvents L1PrefixComboBox As ComboBox
    Friend WithEvents GeneratorGroupBox As GroupBox
    Friend WithEvents R1GroupBox As GroupBox
    Friend WithEvents C1GroupBox As GroupBox
    Friend WithEvents C2GroupBox As GroupBox
    Friend WithEvents L1GroupBox As GroupBox
End Class

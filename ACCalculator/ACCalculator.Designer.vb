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
        Me.Rgen = New System.Windows.Forms.ComboBox()
        Me.R1ComboBox = New System.Windows.Forms.ComboBox()
        Me.C1ComboBox = New System.Windows.Forms.ComboBox()
        Me.C2ComboBox = New System.Windows.Forms.ComboBox()
        Me.L1ComboBox = New System.Windows.Forms.ComboBox()
        Me.RWinding = New System.Windows.Forms.TextBox()
        Me.RadioButtonRect = New System.Windows.Forms.RadioButton()
        Me.RadioButtonPolar = New System.Windows.Forms.RadioButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ResultsListBox = New System.Windows.Forms.ListBox()
        Me.CalculateButton = New System.Windows.Forms.Button()
        Me.ClearButton = New System.Windows.Forms.Button()
        Me.CloseButton = New System.Windows.Forms.Button()
        CType(Me.SourceVoltageTrackBar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'SourceVoltageTrackBar
        '
        Me.SourceVoltageTrackBar.Location = New System.Drawing.Point(9, 235)
        Me.SourceVoltageTrackBar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.SourceVoltageTrackBar.Name = "SourceVoltageTrackBar"
        Me.SourceVoltageTrackBar.Size = New System.Drawing.Size(91, 45)
        Me.SourceVoltageTrackBar.TabIndex = 0
        Me.SourceVoltageTrackBar.TickFrequency = 10
        '
        'FrequencyTextBox
        '
        Me.FrequencyTextBox.Location = New System.Drawing.Point(9, 285)
        Me.FrequencyTextBox.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.FrequencyTextBox.Name = "FrequencyTextBox"
        Me.FrequencyTextBox.Size = New System.Drawing.Size(92, 20)
        Me.FrequencyTextBox.TabIndex = 1
        '
        'Rgen
        '
        Me.Rgen.FormattingEnabled = True
        Me.Rgen.Location = New System.Drawing.Point(9, 308)
        Me.Rgen.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Rgen.Name = "Rgen"
        Me.Rgen.Size = New System.Drawing.Size(92, 21)
        Me.Rgen.TabIndex = 2
        '
        'R1ComboBox
        '
        Me.R1ComboBox.FormattingEnabled = True
        Me.R1ComboBox.Location = New System.Drawing.Point(9, 96)
        Me.R1ComboBox.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.R1ComboBox.Name = "R1ComboBox"
        Me.R1ComboBox.Size = New System.Drawing.Size(92, 21)
        Me.R1ComboBox.TabIndex = 3
        '
        'C1ComboBox
        '
        Me.C1ComboBox.FormattingEnabled = True
        Me.C1ComboBox.Location = New System.Drawing.Point(150, 96)
        Me.C1ComboBox.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.C1ComboBox.Name = "C1ComboBox"
        Me.C1ComboBox.Size = New System.Drawing.Size(92, 21)
        Me.C1ComboBox.TabIndex = 4
        '
        'C2ComboBox
        '
        Me.C2ComboBox.FormattingEnabled = True
        Me.C2ComboBox.Location = New System.Drawing.Point(274, 153)
        Me.C2ComboBox.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.C2ComboBox.Name = "C2ComboBox"
        Me.C2ComboBox.Size = New System.Drawing.Size(92, 21)
        Me.C2ComboBox.TabIndex = 5
        '
        'L1ComboBox
        '
        Me.L1ComboBox.FormattingEnabled = True
        Me.L1ComboBox.Location = New System.Drawing.Point(378, 153)
        Me.L1ComboBox.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.L1ComboBox.Name = "L1ComboBox"
        Me.L1ComboBox.Size = New System.Drawing.Size(92, 21)
        Me.L1ComboBox.TabIndex = 6
        '
        'RWinding
        '
        Me.RWinding.Location = New System.Drawing.Point(378, 177)
        Me.RWinding.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.RWinding.Name = "RWinding"
        Me.RWinding.Size = New System.Drawing.Size(92, 20)
        Me.RWinding.TabIndex = 7
        '
        'RadioButtonRect
        '
        Me.RadioButtonRect.AutoSize = True
        Me.RadioButtonRect.Location = New System.Drawing.Point(4, 17)
        Me.RadioButtonRect.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.RadioButtonRect.Name = "RadioButtonRect"
        Me.RadioButtonRect.Size = New System.Drawing.Size(83, 17)
        Me.RadioButtonRect.TabIndex = 8
        Me.RadioButtonRect.TabStop = True
        Me.RadioButtonRect.Text = "Rectangular"
        Me.RadioButtonRect.UseVisualStyleBackColor = True
        '
        'RadioButtonPolar
        '
        Me.RadioButtonPolar.AutoSize = True
        Me.RadioButtonPolar.Location = New System.Drawing.Point(4, 39)
        Me.RadioButtonPolar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.RadioButtonPolar.Name = "RadioButtonPolar"
        Me.RadioButtonPolar.Size = New System.Drawing.Size(49, 17)
        Me.RadioButtonPolar.TabIndex = 9
        Me.RadioButtonPolar.TabStop = True
        Me.RadioButtonPolar.Text = "Polar"
        Me.RadioButtonPolar.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.RadioButtonRect)
        Me.GroupBox1.Controls.Add(Me.RadioButtonPolar)
        Me.GroupBox1.Location = New System.Drawing.Point(274, 235)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Size = New System.Drawing.Size(91, 68)
        Me.GroupBox1.TabIndex = 10
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'ResultsListBox
        '
        Me.ResultsListBox.FormattingEnabled = True
        Me.ResultsListBox.Location = New System.Drawing.Point(379, 235)
        Me.ResultsListBox.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ResultsListBox.Name = "ResultsListBox"
        Me.ResultsListBox.Size = New System.Drawing.Size(91, 69)
        Me.ResultsListBox.TabIndex = 11
        '
        'CalculateButton
        '
        Me.CalculateButton.Location = New System.Drawing.Point(283, 331)
        Me.CalculateButton.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.CalculateButton.Name = "CalculateButton"
        Me.CalculateButton.Size = New System.Drawing.Size(91, 19)
        Me.CalculateButton.TabIndex = 12
        Me.CalculateButton.Text = "Calculate"
        Me.CalculateButton.UseVisualStyleBackColor = True
        '
        'ClearButton
        '
        Me.ClearButton.Location = New System.Drawing.Point(378, 331)
        Me.ClearButton.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ClearButton.Name = "ClearButton"
        Me.ClearButton.Size = New System.Drawing.Size(91, 19)
        Me.ClearButton.TabIndex = 13
        Me.ClearButton.Text = "Clear"
        Me.ClearButton.UseVisualStyleBackColor = True
        '
        'CloseButton
        '
        Me.CloseButton.Location = New System.Drawing.Point(473, 331)
        Me.CloseButton.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(91, 19)
        Me.CloseButton.TabIndex = 14
        Me.CloseButton.Text = "Close"
        Me.CloseButton.UseVisualStyleBackColor = True
        '
        'ACCalculator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(638, 389)
        Me.Controls.Add(Me.CloseButton)
        Me.Controls.Add(Me.ClearButton)
        Me.Controls.Add(Me.CalculateButton)
        Me.Controls.Add(Me.ResultsListBox)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.RWinding)
        Me.Controls.Add(Me.L1ComboBox)
        Me.Controls.Add(Me.C2ComboBox)
        Me.Controls.Add(Me.C1ComboBox)
        Me.Controls.Add(Me.R1ComboBox)
        Me.Controls.Add(Me.Rgen)
        Me.Controls.Add(Me.FrequencyTextBox)
        Me.Controls.Add(Me.SourceVoltageTrackBar)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "ACCalculator"
        Me.Text = "Form1"
        CType(Me.SourceVoltageTrackBar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents SourceVoltageTrackBar As TrackBar
    Friend WithEvents FrequencyTextBox As TextBox
    Friend WithEvents Rgen As ComboBox
    Friend WithEvents R1ComboBox As ComboBox
    Friend WithEvents C1ComboBox As ComboBox
    Friend WithEvents C2ComboBox As ComboBox
    Friend WithEvents L1ComboBox As ComboBox
    Friend WithEvents RWinding As TextBox
    Friend WithEvents RadioButtonRect As RadioButton
    Friend WithEvents RadioButtonPolar As RadioButton
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents ResultsListBox As ListBox
    Friend WithEvents CalculateButton As Button
    Friend WithEvents ClearButton As Button
    Friend WithEvents CloseButton As Button
End Class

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
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.CalculateButton = New System.Windows.Forms.Button()
        Me.ClearButton = New System.Windows.Forms.Button()
        Me.CloseButton = New System.Windows.Forms.Button()
        CType(Me.SourceVoltageTrackBar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'SourceVoltageTrackBar
        '
        Me.SourceVoltageTrackBar.Location = New System.Drawing.Point(12, 289)
        Me.SourceVoltageTrackBar.Name = "SourceVoltageTrackBar"
        Me.SourceVoltageTrackBar.Size = New System.Drawing.Size(121, 56)
        Me.SourceVoltageTrackBar.TabIndex = 0
        Me.SourceVoltageTrackBar.TickFrequency = 10
        '
        'FrequencyTextBox
        '
        Me.FrequencyTextBox.Location = New System.Drawing.Point(12, 351)
        Me.FrequencyTextBox.Name = "FrequencyTextBox"
        Me.FrequencyTextBox.Size = New System.Drawing.Size(121, 22)
        Me.FrequencyTextBox.TabIndex = 1
        '
        'Rgen
        '
        Me.Rgen.FormattingEnabled = True
        Me.Rgen.Location = New System.Drawing.Point(12, 379)
        Me.Rgen.Name = "Rgen"
        Me.Rgen.Size = New System.Drawing.Size(121, 24)
        Me.Rgen.TabIndex = 2
        '
        'R1ComboBox
        '
        Me.R1ComboBox.FormattingEnabled = True
        Me.R1ComboBox.Location = New System.Drawing.Point(12, 118)
        Me.R1ComboBox.Name = "R1ComboBox"
        Me.R1ComboBox.Size = New System.Drawing.Size(121, 24)
        Me.R1ComboBox.TabIndex = 3
        '
        'C1ComboBox
        '
        Me.C1ComboBox.FormattingEnabled = True
        Me.C1ComboBox.Location = New System.Drawing.Point(200, 118)
        Me.C1ComboBox.Name = "C1ComboBox"
        Me.C1ComboBox.Size = New System.Drawing.Size(121, 24)
        Me.C1ComboBox.TabIndex = 4
        '
        'C2ComboBox
        '
        Me.C2ComboBox.FormattingEnabled = True
        Me.C2ComboBox.Location = New System.Drawing.Point(365, 188)
        Me.C2ComboBox.Name = "C2ComboBox"
        Me.C2ComboBox.Size = New System.Drawing.Size(121, 24)
        Me.C2ComboBox.TabIndex = 5
        '
        'L1ComboBox
        '
        Me.L1ComboBox.FormattingEnabled = True
        Me.L1ComboBox.Location = New System.Drawing.Point(504, 188)
        Me.L1ComboBox.Name = "L1ComboBox"
        Me.L1ComboBox.Size = New System.Drawing.Size(121, 24)
        Me.L1ComboBox.TabIndex = 6
        '
        'RWinding
        '
        Me.RWinding.Location = New System.Drawing.Point(504, 218)
        Me.RWinding.Name = "RWinding"
        Me.RWinding.Size = New System.Drawing.Size(121, 22)
        Me.RWinding.TabIndex = 7
        '
        'RadioButtonRect
        '
        Me.RadioButtonRect.AutoSize = True
        Me.RadioButtonRect.Location = New System.Drawing.Point(6, 21)
        Me.RadioButtonRect.Name = "RadioButtonRect"
        Me.RadioButtonRect.Size = New System.Drawing.Size(101, 20)
        Me.RadioButtonRect.TabIndex = 8
        Me.RadioButtonRect.TabStop = True
        Me.RadioButtonRect.Text = "Rectangular"
        Me.RadioButtonRect.UseVisualStyleBackColor = True
        '
        'RadioButtonPolar
        '
        Me.RadioButtonPolar.AutoSize = True
        Me.RadioButtonPolar.Location = New System.Drawing.Point(6, 48)
        Me.RadioButtonPolar.Name = "RadioButtonPolar"
        Me.RadioButtonPolar.Size = New System.Drawing.Size(60, 20)
        Me.RadioButtonPolar.TabIndex = 9
        Me.RadioButtonPolar.TabStop = True
        Me.RadioButtonPolar.Text = "Polar"
        Me.RadioButtonPolar.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.RadioButtonRect)
        Me.GroupBox1.Controls.Add(Me.RadioButtonPolar)
        Me.GroupBox1.Location = New System.Drawing.Point(365, 289)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(121, 84)
        Me.GroupBox1.TabIndex = 10
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'ListBox1
        '
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.ItemHeight = 16
        Me.ListBox1.Location = New System.Drawing.Point(505, 289)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(120, 84)
        Me.ListBox1.TabIndex = 11
        '
        'CalculateButton
        '
        Me.CalculateButton.Location = New System.Drawing.Point(386, 420)
        Me.CalculateButton.Name = "CalculateButton"
        Me.CalculateButton.Size = New System.Drawing.Size(75, 23)
        Me.CalculateButton.TabIndex = 12
        Me.CalculateButton.Text = "Calculate"
        Me.CalculateButton.UseVisualStyleBackColor = True
        '
        'ClearButton
        '
        Me.ClearButton.Location = New System.Drawing.Point(467, 420)
        Me.ClearButton.Name = "ClearButton"
        Me.ClearButton.Size = New System.Drawing.Size(75, 23)
        Me.ClearButton.TabIndex = 13
        Me.ClearButton.Text = "Clear"
        Me.ClearButton.UseVisualStyleBackColor = True
        '
        'CloseButton
        '
        Me.CloseButton.Location = New System.Drawing.Point(550, 420)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(75, 23)
        Me.CloseButton.TabIndex = 14
        Me.CloseButton.Text = "Close"
        Me.CloseButton.UseVisualStyleBackColor = True
        '
        'ACCalculator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(850, 479)
        Me.Controls.Add(Me.CloseButton)
        Me.Controls.Add(Me.ClearButton)
        Me.Controls.Add(Me.CalculateButton)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.RWinding)
        Me.Controls.Add(Me.L1ComboBox)
        Me.Controls.Add(Me.C2ComboBox)
        Me.Controls.Add(Me.C1ComboBox)
        Me.Controls.Add(Me.R1ComboBox)
        Me.Controls.Add(Me.Rgen)
        Me.Controls.Add(Me.FrequencyTextBox)
        Me.Controls.Add(Me.SourceVoltageTrackBar)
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
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents CalculateButton As Button
    Friend WithEvents ClearButton As Button
    Friend WithEvents CloseButton As Button
End Class

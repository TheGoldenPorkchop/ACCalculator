'Angel Nava
'Spring 2025
'RCET2265
'SayMyName
'https://github.com/TheGoldenPorkchop/SayMyName
Option Strict On
Option Explicit On

Public Class ACCalculator

    Private Sub ACCalculator_Load(sender As Object, e As EventArgs) Handles Me.Load

        'Load Combo Boxes
        RgenComboBox.Items.Add("50Ω")
        RgenComboBox.Items.Add("400Ω")

        R1ComboBox.Items.Add("1")
        R1ComboBox.Items.Add("2.2")
        R1ComboBox.Items.Add("4.7")
        R1ComboBox.Items.Add("10")
        R1ComboBox.Items.Add("22")
        R1ComboBox.Items.Add("47")
        R1ComboBox.Items.Add("100")

        R1PrefixComboBox.Items.Add("Ω")
        R1PrefixComboBox.Items.Add("KΩ")
        R1PrefixComboBox.Items.Add("MΩ")


        C1ComboBox.Items.Add("1")
        C1ComboBox.Items.Add("2.2")
        C1ComboBox.Items.Add("4.7")
        C1ComboBox.Items.Add("10")
        C1ComboBox.Items.Add("22")
        C1ComboBox.Items.Add("47")
        C1ComboBox.Items.Add("100")

        C1PrefixComboBox.Items.Add("µF")
        C1PrefixComboBox.Items.Add("pF")

        C2ComboBox.Items.Add("1")
        C2ComboBox.Items.Add("2.2")
        C2ComboBox.Items.Add("4.7")
        C2ComboBox.Items.Add("10")
        C2ComboBox.Items.Add("22")
        C2ComboBox.Items.Add("47")
        C2ComboBox.Items.Add("100")

        C2PrefixComboBox.Items.Add("µF")
        C2PrefixComboBox.Items.Add("pF")

        L1ComboBox.Items.Add("1")
        L1ComboBox.Items.Add("2.2")
        L1ComboBox.Items.Add("4.7")
        L1ComboBox.Items.Add("10")
        L1ComboBox.Items.Add("22")
        L1ComboBox.Items.Add("47")
        L1ComboBox.Items.Add("100")

        L1PrefixComboBox.Items.Add("mF")
        L1PrefixComboBox.Items.Add("µF")

        'Default Combo Boxes
        RgenComboBox.SelectedIndex = 0
        R1ComboBox.SelectedIndex = 0
        R1PrefixComboBox.SelectedIndex = 0
        C1ComboBox.SelectedIndex = 0
        C1PrefixComboBox.SelectedIndex = 0
        C2ComboBox.SelectedIndex = 0
        C2PrefixComboBox.SelectedIndex = 0
        L1ComboBox.SelectedIndex = 0
        L1PrefixComboBox.SelectedIndex = 0


    End Sub

    Private Function SeperateNumberFromSymbol(Value As String) As Decimal
        Dim Rgen As String()
        Rgen = Split(Value, "Ω")
        Dim Number As Decimal = CDec(Rgen(0))
        Return Number
    End Function

    Private Function SeperateCPrefixFromSymbol(Value As String) As String
        Dim C As String()
        C = Split(Value, "F")
        Dim prefix As String = C(0)
        Return prefix
    End Function

    Private Function SeperateLPrefixFromSymbol(Value As String) As String
        Dim L As String()
        L = Split(Value, "L")
        Dim prefix As String = L(0)
        Return prefix
    End Function

    Private Function SeperateMagnitudePrefixFromAngle(Value As String) As String
        Dim L As String()
        L = Split(Value, "Ω∠")
        Dim magnitude As String = L(0)
        Return magnitude
    End Function

    Private Function SeperateThetaPrefixFromAngle(Value As String) As String
        Dim L As String()
        L = Split(Value, "Ω∠")
        Dim theta As String = L(1)
        Return theta
    End Function

    Private Function EngineeringNotation(Value As String) As String
        Dim Answer As String()
        Answer = Split(Value, "E")
        Dim Mantissa As Decimal = CDec(Answer(0))
        Dim exponentValue As Decimal = CDec(Answer(1))
        Dim Prefix As String = ""

        Do Until exponentValue Mod 3 = 0
            Mantissa = Mantissa * 10
            exponentValue = exponentValue - 1
        Loop

        If exponentValue / 3 = -4 Then
            Prefix = CStr(Mantissa) + "p"
        ElseIf exponentValue / 3 = -3 Then
            Prefix = CStr(Mantissa) + "n"
        ElseIf exponentValue / 3 = -2 Then
            Prefix = CStr(Mantissa) + "µ"
        ElseIf exponentValue / 3 = -1 Then
            Prefix = CStr(Mantissa) + "m"
        ElseIf exponentValue / 3 = 0 Then
            Prefix = CStr(Mantissa) + ""
        ElseIf exponentValue / 3 = 1 Then
            Prefix = CStr(Mantissa) + "K"
        ElseIf exponentValue / 3 = 2 Then
            Prefix = CStr(Mantissa) + "M"
        ElseIf exponentValue / 3 = 3 Then
            Prefix = CStr(Mantissa) + "G"
        ElseIf exponentValue / 3 = 4 Then
            Prefix = CStr(Mantissa) + "T"
        Else
            Prefix = CStr(Mantissa) + "?"
        End If

        Return Prefix
    End Function

    Private Function ReadPrefix(Prefix As String) As Integer
        Dim exponentValue As Integer
        If Prefix = "p" Then
            exponentValue = -12
        ElseIf Prefix = "n" Then
            exponentValue = -9
        ElseIf Prefix = "µ" Then
            exponentValue = -6
        ElseIf Prefix = "m" Then
            exponentValue = -3
        ElseIf Prefix = "" Then
            exponentValue = 0
        ElseIf Prefix = "K" Then
            exponentValue = 3
        ElseIf Prefix = "M" Then
            exponentValue = 6
        ElseIf Prefix = "G" Then
            exponentValue = 9
        ElseIf Prefix = "T" Then
            exponentValue = 12
        Else
            exponentValue = 1
        End If

        Return exponentValue
    End Function

    Private Function UserInputIsValid() As Boolean
        Dim valid As Boolean = True
        Dim message As String = ""

        If FrequencyTextBox.Text = "" Then
            valid = False
            message &= "The Frequency is required" & vbNewLine
            FrequencyTextBox.Focus()
        Else
            If IsNumeric(FrequencyTextBox.Text) = False Then
                valid = False
                message &= "The Frequency Input is not a number" & vbNewLine
                FrequencyTextBox.Focus()
            Else
                If CInt(FrequencyTextBox.Text) < 0 Then
                    valid = False
                    message &= "The Frequency must be greater than 0" & vbNewLine
                    FrequencyTextBox.Focus()
                End If
                If CInt(FrequencyTextBox.Text) > 1000000 Then
                    valid = False
                    message &= "The Frequency cannot be greater than 1000000" & vbNewLine
                    FrequencyTextBox.Focus()
                End If
            End If
        End If

        If RWindingTextBox.Text = "" Then
            valid = False
            message &= "The RWinding is required" & vbNewLine
            RWindingTextBox.Focus()
        Else
            If IsNumeric(RWindingTextBox.Text) = False Then
                valid = False
                message &= "The RWinding Input is not a number" & vbNewLine
                RWindingTextBox.Focus()
            Else
                If CInt(RWindingTextBox.Text) < 0 Then
                    valid = False
                    message &= "The RWinding must be greater than 0" & vbNewLine
                    RWindingTextBox.Focus()
                End If
                If CInt(RWindingTextBox.Text) > 1000 Then
                    valid = False
                    message &= "The RWinding cannot be greater than 1000" & vbNewLine
                    RWindingTextBox.Focus()
                End If
            End If
        End If

        If valid = False Then
            MsgBox(message)
        End If

        Return valid
    End Function

    Private Function CalculateCurrent(Voltage As Decimal, Resistance As Decimal) As Decimal
        Dim Current As Decimal
        Current = Voltage / Resistance
        Return Current
    End Function

    Private Function CalculateXCPolar(C As Decimal, Prefix As String, F As Decimal) As String
        Dim exponentValue As Integer
        Dim capacitance As Decimal
        Dim XC As Decimal
        Dim output As String

        exponentValue = CInt(ReadPrefix(Prefix))
        capacitance = CDec(C * (10 ^ exponentValue))

        XC = CDec((2 * System.Math.PI) * F * capacitance)
        XC = 1 / XC

        output = CStr(XC) + "Ω∠" + "-90"
        Return output
    End Function

    Private Function CalculateXLPolar(L As Decimal, Prefix As String, F As Decimal) As String
        Dim exponentValue As Integer
        Dim inductance As Decimal
        Dim XL As Decimal
        Dim output As String

        exponentValue = CInt(ReadPrefix(Prefix))
        inductance = CDec(L * (10 ^ exponentValue))

        XL = CDec((2 * System.Math.PI) * F * inductance)

        output = CStr(XL) + "Ω∠" + "90"
        Return output
    End Function

    Private Function CalculateZLPolar(XL As Decimal, R As Decimal) As String
        Dim ZL As String
        Dim magnitude As Decimal
        Dim theta As Decimal

        magnitude = CDec(System.Math.Sqrt(R ^ 2 + XL ^ 2))
        theta = CDec(System.Math.Atan((180 / System.Math.PI) * (XL / R)))

        ZL = CStr(magnitude) + "Ω∠" + CStr(theta)
        Return ZL
    End Function


    Private Function CalculateZParellel(XC1 As Decimal, XL1 As Decimal, XLPhase As Decimal) As Decimal
        Dim invXC1 As Decimal


    End Function


    'Event Handlers--------------------------------------------------------------------------------------------------

    Private Sub CloseButton_Click(sender As Object, e As EventArgs) Handles CloseButton.Click
        Me.Close()

    End Sub



    Private Sub CalculateButton_Click(sender As Object, e As EventArgs) Handles CalculateButton.Click
        If UserInputIsValid() Then
            'ResultsListBox.Items.Add("Total Impedance")

            'Dim GeneratorCurrent As Decimal
            'GeneratorCurrent = CalculateCurrent(CDec(SourceVoltageTrackBar.Value), CDec(SeperateNumberFromSymbol((RgenComboBox.Text))))
            'ResultsListBox.Items.Add("Source Current" + EngineeringNotation(CDec(GeneratorCurrent).ToString("0.0000E+00")) + "A")

            ResultsListBox.Items.Add("R1: " + R1ComboBox.Text + R1PrefixComboBox.Text)
            ResultsListBox.Items.Add("C1: " + C1ComboBox.Text + C1PrefixComboBox.Text)
            ResultsListBox.Items.Add("C2: " + C2ComboBox.Text + C2PrefixComboBox.Text)
            ResultsListBox.Items.Add("L1: " + L1ComboBox.Text + L1PrefixComboBox.Text)

            Dim XC1 As String
            Dim XC1Magnitude As String
            Dim XC1Theta As String
            XC1 = CStr(CalculateXCPolar(CDec(C1ComboBox.Text), SeperateCPrefixFromSymbol(C1PrefixComboBox.Text), CDec(FrequencyTextBox.Text)))
            XC1Magnitude = SeperateMagnitudePrefixFromAngle(XC1)
            XC1Theta = SeperateThetaPrefixFromAngle(XC1)
            ResultsListBox.Items.Add("XC1: " + EngineeringNotation(CDec(XC1Magnitude).ToString("0.0000E+00")) + "Ω∠" + XC1Theta + "°")

            Dim XC2 As String
            Dim XC2Magnitude As String
            Dim XC2Theta As String
            XC2 = CStr(CalculateXCPolar(CDec(C2ComboBox.Text), SeperateCPrefixFromSymbol(C2PrefixComboBox.Text), CDec(FrequencyTextBox.Text)))
            XC2Magnitude = SeperateMagnitudePrefixFromAngle(XC2)
            XC2Theta = SeperateThetaPrefixFromAngle(XC2)
            ResultsListBox.Items.Add("XC2: " + EngineeringNotation(CDec(XC2Magnitude).ToString("0.0000E+00")) + "Ω∠" + XC2Theta + "°")

            Dim XL1 As String
            Dim XL1Magnitude As String
            Dim XL1Theta As String
            XL1 = CStr(CalculateXLPolar(CDec(L1ComboBox.Text), SeperateCPrefixFromSymbol(L1PrefixComboBox.Text), CDec(FrequencyTextBox.Text)))
            XL1Magnitude = SeperateMagnitudePrefixFromAngle(XL1)
            XL1Theta = SeperateThetaPrefixFromAngle(XL1)
            ResultsListBox.Items.Add("XL1: " + EngineeringNotation(CDec(XL1Magnitude).ToString("0.0000E+00")) + "Ω∠" + XL1Theta + "°")

            Dim ZL1 As String
            ZL1 = CStr(CalculateZLPolar(CDec(XL1Magnitude), CDec(RWindingTextBox.Text)))
            ResultsListBox.Items.Add("ZL1: " + ZL1 + "°")

            '    ResultsListBox.Items.Add("Impedance of L1")
            '    ResultsListBox.Items.Add("Impedance of the parallel combo of C2 and L1 (ZEQ)")
            '    ResultsListBox.Items.Add("Voltage across VRgen")
            '    ResultsListBox.Items.Add("VR1")
            '    ResultsListBox.Items.Add("VC1")
            '    ResultsListBox.Items.Add("VC2")
            '    ResultsListBox.Items.Add("VL1")
            '    ResultsListBox.Items.Add("IRgen")
            '    ResultsListBox.Items.Add("IR1")
            '    ResultsListBox.Items.Add("IC1")
            '    ResultsListBox.Items.Add("IC2")
            '    ResultsListBox.Items.Add("IL1")
            '    ResultsListBox.Items.Add("Real Power (P) Watts")
            '    ResultsListBox.Items.Add("Reactive power (Q) VARS")
            '    ResultsListBox.Items.Add("Apparent Power (S) VA")
            '
            'ResultsListBox.Items.Add(R1ComboBox.Text)

            'ResultsListBox.Items.Add("Joel")
        End If

    End Sub

    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click
        ResultsListBox.Items.Clear()
    End Sub

    Private Sub FrequencyTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles FrequencyTextBox.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
End Class

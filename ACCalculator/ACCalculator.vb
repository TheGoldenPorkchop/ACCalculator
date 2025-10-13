Option Strict On
Option Explicit On
'Angel Nava
'Spring 2025
'RCET
'ACCalculator
'https://github.com/TheGoldenPorkchop/ACCalculator
Imports System.Data.SqlTypes
Imports System.Runtime.Remoting.Messaging
Imports System.Xml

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

    Private Function SeperateMagnitudePrefixFromΩAngle(Value As String) As String
        Dim L As String()
        L = Split(Value, "Ω∠")
        Dim magnitude As String = L(0)
        Return magnitude
    End Function

    Private Function SeperateMagnitudePrefixFromAAngle(Value As String) As String
        Dim L As String()
        L = Split(Value, "A∠")
        Dim magnitude As String = L(0)
        Return magnitude
    End Function

    Private Function SeperateMagnitudePrefixFromVAngle(Value As String) As String
        Dim L As String()
        L = Split(Value, "V∠")
        Dim magnitude As String = L(0)
        Return magnitude
    End Function

    Private Function SeperateThetaPrefixFromΩAngle(Value As String) As String
        Dim L As String()
        L = Split(Value, "Ω∠")
        Dim theta As String = L(1)
        Return theta
    End Function

    Private Function SeperateThetaPrefixFromAAngle(Value As String) As String
        Dim L As String()
        L = Split(Value, "A∠")
        Dim theta As String = L(1)
        Return theta
    End Function

    Private Function SeperateThetaPrefixFromVAngle(Value As String) As String
        Dim L As String()
        L = Split(Value, "V∠")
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

    Private Function EngNotationPrefix(Value As String) As String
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
            Prefix = "p"
        ElseIf exponentValue / 3 = -3 Then
            Prefix = "n"
        ElseIf exponentValue / 3 = -2 Then
            Prefix = "µ"
        ElseIf exponentValue / 3 = -1 Then
            Prefix = "m"
        ElseIf exponentValue / 3 = 0 Then
            Prefix = ""
        ElseIf exponentValue / 3 = 1 Then
            Prefix = "K"
        ElseIf exponentValue / 3 = 2 Then
            Prefix = "M"
        ElseIf exponentValue / 3 = 3 Then
            Prefix = "G"
        ElseIf exponentValue / 3 = 4 Then
            Prefix = "T"
        Else
            Prefix = "?"
        End If

        Return Prefix
    End Function

    Private Function EngNotationMantissa(Value As String) As String
        Dim Answer As String()
        Answer = Split(Value, "E")
        Dim Mantissa As Decimal = CDec(Answer(0))
        Dim exponentValue As Decimal = CDec(Answer(1))
        Dim Prefix As String = ""

        Do Until exponentValue Mod 3 = 0
            Mantissa = Mantissa * 10
            exponentValue = exponentValue - 1
        Loop

        Prefix = CStr(Mantissa)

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

    Private Function CalculateR1(R As Decimal, Prefix As String) As Decimal
        Dim exponentValue As Integer
        Dim Resistance As Decimal

        exponentValue = CInt(ReadPrefix(Prefix))
        Resistance = CDec(R * (10 ^ exponentValue))

        Return Resistance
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
        theta = CDec(System.Math.Atan(XL / R))
        theta = CDec(theta * (180 / System.Math.PI))

        ZL = CStr(magnitude) + "Ω∠" + CStr(theta)
        Return ZL
    End Function


    Private Function CalculateZParellel(XC1 As Decimal, XL1 As Decimal, XL1Theta As Decimal) As String
        Dim invXC1 As Decimal
        Dim invXL1 As Decimal
        Dim invXL1Theta As Decimal

        Dim JXC As Decimal
        Dim RXL As Decimal
        Dim JXL As Decimal

        Dim JTotal As Decimal
        Dim premagnitude As Decimal
        Dim pretheta As Decimal

        Dim magnitude As Decimal
        Dim theta As Decimal
        Dim output As String

        invXC1 = 1 / XC1
        invXL1 = 1 / XL1
        invXL1Theta = XL1Theta - (2 * XL1Theta)


        JXC = CDec(invXC1 * System.Math.Sin(90 / (180 / System.Math.PI)))
        JXL = CDec(invXL1 * System.Math.Sin(invXL1Theta / (180 / System.Math.PI)))
        RXL = CDec(invXL1 * System.Math.Cos(invXL1Theta / (180 / System.Math.PI)))

        JTotal = JXC + JXL
        premagnitude = CDec(System.Math.Sqrt(RXL ^ 2 + JTotal ^ 2))
        pretheta = CDec(System.Math.Atan(JTotal / RXL))
        pretheta = CDec(pretheta * (180 / System.Math.PI))

        magnitude = 1 / premagnitude
        theta = pretheta - (2 * pretheta)
        output = CStr(magnitude) + "Ω∠" + CStr(theta)
        Return output
    End Function

    Private Function CalculateTotalImpedance(Rgen As Decimal, R1 As Decimal, XC1 As Decimal, ZParMagnitude As Decimal, ZParTheta As Decimal) As String
        Dim real As Decimal
        Dim imaginary As Decimal

        Dim RZPar As Decimal
        Dim JZPar As Decimal

        Dim magnitude As Decimal
        Dim theta As Decimal

        Dim output As String

        JZPar = CDec(ZParMagnitude * System.Math.Sin(ZParTheta / (180 / System.Math.PI)))
        RZPar = CDec(ZParMagnitude * System.Math.Cos(ZParTheta / (180 / System.Math.PI)))

        real = Rgen + R1 + RZPar
        imaginary = JZPar - XC1

        magnitude = CDec(System.Math.Sqrt(real ^ 2 + imaginary ^ 2))
        theta = CDec(System.Math.Atan(imaginary / real))
        theta = CDec(theta * (180 / System.Math.PI))

        output = CStr(magnitude) + "Ω∠" + CStr(theta)
        Return output
    End Function

    Private Function CalculateSourceCurrent(Vgen As Decimal, ZTotalMagnitude As Decimal, ZTotalTheta As Decimal) As String
        Dim magnitude As Decimal
        Dim theta As Decimal
        Dim output As String

        theta = ZTotalTheta - (2 * ZTotalTheta)

        magnitude = Vgen / ZTotalMagnitude

        output = CStr(magnitude) + "A∠" + CStr(theta)
        Return output
    End Function

    Private Function CalculateVoltage(IMagnitude As Decimal, ITheta As Decimal, ZMagnitude As Decimal, ZTheta As Decimal) As String
        Dim magnitude As Decimal
        Dim theta As Decimal
        Dim Output As String

        magnitude = IMagnitude * ZMagnitude
        theta = ITheta + ZTheta

        Output = CStr(magnitude) + "V∠" + CStr(theta)
        Return Output
    End Function

    Private Function CalculateCurrent(VMagnitude As Decimal, VTheta As Decimal, ZMagnitude As Decimal, ZTheta As Decimal) As String
        Dim magnitude As Decimal
        Dim theta As Decimal
        Dim Output As String

        magnitude = VMagnitude / ZMagnitude
        theta = VTheta - ZTheta

        Output = CStr(magnitude) + "A∠" + CStr(theta)
        Return Output
    End Function

    Private Function PolarToRectangular(Magnitude As Decimal, Theta As Decimal, symbol As String) As String
        Dim real As Decimal
        Dim imaginary As Decimal
        Dim output As String

        imaginary = CDec(Magnitude * System.Math.Sin(Theta / (180 / System.Math.PI)))
        real = CDec(Magnitude * System.Math.Cos(Theta / (180 / System.Math.PI)))

        output = "j" + CStr(imaginary) + symbol + " + " + CStr(real) + symbol
        Return output
    End Function


    'Event Handlers--------------------------------------------------------------------------------------------------

    Private Sub CloseButton_Click(sender As Object, e As EventArgs) Handles CloseButton.Click
        Me.Close()
    End Sub



    Private Sub CalculateButton_Click(sender As Object, e As EventArgs) Handles CalculateButton.Click
        If UserInputIsValid() Then

            'CALCULATIONS
            Dim XC1 As String
            Dim XC1Magnitude As String
            Dim XC1Theta As String
            XC1 = CStr(CalculateXCPolar(CDec(C1ComboBox.Text), SeperateCPrefixFromSymbol(C1PrefixComboBox.Text), CDec(FrequencyTextBox.Text)))
            XC1Magnitude = SeperateMagnitudePrefixFromΩAngle(XC1)
            XC1Theta = SeperateThetaPrefixFromΩAngle(XC1)

            Dim XC2 As String
            Dim XC2Magnitude As String
            Dim XC2Theta As String
            XC2 = CStr(CalculateXCPolar(CDec(C2ComboBox.Text), SeperateCPrefixFromSymbol(C2PrefixComboBox.Text), CDec(FrequencyTextBox.Text)))
            XC2Magnitude = SeperateMagnitudePrefixFromΩAngle(XC2)
            XC2Theta = SeperateThetaPrefixFromΩAngle(XC2)

            Dim XL1 As String
            Dim XL1Magnitude As String
            Dim XL1Theta As String
            XL1 = CStr(CalculateXLPolar(CDec(L1ComboBox.Text), SeperateCPrefixFromSymbol(L1PrefixComboBox.Text), CDec(FrequencyTextBox.Text)))
            XL1Magnitude = SeperateMagnitudePrefixFromΩAngle(XL1)
            XL1Theta = SeperateThetaPrefixFromΩAngle(XL1)

            Dim ZL1 As String
            Dim ZL1Magnitude As String
            Dim ZL1Theta As String
            ZL1 = CStr(CalculateZLPolar(CDec(XL1Magnitude), CDec(RWindingTextBox.Text)))
            ZL1Magnitude = SeperateMagnitudePrefixFromΩAngle(ZL1)
            ZL1Theta = SeperateThetaPrefixFromΩAngle(ZL1)

            Dim ZPar As String
            Dim ZParMagnitude As String
            Dim ZParTheta As String
            ZPar = CStr(CalculateZParellel(CDec(XC2Magnitude), CDec(XL1Magnitude), CDec(XL1Theta)))
            ZParMagnitude = SeperateMagnitudePrefixFromΩAngle(ZPar)
            ZParTheta = SeperateThetaPrefixFromΩAngle(ZPar)

            Dim ZTotal As String
            Dim ZTotalMagnitude As String
            Dim ZTotalTheta As String
            Dim Rgen As Decimal
            Rgen = CDec(SeperateNumberFromSymbol(RgenComboBox.Text))
            ZTotal = CStr(CalculateTotalImpedance(Rgen, CDec(R1ComboBox.Text), CDec(XC1Magnitude), CDec(ZParMagnitude), CDec(ZParTheta)))
            ZTotalMagnitude = SeperateMagnitudePrefixFromΩAngle(ZTotal)
            ZTotalTheta = SeperateThetaPrefixFromΩAngle(ZTotal)

            Dim ISource As String
            Dim ISourceMagnitude As String
            Dim ISourceTheta As String
            ISource = CStr(CalculateSourceCurrent(CDec(SourceVoltageTrackBar.Value), CDec(ZTotalMagnitude), CDec(ZTotalTheta)))
            ISourceMagnitude = SeperateMagnitudePrefixFromAAngle(ISource)
            ISourceTheta = SeperateThetaPrefixFromAAngle(ISource)

            Dim VRgen As String
            Dim VRgenMagnitude As String
            Dim VRgenTheta As String
            VRgen = CStr(CalculateVoltage(CDec(ISourceMagnitude), CDec(ISourceTheta), Rgen, 0))
            VRgenMagnitude = SeperateMagnitudePrefixFromVAngle(VRgen)
            VRgenTheta = SeperateThetaPrefixFromVAngle(VRgen)

            Dim VR1 As String
            Dim VR1Magnitude As String
            Dim VR1Theta As String
            Dim R1 As Decimal
            R1 = CalculateR1(CDec(R1ComboBox.Text), SeperateCPrefixFromSymbol(R1PrefixComboBox.Text))
            VR1 = CStr(CalculateVoltage(CDec(ISourceMagnitude), CDec(ISourceTheta), R1, 0))
            VR1Magnitude = SeperateMagnitudePrefixFromVAngle(VR1)
            VR1Theta = SeperateThetaPrefixFromVAngle(VR1)

            Dim VC1 As String
            Dim VC1Magnitude As String
            Dim VC1Theta As String
            VC1 = CStr(CalculateVoltage(CDec(ISourceMagnitude), CDec(ISourceTheta), CDec(XC1Magnitude), CDec(XC1Theta)))
            VC1Magnitude = SeperateMagnitudePrefixFromVAngle(VC1)
            VC1Theta = SeperateThetaPrefixFromVAngle(VC1)

            Dim VC2 As String
            Dim VC2Magnitude As String
            Dim VC2Theta As String
            VC2 = CStr(CalculateVoltage(CDec(ISourceMagnitude), CDec(ISourceTheta), CDec(ZParMagnitude), CDec(ZParTheta)))
            VC2Magnitude = SeperateMagnitudePrefixFromVAngle(VC2)
            VC2Theta = SeperateThetaPrefixFromVAngle(VC2)

            Dim VL1 As String
            Dim VL1Magnitude As String
            Dim VL1Theta As String
            VL1 = CStr(CalculateVoltage(CDec(ISourceMagnitude), CDec(ISourceTheta), CDec(ZParMagnitude), CDec(ZParTheta)))
            VL1Magnitude = SeperateMagnitudePrefixFromVAngle(VL1)
            VL1Theta = SeperateThetaPrefixFromVAngle(VL1)

            Dim IRgen As String
            Dim IRgenMagnitude As String
            Dim IRgenTheta As String
            IRgen = CStr(CalculateCurrent(CDec(VRgenMagnitude), CDec(VRgenTheta), Rgen, 0))
            IRgenMagnitude = SeperateMagnitudePrefixFromAAngle(IRgen)
            IRgenTheta = SeperateThetaPrefixFromAAngle(IRgen)

            Dim IR1 As String
            Dim IR1Magnitude As String
            Dim IR1Theta As String
            IR1 = CStr(CalculateCurrent(CDec(VR1Magnitude), CDec(VR1Theta), R1, 0))
            IR1Magnitude = SeperateMagnitudePrefixFromAAngle(IR1)
            IR1Theta = SeperateThetaPrefixFromAAngle(IR1)

            Dim IC1 As String
            Dim IC1Magnitude As String
            Dim IC1Theta As String
            IC1 = CStr(CalculateCurrent(CDec(VC1Magnitude), CDec(VC1Theta), CDec(XC1Magnitude), CDec(XC1Theta)))
            IC1Magnitude = SeperateMagnitudePrefixFromAAngle(IC1)
            IC1Theta = SeperateThetaPrefixFromAAngle(IC1)

            Dim IC2 As String
            Dim IC2Magnitude As String
            Dim IC2Theta As String
            IC2 = CStr(CalculateCurrent(CDec(VC2Magnitude), CDec(VC2Theta), CDec(XC2Magnitude), CDec(XC2Theta)))
            IC2Magnitude = SeperateMagnitudePrefixFromAAngle(IC2)
            IC2Theta = SeperateThetaPrefixFromAAngle(IC2)

            Dim IL1 As String
            Dim IL1Magnitude As String
            Dim IL1Theta As String
            IL1 = CStr(CalculateCurrent(CDec(VL1Magnitude), CDec(VL1Theta), CDec(ZL1Magnitude), CDec(ZL1Theta)))
            IL1Magnitude = SeperateMagnitudePrefixFromAAngle(IL1)
            IL1Theta = SeperateThetaPrefixFromAAngle(IL1)

            'Displays ---------------------------------------------------------------------------------------------------------------------------------------------
            ResultsListBox.Items.Add("ZTotal: " + EngineeringNotation(CDec(ZTotalMagnitude).ToString("0.0000E+00")) + "Ω∠" + ZTotalTheta + "°")

                ResultsListBox.Items.Add("Source Current: " + EngineeringNotation(CDec(ISourceMagnitude).ToString("0.0000E+00")) + "A∠" + ISourceTheta + "°")

                ResultsListBox.Items.Add("R1: " + R1ComboBox.Text + R1PrefixComboBox.Text)
                ResultsListBox.Items.Add("C1: " + C1ComboBox.Text + C1PrefixComboBox.Text)
                ResultsListBox.Items.Add("C2: " + C2ComboBox.Text + C2PrefixComboBox.Text)
                ResultsListBox.Items.Add("L1: " + L1ComboBox.Text + L1PrefixComboBox.Text)

                ResultsListBox.Items.Add("XC1: " + EngineeringNotation(CDec(XC1Magnitude).ToString("0.0000E+00")) + "Ω∠" + XC1Theta + "°")
                ResultsListBox.Items.Add("XC2: " + EngineeringNotation(CDec(XC2Magnitude).ToString("0.0000E+00")) + "Ω∠" + XC2Theta + "°")
                ResultsListBox.Items.Add("XL1: " + EngineeringNotation(CDec(XL1Magnitude).ToString("0.0000E+00")) + "Ω∠" + XL1Theta + "°")
                ResultsListBox.Items.Add("ZL1: " + EngineeringNotation(CDec(ZL1Magnitude).ToString("0.0000E+00")) + "Ω∠" + ZL1Theta + "°")

                ResultsListBox.Items.Add("ZParellel: " + EngineeringNotation(CDec(ZParMagnitude).ToString("0.0000E+00")) + "Ω∠" + ZParTheta + "°")

                ResultsListBox.Items.Add("VRgen: " + EngineeringNotation(CDec(VRgenMagnitude).ToString("0.0000E+00")) + "V∠" + VRgenTheta + "°")
                ResultsListBox.Items.Add("VR1: " + EngineeringNotation(CDec(VR1Magnitude).ToString("0.0000E+00")) + "V∠" + VR1Theta + "°")
                ResultsListBox.Items.Add("VC1: " + EngineeringNotation(CDec(VC1Magnitude).ToString("0.0000E+00")) + "V∠" + VC1Theta + "°")
                ResultsListBox.Items.Add("VC2: " + EngineeringNotation(CDec(VC2Magnitude).ToString("0.0000E+00")) + "V∠" + VC2Theta + "°")
                ResultsListBox.Items.Add("VL1: " + EngineeringNotation(CDec(VL1Magnitude).ToString("0.0000E+00")) + "V∠" + VL1Theta + "°")

                ResultsListBox.Items.Add("IRgen: " + EngineeringNotation(CDec(IRgenMagnitude).ToString("0.0000E+00")) + "A∠" + IRgenTheta + "°")
                ResultsListBox.Items.Add("IR1: " + EngineeringNotation(CDec(IR1Magnitude).ToString("0.0000E+00")) + "A∠" + IR1Theta + "°")
                ResultsListBox.Items.Add("IC1: " + EngineeringNotation(CDec(IC1Magnitude).ToString("0.0000E+00")) + "A∠" + IC1Theta + "°")
                ResultsListBox.Items.Add("IC2: " + EngineeringNotation(CDec(IC2Magnitude).ToString("0.0000E+00")) + "A∠" + IC2Theta + "°")
            ResultsListBox.Items.Add("IL1: " + EngineeringNotation(CDec(IL1Magnitude).ToString("0.0000E+00")) + "A∠" + IL1Theta + "°")

            '    ResultsListBox.Items.Add("Real Power (P) Watts")
            '    ResultsListBox.Items.Add("Reactive power (Q) VARS")
            '    ResultsListBox.Items.Add("Apparent Power (S) VA")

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

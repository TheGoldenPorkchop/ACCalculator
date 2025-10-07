Public Class ACCalculator

    Private Function EngineeringNotation(Value As String)
        Dim Answer As String()
        Answer = Split(Value, "E")
        Dim Mantissa As Double = Answer(0)
        Dim ExponentValue As Double = Answer(1)
        Dim Prefix As String = ""

        Do Until ExponentValue Mod 3 = 0
            Mantissa = Mantissa * 10
            ExponentValue = ExponentValue - 1
        Loop

        If ExponentValue / 3 = -4 Then
            Prefix = CStr(Mantissa) + "p"
        ElseIf ExponentValue / 3 = -3 Then
            Prefix = CStr(Mantissa) + "n"
        ElseIf ExponentValue / 3 = -2 Then
            Prefix = CStr(Mantissa) + "μ"
        ElseIf ExponentValue / 3 = -1 Then
            Prefix = CStr(Mantissa) + "m"
        ElseIf ExponentValue / 3 = 0 Then
            Prefix = CStr(Mantissa) + ""
        ElseIf ExponentValue / 3 = 1 Then
            Prefix = CStr(Mantissa) + "K"
        ElseIf ExponentValue / 3 = 2 Then
            Prefix = CStr(Mantissa) + "M"
        ElseIf ExponentValue / 3 = 3 Then
            Prefix = CStr(Mantissa) + "G"
        ElseIf ExponentValue / 3 = 4 Then
            Prefix = CStr(Mantissa) + "T"
        Else
            Prefix = CStr(Mantissa) + "?"
        End If

        Return Prefix
    End Function




    'Event Handlers--------------------------------------------------------------------------------------------------
    Private Sub SourceVoltageTrackBar_Scroll(sender As Object, e As EventArgs) Handles SourceVoltageTrackBar.Scroll

    End Sub

    Private Sub CloseButton_Click(sender As Object, e As EventArgs) Handles CloseButton.Click
        Me.Close()

    End Sub

    Private Sub CalculateButton_Click(sender As Object, e As EventArgs) Handles CalculateButton.Click
        ResultsListBox.Items.Add("Grian")
        ResultsListBox.Items.Add("Gem")
        ResultsListBox.Items.Add("Jimmy")
        ResultsListBox.Items.Add(SourceVoltageTrackBar.Value)
        ResultsListBox.Items.Add("Joel")
    End Sub

    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click
        ResultsListBox.Items.Clear()
    End Sub
End Class

Public Class Form1
    Private Sub btnConvert_Click(sender As Object, e As EventArgs) Handles btnConvert.Click
        Dim temperature As Double = Convert.ToDouble(txtTemperature.Text)

        If rbCelsius.Checked Then
            Dim result As Double = (temperature * 9 / 5) + 32
            lblResult.Text = "Result: " & result.ToString() & " °C"
        ElseIf rbFahrenheit.Checked Then
            Dim result As Double = (temperature - 32) * 5 / 9
            lblResult.Text = "Result: " & result.ToString() & " °F"
        Else
            lblResult.Text = "Please select a conversion option."
        End If
    End Sub
End Class

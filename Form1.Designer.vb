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
        Me.lblResult = New System.Windows.Forms.Label()
        Me.btnConvert = New System.Windows.Forms.Button()
        Me.rbFahrenheit = New System.Windows.Forms.RadioButton()
        Me.rbCelsius = New System.Windows.Forms.RadioButton()
        Me.txtTemperature = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'lblResult
        '
        Me.lblResult.AutoSize = True
        Me.lblResult.Location = New System.Drawing.Point(21, 103)
        Me.lblResult.Name = "lblResult"
        Me.lblResult.Size = New System.Drawing.Size(37, 13)
        Me.lblResult.TabIndex = 8
        Me.lblResult.Text = "Result"
        '
        'btnConvert
        '
        Me.btnConvert.Location = New System.Drawing.Point(123, 73)
        Me.btnConvert.Name = "btnConvert"
        Me.btnConvert.Size = New System.Drawing.Size(75, 23)
        Me.btnConvert.TabIndex = 7
        Me.btnConvert.Text = "Convert"
        Me.btnConvert.UseVisualStyleBackColor = True
        '
        'rbFahrenheit
        '
        Me.rbFahrenheit.AutoSize = True
        Me.rbFahrenheit.Location = New System.Drawing.Point(167, 50)
        Me.rbFahrenheit.Name = "rbFahrenheit"
        Me.rbFahrenheit.Size = New System.Drawing.Size(123, 17)
        Me.rbFahrenheit.TabIndex = 5
        Me.rbFahrenheit.TabStop = True
        Me.rbFahrenheit.Text = "Celsius to Fahrenheit"
        Me.rbFahrenheit.UseVisualStyleBackColor = True
        '
        'rbCelsius
        '
        Me.rbCelsius.AutoSize = True
        Me.rbCelsius.Location = New System.Drawing.Point(44, 50)
        Me.rbCelsius.Name = "rbCelsius"
        Me.rbCelsius.Size = New System.Drawing.Size(117, 17)
        Me.rbCelsius.TabIndex = 6
        Me.rbCelsius.TabStop = True
        Me.rbCelsius.Text = "Farenheit to Celsius"
        Me.rbCelsius.UseVisualStyleBackColor = True
        '
        'txtTemperature
        '
        Me.txtTemperature.Location = New System.Drawing.Point(57, 24)
        Me.txtTemperature.Name = "txtTemperature"
        Me.txtTemperature.Size = New System.Drawing.Size(212, 20)
        Me.txtTemperature.TabIndex = 4
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(321, 183)
        Me.Controls.Add(Me.lblResult)
        Me.Controls.Add(Me.btnConvert)
        Me.Controls.Add(Me.rbFahrenheit)
        Me.Controls.Add(Me.rbCelsius)
        Me.Controls.Add(Me.txtTemperature)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblResult As Label
    Friend WithEvents btnConvert As Button
    Friend WithEvents rbFahrenheit As RadioButton
    Friend WithEvents rbCelsius As RadioButton
    Friend WithEvents txtTemperature As TextBox
End Class

Public Class Form1

    Dim num1 As Double
    Dim num2 As Double
    Dim num3 As Double

    Private Function EsNumero() As Boolean

        Return IsNumeric(txtNum1.Text) And
            IsNumeric(txtNum2.Text)

    End Function

    Public Sub Iniciador()

        num1 = Val(txtNum1.Text)
        num2 = Val(txtNum2.Text)

    End Sub

    Private Sub btnsuma_Click(sender As Object, e As EventArgs) Handles btnSuma.Click

        If EsNumero() Then

            Iniciador()

            num3 = num1 + num2

            lbResultado.Text = "= " + String.Format(num3)

        Else

            lbResultado.Text = "= Error"

        End If

    End Sub

    Private Sub btnResta_Click(sender As Object, e As EventArgs) Handles btnResta.Click

        If EsNumero() Then

            Iniciador()

            num3 = num1 - num2

            lbResultado.Text = "= " + String.Format(num3)

        Else

            lbResultado.Text = "= Error"

        End If

    End Sub

    Private Sub btnMulti_Click(sender As Object, e As EventArgs) Handles btnMulti.Click

        If EsNumero() Then

            Iniciador()

            num3 = num1 * num2

            lbResultado.Text = "= " + String.Format(num3)

        Else

            lbResultado.Text = "= Error"

        End If

    End Sub

    Private Sub btnDivi_Click(sender As Object, e As EventArgs) Handles btnDivi.Click

        If EsNumero() Then

            Iniciador()

            If num2 = 0 Then

                lbResultado.Text = "= Error"

            Else

                num3 = num1 / num2

                lbResultado.Text = "= " + String.Format(num3)

            End If

        Else

            lbResultado.Text = "= Error"

        End If

    End Sub
End Class

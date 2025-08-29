Imports System.Windows.Forms
Imports System.Drawing

Public Class TransparentButton
    Inherits Control

    ' Funzione di portabilità standardizzata
    Private Shared Function GetSpacing(percentage As Double) As Integer
        Dim maxSize = Screen.PrimaryScreen.WorkingArea.Size
        Return CInt(Math.Min(maxSize.Width, maxSize.Height) * percentage)
    End Function

    Public Sub New()
        Me.SetStyle(ControlStyles.SupportsTransparentBackColor Or _
                    ControlStyles.UserPaint Or _
                    ControlStyles.AllPaintingInWmPaint Or _
                    ControlStyles.OptimizedDoubleBuffer, True)
        Me.BackColor = Color.Transparent
        Me.Cursor = Cursors.Hand
        Me.Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold) ' Font adattabile
        Me.ForeColor = Color.Black
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        ' Disegna testo centrato
        Dim sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
        e.Graphics.DrawString(Me.Text, Me.Font, New SolidBrush(Me.ForeColor), Me.ClientRectangle, sf)
        ' (Opzionale) Disegna bordo sottile
        Using pen As New Pen(Color.FromArgb(120, 120, 120))
            e.Graphics.DrawRectangle(pen, 0, 0, Me.Width - 1, Me.Height - 1)
        End Using
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        Me.ForeColor = Color.FromArgb(120, 70, 0) ' Marrone scuro
        Me.Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        Me.ForeColor = Color.Black
        Me.Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
        ' L'evento Click funziona come per un normale Button
    End Sub
End Class 
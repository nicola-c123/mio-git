Imports System.Windows.Forms
Imports System.Drawing
Imports System.Drawing.Drawing2D

Public Class Form5
    Inherits Form
    
    Private Shadows parentForm As Form1
    Private chkPercentuale As CheckBox
    Private chkValoreFisso As CheckBox
    Private txtValore As TextBox
    Private lblPercento As Label ' Nuova label per il simbolo %
    Private lblRisultato As Label
    Private lblNuovoTotale As Label ' Nuova label per il totale
    Private lblArrotondamento As Label ' Nuova label per l'arrotondamento
    Private lblRisultatoVal As Label ' Nuova label per il valore del risultato
    Private lblArrotondamentoVal As Label ' Nuova label per il valore dell'arrotondamento
    Private lblNuovoTotaleVal As Label ' Nuova label per il valore del nuovo totale
    Private lblScontoTotale As Label ' Nuova label per "SCONTO TOTALE"
    Private lblScontoTotaleVal As Label ' Nuova label per il valore dello sconto totale
    Private btnConferma As Button
    Private btnAnnulla As Button
    
    ' Tastierino numerico
    Private pnlTastierino As Panel
    Private btnNumeri(9) As Button
    Private btnVirgola As Button
    Private btnCanc As Button
    
    ' Funzioni di portabilità
    Private Shared Function GetFormMaximizedSize() As Size
        Return Screen.PrimaryScreen.WorkingArea.Size
    End Function
    
    Private Shared Function GetWidth(percentage As Double) As Integer
        Return CInt(GetFormMaximizedSize().Width * percentage)
    End Function
    
    Private Shared Function GetHeight(percentage As Double) As Integer
        Return CInt(GetFormMaximizedSize().Height * percentage)
    End Function
    
    Private Shared Function GetSpacing(percentage As Double) As Integer
        Dim minDimension As Integer = Math.Min(GetFormMaximizedSize().Width, GetFormMaximizedSize().Height)
        Return CInt(minDimension * percentage)
    End Function
    
    ' Dimensioni bottoni tastierino in percentuale
    Private ReadOnly Property btnW As Integer
        Get
            Return GetWidth(0.042) ' 6% - 30% = 4.2% della larghezza schermo
        End Get
    End Property
    
    Private ReadOnly Property btnH As Integer
        Get
            Return GetHeight(0.07) ' 10% - 30% = 7% dell'altezza schermo
        End Get
    End Property
    
    Public Sub New(parent As Form1)
        Me.parentForm = parent
        InitializeForm()
        CreaControlli()
        ' CreaTastierino() viene chiamato alla fine di CreaControlli()
        CalcolaAnteprima()
        AddHandler Me.Paint, AddressOf Form5_Paint

    End Sub
    
    Private Sub InitializeForm()
        Me.Text = "Gestione Sconto"
        Me.Size = New Size(GetWidth(0.6), GetHeight(0.56)) ' 60% larghezza, 56% altezza schermo (70% - 20% = 56%)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = Color.FromArgb(255, 228, 196)
    End Sub
    
    Private Sub CreaControlli()
        Dim startX As Integer = CInt(Me.ClientSize.Width * 0.05) ' 5% dal bordo sinistro
        Dim startY As Integer = CInt(Me.ClientSize.Height * 0.05) ' 5% dall'alto

        ' Checkbox per tipo sconto
        Dim percentualeFont As New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
        Dim percentualeSize As Size = TextRenderer.MeasureText("Sconto in percentuale", percentualeFont)
        Dim percentualeWidth As Integer = Math.Max(CInt(Me.ClientSize.Width * 0.35), percentualeSize.Width + 30) ' Almeno 35% o larghezza caption + padding
        
        chkPercentuale = New CheckBox With {
            .Text = "Sconto in percentuale",
            .Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.05)), ' Spostato 5% più in basso
            .Size = New Size(percentualeWidth, CInt(Me.ClientSize.Height * 0.0672)), ' Larghezza adattata alla caption, altezza +20%
            .Font = percentualeFont,
            .Checked = False ' Nessuna selezione predefinita
        }
        AddHandler chkPercentuale.CheckedChanged, AddressOf TipoSconto_Changed
        
        Dim valoreFissoFont As New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
        Dim valoreFissoSize As Size = TextRenderer.MeasureText("Sconto in valore fisso", valoreFissoFont)
        Dim valoreFissoWidth As Integer = Math.Max(CInt(Me.ClientSize.Width * 0.35), valoreFissoSize.Width + 30) ' Almeno 35% o larghezza caption + padding
        
        chkValoreFisso = New CheckBox With {
            .Text = "Sconto in valore fisso",
            .Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.12)), ' Aumentata distanza (da 7% a 12%)
            .Size = New Size(valoreFissoWidth, CInt(Me.ClientSize.Height * 0.0672)), ' Larghezza adattata alla caption, altezza +20%
            .Font = valoreFissoFont
        }
        AddHandler chkValoreFisso.CheckedChanged, AddressOf TipoSconto_Changed
        
        ' TextBox per valore
        txtValore = New TextBox With {
            .Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.204) + CInt(Me.ClientSize.Height * 0.01344)), ' Spostato verso l'alto per mantenere il bordo inferiore invariato
            .Size = New Size(CInt(Me.ClientSize.Width * 0.14), CInt(Me.ClientSize.Height * 0.05376)), ' Altezza ridotta del 20% (da 0.0672 a 0.05376)
            .Font = New Font("Arial", GetHeight(0.0168), FontStyle.Bold), ' Font ridotto del 20% (da 0.021 a 0.0168)
            .TextAlign = HorizontalAlignment.Right,
            .Text = "" ' Nessun valore predefinito
        }
        AddHandler txtValore.TextChanged, AddressOf Valore_Changed
        
        ' Label per il simbolo %
        lblPercento = New Label With {
            .Text = "%",
            .Location = New Point(txtValore.Right + 5, txtValore.Top + 5),
            .Size = New Size(30, 30), ' Aumentata per visibilità completa
            .Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold), ' Font ridotto del 30%
            .Visible = False ' Nascosta di default
        }
        
        ' Label per risultato (sconto)
        lblRisultato = New Label With {
            .Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.38)), ' Spostata 10% più in basso (da 28% a 38%)
            .Size = New Size(CInt(Me.ClientSize.Width * 0.294), CInt(Me.ClientSize.Height * 0.0672)), ' 24.5% + 20% = 29.4% larghezza, altezza +20%
            .Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold), ' Font ridotto del 30%
            .ForeColor = Color.Green, ' Font verde come richiesto
            .Text = "sconto:", ' Font in minuscolo
            .TextAlign = ContentAlignment.MiddleLeft, ' Allineamento a sinistra
            .BorderStyle = BorderStyle.FixedSingle ' Bordo nero e sottile
        }
        
        ' Label per il valore del risultato
        lblRisultatoVal = New Label With {
            .Location = New Point(startX + CInt(Me.ClientSize.Width * 0.294), startY + CInt(Me.ClientSize.Height * 0.38)), ' Condivide il bordo
            .Size = New Size(CInt(Me.ClientSize.Width * 0.084), CInt(Me.ClientSize.Height * 0.0672)), ' 12% - 30% = 8.4% larghezza, altezza +20%
            .Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold), ' Font ridotto del 30%
            .ForeColor = Color.Green,
            .Text = "",
            .TextAlign = ContentAlignment.MiddleRight, ' Allineamento a destra
            .BorderStyle = BorderStyle.FixedSingle ' Bordo nero e sottile
        }
        
        ' Label per l'arrotondamento
        lblArrotondamento = New Label With {
            .Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.45)), ' Spostata 10% più in basso (da 35% a 45%)
            .Size = New Size(CInt(Me.ClientSize.Width * 0.294), CInt(Me.ClientSize.Height * 0.0672)), ' 24.5% + 20% = 29.4% larghezza, altezza +20%
            .Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold), ' Font ridotto del 30%
            .ForeColor = Color.Green, ' Font verde come richiesto
            .Text = "arrotondamento:", ' Font in minuscolo
            .Visible = True, ' Visibile sin dall'inizio come richiesto
            .TextAlign = ContentAlignment.MiddleLeft, ' Allineamento a sinistra
            .BorderStyle = BorderStyle.FixedSingle ' Bordo nero e sottile
        }
        
        ' Label per il valore dell'arrotondamento
        lblArrotondamentoVal = New Label With {
            .Location = New Point(startX + CInt(Me.ClientSize.Width * 0.294), startY + CInt(Me.ClientSize.Height * 0.45)), ' Condivide il bordo
            .Size = New Size(CInt(Me.ClientSize.Width * 0.084), CInt(Me.ClientSize.Height * 0.0672)), ' 12% - 30% = 8.4% larghezza, altezza +20%
            .Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold), ' Font ridotto del 30%
            .ForeColor = Color.Green,
            .Text = "",
            .TextAlign = ContentAlignment.MiddleRight, ' Allineamento a destra
            .BorderStyle = BorderStyle.FixedSingle ' Bordo nero e sottile
        }
        
        ' Label per "sconto totale"
        lblScontoTotale = New Label With {
            .Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.52)), ' Spostata 10% più in basso (da 42% a 52%)
            .Size = New Size(CInt(Me.ClientSize.Width * 0.294), CInt(Me.ClientSize.Height * 0.0672)), ' 24.5% + 20% = 29.4% larghezza, altezza +20%
            .Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold), ' Font ridotto del 30%
            .ForeColor = Color.Green,
            .Text = "sconto totale:", ' Font in minuscolo
            .TextAlign = ContentAlignment.MiddleLeft, ' Allineamento a sinistra
            .BorderStyle = BorderStyle.FixedSingle ' Bordo nero e sottile
        }
        
        ' Label per il valore dello sconto totale
        lblScontoTotaleVal = New Label With {
            .Location = New Point(startX + CInt(Me.ClientSize.Width * 0.294), startY + CInt(Me.ClientSize.Height * 0.52)), ' Condivide il bordo
            .Size = New Size(CInt(Me.ClientSize.Width * 0.084), CInt(Me.ClientSize.Height * 0.0672)), ' 12% - 30% = 8.4% larghezza, altezza +20%
            .Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold), ' Font ridotto del 30%
            .ForeColor = Color.Green,
            .Text = "",
            .TextAlign = ContentAlignment.MiddleRight, ' Allineamento a destra
            .BorderStyle = BorderStyle.FixedSingle ' Bordo nero e sottile
        }
        
        ' Label per il nuovo totale conto
        lblNuovoTotale = New Label With {
            .Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.59)), ' Spostata 10% più in basso (da 49% a 59%)
            .Size = New Size(CInt(Me.ClientSize.Width * 0.294), CInt(Me.ClientSize.Height * 0.0672)), ' 24.5% + 20% = 29.4% larghezza, altezza +20%
            .Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold), ' Font ridotto del 30%
            .ForeColor = Color.Green, ' Font verde come richiesto
            .Text = "nuovo totale conto:", ' Font in minuscolo
            .TextAlign = ContentAlignment.MiddleLeft, ' Allineamento a sinistra
            .BorderStyle = BorderStyle.FixedSingle ' Bordo nero e sottile
        }
        
        ' Label per il valore del nuovo totale conto
        lblNuovoTotaleVal = New Label With {
            .Location = New Point(startX + CInt(Me.ClientSize.Width * 0.294), startY + CInt(Me.ClientSize.Height * 0.59)), ' Condivide il bordo
            .Size = New Size(CInt(Me.ClientSize.Width * 0.084), CInt(Me.ClientSize.Height * 0.0672)), ' 12% - 30% = 8.4% larghezza, altezza +20%
            .Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold), ' Font ridotto del 30%
            .ForeColor = Color.Green,
            .Text = "",
            .TextAlign = ContentAlignment.MiddleRight, ' Allineamento a destra
            .BorderStyle = BorderStyle.FixedSingle ' Bordo nero e sottile
        }
        
        ' Bottoni in basso - vicini al bordo inferiore del form
        Dim confermaFont As New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
        Dim confermaSize As Size = TextRenderer.MeasureText("CONFERMA", confermaFont)
        Dim confermaWidth As Integer = Math.Max(CInt(Me.ClientSize.Width * 0.2), confermaSize.Width + 20) ' Almeno 20% o larghezza caption + padding
        
        btnConferma = New Button With {
            .Text = "CONFERMA",
            .Location = New Point(Me.ClientSize.Width - confermaWidth - CInt(Me.ClientSize.Width * 0.03), Me.ClientSize.Height - CInt(Me.ClientSize.Height * 0.121968) - CInt(Me.ClientSize.Height * 0.022)), ' 3% dal bordo destro, 2.2% dal bordo inferiore (+10%), altezza +20% +10% +10%
            .Size = New Size(confermaWidth, CInt(Me.ClientSize.Height * 0.121968)), ' Larghezza adattata alla caption, altezza +20% +10% +10%
            .BackColor = Color.FromArgb(0, 200, 0),
            .Font = confermaFont
        }
        AddHandler btnConferma.Click, AddressOf Conferma_Click
        Apply3DStyle(btnConferma)
        
        Dim annullaFont As New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
        Dim annullaSize As Size = TextRenderer.MeasureText("ANNULLA", annullaFont)
        Dim annullaWidth As Integer = Math.Max(CInt(Me.ClientSize.Width * 0.2), annullaSize.Width + 20) ' Almeno 20% o larghezza caption + padding
        
        btnAnnulla = New Button With {
            .Text = "ANNULLA",
            .Location = New Point(Me.ClientSize.Width - confermaWidth - CInt(Me.ClientSize.Width * 0.03) - annullaWidth - CInt(Me.ClientSize.Width * 0.08), Me.ClientSize.Height - CInt(Me.ClientSize.Height * 0.121968) - CInt(Me.ClientSize.Height * 0.022)), ' 8% di spazio tra i bottoni, 2.2% dal bordo inferiore (+10%), altezza +20% +10% +10%
            .Size = New Size(annullaWidth, CInt(Me.ClientSize.Height * 0.121968)), ' Larghezza adattata alla caption, altezza +20% +10% +10%
            .BackColor = Color.FromArgb(255, 140, 0),
            .Font = annullaFont
        }
        AddHandler btnAnnulla.Click, AddressOf Annulla_Click
        Apply3DStyle(btnAnnulla)
        
        Me.Controls.AddRange({chkPercentuale, chkValoreFisso, txtValore, lblPercento, lblRisultato, lblRisultatoVal, lblArrotondamento, lblArrotondamentoVal, lblNuovoTotale, lblNuovoTotaleVal, lblScontoTotale, lblScontoTotaleVal, btnConferma, btnAnnulla})
        
        ' Ora creiamo e aggiungiamo il tastierino SOPRA tutti gli altri controlli
        CreaTastierino()
        If pnlTastierino IsNot Nothing Then
            Me.Controls.Add(pnlTastierino)
            pnlTastierino.BringToFront() ' Lo portiamo in primo piano
        End If
    End Sub
    
    Private Sub CreaTastierino()
        ' Pannello per il tastierino - posizionato a destra con margine corretto
        Dim tastierinoX As Integer = CInt(Me.ClientSize.Width * 0.70) ' 70% dalla sinistra (30% margine destro) - spostato 5% a sinistra
        pnlTastierino = New Panel With {
            .Location = New Point(tastierinoX, CInt(Me.ClientSize.Height * 0.05)), ' 5% dall'alto
            .Size = New Size(CInt(Me.ClientSize.Width * 0.273), CInt(Me.ClientSize.Height * 0.63)), ' 26% + 5% = 27.3% larghezza, 60% + 5% = 63% altezza
            .BackColor = Color.FromArgb(255, 228, 196), ' Stesso colore di sfondo del form
            .BorderStyle = BorderStyle.None, ' Rimuove il bordo
            .Padding = New Padding(0), ' Rimuove il padding interno
            .Margin = New Padding(0) ' Rimuove i margini esterni
        }
        ' Non aggiungiamo ancora il pannello, lo faremo dopo gli altri controlli

        Dim startX As Integer = CInt(pnlTastierino.Width * 0.05) ' 5% dal bordo del pannello
        Dim startY As Integer = CInt(pnlTastierino.Height * 0.05) ' 5% dal bordo del pannello
        Dim spacing As Integer = GetSpacing(0.005) ' 0.5% spaziatura
        
        ' Numeri 1-9
        Dim i As Integer = 1
        For row As Integer = 0 To 2
            For col As Integer = 0 To 2
                btnNumeri(i) = New Button With {
                    .Text = i.ToString(),
                    .Location = New Point(startX + col * (btnW + spacing), startY + row * (btnH + spacing)),
                    .Size = New Size(btnW, btnH),
                    .BackColor = Color.FromArgb(255, 248, 220), ' Colore beige più chiaro per i tasti numerici
                    .Font = New Font("Arial", GetHeight(0.016), FontStyle.Bold) ' Font ridotto del 20% (da 0.02 a 0.016)
                }
                AddHandler btnNumeri(i).Click, AddressOf TastoNumerico_Click
                Apply3DStyle(btnNumeri(i))
                pnlTastierino.Controls.Add(btnNumeri(i))
                i += 1
            Next
        Next
        
        ' Zero
        btnNumeri(0) = New Button With {
            .Text = "0",
            .Location = New Point(startX, startY + 3 * (btnH + spacing)),
            .Size = New Size(btnW, btnH),
            .BackColor = Color.FromArgb(255, 248, 220), ' Colore beige più chiaro per il tasto zero
            .Font = New Font("Arial", GetHeight(0.016), FontStyle.Bold) ' Font ridotto del 20% (da 0.02 a 0.016)
        }
        AddHandler btnNumeri(0).Click, AddressOf TastoNumerico_Click
        Apply3DStyle(btnNumeri(0))
        pnlTastierino.Controls.Add(btnNumeri(0))
        
        ' Virgola
        btnVirgola = New Button With {
            .Text = ",",
            .Location = New Point(startX + btnW + spacing, startY + 3 * (btnH + spacing)),
            .Size = New Size(btnW, btnH),
            .BackColor = Color.FromArgb(255, 248, 220), ' Colore beige più chiaro per il tasto virgola
            .Font = New Font("Arial", GetHeight(0.016), FontStyle.Bold) ' Font ridotto del 20% (da 0.02 a 0.016)
        }
        AddHandler btnVirgola.Click, AddressOf TastoNumerico_Click
        Apply3DStyle(btnVirgola)
        pnlTastierino.Controls.Add(btnVirgola)
        
        ' Canc
        Dim cancFont As New Font("Arial", GetHeight(0.01024), FontStyle.Bold) ' Font ridotto del 20% (da 0.0128 a 0.01024)
        
        btnCanc = New Button With {
            .Text = "Canc",
            .Location = New Point(startX + 2 * (btnW + spacing), startY + 3 * (btnH + spacing)),
            .Size = New Size(btnW, btnH), ' Mantiene la stessa larghezza degli altri tasti
            .BackColor = Color.FromArgb(255, 235, 205), ' Colore beige più scuro per il tasto Canc
            .Font = cancFont
        }
        AddHandler btnCanc.Click, AddressOf TastoCanc_Click
        Apply3DStyle(btnCanc)
        pnlTastierino.Controls.Add(btnCanc)
    End Sub
    
    Private Sub Apply3DStyle(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        AddHandler btn.Paint, AddressOf Button_Paint
        AddHandler btn.MouseDown, AddressOf Button_MouseDown
        AddHandler btn.MouseUp, AddressOf Button_MouseUp
    End Sub
    
    Private Sub Button_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        
        Using shadowBrush As New SolidBrush(Color.FromArgb(110, 0, 0, 0))
            g.FillRectangle(shadowBrush, New Rectangle(5, 5, btn.Width - 5, btn.Height - 5))
        End Using
        
        Using lightPen As New Pen(Color.White, 3)
            g.DrawLine(lightPen, 2, 2, btn.Width - 6, 2)
            g.DrawLine(lightPen, 2, 2, 2, btn.Height - 6)
        End Using
        
        Using btnBrush As New SolidBrush(btn.BackColor)
            g.FillRectangle(btnBrush, New Rectangle(0, 0, btn.Width - 5, btn.Height - 5))
        End Using
        
        Using textBrush As New SolidBrush(btn.ForeColor)
            Dim stringFormat As New StringFormat()
            stringFormat.Alignment = StringAlignment.Center
            stringFormat.LineAlignment = StringAlignment.Center
            g.DrawString(btn.Text, btn.Font, textBrush, 
                        New Rectangle(0, 0, btn.Width - 5, btn.Height - 5), 
                        stringFormat)
        End Using
    End Sub
    
    Private Sub Button_MouseDown(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.Padding = New Padding(3, 3, 2, 2)
        btn.Invalidate()
    End Sub
    
    Private Sub Button_MouseUp(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.Padding = New Padding(0, 0, 5, 5)
        btn.Invalidate()
    End Sub
    
    Private Sub TipoSconto_Changed(sender As Object, e As EventArgs)
        Dim changedCheckBox = DirectCast(sender, CheckBox)
        If changedCheckBox.Checked Then
            If changedCheckBox Is chkPercentuale Then
                chkValoreFisso.Checked = False
                lblPercento.Visible = True
            ElseIf changedCheckBox Is chkValoreFisso Then
                chkPercentuale.Checked = False
                lblPercento.Visible = False
            End If
        Else
            lblPercento.Visible = False
        End If
        CalcolaAnteprima()
    End Sub
    
    Private Sub Valore_Changed(sender As Object, e As EventArgs)
        CalcolaAnteprima()
    End Sub
    
    Private Sub TastoNumerico_Click(sender As Object, e As EventArgs)
        If txtValore.Text.Length < 6 Then
            txtValore.Text &= DirectCast(sender, Button).Text
        End If
    End Sub
    
    Private Sub TastoCanc_Click(sender As Object, e As EventArgs)
        If txtValore.Text.Length > 0 Then
            txtValore.Text = txtValore.Text.Substring(0, txtValore.Text.Length - 1)
        End If
    End Sub
    
    Private Sub CalcolaAnteprima()
        Try
            Dim valore As Decimal
            Dim totaleGenerale As Decimal = CalcolaTotaleGenerale()
            
            If Not String.IsNullOrWhiteSpace(txtValore.Text) AndAlso Decimal.TryParse(txtValore.Text.Replace(",", "."), Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, valore) AndAlso (chkPercentuale.Checked Or chkValoreFisso.Checked) Then
                Dim scontoTeorico As Decimal = 0
                
                If chkPercentuale.Checked Then
                    scontoTeorico = totaleGenerale * (valore / 100)
                Else
                    scontoTeorico = valore
                End If
                
                Dim nuovoTotale As Decimal = totaleGenerale - scontoTeorico
                Dim nuovoTotaleArrotondato As Long = CLng(Math.Floor(nuovoTotale)) ' Arrotondamento per difetto
                Dim arrotondamento As Decimal = (totaleGenerale - nuovoTotaleArrotondato) - scontoTeorico
                Dim scontoTotale As Decimal = scontoTeorico + arrotondamento ' Sconto totale = teorico + arrotondamento

                lblRisultatoVal.Text = $"-{scontoTeorico:F2} €" ' Sconto senza arrotondamento
                lblNuovoTotaleVal.Text = $"{nuovoTotaleArrotondato:N0} €"

                If arrotondamento <> 0 Then
                    lblArrotondamentoVal.Text = String.Format("{0:+#,##0.00;-#,##0.00;0.00} €", -arrotondamento) ' Arrotondamento negativo
                Else
                    lblArrotondamentoVal.Text = "Nessuno"
                End If
                
                lblScontoTotaleVal.Text = $"-{scontoTotale:F2} €" ' Sconto totale
            Else
                ' Se non c'è un valore valido, pulisce i valori
                lblRisultatoVal.Text = ""
                lblNuovoTotaleVal.Text = ""
                lblArrotondamentoVal.Text = ""
                lblScontoTotaleVal.Text = ""
            End If
            
        Catch ex As Exception
            lblRisultatoVal.Text = ""
            lblNuovoTotaleVal.Text = ""
            lblArrotondamentoVal.Text = ""
            lblScontoTotaleVal.Text = ""
        End Try
    End Sub
    
    Private Function CalcolaTotaleGenerale() As Decimal
        Dim totale As Decimal = 0
        For Each row As DataGridViewRow In parentForm.dgvOrdini.Rows
            Dim totaleStr As String = row.Cells(3).Value?.ToString()
            If Not String.IsNullOrEmpty(totaleStr) Then
                Dim valorePulito As String = totaleStr.Replace("€", "").Trim()
                If Decimal.TryParse(valorePulito, Nothing) Then
                    totale += Convert.ToDecimal(valorePulito)
                End If
            End If
        Next
        Return totale
    End Function
    
    Private Sub Conferma_Click(sender As Object, e As EventArgs)
        Try
            Dim valore As Decimal
            If Not Decimal.TryParse(txtValore.Text.Replace(",", "."), Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, valore) OrElse Not (chkPercentuale.Checked Or chkValoreFisso.Checked) Then
                MessageBox.Show("Seleziona un tipo di sconto e inserisci un valore numerico valido!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            
            Dim totaleGenerale As Decimal = CalcolaTotaleGenerale()
            Dim scontoTeorico As Decimal = 0
            
            If chkPercentuale.Checked Then
                scontoTeorico = totaleGenerale * (valore / 100)
            Else
                scontoTeorico = valore
            End If
            
            Dim nuovoTotaleArrotondato As Long = CLng(Math.Floor(totaleGenerale - scontoTeorico))
            Dim arrotondamento As Decimal = (totaleGenerale - nuovoTotaleArrotondato) - scontoTeorico
            Dim scontoTotale As Decimal = scontoTeorico + arrotondamento ' Sconto totale = teorico + arrotondamento

            Dim messaggio As String = $"Confermi di applicare uno sconto di -{scontoTotale:F2} € per un nuovo totale di {nuovoTotaleArrotondato:N0} €?"
            
            ApplicaSconto(scontoTotale, chkPercentuale.Checked, valore)
            Me.Close()
            
        Catch ex As Exception
            MessageBox.Show("Errore nel calcolo dello sconto: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    Private Sub ApplicaSconto(sconto As Decimal, isPercentuale As Boolean, valore As Decimal)
        If parentForm.dgvOrdini.CurrentCell IsNot Nothing Then
            Dim riga As Integer = parentForm.dgvOrdini.CurrentCell.RowIndex
            
            ' Calcola l'arrotondamento per determinare la descrizione
            Dim totaleGenerale As Decimal = CalcolaTotaleGenerale()
            Dim scontoTeorico As Decimal = 0
            
            If isPercentuale Then
                scontoTeorico = totaleGenerale * (valore / 100)
            Else
                scontoTeorico = valore
            End If
            
            Dim nuovoTotale As Decimal = totaleGenerale - scontoTeorico
            Dim nuovoTotaleArrotondato As Long = CLng(Math.Floor(nuovoTotale)) ' Arrotondamento per difetto
            Dim arrotondamento As Decimal = (totaleGenerale - nuovoTotaleArrotondato) - scontoTeorico
            Dim scontoTotale As Decimal = scontoTeorico + arrotondamento ' Sconto totale = teorico + arrotondamento
            
            ' Simbolo punto di scelta nella quantità
            parentForm.dgvOrdini.Rows(riga).Cells(0).Value = "•"
            
            ' Descrizione sconto - se c'è arrotondamento scrive "sconto e arrotondamento"
            Dim descrizione As String
            If arrotondamento <> 0 Then
                descrizione = "sconto e arrotondamento"
            Else
                descrizione = "sconto"
            End If
            parentForm.dgvOrdini.Rows(riga).Cells(1).Value = descrizione
            
            ' Prezzo e totale negativi usando il sconto totale
            Dim prezzoNegativo As String = $"-{scontoTotale:F2} €"
            parentForm.dgvOrdini.Rows(riga).Cells(2).Value = prezzoNegativo
            parentForm.dgvOrdini.Rows(riga).Cells(3).Value = prezzoNegativo
            
            ' Sposta cella attiva
            parentForm.SpostaCellaAttiva()
            
            ' Aggiorna totale generale
            parentForm.AggiornaTotaleGenerale()
        End If
    End Sub
    
    Private Sub Annulla_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    ' Disegna la cornice
    Private Sub Form5_Paint(sender As Object, e As PaintEventArgs)
        Using pen As New Pen(Color.Black, 2)
            e.Graphics.DrawRectangle(pen, 0, 0, Me.ClientSize.Width - 1, Me.ClientSize.Height - 1)
        End Using
    End Sub
    

    
    ' Resize dinamico per portabilità
    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        AggiornaLayoutControlli()
    End Sub
    
    Private Sub AggiornaLayoutControlli()
        If Me.Controls.Count = 0 Then Return
        
        Dim startX As Integer = CInt(Me.ClientSize.Width * 0.05) ' 5% dal bordo sinistro
        Dim startY As Integer = CInt(Me.ClientSize.Height * 0.05) ' 5% dall'alto
        
        ' Aggiorna posizioni e dimensioni dei controlli principali
        If chkPercentuale IsNot Nothing Then
            Dim percentualeFont As New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
            Dim percentualeSize As Size = TextRenderer.MeasureText("Sconto in percentuale", percentualeFont)
            Dim percentualeWidth As Integer = Math.Max(CInt(Me.ClientSize.Width * 0.35), percentualeSize.Width + 30)
            
            chkPercentuale.Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.05))
            chkPercentuale.Size = New Size(percentualeWidth, CInt(Me.ClientSize.Height * 0.0672))
            chkPercentuale.Font = percentualeFont
        End If
        
        If chkValoreFisso IsNot Nothing Then
            Dim valoreFissoFont As New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
            Dim valoreFissoSize As Size = TextRenderer.MeasureText("Sconto in valore fisso", valoreFissoFont)
            Dim valoreFissoWidth As Integer = Math.Max(CInt(Me.ClientSize.Width * 0.35), valoreFissoSize.Width + 30)
            
            chkValoreFisso.Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.12))
            chkValoreFisso.Size = New Size(valoreFissoWidth, CInt(Me.ClientSize.Height * 0.0672))
            chkValoreFisso.Font = valoreFissoFont
        End If
        
        If txtValore IsNot Nothing Then
            txtValore.Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.204) + CInt(Me.ClientSize.Height * 0.01344))
            txtValore.Size = New Size(CInt(Me.ClientSize.Width * 0.14), CInt(Me.ClientSize.Height * 0.05376))
            txtValore.Font = New Font("Arial", GetHeight(0.0168), FontStyle.Bold)
        End If
        
        If lblPercento IsNot Nothing Then
            lblPercento.Location = New Point(txtValore.Right + 5, txtValore.Top + 5)
            lblPercento.Font = New Font("Arial", GetHeight(0.025), FontStyle.Bold)
        End If
        
        ' Aggiorna labels dei risultati
        If lblRisultato IsNot Nothing Then
            lblRisultato.Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.38))
            lblRisultato.Size = New Size(CInt(Me.ClientSize.Width * 0.294), CInt(Me.ClientSize.Height * 0.0672))
            lblRisultato.Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
        End If
        
        If lblRisultatoVal IsNot Nothing Then
            lblRisultatoVal.Location = New Point(startX + CInt(Me.ClientSize.Width * 0.294), startY + CInt(Me.ClientSize.Height * 0.38))
            lblRisultatoVal.Size = New Size(CInt(Me.ClientSize.Width * 0.084), CInt(Me.ClientSize.Height * 0.0672))
            lblRisultatoVal.Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
        End If
        
        If lblArrotondamento IsNot Nothing Then
            lblArrotondamento.Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.45))
            lblArrotondamento.Size = New Size(CInt(Me.ClientSize.Width * 0.294), CInt(Me.ClientSize.Height * 0.0672))
            lblArrotondamento.Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
        End If
        
        If lblArrotondamentoVal IsNot Nothing Then
            lblArrotondamentoVal.Location = New Point(startX + CInt(Me.ClientSize.Width * 0.294), startY + CInt(Me.ClientSize.Height * 0.45))
            lblArrotondamentoVal.Size = New Size(CInt(Me.ClientSize.Width * 0.084), CInt(Me.ClientSize.Height * 0.0672))
            lblArrotondamentoVal.Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
        End If
        
        If lblScontoTotale IsNot Nothing Then
            lblScontoTotale.Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.52))
            lblScontoTotale.Size = New Size(CInt(Me.ClientSize.Width * 0.294), CInt(Me.ClientSize.Height * 0.0672))
            lblScontoTotale.Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
        End If
        
        If lblScontoTotaleVal IsNot Nothing Then
            lblScontoTotaleVal.Location = New Point(startX + CInt(Me.ClientSize.Width * 0.294), startY + CInt(Me.ClientSize.Height * 0.52))
            lblScontoTotaleVal.Size = New Size(CInt(Me.ClientSize.Width * 0.084), CInt(Me.ClientSize.Height * 0.0672))
            lblScontoTotaleVal.Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
        End If
        
        If lblNuovoTotale IsNot Nothing Then
            lblNuovoTotale.Location = New Point(startX, startY + CInt(Me.ClientSize.Height * 0.59))
            lblNuovoTotale.Size = New Size(CInt(Me.ClientSize.Width * 0.294), CInt(Me.ClientSize.Height * 0.0672))
            lblNuovoTotale.Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
        End If
        
        If lblNuovoTotaleVal IsNot Nothing Then
            lblNuovoTotaleVal.Location = New Point(startX + CInt(Me.ClientSize.Width * 0.294), startY + CInt(Me.ClientSize.Height * 0.59))
            lblNuovoTotaleVal.Size = New Size(CInt(Me.ClientSize.Width * 0.084), CInt(Me.ClientSize.Height * 0.0672))
            lblNuovoTotaleVal.Font = New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
        End If
        
        ' Aggiorna bottoni - vicini al bordo inferiore del form
        If btnConferma IsNot Nothing Then
            Dim confermaFont As New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
            Dim confermaSize As Size = TextRenderer.MeasureText("CONFERMA", confermaFont)
            Dim confermaWidth As Integer = Math.Max(CInt(Me.ClientSize.Width * 0.2), confermaSize.Width + 20)
            
            btnConferma.Location = New Point(Me.ClientSize.Width - confermaWidth - CInt(Me.ClientSize.Width * 0.03), Me.ClientSize.Height - CInt(Me.ClientSize.Height * 0.121968) - CInt(Me.ClientSize.Height * 0.022))
            btnConferma.Size = New Size(confermaWidth, CInt(Me.ClientSize.Height * 0.121968))
            btnConferma.Font = confermaFont
        End If
        
        If btnAnnulla IsNot Nothing Then
            Dim annullaFont As New Font("Arial", GetHeight(0.0175), FontStyle.Bold)
            Dim annullaSize As Size = TextRenderer.MeasureText("ANNULLA", annullaFont)
            Dim annullaWidth As Integer = Math.Max(CInt(Me.ClientSize.Width * 0.2), annullaSize.Width + 20)
            
            ' Calcola la larghezza di CONFERMA per il posizionamento
            Dim confermaSizeForPos As Size = TextRenderer.MeasureText("CONFERMA", annullaFont)
            Dim confermaWidthForPos As Integer = Math.Max(CInt(Me.ClientSize.Width * 0.2), confermaSizeForPos.Width + 20)
            
            btnAnnulla.Location = New Point(Me.ClientSize.Width - confermaWidthForPos - CInt(Me.ClientSize.Width * 0.03) - annullaWidth - CInt(Me.ClientSize.Width * 0.08), Me.ClientSize.Height - CInt(Me.ClientSize.Height * 0.121968) - CInt(Me.ClientSize.Height * 0.022))
            btnAnnulla.Size = New Size(annullaWidth, CInt(Me.ClientSize.Height * 0.121968))
            btnAnnulla.Font = annullaFont
        End If
        
        ' Aggiorna tastierino
        If pnlTastierino IsNot Nothing Then
            Dim tastierinoX As Integer = CInt(Me.ClientSize.Width * 0.70) ' 70% dalla sinistra (30% margine destro) - spostato 5% a sinistra
            pnlTastierino.Location = New Point(tastierinoX, CInt(Me.ClientSize.Height * 0.05))
            pnlTastierino.Size = New Size(CInt(Me.ClientSize.Width * 0.273), CInt(Me.ClientSize.Height * 0.63))
            pnlTastierino.BackColor = Color.FromArgb(255, 228, 196) ' Stesso colore di sfondo del form
            pnlTastierino.BorderStyle = BorderStyle.None ' Rimuove il bordo
            pnlTastierino.Padding = New Padding(0) ' Rimuove il padding interno
            pnlTastierino.Margin = New Padding(0) ' Rimuove i margini esterni
            
            ' Aggiorna bottoni del tastierino
            AggiornaTastierino()
        End If
    End Sub
    
    Private Sub AggiornaTastierino()
        If pnlTastierino Is Nothing Then Return
        
        Dim startX As Integer = CInt(pnlTastierino.Width * 0.05)
        Dim startY As Integer = CInt(pnlTastierino.Height * 0.05)
        Dim spacing As Integer = GetSpacing(0.005)
        
        ' Aggiorna numeri 1-9
        Dim i As Integer = 1
        For row As Integer = 0 To 2
            For col As Integer = 0 To 2
                If btnNumeri(i) IsNot Nothing Then
                    btnNumeri(i).Location = New Point(startX + col * (btnW + spacing), startY + row * (btnH + spacing))
                    btnNumeri(i).Size = New Size(btnW, btnH)
                    btnNumeri(i).Font = New Font("Arial", GetHeight(0.016), FontStyle.Bold)
                    btnNumeri(i).BackColor = Color.FromArgb(255, 248, 220) ' Colore beige più chiaro per i tasti numerici
                End If
                i += 1
            Next
        Next
        
        ' Aggiorna zero
        If btnNumeri(0) IsNot Nothing Then
            btnNumeri(0).Location = New Point(startX, startY + 3 * (btnH + spacing))
            btnNumeri(0).Size = New Size(btnW, btnH)
            btnNumeri(0).Font = New Font("Arial", GetHeight(0.016), FontStyle.Bold)
            btnNumeri(0).BackColor = Color.FromArgb(255, 248, 220) ' Colore beige più chiaro per il tasto zero
        End If
        
        ' Aggiorna virgola
        If btnVirgola IsNot Nothing Then
            btnVirgola.Location = New Point(startX + btnW + spacing, startY + 3 * (btnH + spacing))
            btnVirgola.Size = New Size(btnW, btnH)
            btnVirgola.Font = New Font("Arial", GetHeight(0.016), FontStyle.Bold)
            btnVirgola.BackColor = Color.FromArgb(255, 248, 220) ' Colore beige più chiaro per il tasto virgola
        End If
        
        ' Aggiorna canc
        If btnCanc IsNot Nothing Then
            Dim cancFont As New Font("Arial", GetHeight(0.01024), FontStyle.Bold) ' Font ridotto del 20%
            
            btnCanc.Location = New Point(startX + 2 * (btnW + spacing), startY + 3 * (btnH + spacing))
            btnCanc.Size = New Size(btnW, btnH) ' Mantiene la stessa larghezza degli altri tasti
            btnCanc.Font = cancFont
            btnCanc.BackColor = Color.FromArgb(255, 235, 205) ' Colore beige più scuro per il tasto Canc
        End If
    End Sub
    

End Class 
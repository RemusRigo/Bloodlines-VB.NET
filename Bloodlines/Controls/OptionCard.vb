'--------------------------------------------------------------------------------------------------
' Bloodlines v2: OptionCard.vb: a radio button drawn as a card with a title and a description.
'    Checking one card unchecks the other OptionCards in the same parent.
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing.Drawing2D

<DefaultEvent("CheckedChanged")>
Public Class OptionCard
   Inherits Control

   Private _checked As Boolean
   Private _description As String = ""
   Private _hover As Boolean
   Private _titleFont As Font

   Public Event CheckedChanged As EventHandler

   Public Sub New()
      SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
               ControlStyles.ResizeRedraw Or ControlStyles.Selectable, True)
      Size = New Size(400, 72)
      Font = UiFont(9F)
      Cursor = Cursors.Hand
   End Sub

   <Category("Appearance"), DefaultValue("")>
   Public Property Description As String
      Get
         Return _description
      End Get
      Set(value As String)
         _description = If(value, "")
         Invalidate()
      End Set
   End Property

   <Category("Behavior"), DefaultValue(False)>
   Public Property Checked As Boolean
      Get
         Return _checked
      End Get
      Set(value As Boolean)
         If _checked = value Then Return
         _checked = value
         If value AndAlso Parent IsNot Nothing Then
            For Each other As OptionCard In Parent.Controls.OfType(Of OptionCard)()
               If other IsNot Me Then other.Checked = False
            Next
         End If
         Invalidate()
         RaiseEvent CheckedChanged(Me, EventArgs.Empty)
      End Set
   End Property

   Protected Overrides Sub OnClick(e As EventArgs)
      MyBase.OnClick(e)
      Checked = True
   End Sub

   Protected Overrides Sub OnKeyUp(e As KeyEventArgs)
      MyBase.OnKeyUp(e)
      If e.KeyCode = Keys.Space Then Checked = True
   End Sub

   Protected Overrides Sub OnMouseEnter(e As EventArgs)
      MyBase.OnMouseEnter(e)
      _hover = True
      Invalidate()
   End Sub

   Protected Overrides Sub OnMouseLeave(e As EventArgs)
      MyBase.OnMouseLeave(e)
      _hover = False
      Invalidate()
   End Sub

   Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
      MyBase.OnMouseDown(e)
      Focus()
   End Sub

   Protected Overrides Sub OnGotFocus(e As EventArgs)
      MyBase.OnGotFocus(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnLostFocus(e As EventArgs)
      MyBase.OnLostFocus(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnFontChanged(e As EventArgs)
      MyBase.OnFontChanged(e)
      _titleFont?.Dispose()
      _titleFont = Nothing
      Invalidate()
   End Sub

   Protected Overrides Sub OnTextChanged(e As EventArgs)
      MyBase.OnTextChanged(e)
      Invalidate()
   End Sub

   Protected Overrides Sub Dispose(disposing As Boolean)
      If disposing Then _titleFont?.Dispose()
      MyBase.Dispose(disposing)
   End Sub

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim g As Graphics = e.Graphics
      g.SmoothingMode = SmoothingMode.AntiAlias
      g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Theme.Surface))

      Dim back As Color = If(_checked, Theme.AccentLight, If(_hover, Theme.HoverFill, Theme.Surface))
      Dim edge As Color = If(_checked, Theme.Accent, Theme.Border)
      Using path As GraphicsPath = RoundedRect(New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F), 8)
         Using b As New SolidBrush(back)
            g.FillPath(b, path)
         End Using
         Using p As New Pen(edge, If(_checked, 1.5F, 1.0F))
            g.DrawPath(p, path)
         End Using
      End Using

      ' radio circle
      Dim cy As Integer = Height \ 2
      Dim ring As New Rectangle(16, cy - 9, 18, 18)
      Using p As New Pen(If(_checked, Theme.Accent, Theme.TextMuted), 1.5F)
         g.DrawEllipse(p, ring)
      End Using
      If _checked Then
         Using b As New SolidBrush(Theme.Accent)
            g.FillEllipse(b, ring.X + 4.5F, ring.Y + 4.5F, 9, 9)
         End Using
      End If

      ' title + description
      If _titleFont Is Nothing Then _titleFont = New Font("Segoe UI Semibold", Font.Size + 1.5F)
      Dim textX As Integer = ring.Right + 14
      Dim textW As Integer = Width - textX - 12
      Dim titleH As Integer = _titleFont.Height
      Dim descH As Integer = TextRenderer.MeasureText(g, _description, Font, New Size(textW, Integer.MaxValue), TextFormatFlags.WordBreak).Height
      If _description.Length = 0 Then descH = 0
      Dim y As Integer = (Height - titleH - descH) \ 2
      TextRenderer.DrawText(g, Text, _titleFont, New Rectangle(textX, y, textW, titleH), Theme.TextColor,
                            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
      If descH > 0 Then
         TextRenderer.DrawText(g, _description, Font, New Rectangle(textX, y + titleH, textW, descH), Theme.TextMuted,
                               TextFormatFlags.Left Or TextFormatFlags.WordBreak)
      End If

      If Focused AndAlso ShowFocusCues Then
         Dim r As Rectangle = ClientRectangle
         r.Inflate(-4, -4)
         ControlPaint.DrawFocusRectangle(g, r)
      End If
   End Sub

End Class

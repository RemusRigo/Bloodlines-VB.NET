'--------------------------------------------------------------------------------------------------
' Bloodlines v2: FlatButton.vb: owner-drawn flat button with an optional icon glyph
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Public Enum FlatButtonKind
   Primary     ' filled with the accent colour
   Secondary   ' white with a border
   Ghost       ' no background until hovered
   Danger      ' red text and border
   Nav         ' sidebar item: dark background, accent bar when Selected
   Tab         ' tab header: underline when Selected
   Segment     ' one part of a segmented choice: filled when Selected
End Enum

<DefaultEvent("Click")>
Public Class FlatButton
   Inherits Control
   Implements IButtonControl

   Private _kind As FlatButtonKind = FlatButtonKind.Secondary
   Private _glyph As String = ""
   Private _selected As Boolean
   Private _hover As Boolean
   Private _pressed As Boolean
   Private _isDefault As Boolean
   Private _cornerRadius As Integer = 6
   Private _iconFont As Font

   Public Sub New()
      SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
               ControlStyles.ResizeRedraw Or ControlStyles.SupportsTransparentBackColor Or ControlStyles.Selectable, True)
      SetStyle(ControlStyles.StandardDoubleClick, False)   ' fast clicks are clicks, not double-clicks
      Size = New Size(110, 32)
      Font = UiFont(9.5F)
      Cursor = Cursors.Hand
   End Sub

   <Category("Appearance"), DefaultValue(GetType(FlatButtonKind), "Secondary")>
   Public Property Kind As FlatButtonKind
      Get
         Return _kind
      End Get
      Set(value As FlatButtonKind)
         _kind = value
         Invalidate()
      End Set
   End Property

   ' An icon character from the Segoe MDL2 Assets font (see Theme.Glyph*); empty for none.
   <Category("Appearance"), DefaultValue("")>
   Public Property Glyph As String
      Get
         Return _glyph
      End Get
      Set(value As String)
         _glyph = If(value, "")
         Invalidate()
      End Set
   End Property

   <Category("Appearance"), DefaultValue(False)>
   Public Property Selected As Boolean
      Get
         Return _selected
      End Get
      Set(value As Boolean)
         If _selected = value Then Return
         _selected = value
         Invalidate()
      End Set
   End Property

   <Category("Appearance"), DefaultValue(6)>
   Public Property CornerRadius As Integer
      Get
         Return _cornerRadius
      End Get
      Set(value As Integer)
         _cornerRadius = Math.Max(0, value)
         Invalidate()
      End Set
   End Property

   <Category("Behavior"), DefaultValue(GetType(DialogResult), "None")>
   Public Property DialogResult As DialogResult Implements IButtonControl.DialogResult

   Public Sub NotifyDefault(value As Boolean) Implements IButtonControl.NotifyDefault
      _isDefault = value
      Invalidate()
   End Sub

   Public Sub PerformClick() Implements IButtonControl.PerformClick
      If CanSelect OrElse (Visible AndAlso Enabled) Then OnClick(EventArgs.Empty)
   End Sub

   Protected Overrides Sub OnClick(e As EventArgs)
      Dim f As Form = FindForm()
      If f IsNot Nothing AndAlso DialogResult <> DialogResult.None Then f.DialogResult = DialogResult
      MyBase.OnClick(e)
   End Sub

   Protected Overrides Sub OnFontChanged(e As EventArgs)
      MyBase.OnFontChanged(e)
      _iconFont?.Dispose()
      _iconFont = Nothing
      Invalidate()
   End Sub

   Protected Overrides Sub OnTextChanged(e As EventArgs)
      MyBase.OnTextChanged(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnEnabledChanged(e As EventArgs)
      MyBase.OnEnabledChanged(e)
      Cursor = If(Enabled, Cursors.Hand, Cursors.Default)
      Invalidate()
   End Sub

   Protected Overrides Sub OnMouseEnter(e As EventArgs)
      MyBase.OnMouseEnter(e)
      _hover = True
      Invalidate()
   End Sub

   Protected Overrides Sub OnMouseLeave(e As EventArgs)
      MyBase.OnMouseLeave(e)
      _hover = False
      _pressed = False
      Invalidate()
   End Sub

   Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
      MyBase.OnMouseDown(e)
      If e.Button <> MouseButtons.Left Then Return
      _pressed = True
      If Kind <> FlatButtonKind.Nav Then Focus()   ' sidebar clicks shouldn't steal focus from the content
      Invalidate()
   End Sub

   Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
      MyBase.OnMouseUp(e)
      _pressed = False
      Invalidate()
   End Sub

   Protected Overrides Sub OnGotFocus(e As EventArgs)
      MyBase.OnGotFocus(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnLostFocus(e As EventArgs)
      MyBase.OnLostFocus(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnKeyUp(e As KeyEventArgs)
      MyBase.OnKeyUp(e)
      If e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Enter Then PerformClick()
   End Sub

   Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
      If keyData = Keys.Enter Then Return True
      Return MyBase.IsInputKey(keyData)
   End Function

   Protected Overrides Sub Dispose(disposing As Boolean)
      If disposing Then _iconFont?.Dispose()
      MyBase.Dispose(disposing)
   End Sub

   ' Colours for the current kind and state: background, foreground, border (Empty = none).
   Private Function Colors() As (Back As Color, Fore As Color, Edge As Color)
      Dim parentBack As Color = If(Parent IsNot Nothing, Parent.BackColor, Theme.Surface)
      If Not Enabled Then
         Select Case Kind
            Case FlatButtonKind.Primary : Return (Color.FromArgb(226, 180, 186), Color.White, Color.Empty)
            Case FlatButtonKind.Nav : Return (parentBack, Color.FromArgb(90, 102, 122), Color.Empty)
            Case FlatButtonKind.Secondary, FlatButtonKind.Danger, FlatButtonKind.Segment
               Return (Theme.Surface, Color.FromArgb(180, 186, 196), Theme.Border)
            Case Else : Return (parentBack, Color.FromArgb(180, 186, 196), Color.Empty)
         End Select
      End If

      Select Case Kind
         Case FlatButtonKind.Primary
            Return (If(_pressed, Theme.AccentPressed, If(_hover, Theme.AccentHover, Theme.Accent)), Color.White, Color.Empty)
         Case FlatButtonKind.Danger
            Return (If(_hover, Theme.ErrorFill, Theme.Surface), Theme.Danger, If(_hover, Theme.Danger, Theme.Border))
         Case FlatButtonKind.Ghost
            Return (If(_hover, Theme.HoverFill, parentBack), Theme.TextColor, Color.Empty)
         Case FlatButtonKind.Nav
            Dim back As Color = If(_selected, Theme.SidebarActive, If(_hover, Theme.SidebarHover, parentBack))
            Return (back, If(_selected OrElse _hover, Color.White, Theme.SidebarText), Color.Empty)
         Case FlatButtonKind.Tab
            Return (If(_hover AndAlso Not _selected, Theme.HoverFill, parentBack), If(_selected, Theme.Accent, Theme.TextMuted), Color.Empty)
         Case FlatButtonKind.Segment
            If _selected Then Return (Theme.AccentLight, Theme.Accent, Theme.Accent)
            Return (If(_hover, Theme.HoverFill, Theme.Surface), Theme.TextColor, Theme.Border)
         Case Else   ' Secondary
            Return (If(_pressed, Theme.Border, If(_hover, Theme.HoverFill, Theme.Surface)), Theme.TextColor,
                    If(_isDefault OrElse Focused, Theme.TextMuted, Theme.Border))
      End Select
   End Function

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim g As Graphics = e.Graphics
      g.SmoothingMode = SmoothingMode.AntiAlias
      g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
      Dim c = Colors()

      ' corners outside the rounded shape show the parent's colour
      g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Theme.Surface))

      Dim radius As Integer = If(Kind = FlatButtonKind.Nav OrElse Kind = FlatButtonKind.Tab, 0, _cornerRadius)
      Dim box As New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F)
      Using path As GraphicsPath = RoundedRect(box, radius)
         Using b As New SolidBrush(c.Back)
            g.FillPath(b, path)
         End Using
         If Not c.Edge.IsEmpty Then
            Using p As New Pen(c.Edge)
               g.DrawPath(p, path)
            End Using
         End If
      End Using

      ' selection markers
      If Kind = FlatButtonKind.Nav AndAlso _selected Then
         Using b As New SolidBrush(Theme.Accent)
            g.FillRectangle(b, 0, 6, 3, Height - 12)
         End Using
      ElseIf Kind = FlatButtonKind.Tab AndAlso _selected Then
         Using b As New SolidBrush(Theme.Accent)
            g.FillRectangle(b, 8, Height - 3, Width - 16, 3)
         End Using
      End If

      ' content: [glyph] text - left-aligned for Nav, centred otherwise
      If _iconFont Is Nothing Then _iconFont = IconFont(Font.Size + 1.5F)
      Dim hasGlyph As Boolean = _glyph.Length > 0
      Dim hasText As Boolean = Text.Length > 0
      Dim glyphW As Integer = If(hasGlyph, CInt(_iconFont.Size * 1.9F), 0)
      Dim gap As Integer = If(hasGlyph AndAlso hasText, 8, 0)
      Dim textW As Integer = If(hasText, TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width, 0)

      Dim x As Integer
      If Kind = FlatButtonKind.Nav Then
         x = 18
      Else
         x = Math.Max(4, (Width - (glyphW + gap + textW)) \ 2)
      End If

      If hasGlyph Then
         Using b As New SolidBrush(c.Fore), sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit
            g.DrawString(_glyph, _iconFont, b, New RectangleF(x, 0, glyphW, Height + 1), sf)
         End Using
         x += glyphW + gap
      End If
      If hasText Then
         Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.NoPadding Or
                                        TextFormatFlags.EndEllipsis Or TextFormatFlags.SingleLine
         TextRenderer.DrawText(g, Text, Font, New Rectangle(x, 0, Math.Max(0, Width - x - 4), Height), c.Fore, flags)
      End If

      ' keyboard focus cue
      If Focused AndAlso ShowFocusCues AndAlso Kind <> FlatButtonKind.Nav Then
         Dim r As Rectangle = ClientRectangle
         r.Inflate(-3, -3)
         ControlPaint.DrawFocusRectangle(g, r)
      End If
   End Sub

End Class

'--------------------------------------------------------------------------------------------------
' Bloodlines v2: PhotoBox.vb: a person's photo with rounded corners (or a silhouette when there
'    is none), with a "click to change" hint on hover.
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Public Class PhotoBox
   Inherits Control

   Private _image As Image
   Private _hover As Boolean
   Private _accent As Color = Theme.UnknownColor

   Public Sub New()
      SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
               ControlStyles.ResizeRedraw, True)
      Size = New Size(180, 220)
      Font = UiFont(9F)
      Cursor = Cursors.Hand
   End Sub

   ' The photo shown; the PhotoBox does not dispose it.
   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property Image As Image
      Get
         Return _image
      End Get
      Set(value As Image)
         _image = value
         Invalidate()
      End Set
   End Property

   ' Colour of the frame (the person's sex colour).
   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property AccentColor As Color
      Get
         Return _accent
      End Get
      Set(value As Color)
         _accent = value
         Invalidate()
      End Set
   End Property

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

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim g As Graphics = e.Graphics
      g.SmoothingMode = SmoothingMode.AntiAlias
      g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Theme.Surface))

      Dim r As New RectangleF(1.5F, 1.5F, Width - 3.0F, Height - 3.0F)
      Using path As GraphicsPath = RoundedRect(r, 10)
         Dim state As GraphicsState = g.Save()
         g.SetClip(path, CombineMode.Intersect)
         If _image Is Nothing Then
            DrawSilhouette(g, r, Color.FromArgb(222, 227, 234), Color.FromArgb(176, 184, 196))
         Else
            DrawCropped(g, _image, r)
         End If
         If _hover AndAlso Enabled Then
            Dim band As New RectangleF(r.X, r.Bottom - 34, r.Width, 34)
            Using b As New SolidBrush(Color.FromArgb(150, 20, 26, 36))
               g.FillRectangle(b, band)
            End Using
            TextRenderer.DrawText(g, If(_image Is Nothing, "Click to add a photo", "Click to change"), Font,
                                  Rectangle.Round(band), Color.White, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
         End If
         g.Restore(state)
         Using p As New Pen(_accent, 3)
            g.DrawPath(p, path)
         End Using
      End Using
   End Sub

End Class

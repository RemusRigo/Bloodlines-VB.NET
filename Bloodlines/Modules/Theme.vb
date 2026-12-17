'--------------------------------------------------------------------------------------------------
' Bloodlines v2: Theme.vb: colours, fonts, icon glyphs and drawing helpers shared by the new UI
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------

Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices

Friend Module Theme

   ' --- palette ---
   Public ReadOnly Sidebar As Color = Color.FromArgb(24, 32, 46)
   Public ReadOnly SidebarHover As Color = Color.FromArgb(38, 49, 68)
   Public ReadOnly SidebarActive As Color = Color.FromArgb(50, 63, 86)
   Public ReadOnly SidebarText As Color = Color.FromArgb(214, 221, 232)
   Public ReadOnly SidebarMuted As Color = Color.FromArgb(122, 136, 158)

   Public ReadOnly Accent As Color = Color.FromArgb(178, 34, 52)        ' "bloodline" crimson
   Public ReadOnly AccentHover As Color = Color.FromArgb(198, 52, 70)
   Public ReadOnly AccentPressed As Color = Color.FromArgb(150, 26, 42)
   Public ReadOnly AccentLight As Color = Color.FromArgb(252, 236, 238)

   Public ReadOnly Surface As Color = Color.White
   Public ReadOnly Canvas As Color = Color.FromArgb(243, 245, 248)
   Public ReadOnly Border As Color = Color.FromArgb(218, 223, 230)
   Public ReadOnly HoverFill As Color = Color.FromArgb(236, 239, 244)
   Public ReadOnly TextColor As Color = Color.FromArgb(30, 38, 52)
   Public ReadOnly TextMuted As Color = Color.FromArgb(108, 117, 133)
   Public ReadOnly Danger As Color = Color.FromArgb(205, 38, 38)
   Public ReadOnly ErrorFill As Color = Color.FromArgb(254, 236, 236)
   Public ReadOnly LinkBlue As Color = Color.FromArgb(37, 99, 235)

   Public ReadOnly MaleColor As Color = Color.FromArgb(59, 130, 246)
   Public ReadOnly FemaleColor As Color = Color.FromArgb(236, 72, 153)
   Public ReadOnly UnknownColor As Color = Color.FromArgb(160, 168, 180)

   Public Function SexColor(sex As Person.SexType?) As Color
      If Not sex.HasValue Then Return UnknownColor
      Return If(sex.Value = Person.SexType.Male, MaleColor, FemaleColor)
   End Function

   ' --- icon glyphs (Segoe MDL2 Assets, part of Windows 10/11) ---
   Public Const IconFontName As String = "Segoe MDL2 Assets"
   Public ReadOnly GlyphAdd As String = ChrW(&HE710)
   Public ReadOnly GlyphEdit As String = ChrW(&HE70F)
   Public ReadOnly GlyphDelete As String = ChrW(&HE74D)
   Public ReadOnly GlyphPeople As String = ChrW(&HE716)
   Public ReadOnly GlyphContact As String = ChrW(&HE77B)
   Public ReadOnly GlyphAddPerson As String = ChrW(&HE8FA)
   Public ReadOnly GlyphPrint As String = ChrW(&HE749)
   Public ReadOnly GlyphSettings As String = ChrW(&HE713)
   Public ReadOnly GlyphInfo As String = ChrW(&HE946)
   Public ReadOnly GlyphSearch As String = ChrW(&HE721)
   Public ReadOnly GlyphZoomIn As String = ChrW(&HE8A3)
   Public ReadOnly GlyphZoomOut As String = ChrW(&HE71F)
   Public ReadOnly GlyphFit As String = ChrW(&HE9A6)
   Public ReadOnly GlyphHome As String = ChrW(&HE80F)
   Public ReadOnly GlyphTree As String = ChrW(&HF003)
   Public ReadOnly GlyphList As String = ChrW(&HE8FD)
   Public ReadOnly GlyphImage As String = ChrW(&HEB9F)
   Public ReadOnly GlyphFolder As String = ChrW(&HED25)
   Public ReadOnly GlyphClose As String = ChrW(&HE711)
   Public ReadOnly GlyphCalendar As String = ChrW(&HEC92)
   Public ReadOnly GlyphHeart As String = ChrW(&HEB51)

   ' --- fonts ---
   Public Function UiFont(size As Single, Optional style As FontStyle = FontStyle.Regular) As Font
      Return New Font("Segoe UI", size, style)
   End Function

   Public Function SemiboldFont(size As Single) As Font
      Return New Font("Segoe UI Semibold", size)
   End Function

   Public Function IconFont(size As Single) As Font
      Return New Font(IconFontName, size)
   End Function

   ' --- drawing helpers ---

   ' A rectangle with rounded corners; radius 0 gives a plain rectangle.
   Public Function RoundedRect(r As RectangleF, radius As Single) As GraphicsPath
      Dim path As New GraphicsPath()
      Dim d As Single = Math.Min(radius * 2, Math.Min(r.Width, r.Height))
      If d <= 0 Then
         path.AddRectangle(r)
         Return path
      End If
      path.AddArc(r.X, r.Y, d, d, 180, 90)
      path.AddArc(r.Right - d, r.Y, d, d, 270, 90)
      path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
      path.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
      path.CloseFigure()
      Return path
   End Function

   Public Function RoundedRect(r As Rectangle, radius As Single) As GraphicsPath
      Return RoundedRect(New RectangleF(r.X, r.Y, r.Width, r.Height), radius)
   End Function

   ' Draws an icon glyph centred in `r`.
   Public Sub DrawGlyph(g As Graphics, glyph As String, font As Font, color As Color, r As RectangleF)
      Using b As New SolidBrush(color), sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
         g.DrawString(glyph, font, b, r, sf)
      End Using
   End Sub

   ' Photo placeholder: a grey silhouette filling `r`.
   Public Sub DrawSilhouette(g As Graphics, r As RectangleF, back As Color, fore As Color)
      Using b As New SolidBrush(back)
         g.FillRectangle(b, r)
      End Using
      Dim state As GraphicsState = g.Save()
      g.SetClip(r, CombineMode.Intersect)
      Using b As New SolidBrush(fore)
         Dim head As Single = Math.Min(r.Width, r.Height) * 0.42F
         Dim cx As Single = r.X + r.Width / 2
         Dim top As Single = r.Y + r.Height * 0.2F
         g.FillEllipse(b, cx - head / 2, top, head, head)
         Dim bodyW As Single = r.Width * 0.78F
         g.FillEllipse(b, cx - bodyW / 2, top + head + r.Height * 0.04F, bodyW, r.Height)
      End Using
      g.Restore(state)
   End Sub

   ' Draws `img` into `r`, cropped to fill it (biased toward the top, so faces stay in).
   Public Sub DrawCropped(g As Graphics, img As Image, r As RectangleF)
      Dim scale As Double = Math.Max(r.Width / img.Width, r.Height / img.Height)
      Dim sw As Integer = Math.Max(1, Math.Min(img.Width, CInt(r.Width / scale)))
      Dim sh As Integer = Math.Max(1, Math.Min(img.Height, CInt(r.Height / scale)))
      Dim src As New Rectangle((img.Width - sw) \ 2, (img.Height - sh) \ 4, sw, sh)
      Dim oldMode As InterpolationMode = g.InterpolationMode
      g.InterpolationMode = InterpolationMode.HighQualityBilinear
      g.DrawImage(img, r, src, GraphicsUnit.Pixel)
      g.InterpolationMode = oldMode
   End Sub

   ' A small round dot per sex, for list views: keys "M", "F" and "U".
   Public Function CreateSexImageList() As ImageList
      Dim il As New ImageList With {.ImageSize = New Size(12, 12), .ColorDepth = ColorDepth.Depth32Bit}
      For Each item In {("M", MaleColor), ("F", FemaleColor), ("U", UnknownColor)}
         Dim bmp As New Bitmap(12, 12)
         Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            Using b As New SolidBrush(item.Item2)
               g.FillEllipse(b, 2, 2, 8, 8)
            End Using
         End Using
         il.Images.Add(item.Item1, bmp)
      Next
      Return il
   End Function

   Public Function SexKey(sex As Person.SexType?) As String
      If Not sex.HasValue Then Return "U"
      Return If(sex.Value = Person.SexType.Male, "M", "F")
   End Function

   ' Loads an embedded image (see the .vbproj); Nothing if the resource is missing.
   Public Function LoadImage(name As String) As Image
      Using res = GetType(Theme).Assembly.GetManifestResourceStream(name)
         If res Is Nothing Then Return Nothing
         Using img = Image.FromStream(res)
            Return New Bitmap(img)
         End Using
      End Using
   End Function

   ' Loads a photo file as an in-memory copy (no file lock), downscaled to at most `maxHeight`.
   ' Nothing if the file is missing or unreadable.
   Public Function LoadPhoto(file As String, maxHeight As Integer) As Image
      If String.IsNullOrEmpty(file) OrElse Not IO.File.Exists(file) Then Return Nothing
      Try
         Using fs As New IO.FileStream(file, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.Read)
            Using src As Image = Image.FromStream(fs)
               ' a phone photo is stored unrotated plus an EXIF orientation tag (FamilyTree.SavePhoto applies it too)
               Const ExifOrientation As Integer = &H112
               If src.PropertyIdList.Contains(ExifOrientation) Then
                  Select Case src.GetPropertyItem(ExifOrientation).Value(0)
                     Case 3 : src.RotateFlip(RotateFlipType.Rotate180FlipNone)
                     Case 6 : src.RotateFlip(RotateFlipType.Rotate90FlipNone)
                     Case 8 : src.RotateFlip(RotateFlipType.Rotate270FlipNone)
                  End Select
               End If
               Dim h As Integer = Math.Min(src.Height, maxHeight)
               Dim w As Integer = Math.Max(1, CInt(src.Width * (h / src.Height)))
               Dim bmp As New Bitmap(w, h)
               Using g As Graphics = Graphics.FromImage(bmp)
                  g.InterpolationMode = InterpolationMode.HighQualityBicubic
                  g.DrawImage(src, 0, 0, w, h)
               End Using
               Return bmp
            End Using
         End Using
      Catch ex As Exception When TypeOf ex Is IO.IOException OrElse TypeOf ex Is ArgumentException OrElse
                                 TypeOf ex Is OutOfMemoryException OrElse TypeOf ex Is UnauthorizedAccessException
         Return Nothing
      End Try
   End Function

   ' --- text box cue banners ---
#If NETFRAMEWORK Then
   Private Const EM_SETCUEBANNER As Integer = &H1501

   <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
   Private Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As String) As IntPtr
   End Function
#End If

   ' Grey hint text shown while the text box is empty (TextBox.PlaceholderText is .NET 5+ only).
   Public Sub SetPlaceholder(txtBox As TextBox, text As String)
#If NETFRAMEWORK Then
      SendMessage(txtBox.Handle, EM_SETCUEBANNER, New IntPtr(1), text)   ' wParam 1: keep showing while focused
#Else
      txtBox.PlaceholderText = text
#End If
   End Sub

   ' --- dates ---
   ' Dates are typed as text (so any year works, unlike a DateTimePicker which stops at 1753)
   ' and always shown as yyyy-MM-dd.
   Private ReadOnly DateFormats() As String = {"yyyy-MM-dd", "yyyy-M-d", "yyyy.MM.dd", "yyyy/MM/dd",
                                               "dd.MM.yyyy", "d.M.yyyy", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy"}

   Public Function FormatDate(d As Date?) As String
      Return If(d.HasValue, d.Value.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture), "")
   End Function

   ' True when `text` is empty (result Nothing) or a valid date (result = that day).
   Public Function TryParseDate(text As String, ByRef result As Date?) As Boolean
      result = Nothing
      Dim t As String = If(text, "").Trim()
      If t.Length = 0 Then Return True
      Dim d As Date
      If Date.TryParseExact(t, DateFormats, Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, d) OrElse
         Date.TryParse(t, Globalization.CultureInfo.CurrentCulture, Globalization.DateTimeStyles.None, d) Then
         result = d.Date
         Return True
      End If
      Return False
   End Function

   ' --- menus ---
   ' A flat, light renderer for context menus.
   Public Function CreateMenuRenderer() As ToolStripRenderer
      Return New ToolStripProfessionalRenderer(New MenuColors()) With {.RoundedEdges = False}
   End Function

   Private NotInheritable Class MenuColors
      Inherits ProfessionalColorTable
      Public Overrides ReadOnly Property MenuItemSelected As Color
         Get
            Return HoverFill
         End Get
      End Property
      Public Overrides ReadOnly Property MenuItemBorder As Color
         Get
            Return HoverFill
         End Get
      End Property
      Public Overrides ReadOnly Property MenuBorder As Color
         Get
            Return Border
         End Get
      End Property
      Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
         Get
            Return Surface
         End Get
      End Property
      Public Overrides ReadOnly Property ImageMarginGradientBegin As Color
         Get
            Return Surface
         End Get
      End Property
      Public Overrides ReadOnly Property ImageMarginGradientMiddle As Color
         Get
            Return Surface
         End Get
      End Property
      Public Overrides ReadOnly Property ImageMarginGradientEnd As Color
         Get
            Return Surface
         End Get
      End Property
      Public Overrides ReadOnly Property SeparatorDark As Color
         Get
            Return Border
         End Get
      End Property
   End Class

End Module

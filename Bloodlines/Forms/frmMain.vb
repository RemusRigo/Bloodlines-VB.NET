'--------------------------------------------------------------------------------------------------
' Bloodlines v2: frmMain.vb: main window
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------
' Layout: a dark sidebar (family trees, views, tools), a header with the open tree's name, and
' the content area that shows the tree chart, the Members list, or a welcome screen.
'--------------------------------------------------------------------------------------------------

Imports System.Drawing.Imaging
Imports System.IO

Public Class frmMain

   Private ReadOnly _settings As New AppSettings()
   Private _tree As FamilyTree
   Private _chart As ucTreeChart              ' the chart, while it is shown
   Private _members As ucMembers              ' the Members list, while it is shown
   Private _lastFocusId As Integer = -1       ' chart's selected person, kept while switching views
   Private _suppressTreeSelect As Boolean
   Private _hoverTree As Integer = -1
   Private _treeFont As Font
   Private _treeGlyphFont As Font

   ' --------------------------------------------------------------- load ---

   Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Text = AppData.appTitle
      Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
      lblAppVersion.Text = AppData.appVersion
      lblAppVersion.Left = lblAppName.Right + 2

      btnNewTree.Glyph = GlyphAdd
      btnNavTree.Glyph = GlyphTree
      btnNavMembers.Glyph = GlyphPeople
      btnNavAdd.Glyph = GlyphAddPerson
      btnNavPrint.Glyph = GlyphPrint
      btnNavExport.Glyph = GlyphImage
      btnNavSettings.Glyph = GlyphSettings
      btnNavAbout.Glyph = GlyphInfo
      btnWelcomeNew.Glyph = GlyphAdd
      tip.SetToolTip(btnNavTree, "Show the tree chart (Ctrl+1)")
      tip.SetToolTip(btnNavMembers, "Show everyone as a list (Ctrl+2)")
      tip.SetToolTip(btnNavAdd, "Add a person to this tree (Ctrl+N)")
      tip.SetToolTip(btnNavPrint, "Print the tree chart (Ctrl+P)")
      tip.SetToolTip(btnNavExport, "Save the tree chart as a PNG or JPG image (Ctrl+E)")

      _treeFont = UiFont(10.0F)
      _treeGlyphFont = IconFont(11.0F)

      _settings.LoadSettings()
      RefreshTreeList(Nothing)
      CenterWelcome()
      UpdateUi()

      If _settings.ReopenLastTree AndAlso Not String.IsNullOrEmpty(_settings.LastTree) AndAlso
         File.Exists(FamilyTree.PathFor(_settings.LastTree)) Then
         OpenTree(_settings.LastTree)
      Else
         SetStatus("Ready.")
      End If
   End Sub

   Private Sub frmMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
      _treeFont?.Dispose()
      _treeGlyphFont?.Dispose()
   End Sub

   Private Sub frmMain_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
      If Not e.Control Then Return
      Select Case e.KeyCode
         Case Keys.D1 : If btnNavTree.Enabled Then ShowChart()
         Case Keys.D2 : If btnNavMembers.Enabled Then ShowMembers()
         Case Keys.N : If btnNavAdd.Enabled Then AddPerson()
         Case Keys.P : If btnNavPrint.Enabled Then PrintChart()
         Case Keys.E : If btnNavExport.Enabled Then ExportChart()
         Case Else : Return
      End Select
      e.Handled = True
      e.SuppressKeyPress = True
   End Sub

   Private Sub SetStatus(text As String)
      lblStatus.Text = text
   End Sub

   ' Enables what makes sense now and marks the current view in the sidebar.
   Private Sub UpdateUi()
      Dim hasTree As Boolean = _tree IsNot Nothing
      btnNavTree.Enabled = hasTree
      btnNavMembers.Enabled = hasTree
      btnNavAdd.Enabled = hasTree
      btnNavPrint.Enabled = _chart IsNot Nothing AndAlso _chart.HasChart
      btnNavExport.Enabled = btnNavPrint.Enabled
      btnNavTree.Selected = _chart IsNot Nothing
      btnNavMembers.Selected = _members IsNot Nothing
      pnlWelcome.Visible = Not hasTree

      If Not hasTree Then
         lblTreeName.Text = "Bloodlines"
         lblTreeInfo.Text = "No family tree open."
         Return
      End If
      lblTreeName.Text = _tree.Name
      Dim count As Integer = _tree.People.Count
      Dim info As String = $"{count} {If(count = 1, "person", "people")}"
      If _chart IsNot Nothing Then info &= "   ·   View: " & AppSettings.ViewModeName(_settings.ViewMode)
      lblTreeInfo.Text = info
   End Sub

   ' Thin borders under the header and above the status bar.
   Private Sub pnlHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlHeader.Paint
      Using p As New Pen(Theme.Border)
         e.Graphics.DrawLine(p, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1)
      End Using
   End Sub

   Private Sub pnlStatus_Paint(sender As Object, e As PaintEventArgs) Handles pnlStatus.Paint
      Using p As New Pen(Theme.Border)
         e.Graphics.DrawLine(p, 0, 0, pnlStatus.Width, 0)
      End Using
   End Sub

   Private Sub pnlWelcome_Resize(sender As Object, e As EventArgs) Handles pnlWelcome.Resize
      CenterWelcome()
   End Sub

   Private Sub CenterWelcome()
      Dim cx As Integer = pnlWelcome.ClientSize.Width \ 2
      Dim top As Integer = Math.Max(20, pnlWelcome.ClientSize.Height \ 2 - 90)
      lblWelcomeTitle.Location = New Point(cx - lblWelcomeTitle.Width \ 2, top)
      lblWelcomeText.Location = New Point(cx - lblWelcomeText.Width \ 2, top + 44)
      btnWelcomeNew.Location = New Point(cx - btnWelcomeNew.Width \ 2, top + 104)
   End Sub

   ' -------------------------------------------------------- tree list ---

   ' Fills the sidebar list from the Trees folder and selects `selectName` (without opening it).
   Private Sub RefreshTreeList(selectName As String)
      _suppressTreeSelect = True
      lstTrees.BeginUpdate()
      lstTrees.Items.Clear()
      For Each name As String In FamilyTree.ListTrees()
         lstTrees.Items.Add(name)
      Next
      lstTrees.SelectedIndex = If(selectName Is Nothing, -1, IndexOfTree(selectName))
      lstTrees.EndUpdate()
      _suppressTreeSelect = False
   End Sub

   Private Function IndexOfTree(name As String) As Integer
      For i As Integer = 0 To lstTrees.Items.Count - 1
         If String.Equals(CStr(lstTrees.Items(i)), name, StringComparison.OrdinalIgnoreCase) Then Return i
      Next
      Return -1
   End Function

   Private Sub lstTrees_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstTrees.SelectedIndexChanged
      lstTrees.Invalidate()
      If _suppressTreeSelect OrElse lstTrees.SelectedItem Is Nothing Then Return
      Dim name As String = CStr(lstTrees.SelectedItem)
      If _tree IsNot Nothing AndAlso String.Equals(name, _tree.Name, StringComparison.OrdinalIgnoreCase) Then Return
      OpenTree(name)
   End Sub

   Private Sub lstTrees_DrawItem(sender As Object, e As DrawItemEventArgs) Handles lstTrees.DrawItem
      If e.Index < 0 Then Return
      Dim g As Graphics = e.Graphics
      Dim selected As Boolean = (e.State And DrawItemState.Selected) = DrawItemState.Selected
      Dim back As Color = If(selected, Theme.SidebarActive, If(e.Index = _hoverTree, Theme.SidebarHover, Theme.Sidebar))
      Using b As New SolidBrush(back)
         g.FillRectangle(b, e.Bounds)
      End Using
      If selected Then
         Using b As New SolidBrush(Theme.Accent)
            g.FillRectangle(b, e.Bounds.X, e.Bounds.Y + 6, 3, e.Bounds.Height - 12)
         End Using
      End If
      Dim fore As Color = If(selected, Color.White, Theme.SidebarText)
      g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit
      DrawGlyph(g, GlyphFolder, _treeGlyphFont, If(selected, Theme.AccentHover, Theme.SidebarMuted),
                New RectangleF(e.Bounds.X + 14, e.Bounds.Y, 24, e.Bounds.Height))
      TextRenderer.DrawText(g, CStr(lstTrees.Items(e.Index)), _treeFont,
                            New Rectangle(e.Bounds.X + 44, e.Bounds.Y, e.Bounds.Width - 52, e.Bounds.Height), fore,
                            TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
   End Sub

   Private Sub lstTrees_MouseMove(sender As Object, e As MouseEventArgs) Handles lstTrees.MouseMove
      Dim i As Integer = lstTrees.IndexFromPoint(e.Location)
      If i = _hoverTree Then Return
      _hoverTree = i
      lstTrees.Invalidate()
   End Sub

   Private Sub lstTrees_MouseLeave(sender As Object, e As EventArgs) Handles lstTrees.MouseLeave
      _hoverTree = -1
      lstTrees.Invalidate()
   End Sub

   ' ------------------------------------------------------- open / new ---

   ' Loads a tree by name and shows its chart. False if it couldn't be loaded.
   Private Function OpenTree(name As String) As Boolean
      Dim loaded As FamilyTree
      Try
         loaded = FamilyTree.Load(FamilyTree.PathFor(name))
      Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
         ' IOException also covers InvalidDataException (corrupt/newer-format file)
         MessageBox.Show(Me, ex.Message, "Open family tree", MessageBoxButtons.OK, MessageBoxIcon.Error)
         RefreshTreeList(_tree?.Name)
         Return False
      End Try

      ClearView()
      _tree = loaded
      _lastFocusId = -1
      _settings.LastTree = _tree.Name
      _settings.SaveSettings()
      RefreshTreeList(_tree.Name)
      Text = AppData.appTitle & "  ·  " & _tree.Name
      SetStatus($"Opened {_tree.Name}: {_tree.People.Count} people.")
      ShowChart()
      Return True
   End Function

   Private Sub btnNewTree_Click(sender As Object, e As EventArgs) Handles btnNewTree.Click, btnWelcomeNew.Click
      NewTree()
   End Sub

   Private Sub NewTree()
      Dim name As String = frmInput.Ask(Me, "New family tree", "Name of the new family tree, e.g. the family name:")
      If String.IsNullOrEmpty(name) Then Return
      If name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 Then
         MessageBox.Show(Me, "A tree name can't contain any of these characters: \ / : * ? "" < > |", "New family tree",
                         MessageBoxButtons.OK, MessageBoxIcon.Warning)
         Return
      End If
      If File.Exists(FamilyTree.PathFor(name)) Then
         MessageBox.Show(Me, $"A tree named '{name}' already exists.", "New family tree", MessageBoxButtons.OK, MessageBoxIcon.Warning)
         Return
      End If

      Dim created As New FamilyTree(name)
      If Not created.TrySave() Then Return   ' create the file now, so it is listed and can be linked to
      If OpenTree(name) Then SetStatus($"Created {name}. Add the first person with ""Add person"".")
   End Sub

   ' Raised from inside the chart's own mouse handler, and OpenTree disposes that chart,
   ' so defer to the next message-loop tick.
   Private Sub Chart_OpenTreeRequested(treeName As String)
      BeginInvoke(Sub() OpenLinkedTree(treeName))
   End Sub

   Private Sub OpenLinkedTree(treeName As String)
      If _tree IsNot Nothing AndAlso String.Equals(treeName, _tree.Name, StringComparison.OrdinalIgnoreCase) Then Return
      If Not File.Exists(FamilyTree.PathFor(treeName)) Then
         MessageBox.Show(Me, $"The linked tree '{treeName}' was not found in{Environment.NewLine}{FamilyTree.TreesFolder}",
                         "Open linked tree", MessageBoxButtons.OK, MessageBoxIcon.Warning)
         Return
      End If
      OpenTree(treeName)
   End Sub

   ' -------------------------------------------------------------- views ---

   ' Removes and disposes the current view, remembering the chart's selected person.
   Private Sub ClearView()
      If _chart IsNot Nothing Then
         _lastFocusId = _chart.FocusID
         pnlContent.Controls.Remove(_chart)
         _chart.Dispose()
         _chart = Nothing
      End If
      If _members IsNot Nothing Then
         pnlContent.Controls.Remove(_members)
         _members.Dispose()
         _members = Nothing
      End If
   End Sub

   Private Sub ShowChart(Optional focusId As Integer = -1)
      If _tree Is Nothing Then Return
      ClearView()
      _chart = New ucTreeChart With {
         .Dock = DockStyle.Fill,
         .Tree = _tree,
         .ViewMode = _settings.ViewMode,
         .InitialFocusID = If(focusId >= 0, focusId, _lastFocusId)}
      AddHandler _chart.OpenTreeRequested, AddressOf Chart_OpenTreeRequested
      AddHandler _chart.PeopleChanged, Sub() UpdateUi()
      pnlContent.Controls.Add(_chart)
      _chart.BringToFront()
      UpdateUi()
   End Sub

   Private Sub ShowMembers()
      If _tree Is Nothing Then Return
      ClearView()
      _members = New ucMembers With {.Dock = DockStyle.Fill, .Tree = _tree}
      AddHandler _members.PeopleChanged, Sub() UpdateUi()
      AddHandler _members.ShowInTreeRequested, Sub(id As Integer) BeginInvoke(Sub() ShowChart(id))
      pnlContent.Controls.Add(_members)
      _members.BringToFront()
      UpdateUi()
   End Sub

   Private Sub btnNavTree_Click(sender As Object, e As EventArgs) Handles btnNavTree.Click
      If _chart Is Nothing Then ShowChart()
   End Sub

   Private Sub btnNavMembers_Click(sender As Object, e As EventArgs) Handles btnNavMembers.Click
      If _members Is Nothing Then ShowMembers()
   End Sub

   Private Sub btnNavAdd_Click(sender As Object, e As EventArgs) Handles btnNavAdd.Click
      AddPerson()
   End Sub

   Private Sub AddPerson()
      If _tree Is Nothing Then Return
      Dim added As Person
      Using dlg As New frmPersonEditor(_tree, Nothing)
         If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
         added = dlg.Person
      End Using
      SetStatus($"Added {added?.DisplayName}.")
      If _members IsNot Nothing Then _members.ReloadData()
      If _chart IsNot Nothing Then
         _chart.ReloadData()
         If _tree.People.Count = 1 AndAlso added IsNot Nothing Then _chart.FocusOn(added.ID)
      End If
      UpdateUi()
   End Sub

   ' ------------------------------------------------------------- tools ---

   Private Sub btnNavPrint_Click(sender As Object, e As EventArgs) Handles btnNavPrint.Click
      PrintChart()
   End Sub

   Private Sub btnNavExport_Click(sender As Object, e As EventArgs) Handles btnNavExport.Click
      ExportChart()
   End Sub

   ' Prints the whole tree chart (one page, or tiled across pages).
   Private Sub PrintChart()
      If _chart Is Nothing OrElse Not _chart.HasChart Then Return
      Using doc = _chart.CreatePrintDocument(_tree.Name & " Family Tree")
         Using dlgPrint As New PrintDialog With {.Document = doc, .UseEXDialog = True}
            If dlgPrint.ShowDialog(Me) <> DialogResult.OK Then Return
         End Using
         Using dlgPreview As New PrintPreviewDialog With {.Document = doc, .WindowState = FormWindowState.Maximized}
            dlgPreview.ShowDialog(Me)
         End Using
      End Using
   End Sub

   ' Saves the whole tree chart (at the current zoom) as PNG or JPG.
   Private Sub ExportChart()
      If _chart Is Nothing OrElse Not _chart.HasChart Then Return
      Using dlg As New SaveFileDialog With {
         .Title = "Export tree as image",
         .Filter = "PNG image (*.png)|*.png|JPEG image (*.jpg)|*.jpg",
         .FileName = _tree.Name & " Family Tree",
         .AddExtension = True}
         If dlg.ShowDialog(Me) <> DialogResult.OK Then Return

         Dim fmt As ImageFormat = If(dlg.FilterIndex = 2, ImageFormat.Jpeg, ImageFormat.Png)
         Try
            Using bmp As Bitmap = _chart.RenderChart()
               bmp.Save(dlg.FileName, fmt)
               SetStatus($"Exported {bmp.Width} x {bmp.Height} px to {dlg.FileName}")
            End Using
         Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is Runtime.InteropServices.ExternalException
            MessageBox.Show(Me, ex.Message, "Export tree", MessageBoxButtons.OK, MessageBoxIcon.Error)
         End Try
      End Using
   End Sub

   Private Sub btnNavSettings_Click(sender As Object, e As EventArgs) Handles btnNavSettings.Click
      Using dlg As New frmSettings With {.Settings = _settings}
         If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
      End Using
      _settings.SaveSettings()
      If _chart IsNot Nothing Then _chart.ViewMode = _settings.ViewMode
      UpdateUi()
      SetStatus("View: " & AppSettings.ViewModeName(_settings.ViewMode))
   End Sub

   Private Sub btnNavAbout_Click(sender As Object, e As EventArgs) Handles btnNavAbout.Click
      Using dlg As New frmAbout()
         dlg.ShowDialog(Me)
      End Using
   End Sub

End Class

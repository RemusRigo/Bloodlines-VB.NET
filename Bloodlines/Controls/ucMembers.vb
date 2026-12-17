'--------------------------------------------------------------------------------------------------
' Bloodlines v2: ucMembers.vb: everyone in the tree, as a searchable, sortable table
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports RelationType = Bloodlines.Relationship.RelationType

Public Class ucMembers

   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property Tree As FamilyTree

   ' Raised after people were added, edited or deleted here.
   Public Event PeopleChanged As EventHandler
   ' Raised by "Show in tree": the host switches to the chart centred on that person.
   Public Event ShowInTreeRequested(personId As Integer)

   ' Column indexes, in the order the columns are added in Load.
   Private Const ColID As Integer = 0
   Private Const ColSex As Integer = 3
   Private Const ColBorn As Integer = 4
   Private Const ColDied As Integer = 6

   Private ReadOnly _sorter As New MemberComparer()
   Private _titles() As String          ' column titles without the sort arrow
   Private _menu As ContextMenuStrip

   ' Sorts by one column. IDs and dates compare by value, everything else as text. Blank cells
   ' always go last, in either direction, and ties fall back to ID so the order is stable.
   Private NotInheritable Class MemberComparer
      Implements IComparer

      Public Column As Integer = ColID
      Public Descending As Boolean

      Public Function Compare(x As Object, y As Object) As Integer Implements IComparer.Compare
         Dim a As ListViewItem = DirectCast(x, ListViewItem), b As ListViewItem = DirectCast(y, ListViewItem)
         Dim pa As Person = DirectCast(a.Tag, Person), pb As Person = DirectCast(b.Tag, Person)

         Dim ea As Boolean = IsBlank(a, pa), eb As Boolean = IsBlank(b, pb)
         If ea <> eb Then Return If(ea, 1, -1)

         Dim result As Integer = 0
         If Not ea Then
            Select Case Column
               Case ColID : result = pa.ID.CompareTo(pb.ID)
               Case ColBorn : result = pa.BirthDate.Value.CompareTo(pb.BirthDate.Value)
               Case ColDied : result = pa.DeathDate.Value.CompareTo(pb.DeathDate.Value)
               Case Else : result = String.Compare(a.SubItems(Column).Text, b.SubItems(Column).Text, StringComparison.CurrentCultureIgnoreCase)
            End Select
            If Descending Then result = -result
         End If
         If result = 0 Then result = pa.ID.CompareTo(pb.ID)
         Return result
      End Function

      Private Function IsBlank(item As ListViewItem, p As Person) As Boolean
         Select Case Column
            Case ColID : Return False
            Case ColBorn : Return Not p.BirthDate.HasValue
            Case ColDied : Return Not p.DeathDate.HasValue
            Case ColSex : Return Not p.Sex.HasValue
            Case Else : Return String.IsNullOrWhiteSpace(item.SubItems(Column).Text)
         End Select
      End Function
   End Class

   Private Sub ucMembers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      btnAdd.Glyph = GlyphAddPerson
      btnEdit.Glyph = GlyphEdit
      btnDelete.Glyph = GlyphDelete
      SetPlaceholder(txtSearch, "Search by name, place, year or ID")
      lvMembers.SmallImageList = CreateSexImageList()

      lvMembers.Columns.Add("ID", 56)
      lvMembers.Columns.Add("First name", 120)
      lvMembers.Columns.Add("Last name", 120)
      lvMembers.Columns.Add("Sex", 60)
      lvMembers.Columns.Add("Born", 96)
      lvMembers.Columns.Add("Birth place", 130)
      lvMembers.Columns.Add("Died", 96)
      lvMembers.Columns.Add("Father", 150)
      lvMembers.Columns.Add("Mother", 150)
      lvMembers.Columns.Add("Spouses & partners", 240)
      _titles = lvMembers.Columns.Cast(Of ColumnHeader)().Select(Function(c) c.Text).ToArray()

      _menu = New ContextMenuStrip With {.Renderer = CreateMenuRenderer(), .Font = UiFont(9.5F)}
      _menu.Items.Add("Edit...", Nothing, Sub() EditSelected())
      _menu.Items.Add("Show in tree", Nothing, Sub()
                                                    Dim p As Person = SelectedPerson()
                                                    If p IsNot Nothing Then RaiseEvent ShowInTreeRequested(p.ID)
                                                 End Sub)
      _menu.Items.Add(New ToolStripSeparator())
      _menu.Items.Add("Delete...", Nothing, Sub() DeleteSelected()).ForeColor = Theme.Danger
      lvMembers.ContextMenuStrip = _menu

      ReloadData()
      lvMembers.ListViewItemSorter = _sorter
      ShowSortArrow()
   End Sub

   Private Sub ucMembers_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
      _menu?.Dispose()
      lvMembers.SmallImageList?.Dispose()
   End Sub

   ' Re-reads the tree into the list (keeps the search text and the selection).
   Public Sub ReloadData()
      Dim keepId As Integer = If(SelectedPerson()?.ID, -1)
      Dim words() As String = txtSearch.Text.Trim().Split({" "c}, StringSplitOptions.RemoveEmptyEntries)

      lvMembers.BeginUpdate()
      lvMembers.Items.Clear()
      Dim shown As Integer = 0
      If Tree IsNot Nothing Then
         For Each p As Person In Tree.People
            Dim item As ListViewItem = MakeItem(p)
            If Not words.All(Function(w) item.SubItems.Cast(Of ListViewItem.ListViewSubItem)().Any(Function(s) s.Text.IndexOf(w, StringComparison.CurrentCultureIgnoreCase) >= 0)) Then Continue For
            lvMembers.Items.Add(item)
            If p.ID = keepId Then item.Selected = True
            shown += 1
         Next
      End If
      lvMembers.EndUpdate()

      Dim total As Integer = If(Tree Is Nothing, 0, Tree.People.Count)
      lblCount.Text = If(shown = total, $"{total} {If(total = 1, "person", "people")}", $"{shown} of {total} people")
      UpdateButtons()
   End Sub

   Private Function MakeItem(p As Person) As ListViewItem
      Dim item As New ListViewItem(p.ID.ToString(), SexKey(p.Sex)) With {.Tag = p}
      item.SubItems.Add(p.FirstName)
      item.SubItems.Add(p.LastName)
      item.SubItems.Add(If(p.Sex.HasValue, p.Sex.Value.ToString(), ""))
      item.SubItems.Add(FormatDate(p.BirthDate))
      item.SubItems.Add(p.BirthPlace)
      item.SubItems.Add(FormatDate(p.DeathDate))
      item.SubItems.Add(NameFor(p, RelationType.Father))
      item.SubItems.Add(NameFor(p, RelationType.Mother))
      item.SubItems.Add(String.Join(", ", NamesFor(p, RelationType.Spouse).
                                          Concat(NamesFor(p, RelationType.Partner).Select(Function(s) s & " (partner)")).
                                          Concat(NamesFor(p, RelationType.Divorced).Select(Function(s) s & " (divorced)"))))
      If p.DeathDate.HasValue Then item.ForeColor = Theme.TextMuted
      Return item
   End Function

   Private Function NameFor(p As Person, relType As RelationType) As String
      Return If(NamesFor(p, relType).FirstOrDefault(), "")
   End Function

   Private Function NamesFor(p As Person, relType As RelationType) As List(Of String)
      Return p.Relationships.
         Where(Function(r) r.Type = relType).
         Select(Function(r) Tree.FindPerson(r.RelativeID)).
         Where(Function(other) other IsNot Nothing).
         Select(Function(other) other.DisplayName).
         ToList()
   End Function

   Private Function SelectedPerson() As Person
      If lvMembers.SelectedItems.Count = 0 Then Return Nothing
      Return TryCast(lvMembers.SelectedItems(0).Tag, Person)
   End Function

   Private Sub UpdateButtons()
      Dim has As Boolean = SelectedPerson() IsNot Nothing
      btnEdit.Enabled = has
      btnDelete.Enabled = has
      btnAdd.Enabled = Tree IsNot Nothing
   End Sub

   Private Sub lvMembers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvMembers.SelectedIndexChanged
      UpdateButtons()
   End Sub

   ' Right-click selects the row under the mouse; the menu only works on a person.
   Private Sub lvMembers_MouseDown(sender As Object, e As MouseEventArgs) Handles lvMembers.MouseDown
      If e.Button <> MouseButtons.Right Then Return
      Dim hit As ListViewItem = lvMembers.GetItemAt(e.X, e.Y)
      If hit IsNot Nothing Then hit.Selected = True
   End Sub

   Private Sub lvMembers_ItemActivate(sender As Object, e As EventArgs) Handles lvMembers.ItemActivate
      EditSelected()
   End Sub

   Private Sub lvMembers_KeyDown(sender As Object, e As KeyEventArgs) Handles lvMembers.KeyDown
      If e.KeyCode = Keys.Delete Then
         DeleteSelected()
         e.Handled = True
      End If
   End Sub

   Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
      ReloadData()
   End Sub

   ' Click a header to sort by it; click it again to reverse the order.
   Private Sub lvMembers_ColumnClick(sender As Object, e As ColumnClickEventArgs) Handles lvMembers.ColumnClick
      If e.Column = _sorter.Column Then
         _sorter.Descending = Not _sorter.Descending
      Else
         _sorter.Column = e.Column
         _sorter.Descending = False
      End If
      lvMembers.Sort()
      ShowSortArrow()
   End Sub

   Private Sub ShowSortArrow()
      For i As Integer = 0 To lvMembers.Columns.Count - 1
         lvMembers.Columns(i).Text = _titles(i) & If(i = _sorter.Column, If(_sorter.Descending, " ▼", " ▲"), "")
      Next
   End Sub

   Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
      Using dlg As New frmPersonEditor(Tree, Nothing)
         If dlg.ShowDialog(FindForm()) <> DialogResult.OK Then Return
      End Using
      Changed()
   End Sub

   Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
      EditSelected()
   End Sub

   Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
      DeleteSelected()
   End Sub

   Private Sub EditSelected()
      Dim p As Person = SelectedPerson()
      If p Is Nothing Then Return
      Using dlg As New frmPersonEditor(Tree, p)
         If dlg.ShowDialog(FindForm()) <> DialogResult.OK Then Return
      End Using
      Changed()
   End Sub

   Private Sub DeleteSelected()
      Dim p As Person = SelectedPerson()
      If p Is Nothing OrElse Not frmPersonEditor.ConfirmDelete(FindForm(), Tree, p) Then Return
      Changed()
   End Sub

   Private Sub Changed()
      ReloadData()
      RaiseEvent PeopleChanged(Me, EventArgs.Empty)
   End Sub

End Class

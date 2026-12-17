'--------------------------------------------------------------------------------------------------
' Bloodlines v2: frmPickPerson.vb: choose a person from the tree (searchable), or create a new one
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel

Public Class frmPickPerson

   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property Tree As FamilyTree

   ' Heading of the dialog, e.g. "Choose the father".
   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property Title As String

   ' People of the other sex are hidden (people with no sex set are always shown).
   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property PreferredSex As Person.SexType?

   ' IDs that can't be chosen (e.g. the person being edited, relatives already linked).
   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property Exclude As HashSet(Of Integer)

   ' Fills in the editor when "New person..." is used (sex, last name).
   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property NewPersonPreset As Action(Of frmPersonEditor)

   ' The chosen (or newly created) person.
   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property SelectedPerson As Person

   Private Sub frmPickPerson_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      If Not String.IsNullOrEmpty(Title) Then
         Text = Title
         lblTitle.Text = Title
      End If
      btnNew.Glyph = GlyphAddPerson
      lvPeople.SmallImageList = CreateSexImageList()
      SetPlaceholder(txtSearch, "Search by name, place, year or ID")
      FillList()
      ActiveControl = txtSearch
   End Sub

   Private Sub frmPickPerson_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
      lvPeople.SmallImageList?.Dispose()
   End Sub

   Private Sub FillList()
      Dim words() As String = txtSearch.Text.Trim().Split({" "c}, StringSplitOptions.RemoveEmptyEntries)
      lvPeople.BeginUpdate()
      lvPeople.Items.Clear()
      Dim people = Tree.People.
         Where(Function(p) Exclude Is Nothing OrElse Not Exclude.Contains(p.ID)).
         Where(Function(p) Not PreferredSex.HasValue OrElse Not p.Sex.HasValue OrElse p.Sex.Value = PreferredSex.Value).
         Where(Function(p) words.All(Function(w) Matches(p, w))).
         OrderBy(Function(p) p.LastName, StringComparer.CurrentCultureIgnoreCase).
         ThenBy(Function(p) p.FirstName, StringComparer.CurrentCultureIgnoreCase)
      For Each p As Person In people
         Dim item As New ListViewItem(p.DisplayName, SexKey(p.Sex)) With {.Tag = p}
         item.SubItems.Add(FormatDate(p.BirthDate))
         item.SubItems.Add(p.ID.ToString())
         lvPeople.Items.Add(item)
      Next
      If lvPeople.Items.Count > 0 Then lvPeople.Items(0).Selected = True
      lvPeople.EndUpdate()
      lblEmpty.Visible = lvPeople.Items.Count = 0
      If lblEmpty.Visible Then lblEmpty.BringToFront()
      btnSelect.Enabled = lvPeople.Items.Count > 0
   End Sub

   Private Shared Function Matches(p As Person, word As String) As Boolean
      Dim c As StringComparison = StringComparison.CurrentCultureIgnoreCase
      Return If(p.FirstName, "").IndexOf(word, c) >= 0 OrElse
             If(p.LastName, "").IndexOf(word, c) >= 0 OrElse
             If(p.BirthName, "").IndexOf(word, c) >= 0 OrElse
             If(p.BirthPlace, "").IndexOf(word, c) >= 0 OrElse
             FormatDate(p.BirthDate).StartsWith(word, StringComparison.Ordinal) OrElse
             p.ID.ToString() = word.TrimStart("#"c)
   End Function

   Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
      FillList()
   End Sub

   ' Up/Down in the search box move through the list.
   Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
      If lvPeople.Items.Count = 0 OrElse (e.KeyCode <> Keys.Down AndAlso e.KeyCode <> Keys.Up) Then Return
      Dim i As Integer = If(lvPeople.SelectedIndices.Count > 0, lvPeople.SelectedIndices(0), -1)
      i = Math.Max(0, Math.Min(lvPeople.Items.Count - 1, i + If(e.KeyCode = Keys.Down, 1, -1)))
      lvPeople.Items(i).Selected = True
      lvPeople.Items(i).EnsureVisible()
      e.Handled = True
   End Sub

   Private Sub lvPeople_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvPeople.SelectedIndexChanged
      btnSelect.Enabled = lvPeople.SelectedItems.Count > 0
   End Sub

   Private Sub lvPeople_ItemActivate(sender As Object, e As EventArgs) Handles lvPeople.ItemActivate
      btnSelect.PerformClick()
   End Sub

   Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
      If lvPeople.SelectedItems.Count = 0 Then Return
      SelectedPerson = DirectCast(lvPeople.SelectedItems(0).Tag, Person)
      DialogResult = DialogResult.OK
   End Sub

   Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
      Using ed As New frmPersonEditor(Tree, Nothing)
         NewPersonPreset?.Invoke(ed)
         If ed.ShowDialog(Me) <> DialogResult.OK OrElse ed.Person Is Nothing OrElse ed.Deleted Then Return
         SelectedPerson = ed.Person
      End Using
      DialogResult = DialogResult.OK
   End Sub

End Class

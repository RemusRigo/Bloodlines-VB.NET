'--------------------------------------------------------------------------------------------------
' Bloodlines v2: ucTreeChart.vb: the family tree chart
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Drawing.Printing

' Genealogy chart centred on one person (the "selected" person), in one of 3 view modes
' (Settings -> Tree view mode, see TreeViewMode):
'   1. First line:                     ancestors above the selected person, descendants below
'   2. First line + brothers & sisters: as 1, plus their full and half siblings beside them, by age
'   3. Full tree:                      everyone in the tree, each family line side by side
' Interaction:
'   - drag with the mouse to pan; mouse wheel or +/- keys to zoom (the zoom bar does the same)
'   - double-click a person to centre the chart on them
'   - right-click a person to edit them, add a relative or delete them
'   - click the blue "+" on a card to open the tree linked to that person
Public Class ucTreeChart

   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property Tree As FamilyTree

   ' The person to centre on when the chart is first shown (-1 = person #1, or the first person).
   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property InitialFocusID As Integer = -1

   ' Changing the view mode rebuilds the chart around the current selected person.
   Private _viewMode As TreeViewMode = TreeViewMode.Normal
   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property ViewMode As TreeViewMode
      Get
         Return _viewMode
      End Get
      Set(value As TreeViewMode)
         If value = _viewMode Then Return
         _viewMode = value
         If _focusPerson IsNot Nothing Then SetFocus(_focusPerson)
      End Set
   End Property

   ' ID of the person the chart is centred on, or -1.
   <Browsable(False)>
   Public ReadOnly Property FocusID As Integer
      Get
         Return If(_focusPerson Is Nothing, -1, _focusPerson.ID)
      End Get
   End Property

   ' Raised when the user clicks a person's "+" tree-link button (Person.TreeLink).
   Public Event OpenTreeRequested(treeName As String)
   ' Raised after people were added, edited or deleted from the chart.
   Public Event PeopleChanged As EventHandler

   ' --- layout constants (pixels, unscaled - i.e. measured at zoom = 1.0) ---
   Private Const NodeWidth As Integer = 210     ' width of one person's card
   Private Const NodeHeight As Integer = 84     ' height of one person's card
   Private Const HGap As Integer = 26           ' horizontal gap between sibling subtrees
   Private Const VGap As Integer = 46           ' vertical gap between generations
   Private Const TreeMargin As Integer = 24     ' padding around the whole layout
   Private Const MaxDepth As Integer = 20       ' guard against pathological/cyclic data
   Private Const SpouseGap As Integer = 24      ' gap between a person and their partner card(s)
   Private Const CardPad As Integer = 8         ' padding inside a person card
   Private Const CardRadius As Integer = 8      ' rounded card corners
   Private Const StripeWidth As Integer = 5     ' sex colour stripe on the card's left edge
   Private Const PhotoWidth As Integer = 58     ' width of the photo on a card
   Private Const BadgeSize As Integer = 18      ' "open linked tree" (+) button in a card's top-right corner
   Private Const BadgeInset As Integer = 5      ' gap between that button and the card's edges

   ' When this chart was loaded. "+" clicks within one double-click interval of that are ignored:
   ' if the user double-clicked a "+" out of habit, the second click must not bounce back.
   Private _loadedAt As Long

   ' Milliseconds since system start, as a Long (Environment.TickCount64 is .NET 5+ only)
   Private Shared ReadOnly Property TickCountMs As Long
      Get
#If NETFRAMEWORK Then
         Return Stopwatch.GetTimestamp() \ (Stopwatch.Frequency \ 1000)
#Else
         Return Environment.TickCount64
#End If
      End Get
   End Property

   ' --- zoom/pan state ---
   ' The chart is laid out in unscaled "content" coordinates and mapped to the screen with
   '     screenPoint = contentPoint * _zoom + (_panX, _panY)
   Private Const MinZoom As Single = 0.25F
   Private Const MaxZoom As Single = 3.0F
   Private Const ZoomStep As Single = 0.15F
   Private _zoom As Single = 1.0F
   Private _panX As Single = 0
   Private _panY As Single = 0
   Private _dragging As Boolean
   Private _dragLast As Point

   ' Width of the thin lines. 0 = a GDI+ "cosmetic" pen (always 1 device pixel), right on
   ' screen and in an exported image but nearly invisible on a printer - PrintPage sets it to 1.
   Private _hairline As Single = 0

   ' One card group in the chart - a Person plus their partners and computed layout position.
   Private Class Node
      Public Person As Person
      Public ReadOnly Kids As New List(Of Node)         ' drawn below, connected downward
      Public ReadOnly Parents As New List(Of Node)      ' drawn above, connected upward
      Public ReadOnly Spouses As New List(Of Person)    ' drawn beside, same generation
      Public ReadOnly SpouseTypes As New List(Of Relationship.RelationType)  ' Spouse/Divorced/Partner, parallel to Spouses
      Public ReadOnly SpouseRepeats As New List(Of Boolean)  ' Full tree: that partner is also drawn elsewhere
      Public IsRepeat As Boolean                        ' Full tree: this person is also drawn elsewhere
      Public Cx As Integer                              ' couple block centre X (content coords)
      Public Y As Integer                               ' card top Y (content coords)
      Public L As Integer                               ' subtree extent left of PrimaryCx (layout only)
      Public R As Integer                               ' subtree extent right of PrimaryCx (layout only)
   End Class

   Private ReadOnly _byId As New Dictionary(Of Integer, Person)
   Private ReadOnly _allNodes As New List(Of Node)
   Private _focus As Node                                          ' root of the hourglass layout (Nothing in Full tree)
   Private _focusPerson As Person
   Private ReadOnly _siblings As New List(Of Node)                 ' brothers & sisters mode: siblings in the focus row
   Private ReadOnly _roots As New List(Of Node)                    ' Full tree: top of each family line
   Private ReadOnly _forestNodes As New HashSet(Of Integer)        ' Full tree, while building: IDs that already have a node
   Private ReadOnly _links As New List(Of (A As Person, B As Person, Type As Relationship.RelationType))  ' Full tree: couples in separate branches
   Private _focusTopY As Integer

   Private _nameFont As Font
   Private _dateFont As Font
   Private _hintFont As Font
   Private _msgFont As Font
   Private ReadOnly _tip As New ToolTip()
   Private ReadOnly _barTip As New ToolTip()
   Private ReadOnly _photos As New Dictionary(Of Integer, Image)   ' person ID -> photo (Nothing = none)
   Private ReadOnly _menuIcons As New Dictionary(Of String, Image) From {
      {"Edit", MakeMenuIcon(Color.FromArgb(90, 160, 90), "E")},
      {"Center", MakeMenuIcon(Color.FromArgb(108, 117, 133), "C")},
      {"Mother", MakeMenuIcon(Theme.FemaleColor, "M")},
      {"Father", MakeMenuIcon(Theme.MaleColor, "F")},
      {"Child", MakeMenuIcon(Color.FromArgb(150, 150, 150), "C")},
      {"Sibling", MakeMenuIcon(Color.FromArgb(150, 150, 150), "S")},
      {"Spouse", MakeMenuIcon(Color.FromArgb(180, 140, 200), "♥")},
      {"Partner", MakeMenuIcon(Color.FromArgb(200, 170, 220), "P")},
      {"Delete", MakeMenuIcon(Theme.Danger, "×")}
   }

   ' Card text: left-aligned, vertically centred in its line, single line with ellipsis.
   Private ReadOnly _leftFormat As New StringFormat() With {
      .Alignment = StringAlignment.Near,
      .LineAlignment = StringAlignment.Center,
      .Trimming = StringTrimming.EllipsisCharacter,
      .FormatFlags = StringFormatFlags.NoWrap
   }

   ' ---------------------------------------------------------------- setup ---

   Private Sub ucTreeChart_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      _loadedAt = TickCountMs
      _nameFont = New Font("Segoe UI Semibold", 10.5F)
      _dateFont = New Font("Segoe UI", 9.0F)
      _hintFont = New Font("Segoe UI", 8.5F)
      _msgFont = New Font("Segoe UI", 11.0F)

      btnZoomOut.Glyph = Theme.GlyphZoomOut
      btnZoomIn.Glyph = Theme.GlyphZoomIn
      btnFit.Glyph = Theme.GlyphFit
      btnCenter.Glyph = Theme.GlyphHome
      lblZoom.Font = Theme.UiFont(9.0F)
      _barTip.SetToolTip(btnZoomOut, "Zoom out (-)")
      _barTip.SetToolTip(btnZoomIn, "Zoom in (+)")
      _barTip.SetToolTip(btnFit, "Fit the whole tree in the window")
      _barTip.SetToolTip(btnCenter, "Back to the selected person at 100%")

      RebuildIndex()
      Dim first As Person = Nothing
      If InitialFocusID >= 0 Then _byId.TryGetValue(InitialFocusID, first)
      SetFocus(If(first, DefaultPerson()))
      pnlChart.Focus() ' so the +/- zoom keys work immediately
   End Sub

   ' GDI/GDI+ resources aren't garbage-collected promptly, so free them explicitly.
   Private Sub ucTreeChart_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
      If pnlChart.ContextMenuStrip IsNot Nothing Then pnlChart.ContextMenuStrip.Dispose()
      _nameFont?.Dispose()
      _dateFont?.Dispose()
      _hintFont?.Dispose()
      _msgFont?.Dispose()
      _tip.Dispose()
      _barTip.Dispose()
      _leftFormat.Dispose()
      For Each img As Image In _photos.Values
         img?.Dispose()
      Next
      _photos.Clear()
      For Each img As Image In _menuIcons.Values
         img.Dispose()
      Next
   End Sub

   ' Person #1, or the first person; Nothing for an empty tree.
   Private Function DefaultPerson() As Person
      If Tree Is Nothing OrElse Tree.People.Count = 0 Then Return Nothing
      Return If(Tree.People.FirstOrDefault(Function(p) p.ID = 1), Tree.People.First())
   End Function

   ' Re-reads the tree (after people were edited elsewhere, e.g. in the Members view) and
   ' redraws, keeping the current selected person when they still exist.
   Public Sub ReloadData()
      RebuildIndex()
      Dim keep As Person = Nothing
      If _focusPerson IsNot Nothing Then _byId.TryGetValue(_focusPerson.ID, keep)
      SetFocus(If(keep, DefaultPerson()))
   End Sub

   ' Centres the chart on the given person.
   Public Sub FocusOn(personId As Integer)
      Dim p As Person = Nothing
      If _byId.TryGetValue(personId, p) Then SetFocus(p)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Rebuilds the node tree around a new selected person, re-lays it out, and re-centres the view
   ' on it (keeping the current zoom level). Nothing clears the chart.
   Private Sub SetFocus(p As Person)
      If p Is Nothing Then
         _focus = Nothing
         _focusPerson = Nothing
         _siblings.Clear()
         _roots.Clear()
         _links.Clear()
         _allNodes.Clear()
      Else
         BuildNodes(p)
         LayoutNodes()
         CenterOnFocus()
      End If
      pnlChart.Invalidate()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Builds the Node graph: descendants of p downward, ancestors of p upward,
   ' merged into one tree hanging off a single focus Node.
   Private Sub BuildNodes(focus As Person)
      _focus = Nothing
      _focusPerson = focus
      _siblings.Clear()
      _roots.Clear()
      _links.Clear()
      If focus Is Nothing Then Return

      If _viewMode = TreeViewMode.Full Then
         BuildForest(focus)
         Return
      End If

      Dim down As Node = BuildDown(focus, 0, New HashSet(Of Integer))
      Dim up As Node = BuildUp(focus, 0, New HashSet(Of Integer))
      down.Parents.AddRange(up.Parents)
      _focus = down

      If _viewMode = TreeViewMode.Siblings Then BuildSiblings()
   End Sub

   ' A node for p with p's partners (Spouse/Divorced/Partner) beside them, except anyone in
   ' `skip`. With `placed` (Full tree), everyone drawn is recorded, and a person who was
   ' already drawn elsewhere is still drawn here but flagged as a repeat.
   Private Function NewNode(p As Person, Optional placed As HashSet(Of Integer) = Nothing,
                            Optional skip As HashSet(Of Integer) = Nothing) As Node
      Dim n As New Node With {.Person = p}
      If placed IsNot Nothing Then n.IsRepeat = Not placed.Add(p.ID)

      For Each r As Relationship In p.Relationships.Where(Function(x) Relationship.IsCouple(x.Type))
         Dim spouse As Person = Nothing
         If Not _byId.TryGetValue(r.RelativeID, spouse) Then Continue For
         If n.Spouses.Contains(spouse) Then Continue For   ' e.g. listed as both Spouse and Divorced
         If skip IsNot Nothing AndAlso skip.Contains(spouse.ID) Then Continue For
         If placed IsNot Nothing AndAlso HasParents(spouse) Then
            ' Full tree: a partner with their own family here is drawn in that family's
            ' branch instead, and the two cards are joined by a long line (see DrawLinks).
            If Not _links.Any(Function(l) (l.A Is p AndAlso l.B Is spouse) OrElse (l.A Is spouse AndAlso l.B Is p)) Then
               _links.Add((p, spouse, r.Type))
            End If
            Continue For
         End If
         n.Spouses.Add(spouse)
         n.SpouseTypes.Add(r.Type)
         n.SpouseRepeats.Add(placed IsNot Nothing AndAlso Not placed.Add(spouse.ID))
      Next
      Return n
   End Function

   ' Recursively builds the descendant side (p and everyone below them), plus p's partners.
   ' `path` guards against a cyclic relationship looping forever.
   Private Function BuildDown(p As Person, depth As Integer, path As HashSet(Of Integer),
                              Optional placed As HashSet(Of Integer) = Nothing) As Node
      Dim n As Node = NewNode(p, placed)
      If placed IsNot Nothing Then _forestNodes.Add(p.ID)

      If depth >= MaxDepth OrElse Not path.Add(p.ID) Then Return n

      For Each child As Person In Tree.GetChildren(p.ID).
            OrderBy(Function(c) c.BirthDate).ThenBy(Function(c) c.ID)
         If placed IsNot Nothing AndAlso _forestNodes.Contains(child.ID) Then Continue For
         n.Kids.Add(BuildDown(child, depth + 1, path, placed))
      Next

      path.Remove(p.ID)
      Return n
   End Function

   ' Brothers & sisters mode: everyone else who is a child of one of the selected person's
   ' parents (full or half siblings). Shown with their partners but not their descendants,
   ' and linked to whichever of the selected person's parents they share.
   Private Sub BuildSiblings()
      Dim seen As New HashSet(Of Integer) From {_focus.Person.ID}
      For Each parentNode As Node In _focus.Parents
         For Each child As Person In Tree.GetChildren(parentNode.Person.ID)
            If Not seen.Add(child.ID) Then Continue For
            Dim sib As Node = NewNode(child)
            sib.Parents.AddRange(_focus.Parents.Where(Function(pn) IsChildOf(child, pn.Person.ID)))
            _siblings.Add(sib)
         Next
      Next
   End Sub

   Private Shared Function IsChildOf(child As Person, parentId As Integer) As Boolean
      Return child.Relationships.Any(Function(r) r.RelativeID = parentId AndAlso Relationship.IsParent(r.Type))
   End Function

   ' Full tree: every person, as a row of descendant trees side by side. The first one starts
   ' from the selected person's top-most ancestor, so their own line comes first; then one per
   ' remaining person with no parents in the tree; then anyone still not shown. A partner with
   ' their own parents in the tree stays in their own family's branch and is joined to their
   ' partner by a long line (_links); only a partner with no family here is drawn beside them.
   Private Sub BuildForest(focus As Person)
      Dim placed As New HashSet(Of Integer)
      _forestNodes.Clear()
      Dim addRoot = Sub(p As Person)
                       If Not placed.Contains(p.ID) Then _roots.Add(BuildDown(p, 0, New HashSet(Of Integer), placed))
                    End Sub

      addRoot(TopAncestor(focus))

      ' A parentless person married to someone who does have parents here is left for
      ' that spouse's line to pick up, rather than starting a line of their own.
      For Each p As Person In Tree.People.Where(Function(x) Not HasParents(x)).OrderBy(Function(x) x.ID)
         Dim marriedIn As Boolean = p.Relationships.Any(Function(r)
                                                           Dim sp As Person = Nothing
                                                           Return Relationship.IsCouple(r.Type) AndAlso
                                                                  _byId.TryGetValue(r.RelativeID, sp) AndAlso HasParents(sp)
                                                        End Function)
         If Not marriedIn Then addRoot(p)
      Next

      For Each p As Person In Tree.People.OrderBy(Function(x) x.ID)
         addRoot(p)
      Next
   End Sub

   Private Function HasParents(p As Person) As Boolean
      Return p.Relationships.Any(Function(r) Relationship.IsParent(r.Type) AndAlso _byId.ContainsKey(r.RelativeID))
   End Function

   ' Follows the first listed parent (father before mother) up to someone with no parents.
   Private Function TopAncestor(p As Person) As Person
      Dim seen As New HashSet(Of Integer)
      Do While seen.Add(p.ID)
         Dim r As Relationship = p.Relationships.
            Where(Function(x) Relationship.IsParent(x.Type) AndAlso _byId.ContainsKey(x.RelativeID)).
            OrderBy(Function(x) x.Type).FirstOrDefault()
         If r Is Nothing Then Exit Do
         p = _byId(r.RelativeID)
      Loop
      Return p
   End Function

   ' Recursively builds the ancestor side. Each ancestor is shown with their partners, except
   ' the child's other parent (`coParents`), who's already drawn beside them as a parent.
   Private Function BuildUp(p As Person, depth As Integer, path As HashSet(Of Integer),
                            Optional coParents As HashSet(Of Integer) = Nothing) As Node
      Dim n As Node = NewNode(p, skip:=coParents)
      If depth >= MaxDepth OrElse Not path.Add(p.ID) Then Return n

      Dim parentRels As List(Of Relationship) = p.Relationships.
            Where(Function(x) Relationship.IsParent(x.Type)).
            OrderBy(Function(x) x.Type).ToList()
      Dim parentIds As New HashSet(Of Integer)(parentRels.Select(Function(x) x.RelativeID))
      Dim added As New HashSet(Of Integer)
      For Each r As Relationship In parentRels
         Dim parent As Person = Nothing
         If _byId.TryGetValue(r.RelativeID, parent) AndAlso added.Add(r.RelativeID) Then
            n.Parents.Add(BuildUp(parent, depth + 1, path, parentIds))
         End If
      Next

      path.Remove(p.ID)
      Return n
   End Function

   ' --------------------------------------------------------------- layout ---
   ' Positions every node in unscaled content coordinates (Node.Cx/Node.Y).
   Private Sub LayoutNodes()
      _allNodes.Clear()

      Dim kidsOf As Func(Of Node, List(Of Node)) = Function(n) n.Kids
      Dim parentsOf As Func(Of Node, List(Of Node)) = Function(n) n.Parents

      If _roots.Count > 0 Then
         LayoutForest(kidsOf)
      ElseIf _focus IsNot Nothing Then
         LayoutHourglass(kidsOf, parentsOf)
      End If
      If _allNodes.Count = 0 Then Return

      ' Shift everything so the left-most card sits exactly TreeMargin pixels from content X = 0.
      Dim minLeft As Integer = _allNodes.Min(Function(n) n.Cx - CoupleWidth(n) \ 2)
      Dim dx As Integer = TreeMargin - minLeft
      For Each n As Node In _allNodes
         n.Cx += dx
      Next
   End Sub

   ' Full tree: each root's descendant tree, left to right. Each line starts on whatever row
   ' puts couples joined by a long line (_links) in the same generation row, where possible.
   Private Sub LayoutForest(kidsOf As Func(Of Node, List(Of Node)))
      _focusTopY = TreeMargin

      Dim where As New Dictionary(Of Integer, (Root As Integer, Gen As Integer))
      For i As Integer = 0 To _roots.Count - 1
         MapGens(_roots(i), i, 0, where)
      Next

      Dim startGen As New Dictionary(Of Integer, Integer)
      For seed As Integer = 0 To _roots.Count - 1
         If startGen.ContainsKey(seed) Then Continue For
         startGen(seed) = 0
         Dim queue As New Queue(Of Integer)
         queue.Enqueue(seed)
         Do While queue.Count > 0
            Dim cur As Integer = queue.Dequeue()
            For Each lk In _links
               Dim a, b As (Root As Integer, Gen As Integer)
               If Not where.TryGetValue(lk.A.ID, a) OrElse Not where.TryGetValue(lk.B.ID, b) Then Continue For
               If b.Root = cur Then
                  Dim t = a : a = b : b = t
               End If
               If a.Root <> cur OrElse startGen.ContainsKey(b.Root) Then Continue For
               startGen(b.Root) = startGen(cur) + a.Gen - b.Gen
               queue.Enqueue(b.Root)
            Next
         Loop
      Next
      Dim topGen As Integer = startGen.Values.Min()

      Dim x As Integer = 0
      Dim seen As New HashSet(Of Node)
      For i As Integer = 0 To _roots.Count - 1
         Dim root As Node = _roots(i)
         Measure(root, kidsOf, New HashSet(Of Node))
         PlaceDown(root, x + root.L, startGen(i) - topGen)
         x += root.L + root.R + HGap * 2   ' a wider gap between separate family lines
         Collect(root, kidsOf, seen, _allNodes)
      Next
   End Sub

   Private Shared Sub MapGens(n As Node, root As Integer, gen As Integer, where As Dictionary(Of Integer, (Root As Integer, Gen As Integer)))
      If where.ContainsKey(n.Person.ID) Then Return
      where(n.Person.ID) = (root, gen)
      For Each k As Node In n.Kids
         MapGens(k, root, gen + 1, where)
      Next
   End Sub

   Private Sub LayoutHourglass(kidsOf As Func(Of Node, List(Of Node)), parentsOf As Func(Of Node, List(Of Node)))
      Measure(_focus, kidsOf, New HashSet(Of Node))
      Measure(_focus, parentsOf, New HashSet(Of Node))

      Dim maxAnc As Integer = MaxGen(_focus, parentsOf, 0, New HashSet(Of Node))
      _focusTopY = TreeMargin + maxAnc * (NodeHeight + VGap)

      PlaceDown(_focus, 0, 0)
      PlaceParents(_focus, 1)

      _allNodes.Add(_focus)
      Dim seen As New HashSet(Of Node) From {_focus}
      For Each k As Node In _focus.Kids
         Collect(k, kidsOf, seen, _allNodes)
      Next
      For Each p As Node In _focus.Parents
         Collect(p, parentsOf, seen, _allNodes)
      Next

      PlaceSiblings()
      _allNodes.AddRange(_siblings)
   End Sub

   ' Brothers & sisters mode: lines the siblings up in the focus row in birth order - older
   ' ones to the left of the selected person, younger ones to the right of their couple block.
   Private Sub PlaceSiblings()
      If _siblings.Count = 0 Then Return
      Dim byAge As List(Of Node) = _siblings.Append(_focus).
         OrderBy(Function(n) n.Person.BirthDate).ThenBy(Function(n) n.Person.ID).ToList()
      Dim at As Integer = byAge.IndexOf(_focus)

      Dim edge As Integer = _focus.Cx - CoupleWidth(_focus) \ 2
      For i As Integer = at - 1 To 0 Step -1
         Dim n As Node = byAge(i)
         edge -= HGap + CoupleWidth(n)
         n.Cx = edge + CoupleWidth(n) \ 2
         n.Y = _focus.Y
      Next

      edge = _focus.Cx + CoupleWidth(_focus) - CoupleWidth(_focus) \ 2
      For i As Integer = at + 1 To byAge.Count - 1
         Dim n As Node = byAge(i)
         n.Cx = edge + HGap + CoupleWidth(n) \ 2
         n.Y = _focus.Y
         edge += HGap + CoupleWidth(n)
      Next
   End Sub

   ' Width of a person's card plus any partner cards drawn beside it.
   Private Shared Function CoupleWidth(n As Node) As Integer
      Return NodeWidth + n.Spouses.Count * (NodeWidth + SpouseGap)
   End Function

   ' Centre X of the person's own card (n.Cx is the whole couple block's centre).
   Private Shared Function PrimaryCx(n As Node) As Integer
      Return n.Cx - CoupleWidth(n) \ 2 + NodeWidth \ 2
   End Function

   ' Inverse of PrimaryCx.
   Private Shared Function CxFromPrimary(n As Node, primary As Integer) As Integer
      Return primary - NodeWidth \ 2 + CoupleWidth(n) \ 2
   End Function

   ' Computes (and caches in node.L/node.R) how far this node's subtree extends to the left
   ' and right of PrimaryCx(node).
   Private Function Measure(node As Node, childrenOf As Func(Of Node, List(Of Node)), seen As HashSet(Of Node)) As Integer
      node.L = NodeWidth \ 2
      node.R = CoupleWidth(node) - node.L
      Dim kids As List(Of Node) = childrenOf(node)
      If Not seen.Add(node) OrElse kids.Count = 0 Then Return node.L + node.R

      Dim total As Integer = 0
      For i As Integer = 0 To kids.Count - 1
         total += Measure(kids(i), childrenOf, seen)
         If i < kids.Count - 1 Then total += HGap
      Next

      node.L = Math.Max(node.L, total \ 2)
      node.R = Math.Max(node.R, total - total \ 2)
      Return node.L + node.R
   End Function

   Private Function MaxGen(node As Node, childrenOf As Func(Of Node, List(Of Node)), gen As Integer, seen As HashSet(Of Node)) As Integer
      If Not seen.Add(node) Then Return gen
      Dim m As Integer = gen
      For Each k As Node In childrenOf(node)
         m = Math.Max(m, MaxGen(k, childrenOf, gen + 1, seen))
      Next
      Return m
   End Function

   Private Sub Collect(node As Node, childrenOf As Func(Of Node, List(Of Node)), seen As HashSet(Of Node), into As List(Of Node))
      If Not seen.Add(node) Then Return
      into.Add(node)
      For Each k As Node In childrenOf(node)
         Collect(k, childrenOf, seen, into)
      Next
   End Sub

   ' Places descendants: node itself at (primary, generation row), then its kids spread out
   ' beneath it, centred on PrimaryCx(node).
   Private Sub PlaceDown(node As Node, primary As Integer, gen As Integer)
      node.Cx = CxFromPrimary(node, primary)
      node.Y = _focusTopY + gen * (NodeHeight + VGap)
      If node.Kids.Count = 0 Then Return

      Dim total As Integer = node.Kids.Sum(Function(k) k.L + k.R) + HGap * (node.Kids.Count - 1)
      Dim start As Integer = primary - total \ 2
      For Each k As Node In node.Kids
         PlaceDown(k, start + k.L, gen + 1)
         start += k.L + k.R + HGap
      Next
   End Sub

   ' Mirrors PlaceDown, going upward (ancestors).
   Private Sub PlaceParents(node As Node, gen As Integer)
      If node.Parents.Count = 0 Then Return

      Dim primary As Integer = PrimaryCx(node)
      Dim total As Integer = node.Parents.Sum(Function(p) p.L + p.R) + HGap * (node.Parents.Count - 1)
      Dim start As Integer = primary - total \ 2
      For Each p As Node In node.Parents
         p.Cx = CxFromPrimary(p, start + p.L)
         p.Y = _focusTopY - gen * (NodeHeight + VGap)
         start += p.L + p.R + HGap
         PlaceParents(p, gen + 1)
      Next
   End Sub

   ' ------------------------------------------------------------ pan / zoom ---

   Private Function ScreenToContent(pt As Point) As PointF
      Return New PointF((pt.X - _panX) / _zoom, (pt.Y - _panY) / _zoom)
   End Function

   ' Changes the zoom level by `delta`, keeping the content point under `screenPt` fixed.
   Private Sub ZoomAt(screenPt As Point, delta As Single)
      SetZoom(screenPt, _zoom + delta)
   End Sub

   Private Sub SetZoom(screenPt As Point, zoom As Single)
      Dim newZoom As Single = Math.Max(MinZoom, Math.Min(MaxZoom, zoom))
      If newZoom = _zoom Then Return
      Dim worldPt As PointF = ScreenToContent(screenPt)
      _zoom = newZoom
      _panX = screenPt.X - worldPt.X * _zoom
      _panY = screenPt.Y - worldPt.Y * _zoom
      UpdateZoomLabel()
      pnlChart.Invalidate()
   End Sub

   Private Sub UpdateZoomLabel()
      lblZoom.Text = CInt(Math.Round(_zoom * 100)) & "%"
   End Sub

   Private ReadOnly Property ViewCenter As Point
      Get
         Return New Point(pnlChart.ClientSize.Width \ 2, pnlChart.ClientSize.Height \ 2)
      End Get
   End Property

   Public Sub ZoomIn()
      ZoomAt(ViewCenter, ZoomStep)
   End Sub

   Public Sub ZoomOut()
      ZoomAt(ViewCenter, -ZoomStep)
   End Sub

   ' Zooms so the whole chart fits the window, and centres it.
   Public Sub FitToWindow()
      If _allNodes.Count = 0 Then Return
      Dim b As Rectangle = ContentBounds()
      Dim w As Integer = Math.Max(1, pnlChart.ClientSize.Width), h As Integer = Math.Max(1, pnlChart.ClientSize.Height)
      _zoom = Math.Max(MinZoom, Math.Min(MaxZoom, Math.Min(w / CSng(b.Width), h / CSng(b.Height))))
      _panX = w / 2.0F - (b.X + b.Width / 2.0F) * _zoom
      _panY = h / 2.0F - (b.Y + b.Height / 2.0F) * _zoom
      UpdateZoomLabel()
      pnlChart.Invalidate()
   End Sub

   ' Back to 100%, centred on the selected person.
   Public Sub ResetView()
      _zoom = 1.0F
      UpdateZoomLabel()
      CenterOnFocus()
      pnlChart.Invalidate()
   End Sub

   ' Puts the selected person's card in the middle of the visible area, at the current zoom.
   Private Sub CenterOnFocus()
      Dim box As Rectangle? = FocusBox()
      If Not box.HasValue Then Return
      Dim cx As Integer = box.Value.X + NodeWidth \ 2
      Dim cy As Integer = box.Value.Y + NodeHeight \ 2
      _panX = pnlChart.ClientSize.Width / 2.0F - cx * _zoom
      _panY = pnlChart.ClientSize.Height / 2.0F - cy * _zoom
   End Sub

   ' The selected person's card, in content coordinates (their first appearance, not a repeat).
   Private Function FocusBox() As Rectangle?
      If _focusPerson Is Nothing Then Return Nothing
      Dim repeat As Rectangle? = Nothing
      For Each n As Node In _allNodes
         Dim rect As New Rectangle(n.Cx - CoupleWidth(n) \ 2, n.Y, NodeWidth, NodeHeight)
         If n.Person Is _focusPerson Then
            If Not n.IsRepeat Then Return rect
            If Not repeat.HasValue Then repeat = rect
         End If
         For i As Integer = 0 To n.Spouses.Count - 1
            rect = New Rectangle(rect.Right + SpouseGap, n.Y, NodeWidth, NodeHeight)
            If n.Spouses(i) Is _focusPerson Then
               If Not n.SpouseRepeats(i) Then Return rect
               If Not repeat.HasValue Then repeat = rect
            End If
         Next
      Next
      Return repeat
   End Function

   Private Sub pnlChart_Resize(sender As Object, e As EventArgs) Handles pnlChart.Resize
      CenterOnFocus()
      pnlChart.Invalidate()
   End Sub

   Private Sub pnlChart_MouseWheel(sender As Object, e As MouseEventArgs) Handles pnlChart.MouseWheel
      ZoomAt(e.Location, e.Delta / 120.0F * ZoomStep)
   End Sub

   Private Sub pnlChart_KeyDown(sender As Object, e As KeyEventArgs) Handles pnlChart.KeyDown
      Select Case e.KeyCode
         Case Keys.Add, Keys.Oemplus
            ZoomIn()
            e.Handled = True
         Case Keys.Subtract, Keys.OemMinus
            ZoomOut()
            e.Handled = True
         Case Keys.Home
            ResetView()
            e.Handled = True
      End Select
   End Sub

   Private Sub btnZoomIn_Click(sender As Object, e As EventArgs) Handles btnZoomIn.Click
      ZoomIn()
   End Sub

   Private Sub btnZoomOut_Click(sender As Object, e As EventArgs) Handles btnZoomOut.Click
      ZoomOut()
   End Sub

   Private Sub btnFit_Click(sender As Object, e As EventArgs) Handles btnFit.Click
      FitToWindow()
   End Sub

   Private Sub btnCenter_Click(sender As Object, e As EventArgs) Handles btnCenter.Click
      ResetView()
   End Sub

   ' Thin rounded border around the floating zoom bar.
   Private Sub pnlZoom_Paint(sender As Object, e As PaintEventArgs) Handles pnlZoom.Paint
      e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
      Using p As New Pen(Theme.Border)
         e.Graphics.DrawRectangle(p, 0, 0, pnlZoom.Width - 1, pnlZoom.Height - 1)
         e.Graphics.DrawLine(p, 132, 8, 132, pnlZoom.Height - 9)
      End Using
   End Sub

   ' Left button starts a pan drag (or opens a linked tree from a "+" button); right button
   ' primes pnlChart.ContextMenuStrip for whoever is under the cursor and lets Windows show it.
   Private Sub pnlChart_MouseDown(sender As Object, e As MouseEventArgs) Handles pnlChart.MouseDown
      pnlChart.Focus()
      If e.Button = MouseButtons.Right Then
         Dim hit As Person = PersonAt(e.Location)
         Dim oldMenu As ContextMenuStrip = pnlChart.ContextMenuStrip
         pnlChart.ContextMenuStrip = If(hit IsNot Nothing, BuildPersonMenu(hit), Nothing)
         If oldMenu IsNot Nothing Then oldMenu.Dispose()
         Return
      End If
      If e.Button <> MouseButtons.Left Then Return

      Dim linked As Person = LinkBadgeAt(e.Location)
      If linked IsNot Nothing Then
         If TickCountMs - _loadedAt >= SystemInformation.DoubleClickTime Then
            RaiseEvent OpenTreeRequested(linked.TreeLink.Trim())
         End If
         Return
      End If

      _dragging = True
      _dragLast = e.Location
      pnlChart.Cursor = Cursors.SizeAll
   End Sub

   Private Sub pnlChart_MouseUp(sender As Object, e As MouseEventArgs) Handles pnlChart.MouseUp
      _dragging = False
      pnlChart.Cursor = Cursors.Default
   End Sub

   Private Sub pnlChart_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles pnlChart.MouseDoubleClick
      If e.Button <> MouseButtons.Left Then Return
      Dim hit As Person = PersonAt(e.Location)
      If hit IsNot Nothing Then SetFocus(hit)
   End Sub

   ' --------------------------------------------------------------- paint ---

   Private Sub pnlChart_Paint(sender As Object, e As PaintEventArgs) Handles pnlChart.Paint
      Dim g As Graphics = e.Graphics
      g.SmoothingMode = SmoothingMode.AntiAlias
      g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

      If _allNodes.Count = 0 Then
         Dim msg As String = If(Tree Is Nothing, "No family tree loaded.",
                                "This family tree is empty." & Environment.NewLine & "Click ""Add person"" to add the first person.")
         TextRenderer.DrawText(g, msg, _msgFont, pnlChart.ClientRectangle, Theme.TextMuted,
                               TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak)
         Return
      End If

      Dim state As GraphicsState = g.Save()
      g.TranslateTransform(_panX, _panY)
      g.ScaleTransform(_zoom, _zoom)
      DrawChart(g)
      g.Restore(state)

      ' usage hint, in plain screen coordinates
      TextRenderer.DrawText(g, "Drag to move  ·  Wheel to zoom  ·  Double-click to center  ·  Right-click for options",
                            _hintFont, New Point(12, pnlChart.ClientSize.Height - 24), Theme.TextMuted)
   End Sub

   ' Draws the whole chart in content coordinates - the caller sets up the transform
   ' (screen pan/zoom, exported bitmap, or printed page).
   Private Sub DrawChart(g As Graphics)
      Using pen As New Pen(Color.FromArgb(160, 168, 180), _hairline)
         For Each n As Node In _allNodes
            DrawDownConnector(g, pen, n)
            DrawUpConnector(g, pen, n)
         Next
      End Using
      DrawLinks(g)

      For Each n As Node In _allNodes
         DrawCouple(g, n)
      Next
   End Sub

   ' Full tree: the long lines joining couples drawn in separate branches.
   Private Sub DrawLinks(g As Graphics)
      If _links.Count = 0 Then Return
      Dim cards As New Dictionary(Of Integer, Rectangle)
      For Each n As Node In _allNodes
         If n.IsRepeat OrElse cards.ContainsKey(n.Person.ID) Then Continue For
         cards(n.Person.ID) = New Rectangle(n.Cx - CoupleWidth(n) \ 2, n.Y, NodeWidth, NodeHeight)
      Next

      For Each lk In _links
         Dim a, b As Rectangle
         If Not cards.TryGetValue(lk.A.ID, a) OrElse Not cards.TryGetValue(lk.B.ID, b) Then Continue For
         Using pen As Pen = CouplePen(lk.Type)
            g.DrawLines(pen, LinkPath(a, b))
         End Using
      Next
   End Sub

   ' Route for a long couple line: out of each card, along a lane just above the lower card's row.
   Private Shared Function LinkPath(a As Rectangle, b As Rectangle) As Point()
      If b.X < a.X Then
         Dim t As Rectangle = a : a = b : b = t
      End If
      Dim laneY As Integer = Math.Max(a.Y, b.Y) - VGap \ 4
      Dim xa As Integer = a.Right - NodeWidth \ 4
      Dim xb As Integer = b.Left + NodeWidth \ 4
      Dim ya As Integer = If(a.Y < b.Y, a.Bottom, a.Y)
      Dim yb As Integer = If(b.Y < a.Y, b.Bottom, b.Y)
      Return {New Point(xa, ya), New Point(xa, laneY), New Point(xb, laneY), New Point(xb, yb)}
   End Function

   ' Elbow connector from `n` down to each of its children, via a "bus" line halfway down.
   Private Sub DrawDownConnector(g As Graphics, pen As Pen, n As Node)
      If n.Kids.Count = 0 Then Return
      Dim myCx As Integer = PrimaryCx(n)
      Dim fromY As Integer = n.Y + NodeHeight
      Dim busY As Integer = fromY + VGap \ 2
      g.DrawLine(pen, myCx, fromY, myCx, busY)

      Dim xs = n.Kids.Select(Function(k) PrimaryCx(k)).ToList()
      xs.Add(myCx)
      g.DrawLine(pen, xs.Min(), busY, xs.Max(), busY)
      For Each k As Node In n.Kids
         Dim kCx As Integer = PrimaryCx(k)
         g.DrawLine(pen, kCx, busY, kCx, k.Y)
      Next
   End Sub

   ' Mirrors DrawDownConnector, upward to `n`'s parents.
   Private Sub DrawUpConnector(g As Graphics, pen As Pen, n As Node)
      If n.Parents.Count = 0 Then Return
      Dim myCx As Integer = PrimaryCx(n)
      Dim fromY As Integer = n.Y
      Dim busY As Integer = fromY - VGap \ 2
      g.DrawLine(pen, myCx, fromY, myCx, busY)

      Dim xs = n.Parents.Select(Function(p) PrimaryCx(p)).ToList()
      xs.Add(myCx)
      g.DrawLine(pen, xs.Min(), busY, xs.Max(), busY)
      For Each p As Node In n.Parents
         Dim pCx As Integer = PrimaryCx(p)
         g.DrawLine(pen, pCx, busY, pCx, p.Y + NodeHeight)
      Next
   End Sub

   ' The person's own card, then any partner card(s) beside it, joined by a short line.
   Private Sub DrawCouple(g As Graphics, n As Node)
      Dim left As Integer = n.Cx - CoupleWidth(n) \ 2
      Dim rect As New Rectangle(left, n.Y, NodeWidth, NodeHeight)
      DrawCard(g, rect, n.Person, n.Person Is _focusPerson, n.IsRepeat)

      Dim prevRect As Rectangle = rect
      For i As Integer = 0 To n.Spouses.Count - 1
         Dim sp As Person = n.Spouses(i)
         Dim spRect As New Rectangle(prevRect.Right + SpouseGap, n.Y, NodeWidth, NodeHeight)
         DrawCard(g, spRect, sp, sp Is _focusPerson, n.SpouseRepeats(i))

         Using pen As Pen = CouplePen(n.SpouseTypes(i))
            Dim midY As Integer = n.Y + NodeHeight \ 2
            g.DrawLine(pen, prevRect.Right, midY, spRect.Left, midY)
         End Using
         prevRect = spRect
      Next
   End Sub

   ' Solid for Spouse, dashed for Divorced, dotted for Partner.
   Private Function CouplePen(type As Relationship.RelationType) As Pen
      Dim color As Color = Color.FromArgb(160, 168, 180)
      Select Case type
         Case Relationship.RelationType.Divorced
            Return New Pen(color, 1.5F) With {.DashPattern = {3.0F, 2.0F}}
         Case Relationship.RelationType.Partner
            Return New Pen(color, 1.5F) With {.DashPattern = {1.0F, 2.0F}}
         Case Else
            Return New Pen(color, If(_hairline = 0, 1.5F, _hairline))
      End Select
   End Function

   ' A person card: rounded white card with a sex-coloured stripe on the left, the photo, then
   ' first name, last name and (born - died). The selected person gets an accent outline; a
   ' repeat (Full tree: this person is also drawn elsewhere) gets a dashed border.
   Private Sub DrawCard(g As Graphics, rect As Rectangle, person As Person, isFocus As Boolean, Optional isRepeat As Boolean = False)
      Using path As GraphicsPath = RoundedRect(rect, CardRadius)
         ' soft shadow (screen and image only; on paper it just looks smudged)
         If _hairline = 0 Then
            Using sh As GraphicsPath = RoundedRect(New Rectangle(rect.X + 1, rect.Y + 3, rect.Width, rect.Height), CardRadius),
                  b As New SolidBrush(Color.FromArgb(22, 0, 0, 0))
               g.FillPath(b, sh)
            End Using
         End If
         Using b As New SolidBrush(If(isFocus, Color.FromArgb(255, 250, 250), Color.White))
            g.FillPath(b, path)
         End Using

         ' sex stripe, clipped to the rounded card
         Dim state As GraphicsState = g.Save()
         g.SetClip(path, CombineMode.Intersect)
         Using b As New SolidBrush(SexColor(person.Sex))
            g.FillRectangle(b, rect.X, rect.Y, StripeWidth, rect.Height)
         End Using
         g.Restore(state)

         If isFocus Then
            Using pen As New Pen(Theme.Accent, If(_hairline = 0, 2.5F / _zoom, 2.0F))
               If isRepeat Then pen.DashStyle = DashStyle.Dash
               g.DrawPath(pen, path)
            End Using
         Else
            Using pen As New Pen(Color.FromArgb(206, 212, 220), If(isRepeat, 1.5F, _hairline))
               If isRepeat Then pen.DashPattern = {3.0F, 2.0F}
               g.DrawPath(pen, path)
            End Using
         End If
      End Using

      ' photo
      Dim photoRect As New Rectangle(rect.X + StripeWidth + CardPad, rect.Y + CardPad, PhotoWidth, rect.Height - 2 * CardPad)
      Using photoPath As GraphicsPath = RoundedRect(photoRect, 6)
         Dim state As GraphicsState = g.Save()
         g.SetClip(photoPath, CombineMode.Intersect)
         Dim img As Image = GetPhoto(person)
         If img Is Nothing Then
            DrawSilhouette(g, photoRect, Color.FromArgb(226, 231, 238), Color.FromArgb(180, 188, 200))
         Else
            DrawCropped(g, img, photoRect)
         End If
         g.Restore(state)
      End Using

      ' text: first name / last name / (born - died)
      Dim lines As New List(Of (Text As String, Font As Font, Color As Color))
      If Not String.IsNullOrWhiteSpace(person.FirstName) Then lines.Add((person.FirstName.Trim(), _nameFont, Theme.TextColor))
      If Not String.IsNullOrWhiteSpace(person.LastName) Then lines.Add((person.LastName.Trim(), _nameFont, Theme.TextColor))
      If lines.Count = 0 Then lines.Add(("#" & person.ID, _nameFont, Theme.TextColor))
      Dim life As String = person.LifeSpan
      If life.Length > 0 Then lines.Add((life, _dateFont, Theme.TextMuted))

      Dim textX As Integer = photoRect.Right + CardPad + 2
      Dim textW As Integer = rect.Right - CardPad - textX
      If HasTreeLink(person) Then textW -= BadgeSize + BadgeInset   ' keep long names clear of the "+" button
      Dim lineH As Integer = _nameFont.Height
      Dim y As Integer = rect.Y + (rect.Height - lineH * lines.Count) \ 2
      For Each ln In lines
         Using b As New SolidBrush(ln.Color)
            g.DrawString(ln.Text, ln.Font, b, New RectangleF(textX, y, textW, lineH), _leftFormat)
         End Using
         y += lineH
      Next

      If HasTreeLink(person) Then DrawLinkBadge(g, BadgeRect(rect))
   End Sub

   ' A filled blue circle with a white "+", marking a person linked to another tree.
   Private Shared Sub DrawLinkBadge(g As Graphics, r As Rectangle)
      Using b As New SolidBrush(Theme.LinkBlue)
         g.FillEllipse(b, r)
      End Using
      Dim cx As Single = r.X + r.Width / 2.0F, cy As Single = r.Y + r.Height / 2.0F, arm As Single = r.Width * 0.28F
      Using pen As New Pen(Color.White, 2)
         g.DrawLine(pen, cx - arm, cy, cx + arm, cy)
         g.DrawLine(pen, cx, cy - arm, cx, cy + arm)
      End Using
   End Sub

   ' Loads (once) the person's photo; Nothing if absent or unreadable.
   Private Function GetPhoto(p As Person) As Image
      Dim img As Image = Nothing
      If _photos.TryGetValue(p.ID, img) Then Return img
      img = Theme.LoadPhoto(Tree.FindPhoto(p.ID), 240)   ' a downscaled copy: no file lock, cheaper repaints
      _photos(p.ID) = img
      Return img
   End Function

   ' ---------------------------------------------------------- interaction ---

   Private _hoverPerson As Person
   Private Sub pnlChart_MouseMove(sender As Object, e As MouseEventArgs) Handles pnlChart.MouseMove
      If _dragging Then
         _panX += e.X - _dragLast.X
         _panY += e.Y - _dragLast.Y
         _dragLast = e.Location
         pnlChart.Invalidate()
         Return
      End If

      pnlChart.Cursor = If(LinkBadgeAt(e.Location) IsNot Nothing, Cursors.Hand, Cursors.Default)
      Dim hit As Person = PersonAt(e.Location)
      If hit Is _hoverPerson Then Return
      _hoverPerson = hit
      If hit Is Nothing Then
         _tip.Hide(pnlChart)
      Else
         _tip.Show(DescribePerson(hit), pnlChart, e.X + 16, e.Y + 16, 5000)
      End If
   End Sub

   ' The Person whose card contains the screen point, or Nothing.
   Private Function PersonAt(screenPoint As Point) As Person
      Dim content As PointF = ScreenToContent(screenPoint)
      Dim x As Integer = CInt(content.X)
      Dim y As Integer = CInt(content.Y)
      For Each n As Node In _allNodes
         Dim rect As New Rectangle(n.Cx - CoupleWidth(n) \ 2, n.Y, NodeWidth, NodeHeight)
         If rect.Contains(x, y) Then Return n.Person
         For Each sp As Person In n.Spouses
            rect = New Rectangle(rect.Right + SpouseGap, n.Y, NodeWidth, NodeHeight)
            If rect.Contains(x, y) Then Return sp
         Next
      Next
      Return Nothing
   End Function

   Private Shared Function HasTreeLink(p As Person) As Boolean
      Return Not String.IsNullOrWhiteSpace(p.TreeLink)
   End Function

   Private Shared Function BadgeRect(card As Rectangle) As Rectangle
      Return New Rectangle(card.Right - BadgeInset - BadgeSize, card.Y + BadgeInset, BadgeSize, BadgeSize)
   End Function

   ' The Person whose "+" tree-link button is under the screen point, or Nothing.
   Private Function LinkBadgeAt(screenPoint As Point) As Person
      Dim content As PointF = ScreenToContent(screenPoint)
      Dim pt As New Point(CInt(content.X), CInt(content.Y))
      For Each n As Node In _allNodes
         Dim rect As New Rectangle(n.Cx - CoupleWidth(n) \ 2, n.Y, NodeWidth, NodeHeight)
         If HasTreeLink(n.Person) AndAlso BadgeRect(rect).Contains(pt) Then Return n.Person
         For Each sp As Person In n.Spouses
            rect = New Rectangle(rect.Right + SpouseGap, n.Y, NodeWidth, NodeHeight)
            If HasTreeLink(sp) AndAlso BadgeRect(rect).Contains(pt) Then Return sp
         Next
      Next
      Return Nothing
   End Function

   ' Multi-line tooltip text shown on hover.
   Private Shared Function DescribePerson(p As Person) As String
      Dim lines As New List(Of String) From {p.DisplayName, "ID: " & p.ID}
      If p.Sex.HasValue Then lines.Add("Sex: " & p.Sex.Value.ToString())
      If p.BirthDate.HasValue Then lines.Add("Born: " & FormatDate(p.BirthDate) & If(String.IsNullOrWhiteSpace(p.BirthPlace), "", ", " & p.BirthPlace.Trim()))
      If p.DeathDate.HasValue Then lines.Add("Died: " & FormatDate(p.DeathDate) & If(String.IsNullOrWhiteSpace(p.DeathPlace), "", ", " & p.DeathPlace.Trim()))
      If Not String.IsNullOrWhiteSpace(p.TreeLink) Then lines.Add($"Tree: {p.TreeLink.Trim()} (click + to open)")
      If Not String.IsNullOrWhiteSpace(p.Notes) Then
         lines.Add("")
         lines.Add(p.Notes.Trim())
      End If
      Return String.Join(Environment.NewLine, lines)
   End Function

   ' -------------------------------------------------------- context menu ---

   Private Function BuildPersonMenu(p As Person) As ContextMenuStrip
      Dim hasFather As Boolean = p.ParentID(Relationship.RelationType.Father).HasValue
      Dim hasMother As Boolean = p.ParentID(Relationship.RelationType.Mother).HasValue

      Dim menu As New ContextMenuStrip With {.Renderer = CreateMenuRenderer(), .Font = Theme.UiFont(9.5F)}
      Dim header As New ToolStripLabel(p.DisplayName) With {.Font = Theme.SemiboldFont(9.5F), .ForeColor = Theme.TextMuted}
      menu.Items.Add(header)
      menu.Items.Add(New ToolStripSeparator())
      menu.Items.Add("Edit...", _menuIcons("Edit"), Sub() RunDeferred(Sub() EditPerson(p)))
      menu.Items.Add("Center on this person", _menuIcons("Center"), Sub() RunDeferred(Sub() SetFocus(p))).Enabled = p IsNot _focusPerson
      menu.Items.Add(New ToolStripSeparator())
      menu.Items.Add("Add mother...", _menuIcons("Mother"), Sub() RunDeferred(Sub() AddParent(p, Person.SexType.Female))).Enabled = Not hasMother
      menu.Items.Add("Add father...", _menuIcons("Father"), Sub() RunDeferred(Sub() AddParent(p, Person.SexType.Male))).Enabled = Not hasFather
      menu.Items.Add("Add child...", _menuIcons("Child"), Sub() RunDeferred(Sub() AddChild(p)))
      menu.Items.Add("Add brother or sister...", _menuIcons("Sibling"), Sub() RunDeferred(Sub() AddSibling(p)))
      menu.Items.Add("Add spouse...", _menuIcons("Spouse"), Sub() RunDeferred(Sub() AddPartner(p, Relationship.RelationType.Spouse)))
      menu.Items.Add("Add partner...", _menuIcons("Partner"), Sub() RunDeferred(Sub() AddPartner(p, Relationship.RelationType.Partner)))
      menu.Items.Add(New ToolStripSeparator())
      Dim del As ToolStripItem = menu.Items.Add("Delete...", _menuIcons("Delete"), Sub() RunDeferred(Sub() DeletePerson(p)))
      del.ForeColor = Theme.Danger
      Return menu
   End Function

   ' Runs `action` on the next message-loop tick, outside the ContextMenuStrip's own click handling.
   Private Sub RunDeferred(action As Action)
      pnlChart.BeginInvoke(action)
   End Sub

   ' A small round badge (16x16) with one glyph, for a context-menu item.
   Private Shared Function MakeMenuIcon(fill As Color, glyph As String) As Bitmap
      Dim bmp As New Bitmap(16, 16)
      Using g As Graphics = Graphics.FromImage(bmp)
         g.SmoothingMode = SmoothingMode.AntiAlias
         g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit
         Using b As New SolidBrush(fill)
            g.FillEllipse(b, 0, 0, 15, 15)
         End Using
         Using f As New Font("Segoe UI", 8.0F, FontStyle.Bold)
            Dim sz As SizeF = g.MeasureString(glyph, f)
            g.DrawString(glyph, f, Brushes.White, (16 - sz.Width) / 2, (16 - sz.Height) / 2)
         End Using
      End Using
      Return bmp
   End Function

   ' Opens the person editor on an existing person, then redraws.
   Private Sub EditPerson(p As Person)
      Using dlg As New frmPersonEditor(Tree, p)
         If dlg.ShowDialog(FindForm()) <> DialogResult.OK Then Return
      End Using
      AfterPeopleChanged(p)
   End Sub

   ' Opens the person editor on a new person; `preset` fills in what is already known
   ' (sex, last name, the link to `anchor`). Saving in the editor adds them to the tree.
   Private Sub AddRelative(anchor As Person, preset As Action(Of frmPersonEditor))
      Using dlg As New frmPersonEditor(Tree, Nothing)
         preset(dlg)
         If dlg.ShowDialog(FindForm()) <> DialogResult.OK Then Return
      End Using
      AfterPeopleChanged(anchor)
   End Sub

   Private Sub AddParent(p As Person, sex As Person.SexType)
      AddRelative(p, Sub(dlg)
                        dlg.PresetSex(sex)
                        If sex = Person.SexType.Male Then dlg.PresetLastName(p.LastName)
                        dlg.PresetChild(p)
                     End Sub)
   End Sub

   Private Sub AddChild(p As Person)
      If Not p.Sex.HasValue Then
         MessageBox.Show(FindForm(), $"Set {p.DisplayName}'s sex first, so the new child can be linked as their father or mother.",
                         "Add child", MessageBoxButtons.OK, MessageBoxIcon.Information)
         Return
      End If
      AddRelative(p, Sub(dlg)
                        dlg.PresetLastName(p.LastName)
                        dlg.PresetParent(p)
                        ' the other parent: when p has exactly one spouse/partner, assume them
                        Dim partners = p.Relationships.Where(Function(r) Relationship.IsCouple(r.Type) AndAlso r.Type <> Relationship.RelationType.Divorced).ToList()
                        Dim other As Person = Nothing
                        If partners.Count = 1 AndAlso _byId.TryGetValue(partners(0).RelativeID, other) AndAlso other.Sex.HasValue AndAlso other.Sex.Value <> p.Sex.Value Then
                           dlg.PresetParent(other)
                        End If
                     End Sub)
   End Sub

   Private Sub AddSibling(p As Person)
      Dim parents As List(Of Person) = p.Relationships.Where(Function(r) Relationship.IsParent(r.Type)).
         Select(Function(r) Tree.FindPerson(r.RelativeID)).Where(Function(x) x IsNot Nothing).ToList()
      If parents.Count = 0 Then
         MessageBox.Show(FindForm(), $"Add {p.DisplayName}'s mother or father first, so the brother or sister has a parent to share.",
                         "Add brother or sister", MessageBoxButtons.OK, MessageBoxIcon.Information)
         Return
      End If
      AddRelative(p, Sub(dlg)
                        dlg.PresetLastName(p.LastName)
                        For Each parent As Person In parents
                           dlg.PresetParent(parent)
                        Next
                     End Sub)
   End Sub

   Private Sub AddPartner(p As Person, type As Relationship.RelationType)
      AddRelative(p, Sub(dlg)
                        If p.Sex.HasValue Then dlg.PresetSex(If(p.Sex.Value = Person.SexType.Male, Person.SexType.Female, Person.SexType.Male))
                        dlg.PresetPartner(p, type)
                     End Sub)
   End Sub

   Private Sub DeletePerson(p As Person)
      If Not frmPersonEditor.ConfirmDelete(FindForm(), Tree, p) Then Return
      AfterPeopleChanged(If(p Is _focusPerson, Nothing, _focusPerson))
   End Sub

   ' Re-reads the tree after an edit and keeps `keep` centred when they still exist.
   Private Sub AfterPeopleChanged(keep As Person)
      RebuildIndex()
      Dim stay As Person = Nothing
      If keep IsNot Nothing Then _byId.TryGetValue(keep.ID, stay)
      If stay Is Nothing AndAlso _focusPerson IsNot Nothing Then _byId.TryGetValue(_focusPerson.ID, stay)
      SetFocus(If(stay, DefaultPerson()))
      RaiseEvent PeopleChanged(Me, EventArgs.Empty)
   End Sub

   ' Re-indexes people (someone may have been added or deleted) and drops cached photos
   ' (someone's photo may have changed); GetPhoto reloads them on the next paint.
   Private Sub RebuildIndex()
      _byId.Clear()
      If Tree IsNot Nothing Then
         For Each person As Person In Tree.People
            _byId(person.ID) = person
         Next
      End If
      For Each img As Image In _photos.Values
         img?.Dispose()
      Next
      _photos.Clear()
   End Sub

   ' ------------------------------------------------------- print / export ---

   ' Printing never shrinks the chart below this; a bigger tree is tiled across pages.
   Private Const MinPrintScale As Single = 0.5F

   <Browsable(False)>
   Public ReadOnly Property HasChart As Boolean
      Get
         Return _allNodes.Count > 0
      End Get
   End Property

   ' Bounding box of every card, in content coordinates, plus the usual margin.
   Private Function ContentBounds() As Rectangle
      Dim r As Rectangle = Rectangle.Empty
      For Each n As Node In _allNodes
         Dim box As New Rectangle(n.Cx - CoupleWidth(n) \ 2, n.Y, CoupleWidth(n), NodeHeight)
         r = If(r.IsEmpty, box, Rectangle.Union(r, box))
      Next
      r.Inflate(TreeMargin, TreeMargin)
      Return r
   End Function

   ' Export: the whole chart at the current zoom level, capped to what GDI+ can handle.
   Private Const MaxExportSide As Integer = 30000      ' pixels, per side
   Private Const MaxExportPixels As Long = 200_000_000 ' ~800 MB at 32 bpp

   Public Function RenderChart() As Bitmap
      Dim bounds As Rectangle = ContentBounds()
      Dim scale As Single = _zoom
      scale = Math.Min(scale, MaxExportSide / CSng(bounds.Width))
      scale = Math.Min(scale, MaxExportSide / CSng(bounds.Height))
      scale = Math.Min(scale, CSng(Math.Sqrt(MaxExportPixels / (CDbl(bounds.Width) * bounds.Height))))

      Dim bmp As New Bitmap(Math.Max(1, CInt(Math.Ceiling(bounds.Width * scale))),
                            Math.Max(1, CInt(Math.Ceiling(bounds.Height * scale))))
      Using g As Graphics = Graphics.FromImage(bmp)
         g.Clear(pnlChart.BackColor)
         g.SmoothingMode = SmoothingMode.AntiAlias
         g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit ' ClearType looks fringed in a saved image
         g.ScaleTransform(scale, scale)
         g.TranslateTransform(-bounds.Left, -bounds.Top)
         DrawChart(g)
      End Using
      Return bmp
   End Function

   ' Print: the whole chart. Fits one page when it can at MinPrintScale or larger (never
   ' enlarged past 100%); otherwise it is tiled across pages. The caller disposes the document.
   Public Function CreatePrintDocument(title As String) As PrintDocument
      Dim doc As New PrintDocument With {.DocumentName = title}
      Dim bounds As Rectangle = ContentBounds()
      doc.DefaultPageSettings.Landscape = bounds.Width > bounds.Height

      Dim page As Integer, cols As Integer, rows As Integer, scale As Single

      AddHandler doc.BeginPrint, Sub(sender As Object, e As PrintEventArgs) page = 0

      AddHandler doc.PrintPage,
         Sub(sender As Object, e As PrintPageEventArgs)
            Dim g As Graphics = e.Graphics
            Dim mb As Rectangle = e.MarginBounds ' 1/100 inch; 1 content pixel = 1/100 inch at 100%
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit

            Dim headerHeight As Integer
            Using f As New Font("Segoe UI Semibold", 12)
               headerHeight = CInt(g.MeasureString("Ag", f).Height) + 8
               g.DrawString(title, f, Brushes.Black, mb.Left, mb.Top)
               If page = 0 Then
                  Dim areaW As Single = mb.Width, areaH As Single = mb.Height - headerHeight
                  scale = Math.Min(1.0F, Math.Min(areaW / bounds.Width, areaH / bounds.Height))
                  If scale < MinPrintScale Then scale = MinPrintScale
                  cols = CInt(Math.Ceiling(bounds.Width * scale / areaW))
                  rows = CInt(Math.Ceiling(bounds.Height * scale / areaH))
               End If
               If cols * rows > 1 Then
                  Dim pageText As String = $"Page {page + 1} of {cols * rows}"
                  Dim w As Single = g.MeasureString(pageText, f).Width
                  g.DrawString(pageText, f, Brushes.Black, mb.Right - w, mb.Top)
               End If
            End Using
            Dim area As New Rectangle(mb.Left, mb.Top + headerHeight, mb.Width, mb.Height - headerHeight)

            Dim tileW As Single = area.Width / scale, tileH As Single = area.Height / scale
            Dim col As Integer = page Mod cols, row As Integer = page \ cols
            Dim originX As Single = bounds.Left + col * tileW
            Dim originY As Single = bounds.Top + row * tileH
            Dim offX As Single = area.Left, offY As Single = area.Top
            If cols = 1 Then offX += (area.Width - bounds.Width * scale) / 2
            If rows = 1 Then offY += (area.Height - bounds.Height * scale) / 2

            g.SetClip(area)
            g.TranslateTransform(offX, offY)
            g.ScaleTransform(scale, scale)
            g.TranslateTransform(-originX, -originY)
            _hairline = 1.0F
            Try
               DrawChart(g)
            Finally
               _hairline = 0
            End Try

            page += 1
            e.HasMorePages = page < cols * rows
         End Sub
      Return doc
   End Function

End Class

' Panel with double buffering so a large chart repaints without flicker while panning/zooming.
Friend Class ChartPanel
   Inherits Panel

   Public Sub New()
      DoubleBuffered = True
      ResizeRedraw = True
      SetStyle(ControlStyles.Selectable, True) ' allow this panel to receive keyboard focus
   End Sub
End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ucTreeChart
   Inherits System.Windows.Forms.UserControl

   'UserControl overrides dispose to clean up the component list.
   <System.Diagnostics.DebuggerNonUserCode()>
   Protected Overrides Sub Dispose(disposing As Boolean)
      Try
         If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
         End If
      Finally
         MyBase.Dispose(disposing)
      End Try
   End Sub

   'Required by the Windows Form Designer
   Private components As System.ComponentModel.IContainer

   'NOTE: The following procedure is required by the Windows Form Designer
   'It can be modified using the Windows Form Designer.
   'Do not modify it using the code editor.
   <System.Diagnostics.DebuggerStepThrough()>
   Private Sub InitializeComponent()
      components = New System.ComponentModel.Container()
      pnlChart = New ChartPanel()
      pnlZoom = New Panel()
      btnCenter = New FlatButton()
      btnFit = New FlatButton()
      btnZoomIn = New FlatButton()
      lblZoom = New Label()
      btnZoomOut = New FlatButton()
      pnlChart.SuspendLayout()
      pnlZoom.SuspendLayout()
      SuspendLayout()
      '
      ' pnlChart
      '
      pnlChart.BackColor = Color.FromArgb(243, 245, 248)
      pnlChart.Controls.Add(pnlZoom)
      pnlChart.Dock = DockStyle.Fill
      pnlChart.Location = New Point(0, 0)
      pnlChart.Name = "pnlChart"
      pnlChart.Size = New Size(800, 450)
      pnlChart.TabIndex = 0
      pnlChart.TabStop = True
      '
      ' pnlZoom
      '
      pnlZoom.Anchor = AnchorStyles.Top Or AnchorStyles.Right
      pnlZoom.BackColor = Color.White
      pnlZoom.Controls.Add(btnCenter)
      pnlZoom.Controls.Add(btnFit)
      pnlZoom.Controls.Add(btnZoomIn)
      pnlZoom.Controls.Add(lblZoom)
      pnlZoom.Controls.Add(btnZoomOut)
      pnlZoom.Location = New Point(574, 16)
      pnlZoom.Name = "pnlZoom"
      pnlZoom.Size = New Size(210, 40)
      pnlZoom.TabIndex = 1
      '
      ' btnCenter
      '
      btnCenter.Kind = FlatButtonKind.Ghost
      btnCenter.Location = New Point(174, 4)
      btnCenter.Name = "btnCenter"
      btnCenter.Size = New Size(32, 32)
      btnCenter.TabIndex = 4
      '
      ' btnFit
      '
      btnFit.Kind = FlatButtonKind.Ghost
      btnFit.Location = New Point(138, 4)
      btnFit.Name = "btnFit"
      btnFit.Size = New Size(32, 32)
      btnFit.TabIndex = 3
      '
      ' btnZoomIn
      '
      btnZoomIn.Kind = FlatButtonKind.Ghost
      btnZoomIn.Location = New Point(94, 4)
      btnZoomIn.Name = "btnZoomIn"
      btnZoomIn.Size = New Size(32, 32)
      btnZoomIn.TabIndex = 2
      '
      ' lblZoom
      '
      lblZoom.ForeColor = Color.FromArgb(30, 38, 52)
      lblZoom.Location = New Point(38, 4)
      lblZoom.Name = "lblZoom"
      lblZoom.Size = New Size(54, 32)
      lblZoom.TabIndex = 1
      lblZoom.Text = "100%"
      lblZoom.TextAlign = ContentAlignment.MiddleCenter
      '
      ' btnZoomOut
      '
      btnZoomOut.Kind = FlatButtonKind.Ghost
      btnZoomOut.Location = New Point(4, 4)
      btnZoomOut.Name = "btnZoomOut"
      btnZoomOut.Size = New Size(32, 32)
      btnZoomOut.TabIndex = 0
      '
      ' ucTreeChart
      '
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      Controls.Add(pnlChart)
      Name = "ucTreeChart"
      Size = New Size(800, 450)
      pnlChart.ResumeLayout(False)
      pnlZoom.ResumeLayout(False)
      ResumeLayout(False)
   End Sub

   Friend WithEvents pnlChart As ChartPanel
   Friend WithEvents pnlZoom As Panel
   Friend WithEvents btnZoomOut As FlatButton
   Friend WithEvents lblZoom As Label
   Friend WithEvents btnZoomIn As FlatButton
   Friend WithEvents btnFit As FlatButton
   Friend WithEvents btnCenter As FlatButton
End Class
